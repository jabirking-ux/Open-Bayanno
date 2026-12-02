using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using BijoyBayanno.My;
using BijoyBayanno.My.Resources;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace BijoyBayanno;

[DesignerGenerated]
public class frmOptions : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TableLayoutPanel1")]
	private TableLayoutPanel _TableLayoutPanel1;

	[AccessedThroughProperty("OK_Button")]
	private Button _OK_Button;

	[AccessedThroughProperty("Cancel_Button")]
	private Button _Cancel_Button;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("btnLayout")]
	private Button _btnLayout;

	[AccessedThroughProperty("chkStart")]
	private CheckBox _chkStart;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("rWindow")]
	private RadioButton _rWindow;

	[AccessedThroughProperty("rGlobal")]
	private RadioButton _rGlobal;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("rAM3")]
	private RadioButton _rAM3;

	[AccessedThroughProperty("rAM2")]
	private RadioButton _rAM2;

	[AccessedThroughProperty("rAM1")]
	private RadioButton _rAM1;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("PictureBox2")]
	private PictureBox _PictureBox2;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("comKey")]
	private ComboBox _comKey;

	[AccessedThroughProperty("chkShift")]
	private CheckBox _chkShift;

	[AccessedThroughProperty("chkCtrl")]
	private CheckBox _chkCtrl;

	[AccessedThroughProperty("chkAlt")]
	private CheckBox _chkAlt;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("comLayouts")]
	private ComboBox _comLayouts;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("lblTheme")]
	private Label _lblTheme;

	[AccessedThroughProperty("cboTheme")]
	private ComboBox _cboTheme;

	private clsLayouts WorkLay;

	private bool _themeLoading;

	// OPT-IN settings controls are built in code so the existing Designer layout stays intact.
	private CheckBox chkHookEnabled;
	private CheckBox chkAutoUpdate;
	private CheckBox chkDebugLog;
	private Label lblUpdateInterval;
	private ComboBox cboUpdateInterval;
	private Button btnCheckUpdates;
	private Button btnWhatsNew;
	private Button btnSetupWizard;
	private Button btnResetSettings;
	private Button btnRemoveLicense;

	internal virtual TableLayoutPanel TableLayoutPanel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TableLayoutPanel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TableLayoutPanel1 = value;
		}
	}

	internal virtual Button OK_Button
	{
		[DebuggerNonUserCode]
		get
		{
			return _OK_Button;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OK_Button_Click;
			if (_OK_Button != null)
			{
				_OK_Button.Click -= value2;
			}
			_OK_Button = value;
			if (_OK_Button != null)
			{
				_OK_Button.Click += value2;
			}
		}
	}

	internal virtual Button Cancel_Button
	{
		[DebuggerNonUserCode]
		get
		{
			return _Cancel_Button;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Cancel_Button_Click;
			if (_Cancel_Button != null)
			{
				_Cancel_Button.Click -= value2;
			}
			_Cancel_Button = value;
			if (_Cancel_Button != null)
			{
				_Cancel_Button.Click += value2;
			}
		}
	}

	internal virtual TabControl TabControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabControl1 = value;
		}
	}

	internal virtual TabPage TabPage1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage1 = value;
		}
	}

	internal virtual TabPage TabPage2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage2 = value;
		}
	}

	internal virtual Button btnLayout
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLayout;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLayout_Click;
			if (_btnLayout != null)
			{
				_btnLayout.Click -= value2;
			}
			_btnLayout = value;
			if (_btnLayout != null)
			{
				_btnLayout.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkStart
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkStart;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkStart = value;
		}
	}

	internal virtual GroupBox GroupBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox1 = value;
		}
	}

	internal virtual RadioButton rWindow
	{
		[DebuggerNonUserCode]
		get
		{
			return _rWindow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rWindow = value;
		}
	}

	internal virtual RadioButton rGlobal
	{
		[DebuggerNonUserCode]
		get
		{
			return _rGlobal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rGlobal = value;
		}
	}

	internal virtual GroupBox GroupBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox2 = value;
		}
	}

	internal virtual RadioButton rAM3
	{
		[DebuggerNonUserCode]
		get
		{
			return _rAM3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rAM3 = value;
		}
	}

	internal virtual RadioButton rAM2
	{
		[DebuggerNonUserCode]
		get
		{
			return _rAM2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rAM2 = value;
		}
	}

	internal virtual RadioButton rAM1
	{
		[DebuggerNonUserCode]
		get
		{
			return _rAM1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rAM1 = value;
		}
	}

	internal virtual PictureBox PictureBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PictureBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PictureBox1 = value;
		}
	}

	internal virtual PictureBox PictureBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _PictureBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PictureBox2 = value;
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
		}
	}

	internal virtual ComboBox comKey
	{
		[DebuggerNonUserCode]
		get
		{
			return _comKey;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_comKey = value;
		}
	}

	internal virtual CheckBox chkShift
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShift;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkShift = value;
		}
	}

	internal virtual CheckBox chkCtrl
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCtrl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkCtrl_CheckedChanged;
			if (_chkCtrl != null)
			{
				_chkCtrl.CheckedChanged -= value2;
			}
			_chkCtrl = value;
			if (_chkCtrl != null)
			{
				_chkCtrl.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkAlt
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAlt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkAlt_CheckedChanged;
			if (_chkAlt != null)
			{
				_chkAlt.CheckedChanged -= value2;
			}
			_chkAlt = value;
			if (_chkAlt != null)
			{
				_chkAlt.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual Label Label2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label2 = value;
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
			MouseEventHandler value3 = comLayouts_MouseClick;
			if (_comLayouts != null)
			{
				_comLayouts.SelectedIndexChanged -= value2;
				_comLayouts.MouseClick -= value3;
			}
			_comLayouts = value;
			if (_comLayouts != null)
			{
				_comLayouts.SelectedIndexChanged += value2;
				_comLayouts.MouseClick += value3;
			}
		}
	}

	internal virtual Label Label1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual Label lblTheme
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTheme;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTheme = value;
		}
	}

	internal virtual ComboBox cboTheme
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboTheme;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboTheme = value;
		}
	}

	[DebuggerNonUserCode]
	public frmOptions()
	{
		base.Load += frmSettings_Load;
		__ENCAddToList(this);
		InitializeComponent();
		BuildAdvancedSettings();
		cboTheme.SelectedIndexChanged += cboTheme_SelectedIndexChanged;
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
		SidecarResourceManager resources = new SidecarResourceManager(typeof(BijoyBayanno.frmOptions));
		this.TableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.btnLayout = new System.Windows.Forms.Button();
		this.Cancel_Button = new System.Windows.Forms.Button();
		this.OK_Button = new System.Windows.Forms.Button();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.PictureBox2 = new System.Windows.Forms.PictureBox();
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.rAM3 = new System.Windows.Forms.RadioButton();
		this.rAM2 = new System.Windows.Forms.RadioButton();
		this.rAM1 = new System.Windows.Forms.RadioButton();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.rWindow = new System.Windows.Forms.RadioButton();
		this.rGlobal = new System.Windows.Forms.RadioButton();
		this.chkStart = new System.Windows.Forms.CheckBox();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.comLayouts = new System.Windows.Forms.ComboBox();
		this.comKey = new System.Windows.Forms.ComboBox();
		this.chkShift = new System.Windows.Forms.CheckBox();
		this.chkCtrl = new System.Windows.Forms.CheckBox();
		this.chkAlt = new System.Windows.Forms.CheckBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.lblTheme = new System.Windows.Forms.Label();
		this.cboTheme = new System.Windows.Forms.ComboBox();
		this.TableLayoutPanel1.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.TabPage2.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.SuspendLayout();
		this.TableLayoutPanel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.TableLayoutPanel1.ColumnCount = 3;
		this.TableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 52.53731f));
		this.TableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23.58209f));
		this.TableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23.58209f));
		this.TableLayoutPanel1.Controls.Add(this.btnLayout, 0, 0);
		this.TableLayoutPanel1.Controls.Add(this.Cancel_Button, 2, 0);
		this.TableLayoutPanel1.Controls.Add(this.OK_Button, 1, 0);
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel = this.TableLayoutPanel1;
		System.Drawing.Point location = new System.Drawing.Point(9, 562);
		tableLayoutPanel.Location = location;
		this.TableLayoutPanel1.Name = "TableLayoutPanel1";
		this.TableLayoutPanel1.RowCount = 1;
		this.TableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel2 = this.TableLayoutPanel1;
		System.Drawing.Size size = new System.Drawing.Size(335, 29);
		tableLayoutPanel2.Size = size;
		this.TableLayoutPanel1.TabIndex = 0;
		this.btnLayout.Image = BijoyBayanno.My.Resources.Resources.kb;
		this.btnLayout.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Windows.Forms.Button button = this.btnLayout;
		location = new System.Drawing.Point(3, 3);
		button.Location = location;
		this.btnLayout.Name = "btnLayout";
		System.Windows.Forms.Button button2 = this.btnLayout;
		size = new System.Drawing.Size(145, 23);
		button2.Size = size;
		this.btnLayout.TabIndex = 2;
		this.btnLayout.Text = " Layout Creator/Editor...";
		this.btnLayout.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.btnLayout.UseVisualStyleBackColor = true;
		this.Cancel_Button.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.Cancel_Button.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button cancel_Button = this.Cancel_Button;
		location = new System.Drawing.Point(261, 3);
		cancel_Button.Location = location;
		this.Cancel_Button.Name = "Cancel_Button";
		System.Windows.Forms.Button cancel_Button2 = this.Cancel_Button;
		size = new System.Drawing.Size(67, 23);
		cancel_Button2.Size = size;
		this.Cancel_Button.TabIndex = 1;
		this.Cancel_Button.Text = "Cancel";
		this.OK_Button.Anchor = System.Windows.Forms.AnchorStyles.None;
		System.Windows.Forms.Button oK_Button = this.OK_Button;
		location = new System.Drawing.Point(182, 3);
		oK_Button.Location = location;
		this.OK_Button.Name = "OK_Button";
		System.Windows.Forms.Button oK_Button2 = this.OK_Button;
		size = new System.Drawing.Size(67, 23);
		oK_Button2.Size = size;
		this.OK_Button.TabIndex = 0;
		this.OK_Button.Text = "OK";
		this.TabControl1.Controls.Add(this.TabPage1);
		this.TabControl1.Controls.Add(this.TabPage2);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(9, 12);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(335, 544);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 1;
		this.TabPage1.Controls.Add(this.GroupBox2);
		this.TabPage1.Controls.Add(this.GroupBox1);
		this.TabPage1.Controls.Add(this.chkStart);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(327, 479);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "General";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.PictureBox2);
		this.GroupBox2.Controls.Add(this.PictureBox1);
		this.GroupBox2.Controls.Add(this.rAM3);
		this.GroupBox2.Controls.Add(this.rAM2);
		this.GroupBox2.Controls.Add(this.rAM1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(10, 112);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(307, 162);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 2;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Application Mode";
		this.PictureBox2.Image = BijoyBayanno.My.Resources.Resources.TopBar;
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox2;
		location = new System.Drawing.Point(25, 65);
		pictureBox.Location = location;
		this.PictureBox2.Name = "PictureBox2";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox2;
		size = new System.Drawing.Size(254, 28);
		pictureBox2.Size = size;
		this.PictureBox2.TabIndex = 4;
		this.PictureBox2.TabStop = false;
		this.PictureBox1.Image = BijoyBayanno.My.Resources.Resources.SysTray;
		System.Windows.Forms.PictureBox pictureBox3 = this.PictureBox1;
		location = new System.Drawing.Point(25, 121);
		pictureBox3.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox4 = this.PictureBox1;
		size = new System.Drawing.Size(168, 31);
		pictureBox4.Size = size;
		this.PictureBox1.TabIndex = 3;
		this.PictureBox1.TabStop = false;
		this.rAM3.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rAM3;
		location = new System.Drawing.Point(6, 99);
		radioButton.Location = location;
		this.rAM3.Name = "rAM3";
		System.Windows.Forms.RadioButton radioButton2 = this.rAM3;
		size = new System.Drawing.Size(247, 17);
		radioButton2.Size = size;
		this.rAM3.TabIndex = 2;
		this.rAM3.Text = "System Tray (Always start as System Tray Icon)";
		this.rAM3.UseVisualStyleBackColor = true;
		this.rAM2.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rAM2;
		location = new System.Drawing.Point(6, 42);
		radioButton3.Location = location;
		this.rAM2.Name = "rAM2";
		System.Windows.Forms.RadioButton radioButton4 = this.rAM2;
		size = new System.Drawing.Size(179, 17);
		radioButton4.Size = size;
		this.rAM2.TabIndex = 1;
		this.rAM2.Text = "Top Bar (Always start as Topbar)";
		this.rAM2.UseVisualStyleBackColor = true;
		this.rAM1.AutoSize = true;
		this.rAM1.Checked = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rAM1;
		location = new System.Drawing.Point(6, 19);
		radioButton5.Location = location;
		this.rAM1.Name = "rAM1";
		System.Windows.Forms.RadioButton radioButton6 = this.rAM1;
		size = new System.Drawing.Size(177, 17);
		radioButton6.Size = size;
		this.rAM1.TabIndex = 0;
		this.rAM1.TabStop = true;
		this.rAM1.Text = "Automatic (Remember last state)";
		this.rAM1.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.rWindow);
		this.GroupBox1.Controls.Add(this.rGlobal);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(10, 37);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(307, 69);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Layout Activation Mode (LAM)";
		this.rWindow.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rWindow;
		location = new System.Drawing.Point(6, 42);
		radioButton7.Location = location;
		this.rWindow.Name = "rWindow";
		System.Windows.Forms.RadioButton radioButton8 = this.rWindow;
		size = new System.Drawing.Size(301, 17);
		radioButton8.Size = size;
		this.rWindow.TabIndex = 1;
		this.rWindow.Text = "Window Based (Remember active layout for each window)";
		this.rWindow.UseVisualStyleBackColor = true;
		this.rGlobal.AutoSize = true;
		this.rGlobal.Checked = true;
		System.Windows.Forms.RadioButton radioButton9 = this.rGlobal;
		location = new System.Drawing.Point(6, 19);
		radioButton9.Location = location;
		this.rGlobal.Name = "rGlobal";
		System.Windows.Forms.RadioButton radioButton10 = this.rGlobal;
		size = new System.Drawing.Size(249, 17);
		radioButton10.Size = size;
		this.rGlobal.TabIndex = 0;
		this.rGlobal.TabStop = true;
		this.rGlobal.Text = "Global (Active a layout for all windows at a time)";
		this.rGlobal.UseVisualStyleBackColor = true;
		this.chkStart.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkStart;
		location = new System.Drawing.Point(10, 14);
		checkBox.Location = location;
		this.chkStart.Name = "chkStart";
		System.Windows.Forms.CheckBox checkBox2 = this.chkStart;
		size = new System.Drawing.Size(216, 17);
		checkBox2.Size = size;
		this.chkStart.TabIndex = 0;
		this.chkStart.Text = "Start Bijoy Bayanno when Windows starts";
		this.chkStart.UseVisualStyleBackColor = true;
		this.lblTheme.AutoSize = true;
		this.lblTheme.Location = new System.Drawing.Point(10, 282);
		this.lblTheme.Name = "lblTheme";
		System.Windows.Forms.Label themeLabel = this.lblTheme;
		System.Drawing.Size themeSize = new System.Drawing.Size(88, 13);
		themeLabel.Size = themeSize;
		this.lblTheme.TabIndex = 3;
		this.lblTheme.Text = "Appearance (Theme) -";
		this.cboTheme.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboTheme.FormattingEnabled = true;
		this.cboTheme.Items.AddRange(new object[3] { "Light", "Dark", "System" });
		System.Drawing.Point themeLocation = new System.Drawing.Point(10, 298);
		this.cboTheme.Location = themeLocation;
		this.cboTheme.Name = "cboTheme";
		System.Drawing.Size themeComboSize = new System.Drawing.Size(150, 21);
		this.cboTheme.Size = themeComboSize;
		this.cboTheme.TabIndex = 4;
		this.TabPage1.Controls.Add(this.lblTheme);
		this.TabPage1.Controls.Add(this.cboTheme);
		this.TabPage2.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.TabPage2;
		size = new System.Drawing.Size(327, 479);
		tabPage6.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Layouts";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.Label1);
		this.GroupBox3.Controls.Add(this.comLayouts);
		this.GroupBox3.Controls.Add(this.comKey);
		this.GroupBox3.Controls.Add(this.chkShift);
		this.GroupBox3.Controls.Add(this.chkCtrl);
		this.GroupBox3.Controls.Add(this.chkAlt);
		this.GroupBox3.Controls.Add(this.Label5);
		this.GroupBox3.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(6, 6);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(315, 104);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 19;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Change Keyboard Shortcut";
		this.Label1.AutoSize = true;
		this.Label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(16, 25);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(87, 13);
		label2.Size = size;
		this.Label1.TabIndex = 26;
		this.Label1.Text = "Select a Layout -";
		this.comLayouts.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.comLayouts;
		location = new System.Drawing.Point(140, 22);
		comboBox.Location = location;
		this.comLayouts.Name = "comLayouts";
		System.Windows.Forms.ComboBox comboBox2 = this.comLayouts;
		size = new System.Drawing.Size(158, 21);
		comboBox2.Size = size;
		this.comLayouts.TabIndex = 25;
		this.comKey.Enabled = false;
		this.comKey.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.comKey;
		location = new System.Drawing.Point(257, 53);
		comboBox3.Location = location;
		this.comKey.Name = "comKey";
		System.Windows.Forms.ComboBox comboBox4 = this.comKey;
		size = new System.Drawing.Size(41, 21);
		comboBox4.Size = size;
		this.comKey.TabIndex = 24;
		this.chkShift.AutoSize = true;
		this.chkShift.Enabled = false;
		this.chkShift.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.CheckBox checkBox3 = this.chkShift;
		location = new System.Drawing.Point(200, 55);
		checkBox3.Location = location;
		this.chkShift.Name = "chkShift";
		System.Windows.Forms.CheckBox checkBox4 = this.chkShift;
		size = new System.Drawing.Size(56, 17);
		checkBox4.Size = size;
		this.chkShift.TabIndex = 23;
		this.chkShift.Text = "Shift +";
		this.chkShift.UseVisualStyleBackColor = true;
		this.chkCtrl.AutoSize = true;
		this.chkCtrl.Enabled = false;
		this.chkCtrl.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.CheckBox checkBox5 = this.chkCtrl;
		location = new System.Drawing.Point(151, 55);
		checkBox5.Location = location;
		this.chkCtrl.Name = "chkCtrl";
		System.Windows.Forms.CheckBox checkBox6 = this.chkCtrl;
		size = new System.Drawing.Size(50, 17);
		checkBox6.Size = size;
		this.chkCtrl.TabIndex = 22;
		this.chkCtrl.Text = "Ctrl +";
		this.chkCtrl.UseVisualStyleBackColor = true;
		this.chkAlt.AutoSize = true;
		this.chkAlt.Enabled = false;
		this.chkAlt.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.CheckBox checkBox7 = this.chkAlt;
		location = new System.Drawing.Point(106, 55);
		checkBox7.Location = location;
		this.chkAlt.Name = "chkAlt";
		System.Windows.Forms.CheckBox checkBox8 = this.chkAlt;
		size = new System.Drawing.Size(47, 17);
		checkBox8.Size = size;
		this.chkAlt.TabIndex = 21;
		this.chkAlt.Text = "Alt +";
		this.chkAlt.UseVisualStyleBackColor = true;
		this.Label5.AutoSize = true;
		this.Label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label3 = this.Label5;
		location = new System.Drawing.Point(69, 80);
		label3.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label4 = this.Label5;
		size = new System.Drawing.Size(231, 13);
		label4.Size = size;
		this.Label5.TabIndex = 20;
		this.Label5.Text = "e.g.- Alt + Ctrl + B (Shortcut key will be blocked)";
		this.Label2.AutoSize = true;
		this.Label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(16, 56);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(74, 13);
		label6.Size = size;
		this.Label2.TabIndex = 19;
		this.Label2.Text = "Shortcut Key -";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(352, 600);
		this.ClientSize = size;
		this.Controls.Add(this.TabControl1);
		this.Controls.Add(this.TableLayoutPanel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmOptions";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Options";
		this.TableLayoutPanel1.ResumeLayout(false);
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabPage2.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.ResumeLayout(false);
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private void OK_Button_Click(object sender, EventArgs e)
	{
		if (rWindow.Checked)
		{
			MyProject.Forms.frmMain.CheckHandle.Enabled = true;
		}
		else
		{
			MyProject.Forms.frmMain.CheckHandle.Enabled = false;
		}
		if (rAM1.Checked)
		{
			modKeyboard.AM = 1;
		}
		else if (rAM2.Checked)
		{
			modKeyboard.AM = 2;
		}
		else
		{
			modKeyboard.AM = 3;
		}
		try
		{
			if (chkStart.Checked)
			{
				MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", "BijoyBayanno", myFunctions.VerifyPath(MyProject.Application.Info.DirectoryPath) + MyProject.Application.Info.AssemblyName + ".exe");
			}
			else
			{
				MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", "BijoyBayanno", "");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox("Not enough privilege", MsgBoxStyle.Critical);
			ProjectData.ClearProjectError();
		}
		if (chkAlt.Enabled)
		{
			WorkLay.Shortcut.Alt = chkAlt.Checked;
			WorkLay.Shortcut.Ctrl = chkCtrl.Checked;
			WorkLay.Shortcut.Shift = chkShift.Checked;
			if (chkAlt.Checked | chkCtrl.Checked)
			{
				WorkLay.Shortcut.KeyCode = Strings.AscW(comKey.Text);
			}
			else
			{
				WorkLay.Shortcut.KeyCode = myFunctions.DefineKey(comKey.Text);
			}
			int num = Information.LBound(modKeyboard.Layout);
			int num2 = Information.UBound(modKeyboard.Layout);
			int num3 = num;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (modKeyboard.Layout[num3].Shortcut.Equals(WorkLay.Shortcut) & !modKeyboard.Layout[num3].Equals(WorkLay))
				{
					Interaction.MsgBox(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Interaction.IIf(WorkLay.Shortcut.Alt, "Alt + ", ""), Interaction.IIf(WorkLay.Shortcut.Ctrl, "Ctrl + ", "")), Interaction.IIf(WorkLay.Shortcut.Shift, "Shift + ", "")), comKey.Text), " is already assigned to "), modKeyboard.Layout[num3].Name), " Layout"), "\r\n"), "Please, Change this Shortcut Key."), MsgBoxStyle.Critical);
					return;
				}
				num3 = checked(num3 + 1);
			}
			try
			{
				MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options\\" + WorkLay.Name, "Alt", WorkLay.Shortcut.Alt);
				MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options\\" + WorkLay.Name, "Ctrl", WorkLay.Shortcut.Ctrl);
				MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options\\" + WorkLay.Name, "Shift", WorkLay.Shortcut.Shift);
				MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options\\" + WorkLay.Name, "KeyCode", WorkLay.Shortcut.KeyCode);
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				Interaction.MsgBox("Not enough privilege", MsgBoxStyle.Critical);
				ProjectData.ClearProjectError();
			}
		}
		// OPT-IN settings are saved with the rest of the Options dialog.
		AppSettings.AutoUpdate = chkAutoUpdate.Checked;
		AppSettings.UpdateIntervalDays = SelectedInterval();
		AppSettings.HookEnabled = chkHookEnabled.Checked;
		AppSettings.DebugLog = chkDebugLog.Checked;
		ConversionLogger.Refresh();
		DialogResult = DialogResult.OK;
		Close();
	}

	private void Cancel_Button_Click(object sender, EventArgs e)
	{
		DialogResult = DialogResult.Cancel;
		Close();
	}

	private void frmSettings_Load(object sender, EventArgs e)
	{
		rWindow.Checked = MyProject.Forms.frmMain.CheckHandle.Enabled;
		rAM2.Checked = modKeyboard.AM == 2;
		rAM3.Checked = modKeyboard.AM == 3;
		object startup = MyProject.Computer.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", "BijoyBayanno", "");
		chkStart.Checked = startup != null && !string.Equals(startup.ToString(), "", StringComparison.Ordinal);
		myFunctions.SetControlStyle(comKey, myFunctions.Style.ES_UPPERCASE);
		comLayouts.Items.Clear();
		checked
		{
			int num = MyProject.Forms.frmMain.comLayouts.Items.Count - 1;
			int num2 = 1;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				comLayouts.Items.Add(RuntimeHelpers.GetObjectValue(MyProject.Forms.frmMain.comLayouts.Items[num2]));
				num2++;
			}
			if (comKey.Items.Count == 0)
			{
				comKey.Items.Clear();
				num2 = 1;
				int num5;
				int num4;
				do
				{
					comKey.Items.Add("F" + Conversions.ToString(num2));
					num2++;
					num5 = num2;
					num4 = 12;
				}
				while (num5 <= num4);
				comKey.Text = "";
			}
		}
		// OPT-IN settings (defaults: off / 7 days / hook on / logging off).
		chkHookEnabled.Checked = AppSettings.HookEnabled;
		chkAutoUpdate.Checked = AppSettings.AutoUpdate;
		chkDebugLog.Checked = AppSettings.DebugLog;
		cboUpdateInterval.SelectedIndex = 2;
		for (int i = 0; i < cboUpdateInterval.Items.Count; i++)
		{
			if (string.Equals(cboUpdateInterval.Items[i].ToString(), AppSettings.UpdateIntervalDays.ToString(), StringComparison.Ordinal))
			{
				cboUpdateInterval.SelectedIndex = i;
				break;
			}
		}
		cboUpdateInterval.Enabled = chkAutoUpdate.Checked;
		_themeLoading = true;
		cboTheme.SelectedIndex = (int)Theme.Mode;
		_themeLoading = false;
		Theme.Apply(this);
	}

	private void cboTheme_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (_themeLoading || cboTheme.SelectedIndex < 0)
		{
			return;
		}
		Theme.Set((ThemeMode)cboTheme.SelectedIndex);
		foreach (Form openForm in Application.OpenForms)
		{
			Theme.Apply(openForm);
		}
	}

	/// <summary>
	/// Builds the extra opt-in controls on the General tab. Created in code to
	/// avoid rewriting the generated Designer section for this legacy form.
	/// </summary>
	private void BuildAdvancedSettings()
	{
		chkHookEnabled = new CheckBox();
		chkHookEnabled.AutoSize = true;
		chkHookEnabled.Location = new System.Drawing.Point(10, 325);
		chkHookEnabled.Name = "chkHookEnabled";
		chkHookEnabled.Size = new System.Drawing.Size(260, 17);
		chkHookEnabled.TabIndex = 5;
		chkHookEnabled.Text = "Enable keyboard hook";
		chkHookEnabled.UseVisualStyleBackColor = true;

		chkAutoUpdate = new CheckBox();
		chkAutoUpdate.AutoSize = true;
		chkAutoUpdate.Location = new System.Drawing.Point(10, 346);
		chkAutoUpdate.Name = "chkAutoUpdate";
		chkAutoUpdate.Size = new System.Drawing.Size(280, 17);
		chkAutoUpdate.TabIndex = 6;
		chkAutoUpdate.Text = "Check for updates automatically (opt-in)";
		chkAutoUpdate.UseVisualStyleBackColor = true;
		chkAutoUpdate.CheckedChanged += chkAutoUpdate_CheckedChanged;

		lblUpdateInterval = new Label();
		lblUpdateInterval.AutoSize = true;
		lblUpdateInterval.Location = new System.Drawing.Point(10, 371);
		lblUpdateInterval.Name = "lblUpdateInterval";
		lblUpdateInterval.Size = new System.Drawing.Size(130, 13);
		lblUpdateInterval.TabIndex = 7;
		lblUpdateInterval.Text = "Check interval (days):";

		cboUpdateInterval = new ComboBox();
		cboUpdateInterval.DropDownStyle = ComboBoxStyle.DropDownList;
		cboUpdateInterval.FormattingEnabled = true;
		cboUpdateInterval.Items.AddRange(new object[] { "1", "3", "7", "14" });
		cboUpdateInterval.Location = new System.Drawing.Point(150, 367);
		cboUpdateInterval.Name = "cboUpdateInterval";
		cboUpdateInterval.Size = new System.Drawing.Size(55, 21);
		cboUpdateInterval.TabIndex = 8;
		cboUpdateInterval.Enabled = false;

		chkDebugLog = new CheckBox();
		chkDebugLog.AutoSize = true;
		chkDebugLog.Location = new System.Drawing.Point(10, 394);
		chkDebugLog.Name = "chkDebugLog";
		chkDebugLog.Size = new System.Drawing.Size(250, 17);
		chkDebugLog.TabIndex = 9;
		chkDebugLog.Text = "Log conversions (diagnostics)";
		chkDebugLog.UseVisualStyleBackColor = true;

		btnCheckUpdates = new Button();
		btnCheckUpdates.Location = new System.Drawing.Point(10, 421);
		btnCheckUpdates.Name = "btnCheckUpdates";
		btnCheckUpdates.Size = new System.Drawing.Size(150, 23);
		btnCheckUpdates.TabIndex = 10;
		btnCheckUpdates.Text = "Check for Updates";
		btnCheckUpdates.UseVisualStyleBackColor = true;
		btnCheckUpdates.Click += btnCheckUpdates_Click;

		btnWhatsNew = new Button();
		btnWhatsNew.Location = new System.Drawing.Point(170, 421);
		btnWhatsNew.Name = "btnWhatsNew";
		btnWhatsNew.Size = new System.Drawing.Size(150, 23);
		btnWhatsNew.TabIndex = 11;
		btnWhatsNew.Text = "What's New...";
		btnWhatsNew.UseVisualStyleBackColor = true;
		btnWhatsNew.Click += btnWhatsNew_Click;

		btnSetupWizard = new Button();
		btnSetupWizard.Location = new System.Drawing.Point(10, 452);
		btnSetupWizard.Name = "btnSetupWizard";
		btnSetupWizard.Size = new System.Drawing.Size(150, 23);
		btnSetupWizard.TabIndex = 12;
		btnSetupWizard.Text = "Setup Wizard...";
		btnSetupWizard.UseVisualStyleBackColor = true;
		btnSetupWizard.Click += btnSetupWizard_Click;

		btnResetSettings = new Button();
		btnResetSettings.Location = new System.Drawing.Point(170, 452);
		btnResetSettings.Name = "btnResetSettings";
		btnResetSettings.Size = new System.Drawing.Size(150, 23);
		btnResetSettings.TabIndex = 13;
		btnResetSettings.Text = "Reset settings";
		btnResetSettings.UseVisualStyleBackColor = true;
		btnResetSettings.Click += btnResetSettings_Click;

		btnRemoveLicense = new Button();
		btnRemoveLicense.Location = new System.Drawing.Point(10, 483);
		btnRemoveLicense.Name = "btnRemoveLicense";
		btnRemoveLicense.Size = new System.Drawing.Size(150, 23);
		btnRemoveLicense.TabIndex = 14;
		btnRemoveLicense.Text = "Remove License";
		btnRemoveLicense.UseVisualStyleBackColor = true;
		btnRemoveLicense.Click += btnRemoveLicense_Click;

		TabPage1.Controls.Add(chkHookEnabled);
		TabPage1.Controls.Add(chkAutoUpdate);
		TabPage1.Controls.Add(lblUpdateInterval);
		TabPage1.Controls.Add(cboUpdateInterval);
		TabPage1.Controls.Add(chkDebugLog);
		TabPage1.Controls.Add(btnCheckUpdates);
		TabPage1.Controls.Add(btnWhatsNew);
		TabPage1.Controls.Add(btnSetupWizard);
		TabPage1.Controls.Add(btnResetSettings);
		TabPage1.Controls.Add(btnRemoveLicense);
	}

	private void chkAutoUpdate_CheckedChanged(object sender, EventArgs e)
	{
		if (cboUpdateInterval != null)
		{
			cboUpdateInterval.Enabled = chkAutoUpdate.Checked;
		}
	}

	private int SelectedInterval()
	{
		int value;
		if (cboUpdateInterval != null && int.TryParse(cboUpdateInterval.Text, out value))
		{
			return AppSettings.NormalizeInterval(value);
		}
		return 7;
	}

	/// <summary>Manual check works even when the opt-in automatic check is off.</summary>
	private void btnCheckUpdates_Click(object sender, EventArgs e)
	{
		UpdateDialog.Show(this, false);
	}

	private void btnWhatsNew_Click(object sender, EventArgs e)
	{
		UpdateDialog.Show(this, true);
	}

	private void btnSetupWizard_Click(object sender, EventArgs e)
	{
		using (Welcome welcome = new Welcome())
		{
			welcome.ShowDialog(this);
		}
		_themeLoading = true;
		cboTheme.SelectedIndex = (int)Theme.Mode;
		_themeLoading = false;
		Theme.Apply(this);
		MyProject.Forms.frmMain.RefreshEnabledLayouts();
		comLayouts.Items.Clear();
		int count = MyProject.Forms.frmMain.comLayouts.Items.Count - 1;
		for (int i = 1; i <= count; i++)
		{
			comLayouts.Items.Add(MyProject.Forms.frmMain.comLayouts.Items[i]);
		}
	}

	/// <summary>Resets only the new opt-in settings plus Theme; legacy options stay as-is.</summary>
	private void btnRemoveLicense_Click(object sender, EventArgs e)
	{
		if (Interaction.MsgBox("Remove the saved license and show the activation form on next start?", MsgBoxStyle.YesNo | MsgBoxStyle.Question, "Remove License") != MsgBoxResult.Yes)
		{
			return;
		}
		License.Remove();
		Interaction.MsgBox("License removed. The app will restart to the activation form.", MsgBoxStyle.Information, "Remove License");
		Application.Restart();
	}
	private void btnResetSettings_Click(object sender, EventArgs e)
	{
		if (Interaction.MsgBox("Reset update, keyboard hook, logging and theme settings to their defaults?", MsgBoxStyle.YesNo | MsgBoxStyle.Question, "Reset settings") != MsgBoxResult.Yes)
		{
			return;
		}
		chkAutoUpdate.Checked = false;
		cboUpdateInterval.SelectedIndex = 2;
		chkHookEnabled.Checked = true;
		chkDebugLog.Checked = false;
		AppSettings.Reset();
		_themeLoading = true;
		cboTheme.SelectedIndex = (int)ThemeMode.Light;
		_themeLoading = false;
		Theme.Apply(this);
		foreach (Form openForm in Application.OpenForms)
		{
			Theme.Apply(openForm);
		}
		Interaction.MsgBox("Settings reset to defaults.", MsgBoxStyle.Information, "Reset settings");
	}

	private void btnLayout_Click(object sender, EventArgs e)
	{
		Hide();
		MyProject.Forms.frmLayoutCreator.Show();
	}

	private void chkAlt_CheckedChanged(object sender, EventArgs e)
	{
		checked
		{
			if (chkAlt.Checked | chkCtrl.Checked | chkShift.Checked)
			{
				comKey.Items.Clear();
				short num = 48;
				short num2;
				short num3;
				do
				{
					comKey.Items.Add(Strings.Chr(num));
					num = (short)unchecked(num + 1);
					num2 = num;
					num3 = 57;
				}
				while (num2 <= num3);
				num = 65;
				short num4;
				do
				{
					comKey.Items.Add(Strings.Chr(num));
					num = (short)unchecked(num + 1);
					num4 = num;
					num3 = 90;
				}
				while (num4 <= num3);
				comKey.Text = "";
			}
			else if (!(chkCtrl.Checked & chkShift.Checked))
			{
				comKey.Items.Clear();
				short num = 1;
				short num5;
				short num3;
				do
				{
					comKey.Items.Add("F" + Conversions.ToString(unchecked((int)num)));
					num = (short)unchecked(num + 1);
					num5 = num;
					num3 = 12;
				}
				while (num5 <= num3);
				comKey.Text = "";
			}
		}
	}

	private void chkCtrl_CheckedChanged(object sender, EventArgs e)
	{
		checked
		{
			if (chkAlt.Checked | chkCtrl.Checked | chkShift.Checked)
			{
				comKey.Items.Clear();
				short num = 48;
				short num2;
				short num3;
				do
				{
					comKey.Items.Add(Strings.Chr(num));
					num = (short)unchecked(num + 1);
					num2 = num;
					num3 = 57;
				}
				while (num2 <= num3);
				num = 65;
				short num4;
				do
				{
					comKey.Items.Add(Strings.Chr(num));
					num = (short)unchecked(num + 1);
					num4 = num;
					num3 = 90;
				}
				while (num4 <= num3);
				comKey.Text = "";
			}
			else if (!(chkAlt.Checked & chkShift.Checked))
			{
				comKey.Items.Clear();
				short num = 1;
				short num5;
				short num3;
				do
				{
					comKey.Items.Add("F" + Conversions.ToString(unchecked((int)num)));
					num = (short)unchecked(num + 1);
					num5 = num;
					num3 = 12;
				}
				while (num5 <= num3);
				comKey.Text = "";
			}
		}
	}

	private void comLayouts_MouseClick(object sender, MouseEventArgs e)
	{
	}

	private void comLayouts_SelectedIndexChanged(object sender, EventArgs e)
	{
		comKey.Enabled = comLayouts.Text.Length > 1;
		chkAlt.Enabled = comLayouts.Text.Length > 1;
		chkCtrl.Enabled = comLayouts.Text.Length > 1;
		chkShift.Enabled = comLayouts.Text.Length > 1;
		WorkLay = (comLayouts.SelectedItem is LayoutComboItem item) ? modKeyboard.Layout[item.Id] : modKeyboard.Layout[comLayouts.SelectedIndex];
		chkAlt.Checked = WorkLay.Shortcut.Alt;
		chkCtrl.Checked = WorkLay.Shortcut.Ctrl;
		chkShift.Checked = WorkLay.Shortcut.Shift;
		if (chkAlt.Checked | chkCtrl.Checked)
		{
			comKey.Text = Conversions.ToString(Strings.Chr(WorkLay.Shortcut.KeyCode));
		}
		else
		{
			comKey.Text = "F" + Conversions.ToString(checked(WorkLay.Shortcut.KeyCode - 111));
		}
	}
}
