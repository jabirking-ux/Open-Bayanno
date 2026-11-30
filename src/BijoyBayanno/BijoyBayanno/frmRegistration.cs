using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Management;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using BijoyBayanno.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace BijoyBayanno;

[DesignerGenerated]
public class frmRegistration : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	[AccessedThroughProperty("LogoPictureBox")]
	private PictureBox _LogoPictureBox;

	[AccessedThroughProperty("UsernameLabel")]
	private Label _UsernameLabel;

	[AccessedThroughProperty("PasswordLabel")]
	private Label _PasswordLabel;

	[AccessedThroughProperty("IDTextBox")]
	private TextBox _IDTextBox;

	[AccessedThroughProperty("PasswordTextBox")]
	private TextBox _PasswordTextBox;

	[AccessedThroughProperty("OK")]
	private Button _OK;

	[AccessedThroughProperty("Cancel")]
	private Button _Cancel;

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("PasswordTextBox4")]
	private TextBox _PasswordTextBox4;

	[AccessedThroughProperty("PasswordTextBox3")]
	private TextBox _PasswordTextBox3;

	[AccessedThroughProperty("PasswordTextBox2")]
	private TextBox _PasswordTextBox2;

	[AccessedThroughProperty("PasswordTextBox1")]
	private TextBox _PasswordTextBox1;

	private string MechineID;

	private string passColl;

	private bool rHide;

	internal virtual PictureBox LogoPictureBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _LogoPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LogoPictureBox = value;
		}
	}

	internal virtual Label UsernameLabel
	{
		[DebuggerNonUserCode]
		get
		{
			return _UsernameLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UsernameLabel = value;
		}
	}

	internal virtual Label PasswordLabel
	{
		[DebuggerNonUserCode]
		get
		{
			return _PasswordLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = PasswordLabel_Click;
			if (_PasswordLabel != null)
			{
				_PasswordLabel.Click -= value2;
			}
			_PasswordLabel = value;
			if (_PasswordLabel != null)
			{
				_PasswordLabel.Click += value2;
			}
		}
	}

	internal virtual TextBox IDTextBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _IDTextBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_IDTextBox = value;
		}
	}

	internal virtual TextBox PasswordTextBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _PasswordTextBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PasswordTextBox = value;
		}
	}

	internal virtual Button OK
	{
		[DebuggerNonUserCode]
		get
		{
			return _OK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OK_Click;
			if (_OK != null)
			{
				_OK.Click -= value2;
			}
			_OK = value;
			if (_OK != null)
			{
				_OK.Click += value2;
			}
		}
	}

	internal virtual Button Cancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _Cancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Cancel_Click;
			if (_Cancel != null)
			{
				_Cancel.Click -= value2;
			}
			_Cancel = value;
			if (_Cancel != null)
			{
				_Cancel.Click += value2;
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

	internal virtual TextBox PasswordTextBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _PasswordTextBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PasswordTextBox4 = value;
		}
	}

	internal virtual TextBox PasswordTextBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _PasswordTextBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PasswordTextBox3 = value;
		}
	}

	internal virtual TextBox PasswordTextBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _PasswordTextBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PasswordTextBox2 = value;
		}
	}

	internal virtual TextBox PasswordTextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PasswordTextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PasswordTextBox1 = value;
		}
	}

	public frmRegistration()
	{
		base.Activated += frmRegistration_Activated;
		base.Load += frmRegistration_Load;
		__ENCAddToList(this);
		rHide = false;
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
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BijoyBayanno.frmRegistration));
		this.LogoPictureBox = new System.Windows.Forms.PictureBox();
		this.UsernameLabel = new System.Windows.Forms.Label();
		this.PasswordLabel = new System.Windows.Forms.Label();
		this.IDTextBox = new System.Windows.Forms.TextBox();
		this.PasswordTextBox = new System.Windows.Forms.TextBox();
		this.OK = new System.Windows.Forms.Button();
		this.Cancel = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.PasswordTextBox4 = new System.Windows.Forms.TextBox();
		this.PasswordTextBox3 = new System.Windows.Forms.TextBox();
		this.PasswordTextBox2 = new System.Windows.Forms.TextBox();
		this.PasswordTextBox1 = new System.Windows.Forms.TextBox();
		((System.ComponentModel.ISupportInitialize)this.LogoPictureBox).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		this.SuspendLayout();
		this.LogoPictureBox.Image = (System.Drawing.Image)resources.GetObject("LogoPictureBox.Image");
		System.Windows.Forms.PictureBox logoPictureBox = this.LogoPictureBox;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		logoPictureBox.Location = location;
		this.LogoPictureBox.Name = "LogoPictureBox";
		System.Windows.Forms.PictureBox logoPictureBox2 = this.LogoPictureBox;
		System.Drawing.Size size = new System.Drawing.Size(286, 72);
		logoPictureBox2.Size = size;
		this.LogoPictureBox.TabIndex = 0;
		this.LogoPictureBox.TabStop = false;
		System.Windows.Forms.Label usernameLabel = this.UsernameLabel;
		location = new System.Drawing.Point(30, 43);
		usernameLabel.Location = location;
		this.UsernameLabel.Name = "UsernameLabel";
		System.Windows.Forms.Label usernameLabel2 = this.UsernameLabel;
		size = new System.Drawing.Size(220, 23);
		usernameLabel2.Size = size;
		this.UsernameLabel.TabIndex = 0;
		this.UsernameLabel.Text = "&Mechine ID";
		this.UsernameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.PasswordLabel.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label passwordLabel = this.PasswordLabel;
		location = new System.Drawing.Point(29, 123);
		passwordLabel.Location = location;
		this.PasswordLabel.Name = "PasswordLabel";
		System.Windows.Forms.Label passwordLabel2 = this.PasswordLabel;
		size = new System.Drawing.Size(220, 23);
		passwordLabel2.Size = size;
		this.PasswordLabel.TabIndex = 10;
		this.PasswordLabel.Text = "&Activation Code";
		this.PasswordLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Windows.Forms.TextBox iDTextBox = this.IDTextBox;
		location = new System.Drawing.Point(32, 63);
		iDTextBox.Location = location;
		this.IDTextBox.Name = "IDTextBox";
		this.IDTextBox.ReadOnly = false; // PATCH: any name allowed
		System.Windows.Forms.TextBox iDTextBox2 = this.IDTextBox;
		size = new System.Drawing.Size(220, 20);
		iDTextBox2.Size = size;
		this.IDTextBox.TabIndex = 1;
		this.IDTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.PasswordTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
		this.PasswordTextBox.Font = new System.Drawing.Font("Times New Roman", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox passwordTextBox = this.PasswordTextBox;
		location = new System.Drawing.Point(31, 144);
		passwordTextBox.Location = location;
		this.PasswordTextBox.MaxLength = 4;
		this.PasswordTextBox.Name = "PasswordTextBox";
		System.Windows.Forms.TextBox passwordTextBox2 = this.PasswordTextBox;
		size = new System.Drawing.Size(61, 20);
		passwordTextBox2.Size = size;
		this.PasswordTextBox.TabIndex = 0;
		this.PasswordTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.Button oK = this.OK;
		location = new System.Drawing.Point(242, 204);
		oK.Location = location;
		this.OK.Name = "OK";
		System.Windows.Forms.Button oK2 = this.OK;
		size = new System.Drawing.Size(94, 23);
		oK2.Size = size;
		this.OK.TabIndex = 5;
		this.OK.Text = "&Activate";
		this.Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button cancel = this.Cancel;
		location = new System.Drawing.Point(33, 204);
		cancel.Location = location;
		this.Cancel.Name = "Cancel";
		System.Windows.Forms.Button cancel2 = this.Cancel;
		size = new System.Drawing.Size(94, 23);
		cancel2.Size = size;
		this.Cancel.TabIndex = 6;
		this.Cancel.Text = "&Cancel";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(92, 47);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(39, 13);
		label2.Size = size;
		this.Label1.TabIndex = 6;
		this.Label1.Text = "Label1";
		this.PictureBox1.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
		this.PictureBox1.Image = (System.Drawing.Image)resources.GetObject("PictureBox1.Image");
		this.PictureBox1.InitialImage = (System.Drawing.Image)resources.GetObject("PictureBox1.InitialImage");
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox1;
		location = new System.Drawing.Point(0, 0);
		pictureBox.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox1;
		size = new System.Drawing.Size(363, 88);
		pictureBox2.Size = size;
		this.PictureBox1.TabIndex = 7;
		this.PictureBox1.TabStop = false;
		this.PasswordTextBox4.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
		this.PasswordTextBox4.Font = new System.Drawing.Font("Times New Roman", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox passwordTextBox3 = this.PasswordTextBox4;
		location = new System.Drawing.Point(275, 144);
		passwordTextBox3.Location = location;
		this.PasswordTextBox4.MaxLength = 4;
		this.PasswordTextBox4.Name = "PasswordTextBox4";
		System.Windows.Forms.TextBox passwordTextBox4 = this.PasswordTextBox4;
		size = new System.Drawing.Size(61, 20);
		passwordTextBox4.Size = size;
		this.PasswordTextBox4.TabIndex = 4;
		this.PasswordTextBox4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.PasswordTextBox3.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
		this.PasswordTextBox3.Font = new System.Drawing.Font("Times New Roman", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox passwordTextBox5 = this.PasswordTextBox3;
		location = new System.Drawing.Point(214, 144);
		passwordTextBox5.Location = location;
		this.PasswordTextBox3.MaxLength = 4;
		this.PasswordTextBox3.Name = "PasswordTextBox3";
		System.Windows.Forms.TextBox passwordTextBox6 = this.PasswordTextBox3;
		size = new System.Drawing.Size(61, 20);
		passwordTextBox6.Size = size;
		this.PasswordTextBox3.TabIndex = 3;
		this.PasswordTextBox3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.PasswordTextBox2.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
		this.PasswordTextBox2.Font = new System.Drawing.Font("Times New Roman", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox passwordTextBox7 = this.PasswordTextBox2;
		location = new System.Drawing.Point(153, 144);
		passwordTextBox7.Location = location;
		this.PasswordTextBox2.MaxLength = 4;
		this.PasswordTextBox2.Name = "PasswordTextBox2";
		System.Windows.Forms.TextBox passwordTextBox8 = this.PasswordTextBox2;
		size = new System.Drawing.Size(61, 20);
		passwordTextBox8.Size = size;
		this.PasswordTextBox2.TabIndex = 2;
		this.PasswordTextBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.PasswordTextBox1.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
		this.PasswordTextBox1.Font = new System.Drawing.Font("Times New Roman", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox passwordTextBox9 = this.PasswordTextBox1;
		location = new System.Drawing.Point(92, 144);
		passwordTextBox9.Location = location;
		this.PasswordTextBox1.MaxLength = 4;
		this.PasswordTextBox1.Name = "PasswordTextBox1";
		System.Windows.Forms.TextBox passwordTextBox10 = this.PasswordTextBox1;
		size = new System.Drawing.Size(61, 20);
		passwordTextBox10.Size = size;
		this.PasswordTextBox1.TabIndex = 1;
		this.PasswordTextBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.AcceptButton = this.OK;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.AppWorkspace;
		this.CancelButton = this.Cancel;
		size = new System.Drawing.Size(364, 248);
		this.ClientSize = size;
		this.Controls.Add(this.PasswordTextBox4);
		this.Controls.Add(this.PasswordTextBox3);
		this.Controls.Add(this.PasswordTextBox2);
		this.Controls.Add(this.PasswordTextBox1);
		this.Controls.Add(this.PictureBox1);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.Cancel);
		this.Controls.Add(this.OK);
		this.Controls.Add(this.PasswordTextBox);
		this.Controls.Add(this.IDTextBox);
		this.Controls.Add(this.PasswordLabel);
		this.Controls.Add(this.UsernameLabel);
		this.Controls.Add(this.LogoPictureBox);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmRegistration";
		this.ShowInTaskbar = false;
		this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Registration Form";
		this.TopMost = true;
		((System.ComponentModel.ISupportInitialize)this.LogoPictureBox).EndInit();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void OK_Click(object sender, EventArgs e)
	{
		// PATCH: any activation code / any machine name activates the clone.
		passColl = PasswordTextBox.Text + PasswordTextBox1.Text + PasswordTextBox2.Text + PasswordTextBox3.Text + PasswordTextBox4.Text;
		myFunctions.Password = passColl;
		try
		{
			MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "Password", myFunctions.Password);
			MyProject.Computer.Registry.SetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "MachineName", IDTextBox.Text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		MyProject.Forms.frmSplash.Show();
		Hide();
	}
	private void Cancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void frmRegistration_Activated(object sender, EventArgs e)
	{
		if (rHide)
		{
			Hide();
		}
	}

	private void frmRegistration_Load(object sender, EventArgs e)
	{
		Theme.Apply(this);
		// PATCH: never auto-bypass; the user may enter any code and any name.
		Opacity = 1.0;
	}
	private string Compress(string Str, int Lenght)
	{
		checked
		{
			string result;
			try
			{
				if (unchecked(Str.Length % 2) == 1)
				{
					Str = Strings.Left(Str, Str.Length - 2) + Conversions.ToString(Strings.ChrW(Str[Str.Length - 2] + Str[Str.Length - 2]));
				}
				string text;
				int num2;
				do
				{
					text = "";
					int num = Str.Length - 1;
					num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						int charCode = Str[num2] + Str[num2 + 1];
						text += Conversions.ToString(Strings.ChrW(charCode));
						num2 += 2;
					}
					Str = text;
				}
				while (Str.Length >= Lenght);
				text = "";
				int num5 = Str.Length - 1;
				num2 = 0;
				while (true)
				{
					int num6 = num2;
					int num4 = num5;
					if (num6 > num4)
					{
						break;
					}
					int num7 = Str[num2];
					text += Conversions.ToString(num7);
					num2++;
				}
				result = text;
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				Interaction.MsgBox("Please Contact Ananda Computers\r\n+88(0171)-530452");
				ProjectData.EndApp();
				result = Conversions.ToString(0);
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	private void PasswordLabel_Click(object sender, EventArgs e)
	{
	}
}
