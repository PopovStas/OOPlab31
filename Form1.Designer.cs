using System.Windows.Forms;

namespace lab31
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListView lvProcesses;
        private System.Windows.Forms.ContextMenuStrip contextMenu;
        private System.Windows.Forms.ToolStripMenuItem miInfo;
        private System.Windows.Forms.ToolStripMenuItem miKill;
        private System.Windows.Forms.ToolStripMenuItem miThreads;
        private System.Windows.Forms.ToolStripMenuItem miModules;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnExport;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lvProcesses = new System.Windows.Forms.ListView();
            this.contextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miInfo = new System.Windows.Forms.ToolStripMenuItem();
            this.miKill = new System.Windows.Forms.ToolStripMenuItem();
            this.miThreads = new System.Windows.Forms.ToolStripMenuItem();
            this.miModules = new System.Windows.Forms.ToolStripMenuItem();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.contextMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // lvProcesses
            // 
            this.lvProcesses.ContextMenuStrip = this.contextMenu;
            this.lvProcesses.HideSelection = false;
            this.lvProcesses.Location = new System.Drawing.Point(20, 20);
            this.lvProcesses.Name = "lvProcesses";
            this.lvProcesses.Size = new System.Drawing.Size(500, 300);
            this.lvProcesses.TabIndex = 1;
            this.lvProcesses.UseCompatibleStateImageBehavior = false;
            this.lvProcesses.View = System.Windows.Forms.View.Details;
            // 
            // contextMenu
            // 
            this.contextMenu.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.contextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miInfo,
            this.miKill,
            this.miThreads,
            this.miModules});
            this.contextMenu.Name = "contextMenu";
            this.contextMenu.Size = new System.Drawing.Size(226, 132);
            // 
            // miInfo
            // 
            this.miInfo.Name = "miInfo";
            this.miInfo.Size = new System.Drawing.Size(225, 32);
            this.miInfo.Text = "Інформація";
            this.miInfo.Click += new System.EventHandler(this.miInfo_Click);
            // 
            // miKill
            // 
            this.miKill.Name = "miKill";
            this.miKill.Size = new System.Drawing.Size(225, 32);
            this.miKill.Text = "Зупинити процес";
            this.miKill.Click += new System.EventHandler(this.miKill_Click);
            // 
            // miThreads
            // 
            this.miThreads.Name = "miThreads";
            this.miThreads.Size = new System.Drawing.Size(225, 32);
            this.miThreads.Text = "Потоки";
            this.miThreads.Click += new System.EventHandler(this.miThreads_Click);
            // 
            // miModules
            // 
            this.miModules.Name = "miModules";
            this.miModules.Size = new System.Drawing.Size(225, 32);
            this.miModules.Text = "Модулі";
            this.miModules.Click += new System.EventHandler(this.miModules_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(20, 340);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(108, 36);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Оновити";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            this.lvProcesses.View = View.Details;
            this.lvProcesses.Columns.Add("ID", 100);
            this.lvProcesses.Columns.Add("Name", 300);

            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(175, 340);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(158, 36);
            this.btnExport.TabIndex = 3;
            this.btnExport.Text = "Експорт у файл";
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(550, 400);
            this.Controls.Add(this.lvProcesses);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnExport);
            this.Name = "MainForm";
            this.Text = "Менеджер процесів";
            this.contextMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}

