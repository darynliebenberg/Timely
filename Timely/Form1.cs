using AForge;
using AForge.Video;
using AForge.Video.FFMPEG;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsDisplayAPI.DisplayConfig;
using static System.Windows.Forms.AxHost;

namespace Timely
{
    public partial class MainForm : Form
    {
        private Thread _captureThread;
        private bool _running;
        private int _intervalMs = 1000; // 1 FPS timelapse

        private Thread _previewThread;
        private bool _preview = true;
        private int _previewInterval;

        Rectangle captureRectangle;
        int left;
        int top;

        private Bitmap _frontBuffer;  // currently displayed
        private Bitmap _backBuffer;   // used for next frame
        private readonly object _lock = new object();

        VideoFileWriter writer;
        private Bitmap _captureBuffer;

        readonly Screen[] screens = Screen.AllScreens;

        #region DisplayNames
        [DllImport("user32.dll")]
        static extern bool EnumDisplayDevices(string lpDevice, uint iDevNum, ref DISPLAY_DEVICE lpDisplayDevice, uint dwFlags);

        [Flags()]
        public enum DisplayDeviceStateFlags : int
        {
            /// <summary>The device is part of the desktop.</summary>
            AttachedToDesktop = 0x1,
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public struct DISPLAY_DEVICE
        {
            [MarshalAs(UnmanagedType.U4)]
            public int cb;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string DeviceName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string DeviceString;
            [MarshalAs(UnmanagedType.U4)]
            public DisplayDeviceStateFlags StateFlags;
        }
        #endregion


        public MainForm()
        {
            InitializeComponent();


            foreach (var target in PathDisplayTarget.GetDisplayTargets())
            {
                string name = target.FriendlyName;
                if (name == "")
                    name = "Generic PnP Monitor";
                CaptureDeviceSelector.Items.Add(name);
            }
            CaptureDeviceSelector.Items.Add("All Displays");
            CaptureDeviceSelector.SelectedIndex = 0;

            CaptureRateCategory.SelectedIndex = 1;

            _previewThread = new Thread(PreviewLoop)
            {
                IsBackground = true
            };
            _previewInterval = 100;
            _previewThread.Start();
        }

        private void ChangeButtonEnabled(bool enabled)
        {
            CaptureDeviceSelector.Enabled = enabled;
            FrameRateInput.Enabled = enabled;
            RecordButton.Enabled = enabled;
            PauseButton.Enabled = !enabled;
            StopButton.Enabled = !enabled;
        }

        private void RecordButton_Click(object sender, EventArgs e)
        {
            writer = new VideoFileWriter();

            int frameRate = (int)FrameRateInput.Value;

            CaptureDeviceSelector.Enabled = false;
            FrameRateInput.Enabled = false;

            string path = Environment.GetFolderPath(Environment.SpecialFolder.MyVideos) + "\\Timely\\";

            DateTime now = DateTime.Now;
            string name = path + "TimeLapse Capture " + now.ToString("yyyy-MM-dd HH-mm-ss") + ".mp4";

            Directory.CreateDirectory(path);

            writer.Open(name, captureRectangle.Width, captureRectangle.Height, frameRate, VideoCodec.MPEG4);

            _intervalMs = (int)CaptureRateValue.Value * (int)Math.Pow(60, CaptureRateCategory.SelectedIndex) * 1000;

            _running = true;

            _captureThread = new Thread(CaptureLoop)
            {
                IsBackground = true
            };
            _captureThread.Start();

            RecordButton.BackgroundImage = Properties.Resources.ActiveRecordingButton;
            ChangeButtonEnabled(false);
        }

        private void CaptureLoop()
        {
            while (_running)
            {
                var start = Environment.TickCount;

                CaptureAndWriteFrame();

                int elapsed = Environment.TickCount - start;
                int sleep = _intervalMs - elapsed;

                if (sleep > 0)
                    Thread.Sleep(sleep);
            }
        }

        private void CaptureAndWriteFrame()
        {
            // Draw the screenshot into our bitmap.
            using (Graphics g = Graphics.FromImage(_captureBuffer))
            {
                //g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.CopyFromScreen(left, top, 0, 0, _captureBuffer.Size);
            }
            // Do something with the Bitmap here, like save it to a file:
            writer.WriteVideoFrame(_captureBuffer);
        }

        private void StopButton_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            _running = false;
            _captureThread?.Join();

            writer.Close();
            writer.Dispose();

            RecordButton.BackgroundImage = Properties.Resources.RecordingButton;

            ChangeButtonEnabled(true);
            Cursor = Cursors.Default;
        }

        private void CaptureDeviceSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = CaptureDeviceSelector.SelectedIndex;

            if (index == (CaptureDeviceSelector.Items.Count - 1))
            {
                captureRectangle = SystemInformation.VirtualScreen;
                left = captureRectangle.Left;
                top = captureRectangle.Top;
            }
            else
            {
                Screen screen = screens[index];
                captureRectangle = screen.Bounds;
                left = screen.Bounds.Left;
                top = screen.Bounds.Top;
            }

            int width = captureRectangle.Width;
            int height = captureRectangle.Height;

            _frontBuffer = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            _backBuffer = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            _captureBuffer = new Bitmap(width, height, PixelFormat.Format24bppRgb);
        }


        private void PreviewLoop()
        {
            while (_preview)
            {
                lock (_lock)
                {
                    using (Graphics g = Graphics.FromImage(_backBuffer))
                    {
                        g.CopyFromScreen(left, top, 0, 0, _backBuffer.Size);
                    }

                    // swap buffers
                    (_backBuffer, _frontBuffer) = (_frontBuffer, _backBuffer);
                }

                // update UI safely
                UpdatePreview();
                Thread.Sleep(_previewInterval);
            }
        }

        private void UpdatePreview()
        {
            if (PreviewPictureBox.InvokeRequired)
            {
                PreviewPictureBox.BeginInvoke(new Action(UpdatePreview));
                return;
            }

            lock (_lock)
            {
                PreviewPictureBox.Image = _frontBuffer;
            }
        }

        #region /*THIS CODE BLOCK IS COPIED*/

        public Bitmap ToBitmap(byte[] byteArrayIn)
        {
            var ms = new System.IO.MemoryStream(byteArrayIn);
            var returnImage = System.Drawing.Image.FromStream(ms);
            var bitmap = new System.Drawing.Bitmap(returnImage);

            return bitmap;
        }

        public Bitmap ReduceBitmap(Bitmap original, int reducedWidth, int reducedHeight)
        {
            var reduced = new Bitmap(reducedWidth, reducedHeight, PixelFormat.Format24bppRgb);
            using (var dc = Graphics.FromImage(reduced))
            {
                // you might want to change properties like
                dc.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                dc.DrawImage(original, new Rectangle(0, 0, reducedWidth, reducedHeight), new Rectangle(0, 0, original.Width, original.Height), GraphicsUnit.Pixel);
            }

            return reduced;
        }

        /*END OF COPIED CODE BLOCK*/
        #endregion

        private void PauseButton_Click(object sender, EventArgs e)
        {
            _running = !_running;
            if (_running)
            {
                PauseButtonFlashTimer.Enabled = false;
                PauseButton.BackgroundImage = Properties.Resources.PauseButton;
            }
            else
            {
                PauseButtonFlashTimer.Enabled = true;
            }

        }

        private bool flash = true;

        private void PauseButtonFlashTimer_Tick(object sender, EventArgs e)
        {
            if (flash)
            {
                PauseButton.BackgroundImage = Properties.Resources.PauseButtonFlash;
            }
            else
            {
                PauseButton.BackgroundImage = Properties.Resources.PauseButton;
            }
            flash = !flash;
        }

        private void MainForm_Deactivate(object sender, EventArgs e)
        {
            InactivityTimer.Enabled = true;
        }

        private void MainForm_Activated(object sender, EventArgs e)
        {
            InactivityTimer.Enabled = false;
            _previewInterval = 100;
        }

        private void InactivityTimer_Tick(object sender, EventArgs e)
        {
            _previewInterval = 5000;
        }
    }

    public class SmoothPictureBox : PictureBox
    {
        public SmoothPictureBox()
        {
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
        }
    }
}
