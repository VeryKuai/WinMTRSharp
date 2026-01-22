using System.Windows.Forms;

namespace WinMTRSharp
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// contents of this method with code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.ListViewItem listViewItem6 = new System.Windows.Forms.ListViewItem(new string[] {
            "000",
            "AS888888",
            "2888:8888:8888:8888::1",
            "100.0",
            "18888",
            "18888",
            "188.8",
            "188.8",
            "188.8",
            "188.8",
            "188.8",
            "XXX-XXX-XXX XXX-XXXXX"}, -1);
            this.lblHost = new System.Windows.Forms.Label();
            this.cboHostList = new System.Windows.Forms.ComboBox();
            this.btnStartStop = new System.Windows.Forms.Button();
            this.btnOption = new System.Windows.Forms.Button();
            this.btnScreenshot = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabelAnimation = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabelPlaceholder = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabelHostIP = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabelWebsite = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblDateTime = new System.Windows.Forms.Label();
            this.timerDateTime = new System.Windows.Forms.Timer(this.components);
            this.sfdScreenShot = new System.Windows.Forms.SaveFileDialog();
            this.sfdCSV = new System.Windows.Forms.SaveFileDialog();
            this.listViewMTR = new System.Windows.Forms.ListView();
            this.chHop = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chAsn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chHost = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chLoss = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chSent = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chRecv = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chBest = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chAvg = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chWrst = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chLast = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chStDev = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chGeo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.notifyIcon = new System.Windows.Forms.NotifyIcon(this.components);
            this.cmsIcon = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.optionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip.SuspendLayout();
            this.cmsIcon.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblHost
            // 
            this.lblHost.AutoSize = true;
            this.lblHost.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblHost.Location = new System.Drawing.Point(16, 16);
            this.lblHost.Name = "lblHost";
            this.lblHost.Size = new System.Drawing.Size(62, 21);
            this.lblHost.TabIndex = 0;
            this.lblHost.Text = "主机名:";
            // 
            // cboHostList
            // 
            this.cboHostList.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cboHostList.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboHostList.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cboHostList.FormattingEnabled = true;
            this.cboHostList.Location = new System.Drawing.Point(75, 12);
            this.cboHostList.Name = "cboHostList";
            this.cboHostList.Size = new System.Drawing.Size(240, 29);
            this.cboHostList.TabIndex = 1;
            this.cboHostList.DropDownClosed += new System.EventHandler(this.cboHostList_DropDownClosed);
            this.cboHostList.KeyUp += new System.Windows.Forms.KeyEventHandler(this.cboHostList_KeyUp);
            // 
            // btnStartStop
            // 
            this.btnStartStop.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnStartStop.Location = new System.Drawing.Point(325, 11);
            this.btnStartStop.Name = "btnStartStop";
            this.btnStartStop.Size = new System.Drawing.Size(75, 26);
            this.btnStartStop.TabIndex = 2;
            this.btnStartStop.Text = "开始(&S)";
            this.btnStartStop.UseVisualStyleBackColor = true;
            this.btnStartStop.Click += new System.EventHandler(this.btnStartStop_Click);
            // 
            // btnOption
            // 
            this.btnOption.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnOption.Location = new System.Drawing.Point(406, 11);
            this.btnOption.Name = "btnOption";
            this.btnOption.Size = new System.Drawing.Size(75, 26);
            this.btnOption.TabIndex = 3;
            this.btnOption.Text = "选项(&O)";
            this.btnOption.UseVisualStyleBackColor = true;
            this.btnOption.Click += new System.EventHandler(this.btnOption_Click);
            // 
            // btnScreenshot
            // 
            this.btnScreenshot.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnScreenshot.Location = new System.Drawing.Point(487, 11);
            this.btnScreenshot.Name = "btnScreenshot";
            this.btnScreenshot.Size = new System.Drawing.Size(75, 26);
            this.btnScreenshot.TabIndex = 4;
            this.btnScreenshot.Text = "截图(&C)";
            this.btnScreenshot.UseVisualStyleBackColor = true;
            this.btnScreenshot.Click += new System.EventHandler(this.btnScreenshot_Click);
            // 
            // btnExport
            // 
            this.btnExport.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnExport.Location = new System.Drawing.Point(568, 12);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(75, 26);
            this.btnExport.TabIndex = 5;
            this.btnExport.Text = "导出(&E)";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.statusStrip.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(21, 21);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabelAnimation,
            this.toolStripStatusLabelPlaceholder,
            this.toolStripStatusLabelHostIP,
            this.toolStripStatusLabelWebsite});
            this.statusStrip.Location = new System.Drawing.Point(0, 388);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Padding = new System.Windows.Forms.Padding(1, 0, 0, 0);
            this.statusStrip.RenderMode = System.Windows.Forms.ToolStripRenderMode.ManagerRenderMode;
            this.statusStrip.Size = new System.Drawing.Size(884, 26);
            this.statusStrip.TabIndex = 6;
            // 
            // toolStripStatusLabelAnimation
            // 
            this.toolStripStatusLabelAnimation.AutoSize = false;
            this.toolStripStatusLabelAnimation.Font = new System.Drawing.Font("Segoe UI Symbol", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStripStatusLabelAnimation.Margin = new System.Windows.Forms.Padding(0, 3, 3, 2);
            this.toolStripStatusLabelAnimation.Name = "toolStripStatusLabelAnimation";
            this.toolStripStatusLabelAnimation.Size = new System.Drawing.Size(20, 21);
            this.toolStripStatusLabelAnimation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolStripStatusLabelPlaceholder
            // 
            this.toolStripStatusLabelPlaceholder.AutoSize = false;
            this.toolStripStatusLabelPlaceholder.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.toolStripStatusLabelPlaceholder.Name = "toolStripStatusLabelPlaceholder";
            this.toolStripStatusLabelPlaceholder.Size = new System.Drawing.Size(543, 19);
            // 
            // toolStripStatusLabelHostIP
            // 
            this.toolStripStatusLabelHostIP.AutoSize = false;
            this.toolStripStatusLabelHostIP.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.toolStripStatusLabelHostIP.Margin = new System.Windows.Forms.Padding(0, 3, 8, 2);
            this.toolStripStatusLabelHostIP.Name = "toolStripStatusLabelHostIP";
            this.toolStripStatusLabelHostIP.Size = new System.Drawing.Size(175, 21);
            this.toolStripStatusLabelHostIP.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // toolStripStatusLabelWebsite
            // 
            this.toolStripStatusLabelWebsite.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(204)))));
            this.toolStripStatusLabelWebsite.AutoSize = false;
            this.toolStripStatusLabelWebsite.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.toolStripStatusLabelWebsite.IsLink = true;
            this.toolStripStatusLabelWebsite.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(204)))));
            this.toolStripStatusLabelWebsite.Margin = new System.Windows.Forms.Padding(0, 3, 10, 2);
            this.toolStripStatusLabelWebsite.Name = "toolStripStatusLabelWebsite";
            this.toolStripStatusLabelWebsite.Size = new System.Drawing.Size(115, 21);
            this.toolStripStatusLabelWebsite.Text = "www.verykuai.com";
            this.toolStripStatusLabelWebsite.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.toolStripStatusLabelWebsite.VisitedLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(0)))), ((int)(((byte)(204)))));
            this.toolStripStatusLabelWebsite.Click += new System.EventHandler(this.toolStripStatusLabelWebsite_Click);
            // 
            // lblDateTime
            // 
            this.lblDateTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDateTime.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblDateTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(102)))), ((int)(((byte)(102)))));
            this.lblDateTime.Location = new System.Drawing.Point(672, 15);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new System.Drawing.Size(200, 17);
            this.lblDateTime.TabIndex = 7;
            this.lblDateTime.Text = "系统时间: 0000/00/00 00:00:00";
            this.lblDateTime.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // timerDateTime
            // 
            this.timerDateTime.Enabled = true;
            this.timerDateTime.Interval = 1000;
            this.timerDateTime.Tick += new System.EventHandler(this.timerDateTime_Tick);
            // 
            // sfdScreenShot
            // 
            this.sfdScreenShot.DefaultExt = "png";
            this.sfdScreenShot.FileName = "WinMTR.png";
            this.sfdScreenShot.Filter = "PNG 图片|*.png";
            // 
            // sfdCSV
            // 
            this.sfdCSV.DefaultExt = "csv";
            this.sfdCSV.FileName = "WinMTR.csv";
            this.sfdCSV.Filter = "CSV (逗号分隔)|*.csv";
            // 
            // listViewMTR
            // 
            this.listViewMTR.BackColor = System.Drawing.Color.White;
            this.listViewMTR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listViewMTR.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.chHop,
            this.chAsn,
            this.chHost,
            this.chLoss,
            this.chSent,
            this.chRecv,
            this.chBest,
            this.chAvg,
            this.chWrst,
            this.chLast,
            this.chStDev,
            this.chGeo});
            this.listViewMTR.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.listViewMTR.FullRowSelect = true;
            this.listViewMTR.GridLines = true;
            this.listViewMTR.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listViewMTR.HideSelection = false;
            this.listViewMTR.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem6});
            this.listViewMTR.LabelWrap = false;
            this.listViewMTR.Location = new System.Drawing.Point(16, 48);
            this.listViewMTR.MultiSelect = false;
            this.listViewMTR.Name = "listViewMTR";
            this.listViewMTR.ShowGroups = false;
            this.listViewMTR.Size = new System.Drawing.Size(852, 336);
            this.listViewMTR.TabIndex = 8;
            this.listViewMTR.Tag = "";
            this.listViewMTR.UseCompatibleStateImageBehavior = false;
            this.listViewMTR.View = System.Windows.Forms.View.Details;
            this.listViewMTR.ItemSelectionChanged += new System.Windows.Forms.ListViewItemSelectionChangedEventHandler(this.listViewMTR_ItemSelectionChanged);
            // 
            // chHop
            // 
            this.chHop.Text = "#";
            this.chHop.Width = 40;
            // 
            // chAsn
            // 
            this.chAsn.Text = "AS";
            this.chAsn.Width = 70;
            // 
            // chHost
            // 
            this.chHost.Text = "IP地址/主机名";
            this.chHost.Width = 200;
            // 
            // chLoss
            // 
            this.chLoss.Text = "丢包%";
            this.chLoss.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // chSent
            // 
            this.chSent.Text = "发送";
            this.chSent.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // chRecv
            // 
            this.chRecv.Text = "接收";
            this.chRecv.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // chBest
            // 
            this.chBest.Text = "最好";
            this.chBest.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // chAvg
            // 
            this.chAvg.Text = "平均";
            this.chAvg.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // chWrst
            // 
            this.chWrst.Text = "最差";
            this.chWrst.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // chLast
            // 
            this.chLast.Text = "上次";
            this.chLast.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // chStDev
            // 
            this.chStDev.Text = "标准差";
            this.chStDev.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.chStDev.Width = 120;
            // 
            // chGeo
            // 
            this.chGeo.Text = "地理位置";
            // 
            // notifyIcon
            // 
            this.notifyIcon.ContextMenuStrip = this.cmsIcon;
            this.notifyIcon.Icon = global::WinMTRSharp.Properties.Resources.WinMTR;
            this.notifyIcon.Text = "WinMTR";
            this.notifyIcon.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.notifyIcon_MouseDoubleClick);
            // 
            // cmsIcon
            // 
            this.cmsIcon.ImageScalingSize = new System.Drawing.Size(21, 21);
            this.cmsIcon.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showToolStripMenuItem,
            this.optionsToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.cmsIcon.Name = "cmsIcon";
            this.cmsIcon.Size = new System.Drawing.Size(136, 82);
            // 
            // showToolStripMenuItem
            // 
            this.showToolStripMenuItem.Name = "showToolStripMenuItem";
            this.showToolStripMenuItem.Size = new System.Drawing.Size(135, 26);
            this.showToolStripMenuItem.Text = "显示(&S)";
            this.showToolStripMenuItem.Click += new System.EventHandler(this.showToolStripMenuItem_Click);
            // 
            // optionsToolStripMenuItem
            // 
            this.optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
            this.optionsToolStripMenuItem.Size = new System.Drawing.Size(135, 26);
            this.optionsToolStripMenuItem.Text = "选项(&O)";
            this.optionsToolStripMenuItem.Click += new System.EventHandler(this.optionsToolStripMenuItem_Click);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(135, 26);
            this.exitToolStripMenuItem.Text = "退出(&X)";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(884, 414);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.btnOption);
            this.Controls.Add(this.btnScreenshot);
            this.Controls.Add(this.btnStartStop);
            this.Controls.Add(this.cboHostList);
            this.Controls.Add(this.lblDateTime);
            this.Controls.Add(this.lblHost);
            this.Controls.Add(this.listViewMTR);
            this.Controls.Add(this.statusStrip);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.MaximumSize = new System.Drawing.Size(1920, 1200);
            this.MinimumSize = new System.Drawing.Size(902, 462);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WinMTR - VeryKuai VK加速器专用版";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMain_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmMain_FormClosed);
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.Resize += new System.EventHandler(this.frmMain_Resize);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.cmsIcon.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label lblHost;
        private ComboBox cboHostList;
        private Button btnStartStop;
        private Button btnOption;
        private Button btnScreenshot;
        private Button btnExport;
        private StatusStrip statusStrip;
        private Label lblDateTime;
        private Timer timerDateTime;
        private ToolStripStatusLabel toolStripStatusLabelPlaceholder;
        private ToolStripStatusLabel toolStripStatusLabelWebsite;
        private ToolStripStatusLabel toolStripStatusLabelHostIP;
        private ToolStripStatusLabel toolStripStatusLabelAnimation;
        private SaveFileDialog sfdScreenShot;
        private SaveFileDialog sfdCSV;
        private ListView listViewMTR;
        private ColumnHeader chHop;
        private ColumnHeader chAsn;
        private ColumnHeader chHost;
        private ColumnHeader chLoss;
        private ColumnHeader chSent;
        private ColumnHeader chRecv;
        private ColumnHeader chBest;
        private ColumnHeader chAvg;
        private ColumnHeader chWrst;
        private ColumnHeader chLast;
        private ColumnHeader chStDev;
        private ColumnHeader chGeo;
        private NotifyIcon notifyIcon;
        private ContextMenuStrip cmsIcon;
        private ToolStripMenuItem optionsToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem showToolStripMenuItem;
    }
}
