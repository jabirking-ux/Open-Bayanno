using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace BijoyBayanno;

[DesignerGenerated]
public class frmDlg : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("OK_Button")]
	private Button _OK_Button;

	[AccessedThroughProperty("Cancel_Button")]
	private Button _Cancel_Button;

	[AccessedThroughProperty("TextBox2")]
	private TextBox _TextBox2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("btnExpand")]
	private Button _btnExpand;

	[AccessedThroughProperty("ToolTip")]
	private ToolTip _ToolTip;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("TextBox3")]
	private TextBox _TextBox3;

	public string oStr;

	public string Options;

	private bool flagChar;

	private bool flagHex;

	internal virtual TextBox TextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TextBox1_TextChanged;
			if (_TextBox1 != null)
			{
				_TextBox1.TextChanged -= value2;
			}
			_TextBox1 = value;
			if (_TextBox1 != null)
			{
				_TextBox1.TextChanged += value2;
			}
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

	internal virtual TextBox TextBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox2 = value;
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

	internal virtual Button btnExpand
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExpand;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExpand_Click;
			if (_btnExpand != null)
			{
				_btnExpand.Click -= value2;
			}
			_btnExpand = value;
			if (_btnExpand != null)
			{
				_btnExpand.Click += value2;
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

	internal virtual TextBox TextBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TextBox3_TextChanged;
			if (_TextBox3 != null)
			{
				_TextBox3.TextChanged -= value2;
			}
			_TextBox3 = value;
			if (_TextBox3 != null)
			{
				_TextBox3.TextChanged += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmDlg()
	{
		base.Load += frmDlg_Load;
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
		this.TextBox1 = new System.Windows.Forms.TextBox();
		this.OK_Button = new System.Windows.Forms.Button();
		this.Cancel_Button = new System.Windows.Forms.Button();
		this.TextBox2 = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.btnExpand = new System.Windows.Forms.Button();
		this.ToolTip = new System.Windows.Forms.ToolTip(this.components);
		this.Label4 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.TextBox3 = new System.Windows.Forms.TextBox();
		this.SuspendLayout();
		this.TextBox1.Font = new System.Drawing.Font("Vrinda", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.TextBox1;
		System.Drawing.Point location = new System.Drawing.Point(69, 8);
		textBox.Location = location;
		this.TextBox1.Name = "TextBox1";
		System.Windows.Forms.TextBox textBox2 = this.TextBox1;
		System.Drawing.Size size = new System.Drawing.Size(87, 30);
		textBox2.Size = size;
		this.TextBox1.TabIndex = 1;
		this.TextBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.Button oK_Button = this.OK_Button;
		location = new System.Drawing.Point(30, 100);
		oK_Button.Location = location;
		this.OK_Button.Name = "OK_Button";
		System.Windows.Forms.Button oK_Button2 = this.OK_Button;
		size = new System.Drawing.Size(60, 23);
		oK_Button2.Size = size;
		this.OK_Button.TabIndex = 2;
		this.OK_Button.Text = "OK";
		this.Cancel_Button.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button cancel_Button = this.Cancel_Button;
		location = new System.Drawing.Point(96, 100);
		cancel_Button.Location = location;
		this.Cancel_Button.Name = "Cancel_Button";
		System.Windows.Forms.Button cancel_Button2 = this.Cancel_Button;
		size = new System.Drawing.Size(60, 23);
		cancel_Button2.Size = size;
		this.Cancel_Button.TabIndex = 3;
		this.Cancel_Button.Text = "Cancel";
		System.Windows.Forms.TextBox textBox3 = this.TextBox2;
		location = new System.Drawing.Point(193, 32);
		textBox3.Location = location;
		this.TextBox2.Name = "TextBox2";
		System.Windows.Forms.TextBox textBox4 = this.TextBox2;
		size = new System.Drawing.Size(140, 20);
		textBox4.Size = size;
		this.TextBox2.TabIndex = 4;
		this.TextBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(12, 16);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(34, 13);
		label2.Size = size;
		this.Label1.TabIndex = 5;
		this.Label1.Text = "Value";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(214, 16);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(84, 13);
		label4.Size = size;
		this.Label2.TabIndex = 6;
		this.Label2.Text = "Advance Option";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(205, 63);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(112, 13);
		label6.Size = size;
		this.Label3.TabIndex = 7;
		this.Label3.Text = "See Manual for details";
		System.Windows.Forms.Button button = this.btnExpand;
		location = new System.Drawing.Point(164, 8);
		button.Location = location;
		this.btnExpand.Name = "btnExpand";
		System.Windows.Forms.Button button2 = this.btnExpand;
		size = new System.Drawing.Size(15, 77);
		button2.Size = size;
		this.btnExpand.TabIndex = 8;
		this.btnExpand.Text = ">";
		this.btnExpand.UseVisualStyleBackColor = true;
		this.ToolTip.AutoPopDelay = 5000;
		this.ToolTip.InitialDelay = 500;
		this.ToolTip.ReshowDelay = 100;
		this.ToolTip.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
		this.ToolTip.ToolTipTitle = "Advance Option";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(9, 68);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(54, 13);
		label8.Size = size;
		this.Label4.TabIndex = 9;
		this.Label4.Text = "Hex Code";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label5;
		location = new System.Drawing.Point(104, 43);
		label9.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label10 = this.Label5;
		size = new System.Drawing.Size(16, 13);
		label10.Size = size;
		this.Label5.TabIndex = 10;
		this.Label5.Text = "or";
		System.Windows.Forms.TextBox textBox5 = this.TextBox3;
		location = new System.Drawing.Point(69, 65);
		textBox5.Location = location;
		this.TextBox3.Name = "TextBox3";
		System.Windows.Forms.TextBox textBox6 = this.TextBox3;
		size = new System.Drawing.Size(87, 20);
		textBox6.Size = size;
		this.TextBox3.TabIndex = 11;
		this.TextBox3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(184, 135);
		this.ClientSize = size;
		this.Controls.Add(this.TextBox3);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.btnExpand);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.TextBox2);
		this.Controls.Add(this.Cancel_Button);
		this.Controls.Add(this.OK_Button);
		this.Controls.Add(this.TextBox1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmDlg";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void OK_Button_Click(object sender, EventArgs e)
	{
		oStr = TextBox1.Text;
		Options = TextBox2.Text;
		DialogResult = DialogResult.OK;
		Close();
	}

	private void Cancel_Button_Click(object sender, EventArgs e)
	{
		DialogResult = DialogResult.Cancel;
		Close();
	}

	private void btnExpand_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(btnExpand.Text, ">", TextCompare: false) == 0)
		{
			btnExpand.Text = "<";
			Width = 350;
			ToolTip.SetToolTip(btnExpand, "Click here for hide Advance Option");
		}
		else
		{
			btnExpand.Text = ">";
			Width = 190;
			ToolTip.SetToolTip(btnExpand, "Click here for Advance Option");
		}
	}

	private void frmDlg_Load(object sender, EventArgs e)
	{
		Theme.Apply(this);
		if (TextBox2.TextLength > 0)
		{
			btnExpand.Text = "<";
			Width = 350;
			ToolTip.SetToolTip(btnExpand, "Click here for hide Advance Option");
		}
		else
		{
			btnExpand.Text = ">";
			Width = 190;
			ToolTip.SetToolTip(btnExpand, "Click here for Advance Option");
		}
	}

	private void TextBox1_TextChanged(object sender, EventArgs e)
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
				string text2 = TextBox1.Text;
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
				if (text.Length - 1 >= 0)
				{
					TextBox3.Text = Strings.Left(text, text.Length - 1);
				}
				else
				{
					TextBox3.Text = "";
				}
			}
			flagChar = false;
		}
	}

	private void TextBox3_TextChanged(object sender, EventArgs e)
	{
		if (flagChar)
		{
			return;
		}
		flagHex = true;
		string text = "";
		try
		{
			string[] array = Strings.Split(TextBox3.Text, ",");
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
			TextBox1.Text = text;
		}
		flagHex = false;
	}
}
