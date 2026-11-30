using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using BijoyBayanno.My;
using Microsoft.VisualBasic.CompilerServices;

namespace BijoyBayanno;

[DesignerGenerated]
public class myButton : UserControl
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("mButton")]
	private Button _mButton;

	private string nKey;

	private string nKeyOption;

	private string sKey;

	private string sKeyOption;

	private bool kState;

	internal virtual Button mButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _mButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = mButton_Click;
			KeyPressEventHandler value3 = mButton_KeyPress;
			if (_mButton != null)
			{
				_mButton.Click -= value2;
				_mButton.KeyPress -= value3;
			}
			_mButton = value;
			if (_mButton != null)
			{
				_mButton.Click += value2;
				_mButton.KeyPress += value3;
			}
		}
	}

	public string NormalKey
	{
		get
		{
			return nKey;
		}
		set
		{
			nKey = value;
			if (!ShiftState)
			{
				mButton.Text = value;
			}
		}
	}

	public string NormalKeyOption
	{
		get
		{
			return nKeyOption;
		}
		set
		{
			nKeyOption = value;
		}
	}

	public string ShiftKey
	{
		get
		{
			return sKey;
		}
		set
		{
			sKey = value;
			if (ShiftState)
			{
				mButton.Text = value;
			}
		}
	}

	public string ShiftKeyOption
	{
		get
		{
			return sKeyOption;
		}
		set
		{
			sKeyOption = value;
		}
	}

	public bool ShiftState
	{
		get
		{
			return kState;
		}
		set
		{
			kState = value;
			if (kState)
			{
				mButton.Text = sKey;
			}
			else
			{
				mButton.Text = nKey;
			}
		}
	}

	[DebuggerNonUserCode]
	public myButton()
	{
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
		this.mButton = new System.Windows.Forms.Button();
		this.SuspendLayout();
		this.mButton.Dock = System.Windows.Forms.DockStyle.Fill;
		this.mButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button = this.mButton;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		button.Location = location;
		this.mButton.Name = "mButton";
		System.Windows.Forms.Button button2 = this.mButton;
		System.Drawing.Size size = new System.Drawing.Size(35, 35);
		button2.Size = size;
		this.mButton.TabIndex = 2;
		this.mButton.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.Controls.Add(this.mButton);
		this.Name = "myButton";
		size = new System.Drawing.Size(35, 35);
		this.Size = size;
		this.ResumeLayout(false);
	}

	private void mButton_Click(object sender, EventArgs e)
	{
		if (kState)
		{
			using (frmDlg dialog = new frmDlg())
			{
				dialog.Text = "Enter Value";
				dialog.TextBox1.Text = ShiftKey;
				dialog.TextBox2.Text = ShiftKeyOption;
				dialog.TextBox1.Font = MyProject.Forms.frmLayoutCreator.dlgFont.Font;
				dialog.ShowDialog();
				if (Operators.CompareString(dialog.oStr, "", TextCompare: false) != 0)
				{
					ShiftKey = dialog.oStr;
					mButton.Font = MyProject.Forms.frmLayoutCreator.dlgFont.Font;
				}
				if (Operators.CompareString(dialog.Options, "", TextCompare: false) != 0)
				{
					ShiftKeyOption = dialog.Options;
				}
			}
		}
		else
		{
			using (frmDlg dialog = new frmDlg())
			{
				dialog.Text = "Enter Value";
				dialog.TextBox1.Text = NormalKey;
				dialog.TextBox2.Text = NormalKeyOption;
				dialog.TextBox1.Font = MyProject.Forms.frmLayoutCreator.dlgFont.Font;
				dialog.ShowDialog();
				if (Operators.CompareString(dialog.oStr, "", TextCompare: false) != 0)
				{
					NormalKey = dialog.oStr;
					mButton.Font = MyProject.Forms.frmLayoutCreator.dlgFont.Font;
				}
				if (Operators.CompareString(dialog.Options, "", TextCompare: false) != 0)
				{
					NormalKeyOption = dialog.Options;
				}
			}
		}
	}

	private void mButton_KeyPress(object sender, KeyPressEventArgs e)
	{
	}
}
