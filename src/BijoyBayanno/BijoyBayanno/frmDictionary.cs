using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using BijoyBayanno.My.Resources;
using Microsoft.VisualBasic.CompilerServices;

namespace BijoyBayanno;

[DesignerGenerated]
public class frmDictionary : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lblEnglish")]
	private Label _lblEnglish;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	internal virtual Label lblEnglish
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEnglish;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEnglish = value;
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

	[DebuggerNonUserCode]
	public frmDictionary()
	{
		base.Load += frmDictionary_Load;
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
		this.lblEnglish = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.SuspendLayout();
		this.lblEnglish.AutoSize = true;
		this.lblEnglish.BackColor = System.Drawing.Color.Transparent;
		this.lblEnglish.Font = new System.Drawing.Font("Trebuchet MS", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lblEnglish;
		System.Drawing.Point location = new System.Drawing.Point(12, 9);
		label.Location = location;
		this.lblEnglish.Name = "lblEnglish";
		System.Windows.Forms.Label label2 = this.lblEnglish;
		System.Drawing.Size size = new System.Drawing.Size(49, 18);
		label2.Size = size;
		this.lblEnglish.TabIndex = 0;
		this.lblEnglish.Text = "English";
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		this.Label1.Font = new System.Drawing.Font("SutonnyMJ", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label1.ForeColor = System.Drawing.SystemColors.HighlightText;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(11, 37);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(42, 23);
		label4.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "evsjv";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = BijoyBayanno.My.Resources.Resources.Bar;
		size = new System.Drawing.Size(159, 64);
		this.ClientSize = size;
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.lblEnglish);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.Name = "frmDictionary";
		this.Text = "frmDictionary";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmDictionary_Load(object sender, EventArgs e)
	{
		Theme.Apply(this);
	}
}
