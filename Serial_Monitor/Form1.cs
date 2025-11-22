using System;
using System.Diagnostics;
using System.Management;
using System.Windows.Forms;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.VisualBasic.Devices;



namespace Serial_Monitor
{
    public partial class Form1 : Form
    {
        private PerformanceCounter cpuCounter;
        private PerformanceCounter ramCounter;
        private PerformanceCounter diskCounter;

        private float totalRAM;

        [DllImport("user32.dll")]
        static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", SetLastError = true)]
        static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);
        private string logFilePath = "activity_log.txt";
        private string lastWindow = "";
        private string logDirectory;

        private Timer usageTimeTimer = new Timer();
        private Timer activityTimeTimer = new Timer();

        private TimeSpan usageElapsed = TimeSpan.Zero;
        private TimeSpan activityElapsed = TimeSpan.Zero;



        public Form1()
        {
            InitializeComponent();
            this.timer1.Tick += new EventHandler(timer1_Tick);
            InitializeCounters();
            InitializeIntervalControl();
            InitializeLogDirectory();
            this.MaximizeBox = false;     // to disable the maximize button     
            this.FormBorderStyle = FormBorderStyle.FixedSingle; // to disable the resize option
            usageTimeTimer.Interval = 1000;       
            usageTimeTimer.Tick += UsageTimeTimer_Tick;

            activityTimeTimer.Interval = 1000;    
            activityTimeTimer.Tick += ActivityTimeTimer_Tick;

        }

        private void InitializeCounters()
        {
            try
            {
                cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
                ramCounter = new PerformanceCounter("Memory", "Available MBytes");
                diskCounter = new PerformanceCounter("PhysicalDisk", "% Idle Time", "_Total");

                totalRAM = GetTotalMemoryInMB();
                cpuCounter.NextValue();
                diskCounter.NextValue();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing performance counters: " + ex.Message);
            }
        }

        private void InitializeIntervalControl()
        {
            numInterval.Minimum = 500;
            numInterval.Maximum = 5000;
            numInterval.Value = 1000;
            numInterval.Increment = 500;
        }

        private float GetTotalMemoryInMB()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT TotalVisibleMemorySize FROM Win32_OperatingSystem"))
                {
                    foreach (var obj in searcher.Get())
                    {
                        return Convert.ToSingle(Convert.ToDouble(obj["TotalVisibleMemorySize"]) / 1024);
                    }
                }
            }
            catch
            {
                return 0;
            }
            return 0;
        }

        private void timer1_Tick(object sender, EventArgs e) // for triggering the datas
        {
            float cpu = cpuCounter.NextValue();
            cpu = Math.Max(0, Math.Min(100, cpu));

            progressCPU.Value = (int)cpu;
            lblCPU.Text = $"{cpu:0.#}%";
            UpdateRAM();
            UpdateDisk();
            GetRAMInfo();
            GetDiskInfo();
        }

        private void UpdateCPU() // udpating the value of CPU usage
        {
            float cpu = cpuCounter.NextValue();
            cpu = LimitToRange(cpu, 0, 100);
            progressCPU.Value = (int)cpu;
            lblCPU.Text = $"{cpu:0.0}%";
        }

        private void UpdateRAM() // updating the value of RAM
        {
            float freeRAM = ramCounter.NextValue();
            float usedRAM = totalRAM - freeRAM;
            float usedPercent = (usedRAM / totalRAM) * 100;
            usedPercent = LimitToRange(usedPercent, 0, 100);
            progressRAM.Value = (int)usedPercent;
            lblRAM.Text = $"{usedPercent:0.0}%";
        }

        private void UpdateDisk() // Updating the value of Disk
        {
            float idle = diskCounter.NextValue();
            float used = 100 - idle;
            used = LimitToRange(used, 0, 100);
            progressDisk.Value = (int)used;
            lblDisk.Text = $"{used:0.0}%";
        }

        private void btnStart_Click(object sender, EventArgs e) // starting the usage of CPU, Disk,RAM
        {
            timer1.Interval = (int)numInterval.Value;
            timer1.Start();
            UpdateCPU();
            UpdateRAM();
            UpdateDisk();
            usageElapsed = TimeSpan.Zero;
            usageTimeTimer.Start();
            lblUsageTime.Text = "Usage Time: 00:00:00";
        }

        private void btnStop_Click(object sender, EventArgs e) // to stop the Usage part
        {
            timer1.Stop();
            progressCPU.Value = 0;
            progressDisk.Value = 0;
            progressRAM.Value = 0;

            usageTimeTimer.Stop();

            lblCPU.Text = "0%";
            lblDisk.Text = "0%";
            lblRAM.Text = "0%";

            lblTotalRAM.Text = $"Total RAM:";
            lblUsedRAM.Text = $"Used RAM:";
            lblAvailableRAM.Text = $"Available RAM:";

            lblTotalDisk.Text = $"Disk (C:) Total:";
            lblUsedDisk.Text = $"Used:";
            lblFreeDisk.Text = $"Free:";
        }
        private float LimitToRange(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
        private void timerActivity_Tick(object sender, EventArgs e) // for triggering the activity log
        {
            const int chars = 256;
            StringBuilder buffer = new StringBuilder(chars);
            IntPtr handle = GetForegroundWindow();

            if (GetWindowText(handle, buffer, chars) > 0)
            {
                string currentWindow = buffer.ToString();

                if (!string.IsNullOrWhiteSpace(currentWindow) && currentWindow != lastWindow)
                {
                    string entry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {currentWindow}";
                    File.AppendAllText(logFilePath, entry + Environment.NewLine);

                    AddLogToUI(entry);  

                    lastWindow = currentWindow;
                }
            }
        }
        private void btnStartActivity_Click(object sender, EventArgs e) // activity log start button
        {
            CreateNewLogFile();    
            lastWindow = "";         
            timerActivity.Start();
            MessageBox.Show("Activity logging started.");

            activityElapsed = TimeSpan.Zero;
            lblActivityTime.Text = "Activity Time: 00:00:00";
            activityTimeTimer.Start();
        }

        private void btnStopActivity_Click(object sender, EventArgs e) // acivity log stop button
        {
            timerActivity.Stop();
            MessageBox.Show("Activity logging stopped. File saved as activity_log.txt");
            timerActivity.Stop();
            activityTimeTimer.Stop();
        }
        private void AddLogToUI(string text) // adding log to UI
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(new Action(() => txtLog.AppendText(text + Environment.NewLine)));
            }
            else
            {
                txtLog.AppendText(text + Environment.NewLine);
            }
        }

        private void InitializeLogDirectory() // to initialize the log directory
        {
            logDirectory = Path.Combine(Application.StartupPath, "UserActivityLogs");

            if (!Directory.Exists(logDirectory))
                Directory.CreateDirectory(logDirectory);

            CreateNewLogFile();
        }
        private void CreateNewLogFile()  // to create new log file for saving the logs
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            logFilePath = Path.Combine(logDirectory, $"ActivityLog_{timestamp}.txt");
        }
        private void UsageTimeTimer_Tick(object sender, EventArgs e) // for the usage of CPU,RAM,Disk time 
        {
            usageElapsed = usageElapsed.Add(TimeSpan.FromSeconds(1));
            lblUsageTime.Text = "Usage Time: " + usageElapsed.ToString(@"hh\:mm\:ss");
        }

        private void ActivityTimeTimer_Tick(object sender, EventArgs e) // for the usage of Activity log time
        {
            activityElapsed = activityElapsed.Add(TimeSpan.FromSeconds(1));
            lblActivityTime.Text = "Activity Time: " + activityElapsed.ToString(@"hh\:mm\:ss");
        }

        private void GetRAMInfo() // info about the RAM
        {
            ComputerInfo ci = new ComputerInfo();

            double total = ci.TotalPhysicalMemory / 1024.0 / 1024.0 / 1024.0;
            double available = ci.AvailablePhysicalMemory / 1024.0 / 1024.0 / 1024.0;
            double used = total - available;

            lblTotalRAM.Text = $"Total RAM: {total:F2} GB";
            lblUsedRAM.Text = $"Used RAM: {used:F2} GB";
            lblAvailableRAM.Text = $"Available RAM: {available:F2} GB";
        }

        private void GetDiskInfo() // Info about the disk
        {
            DriveInfo drive = new DriveInfo("C");

            double total = drive.TotalSize / 1024.0 / 1024.0 / 1024.0;
            double free = drive.AvailableFreeSpace / 1024.0 / 1024.0 / 1024.0;
            double used = total - free;

            lblTotalDisk.Text = $"Disk (C:) Total: {total:F0} GB";
            lblUsedDisk.Text = $"Used: {used:F0} GB";
            lblFreeDisk.Text = $"Free: {free:F0} GB";
        }



    }
}
