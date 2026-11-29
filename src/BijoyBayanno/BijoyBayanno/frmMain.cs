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

	[AccessedThroughProperty("ToolTip")]
	private ToolTip _ToolTip;

	[AccessedThroughProperty("btnDrag")]
	private PictureBox _btnDrag;

	[AccessedThroughProperty("CheckHandle")]
	private Timer _CheckHandle;

	private bool FadeStatus;

	private int lastHandle;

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
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BijoyBayanno.frmMain));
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
		this.ToolTip = new System.Windows.Forms.ToolTip(this.components);
		this.btnDrag = new System.Windows.Forms.PictureBox();
		this.CheckHandle = new System.Windows.Forms.Timer(this.components);
		this.NotifyMenu.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.btnClose).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.btnMinimize).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.picIco).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.btnOptions).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.btnLEditor).BeginInit();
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
		this.FadeTimer.Interval = 10;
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
		size = new System.Drawing.Size(97, 23);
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
		try
		{
			if (e.Button == MouseButtons.Left)
			{
				if (comLayouts.SelectedIndex == 0)
				{
					comLayouts.SelectedIndex = modKeyboard.defLayout;
					mHandleInfo.AddInfo(modKeyboard.GetForegroundWindow(), modKeyboard.Layout[modKeyboard.defLayout]);
				}
				else
				{
					comLayouts.SelectedIndex = 0;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
	{
		// PATCH: release the global WH_KEYBOARD_LL hook before the process exits.
		modKeyboard.UnhookKeyboard();
		try
		{
			MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "ApplicationMode", modKeyboard.AM);
			MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "TrayMode", myFunctions.TrayMode);
			MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "DefaultLayout", modKeyboard.defLayout);
			MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "Position", Left);
			MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "LAM", CheckHandle.Enabled);
			MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "Password", myFunctions.Password);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmMain_Load(object sender, EventArgs e)
	{
		ToolTip.SetToolTip(btnLEditor, "Keyboard Layout Editor...");
		ToolTip.SetToolTip(btnOptions, "Options...");
		ToolTip.SetToolTip(btnMinimize, "Goto SysTray");
		ToolTip.SetToolTip(btnClose, "Exit BijoyBayanno");
		try
		{
			MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "ApplicationMode", modKeyboard.AM);
			MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "Password", myFunctions.Password);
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
		Top = 0;
		Height = 26;
		modKeyboard.HookKeyboard();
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
		int try0001_dispatch = -1;
		int num3 = default(int);
		int num2 = default(int);
		int num = default(int);
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0001_dispatch)
				{
				default:
					ProjectData.ClearProjectError();
					num3 = -2;
					goto IL_0009;
				case 324:
					{
						num2 = num;
						switch ((num3 <= -2) ? 1 : num3)
						{
						case 1:
							break;
						default:
							goto end_IL_0001;
						}
						int num4 = num2 + 1;
						num2 = 0;
						switch (num4)
						{
						case 1:
							break;
						case 2:
							goto IL_0009;
						case 3:
							goto IL_0015;
						case 4:
							goto IL_002e;
						case 6:
							goto IL_0049;
						case 7:
							goto IL_004c;
						case 8:
							goto IL_005b;
						case 9:
							goto IL_0065;
						case 12:
							goto IL_0078;
						case 13:
							goto IL_007c;
						case 14:
							goto IL_0096;
						case 16:
							goto IL_00b2;
						case 17:
							goto IL_00b6;
						case 18:
							goto end_IL_0001_2;
						default:
							goto end_IL_0001;
						case 5:
						case 10:
						case 11:
						case 15:
						case 19:
						case 20:
						case 21:
							goto end_IL_0001_3;
						}
						goto default;
					}
					IL_0096:
					num = 14;
					Opacity += 0.01;
					goto end_IL_0001_3;
					IL_00b2:
					num = 16;
					goto IL_00b6;
					IL_007c:
					num = 13;
					if (Opacity < 1.0)
					{
						goto IL_0096;
					}
					goto IL_00b2;
					IL_00b6:
					num = 17;
					FadeTimer.Enabled = false;
					break;
					IL_0009:
					num = 2;
					if (FadeStatus)
					{
						goto IL_0015;
					}
					goto IL_0078;
					IL_0015:
					num = 3;
					if (Opacity > 0.0)
					{
						goto IL_002e;
					}
					goto IL_0049;
					IL_002e:
					num = 4;
					Opacity -= 0.01;
					goto end_IL_0001_3;
					IL_0049:
					num = 6;
					goto IL_004c;
					IL_004c:
					num = 7;
					FadeTimer.Enabled = false;
					goto IL_005b;
					IL_005b:
					num = 8;
					Visible = false;
					goto IL_0065;
					IL_0065:
					num = 9;
					NotifyIcon.Visible = true;
					goto end_IL_0001_3;
					IL_0078:
					num = 12;
					goto IL_007c;
					end_IL_0001_2:
					break;
				}
				num = 18;
				NotifyIcon.Visible = false;
				break;
				end_IL_0001:;
			}
			catch (Exception obj) when (num3 != 0 && num2 == 0)
			{
				ProjectData.SetProjectError((Exception)obj);
				try0001_dispatch = 324;
				continue;
			}
			throw ProjectData.CreateProjectError(-2146828237);
			continue;
			end_IL_0001_3:
			break;
		}
		if (num2 != 0)
		{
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
	private void comLayouts_SelectedIndexChanged(object sender, EventArgs e)
	{
		checked
		{
			modKeyboard.curLayout = comLayouts.SelectedIndex - 1;
			if (modKeyboard.curLayout != -1)
			{
				string text = myFunctions.VerifyPath(MyProject.Application.Info.DirectoryPath);
				text += "Icons\\";
				try
				{
					Icon icon = new Icon(text + modKeyboard.Layout[modKeyboard.curLayout].IconName + ".ico", 16, 16);
					NotifyIcon.Icon = icon;
					icon = new Icon(text + modKeyboard.Layout[modKeyboard.curLayout].IconName + ".ico", 24, 24);
					picIco.Image = icon.ToBitmap();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					NotifyIcon.Icon = Resources.BanN;
					picIco.Image = Resources.Main;
					mHandleInfo.AddInfo(modKeyboard.GetForegroundWindow(), modKeyboard.Layout[modKeyboard.defLayout]);
					ProjectData.ClearProjectError();
				}
			}
			else
			{
				NotifyIcon.Icon = Resources.BanN;
				picIco.Image = Resources.Main;
			}
			if (comLayouts.SelectedIndex != 0)
			{
				modKeyboard.defLayout = comLayouts.SelectedIndex;
			}
			foreach (ToolStripItem item in NotifyMenu.Items)
			{
				if ((Operators.ConditionalCompareObjectNotEqual(item.Tag, null, TextCompare: false) && item is ToolStripMenuItem) ? true : false)
				{
					if (Operators.ConditionalCompareObjectEqual(item.Tag, comLayouts.SelectedIndex + 1, TextCompare: false))
					{
						((ToolStripMenuItem)item).Checked = true;
					}
					else
					{
						((ToolStripMenuItem)item).Checked = false;
					}
				}
			}
		}
	}

	private void NotifyMenu_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
	{
		if (Operators.ConditionalCompareObjectNotEqual(e.ClickedItem.Tag, null, TextCompare: false))
		{
			comLayouts.SelectedIndex = Conversions.ToInteger(Operators.SubtractObject(e.ClickedItem.Tag, 1));
		}
	}

	private void frmMain_MouseDown(object sender, MouseEventArgs e)
	{
		Select();
	}

	private void OptionToolStripMenuItem_Click(object sender, EventArgs e)
	{
		int try0001_dispatch = -1;
		int num3 = default(int);
		int num2 = default(int);
		int num = default(int);
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0001_dispatch)
				{
				default:
					ProjectData.ClearProjectError();
					num3 = -2;
					break;
				case 60:
					{
						num2 = num;
						switch ((num3 <= -2) ? 1 : num3)
						{
						case 1:
							break;
						default:
							goto end_IL_0001;
						}
						int num4 = num2 + 1;
						num2 = 0;
						switch (num4)
						{
						case 1:
							break;
						case 2:
							goto end_IL_0001_2;
						default:
							goto end_IL_0001;
						case 3:
							goto end_IL_0001_3;
						}
						goto default;
					}
					end_IL_0001_2:
					break;
				}
				num = 2;
				MyProject.Forms.frmOptions.ShowDialog();
				break;
				end_IL_0001:;
			}
			catch (Exception obj) when (num3 != 0 && num2 == 0)
			{
				ProjectData.SetProjectError((Exception)obj);
				try0001_dispatch = 60;
				continue;
			}
			throw ProjectData.CreateProjectError(-2146828237);
			continue;
			end_IL_0001_3:
			break;
		}
		if (num2 != 0)
		{
			ProjectData.ClearProjectError();
		}
	}

	private void btnOptions_Click(object sender, EventArgs e)
	{
		int try0001_dispatch = -1;
		int num2 = default(int);
		int num = default(int);
		int num3 = default(int);
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0001_dispatch)
				{
				case 38:
					num2 = num;
					switch ((num3 <= -2) ? 1 : num3)
					{
					case 1:
					{
						int num4 = num2 + 1;
						num2 = 0;
						switch (num4)
						{
						case 1:
							break;
						default:
							goto end_IL_0001;
						case 2:
							goto end_IL_0001_2;
						}
						break;
					}
					default:
						goto end_IL_0001;
					}
					break;
				}
				ProjectData.ClearProjectError();
				num3 = -2;
				break;
				end_IL_0001:;
			}
			catch (Exception obj) when (num3 != 0 && num2 == 0)
			{
				ProjectData.SetProjectError((Exception)obj);
				try0001_dispatch = 38;
				continue;
			}
			throw ProjectData.CreateProjectError(-2146828237);
			continue;
			end_IL_0001_2:
			break;
		}
		if (num2 != 0)
		{
			ProjectData.ClearProjectError();
		}
	}

	private void picIco_Click(object sender, EventArgs e)
	{
		int try0001_dispatch = -1;
		int num3 = default(int);
		int num2 = default(int);
		int num = default(int);
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0001_dispatch)
				{
				default:
					ProjectData.ClearProjectError();
					num3 = -2;
					break;
				case 63:
					{
						num2 = num;
						switch ((num3 <= -2) ? 1 : num3)
						{
						case 1:
							break;
						default:
							goto end_IL_0001;
						}
						int num4 = num2 + 1;
						num2 = 0;
						switch (num4)
						{
						case 1:
							break;
						case 2:
							goto end_IL_0001_2;
						default:
							goto end_IL_0001;
						case 3:
							goto end_IL_0001_3;
						}
						goto default;
					}
					end_IL_0001_2:
					break;
				}
				num = 2;
				NotifyIcon_MouseClick(RuntimeHelpers.GetObjectValue(sender), (MouseEventArgs)e);
				break;
				end_IL_0001:;
			}
			catch (Exception obj) when (num3 != 0 && num2 == 0)
			{
				ProjectData.SetProjectError((Exception)obj);
				try0001_dispatch = 63;
				continue;
			}
			throw ProjectData.CreateProjectError(-2146828237);
			continue;
			end_IL_0001_3:
			break;
		}
		if (num2 != 0)
		{
			ProjectData.ClearProjectError();
		}
	}

	private void LayoutEditorToolStripMenuItem_Click(object sender, EventArgs e)
	{
		int try0001_dispatch = -1;
		int num3 = default(int);
		int num2 = default(int);
		int num = default(int);
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0001_dispatch)
				{
				default:
					ProjectData.ClearProjectError();
					num3 = -2;
					break;
				case 60:
					{
						num2 = num;
						switch ((num3 <= -2) ? 1 : num3)
						{
						case 1:
							break;
						default:
							goto end_IL_0001;
						}
						int num4 = num2 + 1;
						num2 = 0;
						switch (num4)
						{
						case 1:
							break;
						case 2:
							goto end_IL_0001_2;
						default:
							goto end_IL_0001;
						case 3:
							goto end_IL_0001_3;
						}
						goto default;
					}
					end_IL_0001_2:
					break;
				}
				num = 2;
				MyProject.Forms.frmLayoutCreator.Show();
				break;
				end_IL_0001:;
			}
			catch (Exception obj) when (num3 != 0 && num2 == 0)
			{
				ProjectData.SetProjectError((Exception)obj);
				try0001_dispatch = 60;
				continue;
			}
			throw ProjectData.CreateProjectError(-2146828237);
			continue;
			end_IL_0001_3:
			break;
		}
		if (num2 != 0)
		{
			ProjectData.ClearProjectError();
		}
	}

	private void btnLEditor_Click(object sender, EventArgs e)
	{
		int try0001_dispatch = -1;
		int num3 = default(int);
		int num2 = default(int);
		int num = default(int);
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0001_dispatch)
				{
				default:
					ProjectData.ClearProjectError();
					num3 = -2;
					break;
				case 60:
					{
						num2 = num;
						switch ((num3 <= -2) ? 1 : num3)
						{
						case 1:
							break;
						default:
							goto end_IL_0001;
						}
						int num4 = num2 + 1;
						num2 = 0;
						switch (num4)
						{
						case 1:
							break;
						case 2:
							goto end_IL_0001_2;
						default:
							goto end_IL_0001;
						case 3:
							goto end_IL_0001_3;
						}
						goto default;
					}
					end_IL_0001_2:
					break;
				}
				num = 2;
				MyProject.Forms.frmLayoutCreator.Show();
				break;
				end_IL_0001:;
			}
			catch (Exception obj) when (num3 != 0 && num2 == 0)
			{
				ProjectData.SetProjectError((Exception)obj);
				try0001_dispatch = 60;
				continue;
			}
			throw ProjectData.CreateProjectError(-2146828237);
			continue;
			end_IL_0001_3:
			break;
		}
		if (num2 != 0)
		{
			ProjectData.ClearProjectError();
		}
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
		int foregroundWindow = modKeyboard.GetForegroundWindow();
		if (lastHandle != foregroundWindow)
		{
			try
			{
				comLayouts.SelectedIndex = checked(mHandleInfo.FindInfo(modKeyboard.GetForegroundWindow()).ID + 1);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				comLayouts.SelectedIndex = 0;
				ProjectData.ClearProjectError();
			}
			lastHandle = foregroundWindow;
		}
	}

	private void NotifyIcon_MouseDoubleClick(object sender, MouseEventArgs e)
	{
	}
}
