using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using BijoyBayanno.My;
using BijoyBayanno.My.Resources;
using Microsoft.VisualBasic.CompilerServices;

namespace BijoyBayanno;

[DesignerGenerated]
public class frmMain : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("NotifyIcon")]
	private NotifyIcon _NotifyIcon;

	[AccessedThroughProperty("NotifyMenu")]
	private ContextMenuStrip _NotifyMenu;

	[AccessedThroughProperty("ExitToolStripMenuItem")]
	private ToolStripMenuItem _ExitToolStripMenuItem;

	[AccessedThroughProperty("ToolStripSeparator1")]
	private ToolStripSeparator _ToolStripSeparator1;

	[AccessedThroughProperty("ShowToolStripMenuItem")]
	private ToolStripMenuItem _ShowToolStripMenuItem;

	[AccessedThroughProperty("FadeTimer")]
	private Timer _FadeTimer;

	[AccessedThroughProperty("btnClose")]
	private PictureBox _btnClose;

	[AccessedThroughProperty("btnMinimize")]
	private PictureBox _btnMinimize;

	[AccessedThroughProperty("picIco")]
	private PictureBox _picIco;

	[AccessedThroughProperty("comLayouts")]
	private ComboBox _comLayouts;

	[AccessedThroughProperty("btnOptions")]
	private PictureBox _btnOptions;

	[AccessedThroughProperty("btnLEditor")]
	private PictureBox _btnLEditor;

	[AccessedThroughProperty("btnSettings")]
	private PictureBox _btnSettings;

	[AccessedThroughProperty("ToolTip")]
	private ToolTip _ToolTip;

	[AccessedThroughProperty("btnDrag")]
	private PictureBox _btnDrag;

	[AccessedThroughProperty("CheckHandle")]
	private Timer _CheckHandle;

	private bool FadeStatus;

	private int lastHandle;

	private Icon customTrayIcon;

	private Image customLayoutImage;

	internal virtual NotifyIcon NotifyIcon
	{
		[DebuggerNonUserCode]
		get
		{
			return _NotifyIcon;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = NotifyIcon_MouseClick;
			MouseEventHandler value3 = NotifyIcon_MouseDoubleClick;
			if (_NotifyIcon != null)
			{
				_NotifyIcon.MouseClick -= value2;
				_NotifyIcon.MouseDoubleClick -= value3;
			}
			_NotifyIcon = value;
			if (_NotifyIcon != null)
			{
				_NotifyIcon.MouseClick += value2;
				_NotifyIcon.MouseDoubleClick += value3;
			}
		}
	}

	internal virtual ContextMenuStrip NotifyMenu
	{
		[DebuggerNonUserCode]
		get
		{
			return _NotifyMenu;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ToolStripItemClickedEventHandler value2 = NotifyMenu_ItemClicked;
			if (_NotifyMenu != null)
			{
				_NotifyMenu.ItemClicked -= value2;
			}
			_NotifyMenu = value;
			if (_NotifyMenu != null)
			{
				_NotifyMenu.ItemClicked += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ExitToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ExitToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ExitToolStripMenuItem_Click;
			if (_ExitToolStripMenuItem != null)
			{
				_ExitToolStripMenuItem.Click -= value2;
			}
			_ExitToolStripMenuItem = value;
			if (_ExitToolStripMenuItem != null)
			{
				_ExitToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripSeparator ToolStripSeparator1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSeparator1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSeparator1 = value;
		}
	}

	internal virtual ToolStripMenuItem ShowToolStripMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ShowToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ShowToolStripMenuItem_Click;
			if (_ShowToolStripMenuItem != null)
			{
				_ShowToolStripMenuItem.Click -= value2;
			}
			_ShowToolStripMenuItem = value;
			if (_ShowToolStripMenuItem != null)
			{
				_ShowToolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual Timer FadeTimer
	{
		[DebuggerNonUserCode]
		get
		{
			return _FadeTimer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = FadeTimer_Tick;
			if (_FadeTimer != null)
			{
				_FadeTimer.Tick -= value2;
			}
			_FadeTimer = value;
			if (_FadeTimer != null)
			{
				_FadeTimer.Tick += value2;
			}
		}
	}

	internal virtual PictureBox btnClose
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnClose;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnClose_MouseLeave;
			EventHandler value3 = btnClose_MouseHover;
			EventHandler value4 = btnClose_Click;
			if (_btnClose != null)
			{
				_btnClose.MouseLeave -= value2;
				_btnClose.MouseHover -= value3;
				_btnClose.Click -= value4;
			}
			_btnClose = value;
			if (_btnClose != null)
			{
				_btnClose.MouseLeave += value2;
				_btnClose.MouseHover += value3;
				_btnClose.Click += value4;
			}
		}
	}

	internal virtual PictureBox btnMinimize
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMinimize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMinimize_MouseLeave;
			EventHandler value3 = btnMinimize_MouseHover;
			EventHandler value4 = btnMinimize_Click;
			if (_btnMinimize != null)
			{
				_btnMinimize.MouseLeave -= value2;
				_btnMinimize.MouseHover -= value3;
				_btnMinimize.Click -= value4;
			}
			_btnMinimize = value;
			if (_btnMinimize != null)
			{
				_btnMinimize.MouseLeave += value2;
				_btnMinimize.MouseHover += value3;
				_btnMinimize.Click += value4;
			}
		}
	}

	internal virtual PictureBox picIco
	{
		[DebuggerNonUserCode]
		get
		{
			return _picIco;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = picIco_Click;
			if (_picIco != null)
			{
				_picIco.Click -= value2;
			}
			_picIco = value;
			if (_picIco != null)
			{
				_picIco.Click += value2;
			}
		}
	}

	internal virtual ComboBox comLayouts
	{
		[DebuggerNonUserCode]
		get
		{
			return _comLayouts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = comLayouts_SelectedIndexChanged;
			if (_comLayouts != null)
			{
				_comLayouts.SelectedIndexChanged -= value2;
			}
			_comLayouts = value;
			if (_comLayouts != null)
			{
				_comLayouts.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual PictureBox btnOptions
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOptions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOptions_Click;
			EventHandler value3 = btnOptions_MouseLeave;
			EventHandler value4 = btnOptions_MouseHover;
			if (_btnOptions != null)
			{
				_btnOptions.Click -= value2;
				_btnOptions.MouseLeave -= value3;
				_btnOptions.MouseHover -= value4;
			}
			_btnOptions = value;
			if (_btnOptions != null)
			{
				_btnOptions.Click += value2;
				_btnOptions.MouseLeave += value3;
				_btnOptions.MouseHover += value4;
			}
		}
	}

	internal virtual PictureBox btnLEditor
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLEditor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLEditor_MouseLeave;
			EventHandler value3 = btnLEditor_MouseHover;
			EventHandler value4 = btnLEditor_Click;
			if (_btnLEditor != null)
			{
				_btnLEditor.MouseLeave -= value2;
				_btnLEditor.MouseHover -= value3;
				_btnLEditor.Click -= value4;
			}
			_btnLEditor = value;
			if (_btnLEditor != null)
			{
				_btnLEditor.MouseLeave += value2;
				_btnLEditor.MouseHover += value3;
				_btnLEditor.Click += value4;
			}
		}
	}

	internal virtual PictureBox btnSettings
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSettings;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSettings_Click;
			EventHandler value3 = btnSettings_MouseLeave;
			EventHandler value4 = btnSettings_MouseHover;
			if (_btnSettings != null)
			{
				_btnSettings.Click -= value2;
				_btnSettings.MouseLeave -= value3;
				_btnSettings.MouseHover -= value4;
			}
			_btnSettings = value;
			if (_btnSettings != null)
			{
				_btnSettings.Click += value2;
				_btnSettings.MouseLeave += value3;
				_btnSettings.MouseHover += value4;
			}
		}
	}

	internal virtual ToolTip ToolTip
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolTip;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolTip = value;
		}
	}

	internal virtual PictureBox btnDrag
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDrag;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			MouseEventHandler value2 = btnDrag_MouseDown;
			if (_btnDrag != null)
			{
				_btnDrag.MouseDown -= value2;
			}
			_btnDrag = value;
			if (_btnDrag != null)
			{
				_btnDrag.MouseDown += value2;
			}
		}
	}

	internal virtual Timer CheckHandle
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckHandle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CheckHandle_Tick;
			if (_CheckHandle != null)
			{
				_CheckHandle.Tick -= value2;
			}
			_CheckHandle = value;
			if (_CheckHandle != null)
			{
				_CheckHandle.Tick += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmMain()
	{
		base.MouseHover += frmMain_MouseHover;
		base.FormClosing += frmMain_FormClosing;
		base.Load += frmMain_Load;
		base.MouseDown += frmMain_MouseDown;
		__ENCAddToList(this);
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	private static void __ENCAddToList(object value)
	{
		checked
		{
			lock (__ENCList)
			{
				if (__ENCList.Count == __ENCList.Capacity)
				{
					int num = 0;
					int num2 = __ENCList.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						WeakReference weakReference = __ENCList[num3];
						if (weakReference.IsAlive)
						{
							if (num3 != num)
							{
								__ENCList[num] = __ENCList[num3];
							}
							num++;
						}
						num3++;
					}
					__ENCList.RemoveRange(num, __ENCList.Count - num);
					__ENCList.Capacity = __ENCList.Count;
				}
				__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
			}
		}
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		if (disposing)
		{
			if (btnSettings != null && btnSettings.Image != null)
			{
				btnSettings.Image.Dispose();
				btnSettings.Image = null;
			}
			if (customTrayIcon != null)
			{
				customTrayIcon.Dispose();
				customTrayIcon = null;
			}
			if (customLayoutImage != null)
			{
				customLayoutImage.Dispose();
				customLayoutImage = null;
			}
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		SidecarResourceManager resources = new SidecarResourceManager(typeof(BijoyBayanno.frmMain));
		this.NotifyIcon = new System.Windows.Forms.NotifyIcon(this.components);
		this.NotifyMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.ShowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
		this.ExitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.FadeTimer = new System.Windows.Forms.Timer(this.components);
		this.btnClose = new System.Windows.Forms.PictureBox();
		this.btnMinimize = new System.Windows.Forms.PictureBox();
		this.picIco = new System.Windows.Forms.PictureBox();
		this.comLayouts = new System.Windows.Forms.ComboBox();
		this.btnOptions = new System.Windows.Forms.PictureBox();
		this.btnLEditor = new System.Windows.Forms.PictureBox();
		this.btnSettings = new System.Windows.Forms.PictureBox();
		this.ToolTip = new System.Windows.Forms.ToolTip(this.components);
		this.btnDrag = new System.Windows.Forms.PictureBox();
		this.CheckHandle = new System.Windows.Forms.Timer(this.components);
		this.NotifyMenu.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.btnClose).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.btnMinimize).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.picIco).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.btnOptions).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.btnLEditor).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.btnSettings).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.btnDrag).BeginInit();
		this.SuspendLayout();
		this.NotifyIcon.BalloonTipIcon = System.Windows.Forms.ToolTipIcon.Info;
		this.NotifyIcon.BalloonTipText = "Bijoy Bayanno :D";
		this.NotifyIcon.BalloonTipTitle = "Bijoy Bayanno";
		this.NotifyIcon.ContextMenuStrip = this.NotifyMenu;
		this.NotifyIcon.Text = "Bijoy Bayanno";
		this.NotifyMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.ShowToolStripMenuItem, this.ToolStripSeparator1, this.ExitToolStripMenuItem });
		this.NotifyMenu.Name = "NotifyMenu";
		this.NotifyMenu.ShowCheckMargin = true;
		System.Windows.Forms.ContextMenuStrip notifyMenu = this.NotifyMenu;
		System.Drawing.Size size = new System.Drawing.Size(181, 54);
		notifyMenu.Size = size;
		this.ShowToolStripMenuItem.Image = BijoyBayanno.My.Resources.Resources.show;
		this.ShowToolStripMenuItem.Name = "ShowToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem showToolStripMenuItem = this.ShowToolStripMenuItem;
		size = new System.Drawing.Size(180, 22);
		showToolStripMenuItem.Size = size;
		this.ShowToolStripMenuItem.Text = "Show as Topbar";
		this.ToolStripSeparator1.Name = "ToolStripSeparator1";
		System.Windows.Forms.ToolStripSeparator toolStripSeparator = this.ToolStripSeparator1;
		size = new System.Drawing.Size(177, 6);
		toolStripSeparator.Size = size;
		this.ExitToolStripMenuItem.Image = BijoyBayanno.My.Resources.Resources.Close2;
		this.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem";
		System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem = this.ExitToolStripMenuItem;
		size = new System.Drawing.Size(180, 22);
		exitToolStripMenuItem.Size = size;
		this.ExitToolStripMenuItem.Text = "Close";
		this.FadeTimer.Interval = 20;
		this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.btnClose.BackColor = System.Drawing.Color.Transparent;
		this.btnClose.Image = BijoyBayanno.My.Resources.Resources.Close2;
		System.Windows.Forms.PictureBox pictureBox = this.btnClose;
		System.Drawing.Point location = new System.Drawing.Point(237, 2);
		pictureBox.Location = location;
		this.btnClose.Name = "btnClose";
		System.Windows.Forms.PictureBox pictureBox2 = this.btnClose;
		size = new System.Drawing.Size(18, 18);
		pictureBox2.Size = size;
		this.btnClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.btnClose.TabIndex = 4;
		this.btnClose.TabStop = false;
		this.btnMinimize.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.btnMinimize.BackColor = System.Drawing.Color.Transparent;
		this.btnMinimize.Image = (System.Drawing.Image)resources.GetObject("btnMinimize.Image");
		System.Windows.Forms.PictureBox pictureBox3 = this.btnMinimize;
		location = new System.Drawing.Point(214, 3);
		pictureBox3.Location = location;
		this.btnMinimize.Name = "btnMinimize";
		System.Windows.Forms.PictureBox pictureBox4 = this.btnMinimize;
		size = new System.Drawing.Size(18, 18);
		pictureBox4.Size = size;
		this.btnMinimize.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.btnMinimize.TabIndex = 5;
		this.btnMinimize.TabStop = false;
		this.picIco.Image = BijoyBayanno.My.Resources.Resources.Main;
		System.Windows.Forms.PictureBox pictureBox5 = this.picIco;
		location = new System.Drawing.Point(86, 1);
		pictureBox5.Location = location;
		this.picIco.Name = "picIco";
		System.Windows.Forms.PictureBox pictureBox6 = this.picIco;
		size = new System.Drawing.Size(24, 24);
		pictureBox6.Size = size;
		this.picIco.TabIndex = 6;
		this.picIco.TabStop = false;
		this.comLayouts.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.comLayouts.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.comLayouts.CausesValidation = false;
		this.comLayouts.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.comLayouts.FormattingEnabled = true;
		this.comLayouts.ItemHeight = 15;
		System.Windows.Forms.ComboBox comboBox = this.comLayouts;
		location = new System.Drawing.Point(112, 1);
		comboBox.Location = location;
		this.comLayouts.Name = "comLayouts";
		System.Windows.Forms.ComboBox comboBox2 = this.comLayouts;
		size = new System.Drawing.Size(76, 23);
		comboBox2.Size = size;
		this.comLayouts.TabIndex = 0;
		this.comLayouts.TabStop = false;
		this.btnOptions.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.btnOptions.BackColor = System.Drawing.Color.Transparent;
		this.btnOptions.Image = BijoyBayanno.My.Resources.Resources.tools;
		this.btnOptions.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.PictureBox pictureBox7 = this.btnOptions;
		location = new System.Drawing.Point(175, 64);
		pictureBox7.Location = location;
		this.btnOptions.Name = "btnOptions";
		System.Windows.Forms.PictureBox pictureBox8 = this.btnOptions;
		size = new System.Drawing.Size(18, 18);
		pictureBox8.Size = size;
		this.btnOptions.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.btnOptions.TabIndex = 7;
		this.btnOptions.TabStop = false;
		this.btnLEditor.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.btnLEditor.BackColor = System.Drawing.Color.Transparent;
		this.btnLEditor.Image = BijoyBayanno.My.Resources.Resources.kb;
		this.btnLEditor.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.PictureBox pictureBox9 = this.btnLEditor;
		location = new System.Drawing.Point(132, 64);
		pictureBox9.Location = location;
		this.btnLEditor.Name = "btnLEditor";
		System.Windows.Forms.PictureBox pictureBox10 = this.btnLEditor;
		size = new System.Drawing.Size(18, 18);
		pictureBox10.Size = size;
		this.btnLEditor.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.btnLEditor.TabIndex = 8;
		this.btnLEditor.TabStop = false;
		this.btnSettings.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.btnSettings.BackColor = System.Drawing.Color.Transparent;
		this.btnSettings.Image = BijoyBayanno.Theme.CreateGearIcon(18);
		this.btnSettings.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.PictureBox pictureBoxSettings = this.btnSettings;
		location = new System.Drawing.Point(190, 3);
		pictureBoxSettings.Location = location;
		this.btnSettings.Name = "btnSettings";
		System.Windows.Forms.PictureBox pictureBoxSettings2 = this.btnSettings;
		size = new System.Drawing.Size(18, 18);
		pictureBoxSettings2.Size = size;
		this.btnSettings.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.btnSettings.TabIndex = 10;
		this.btnSettings.TabStop = false;
		this.ToolTip.AutoPopDelay = 5000;
		this.ToolTip.InitialDelay = 100;
		this.ToolTip.ReshowDelay = 100;
		this.btnDrag.BackColor = System.Drawing.Color.Transparent;
		this.btnDrag.Cursor = System.Windows.Forms.Cursors.SizeAll;
		this.btnDrag.Image = (System.Drawing.Image)resources.GetObject("btnDrag.Image");
		System.Windows.Forms.PictureBox pictureBox11 = this.btnDrag;
		location = new System.Drawing.Point(3, 2);
		pictureBox11.Location = location;
		this.btnDrag.Name = "btnDrag";
		System.Windows.Forms.PictureBox pictureBox12 = this.btnDrag;
		size = new System.Drawing.Size(87, 22);
		pictureBox12.Size = size;
		this.btnDrag.TabIndex = 9;
		this.btnDrag.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.DarkSlateGray;
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		size = new System.Drawing.Size(258, 25);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.btnLEditor);
		this.Controls.Add(this.btnSettings);
		this.Controls.Add(this.btnOptions);
		this.Controls.Add(this.btnMinimize);
		this.Controls.Add(this.picIco);
		this.Controls.Add(this.btnClose);
		this.Controls.Add(this.comLayouts);
		this.Controls.Add(this.btnDrag);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.Name = "frmMain";
		this.ShowInTaskbar = false;
		this.Text = "Bijoy Bayanno";
		this.TopMost = true;
		this.NotifyMenu.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.btnClose).EndInit();
		((System.ComponentModel.ISupportInitialize)this.btnMinimize).EndInit();
		((System.ComponentModel.ISupportInitialize)this.picIco).EndInit();
		((System.ComponentModel.ISupportInitialize)this.btnOptions).EndInit();
		((System.ComponentModel.ISupportInitialize)this.btnLEditor).EndInit();
		((System.ComponentModel.ISupportInitialize)this.btnSettings).EndInit();
		((System.ComponentModel.ISupportInitialize)this.btnDrag).EndInit();
		this.ResumeLayout(false);
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
	{
		NotifyIcon.Dispose();
		modKeyboard.UnhookKeyboard();
		Close();
		Dispose();
		ProjectData.EndApp();
	}

	private void NotifyIcon_MouseClick(object sender, MouseEventArgs e)
	{
		if (e != null && e.Button == MouseButtons.Left)
		{
			ToggleLayout();
		}
	}

	internal int SelectedLayoutId()
	{
		if (comLayouts.SelectedItem is LayoutComboItem item)
		{
			return item.Id;
		}
		return comLayouts.SelectedIndex - 1;
	}

	internal void SelectLayoutById(int id)
	{
		if (id < 0)
		{
			if (comLayouts.Items.Count > 0) comLayouts.SelectedIndex = 0;
			return;
		}
		for (int i = 0; i < comLayouts.Items.Count; i++)
		{
			if (comLayouts.Items[i] is LayoutComboItem item && item.Id == id)
			{
				comLayouts.SelectedIndex = i;
				return;
			}
		}
		if (comLayouts.Items.Count > 0) comLayouts.SelectedIndex = 0;
	}

	internal void RefreshEnabledLayouts()
	{
		if (modKeyboard.Layout == null || modKeyboard.Layout.Length == 0) return;
		int prevId = SelectedLayoutId();
		bool[] enabled = AppSettings.ResolveEnabledLayouts(modKeyboard.Layout.Length);

		comLayouts.BeginUpdate();
		try
		{
			comLayouts.Items.Clear();
			comLayouts.Items.Add("English");
			for (int i = 0; i < modKeyboard.Layout.Length; i++)
			{
				if (i < enabled.Length && enabled[i])
				{
					comLayouts.Items.Add(new LayoutComboItem(i, modKeyboard.Layout[i].Name));
				}
			}
		}
		finally
		{
			comLayouts.EndUpdate();
		}

		foreach (ToolStripItem item in NotifyMenu.Items)
		{
			if (item.Tag is int tag && tag >= 2)
			{
				int id = tag - 2;
				item.Visible = id >= 0 && id < enabled.Length && enabled[id];
			}
		}

		if (prevId >= 0 && prevId < enabled.Length && enabled[prevId])
		{
			SelectLayoutById(prevId);
		}
		else if (comLayouts.Items.Count > 0)
		{
			comLayouts.SelectedIndex = 0;
		}
	}

	/// <summary>Shared by the tray icon and the picture box on the top bar.</summary>
	private void ToggleLayout()
	{
		try
		{
			if (SelectedLayoutId() < 0)
			{
				int targetId = modKeyboard.defLayout - 1;
				if (targetId < 0 && comLayouts.Items.Count > 1 && comLayouts.Items[1] is LayoutComboItem first)
				{
					targetId = first.Id;
				}
				SelectLayoutById(targetId);
				int activeId = SelectedLayoutId();
				if (activeId >= 0 && activeId < modKeyboard.Layout.Length)
				{
					mHandleInfo.AddInfo(modKeyboard.GetForegroundWindow(), modKeyboard.Layout[activeId]);
				}
			}
			else
			{
				SelectLayoutById(-1);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			ProjectData.ClearProjectError();
		}
	}

	private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
	{
		// PATCH: release the global WH_KEYBOARD_LL hook before the process exits.
		modKeyboard.UnhookKeyboard();
		// PATCH: foreground layout switching is event driven; stop watching on close.
		modKeyboard.RemoveForegroundWatcher();
		Application.Idle -= ForegroundIdle;
		if (_updateTimer != null) { _updateTimer.Stop(); _updateTimer.Dispose(); _updateTimer = null; }
		try
		{
			MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "ApplicationMode", modKeyboard.AM);
			MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "TrayMode", myFunctions.TrayMode);
			MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "DefaultLayout", modKeyboard.defLayout);
			MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "Position", Left);
			MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "LAM", CheckHandle.Enabled);
			if (License.IsActivated()) { MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "Password", myFunctions.Password); }
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void ForegroundIdle(object sender, EventArgs e)
	{
		try
		{
			IntPtr hwnd;
			while ((hwnd = modKeyboard.TakeForegroundHwnd()) != IntPtr.Zero)
			{
				int id = modKeyboard.ForegroundLayoutId(hwnd);
				modKeyboard.ApplyingForeground = true;
				int target = id >= 0 ? id : (modKeyboard.ManualLayout >= 0 ? modKeyboard.ManualLayout - 1 : modKeyboard.defLayout - 1);
				SelectLayoutById(target);
				modKeyboard.ApplyingForeground = false;
			}
		}
		catch (Exception)
		{
		}
	}

	private void CreateRoundedBar()
	{
		try
		{
			const int r = 8;
			using (System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath())
			{
				path.AddArc(0, 0, r * 2, r * 2, 180, 90);
				path.AddArc(Width - r * 2, 0, r * 2, r * 2, 270, 90);
				path.AddArc(Width - r * 2, Height - r * 2, r * 2, r * 2, 0, 90);
				path.AddArc(0, Height - r * 2, r * 2, r * 2, 90, 90);
				path.CloseFigure();
				Region = new System.Drawing.Region(path);
			}
		}
		catch (Exception) { }
	}

	private void frmMain_Load(object sender, EventArgs e)
	{
		CreateRoundedBar();
		Application.Idle += ForegroundIdle; // event-driven layout switching: consume foreground HWND without polling GetForegroundWindow
		Theme.Apply(this);
		ToolTip.SetToolTip(btnLEditor, "Keyboard Layout Editor...");
		ToolTip.SetToolTip(btnOptions, "Options...");
		ToolTip.SetToolTip(btnSettings, "Settings / Options...");
		ToolTip.SetToolTip(btnMinimize, "Goto SysTray");
		ToolTip.SetToolTip(btnClose, "Exit BijoyBayanno");
		try
		{
			MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "ApplicationMode", modKeyboard.AM);
			if (License.IsActivated()) { MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "Password", myFunctions.Password); }
			MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "TrayMode", myFunctions.TrayMode);
			MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "DefaultLayout", modKeyboard.defLayout);
			MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "Position", Left);
			MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "LAM", CheckHandle.Enabled);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		MyProject.Forms.frmSplash.Hide();
		comLayouts.Items.Add("English");
		comLayouts.SelectedIndex = 0;
		ToolStripSeparator value = new ToolStripSeparator();
		ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
		toolStripMenuItem.Text = "English";
		toolStripMenuItem.Image = Resources.Main16;
		toolStripMenuItem.Tag = 1;
		toolStripMenuItem.CheckState = CheckState.Checked;
		NotifyMenu.Items.Insert(0, value);
		NotifyMenu.Items.Insert(0, toolStripMenuItem);
		modFindLayouts.Find();
		if (!AppSettings.Onboarded)
		{
			using (Welcome welcome = new Welcome())
			{
				welcome.ShowDialog(this);
			}
			Theme.Apply(this);
		}
		RefreshEnabledLayouts();
		Top = 0;
		Height = 26;
		// PATCH: event-driven foreground layout switching replaces the polling timer.
		try
		{
			int remembered = modKeyboard.ForegroundLayoutId(new IntPtr(modKeyboard.GetForegroundWindow()));
			if (remembered >= 0 && remembered < modKeyboard.Layout.Length)
			{
				SelectLayoutById(remembered);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			ProjectData.ClearProjectError();
		}
		// OPT-IN: the hook can be turned off in Options; default keeps original behavior.
		if (AppSettings.HookEnabled)
		{
			modKeyboard.HookKeyboard();
		}
		modKeyboard.InstallForegroundWatcher();
		ConversionLogger.Refresh();
		StartUpdateChecks();
		Focus();
	}

	private void ShowToolStripMenuItem_Click(object sender, EventArgs e)
	{
		Visible = true;
		FadeStatus = false;
		FadeTimer.Enabled = true;
		myFunctions.TrayMode = false;
		Focus();
	}

	private void FadeTimer_Tick(object sender, EventArgs e)
	{
		try
		{
			if (FadeStatus)
			{
				if (Opacity > 0.0)
				{
					Opacity -= 0.01;
				}
				else
				{
					FadeTimer.Enabled = false;
					Visible = false;
					NotifyIcon.Visible = true;
				}
			}
			else if (Opacity < 1.0)
			{
				Opacity += 0.01;
			}
			else
			{
				FadeTimer.Enabled = false;
				NotifyIcon.Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			ProjectData.ClearProjectError();
		}
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		FadeStatus = true;
		FadeTimer.Enabled = true;
		while (FadeTimer.Enabled)
		{
			Application.DoEvents();
		}
		ExitToolStripMenuItem.PerformClick();
	}

	private void btnMinimize_Click(object sender, EventArgs e)
	{
		// Make the tray transition visible: start fully opaque and show the tray icon first.
		Opacity = 1.0;
		NotifyIcon.Visible = true;
		FadeStatus = true;
		FadeTimer.Enabled = true;
		myFunctions.TrayMode = true;
	}

	private void btnMinimize_MouseHover(object sender, EventArgs e)
	{
		btnMinimize.Width = 22;
		btnMinimize.Height = 22;
	}

	private void btnMinimize_MouseLeave(object sender, EventArgs e)
	{
		btnMinimize.Width = 18;
		btnMinimize.Height = 18;
	}

	private void btnOptions_MouseHover(object sender, EventArgs e)
	{
		btnOptions.Width = 20;
		btnOptions.Height = 20;
	}

	private void btnOptions_MouseLeave(object sender, EventArgs e)
	{
		btnOptions.Width = 18;
		btnOptions.Height = 18;
	}

	private void btnClose_MouseHover(object sender, EventArgs e)
	{
		btnClose.Width = 22;
		btnClose.Height = 22;
	}

	private void btnClose_MouseLeave(object sender, EventArgs e)
	{
		btnClose.Width = 18;
		btnClose.Height = 18;
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private void SetFallbackIcon()
	{
		if (customTrayIcon != null)
		{
			customTrayIcon.Dispose();
			customTrayIcon = null;
		}
		NotifyIcon.Icon = Resources.BanN;
		if (customLayoutImage != null)
		{
			customLayoutImage.Dispose();
			customLayoutImage = null;
		}
		picIco.Image = Resources.Main;
	}

	private void comLayouts_SelectedIndexChanged(object sender, EventArgs e)
	{
		checked
		{
			int layoutId = SelectedLayoutId();
			if (!modKeyboard.ApplyingForeground)
			{
				modKeyboard.ManualLayout = layoutId + 1;
				try { mHandleInfo.RemoveInfo(modKeyboard.GetForegroundWindow()); } catch (Exception) { }
			}
			modKeyboard.curLayout = layoutId;
			if (modKeyboard.curLayout != -1)
			{
				string iconPath = myFunctions.VerifyPath(MyProject.Application.Info.DirectoryPath) + "Icons\\" + modKeyboard.Layout[modKeyboard.curLayout].IconName + ".ico";
				try
				{
					Icon nextTrayIcon = new Icon(iconPath, 16, 16);
					Icon previousTrayIcon = customTrayIcon;
					NotifyIcon.Icon = nextTrayIcon;
					customTrayIcon = nextTrayIcon;
					if (previousTrayIcon != null)
					{
						previousTrayIcon.Dispose();
					}
					using (Icon largeIcon = new Icon(iconPath, 24, 24))
					{
						Image previousImage = customLayoutImage;
						customLayoutImage = largeIcon.ToBitmap();
						picIco.Image = customLayoutImage;
						if (previousImage != null)
						{
							previousImage.Dispose();
						}
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					SetFallbackIcon();
				if (modKeyboard.defLayout >= 1 && modKeyboard.defLayout <= modKeyboard.Layout.Length) { mHandleInfo.AddInfo(modKeyboard.GetForegroundWindow(), modKeyboard.Layout[modKeyboard.defLayout - 1]); }
					ProjectData.ClearProjectError();
				}
			}
			else
			{
				SetFallbackIcon();
			}
			if (SelectedLayoutId() >= 0)
			{
				modKeyboard.defLayout = SelectedLayoutId() + 1;
			}
			foreach (ToolStripItem item in NotifyMenu.Items)
			{
				if (item.Tag != null && item is ToolStripMenuItem menuItem)
				{
					menuItem.Checked = Operators.ConditionalCompareObjectEqual(item.Tag, SelectedLayoutId() + 2, TextCompare: false);
				}
			}
		}
	}

	private void NotifyMenu_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
	{
		if (Operators.ConditionalCompareObjectNotEqual(e.ClickedItem.Tag, null, TextCompare: false))
		{
			SelectLayoutById(Conversions.ToInteger(Operators.SubtractObject(e.ClickedItem.Tag, 2)));
		}
	}

	private void frmMain_MouseDown(object sender, MouseEventArgs e)
	{
		Select();
	}

	private void OptionToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmOptions.ShowDialog();
	}

	private void btnOptions_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmOptions.Show();
	}

	private void picIco_Click(object sender, EventArgs e)
	{
		ToggleLayout();
	}

	private void LayoutEditorToolStripMenuItem_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmLayoutCreator.Show();
	}

	private void btnLEditor_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmLayoutCreator.Show();
	}

	private void btnSettings_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmOptions.Show();
	}

	private void btnSettings_MouseHover(object sender, EventArgs e)
	{
		btnSettings.Width = 20;
		btnSettings.Height = 20;
	}

	private void btnSettings_MouseLeave(object sender, EventArgs e)
	{
		btnSettings.Width = 18;
		btnSettings.Height = 18;
	}

	private void btnLEditor_MouseHover(object sender, EventArgs e)
	{
		btnLEditor.Width = 20;
		btnLEditor.Height = 20;
	}

	private void btnLEditor_MouseLeave(object sender, EventArgs e)
	{
		btnLEditor.Width = 18;
		btnLEditor.Height = 18;
	}

	private void frmMain_MouseHover(object sender, EventArgs e)
	{
		Select();
		Focus();
	}

	private void btnDrag_MouseDown(object sender, MouseEventArgs e)
	{
		myFunctions.Drag(this);
	}

	private void CheckHandle_Tick(object sender, EventArgs e)
	{
		// PATCH: polling removed. Foreground layout changes are handled by the
		// event-driven watcher installed in frmMain_Load; the Timer control is
		// kept only so existing LAM registry code and the Designer stay untouched.
	}

	private System.Windows.Forms.Timer _updateTimer;
	private string _promptedUpdateTag;
	private bool _checkingUpdate;

	private void StartUpdateChecks()
	{
		if (!string.IsNullOrEmpty(AppSettings.PendingWhatsNewTag))
		{
			AppSettings.PendingWhatsNewTag = "";
			UpdateDialog.Show(this, true);
		}
		CheckForUpdatesAsync();
		_updateTimer = new System.Windows.Forms.Timer { Interval = 5 * 60 * 1000 };
		_updateTimer.Tick += (s, e) => CheckForUpdatesAsync();
		_updateTimer.Start();
	}

	/// <summary>
	/// Checks GitHub on launch and every 5 minutes when AutoUpdate is enabled.
	/// Runs off the UI thread so it never blocks typing or startup.
	/// </summary>
	private void CheckForUpdatesAsync()
	{
		if (_checkingUpdate || !AppSettings.AutoUpdate)
		{
			return;
		}
		_checkingUpdate = true;
		System.Threading.Tasks.Task.Run(() =>
		{
			try
			{
				ReleaseInfo info;
				if (!Updater.TryFetch(out info) || info == null || !Updater.IsNewer(info))
				{
					return;
				}
				if (IsDisposed || !IsHandleCreated)
				{
					return;
				}
				BeginInvoke((Action)(() =>
				{
					if (IsDisposed || string.Equals(_promptedUpdateTag, info.Tag, StringComparison.Ordinal))
					{
						return;
					}
					_promptedUpdateTag = info.Tag;
					UpdateDialog.Show(this, false);
				}));
			}
			catch (Exception)
			{
			}
			finally
			{
				_checkingUpdate = false;
			}
		});
	}

	private void NotifyIcon_MouseDoubleClick(object sender, MouseEventArgs e)
	{
	}
}
