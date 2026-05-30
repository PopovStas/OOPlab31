using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace  lab31
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            LoadProcesses();
        }

        private void LoadProcesses()
        {
            lvProcesses.Items.Clear();
            foreach (Process proc in Process.GetProcesses())
            {
                ListViewItem item = new ListViewItem(proc.Id.ToString());
                item.SubItems.Add(proc.ProcessName);
                item.Tag = proc;
                lvProcesses.Items.Add(item);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProcesses();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            using (StreamWriter writer = new StreamWriter("processes.txt"))
            {
                foreach (ListViewItem item in lvProcesses.Items)
                {
                    writer.WriteLine($"ID: {item.Text}, Name: {item.SubItems[1].Text}");
                }
            }
            MessageBox.Show("Список процесів експортовано у processes.txt");
        }

        private void miInfo_Click(object sender, EventArgs e)
        {
            if (lvProcesses.SelectedItems.Count == 0) return;
            Process proc = (Process)lvProcesses.SelectedItems[0].Tag;
            string info = $"ID: {proc.Id}\n" +
                          $"Name: {proc.ProcessName}\n" +
                          $"StartTime: {proc.StartTime}\n" +
                          $"Memory: {proc.VirtualMemorySize64}";
            MessageBox.Show(info, "Інформація про процес");
        }

        private void miKill_Click(object sender, EventArgs e)
        {
            if (lvProcesses.SelectedItems.Count == 0) return;
            Process proc = (Process)lvProcesses.SelectedItems[0].Tag;
            try
            {
                proc.Kill();
                MessageBox.Show("Процес зупинено!");
                LoadProcesses();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        private void miThreads_Click(object sender, EventArgs e)
        {
            if (lvProcesses.SelectedItems.Count == 0) return;
            Process proc = (Process)lvProcesses.SelectedItems[0].Tag;
            string threadsInfo = "";
            foreach (ProcessThread thread in proc.Threads)
            {
                threadsInfo += $"Thread ID: {thread.Id}, Priority: {thread.PriorityLevel}\n";
            }
            MessageBox.Show(threadsInfo, "Потоки процесу");
        }

        private void miModules_Click(object sender, EventArgs e)
        {
            if (lvProcesses.SelectedItems.Count == 0) return;
            Process proc = (Process)lvProcesses.SelectedItems[0].Tag;
            string modulesInfo = "";
            foreach (ProcessModule module in proc.Modules)
            {
                modulesInfo += $"Module: {module.ModuleName}, Path: {module.FileName}\n";
            }
            MessageBox.Show(modulesInfo, "Модулі процесу");
        }
    }
}
