using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Xml;
using BijoyBayanno.My;
using BijoyBayanno.My.Resources;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Compatibility.VB6;
using Microsoft.VisualBasic.CompilerServices;

namespace BijoyBayanno;

[DesignerGenerated]
public class frmLayoutCreator : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtIco")]
	private TextBox _txtIco;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("comLayouts")]
	private ComboBox _comLayouts;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("btnEdit")]
	private Button _btnEdit;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("dlgFont")]
	private FontDialog _dlgFont;

	[AccessedThroughProperty("btnFont")]
	private Button _btnFont;

	[AccessedThroughProperty("comKey")]
	private ComboBox _comKey;

	[AccessedThroughProperty("chkShift")]
	private CheckBox _chkShift;

	[AccessedThroughProperty("chkCtrl")]
	private CheckBox _chkCtrl;

	[AccessedThroughProperty("chkAlt")]
	private CheckBox _chkAlt;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("chkRShift")]
	private CheckBox _chkRShift;

	[AccessedThroughProperty("chkLShift")]
	private CheckBox _chkLShift;

	[AccessedThroughProperty("Button30")]
	private Button _Button30;

	[AccessedThroughProperty("Button29")]
	private Button _Button29;

	[AccessedThroughProperty("Button28")]
	private Button _Button28;

	[AccessedThroughProperty("Button27")]
	private Button _Button27;

	[AccessedThroughProperty("Button26")]
	private Button _Button26;

	[AccessedThroughProperty("Button23")]
	private Button _Button23;

	[AccessedThroughProperty("Button24")]
	private Button _Button24;

	[AccessedThroughProperty("Button25")]
	private Button _Button25;

	[AccessedThroughProperty("Button20")]
	private Button _Button20;

	[AccessedThroughProperty("Button21")]
	private Button _Button21;

	[AccessedThroughProperty("Button22")]
	private Button _Button22;

	[AccessedThroughProperty("Button17")]
	private Button _Button17;

	[AccessedThroughProperty("Button18")]
	private Button _Button18;

	[AccessedThroughProperty("Button19")]
	private Button _Button19;

	[AccessedThroughProperty("Button16")]
	private Button _Button16;

	[AccessedThroughProperty("Button15")]
	private Button _Button15;

	[AccessedThroughProperty("Button14")]
	private Button _Button14;

	[AccessedThroughProperty("Button11")]
	private Button _Button11;

	[AccessedThroughProperty("Button13")]
	private Button _Button13;

	[AccessedThroughProperty("Button12")]
	private Button _Button12;

	[AccessedThroughProperty("Button10")]
	private Button _Button10;

	[AccessedThroughProperty("Button9")]
	private Button _Button9;

	[AccessedThroughProperty("Button8")]
	private Button _Button8;

	[AccessedThroughProperty("Button7")]
	private Button _Button7;

	[AccessedThroughProperty("MyButton48")]
	private myButton _MyButton48;

	[AccessedThroughProperty("btnRShift")]
	private Button _btnRShift;

	[AccessedThroughProperty("MyButton47")]
	private myButton _MyButton47;

	[AccessedThroughProperty("Button5")]
	private Button _Button5;

	[AccessedThroughProperty("MyButton46")]
	private myButton _MyButton46;

	[AccessedThroughProperty("MyButton45")]
	private myButton _MyButton45;

	[AccessedThroughProperty("MyButton44")]
	private myButton _MyButton44;

	[AccessedThroughProperty("MyButton43")]
	private myButton _MyButton43;

	[AccessedThroughProperty("MyButton42")]
	private myButton _MyButton42;

	[AccessedThroughProperty("Button4")]
	private Button _Button4;

	[AccessedThroughProperty("MyButton41")]
	private myButton _MyButton41;

	[AccessedThroughProperty("MyButton40")]
	private myButton _MyButton40;

	[AccessedThroughProperty("btnLShift")]
	private Button _btnLShift;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("MyButton39")]
	private myButton _MyButton39;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("MyButton29")]
	private myButton _MyButton29;

	[AccessedThroughProperty("MyButton30")]
	private myButton _MyButton30;

	[AccessedThroughProperty("MyButton31")]
	private myButton _MyButton31;

	[AccessedThroughProperty("MyButton32")]
	private myButton _MyButton32;

	[AccessedThroughProperty("MyButton33")]
	private myButton _MyButton33;

	[AccessedThroughProperty("MyButton34")]
	private myButton _MyButton34;

	[AccessedThroughProperty("MyButton35")]
	private myButton _MyButton35;

	[AccessedThroughProperty("MyButton36")]
	private myButton _MyButton36;

	[AccessedThroughProperty("MyButton37")]
	private myButton _MyButton37;

	[AccessedThroughProperty("MyButton38")]
	private myButton _MyButton38;

	[AccessedThroughProperty("MyButton28")]
	private myButton _MyButton28;

	[AccessedThroughProperty("MyButton19")]
	private myButton _MyButton19;

	[AccessedThroughProperty("MyButton20")]
	private myButton _MyButton20;

	[AccessedThroughProperty("MyButton21")]
	private myButton _MyButton21;

	[AccessedThroughProperty("MyButton22")]
	private myButton _MyButton22;

	[AccessedThroughProperty("MyButton23")]
	private myButton _MyButton23;

	[AccessedThroughProperty("MyButton24")]
	private myButton _MyButton24;

	[AccessedThroughProperty("MyButton25")]
	private myButton _MyButton25;

	[AccessedThroughProperty("MyButton26")]
	private myButton _MyButton26;

	[AccessedThroughProperty("MyButton27")]
	private myButton _MyButton27;

	[AccessedThroughProperty("MyButton10")]
	private myButton _MyButton10;

	[AccessedThroughProperty("MyButton11")]
	private myButton _MyButton11;

	[AccessedThroughProperty("MyButton12")]
	private myButton _MyButton12;

	[AccessedThroughProperty("MyButton13")]
	private myButton _MyButton13;

	[AccessedThroughProperty("MyButton14")]
	private myButton _MyButton14;

	[AccessedThroughProperty("MyButton15")]
	private myButton _MyButton15;

	[AccessedThroughProperty("MyButton16")]
	private myButton _MyButton16;

	[AccessedThroughProperty("MyButton17")]
	private myButton _MyButton17;

	[AccessedThroughProperty("MyButton18")]
	private myButton _MyButton18;

	[AccessedThroughProperty("MyButton9")]
	private myButton _MyButton9;

	[AccessedThroughProperty("MyButton8")]
	private myButton _MyButton8;

	[AccessedThroughProperty("MyButton7")]
	private myButton _MyButton7;

	[AccessedThroughProperty("MyButton6")]
	private myButton _MyButton6;

	[AccessedThroughProperty("MyButton5")]
	private myButton _MyButton5;

	[AccessedThroughProperty("MyButton4")]
	private myButton _MyButton4;

	[AccessedThroughProperty("MyButton3")]
	private myButton _MyButton3;

	[AccessedThroughProperty("MyButton2")]
	private myButton _MyButton2;

	[AccessedThroughProperty("MyButton1")]
	private myButton _MyButton1;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("chkKey")]
	private CheckBox _chkKey;

	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("txtCom")]
	private TextBox _txtCom;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("txtSeq")]
	private TextBox _txtSeq;

	[AccessedThroughProperty("btnDown")]
	private Button _btnDown;

	[AccessedThroughProperty("btnUp")]
	private Button _btnUp;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnAdd")]
	private Button _btnAdd;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("picIco24")]
	private PictureBox _picIco24;

	[AccessedThroughProperty("picIco16")]
	private PictureBox _picIco16;

	[AccessedThroughProperty("lblNotFound")]
	private Label _lblNotFound;

	[AccessedThroughProperty("btnDel")]
	private Button _btnDel;

	[AccessedThroughProperty("dgJuks")]
	private DataGridView _dgJuks;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("txtComHex")]
	private TextBox _txtComHex;

	[AccessedThroughProperty("txtSeqHex")]
	private TextBox _txtSeqHex;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("chkListG")]
	private CheckBox _chkListG;

	[AccessedThroughProperty("ToolTips")]
	private ToolTip _ToolTips;

	[AccessedThroughProperty("btnInsert")]
	private Button _btnInsert;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("txtCounter")]
	private TextBox _txtCounter;

	private Dictionary<int, string[]> blankLayout;

	private bool flagChar;

	private bool flagHex;

	private clsLayouts WorkLay;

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

	internal virtual TextBox txtName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtName_TextChanged;
			if (_txtName != null)
			{
				_txtName.TextChanged -= value2;
			}
			_txtName = value;
			if (_txtName != null)
			{
				_txtName.TextChanged += value2;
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

	internal virtual TextBox txtIco
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtIco;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtIco_TextChanged;
			if (_txtIco != null)
			{
				_txtIco.TextChanged -= value2;
			}
			_txtIco = value;
			if (_txtIco != null)
			{
				_txtIco.TextChanged += value2;
			}
		}
	}

	internal virtual Label Label3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label3 = value;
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

	internal virtual Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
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

	internal virtual Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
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
			EventHandler value2 = comLayouts_TextChanged;
			MouseEventHandler value3 = comLayouts_MouseClick;
			if (_comLayouts != null)
			{
				_comLayouts.TextChanged -= value2;
				_comLayouts.MouseClick -= value3;
			}
			_comLayouts = value;
			if (_comLayouts != null)
			{
				_comLayouts.TextChanged += value2;
				_comLayouts.MouseClick += value3;
			}
		}
	}

	internal virtual Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
		}
	}

	internal virtual Button btnEdit
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnEdit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnEdit_Click;
			if (_btnEdit != null)
			{
				_btnEdit.Click -= value2;
			}
			_btnEdit = value;
			if (_btnEdit != null)
			{
				_btnEdit.Click += value2;
			}
		}
	}

	internal virtual Button btnNew
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnNew_Click;
			if (_btnNew != null)
			{
				_btnNew.Click -= value2;
			}
			_btnNew = value;
			if (_btnNew != null)
			{
				_btnNew.Click += value2;
			}
		}
	}

	internal virtual FontDialog dlgFont
	{
		[DebuggerNonUserCode]
		get
		{
			return _dlgFont;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dlgFont_Apply;
			if (_dlgFont != null)
			{
				_dlgFont.Apply -= value2;
			}
			_dlgFont = value;
			if (_dlgFont != null)
			{
				_dlgFont.Apply += value2;
			}
		}
	}

	internal virtual Button btnFont
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFont;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFont_Click;
			if (_btnFont != null)
			{
				_btnFont.Click -= value2;
			}
			_btnFont = value;
			if (_btnFont != null)
			{
				_btnFont.Click += value2;
			}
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

	internal virtual Button btnSave
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSave_Click;
			if (_btnSave != null)
			{
				_btnSave.Click -= value2;
			}
			_btnSave = value;
			if (_btnSave != null)
			{
				_btnSave.Click += value2;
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

	internal virtual CheckBox chkRShift
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRShift;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkRShift_Click;
			if (_chkRShift != null)
			{
				_chkRShift.Click -= value2;
			}
			_chkRShift = value;
			if (_chkRShift != null)
			{
				_chkRShift.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkLShift
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkLShift;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkLShift_CheckedChanged;
			if (_chkLShift != null)
			{
				_chkLShift.CheckedChanged -= value2;
			}
			_chkLShift = value;
			if (_chkLShift != null)
			{
				_chkLShift.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button Button30
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button30 = value;
		}
	}

	internal virtual Button Button29
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button29 = value;
		}
	}

	internal virtual Button Button28
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button28 = value;
		}
	}

	internal virtual Button Button27
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button27 = value;
		}
	}

	internal virtual Button Button26
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button26 = value;
		}
	}

	internal virtual Button Button23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button23 = value;
		}
	}

	internal virtual Button Button24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button24 = value;
		}
	}

	internal virtual Button Button25
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button25 = value;
		}
	}

	internal virtual Button Button20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button20 = value;
		}
	}

	internal virtual Button Button21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button21 = value;
		}
	}

	internal virtual Button Button22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button22 = value;
		}
	}

	internal virtual Button Button17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button17 = value;
		}
	}

	internal virtual Button Button18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button18 = value;
		}
	}

	internal virtual Button Button19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button19 = value;
		}
	}

	internal virtual Button Button16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button16 = value;
		}
	}

	internal virtual Button Button15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button15 = value;
		}
	}

	internal virtual Button Button14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button14 = value;
		}
	}

	internal virtual Button Button11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button11 = value;
		}
	}

	internal virtual Button Button13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button13 = value;
		}
	}

	internal virtual Button Button12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button12 = value;
		}
	}

	internal virtual Button Button10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button10 = value;
		}
	}

	internal virtual Button Button9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button9 = value;
		}
	}

	internal virtual Button Button8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button8 = value;
		}
	}

	internal virtual Button Button7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button7 = value;
		}
	}

	internal virtual myButton MyButton48
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton48;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton48 = value;
		}
	}

	internal virtual Button btnRShift
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRShift;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRShift_Click;
			if (_btnRShift != null)
			{
				_btnRShift.Click -= value2;
			}
			_btnRShift = value;
			if (_btnRShift != null)
			{
				_btnRShift.Click += value2;
			}
		}
	}

	internal virtual myButton MyButton47
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton47;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton47 = value;
		}
	}

	internal virtual Button Button5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button5 = value;
		}
	}

	internal virtual myButton MyButton46
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton46;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton46 = value;
		}
	}

	internal virtual myButton MyButton45
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton45;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton45 = value;
		}
	}

	internal virtual myButton MyButton44
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton44;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton44 = value;
		}
	}

	internal virtual myButton MyButton43
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton43;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton43 = value;
		}
	}

	internal virtual myButton MyButton42
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton42;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton42 = value;
		}
	}

	internal virtual Button Button4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button4 = value;
		}
	}

	internal virtual myButton MyButton41
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton41;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton41 = value;
		}
	}

	internal virtual myButton MyButton40
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton40;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton40 = value;
		}
	}

	internal virtual Button btnLShift
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLShift;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLShift_Click;
			if (_btnLShift != null)
			{
				_btnLShift.Click -= value2;
			}
			_btnLShift = value;
			if (_btnLShift != null)
			{
				_btnLShift.Click += value2;
			}
		}
	}

	internal virtual Button Button2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button2 = value;
		}
	}

	internal virtual myButton MyButton39
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton39;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton39 = value;
		}
	}

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button1 = value;
		}
	}

	internal virtual myButton MyButton29
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton29 = value;
		}
	}

	internal virtual myButton MyButton30
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton30 = value;
		}
	}

	internal virtual myButton MyButton31
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton31 = value;
		}
	}

	internal virtual myButton MyButton32
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton32 = value;
		}
	}

	internal virtual myButton MyButton33
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton33 = value;
		}
	}

	internal virtual myButton MyButton34
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton34 = value;
		}
	}

	internal virtual myButton MyButton35
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton35;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton35 = value;
		}
	}

	internal virtual myButton MyButton36
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton36;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton36 = value;
		}
	}

	internal virtual myButton MyButton37
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton37;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton37 = value;
		}
	}

	internal virtual myButton MyButton38
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton38;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton38 = value;
		}
	}

	internal virtual myButton MyButton28
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton28 = value;
		}
	}

	internal virtual myButton MyButton19
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton19 = value;
		}
	}

	internal virtual myButton MyButton20
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton20 = value;
		}
	}

	internal virtual myButton MyButton21
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton21 = value;
		}
	}

	internal virtual myButton MyButton22
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton22 = value;
		}
	}

	internal virtual myButton MyButton23
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton23 = value;
		}
	}

	internal virtual myButton MyButton24
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton24 = value;
		}
	}

	internal virtual myButton MyButton25
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton25 = value;
		}
	}

	internal virtual myButton MyButton26
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton26 = value;
		}
	}

	internal virtual myButton MyButton27
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton27 = value;
		}
	}

	internal virtual myButton MyButton10
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton10 = value;
		}
	}

	internal virtual myButton MyButton11
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton11 = value;
		}
	}

	internal virtual myButton MyButton12
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton12 = value;
		}
	}

	internal virtual myButton MyButton13
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton13 = value;
		}
	}

	internal virtual myButton MyButton14
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton14 = value;
		}
	}

	internal virtual myButton MyButton15
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton15 = value;
		}
	}

	internal virtual myButton MyButton16
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton16 = value;
		}
	}

	internal virtual myButton MyButton17
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton17 = value;
		}
	}

	internal virtual myButton MyButton18
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton18 = value;
		}
	}

	internal virtual myButton MyButton9
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton9 = value;
		}
	}

	internal virtual myButton MyButton8
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton8 = value;
		}
	}

	internal virtual myButton MyButton7
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton7 = value;
		}
	}

	internal virtual myButton MyButton6
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton6 = value;
		}
	}

	internal virtual myButton MyButton5
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton5 = value;
		}
	}

	internal virtual myButton MyButton4
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton4 = value;
		}
	}

	internal virtual myButton MyButton3
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton3 = value;
		}
	}

	internal virtual myButton MyButton2
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton2 = value;
		}
	}

	internal virtual myButton MyButton1
	{
		[DebuggerNonUserCode]
		get
		{
			return _MyButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MyButton1 = value;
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

	internal virtual CheckBox chkKey
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkKey;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkKey_CheckedChanged;
			if (_chkKey != null)
			{
				_chkKey.CheckedChanged -= value2;
			}
			_chkKey = value;
			if (_chkKey != null)
			{
				_chkKey.CheckedChanged += value2;
			}
		}
	}

	internal virtual DataGridViewTextBoxColumn Column1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column1 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column2 = value;
		}
	}

	internal virtual Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
		}
	}

	internal virtual TextBox txtCom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtCom_TextChanged;
			if (_txtCom != null)
			{
				_txtCom.TextChanged -= value2;
			}
			_txtCom = value;
			if (_txtCom != null)
			{
				_txtCom.TextChanged += value2;
			}
		}
	}

	internal virtual Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual TextBox txtSeq
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSeq;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtSeq_TextChanged;
			KeyEventHandler value3 = txtSeq_KeyUp;
			if (_txtSeq != null)
			{
				_txtSeq.TextChanged -= value2;
				_txtSeq.KeyUp -= value3;
			}
			_txtSeq = value;
			if (_txtSeq != null)
			{
				_txtSeq.TextChanged += value2;
				_txtSeq.KeyUp += value3;
			}
		}
	}

	internal virtual Button btnDown
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDown;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDown_Click;
			if (_btnDown != null)
			{
				_btnDown.Click -= value2;
			}
			_btnDown = value;
			if (_btnDown != null)
			{
				_btnDown.Click += value2;
			}
		}
	}

	internal virtual Button btnUp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUp_Click;
			if (_btnUp != null)
			{
				_btnUp.Click -= value2;
			}
			_btnUp = value;
			if (_btnUp != null)
			{
				_btnUp.Click += value2;
			}
		}
	}

	internal virtual Button btnUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdate_Click;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click -= value2;
			}
			_btnUpdate = value;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click += value2;
			}
		}
	}

	internal virtual Button btnAdd
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAdd_Click;
			if (_btnAdd != null)
			{
				_btnAdd.Click -= value2;
			}
			_btnAdd = value;
			if (_btnAdd != null)
			{
				_btnAdd.Click += value2;
			}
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

	internal virtual PictureBox picIco24
	{
		[DebuggerNonUserCode]
		get
		{
			return _picIco24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_picIco24 = value;
		}
	}

	internal virtual PictureBox picIco16
	{
		[DebuggerNonUserCode]
		get
		{
			return _picIco16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_picIco16 = value;
		}
	}

	internal virtual Label lblNotFound
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNotFound;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNotFound = value;
		}
	}

	internal virtual Button btnDel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDel_Click;
			if (_btnDel != null)
			{
				_btnDel.Click -= value2;
			}
			_btnDel = value;
			if (_btnDel != null)
			{
				_btnDel.Click += value2;
			}
		}
	}

	internal virtual DataGridView dgJuks
	{
		[DebuggerNonUserCode]
		get
		{
			return _dgJuks;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dgJuks_SelectionChanged;
			if (_dgJuks != null)
			{
				_dgJuks.SelectionChanged -= value2;
			}
			_dgJuks = value;
			if (_dgJuks != null)
			{
				_dgJuks.SelectionChanged += value2;
			}
		}
	}

	internal virtual Label Label11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label11 = value;
		}
	}

	internal virtual Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual TextBox txtComHex
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtComHex;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtComHex_TextChanged;
			if (_txtComHex != null)
			{
				_txtComHex.TextChanged -= value2;
			}
			_txtComHex = value;
			if (_txtComHex != null)
			{
				_txtComHex.TextChanged += value2;
			}
		}
	}

	internal virtual TextBox txtSeqHex
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSeqHex;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtSeqHex_TextChanged;
			KeyEventHandler value3 = txtSeqHex_KeyUp;
			if (_txtSeqHex != null)
			{
				_txtSeqHex.TextChanged -= value2;
				_txtSeqHex.KeyUp -= value3;
			}
			_txtSeqHex = value;
			if (_txtSeqHex != null)
			{
				_txtSeqHex.TextChanged += value2;
				_txtSeqHex.KeyUp += value3;
			}
		}
	}

	internal virtual Label Label12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label12 = value;
		}
	}

	internal virtual Button btnCancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancel_Click;
			if (_btnCancel != null)
			{
				_btnCancel.Click -= value2;
			}
			_btnCancel = value;
			if (_btnCancel != null)
			{
				_btnCancel.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkListG
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkListG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkListG = value;
		}
	}

	internal virtual ToolTip ToolTips
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolTips;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolTips = value;
		}
	}

	internal virtual Button btnInsert
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnInsert;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnInsert_Click;
			if (_btnInsert != null)
			{
				_btnInsert.Click -= value2;
			}
			_btnInsert = value;
			if (_btnInsert != null)
			{
				_btnInsert.Click += value2;
			}
		}
	}

	internal virtual Label Label13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label13 = value;
		}
	}

	internal virtual TextBox txtCounter
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCounter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtCounter_TextChanged;
			MouseEventHandler value3 = txtCounter_MouseClick;
			if (_txtCounter != null)
			{
				_txtCounter.TextChanged -= value2;
				_txtCounter.MouseClick -= value3;
			}
			_txtCounter = value;
			if (_txtCounter != null)
			{
				_txtCounter.TextChanged += value2;
				_txtCounter.MouseClick += value3;
			}
		}
	}

	public frmLayoutCreator()
	{
		base.Activated += frmLayoutCreator_Activated;
		base.KeyDown += frmLayoutCreator_KeyDown;
		base.Load += frmLayoutCreator_Load;
		__ENCAddToList(this);
		blankLayout = new Dictionary<int, string[]>();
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
		SidecarResourceManager resources = new SidecarResourceManager(typeof(BijoyBayanno.frmLayoutCreator));
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.lblNotFound = new System.Windows.Forms.Label();
		this.picIco16 = new System.Windows.Forms.PictureBox();
		this.picIco24 = new System.Windows.Forms.PictureBox();
		this.comKey = new System.Windows.Forms.ComboBox();
		this.chkShift = new System.Windows.Forms.CheckBox();
		this.chkCtrl = new System.Windows.Forms.CheckBox();
		this.chkAlt = new System.Windows.Forms.CheckBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtIco = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtName = new System.Windows.Forms.TextBox();
		this.comLayouts = new System.Windows.Forms.ComboBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.btnEdit = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.dlgFont = new System.Windows.Forms.FontDialog();
		this.btnFont = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.chkKey = new System.Windows.Forms.CheckBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Button21 = new System.Windows.Forms.Button();
		this.chkRShift = new System.Windows.Forms.CheckBox();
		this.chkLShift = new System.Windows.Forms.CheckBox();
		this.Button30 = new System.Windows.Forms.Button();
		this.Button29 = new System.Windows.Forms.Button();
		this.Button28 = new System.Windows.Forms.Button();
		this.Button27 = new System.Windows.Forms.Button();
		this.Button26 = new System.Windows.Forms.Button();
		this.Button23 = new System.Windows.Forms.Button();
		this.Button24 = new System.Windows.Forms.Button();
		this.Button25 = new System.Windows.Forms.Button();
		this.Button20 = new System.Windows.Forms.Button();
		this.Button22 = new System.Windows.Forms.Button();
		this.Button17 = new System.Windows.Forms.Button();
		this.Button18 = new System.Windows.Forms.Button();
		this.Button19 = new System.Windows.Forms.Button();
		this.Button16 = new System.Windows.Forms.Button();
		this.Button15 = new System.Windows.Forms.Button();
		this.Button14 = new System.Windows.Forms.Button();
		this.Button11 = new System.Windows.Forms.Button();
		this.Button13 = new System.Windows.Forms.Button();
		this.Button12 = new System.Windows.Forms.Button();
		this.Button10 = new System.Windows.Forms.Button();
		this.Button9 = new System.Windows.Forms.Button();
		this.Button8 = new System.Windows.Forms.Button();
		this.Button7 = new System.Windows.Forms.Button();
		this.btnRShift = new System.Windows.Forms.Button();
		this.Button5 = new System.Windows.Forms.Button();
		this.Button4 = new System.Windows.Forms.Button();
		this.btnLShift = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		this.Button1 = new System.Windows.Forms.Button();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.Label13 = new System.Windows.Forms.Label();
		this.txtCounter = new System.Windows.Forms.TextBox();
		this.btnInsert = new System.Windows.Forms.Button();
		this.chkListG = new System.Windows.Forms.CheckBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.txtComHex = new System.Windows.Forms.TextBox();
		this.txtSeqHex = new System.Windows.Forms.TextBox();
		this.btnDel = new System.Windows.Forms.Button();
		this.btnDown = new System.Windows.Forms.Button();
		this.btnUp = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnAdd = new System.Windows.Forms.Button();
		this.Label9 = new System.Windows.Forms.Label();
		this.txtCom = new System.Windows.Forms.TextBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.txtSeq = new System.Windows.Forms.TextBox();
		this.dgJuks = new System.Windows.Forms.DataGridView();
		this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.btnCancel = new System.Windows.Forms.Button();
		this.ToolTips = new System.Windows.Forms.ToolTip(this.components);
		this.MyButton48 = new BijoyBayanno.myButton();
		this.MyButton47 = new BijoyBayanno.myButton();
		this.MyButton46 = new BijoyBayanno.myButton();
		this.MyButton45 = new BijoyBayanno.myButton();
		this.MyButton44 = new BijoyBayanno.myButton();
		this.MyButton43 = new BijoyBayanno.myButton();
		this.MyButton42 = new BijoyBayanno.myButton();
		this.MyButton41 = new BijoyBayanno.myButton();
		this.MyButton40 = new BijoyBayanno.myButton();
		this.MyButton39 = new BijoyBayanno.myButton();
		this.MyButton29 = new BijoyBayanno.myButton();
		this.MyButton30 = new BijoyBayanno.myButton();
		this.MyButton31 = new BijoyBayanno.myButton();
		this.MyButton32 = new BijoyBayanno.myButton();
		this.MyButton33 = new BijoyBayanno.myButton();
		this.MyButton34 = new BijoyBayanno.myButton();
		this.MyButton35 = new BijoyBayanno.myButton();
		this.MyButton36 = new BijoyBayanno.myButton();
		this.MyButton37 = new BijoyBayanno.myButton();
		this.MyButton38 = new BijoyBayanno.myButton();
		this.MyButton28 = new BijoyBayanno.myButton();
		this.MyButton19 = new BijoyBayanno.myButton();
		this.MyButton20 = new BijoyBayanno.myButton();
		this.MyButton21 = new BijoyBayanno.myButton();
		this.MyButton22 = new BijoyBayanno.myButton();
		this.MyButton23 = new BijoyBayanno.myButton();
		this.MyButton24 = new BijoyBayanno.myButton();
		this.MyButton25 = new BijoyBayanno.myButton();
		this.MyButton26 = new BijoyBayanno.myButton();
		this.MyButton27 = new BijoyBayanno.myButton();
		this.MyButton10 = new BijoyBayanno.myButton();
		this.MyButton11 = new BijoyBayanno.myButton();
		this.MyButton12 = new BijoyBayanno.myButton();
		this.MyButton13 = new BijoyBayanno.myButton();
		this.MyButton14 = new BijoyBayanno.myButton();
		this.MyButton15 = new BijoyBayanno.myButton();
		this.MyButton16 = new BijoyBayanno.myButton();
		this.MyButton17 = new BijoyBayanno.myButton();
		this.MyButton18 = new BijoyBayanno.myButton();
		this.MyButton9 = new BijoyBayanno.myButton();
		this.MyButton8 = new BijoyBayanno.myButton();
		this.MyButton7 = new BijoyBayanno.myButton();
		this.MyButton6 = new BijoyBayanno.myButton();
		this.MyButton5 = new BijoyBayanno.myButton();
		this.MyButton4 = new BijoyBayanno.myButton();
		this.MyButton3 = new BijoyBayanno.myButton();
		this.MyButton2 = new BijoyBayanno.myButton();
		this.MyButton1 = new BijoyBayanno.myButton();
		this.GroupBox2.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.picIco16).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.picIco24).BeginInit();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPage2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgJuks).BeginInit();
		this.SuspendLayout();
		this.GroupBox2.Controls.Add(this.GroupBox3);
		this.GroupBox2.Controls.Add(this.comKey);
		this.GroupBox2.Controls.Add(this.chkShift);
		this.GroupBox2.Controls.Add(this.chkCtrl);
		this.GroupBox2.Controls.Add(this.chkAlt);
		this.GroupBox2.Controls.Add(this.Label6);
		this.GroupBox2.Controls.Add(this.Label5);
		this.GroupBox2.Controls.Add(this.Label4);
		this.GroupBox2.Controls.Add(this.txtIco);
		this.GroupBox2.Controls.Add(this.Label3);
		this.GroupBox2.Controls.Add(this.Label2);
		this.GroupBox2.Controls.Add(this.Label1);
		this.GroupBox2.Controls.Add(this.txtName);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		System.Drawing.Point location = new System.Drawing.Point(8, 47);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		System.Drawing.Size size = new System.Drawing.Size(735, 101);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 213;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Layout Informations";
		this.GroupBox3.Controls.Add(this.lblNotFound);
		this.GroupBox3.Controls.Add(this.picIco16);
		this.GroupBox3.Controls.Add(this.picIco24);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(593, 22);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(88, 59);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 13;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Icon Preview";
		this.lblNotFound.AutoSize = true;
		this.lblNotFound.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label = this.lblNotFound;
		location = new System.Drawing.Point(7, 27);
		label.Location = location;
		this.lblNotFound.Name = "lblNotFound";
		System.Windows.Forms.Label label2 = this.lblNotFound;
		size = new System.Drawing.Size(76, 13);
		label2.Size = size;
		this.lblNotFound.TabIndex = 2;
		this.lblNotFound.Text = "File Not Found";
		this.lblNotFound.Visible = false;
		this.picIco16.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.PictureBox pictureBox = this.picIco16;
		location = new System.Drawing.Point(56, 30);
		pictureBox.Location = location;
		this.picIco16.Name = "picIco16";
		System.Windows.Forms.PictureBox pictureBox2 = this.picIco16;
		size = new System.Drawing.Size(16, 16);
		pictureBox2.Size = size;
		this.picIco16.TabIndex = 1;
		this.picIco16.TabStop = false;
		this.picIco24.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.PictureBox pictureBox3 = this.picIco24;
		location = new System.Drawing.Point(17, 22);
		pictureBox3.Location = location;
		this.picIco24.Name = "picIco24";
		System.Windows.Forms.PictureBox pictureBox4 = this.picIco24;
		size = new System.Drawing.Size(24, 24);
		pictureBox4.Size = size;
		this.picIco24.TabIndex = 0;
		this.picIco24.TabStop = false;
		this.comKey.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.comKey;
		location = new System.Drawing.Point(247, 49);
		comboBox.Location = location;
		this.comKey.Name = "comKey";
		System.Windows.Forms.ComboBox comboBox2 = this.comKey;
		size = new System.Drawing.Size(41, 21);
		comboBox2.Size = size;
		this.comKey.TabIndex = 12;
		this.chkShift.AutoSize = true;
		this.chkShift.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.CheckBox checkBox = this.chkShift;
		location = new System.Drawing.Point(190, 51);
		checkBox.Location = location;
		this.chkShift.Name = "chkShift";
		System.Windows.Forms.CheckBox checkBox2 = this.chkShift;
		size = new System.Drawing.Size(56, 17);
		checkBox2.Size = size;
		this.chkShift.TabIndex = 11;
		this.chkShift.Text = "Shift +";
		this.chkShift.UseVisualStyleBackColor = true;
		this.chkCtrl.AutoSize = true;
		this.chkCtrl.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.CheckBox checkBox3 = this.chkCtrl;
		location = new System.Drawing.Point(141, 51);
		checkBox3.Location = location;
		this.chkCtrl.Name = "chkCtrl";
		System.Windows.Forms.CheckBox checkBox4 = this.chkCtrl;
		size = new System.Drawing.Size(50, 17);
		checkBox4.Size = size;
		this.chkCtrl.TabIndex = 10;
		this.chkCtrl.Text = "Ctrl +";
		this.chkCtrl.UseVisualStyleBackColor = true;
		this.chkAlt.AutoSize = true;
		this.chkAlt.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.CheckBox checkBox5 = this.chkAlt;
		location = new System.Drawing.Point(96, 51);
		checkBox5.Location = location;
		this.chkAlt.Name = "chkAlt";
		System.Windows.Forms.CheckBox checkBox6 = this.chkAlt;
		size = new System.Drawing.Size(47, 17);
		checkBox6.Size = size;
		this.chkAlt.TabIndex = 9;
		this.chkAlt.Text = "Alt +";
		this.chkAlt.UseVisualStyleBackColor = true;
		this.Label6.AutoSize = true;
		this.Label6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label3 = this.Label6;
		location = new System.Drawing.Point(298, 78);
		label3.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label4 = this.Label6;
		size = new System.Drawing.Size(261, 13);
		label4.Size = size;
		this.Label6.TabIndex = 8;
		this.Label6.Text = "Name of Icon in Icons Folder, e.g.- Classic, Unicode...";
		this.Label5.AutoSize = true;
		this.Label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label5 = this.Label5;
		location = new System.Drawing.Point(298, 52);
		label5.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label6 = this.Label5;
		size = new System.Drawing.Size(231, 13);
		label6.Size = size;
		this.Label5.TabIndex = 7;
		this.Label5.Text = "e.g.- Alt + Ctrl + B (Shortcut key will be blocked)";
		this.Label4.AutoSize = true;
		this.Label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(298, 22);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(169, 13);
		label8.Size = size;
		this.Label4.TabIndex = 6;
		this.Label4.Text = "e.g.- Bijoy Classic, Bijoy Unicode...";
		System.Windows.Forms.TextBox textBox = this.txtIco;
		location = new System.Drawing.Point(96, 75);
		textBox.Location = location;
		this.txtIco.Name = "txtIco";
		System.Windows.Forms.TextBox textBox2 = this.txtIco;
		size = new System.Drawing.Size(192, 20);
		textBox2.Size = size;
		this.txtIco.TabIndex = 3;
		this.Label3.AutoSize = true;
		this.Label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label9 = this.Label3;
		location = new System.Drawing.Point(6, 78);
		label9.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label10 = this.Label3;
		size = new System.Drawing.Size(59, 13);
		label10.Size = size;
		this.Label3.TabIndex = 4;
		this.Label3.Text = "Icon Name";
		this.Label2.AutoSize = true;
		this.Label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label11 = this.Label2;
		location = new System.Drawing.Point(6, 52);
		label11.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label12 = this.Label2;
		size = new System.Drawing.Size(68, 13);
		label12.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Shortcut Key";
		this.Label1.AutoSize = true;
		this.Label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label13 = this.Label1;
		location = new System.Drawing.Point(6, 22);
		label13.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label14 = this.Label1;
		size = new System.Drawing.Size(70, 13);
		label14.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Layout Name";
		System.Windows.Forms.TextBox textBox3 = this.txtName;
		location = new System.Drawing.Point(96, 19);
		textBox3.Location = location;
		this.txtName.Name = "txtName";
		System.Windows.Forms.TextBox textBox4 = this.txtName;
		size = new System.Drawing.Size(192, 20);
		textBox4.Size = size;
		this.txtName.TabIndex = 1;
		this.comLayouts.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.comLayouts;
		location = new System.Drawing.Point(103, 12);
		comboBox3.Location = location;
		this.comLayouts.Name = "comLayouts";
		System.Windows.Forms.ComboBox comboBox4 = this.comLayouts;
		size = new System.Drawing.Size(158, 21);
		comboBox4.Size = size;
		this.comLayouts.TabIndex = 0;
		this.Label7.AutoSize = true;
		this.Label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label15 = this.Label7;
		location = new System.Drawing.Point(12, 15);
		label15.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label16 = this.Label7;
		size = new System.Drawing.Size(81, 13);
		label16.Size = size;
		this.Label7.TabIndex = 215;
		this.Label7.Text = "Current Layouts";
		this.btnEdit.Enabled = false;
		this.btnEdit.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button = this.btnEdit;
		location = new System.Drawing.Point(273, 8);
		button.Location = location;
		this.btnEdit.Name = "btnEdit";
		System.Windows.Forms.Button button2 = this.btnEdit;
		size = new System.Drawing.Size(88, 26);
		button2.Size = size;
		this.btnEdit.TabIndex = 216;
		this.btnEdit.Text = "&Edit Layout";
		this.btnEdit.UseVisualStyleBackColor = true;
		this.btnNew.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button3 = this.btnNew;
		location = new System.Drawing.Point(557, 8);
		button3.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button4 = this.btnNew;
		size = new System.Drawing.Size(88, 26);
		button4.Size = size;
		this.btnNew.TabIndex = 217;
		this.btnNew.Text = "&New Layout";
		this.btnNew.UseVisualStyleBackColor = true;
		this.dlgFont.ShowApply = true;
		this.btnFont.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button5 = this.btnFont;
		location = new System.Drawing.Point(651, 7);
		button5.Location = location;
		this.btnFont.Name = "btnFont";
		System.Windows.Forms.Button button6 = this.btnFont;
		size = new System.Drawing.Size(88, 26);
		button6.Size = size;
		this.btnFont.TabIndex = 219;
		this.btnFont.Text = "Display &Font...";
		this.btnFont.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		this.btnSave.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button7 = this.btnSave;
		location = new System.Drawing.Point(463, 8);
		button7.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button8 = this.btnSave;
		size = new System.Drawing.Size(88, 26);
		button8.Size = size;
		this.btnSave.TabIndex = 218;
		this.btnSave.Text = "&Save Layout";
		this.btnSave.UseVisualStyleBackColor = true;
		this.TabControl1.Controls.Add(this.TabPage1);
		this.TabControl1.Controls.Add(this.TabPage2);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(8, 154);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(735, 272);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 220;
		this.TabPage1.Controls.Add(this.chkKey);
		this.TabPage1.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(727, 246);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Key Mapping";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.chkKey.AutoSize = true;
		this.chkKey.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.CheckBox checkBox7 = this.chkKey;
		location = new System.Drawing.Point(12, 222);
		checkBox7.Location = location;
		this.chkKey.Name = "chkKey";
		System.Windows.Forms.CheckBox checkBox8 = this.chkKey;
		size = new System.Drawing.Size(136, 17);
		checkBox8.Size = size;
		this.chkKey.TabIndex = 293;
		this.chkKey.Text = "Trace Keyboard Stroke";
		this.chkKey.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.Button21);
		this.GroupBox1.Controls.Add(this.chkRShift);
		this.GroupBox1.Controls.Add(this.chkLShift);
		this.GroupBox1.Controls.Add(this.Button30);
		this.GroupBox1.Controls.Add(this.Button29);
		this.GroupBox1.Controls.Add(this.Button28);
		this.GroupBox1.Controls.Add(this.Button27);
		this.GroupBox1.Controls.Add(this.Button26);
		this.GroupBox1.Controls.Add(this.Button23);
		this.GroupBox1.Controls.Add(this.Button24);
		this.GroupBox1.Controls.Add(this.Button25);
		this.GroupBox1.Controls.Add(this.Button20);
		this.GroupBox1.Controls.Add(this.Button22);
		this.GroupBox1.Controls.Add(this.Button17);
		this.GroupBox1.Controls.Add(this.Button18);
		this.GroupBox1.Controls.Add(this.Button19);
		this.GroupBox1.Controls.Add(this.Button16);
		this.GroupBox1.Controls.Add(this.Button15);
		this.GroupBox1.Controls.Add(this.Button14);
		this.GroupBox1.Controls.Add(this.Button11);
		this.GroupBox1.Controls.Add(this.Button13);
		this.GroupBox1.Controls.Add(this.Button12);
		this.GroupBox1.Controls.Add(this.Button10);
		this.GroupBox1.Controls.Add(this.Button9);
		this.GroupBox1.Controls.Add(this.Button8);
		this.GroupBox1.Controls.Add(this.Button7);
		this.GroupBox1.Controls.Add(this.MyButton48);
		this.GroupBox1.Controls.Add(this.btnRShift);
		this.GroupBox1.Controls.Add(this.MyButton47);
		this.GroupBox1.Controls.Add(this.Button5);
		this.GroupBox1.Controls.Add(this.MyButton46);
		this.GroupBox1.Controls.Add(this.MyButton45);
		this.GroupBox1.Controls.Add(this.MyButton44);
		this.GroupBox1.Controls.Add(this.MyButton43);
		this.GroupBox1.Controls.Add(this.MyButton42);
		this.GroupBox1.Controls.Add(this.Button4);
		this.GroupBox1.Controls.Add(this.MyButton41);
		this.GroupBox1.Controls.Add(this.MyButton40);
		this.GroupBox1.Controls.Add(this.btnLShift);
		this.GroupBox1.Controls.Add(this.Button2);
		this.GroupBox1.Controls.Add(this.MyButton39);
		this.GroupBox1.Controls.Add(this.Button1);
		this.GroupBox1.Controls.Add(this.MyButton29);
		this.GroupBox1.Controls.Add(this.MyButton30);
		this.GroupBox1.Controls.Add(this.MyButton31);
		this.GroupBox1.Controls.Add(this.MyButton32);
		this.GroupBox1.Controls.Add(this.MyButton33);
		this.GroupBox1.Controls.Add(this.MyButton34);
		this.GroupBox1.Controls.Add(this.MyButton35);
		this.GroupBox1.Controls.Add(this.MyButton36);
		this.GroupBox1.Controls.Add(this.MyButton37);
		this.GroupBox1.Controls.Add(this.MyButton38);
		this.GroupBox1.Controls.Add(this.MyButton28);
		this.GroupBox1.Controls.Add(this.MyButton19);
		this.GroupBox1.Controls.Add(this.MyButton20);
		this.GroupBox1.Controls.Add(this.MyButton21);
		this.GroupBox1.Controls.Add(this.MyButton22);
		this.GroupBox1.Controls.Add(this.MyButton23);
		this.GroupBox1.Controls.Add(this.MyButton24);
		this.GroupBox1.Controls.Add(this.MyButton25);
		this.GroupBox1.Controls.Add(this.MyButton26);
		this.GroupBox1.Controls.Add(this.MyButton27);
		this.GroupBox1.Controls.Add(this.MyButton10);
		this.GroupBox1.Controls.Add(this.MyButton11);
		this.GroupBox1.Controls.Add(this.MyButton12);
		this.GroupBox1.Controls.Add(this.MyButton13);
		this.GroupBox1.Controls.Add(this.MyButton14);
		this.GroupBox1.Controls.Add(this.MyButton15);
		this.GroupBox1.Controls.Add(this.MyButton16);
		this.GroupBox1.Controls.Add(this.MyButton17);
		this.GroupBox1.Controls.Add(this.MyButton18);
		this.GroupBox1.Controls.Add(this.MyButton9);
		this.GroupBox1.Controls.Add(this.MyButton8);
		this.GroupBox1.Controls.Add(this.MyButton7);
		this.GroupBox1.Controls.Add(this.MyButton6);
		this.GroupBox1.Controls.Add(this.MyButton5);
		this.GroupBox1.Controls.Add(this.MyButton4);
		this.GroupBox1.Controls.Add(this.MyButton3);
		this.GroupBox1.Controls.Add(this.MyButton2);
		this.GroupBox1.Controls.Add(this.MyButton1);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(6, 6);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(713, 207);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 213;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Layout";
		this.Button21.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button21.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button9 = this.Button21;
		location = new System.Drawing.Point(566, 55);
		button9.Location = location;
		this.Button21.Name = "Button21";
		System.Windows.Forms.Button button10 = this.Button21;
		size = new System.Drawing.Size(30, 30);
		button10.Size = size;
		this.Button21.TabIndex = 280;
		this.Button21.Tag = "103";
		this.Button21.Text = "7";
		this.Button21.UseVisualStyleBackColor = true;
		this.chkRShift.AutoSize = true;
		this.chkRShift.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.chkRShift.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.CheckBox checkBox9 = this.chkRShift;
		location = new System.Drawing.Point(464, 135);
		checkBox9.Location = location;
		this.chkRShift.Name = "chkRShift";
		System.Windows.Forms.CheckBox checkBox10 = this.chkRShift;
		size = new System.Drawing.Size(15, 14);
		checkBox10.Size = size;
		this.chkRShift.TabIndex = 291;
		this.chkRShift.TabStop = false;
		this.chkRShift.UseVisualStyleBackColor = false;
		this.chkLShift.AutoSize = true;
		this.chkLShift.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.chkLShift.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.CheckBox checkBox11 = this.chkLShift;
		location = new System.Drawing.Point(16, 135);
		checkBox11.Location = location;
		this.chkLShift.Name = "chkLShift";
		System.Windows.Forms.CheckBox checkBox12 = this.chkLShift;
		size = new System.Drawing.Size(15, 14);
		checkBox12.Size = size;
		this.chkLShift.TabIndex = 290;
		this.chkLShift.TabStop = false;
		this.chkLShift.UseVisualStyleBackColor = false;
		this.Button30.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button30.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button11 = this.Button30;
		location = new System.Drawing.Point(638, 163);
		button11.Location = location;
		this.Button30.Name = "Button30";
		System.Windows.Forms.Button button12 = this.Button30;
		size = new System.Drawing.Size(30, 30);
		button12.Size = size;
		this.Button30.TabIndex = 289;
		this.Button30.Text = ".";
		this.Button30.UseVisualStyleBackColor = true;
		this.Button29.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button29.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button13 = this.Button29;
		location = new System.Drawing.Point(674, 127);
		button13.Location = location;
		this.Button29.Name = "Button29";
		System.Windows.Forms.Button button14 = this.Button29;
		size = new System.Drawing.Size(30, 66);
		button14.Size = size;
		this.Button29.TabIndex = 288;
		this.Button29.UseVisualStyleBackColor = true;
		this.Button28.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button28.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button15 = this.Button28;
		location = new System.Drawing.Point(674, 55);
		button15.Location = location;
		this.Button28.Name = "Button28";
		System.Windows.Forms.Button button16 = this.Button28;
		size = new System.Drawing.Size(30, 66);
		button16.Size = size;
		this.Button28.TabIndex = 287;
		this.Button28.Text = "+";
		this.Button28.UseVisualStyleBackColor = true;
		this.Button27.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button27.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button17 = this.Button27;
		location = new System.Drawing.Point(674, 19);
		button17.Location = location;
		this.Button27.Name = "Button27";
		System.Windows.Forms.Button button18 = this.Button27;
		size = new System.Drawing.Size(30, 30);
		button18.Size = size;
		this.Button27.TabIndex = 286;
		this.Button27.Text = "-";
		this.Button27.UseVisualStyleBackColor = true;
		this.Button26.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button26.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button19 = this.Button26;
		location = new System.Drawing.Point(566, 163);
		button19.Location = location;
		this.Button26.Name = "Button26";
		System.Windows.Forms.Button button20 = this.Button26;
		size = new System.Drawing.Size(66, 30);
		button20.Size = size;
		this.Button26.TabIndex = 285;
		this.Button26.Tag = "96";
		this.Button26.Text = "0";
		this.Button26.UseVisualStyleBackColor = true;
		this.Button23.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button23.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button21 = this.Button23;
		location = new System.Drawing.Point(638, 19);
		button21.Location = location;
		this.Button23.Name = "Button23";
		System.Windows.Forms.Button button22 = this.Button23;
		size = new System.Drawing.Size(30, 30);
		button22.Size = size;
		this.Button23.TabIndex = 284;
		this.Button23.Text = "*";
		this.Button23.UseVisualStyleBackColor = true;
		this.Button24.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button24.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button23 = this.Button24;
		location = new System.Drawing.Point(566, 19);
		button23.Location = location;
		this.Button24.Name = "Button24";
		System.Windows.Forms.Button button24 = this.Button24;
		size = new System.Drawing.Size(30, 30);
		button24.Size = size;
		this.Button24.TabIndex = 283;
		this.Button24.UseVisualStyleBackColor = true;
		this.Button25.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button25.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button25 = this.Button25;
		location = new System.Drawing.Point(602, 19);
		button25.Location = location;
		this.Button25.Name = "Button25";
		System.Windows.Forms.Button button26 = this.Button25;
		size = new System.Drawing.Size(30, 30);
		button26.Size = size;
		this.Button25.TabIndex = 282;
		this.Button25.Text = "/";
		this.Button25.UseVisualStyleBackColor = true;
		this.Button20.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button20.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button27 = this.Button20;
		location = new System.Drawing.Point(638, 55);
		button27.Location = location;
		this.Button20.Name = "Button20";
		System.Windows.Forms.Button button28 = this.Button20;
		size = new System.Drawing.Size(30, 30);
		button28.Size = size;
		this.Button20.TabIndex = 281;
		this.Button20.Tag = "105";
		this.Button20.Text = "9";
		this.Button20.UseVisualStyleBackColor = true;
		this.Button22.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button22.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button29 = this.Button22;
		location = new System.Drawing.Point(602, 55);
		button29.Location = location;
		this.Button22.Name = "Button22";
		System.Windows.Forms.Button button30 = this.Button22;
		size = new System.Drawing.Size(30, 30);
		button30.Size = size;
		this.Button22.TabIndex = 279;
		this.Button22.Tag = "104";
		this.Button22.Text = "8";
		this.Button22.UseVisualStyleBackColor = true;
		this.Button17.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button17.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button31 = this.Button17;
		location = new System.Drawing.Point(638, 91);
		button31.Location = location;
		this.Button17.Name = "Button17";
		System.Windows.Forms.Button button32 = this.Button17;
		size = new System.Drawing.Size(30, 30);
		button32.Size = size;
		this.Button17.TabIndex = 278;
		this.Button17.Tag = "102";
		this.Button17.Text = "6";
		this.Button17.UseVisualStyleBackColor = true;
		this.Button18.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button18.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button33 = this.Button18;
		location = new System.Drawing.Point(566, 91);
		button33.Location = location;
		this.Button18.Name = "Button18";
		System.Windows.Forms.Button button34 = this.Button18;
		size = new System.Drawing.Size(30, 30);
		button34.Size = size;
		this.Button18.TabIndex = 277;
		this.Button18.Tag = "100";
		this.Button18.Text = "4";
		this.Button18.UseVisualStyleBackColor = true;
		this.Button19.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button19.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button35 = this.Button19;
		location = new System.Drawing.Point(602, 91);
		button35.Location = location;
		this.Button19.Name = "Button19";
		System.Windows.Forms.Button button36 = this.Button19;
		size = new System.Drawing.Size(30, 30);
		button36.Size = size;
		this.Button19.TabIndex = 276;
		this.Button19.Tag = "101";
		this.Button19.Text = "5";
		this.Button19.UseVisualStyleBackColor = true;
		this.Button16.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button16.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button37 = this.Button16;
		location = new System.Drawing.Point(638, 127);
		button37.Location = location;
		this.Button16.Name = "Button16";
		System.Windows.Forms.Button button38 = this.Button16;
		size = new System.Drawing.Size(30, 30);
		button38.Size = size;
		this.Button16.TabIndex = 275;
		this.Button16.Tag = "99";
		this.Button16.Text = "3";
		this.Button16.UseVisualStyleBackColor = true;
		this.Button15.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button15.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button39 = this.Button15;
		location = new System.Drawing.Point(566, 127);
		button39.Location = location;
		this.Button15.Name = "Button15";
		System.Windows.Forms.Button button40 = this.Button15;
		size = new System.Drawing.Size(30, 30);
		button40.Size = size;
		this.Button15.TabIndex = 274;
		this.Button15.Tag = "97";
		this.Button15.Text = "1";
		this.Button15.UseVisualStyleBackColor = true;
		this.Button14.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button14.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button41 = this.Button14;
		location = new System.Drawing.Point(602, 127);
		button41.Location = location;
		this.Button14.Name = "Button14";
		System.Windows.Forms.Button button42 = this.Button14;
		size = new System.Drawing.Size(30, 30);
		button42.Size = size;
		this.Button14.TabIndex = 273;
		this.Button14.Tag = "98";
		this.Button14.Text = "2";
		this.Button14.UseVisualStyleBackColor = true;
		this.Button11.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button11.Image = BijoyBayanno.My.Resources.Resources.Win;
		this.Button11.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button43 = this.Button11;
		location = new System.Drawing.Point(399, 163);
		button43.Location = location;
		this.Button11.Name = "Button11";
		System.Windows.Forms.Button button44 = this.Button11;
		size = new System.Drawing.Size(42, 30);
		button44.Size = size;
		this.Button11.TabIndex = 272;
		this.Button11.UseVisualStyleBackColor = true;
		this.Button13.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button13.Image = BijoyBayanno.My.Resources.Resources.XKey;
		this.Button13.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button45 = this.Button13;
		location = new System.Drawing.Point(447, 163);
		button45.Location = location;
		this.Button13.Name = "Button13";
		System.Windows.Forms.Button button46 = this.Button13;
		size = new System.Drawing.Size(41, 30);
		button46.Size = size;
		this.Button13.TabIndex = 271;
		this.Button13.UseVisualStyleBackColor = true;
		this.Button12.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button12.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button47 = this.Button12;
		location = new System.Drawing.Point(494, 163);
		button47.Location = location;
		this.Button12.Name = "Button12";
		System.Windows.Forms.Button button48 = this.Button12;
		size = new System.Drawing.Size(42, 30);
		button48.Size = size;
		this.Button12.TabIndex = 270;
		this.Button12.Text = "Ctrl";
		this.Button12.UseVisualStyleBackColor = true;
		this.Button10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button10.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button49 = this.Button10;
		location = new System.Drawing.Point(351, 163);
		button49.Location = location;
		this.Button10.Name = "Button10";
		System.Windows.Forms.Button button50 = this.Button10;
		size = new System.Drawing.Size(42, 30);
		button50.Size = size;
		this.Button10.TabIndex = 269;
		this.Button10.Text = "Alt";
		this.Button10.UseVisualStyleBackColor = true;
		this.Button9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button9.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button51 = this.Button9;
		location = new System.Drawing.Point(102, 163);
		button51.Location = location;
		this.Button9.Name = "Button9";
		System.Windows.Forms.Button button52 = this.Button9;
		size = new System.Drawing.Size(42, 30);
		button52.Size = size;
		this.Button9.TabIndex = 268;
		this.Button9.Text = "Alt";
		this.Button9.UseVisualStyleBackColor = true;
		this.Button8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button8.Image = BijoyBayanno.My.Resources.Resources.Win;
		this.Button8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button53 = this.Button8;
		location = new System.Drawing.Point(54, 163);
		button53.Location = location;
		this.Button8.Name = "Button8";
		System.Windows.Forms.Button button54 = this.Button8;
		size = new System.Drawing.Size(42, 30);
		button54.Size = size;
		this.Button8.TabIndex = 267;
		this.Button8.UseVisualStyleBackColor = true;
		this.Button7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button55 = this.Button7;
		location = new System.Drawing.Point(6, 163);
		button55.Location = location;
		this.Button7.Name = "Button7";
		System.Windows.Forms.Button button56 = this.Button7;
		size = new System.Drawing.Size(42, 30);
		button56.Size = size;
		this.Button7.TabIndex = 266;
		this.Button7.Text = "Ctrl";
		this.Button7.UseVisualStyleBackColor = true;
		this.btnRShift.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnRShift.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button57 = this.btnRShift;
		location = new System.Drawing.Point(454, 127);
		button57.Location = location;
		this.btnRShift.Name = "btnRShift";
		System.Windows.Forms.Button button58 = this.btnRShift;
		size = new System.Drawing.Size(82, 30);
		button58.Size = size;
		this.btnRShift.TabIndex = 264;
		this.btnRShift.Text = "Shift";
		this.btnRShift.UseVisualStyleBackColor = true;
		this.Button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button59 = this.Button5;
		location = new System.Drawing.Point(471, 91);
		button59.Location = location;
		this.Button5.Name = "Button5";
		System.Windows.Forms.Button button60 = this.Button5;
		size = new System.Drawing.Size(65, 30);
		button60.Size = size;
		this.Button5.TabIndex = 262;
		this.Button5.Text = "Enter";
		this.Button5.UseVisualStyleBackColor = true;
		this.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button61 = this.Button4;
		location = new System.Drawing.Point(474, 19);
		button61.Location = location;
		this.Button4.Name = "Button4";
		System.Windows.Forms.Button button62 = this.Button4;
		size = new System.Drawing.Size(62, 30);
		button62.Size = size;
		this.Button4.TabIndex = 256;
		this.Button4.Text = "← Bksp";
		this.Button4.UseVisualStyleBackColor = true;
		this.btnLShift.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnLShift.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button63 = this.btnLShift;
		location = new System.Drawing.Point(6, 127);
		button63.Location = location;
		this.btnLShift.Name = "btnLShift";
		System.Windows.Forms.Button button64 = this.btnLShift;
		size = new System.Drawing.Size(82, 30);
		button64.Size = size;
		this.btnLShift.TabIndex = 253;
		this.btnLShift.Text = "Shift";
		this.btnLShift.UseVisualStyleBackColor = true;
		this.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button65 = this.Button2;
		location = new System.Drawing.Point(6, 91);
		button65.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button66 = this.Button2;
		size = new System.Drawing.Size(63, 30);
		button66.Size = size;
		this.Button2.TabIndex = 252;
		this.Button2.Text = "Caps";
		this.Button2.UseVisualStyleBackColor = true;
		this.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Button1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button67 = this.Button1;
		location = new System.Drawing.Point(6, 55);
		button67.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button68 = this.Button1;
		size = new System.Drawing.Size(48, 30);
		button68.Size = size;
		this.Button1.TabIndex = 250;
		this.Button1.Text = "Tab";
		this.Button1.UseVisualStyleBackColor = true;
		this.TabPage2.Controls.Add(this.Label13);
		this.TabPage2.Controls.Add(this.txtCounter);
		this.TabPage2.Controls.Add(this.btnInsert);
		this.TabPage2.Controls.Add(this.chkListG);
		this.TabPage2.Controls.Add(this.Label11);
		this.TabPage2.Controls.Add(this.Label10);
		this.TabPage2.Controls.Add(this.txtComHex);
		this.TabPage2.Controls.Add(this.txtSeqHex);
		this.TabPage2.Controls.Add(this.btnDel);
		this.TabPage2.Controls.Add(this.btnDown);
		this.TabPage2.Controls.Add(this.btnUp);
		this.TabPage2.Controls.Add(this.btnUpdate);
		this.TabPage2.Controls.Add(this.btnAdd);
		this.TabPage2.Controls.Add(this.Label9);
		this.TabPage2.Controls.Add(this.txtCom);
		this.TabPage2.Controls.Add(this.Label12);
		this.TabPage2.Controls.Add(this.Label8);
		this.TabPage2.Controls.Add(this.txtSeq);
		this.TabPage2.Controls.Add(this.dgJuks);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.TabPage2;
		size = new System.Drawing.Size(727, 246);
		tabPage6.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Conjuncts List";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label13;
		location = new System.Drawing.Point(505, 166);
		label17.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label18 = this.Label13;
		size = new System.Drawing.Size(35, 13);
		label18.Size = size;
		this.Label13.TabIndex = 19;
		this.Label13.Text = "row(s)";
		System.Windows.Forms.TextBox textBox5 = this.txtCounter;
		location = new System.Drawing.Point(468, 163);
		textBox5.Location = location;
		this.txtCounter.Name = "txtCounter";
		System.Windows.Forms.TextBox textBox6 = this.txtCounter;
		size = new System.Drawing.Size(35, 20);
		textBox6.Size = size;
		this.txtCounter.TabIndex = 18;
		this.txtCounter.Text = "1";
		this.txtCounter.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.btnInsert.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button69 = this.btnInsert;
		location = new System.Drawing.Point(451, 127);
		button69.Location = location;
		this.btnInsert.Name = "btnInsert";
		System.Windows.Forms.Button button70 = this.btnInsert;
		size = new System.Drawing.Size(81, 26);
		button70.Size = size;
		this.btnInsert.TabIndex = 17;
		this.btnInsert.Text = "&Insert";
		this.btnInsert.UseVisualStyleBackColor = true;
		this.chkListG.AutoSize = true;
		this.chkListG.Checked = true;
		this.chkListG.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox13 = this.chkListG;
		location = new System.Drawing.Point(279, 104);
		checkBox13.Location = location;
		this.chkListG.Name = "chkListG";
		System.Windows.Forms.CheckBox checkBox14 = this.chkListG;
		size = new System.Drawing.Size(256, 17);
		checkBox14.Size = size;
		this.chkListG.TabIndex = 16;
		this.chkListG.Text = "Generator existing entry from list (Recommended)";
		this.chkListG.UseVisualStyleBackColor = true;
		this.Label11.AutoSize = true;
		this.Label11.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label19 = this.Label11;
		location = new System.Drawing.Point(470, 68);
		label19.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label20 = this.Label11;
		size = new System.Drawing.Size(16, 13);
		label20.Size = size;
		this.Label11.TabIndex = 15;
		this.Label11.Text = "or";
		this.Label10.AutoSize = true;
		this.Label10.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label21 = this.Label10;
		location = new System.Drawing.Point(470, 33);
		label21.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label22 = this.Label10;
		size = new System.Drawing.Size(16, 13);
		label22.Size = size;
		this.Label10.TabIndex = 14;
		this.Label10.Text = "or";
		System.Windows.Forms.TextBox textBox7 = this.txtComHex;
		location = new System.Drawing.Point(492, 68);
		textBox7.Location = location;
		this.txtComHex.Name = "txtComHex";
		System.Windows.Forms.TextBox textBox8 = this.txtComHex;
		size = new System.Drawing.Size(222, 20);
		textBox8.Size = size;
		this.txtComHex.TabIndex = 13;
		this.txtComHex.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.TextBox textBox9 = this.txtSeqHex;
		location = new System.Drawing.Point(493, 30);
		textBox9.Location = location;
		this.txtSeqHex.Name = "txtSeqHex";
		System.Windows.Forms.TextBox textBox10 = this.txtSeqHex;
		size = new System.Drawing.Size(221, 20);
		textBox10.Size = size;
		this.txtSeqHex.TabIndex = 12;
		this.txtSeqHex.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.btnDel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button71 = this.btnDel;
		location = new System.Drawing.Point(277, 191);
		button71.Location = location;
		this.btnDel.Name = "btnDel";
		System.Windows.Forms.Button button72 = this.btnDel;
		size = new System.Drawing.Size(184, 26);
		button72.Size = size;
		this.btnDel.TabIndex = 11;
		this.btnDel.Text = "De&lete Selection";
		this.btnDel.UseVisualStyleBackColor = true;
		this.btnDown.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button73 = this.btnDown;
		location = new System.Drawing.Point(364, 159);
		button73.Location = location;
		this.btnDown.Name = "btnDown";
		System.Windows.Forms.Button button74 = this.btnDown;
		size = new System.Drawing.Size(97, 26);
		button74.Size = size;
		this.btnDown.TabIndex = 10;
		this.btnDown.Text = "Move &Down (1)";
		this.btnDown.UseVisualStyleBackColor = true;
		this.btnUp.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button75 = this.btnUp;
		location = new System.Drawing.Point(277, 159);
		button75.Location = location;
		this.btnUp.Name = "btnUp";
		System.Windows.Forms.Button button76 = this.btnUp;
		size = new System.Drawing.Size(81, 26);
		button76.Size = size;
		this.btnUp.TabIndex = 9;
		this.btnUp.Text = "Move &Up (1)";
		this.btnUp.UseVisualStyleBackColor = true;
		this.btnUpdate.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button77 = this.btnUpdate;
		location = new System.Drawing.Point(364, 127);
		button77.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button78 = this.btnUpdate;
		size = new System.Drawing.Size(81, 26);
		button78.Size = size;
		this.btnUpdate.TabIndex = 8;
		this.btnUpdate.Text = "&Update";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnAdd.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button79 = this.btnAdd;
		location = new System.Drawing.Point(277, 127);
		button79.Location = location;
		this.btnAdd.Name = "btnAdd";
		System.Windows.Forms.Button button80 = this.btnAdd;
		size = new System.Drawing.Size(81, 26);
		button80.Size = size;
		this.btnAdd.TabIndex = 7;
		this.btnAdd.Text = "&Add";
		this.btnAdd.UseVisualStyleBackColor = true;
		this.Label9.AutoSize = true;
		this.Label9.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label23 = this.Label9;
		location = new System.Drawing.Point(276, 71);
		label23.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label24 = this.Label9;
		size = new System.Drawing.Size(65, 13);
		label24.Size = size;
		this.Label9.TabIndex = 5;
		this.Label9.Text = "Combination";
		System.Windows.Forms.TextBox textBox11 = this.txtCom;
		location = new System.Drawing.Point(363, 68);
		textBox11.Location = location;
		this.txtCom.Name = "txtCom";
		System.Windows.Forms.TextBox textBox12 = this.txtCom;
		size = new System.Drawing.Size(98, 20);
		textBox12.Size = size;
		this.txtCom.TabIndex = 6;
		this.txtCom.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label12.AutoSize = true;
		this.Label12.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label25 = this.Label12;
		location = new System.Drawing.Point(533, 12);
		label25.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label26 = this.Label12;
		size = new System.Drawing.Size(144, 13);
		label26.Size = size;
		this.Label12.TabIndex = 3;
		this.Label12.Text = "Comma Separated Hex Code";
		this.Label8.AutoSize = true;
		this.Label8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Label label27 = this.Label8;
		location = new System.Drawing.Point(276, 33);
		label27.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label28 = this.Label8;
		size = new System.Drawing.Size(56, 13);
		label28.Size = size;
		this.Label8.TabIndex = 3;
		this.Label8.Text = "Sequence";
		System.Windows.Forms.TextBox textBox13 = this.txtSeq;
		location = new System.Drawing.Point(363, 30);
		textBox13.Location = location;
		this.txtSeq.Name = "txtSeq";
		System.Windows.Forms.TextBox textBox14 = this.txtSeq;
		size = new System.Drawing.Size(98, 20);
		textBox14.Size = size;
		this.txtSeq.TabIndex = 4;
		this.txtSeq.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.dgJuks.AllowDrop = true;
		this.dgJuks.AllowUserToAddRows = false;
		this.dgJuks.AllowUserToDeleteRows = false;
		this.dgJuks.AllowUserToOrderColumns = true;
		this.dgJuks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
		this.dgJuks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgJuks.Columns.AddRange(this.Column1, this.Column2);
		System.Windows.Forms.DataGridView dataGridView = this.dgJuks;
		location = new System.Drawing.Point(6, 6);
		dataGridView.Location = location;
		this.dgJuks.MultiSelect = false;
		this.dgJuks.Name = "dgJuks";
		this.dgJuks.ReadOnly = true;
		this.dgJuks.RowHeadersVisible = false;
		this.dgJuks.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
		this.dgJuks.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.dgJuks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgJuks.ShowEditingIcon = false;
		System.Windows.Forms.DataGridView dataGridView2 = this.dgJuks;
		size = new System.Drawing.Size(236, 234);
		dataGridView2.Size = size;
		this.dgJuks.TabIndex = 2;
		this.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.Column1.HeaderText = "Sequence";
		this.Column1.Name = "Column1";
		this.Column1.ReadOnly = true;
		this.Column1.ToolTipText = "Sequence";
		this.Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.Column2.HeaderText = "Combination";
		this.Column2.Name = "Column2";
		this.Column2.ReadOnly = true;
		this.Column2.ToolTipText = "Combination";
		this.btnCancel.Enabled = false;
		this.btnCancel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		System.Windows.Forms.Button button81 = this.btnCancel;
		location = new System.Drawing.Point(368, 8);
		button81.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button82 = this.btnCancel;
		size = new System.Drawing.Size(88, 26);
		button82.Size = size;
		this.btnCancel.TabIndex = 221;
		this.btnCancel.Text = "&Finish Editing";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.ToolTips.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
		this.ToolTips.ToolTipTitle = "Editing Information";
		this.MyButton48.ForeColor = System.Drawing.SystemColors.ControlText;
		BijoyBayanno.myButton myButton2 = this.MyButton48;
		location = new System.Drawing.Point(150, 163);
		myButton2.Location = location;
		this.MyButton48.Name = "MyButton48";
		this.MyButton48.NormalKey = "";
		this.MyButton48.NormalKeyOption = null;
		this.MyButton48.ShiftKey = null;
		this.MyButton48.ShiftKeyOption = null;
		this.MyButton48.ShiftState = false;
		BijoyBayanno.myButton myButton3 = this.MyButton48;
		size = new System.Drawing.Size(195, 30);
		myButton3.Size = size;
		this.MyButton48.TabIndex = 265;
		this.MyButton48.Tag = "32";
		BijoyBayanno.myButton myButton4 = this.MyButton47;
		location = new System.Drawing.Point(418, 127);
		myButton4.Location = location;
		this.MyButton47.Name = "MyButton47";
		this.MyButton47.NormalKey = "/";
		this.MyButton47.NormalKeyOption = null;
		this.MyButton47.ShiftKey = "?";
		this.MyButton47.ShiftKeyOption = null;
		this.MyButton47.ShiftState = false;
		BijoyBayanno.myButton myButton5 = this.MyButton47;
		size = new System.Drawing.Size(30, 30);
		myButton5.Size = size;
		this.MyButton47.TabIndex = 263;
		this.MyButton47.Tag = "191";
		BijoyBayanno.myButton myButton6 = this.MyButton46;
		location = new System.Drawing.Point(435, 91);
		myButton6.Location = location;
		this.MyButton46.Name = "MyButton46";
		this.MyButton46.NormalKey = "'";
		this.MyButton46.NormalKeyOption = null;
		this.MyButton46.ShiftKey = "\"";
		this.MyButton46.ShiftKeyOption = null;
		this.MyButton46.ShiftState = false;
		BijoyBayanno.myButton myButton7 = this.MyButton46;
		size = new System.Drawing.Size(30, 30);
		myButton7.Size = size;
		this.MyButton46.TabIndex = 261;
		this.MyButton46.Tag = "222";
		BijoyBayanno.myButton myButton8 = this.MyButton45;
		location = new System.Drawing.Point(399, 91);
		myButton8.Location = location;
		this.MyButton45.Name = "MyButton45";
		this.MyButton45.NormalKey = ";";
		this.MyButton45.NormalKeyOption = null;
		this.MyButton45.ShiftKey = ":";
		this.MyButton45.ShiftKeyOption = null;
		this.MyButton45.ShiftState = false;
		BijoyBayanno.myButton myButton9 = this.MyButton45;
		size = new System.Drawing.Size(30, 30);
		myButton9.Size = size;
		this.MyButton45.TabIndex = 260;
		this.MyButton45.Tag = "186";
		BijoyBayanno.myButton myButton10 = this.MyButton44;
		location = new System.Drawing.Point(492, 55);
		myButton10.Location = location;
		this.MyButton44.Name = "MyButton44";
		this.MyButton44.NormalKey = "\\";
		this.MyButton44.NormalKeyOption = null;
		this.MyButton44.ShiftKey = "|";
		this.MyButton44.ShiftKeyOption = null;
		this.MyButton44.ShiftState = false;
		BijoyBayanno.myButton myButton11 = this.MyButton44;
		size = new System.Drawing.Size(44, 30);
		myButton11.Size = size;
		this.MyButton44.TabIndex = 259;
		this.MyButton44.Tag = "220";
		BijoyBayanno.myButton myButton12 = this.MyButton43;
		location = new System.Drawing.Point(456, 55);
		myButton12.Location = location;
		this.MyButton43.Name = "MyButton43";
		this.MyButton43.NormalKey = "]";
		this.MyButton43.NormalKeyOption = null;
		this.MyButton43.ShiftKey = "}";
		this.MyButton43.ShiftKeyOption = null;
		this.MyButton43.ShiftState = false;
		BijoyBayanno.myButton myButton13 = this.MyButton43;
		size = new System.Drawing.Size(30, 30);
		myButton13.Size = size;
		this.MyButton43.TabIndex = 258;
		this.MyButton43.Tag = "221";
		BijoyBayanno.myButton myButton14 = this.MyButton42;
		location = new System.Drawing.Point(420, 55);
		myButton14.Location = location;
		this.MyButton42.Name = "MyButton42";
		this.MyButton42.NormalKey = "[";
		this.MyButton42.NormalKeyOption = null;
		this.MyButton42.ShiftKey = "{";
		this.MyButton42.ShiftKeyOption = null;
		this.MyButton42.ShiftState = false;
		BijoyBayanno.myButton myButton15 = this.MyButton42;
		size = new System.Drawing.Size(30, 30);
		myButton15.Size = size;
		this.MyButton42.TabIndex = 257;
		this.MyButton42.Tag = "219";
		BijoyBayanno.myButton myButton16 = this.MyButton41;
		location = new System.Drawing.Point(438, 19);
		myButton16.Location = location;
		this.MyButton41.Name = "MyButton41";
		this.MyButton41.NormalKey = "=";
		this.MyButton41.NormalKeyOption = null;
		this.MyButton41.ShiftKey = "+";
		this.MyButton41.ShiftKeyOption = null;
		this.MyButton41.ShiftState = false;
		BijoyBayanno.myButton myButton17 = this.MyButton41;
		size = new System.Drawing.Size(30, 30);
		myButton17.Size = size;
		this.MyButton41.TabIndex = 255;
		this.MyButton41.Tag = "187";
		BijoyBayanno.myButton myButton18 = this.MyButton40;
		location = new System.Drawing.Point(402, 19);
		myButton18.Location = location;
		this.MyButton40.Name = "MyButton40";
		this.MyButton40.NormalKey = "-";
		this.MyButton40.NormalKeyOption = null;
		this.MyButton40.ShiftKey = "_";
		this.MyButton40.ShiftKeyOption = null;
		this.MyButton40.ShiftState = false;
		BijoyBayanno.myButton myButton19 = this.MyButton40;
		size = new System.Drawing.Size(30, 30);
		myButton19.Size = size;
		this.MyButton40.TabIndex = 254;
		this.MyButton40.Tag = "189";
		this.MyButton39.ForeColor = System.Drawing.SystemColors.ControlText;
		BijoyBayanno.myButton myButton20 = this.MyButton39;
		location = new System.Drawing.Point(6, 19);
		myButton20.Location = location;
		this.MyButton39.Name = "MyButton39";
		this.MyButton39.NormalKey = "`";
		this.MyButton39.NormalKeyOption = null;
		this.MyButton39.ShiftKey = "~";
		this.MyButton39.ShiftKeyOption = null;
		this.MyButton39.ShiftState = false;
		BijoyBayanno.myButton myButton21 = this.MyButton39;
		size = new System.Drawing.Size(30, 30);
		myButton21.Size = size;
		this.MyButton39.TabIndex = 251;
		this.MyButton39.Tag = "192";
		BijoyBayanno.myButton myButton22 = this.MyButton29;
		location = new System.Drawing.Point(366, 19);
		myButton22.Location = location;
		this.MyButton29.Name = "MyButton29";
		this.MyButton29.NormalKey = "0";
		this.MyButton29.NormalKeyOption = null;
		this.MyButton29.ShiftKey = ")";
		this.MyButton29.ShiftKeyOption = null;
		this.MyButton29.ShiftState = false;
		BijoyBayanno.myButton myButton23 = this.MyButton29;
		size = new System.Drawing.Size(30, 30);
		myButton23.Size = size;
		this.MyButton29.TabIndex = 249;
		this.MyButton29.Tag = "48";
		BijoyBayanno.myButton myButton24 = this.MyButton30;
		location = new System.Drawing.Point(330, 19);
		myButton24.Location = location;
		this.MyButton30.Name = "MyButton30";
		this.MyButton30.NormalKey = "9";
		this.MyButton30.NormalKeyOption = null;
		this.MyButton30.ShiftKey = "(";
		this.MyButton30.ShiftKeyOption = null;
		this.MyButton30.ShiftState = false;
		BijoyBayanno.myButton myButton25 = this.MyButton30;
		size = new System.Drawing.Size(30, 30);
		myButton25.Size = size;
		this.MyButton30.TabIndex = 248;
		this.MyButton30.Tag = "57";
		BijoyBayanno.myButton myButton26 = this.MyButton31;
		location = new System.Drawing.Point(294, 19);
		myButton26.Location = location;
		this.MyButton31.Name = "MyButton31";
		this.MyButton31.NormalKey = "8";
		this.MyButton31.NormalKeyOption = null;
		this.MyButton31.ShiftKey = "*";
		this.MyButton31.ShiftKeyOption = null;
		this.MyButton31.ShiftState = false;
		BijoyBayanno.myButton myButton27 = this.MyButton31;
		size = new System.Drawing.Size(30, 30);
		myButton27.Size = size;
		this.MyButton31.TabIndex = 247;
		this.MyButton31.Tag = "56";
		BijoyBayanno.myButton myButton28 = this.MyButton32;
		location = new System.Drawing.Point(258, 19);
		myButton28.Location = location;
		this.MyButton32.Name = "MyButton32";
		this.MyButton32.NormalKey = "7";
		this.MyButton32.NormalKeyOption = null;
		this.MyButton32.ShiftKey = "&";
		this.MyButton32.ShiftKeyOption = null;
		this.MyButton32.ShiftState = false;
		BijoyBayanno.myButton myButton29 = this.MyButton32;
		size = new System.Drawing.Size(30, 30);
		myButton29.Size = size;
		this.MyButton32.TabIndex = 246;
		this.MyButton32.Tag = "55";
		BijoyBayanno.myButton myButton30 = this.MyButton33;
		location = new System.Drawing.Point(222, 19);
		myButton30.Location = location;
		this.MyButton33.Name = "MyButton33";
		this.MyButton33.NormalKey = "6";
		this.MyButton33.NormalKeyOption = null;
		this.MyButton33.ShiftKey = "^";
		this.MyButton33.ShiftKeyOption = null;
		this.MyButton33.ShiftState = false;
		BijoyBayanno.myButton myButton31 = this.MyButton33;
		size = new System.Drawing.Size(30, 30);
		myButton31.Size = size;
		this.MyButton33.TabIndex = 245;
		this.MyButton33.Tag = "54";
		BijoyBayanno.myButton myButton32 = this.MyButton34;
		location = new System.Drawing.Point(186, 19);
		myButton32.Location = location;
		this.MyButton34.Name = "MyButton34";
		this.MyButton34.NormalKey = "5";
		this.MyButton34.NormalKeyOption = null;
		this.MyButton34.ShiftKey = "%";
		this.MyButton34.ShiftKeyOption = null;
		this.MyButton34.ShiftState = false;
		BijoyBayanno.myButton myButton33 = this.MyButton34;
		size = new System.Drawing.Size(30, 30);
		myButton33.Size = size;
		this.MyButton34.TabIndex = 244;
		this.MyButton34.Tag = "53";
		BijoyBayanno.myButton myButton34 = this.MyButton35;
		location = new System.Drawing.Point(150, 19);
		myButton34.Location = location;
		this.MyButton35.Name = "MyButton35";
		this.MyButton35.NormalKey = "4";
		this.MyButton35.NormalKeyOption = null;
		this.MyButton35.ShiftKey = "$";
		this.MyButton35.ShiftKeyOption = null;
		this.MyButton35.ShiftState = false;
		BijoyBayanno.myButton myButton35 = this.MyButton35;
		size = new System.Drawing.Size(30, 30);
		myButton35.Size = size;
		this.MyButton35.TabIndex = 243;
		this.MyButton35.Tag = "52";
		BijoyBayanno.myButton myButton36 = this.MyButton36;
		location = new System.Drawing.Point(114, 19);
		myButton36.Location = location;
		this.MyButton36.Name = "MyButton36";
		this.MyButton36.NormalKey = "3";
		this.MyButton36.NormalKeyOption = null;
		this.MyButton36.ShiftKey = "#";
		this.MyButton36.ShiftKeyOption = null;
		this.MyButton36.ShiftState = false;
		BijoyBayanno.myButton myButton37 = this.MyButton36;
		size = new System.Drawing.Size(30, 30);
		myButton37.Size = size;
		this.MyButton36.TabIndex = 242;
		this.MyButton36.Tag = "51";
		BijoyBayanno.myButton myButton38 = this.MyButton37;
		location = new System.Drawing.Point(78, 19);
		myButton38.Location = location;
		this.MyButton37.Name = "MyButton37";
		this.MyButton37.NormalKey = "2";
		this.MyButton37.NormalKeyOption = null;
		this.MyButton37.ShiftKey = "@";
		this.MyButton37.ShiftKeyOption = null;
		this.MyButton37.ShiftState = false;
		BijoyBayanno.myButton myButton39 = this.MyButton37;
		size = new System.Drawing.Size(30, 30);
		myButton39.Size = size;
		this.MyButton37.TabIndex = 241;
		this.MyButton37.Tag = "50";
		this.MyButton38.ForeColor = System.Drawing.SystemColors.ControlText;
		BijoyBayanno.myButton myButton40 = this.MyButton38;
		location = new System.Drawing.Point(42, 19);
		myButton40.Location = location;
		this.MyButton38.Name = "MyButton38";
		this.MyButton38.NormalKey = "1";
		this.MyButton38.NormalKeyOption = null;
		this.MyButton38.ShiftKey = "!";
		this.MyButton38.ShiftKeyOption = null;
		this.MyButton38.ShiftState = false;
		BijoyBayanno.myButton myButton41 = this.MyButton38;
		size = new System.Drawing.Size(30, 30);
		myButton41.Size = size;
		this.MyButton38.TabIndex = 240;
		this.MyButton38.Tag = "49";
		BijoyBayanno.myButton myButton42 = this.MyButton28;
		location = new System.Drawing.Point(384, 55);
		myButton42.Location = location;
		this.MyButton28.Name = "MyButton28";
		this.MyButton28.NormalKey = "p";
		this.MyButton28.NormalKeyOption = null;
		this.MyButton28.ShiftKey = "P";
		this.MyButton28.ShiftKeyOption = null;
		this.MyButton28.ShiftState = false;
		BijoyBayanno.myButton myButton43 = this.MyButton28;
		size = new System.Drawing.Size(30, 30);
		myButton43.Size = size;
		this.MyButton28.TabIndex = 16;
		this.MyButton28.Tag = "80";
		BijoyBayanno.myButton myButton44 = this.MyButton19;
		location = new System.Drawing.Point(348, 55);
		myButton44.Location = location;
		this.MyButton19.Name = "MyButton19";
		this.MyButton19.NormalKey = "o";
		this.MyButton19.NormalKeyOption = null;
		this.MyButton19.ShiftKey = "O";
		this.MyButton19.ShiftKeyOption = null;
		this.MyButton19.ShiftState = false;
		BijoyBayanno.myButton myButton45 = this.MyButton19;
		size = new System.Drawing.Size(30, 30);
		myButton45.Size = size;
		this.MyButton19.TabIndex = 15;
		this.MyButton19.Tag = "79";
		BijoyBayanno.myButton myButton46 = this.MyButton20;
		location = new System.Drawing.Point(312, 55);
		myButton46.Location = location;
		this.MyButton20.Name = "MyButton20";
		this.MyButton20.NormalKey = "i";
		this.MyButton20.NormalKeyOption = null;
		this.MyButton20.ShiftKey = "I";
		this.MyButton20.ShiftKeyOption = null;
		this.MyButton20.ShiftState = false;
		BijoyBayanno.myButton myButton47 = this.MyButton20;
		size = new System.Drawing.Size(30, 30);
		myButton47.Size = size;
		this.MyButton20.TabIndex = 9;
		this.MyButton20.Tag = "73";
		BijoyBayanno.myButton myButton48 = this.MyButton21;
		location = new System.Drawing.Point(276, 55);
		myButton48.Location = location;
		this.MyButton21.Name = "MyButton21";
		this.MyButton21.NormalKey = "u";
		this.MyButton21.NormalKeyOption = null;
		this.MyButton21.ShiftKey = "U";
		this.MyButton21.ShiftKeyOption = null;
		this.MyButton21.ShiftState = false;
		BijoyBayanno.myButton myButton49 = this.MyButton21;
		size = new System.Drawing.Size(30, 30);
		myButton49.Size = size;
		this.MyButton21.TabIndex = 21;
		this.MyButton21.Tag = "85";
		BijoyBayanno.myButton myButton50 = this.MyButton22;
		location = new System.Drawing.Point(240, 55);
		myButton50.Location = location;
		this.MyButton22.Name = "MyButton22";
		this.MyButton22.NormalKey = "y";
		this.MyButton22.NormalKeyOption = null;
		this.MyButton22.ShiftKey = "Y";
		this.MyButton22.ShiftKeyOption = null;
		this.MyButton22.ShiftState = false;
		BijoyBayanno.myButton myButton51 = this.MyButton22;
		size = new System.Drawing.Size(30, 30);
		myButton51.Size = size;
		this.MyButton22.TabIndex = 25;
		this.MyButton22.Tag = "89";
		BijoyBayanno.myButton myButton52 = this.MyButton23;
		location = new System.Drawing.Point(204, 55);
		myButton52.Location = location;
		this.MyButton23.Name = "MyButton23";
		this.MyButton23.NormalKey = "t";
		this.MyButton23.NormalKeyOption = null;
		this.MyButton23.ShiftKey = "T";
		this.MyButton23.ShiftKeyOption = null;
		this.MyButton23.ShiftState = false;
		BijoyBayanno.myButton myButton53 = this.MyButton23;
		size = new System.Drawing.Size(30, 30);
		myButton53.Size = size;
		this.MyButton23.TabIndex = 20;
		this.MyButton23.Tag = "84";
		BijoyBayanno.myButton myButton54 = this.MyButton24;
		location = new System.Drawing.Point(168, 55);
		myButton54.Location = location;
		this.MyButton24.Name = "MyButton24";
		this.MyButton24.NormalKey = "r";
		this.MyButton24.NormalKeyOption = null;
		this.MyButton24.ShiftKey = "R";
		this.MyButton24.ShiftKeyOption = null;
		this.MyButton24.ShiftState = false;
		BijoyBayanno.myButton myButton55 = this.MyButton24;
		size = new System.Drawing.Size(30, 30);
		myButton55.Size = size;
		this.MyButton24.TabIndex = 18;
		this.MyButton24.Tag = "82";
		BijoyBayanno.myButton myButton56 = this.MyButton25;
		location = new System.Drawing.Point(132, 55);
		myButton56.Location = location;
		this.MyButton25.Name = "MyButton25";
		this.MyButton25.NormalKey = "e";
		this.MyButton25.NormalKeyOption = null;
		this.MyButton25.ShiftKey = "E";
		this.MyButton25.ShiftKeyOption = null;
		this.MyButton25.ShiftState = false;
		BijoyBayanno.myButton myButton57 = this.MyButton25;
		size = new System.Drawing.Size(30, 30);
		myButton57.Size = size;
		this.MyButton25.TabIndex = 5;
		this.MyButton25.Tag = "69";
		BijoyBayanno.myButton myButton58 = this.MyButton26;
		location = new System.Drawing.Point(96, 55);
		myButton58.Location = location;
		this.MyButton26.Name = "MyButton26";
		this.MyButton26.NormalKey = "w";
		this.MyButton26.NormalKeyOption = null;
		this.MyButton26.ShiftKey = "W";
		this.MyButton26.ShiftKeyOption = null;
		this.MyButton26.ShiftState = false;
		BijoyBayanno.myButton myButton59 = this.MyButton26;
		size = new System.Drawing.Size(30, 30);
		myButton59.Size = size;
		this.MyButton26.TabIndex = 23;
		this.MyButton26.Tag = "87";
		this.MyButton27.ForeColor = System.Drawing.SystemColors.ControlText;
		BijoyBayanno.myButton myButton60 = this.MyButton27;
		location = new System.Drawing.Point(60, 55);
		myButton60.Location = location;
		this.MyButton27.Name = "MyButton27";
		this.MyButton27.NormalKey = "q";
		this.MyButton27.NormalKeyOption = null;
		this.MyButton27.ShiftKey = "Q";
		this.MyButton27.ShiftKeyOption = null;
		this.MyButton27.ShiftState = false;
		BijoyBayanno.myButton myButton61 = this.MyButton27;
		size = new System.Drawing.Size(30, 30);
		myButton61.Size = size;
		this.MyButton27.TabIndex = 17;
		this.MyButton27.Tag = "81";
		BijoyBayanno.myButton myButton62 = this.MyButton10;
		location = new System.Drawing.Point(382, 127);
		myButton62.Location = location;
		this.MyButton10.Name = "MyButton10";
		this.MyButton10.NormalKey = ".";
		this.MyButton10.NormalKeyOption = null;
		this.MyButton10.ShiftKey = ">";
		this.MyButton10.ShiftKeyOption = null;
		this.MyButton10.ShiftState = false;
		BijoyBayanno.myButton myButton63 = this.MyButton10;
		size = new System.Drawing.Size(30, 30);
		myButton63.Size = size;
		this.MyButton10.TabIndex = 229;
		this.MyButton10.Tag = "190";
		BijoyBayanno.myButton myButton64 = this.MyButton11;
		location = new System.Drawing.Point(346, 127);
		myButton64.Location = location;
		this.MyButton11.Name = "MyButton11";
		this.MyButton11.NormalKey = ",";
		this.MyButton11.NormalKeyOption = null;
		this.MyButton11.ShiftKey = "<";
		this.MyButton11.ShiftKeyOption = null;
		this.MyButton11.ShiftState = false;
		BijoyBayanno.myButton myButton65 = this.MyButton11;
		size = new System.Drawing.Size(30, 30);
		myButton65.Size = size;
		this.MyButton11.TabIndex = 228;
		this.MyButton11.Tag = "188";
		BijoyBayanno.myButton myButton66 = this.MyButton12;
		location = new System.Drawing.Point(310, 127);
		myButton66.Location = location;
		this.MyButton12.Name = "MyButton12";
		this.MyButton12.NormalKey = "m";
		this.MyButton12.NormalKeyOption = null;
		this.MyButton12.ShiftKey = "M";
		this.MyButton12.ShiftKeyOption = null;
		this.MyButton12.ShiftState = false;
		BijoyBayanno.myButton myButton67 = this.MyButton12;
		size = new System.Drawing.Size(30, 30);
		myButton67.Size = size;
		this.MyButton12.TabIndex = 13;
		this.MyButton12.Tag = "77";
		BijoyBayanno.myButton myButton68 = this.MyButton13;
		location = new System.Drawing.Point(274, 127);
		myButton68.Location = location;
		this.MyButton13.Name = "MyButton13";
		this.MyButton13.NormalKey = "n";
		this.MyButton13.NormalKeyOption = null;
		this.MyButton13.ShiftKey = "N";
		this.MyButton13.ShiftKeyOption = null;
		this.MyButton13.ShiftState = false;
		BijoyBayanno.myButton myButton69 = this.MyButton13;
		size = new System.Drawing.Size(30, 30);
		myButton69.Size = size;
		this.MyButton13.TabIndex = 14;
		this.MyButton13.Tag = "78";
		BijoyBayanno.myButton myButton70 = this.MyButton14;
		location = new System.Drawing.Point(238, 127);
		myButton70.Location = location;
		this.MyButton14.Name = "MyButton14";
		this.MyButton14.NormalKey = "b";
		this.MyButton14.NormalKeyOption = null;
		this.MyButton14.ShiftKey = "B";
		this.MyButton14.ShiftKeyOption = null;
		this.MyButton14.ShiftState = false;
		BijoyBayanno.myButton myButton71 = this.MyButton14;
		size = new System.Drawing.Size(30, 30);
		myButton71.Size = size;
		this.MyButton14.TabIndex = 2;
		this.MyButton14.Tag = "66";
		BijoyBayanno.myButton myButton72 = this.MyButton15;
		location = new System.Drawing.Point(202, 127);
		myButton72.Location = location;
		this.MyButton15.Name = "MyButton15";
		this.MyButton15.NormalKey = "v";
		this.MyButton15.NormalKeyOption = null;
		this.MyButton15.ShiftKey = "V";
		this.MyButton15.ShiftKeyOption = null;
		this.MyButton15.ShiftState = false;
		BijoyBayanno.myButton myButton73 = this.MyButton15;
		size = new System.Drawing.Size(30, 30);
		myButton73.Size = size;
		this.MyButton15.TabIndex = 22;
		this.MyButton15.Tag = "86";
		BijoyBayanno.myButton myButton74 = this.MyButton16;
		location = new System.Drawing.Point(166, 127);
		myButton74.Location = location;
		this.MyButton16.Name = "MyButton16";
		this.MyButton16.NormalKey = "c";
		this.MyButton16.NormalKeyOption = null;
		this.MyButton16.ShiftKey = "C";
		this.MyButton16.ShiftKeyOption = null;
		this.MyButton16.ShiftState = false;
		BijoyBayanno.myButton myButton75 = this.MyButton16;
		size = new System.Drawing.Size(30, 30);
		myButton75.Size = size;
		this.MyButton16.TabIndex = 3;
		this.MyButton16.Tag = "67";
		BijoyBayanno.myButton myButton76 = this.MyButton17;
		location = new System.Drawing.Point(130, 127);
		myButton76.Location = location;
		this.MyButton17.Name = "MyButton17";
		this.MyButton17.NormalKey = "x";
		this.MyButton17.NormalKeyOption = null;
		this.MyButton17.ShiftKey = "X";
		this.MyButton17.ShiftKeyOption = null;
		this.MyButton17.ShiftState = false;
		BijoyBayanno.myButton myButton77 = this.MyButton17;
		size = new System.Drawing.Size(30, 30);
		myButton77.Size = size;
		this.MyButton17.TabIndex = 24;
		this.MyButton17.Tag = "88";
		this.MyButton18.ForeColor = System.Drawing.SystemColors.ControlText;
		BijoyBayanno.myButton myButton78 = this.MyButton18;
		location = new System.Drawing.Point(94, 127);
		myButton78.Location = location;
		this.MyButton18.Name = "MyButton18";
		this.MyButton18.NormalKey = "z";
		this.MyButton18.NormalKeyOption = null;
		this.MyButton18.ShiftKey = "Z";
		this.MyButton18.ShiftKeyOption = null;
		this.MyButton18.ShiftState = false;
		BijoyBayanno.myButton myButton79 = this.MyButton18;
		size = new System.Drawing.Size(30, 30);
		myButton79.Size = size;
		this.MyButton18.TabIndex = 26;
		this.MyButton18.Tag = "90";
		BijoyBayanno.myButton myButton80 = this.MyButton9;
		location = new System.Drawing.Point(363, 91);
		myButton80.Location = location;
		this.MyButton9.Name = "MyButton9";
		this.MyButton9.NormalKey = "l";
		this.MyButton9.NormalKeyOption = null;
		this.MyButton9.ShiftKey = "L";
		this.MyButton9.ShiftKeyOption = null;
		this.MyButton9.ShiftState = false;
		BijoyBayanno.myButton myButton81 = this.MyButton9;
		size = new System.Drawing.Size(30, 30);
		myButton81.Size = size;
		this.MyButton9.TabIndex = 12;
		this.MyButton9.Tag = "76";
		BijoyBayanno.myButton myButton82 = this.MyButton8;
		location = new System.Drawing.Point(327, 91);
		myButton82.Location = location;
		this.MyButton8.Name = "MyButton8";
		this.MyButton8.NormalKey = "k";
		this.MyButton8.NormalKeyOption = null;
		this.MyButton8.ShiftKey = "K";
		this.MyButton8.ShiftKeyOption = null;
		this.MyButton8.ShiftState = false;
		BijoyBayanno.myButton myButton83 = this.MyButton8;
		size = new System.Drawing.Size(30, 30);
		myButton83.Size = size;
		this.MyButton8.TabIndex = 11;
		this.MyButton8.Tag = "75";
		BijoyBayanno.myButton myButton84 = this.MyButton7;
		location = new System.Drawing.Point(291, 91);
		myButton84.Location = location;
		this.MyButton7.Name = "MyButton7";
		this.MyButton7.NormalKey = "j";
		this.MyButton7.NormalKeyOption = null;
		this.MyButton7.ShiftKey = "J";
		this.MyButton7.ShiftKeyOption = null;
		this.MyButton7.ShiftState = false;
		BijoyBayanno.myButton myButton85 = this.MyButton7;
		size = new System.Drawing.Size(30, 30);
		myButton85.Size = size;
		this.MyButton7.TabIndex = 10;
		this.MyButton7.Tag = "74";
		BijoyBayanno.myButton myButton86 = this.MyButton6;
		location = new System.Drawing.Point(255, 91);
		myButton86.Location = location;
		this.MyButton6.Name = "MyButton6";
		this.MyButton6.NormalKey = "h";
		this.MyButton6.NormalKeyOption = null;
		this.MyButton6.ShiftKey = "H";
		this.MyButton6.ShiftKeyOption = null;
		this.MyButton6.ShiftState = false;
		BijoyBayanno.myButton myButton87 = this.MyButton6;
		size = new System.Drawing.Size(30, 30);
		myButton87.Size = size;
		this.MyButton6.TabIndex = 8;
		this.MyButton6.Tag = "72";
		BijoyBayanno.myButton myButton88 = this.MyButton5;
		location = new System.Drawing.Point(219, 91);
		myButton88.Location = location;
		this.MyButton5.Name = "MyButton5";
		this.MyButton5.NormalKey = "g";
		this.MyButton5.NormalKeyOption = null;
		this.MyButton5.ShiftKey = "G";
		this.MyButton5.ShiftKeyOption = null;
		this.MyButton5.ShiftState = false;
		BijoyBayanno.myButton myButton89 = this.MyButton5;
		size = new System.Drawing.Size(30, 30);
		myButton89.Size = size;
		this.MyButton5.TabIndex = 7;
		this.MyButton5.Tag = "71";
		BijoyBayanno.myButton myButton90 = this.MyButton4;
		location = new System.Drawing.Point(183, 91);
		myButton90.Location = location;
		this.MyButton4.Name = "MyButton4";
		this.MyButton4.NormalKey = "f";
		this.MyButton4.NormalKeyOption = null;
		this.MyButton4.ShiftKey = "F";
		this.MyButton4.ShiftKeyOption = null;
		this.MyButton4.ShiftState = false;
		BijoyBayanno.myButton myButton91 = this.MyButton4;
		size = new System.Drawing.Size(30, 30);
		myButton91.Size = size;
		this.MyButton4.TabIndex = 6;
		this.MyButton4.Tag = "70";
		BijoyBayanno.myButton myButton92 = this.MyButton3;
		location = new System.Drawing.Point(147, 91);
		myButton92.Location = location;
		this.MyButton3.Name = "MyButton3";
		this.MyButton3.NormalKey = "d";
		this.MyButton3.NormalKeyOption = null;
		this.MyButton3.ShiftKey = "D";
		this.MyButton3.ShiftKeyOption = null;
		this.MyButton3.ShiftState = false;
		BijoyBayanno.myButton myButton93 = this.MyButton3;
		size = new System.Drawing.Size(30, 30);
		myButton93.Size = size;
		this.MyButton3.TabIndex = 4;
		this.MyButton3.Tag = "68";
		BijoyBayanno.myButton myButton94 = this.MyButton2;
		location = new System.Drawing.Point(111, 91);
		myButton94.Location = location;
		this.MyButton2.Name = "MyButton2";
		this.MyButton2.NormalKey = "s";
		this.MyButton2.NormalKeyOption = null;
		this.MyButton2.ShiftKey = "S";
		this.MyButton2.ShiftKeyOption = null;
		this.MyButton2.ShiftState = false;
		BijoyBayanno.myButton myButton95 = this.MyButton2;
		size = new System.Drawing.Size(30, 30);
		myButton95.Size = size;
		this.MyButton2.TabIndex = 19;
		this.MyButton2.Tag = "83";
		this.MyButton1.ForeColor = System.Drawing.SystemColors.ControlText;
		BijoyBayanno.myButton myButton96 = this.MyButton1;
		location = new System.Drawing.Point(75, 91);
		myButton96.Location = location;
		this.MyButton1.Name = "MyButton1";
		this.MyButton1.NormalKey = "a";
		this.MyButton1.NormalKeyOption = null;
		this.MyButton1.ShiftKey = "A";
		this.MyButton1.ShiftKeyOption = null;
		this.MyButton1.ShiftState = false;
		BijoyBayanno.myButton myButton97 = this.MyButton1;
		size = new System.Drawing.Size(30, 30);
		myButton97.Size = size;
		this.MyButton1.TabIndex = 0;
		this.MyButton1.Tag = "65";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(752, 437);
		this.ClientSize = size;
		this.Controls.Add(this.btnCancel);
		this.Controls.Add(this.TabControl1);
		this.Controls.Add(this.btnFont);
		this.Controls.Add(this.btnSave);
		this.Controls.Add(this.btnNew);
		this.Controls.Add(this.btnEdit);
		this.Controls.Add(this.Label7);
		this.Controls.Add(this.comLayouts);
		this.Controls.Add(this.GroupBox2);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MaximizeBox = false;
		this.Name = "frmLayoutCreator";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Keyboard Layout Editor 1.0.1";
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.picIco16).EndInit();
		((System.ComponentModel.ISupportInitialize)this.picIco24).EndInit();
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage1.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabPage2.ResumeLayout(false);
		this.TabPage2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.dgJuks).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmLayoutCreator_Activated(object sender, EventArgs e)
	{
	}

	private void frmLayoutCreator_KeyDown(object sender, KeyEventArgs e)
	{
		foreach (Control control in GroupBox1.Controls)
		{
			if (control is myButton)
			{
				myButton myButton2 = (myButton)control;
				if (Operators.ConditionalCompareObjectEqual(myButton2.Tag, e.KeyCode, TextCompare: false))
				{
					myButton2.mButton.PerformClick();
				}
			}
		}
	}

	private void frmLayoutCreator_Load(object sender, EventArgs e)
	{
		Theme.Apply(this);
		myFunctions.SetControlStyle(txtCounter, myFunctions.Style.ES_NUMBER);
		myFunctions.SetControlStyle(comKey, myFunctions.Style.ES_UPPERCASE);
		checked
		{
			if (blankLayout.Count == 0)
			{
				comLayouts.Items.Clear();
				int num = MyProject.Forms.frmMain.comLayouts.Items.Count - 1;
				int num2 = 1;
				int num4;
				while (true)
				{
					int num3 = num2;
					num4 = num;
					if (num3 > num4)
					{
						break;
					}
					comLayouts.Items.Add(RuntimeHelpers.GetObjectValue(MyProject.Forms.frmMain.comLayouts.Items[num2]));
					num2++;
				}
				comKey.Items.Clear();
				num2 = 1;
				int num5;
				do
				{
					comKey.Items.Add("F" + Conversions.ToString(num2));
					num2++;
					num5 = num2;
					num4 = 12;
				}
				while (num5 <= num4);
				comKey.Text = "";
				foreach (Control control in GroupBox1.Controls)
				{
					if (control is myButton)
					{
						myButton myButton2 = (myButton)control;
						if (Operators.ConditionalCompareObjectNotEqual(myButton2.Tag, "", TextCompare: false))
						{
							string[] array = new string[5];
							array[0] = myButton2.NormalKey;
							array[2] = myButton2.NormalKeyOption;
							array[1] = myButton2.ShiftKey;
							array[3] = myButton2.ShiftKeyOption;
							blankLayout.Add(Conversions.ToInteger(myButton2.Tag), array);
						}
					}
				}
			}
			ToolTips.SetToolTip(chkListG, "Generate existing combination from list in Sequence textbox");
		}
	}

	private void comLayouts_MouseClick(object sender, MouseEventArgs e)
	{
		btnEdit.Enabled = Operators.CompareString(comLayouts.Text, "", TextCompare: false) != 0;
	}

	private void comLayouts_TextChanged(object sender, EventArgs e)
	{
		btnEdit.Enabled = Operators.CompareString(comLayouts.Text, "", TextCompare: false) != 0;
	}

	private void btnEdit_Click(object sender, EventArgs e)
	{
		btnCancel.Enabled = true;
		WorkLay = (comLayouts.SelectedItem is LayoutComboItem item) ? modKeyboard.Layout[item.Id] : modKeyboard.Layout[comLayouts.SelectedIndex];
		chkAlt.Enabled = true;
		chkCtrl.Enabled = true;
		chkShift.Enabled = true;
		txtIco.Enabled = true;
		comKey.Enabled = true;
		ResetLayout();
		txtName.Text = WorkLay.Name;
		txtIco.Text = WorkLay.IconName;
		chkAlt.Checked = WorkLay.Shortcut.Alt;
		chkCtrl.Checked = WorkLay.Shortcut.Ctrl;
		chkShift.Checked = WorkLay.Shortcut.Shift;
		Text = "Keyboard Layout Editor 1.0.1 || Currently editing - " + WorkLay.Name + " layout";
		checked
		{
			if (chkAlt.Checked | chkCtrl.Checked)
			{
				comKey.Text = Conversions.ToString(Strings.Chr(WorkLay.Shortcut.KeyCode));
			}
			else
			{
				comKey.Text = "F" + Conversions.ToString(WorkLay.Shortcut.KeyCode - 111);
			}
			foreach (Control control in GroupBox1.Controls)
			{
				if (!(control is myButton))
				{
					continue;
				}
				myButton myButton2 = (myButton)control;
				if (!Operators.ConditionalCompareObjectNotEqual(myButton2.Tag, "", TextCompare: false))
				{
					continue;
				}
				try
				{
					ArrayList arrayList = WorkLay.Key[Conversions.ToInteger(Convert.ChangeType(RuntimeHelpers.GetObjectValue(myButton2.Tag), TypeCode.Int16))];
					myButton2.NormalKey = Conversions.ToString(arrayList[0]);
					myButton2.NormalKeyOption = Conversions.ToString(arrayList[2]);
					myButton2.ShiftKey = Conversions.ToString(arrayList[1]);
					myButton2.ShiftKeyOption = Conversions.ToString(arrayList[3]);
					myButton2.mButton.Font = dlgFont.Font;
					if (myButton2.ShiftState & (Operators.CompareString(myButton2.ShiftKeyOption, "", TextCompare: false) != 0))
					{
						myButton2.ForeColor = Color.Red;
					}
					else if (!myButton2.ShiftState & (Operators.CompareString(myButton2.NormalKeyOption, "", TextCompare: false) != 0))
					{
						myButton2.ForeColor = Color.Red;
					}
					else
					{
						myButton2.ForeColor = Color.Black;
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					myButton2.ForeColor = Color.Black;
					ProjectData.ClearProjectError();
				}
			}
			dgJuks.Rows.Clear();
			if (WorkLay.Juk.Count <= 0)
			{
				return;
			}
			dgJuks.Rows.Add(WorkLay.Juk.Count);
			dgJuks.Font = dlgFont.Font;
			txtCom.Font = dlgFont.Font;
			txtSeq.Font = dlgFont.Font;
			int num = 0;
			foreach (string key in WorkLay.Juk.Keys)
			{
				dgJuks[0, num].Value = key;
				num++;
			}
			num = 0;
			foreach (string value in WorkLay.Juk.Values)
			{
				dgJuks[1, num].Value = value;
				num++;
			}
		}
	}

	private void btnFont_Click(object sender, EventArgs e)
	{
		if (dlgFont.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		foreach (Control control in GroupBox1.Controls)
		{
			if (!(control is myButton))
			{
				continue;
			}
			myButton myButton2 = (myButton)control;
			if (!Operators.ConditionalCompareObjectNotEqual(myButton2.Tag, "", TextCompare: false))
			{
				continue;
			}
			try
			{
				if (myButton2.ShiftState)
				{
					if (Operators.CompareString(myButton2.ShiftKey, blankLayout[Conversions.ToInteger(myButton2.Tag)][1], TextCompare: false) != 0)
					{
						myButton2.mButton.Font = dlgFont.Font;
					}
				}
				else if (Operators.CompareString(myButton2.NormalKey, blankLayout[Conversions.ToInteger(myButton2.Tag)][0], TextCompare: false) != 0)
				{
					myButton2.mButton.Font = dlgFont.Font;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
		dgJuks.Font = dlgFont.Font;
		txtSeq.Font = dlgFont.Font;
		txtCom.Font = dlgFont.Font;
	}

	private void dlgFont_Apply(object sender, EventArgs e)
	{
		btnEdit.PerformClick();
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

	private void btnNew_Click(object sender, EventArgs e)
	{
		btnCancel.Enabled = true;
		WorkLay = null;
		Text = "Keyboard Layout Editor 1.0.1 || Currently creating a new layout";
		comLayouts.Text = "";
		txtName.Text = "";
		txtIco.Text = "";
		chkAlt.Checked = false;
		chkCtrl.Checked = false;
		chkShift.Checked = false;
		dgJuks.Rows.Clear();
		dgJuks.Font = Font;
		txtSeq.Text = "";
		txtCom.Text = "";
		ResetLayout();
		comLayouts.Enabled = false;
		txtName.Enabled = true;
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		if (SaveAndLoad())
		{
			Text = "Keyboard Layout Editor 1.0.1 || Currently editing - " + WorkLay.Name + " layout";
		}
	}

	private void btnLShift_Click(object sender, EventArgs e)
	{
		chkLShift.Checked = Conversions.ToBoolean(Interaction.IIf(chkLShift.Checked, false, true));
	}

	private void btnRShift_Click(object sender, EventArgs e)
	{
		btnLShift.PerformClick();
	}

	private void chkLShift_CheckedChanged(object sender, EventArgs e)
	{
		chkRShift.Checked = chkLShift.Checked;
		foreach (Control control in GroupBox1.Controls)
		{
			if (!(control is myButton))
			{
				continue;
			}
			myButton myButton2 = (myButton)control;
			myButton2.ShiftState = chkLShift.Checked;
			try
			{
				if (myButton2.ShiftState & (Operators.CompareString(myButton2.ShiftKeyOption, "", TextCompare: false) != 0))
				{
					myButton2.ForeColor = Color.Red;
				}
				else if (!myButton2.ShiftState & (Operators.CompareString(myButton2.NormalKeyOption, "", TextCompare: false) != 0))
				{
					myButton2.ForeColor = Color.Red;
				}
				else
				{
					myButton2.ForeColor = Color.Black;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				myButton2.ForeColor = Color.Black;
				ProjectData.ClearProjectError();
			}
			try
			{
				if (myButton2.ShiftState)
				{
					if (Operators.CompareString(myButton2.ShiftKey, blankLayout[Conversions.ToInteger(myButton2.Tag)][1], TextCompare: false) != 0)
					{
						myButton2.mButton.Font = dlgFont.Font;
					}
					else
					{
						myButton2.mButton.Font = Font;
					}
				}
				else if (Operators.CompareString(myButton2.NormalKey, blankLayout[Conversions.ToInteger(myButton2.Tag)][0], TextCompare: false) != 0)
				{
					myButton2.mButton.Font = dlgFont.Font;
				}
				else
				{
					myButton2.mButton.Font = Font;
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void chkKey_CheckedChanged(object sender, EventArgs e)
	{
		KeyPreview = chkKey.Checked;
		foreach (Control control in GroupBox2.Controls)
		{
			if (control is TextBox)
			{
				TextBox textBox = (TextBox)control;
				if (chkKey.Checked)
				{
					textBox.Enabled = false;
				}
				else
				{
					textBox.Enabled = true;
				}
			}
		}
	}

	private void chkRShift_Click(object sender, EventArgs e)
	{
		chkLShift.Checked = Conversions.ToBoolean(Interaction.IIf(chkLShift.Checked, false, true));
	}

	private void dgJuks_SelectionChanged(object sender, EventArgs e)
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
				case 162:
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
							goto end_IL_0001_2;
						default:
							goto end_IL_0001;
						case 4:
							goto end_IL_0001_3;
						}
						goto default;
					}
					IL_0009:
					num = 2;
					txtSeq.Text = Conversions.ToString(dgJuks[0, dgJuks.SelectedRows[0].Index].Value);
					break;
					end_IL_0001_2:
					break;
				}
				num = 3;
				txtCom.Text = Conversions.ToString(dgJuks[1, dgJuks.SelectedRows[0].Index].Value);
				break;
				end_IL_0001:;
			}
			catch (Exception obj) when (num3 != 0 && num2 == 0)
			{
				ProjectData.SetProjectError((Exception)obj);
				try0001_dispatch = 162;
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

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private void txtIco_TextChanged(object sender, EventArgs e)
	{
		string iconPath = myFunctions.VerifyPath(MyProject.Application.Info.DirectoryPath) + "Icons\\" + Strings.Replace(txtIco.Text, ".ico", "") + ".ico";
		try
		{
			lblNotFound.Visible = false;
			using (Icon icon16 = new Icon(iconPath, 16, 16))
			{
				Image old16 = picIco16.Image;
				picIco16.Image = icon16.ToBitmap();
				if (old16 != null)
				{
					old16.Dispose();
				}
			}
			using (Icon icon24 = new Icon(iconPath, 24, 24))
			{
				Image old24 = picIco24.Image;
				picIco24.Image = icon24.ToBitmap();
				if (old24 != null)
				{
					old24.Dispose();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			picIco16.Image = null;
			picIco24.Image = null;
			lblNotFound.Visible = true;
			ProjectData.ClearProjectError();
		}
	}

	private void txtSeq_KeyUp(object sender, KeyEventArgs e)
	{
		if (!chkListG.Checked)
		{
			return;
		}
		checked
		{
			int num = dgJuks.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (txtSeq.Text.Contains(Conversions.ToString(dgJuks[0, num2].Value)))
				{
					dgJuks.Rows[num2].Selected = true;
					int selectionStart = txtSeq.SelectionStart;
					TextBox textBox = txtSeq;
					string instance = txtSeq.Text;
					object[] array = new object[2];
					DataGridViewCell dataGridViewCell = dgJuks[0, num2];
					array[0] = RuntimeHelpers.GetObjectValue(dataGridViewCell.Value);
					DataGridViewCell dataGridViewCell2 = dgJuks[1, num2];
					array[1] = RuntimeHelpers.GetObjectValue(dataGridViewCell2.Value);
					object[] array2 = array;
					bool[] array3 = new bool[2] { true, true };
					object obj = NewLateBinding.LateGet(instance, null, "Replace", array2, null, null, array3);
					if (array3[0])
					{
						dataGridViewCell.Value = RuntimeHelpers.GetObjectValue(array2[0]);
					}
					if (array3[1])
					{
						dataGridViewCell2.Value = RuntimeHelpers.GetObjectValue(array2[1]);
					}
					textBox.Text = Conversions.ToString(obj);
					txtSeq.SelectionStart = selectionStart;
					dgJuks.FirstDisplayedScrollingRowIndex = dgJuks.SelectedRows[0].Index;
				}
				num2++;
			}
		}
	}

	private bool ResetLayout()
	{
		foreach (Control control in GroupBox1.Controls)
		{
			if (control is myButton)
			{
				myButton myButton2 = (myButton)control;
				if (Operators.ConditionalCompareObjectNotEqual(myButton2.Tag, "", TextCompare: false))
				{
					string[] array = blankLayout[Conversions.ToInteger(myButton2.Tag)];
					myButton2.NormalKey = array[0];
					myButton2.NormalKeyOption = array[2];
					myButton2.ShiftKey = array[1];
					myButton2.ShiftKeyOption = array[3];
					myButton2.mButton.Font = Font;
					myButton2.ForeColor = Color.Black;
				}
			}
		}
		bool result = default(bool);
		return result;
	}

	private void btnUp_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				string value = Conversions.ToString(dgJuks[0, dgJuks.SelectedRows[0].Index - Conversions.ToInteger(txtCounter.Text)].Value);
				string value2 = Conversions.ToString(dgJuks[1, dgJuks.SelectedRows[0].Index - Conversions.ToInteger(txtCounter.Text)].Value);
				dgJuks[0, dgJuks.SelectedRows[0].Index - Conversions.ToInteger(txtCounter.Text)].Value = RuntimeHelpers.GetObjectValue(dgJuks[0, dgJuks.SelectedRows[0].Index].Value);
				dgJuks[1, dgJuks.SelectedRows[0].Index - Conversions.ToInteger(txtCounter.Text)].Value = RuntimeHelpers.GetObjectValue(dgJuks[1, dgJuks.SelectedRows[0].Index].Value);
				dgJuks[0, dgJuks.SelectedRows[0].Index].Value = value;
				dgJuks[1, dgJuks.SelectedRows[0].Index].Value = value2;
				dgJuks.Rows[dgJuks.SelectedRows[0].Index - Conversions.ToInteger(txtCounter.Text)].Selected = true;
				dgJuks.FirstDisplayedScrollingRowIndex = dgJuks.SelectedRows[0].Index;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Interaction.MsgBox("Unable to move up", MsgBoxStyle.Critical);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void btnDown_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				string value = Conversions.ToString(dgJuks[0, dgJuks.SelectedRows[0].Index + Conversions.ToInteger(txtCounter.Text)].Value);
				string value2 = Conversions.ToString(dgJuks[1, dgJuks.SelectedRows[0].Index + Conversions.ToInteger(txtCounter.Text)].Value);
				dgJuks[0, dgJuks.SelectedRows[0].Index + Conversions.ToInteger(txtCounter.Text)].Value = RuntimeHelpers.GetObjectValue(dgJuks[0, dgJuks.SelectedRows[0].Index].Value);
				dgJuks[1, dgJuks.SelectedRows[0].Index + Conversions.ToInteger(txtCounter.Text)].Value = RuntimeHelpers.GetObjectValue(dgJuks[1, dgJuks.SelectedRows[0].Index].Value);
				dgJuks[0, dgJuks.SelectedRows[0].Index].Value = value;
				dgJuks[1, dgJuks.SelectedRows[0].Index].Value = value2;
				dgJuks.Rows[dgJuks.SelectedRows[0].Index + Conversions.ToInteger(txtCounter.Text)].Selected = true;
				dgJuks.FirstDisplayedScrollingRowIndex = dgJuks.SelectedRows[0].Index;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Interaction.MsgBox("Unable to move down", MsgBoxStyle.Critical);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		if ((Operators.CompareString(txtSeq.Text, "", TextCompare: false) != 0) & (Operators.CompareString(txtCom.Text, "", TextCompare: false) != 0))
		{
			dgJuks[0, dgJuks.SelectedRows[0].Index].Value = txtSeq.Text;
			dgJuks[1, dgJuks.SelectedRows[0].Index].Value = txtCom.Text;
		}
		else
		{
			Interaction.MsgBox("Can't update blank Sequence/Combination", MsgBoxStyle.Critical);
		}
	}

	private void btnAdd_Click(object sender, EventArgs e)
	{
		checked
		{
			if ((Operators.CompareString(txtSeq.Text, "", TextCompare: false) != 0) & (Operators.CompareString(txtCom.Text, "", TextCompare: false) != 0))
			{
				int num = dgJuks.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(txtSeq.Text, dgJuks[0, num2].Value, TextCompare: false))
					{
						dgJuks.Rows[num2].Selected = true;
						Interaction.MsgBox("Sequence Already Exsist!", MsgBoxStyle.Critical);
						return;
					}
					num2++;
				}
				string[] values = new string[3] { txtSeq.Text, txtCom.Text, null };
				dgJuks.Rows.Add(values);
				txtSeq.Text = "";
				txtCom.Text = "";
				txtSeq.Focus();
			}
			else
			{
				Interaction.MsgBox("Can't add blank Sequence/Combination", MsgBoxStyle.Critical);
			}
		}
	}

	private void btnDel_Click(object sender, EventArgs e)
	{
		dgJuks.Rows.RemoveAt(dgJuks.SelectedRows[0].Index);
	}

	private void txtSeqHex_KeyUp(object sender, KeyEventArgs e)
	{
		if (!chkListG.Checked)
		{
			return;
		}
		checked
		{
			int num = dgJuks.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (txtSeq.Text.Contains(Conversions.ToString(dgJuks[0, num2].Value)))
				{
					dgJuks.Rows[num2].Selected = true;
					int selectionStart = txtSeq.SelectionStart;
					TextBox textBox = txtSeq;
					string instance = txtSeq.Text;
					object[] array = new object[2];
					DataGridViewCell dataGridViewCell = dgJuks[0, num2];
					array[0] = RuntimeHelpers.GetObjectValue(dataGridViewCell.Value);
					DataGridViewCell dataGridViewCell2 = dgJuks[1, num2];
					array[1] = RuntimeHelpers.GetObjectValue(dataGridViewCell2.Value);
					object[] array2 = array;
					bool[] array3 = new bool[2] { true, true };
					object obj = NewLateBinding.LateGet(instance, null, "Replace", array2, null, null, array3);
					if (array3[0])
					{
						dataGridViewCell.Value = RuntimeHelpers.GetObjectValue(array2[0]);
					}
					if (array3[1])
					{
						dataGridViewCell2.Value = RuntimeHelpers.GetObjectValue(array2[1]);
					}
					textBox.Text = Conversions.ToString(obj);
					txtSeq.SelectionStart = selectionStart;
					dgJuks.FirstDisplayedScrollingRowIndex = dgJuks.SelectedRows[0].Index;
				}
				num2++;
			}
		}
	}

	private void txtSeqHex_TextChanged(object sender, EventArgs e)
	{
		if (flagChar)
		{
			return;
		}
		flagHex = true;
		string text = "";
		try
		{
			string[] array = Strings.Split(txtSeqHex.Text, ",");
			int num = Information.LBound(array);
			int num2 = Information.UBound(array);
			int num3 = num;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 <= num5)
				{
					text += Conversions.ToString(Strings.ChrW(Convert.ToInt16(array[num3], 16)));
					num3 = checked(num3 + 1);
					continue;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
			txtSeq.Text = text;
		}
		flagHex = false;
	}

	private void txtComHex_TextChanged(object sender, EventArgs e)
	{
		if (flagChar)
		{
			return;
		}
		flagHex = true;
		string text = "";
		try
		{
			string[] array = Strings.Split(txtComHex.Text, ",");
			int num = Information.LBound(array);
			int num2 = Information.UBound(array);
			int num3 = num;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 <= num5)
				{
					text += Conversions.ToString(Strings.ChrW(Convert.ToInt16(array[num3], 16)));
					num3 = checked(num3 + 1);
					continue;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
			txtCom.Text = text;
		}
		flagHex = false;
	}

	private void txtSeq_TextChanged(object sender, EventArgs e)
	{
		if (flagHex)
		{
			return;
		}
		flagChar = true;
		string text = "";
		checked
		{
			try
			{
				string text2 = txtSeq.Text;
				int num = text2.Length - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						text = text + Conversion.Hex(Strings.AscW(text2.Substring(num2, 1))) + ",";
						num2++;
						continue;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			finally
			{
				if (text.Length > 0)
				{
					txtSeqHex.Text = Strings.Left(text, text.Length - 1);
				}
				if (Operators.CompareString(txtSeq.Text, "", TextCompare: false) == 0)
				{
					txtSeqHex.Text = "";
				}
			}
			flagChar = false;
		}
	}

	private void txtCom_TextChanged(object sender, EventArgs e)
	{
		if (flagHex)
		{
			return;
		}
		flagChar = true;
		string text = "";
		checked
		{
			try
			{
				string text2 = txtCom.Text;
				int num = text2.Length - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						text = text + Conversion.Hex(Strings.AscW(text2.Substring(num2, 1))) + ",";
						num2++;
						continue;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			finally
			{
				if (text.Length > 0)
				{
					txtComHex.Text = Strings.Left(text, text.Length - 1);
				}
				if (Operators.CompareString(txtCom.Text, "", TextCompare: false) == 0)
				{
					txtComHex.Text = "";
				}
			}
			flagChar = false;
		}
	}

	private void txtName_TextChanged(object sender, EventArgs e)
	{
		if (txtName.Text.Length > 0)
		{
			btnSave.Enabled = true;
		}
		else
		{
			btnSave.Enabled = false;
		}
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		switch (Interaction.MsgBox("Do you want to save the changes?", MsgBoxStyle.YesNoCancel | MsgBoxStyle.Exclamation))
		{
		case MsgBoxResult.Yes:
			if (SaveAndLoad())
			{
				btnNew.PerformClick();
				Text = "Keyboard Layout Editor 1.0.1";
				comLayouts.Enabled = true;
				btnCancel.Enabled = false;
				Interaction.MsgBox("Layout saved & published successfully", MsgBoxStyle.Information, "Layout Editor 1.0.1");
			}
			break;
		case MsgBoxResult.No:
			btnNew.PerformClick();
			Text = "Keyboard Layout Editor 1.0.1";
			comLayouts.Enabled = true;
			btnCancel.Enabled = false;
			break;
		}
	}

	private bool SaveLayout(string Path)
	{
		clsLayouts.LayoutShortcut layoutShortcut = default(clsLayouts.LayoutShortcut);
		layoutShortcut.Alt = chkAlt.Checked;
		layoutShortcut.Ctrl = chkCtrl.Checked;
		layoutShortcut.Shift = chkShift.Checked;
		if (chkAlt.Checked | chkCtrl.Checked)
		{
			layoutShortcut.KeyCode = Strings.AscW(comKey.Text);
		}
		else
		{
			layoutShortcut.KeyCode = myFunctions.DefineKey(comKey.Text);
		}
		int num = Information.LBound(modKeyboard.Layout);
		int num2 = Information.UBound(modKeyboard.Layout);
		int num3 = num;
		checked
		{
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (modKeyboard.Layout[num3].Shortcut.Equals(layoutShortcut) & !modKeyboard.Layout[num3].Equals(WorkLay))
				{
					Interaction.MsgBox(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Interaction.IIf(layoutShortcut.Alt, "Alt + ", ""), Interaction.IIf(layoutShortcut.Ctrl, "Ctrl + ", "")), Interaction.IIf(layoutShortcut.Shift, "Shift + ", "")), comKey.Text), " is already assigned to "), modKeyboard.Layout[num3].Name), " Layout"), "\r\n"), "Please, Change this Shortcut Key."), MsgBoxStyle.Critical);
					return false;
				}
				num3++;
			}
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.CheckCharacters = true;
			xmlWriterSettings.CloseOutput = true;
			xmlWriterSettings.Indent = true;
			XmlWriter xmlWriter = XmlWriter.Create(Path, xmlWriterSettings);
			using (xmlWriter)
			{
				try
				{
					xmlWriter.WriteStartDocument(standalone: true);
					xmlWriter.WriteComment("Start of Layout");
					xmlWriter.WriteStartElement("KeyLayout");
					xmlWriter.WriteElementString("Name", txtName.Text);
					xmlWriter.WriteStartElement("Shortcut");
					xmlWriter.WriteElementString("Alt", Conversions.ToString(layoutShortcut.Alt));
					xmlWriter.WriteElementString("Ctrl", Conversions.ToString(layoutShortcut.Ctrl));
					xmlWriter.WriteElementString("Shift", Conversions.ToString(layoutShortcut.Shift));
					xmlWriter.WriteElementString("KeyCode", Conversions.ToString(layoutShortcut.KeyCode));
					xmlWriter.WriteEndElement();
					xmlWriter.WriteElementString("IconName", txtIco.Text);
					xmlWriter.WriteStartElement("Keys");
					foreach (Control control in GroupBox1.Controls)
					{
						if (!(control is myButton))
						{
							continue;
						}
						myButton myButton2 = (myButton)control;
						if (!Operators.ConditionalCompareObjectNotEqual(myButton2.Tag, "", TextCompare: false))
						{
							continue;
						}
						string[] array = blankLayout[Conversions.ToInteger(myButton2.Tag)];
						if ((Operators.CompareString(myButton2.NormalKey, array[0], TextCompare: false) != 0) | (Operators.CompareString(myButton2.ShiftKey, array[1], TextCompare: false) != 0) | (Operators.CompareString(myButton2.ShiftKeyOption, "", TextCompare: false) != 0) | (Operators.CompareString(myButton2.NormalKeyOption, "", TextCompare: false) != 0))
						{
							xmlWriter.WriteStartElement("Key");
							xmlWriter.WriteAttributeString("KeyCode", Conversions.ToString(myButton2.Tag));
							if (Operators.CompareString(myButton2.NormalKeyOption, "", TextCompare: false) != 0)
							{
								xmlWriter.WriteAttributeString("Normal_Option", myButton2.NormalKeyOption);
							}
							if (Operators.CompareString(myButton2.ShiftKeyOption, "", TextCompare: false) != 0)
							{
								xmlWriter.WriteAttributeString("Shift_Option", myButton2.ShiftKeyOption);
							}
							xmlWriter.WriteStartElement("Normal");
							xmlWriter.WriteValue(myButton2.NormalKey);
							xmlWriter.WriteEndElement();
							xmlWriter.WriteStartElement("Shift");
							xmlWriter.WriteValue(myButton2.ShiftKey);
							xmlWriter.WriteEndElement();
							xmlWriter.WriteEndElement();
						}
					}
					xmlWriter.WriteComment("Creator Designed by Rifat");
					if (dgJuks.Rows.Count > 0)
					{
						xmlWriter.WriteEndElement();
						xmlWriter.WriteStartElement("Juks");
						int num6 = dgJuks.Rows.Count - 1;
						num3 = 0;
						while (true)
						{
							int num7 = num3;
							int num5 = num6;
							if (num7 > num5)
							{
								break;
							}
							xmlWriter.WriteStartElement("Juk");
							xmlWriter.WriteElementString("Seq", Conversions.ToString(dgJuks[0, num3].Value));
							xmlWriter.WriteElementString("Out", Conversions.ToString(dgJuks[1, num3].Value));
							xmlWriter.WriteEndElement();
							num3++;
						}
						xmlWriter.WriteEndElement();
					}
					xmlWriter.WriteEndElement();
					xmlWriter.WriteComment("End of Layout");
					xmlWriter.WriteEndDocument();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				finally
				{
					xmlWriter.Close();
				}
			}
			return true;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private bool SaveAndLoad()
	{
		if (Operators.CompareString(txtName.Text, "", TextCompare: false) == 0)
		{
			Interaction.MsgBox("You must type a Layout Name", MsgBoxStyle.Information);
			return false;
		}
		string text = myFunctions.VerifyPath(MyProject.Application.Info.DirectoryPath);
		checked
		{
			text = ((WorkLay != null) ? WorkLay.Path : (text + "Layouts\\" + Support.Format(comLayouts.Items.Count + 1, "00") + " " + txtName.Text + ".xml"));
			if (SaveLayout(text))
			{
				if (WorkLay == null)
				{
					int num = modKeyboard.LayoutNumber - 1;
					modKeyboard.Layout = (clsLayouts[])Utils.CopyArray(modKeyboard.Layout, new clsLayouts[num + 1]);
					modKeyboard.Layout[num] = new clsLayouts();
					WorkLay = modKeyboard.Layout[num];
					modKeyboard.Layout[num].Init(text);
					modKeyboard.Layout[num].Path = text;
					comLayouts.Enabled = true;
					MyProject.Forms.frmMain.comLayouts.Items.Add(modKeyboard.Layout[num].Name);
					comLayouts.Items.Add(modKeyboard.Layout[num].Name);
					comLayouts.Text = modKeyboard.Layout[num].Name;
					ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
					toolStripMenuItem.Text = modKeyboard.Layout[num].Name;
					modKeyboard.Layout[num].ID = num;
					toolStripMenuItem.Tag = num + 2;
					MyProject.Forms.frmMain.NotifyMenu.Items.Insert(0, toolStripMenuItem);
					modKeyboard.LayoutNumber = num + 2;
				}
				else
				{
					WorkLay.Update();
				}
				string name = WorkLay.Name;
				MyProject.Forms.frmMain.comLayouts.Items[WorkLay.ID + 1] = name;
				comLayouts.Items[WorkLay.ID] = name;
				foreach (ToolStripItem item in MyProject.Forms.frmMain.NotifyMenu.Items)
				{
					if (((Operators.ConditionalCompareObjectNotEqual(item.Tag, null, TextCompare: false) && item is ToolStripMenuItem) ? true : false) && Operators.ConditionalCompareObjectEqual(item.Tag, WorkLay.ID + 2, TextCompare: false))
					{
						((ToolStripMenuItem)item).Text = name;
					}
				}
				return true;
			}
			return false;
		}
	}

	private void btnCSave_Click(object sender, EventArgs e)
	{
		SaveAndLoad();
	}

	private void btnInsert_Click(object sender, EventArgs e)
	{
		checked
		{
			if ((Operators.CompareString(txtSeq.Text, "", TextCompare: false) != 0) & (Operators.CompareString(txtCom.Text, "", TextCompare: false) != 0))
			{
				int num = dgJuks.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(txtSeq.Text, dgJuks[0, num2].Value, TextCompare: false))
					{
						dgJuks.Rows[num2].Selected = true;
						Interaction.MsgBox("Sequence Already Exsist!", MsgBoxStyle.Critical);
						return;
					}
					num2++;
				}
				string[] values = new string[3] { txtSeq.Text, txtCom.Text, null };
				dgJuks.Rows.Insert(dgJuks.SelectedRows[0].Index + 1, values);
				txtSeq.Text = "";
				txtCom.Text = "";
				txtSeq.Focus();
			}
			else
			{
				Interaction.MsgBox("Can't add blank Sequence/Combination", MsgBoxStyle.Critical);
			}
		}
	}

	private void txtCounter_MouseClick(object sender, MouseEventArgs e)
	{
		txtCounter.SelectAll();
	}

	private void txtCounter_TextChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(txtCounter.Text, "", TextCompare: false) == 0)
		{
			txtCounter.Text = Conversions.ToString(1);
		}
		btnUp.Text = "Move &Up (" + txtCounter.Text + ")";
		btnDown.Text = "Move &Down (" + txtCounter.Text + ")";
	}
}
