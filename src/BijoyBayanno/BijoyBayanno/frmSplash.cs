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
public class frmSplash : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("FadeTimer")]
	private Timer _FadeTimer;

	private int i;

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

	public frmSplash()
	{
		base.Load += frmSplash_Load;
		__ENCAddToList(this);
		i = 0;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BijoyBayanno.frmSplash));
		this.FadeTimer = new System.Windows.Forms.Timer(this.components);
		this.SuspendLayout();
		this.FadeTimer.Enabled = true;
		this.FadeTimer.Interval = 10;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.WhiteSmoke;
		this.BackgroundImage = (System.Drawing.Image)resources.GetObject("$this.BackgroundImage");
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		System.Drawing.Size clientSize = new System.Drawing.Size(240, 276);
		this.ClientSize = clientSize;
		this.DoubleBuffered = true;
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSplash";
		this.Opacity = 0.0;
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Splash";
		this.TopMost = true;
		this.ResumeLayout(false);
	}

	private void FadeTimer_Tick(object sender, EventArgs e)
	{
		if (Opacity < 1.0)
		{
			try
			{
				Opacity += 0.01;
				return;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Opacity = 1.0;
				ProjectData.ClearProjectError();
				return;
			}
		}
		checked
		{
			if (i < 10000)
			{
				i += 100;
				return;
			}
			FadeTimer.Enabled = false;
			try
			{
				modKeyboard.defLayout = Math.Max(0, Math.Min(modKeyboard.LayoutNumber - 1, Conversions.ToInteger(MyProject.Computer.Registry.GetValue(@"HKEY_CURRENT_USER\SOFTWARE\BijoyBayanno\Options", "DefaultLayout", 0))));
				MyProject.Forms.frmMain.Left = Conversions.ToInteger(MyProject.Computer.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "Position", 250));
				MyProject.Forms.frmMain.CheckHandle.Enabled = Conversions.ToBoolean(MyProject.Computer.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "LAM", false));
				myFunctions.TrayMode = Conversions.ToBoolean(MyProject.Computer.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "TrayMode", false));
				modKeyboard.AM = Conversions.ToInteger(MyProject.Computer.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options", "ApplicationMode", 1));
				// PATCH: always show the main window at startup; ignore stale tray-only
				// registry settings that would leave it layered with alpha=0 (invisible).
				myFunctions.TrayMode = false;
				modKeyboard.AM = 1;
				if (modKeyboard.AM == 3)
				{
					MyProject.Forms.frmMain.NotifyIcon.Visible = true;
					MyProject.Forms.frmMain.Opacity = 0.0;
					MyProject.Forms.frmMain.Visible = false;
				}
				else if (modKeyboard.AM == 2)
				{
					MyProject.Forms.frmMain.Opacity = 1.0;
					MyProject.Forms.frmMain.Visible = true;
				}
				else
				{
					if (myFunctions.TrayMode)
					{
						MyProject.Forms.frmMain.NotifyIcon.Visible = true;
						MyProject.Forms.frmMain.Opacity = 0.0;
						MyProject.Forms.frmMain.Visible = false;
					}
					else
					{
						MyProject.Forms.frmMain.Opacity = 1.0;
						MyProject.Forms.frmMain.Visible = true;
					}
					modKeyboard.AM = 1;
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			MyProject.Forms.frmMain.Show();
			Hide(); // PATCH: close splash immediately
		}
	}

	private void frmSplash_Load(object sender, EventArgs e)
	{
		Theme.Apply(this);
	}
}
