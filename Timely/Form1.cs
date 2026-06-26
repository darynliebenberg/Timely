using AForge.Video.FFMPEG;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Timely.Properties;
using WindowsDisplayAPI.DisplayConfig;

namespace Timely
{
    public partial class MainForm : Form
    {
        readonly Screen[] screens = Screen.AllScreens;

        // Display Capture
        Rectangle captureRectangle;
        int left;
        int top;

        // Variables related to the Preview
        private readonly Thread _previewThread;
        private readonly bool _preview = true;
        private int _previewInterval;       

        private Bitmap _frontBuffer;  // currently displayed
        private Bitmap _backBuffer;   // used for next frame
        private readonly object _lock = new object();

        // Variables related to capturing and storing
        private Thread _captureThread;
        private bool _running;
        private int _intervalMs;
        private readonly ManualResetEventSlim _pauseEvent = new ManualResetEventSlim(true); // Used for pausing

        VideoFileWriter writer;
        private Bitmap _captureBuffer;    

        #region DisplayNames
        // This code block is used to determine the display names of all connected displays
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
            string path = Environment.GetFolderPath(Environment.SpecialFolder.MyVideos) + "\\Timely\\";
            Directory.CreateDirectory(path);

            DateTime now = DateTime.Now;
            string name = path + "TimeLapse Capture " + now.ToString("yyyy-MM-dd HH-mm-ss") + ".mp4";

            int frameRate = (int)FrameRateInput.Value;

            writer = new VideoFileWriter();
            writer.Open(name, captureRectangle.Width, captureRectangle.Height, frameRate, VideoCodec.MPEG4, 20000000);

            // CaptureRateCategory.SelectedIndex corresponds to seconds (1), minutes (60), and hours (3600)
            _intervalMs = (int)CaptureRateValue.Value * (int)Math.Pow(60, CaptureRateCategory.SelectedIndex) * 1000;
            _running = true;

            _captureThread = new Thread(CaptureLoop)
            {
                IsBackground = true
            };
            _captureThread.Start();

            RecordButton.BackgroundImage = Resources.ActiveRecordingButton;
            Icon = Resources.Timely_Record_Icon;

            ChangeButtonEnabled(false);
        }

        private void CaptureLoop()
        {
            while (_running)
            {
                // Wait here while paused
                _pauseEvent.Wait();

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
            // Draw the screenshot into a bitmap.
            using (Graphics g = Graphics.FromImage(_captureBuffer))
            {
                g.CopyFromScreen(left, top, 0, 0, _captureBuffer.Size);
            }
            // Write the screenshot to a file:
            writer.WriteVideoFrame(_captureBuffer);
        }

        private void StopButton_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            _running = false;
            _captureThread?.Join();

            writer.Close();
            writer.Dispose();

            RecordButton.BackgroundImage = Resources.RecordingButton;
            Icon = Resources.Timely_Icon;

            ChangeButtonEnabled(true);
            Cursor = Cursors.Default;
        }

        private void CaptureDeviceSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = CaptureDeviceSelector.SelectedIndex;

            if (index == (CaptureDeviceSelector.Items.Count - 1))
            {
                // Last option is to capture all displays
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

                    // Swap buffers
                    (_backBuffer, _frontBuffer) = (_frontBuffer, _backBuffer);
                }

                // Update UI safely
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

        private void PauseButton_Click(object sender, EventArgs e)
        {
            bool isActive = _pauseEvent.IsSet;
            PauseButtonFlashTimer.Enabled = isActive;

            if (isActive)
            {
                // Pause Video Capture
                _pauseEvent.Reset();
                Icon = Resources.Timely_Pause_Icon;
            }
            else
            {
                // Resume Video Capture
                _pauseEvent.Set();
                Icon = Resources.Timely_Record_Icon;
                PauseButton.BackgroundImage = Resources.PauseButton;
            }
        }

        private bool flash = true;

        private void PauseButtonFlashTimer_Tick(object sender, EventArgs e)
        {
            PauseButton.BackgroundImage = flash ? Resources.PauseButtonFlash : Resources.PauseButton;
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
            // Slows down preview updates to improve performance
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
