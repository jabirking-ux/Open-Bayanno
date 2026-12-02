using System;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using BijoyBayanno.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.FileIO;

namespace BijoyBayanno;

internal sealed class LayoutComboItem
{
	internal readonly int Id;
	internal readonly string Name;

	internal LayoutComboItem(int id, string name)
	{
		Id = id;
		Name = name ?? "";
	}

	public override string ToString()
	{
		return Name;
	}
}

[StandardModule]
internal sealed class modFindLayouts
{
	public static bool Find()
	{
		string text = myFunctions.VerifyPath(MyProject.Application.Info.DirectoryPath);
		text += "Layouts";
		if (!MyProject.Computer.FileSystem.DirectoryExists(text))
		{
			Interaction.MsgBox("'Layouts' folder not found", MsgBoxStyle.Critical);
			ProjectData.EndApp();
		}
		ReadOnlyCollection<string> files = MyProject.Computer.FileSystem.GetFiles(text, SearchOption.SearchAllSubDirectories, "*.xml");
		if (files.Count == 0)
		{
			Interaction.MsgBox("No file found under 'Layouts' folder", MsgBoxStyle.Critical);
			ProjectData.EndApp();
		}
		checked
		{
			modKeyboard.LayoutNumber = files.Count + 1;
			modKeyboard.Layout = new clsLayouts[modKeyboard.LayoutNumber - 2 + 1];
			int num = modKeyboard.LayoutNumber - 2;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				modKeyboard.Layout[num2] = new clsLayouts();
				modKeyboard.Layout[num2].Init(files[num2]);
				try { System.IO.File.WriteAllText("C:\\Users\\User\\Documents\\Open Bayanno\\_runtime\\bridge-status.txt", "keys=" + modKeyboard.Layout[num2].Key.Count + ";juks=" + modKeyboard.Layout[num2].Juk.Count + ";blobNull=" + (modKeyboard.Layout[num2].JukBlob == null)); } catch { }
				modKeyboard.Layout[num2].Path = files[num2];
				modKeyboard.Layout[num2].ID = num2;
				MyProject.Forms.frmMain.comLayouts.Items.Add(new LayoutComboItem(num2, modKeyboard.Layout[num2].Name));
				ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem();
				toolStripMenuItem.Text = modKeyboard.Layout[num2].Name;
				try
				{
					Icon icon = new Icon(myFunctions.VerifyPath(MyProject.Application.Info.DirectoryPath) + "Icons\\" + modKeyboard.Layout[num2].IconName + ".ico", 16, 16);
					toolStripMenuItem.Image = icon.ToBitmap();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				modKeyboard.Layout[num2].ID = num2;
				toolStripMenuItem.Tag = num2 + 2;
				MyProject.Forms.frmMain.NotifyMenu.Items.Insert(0, toolStripMenuItem);
				num2++;
			}
				System.Text.StringBuilder sb = new System.Text.StringBuilder();
				for (int z = 0; z < modKeyboard.Layout.Length; z++)
				{
					clsLayouts.LayoutShortcut sc = modKeyboard.Layout[z].Shortcut;
					sb.Append("C\t").Append(modKeyboard.Layout[z].ID).Append('\t').Append(sc.Alt ? 1 : 0).Append('\t').Append(sc.Ctrl ? 1 : 0).Append('\t').Append(sc.Shift ? 1 : 0).Append('\t').Append(sc.KeyCode).Append('\n');
				}
				modKeyboard.ShortcutBlob = sb.ToString();
			bool result = default(bool);
			return result;
		}
	}
}
