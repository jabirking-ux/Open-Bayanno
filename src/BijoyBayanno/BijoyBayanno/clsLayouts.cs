using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System.Text;
using BijoyBayanno.My;
using Microsoft.VisualBasic.CompilerServices;

namespace BijoyBayanno;

public class clsLayouts
{
	public struct LayoutShortcut
	{
		public bool Alt;

		public bool Ctrl;

		public bool Shift;

		public int KeyCode;
	}

	public string Name;

	public string IconName;

	public int ID;

	public Dictionary<int, ArrayList> Key;

	public Dictionary<string, string> Juk;

	public LayoutShortcut Shortcut;

	public string Path;

	// Serialized Juk dictionary passed to the Rust lookup function.
	public string JukBlob;

	public clsLayouts()
	{
		Key = new Dictionary<int, ArrayList>();
		Juk = new Dictionary<string, string>();
	}

	private bool LoadWithRust(string layoutPath)
	{
		string blob = RustBridge.ParseLayout(layoutPath);
		if (string.IsNullOrEmpty(blob)) return false;
		Key.Clear();
		Juk.Clear();
		StringBuilder juks = new StringBuilder();
		string[] lines = blob.Split('\n');
		foreach (string line in lines)
		{
			string[] f = line.Split('\t');
			if (f.Length < 2) continue;
			if (f[0] == "N") Name = RustBridge.Unhex(f[1]);
			else if (f[0] == "I") IconName = RustBridge.Unhex(f[1]);
			else if (f[0] == "S" && f.Length >= 5)
			{
				Shortcut.Alt = f[1] == "1";
				Shortcut.Ctrl = f[2] == "1";
				Shortcut.Shift = f[3] == "1";
				Shortcut.KeyCode = Conversions.ToInteger(f[4]);
			}
			else if (f[0] == "K" && f.Length >= 6)
			{
				ArrayList a = new ArrayList();
				a.Add(RustBridge.Unhex(f[2]));
				a.Add(RustBridge.Unhex(f[3]));
				a.Add(RustBridge.Unhex(f[4]));
				a.Add(RustBridge.Unhex(f[5]));
				Key.Add(Conversions.ToInteger(f[1]), a);
			}
			else if (f[0] == "J" && f.Length >= 3)
			{
				Juk.Add(RustBridge.Unhex(f[1]), RustBridge.Unhex(f[2]));
				juks.Append(line).Append('\n');
			}
		}
		JukBlob = juks.ToString();
		if (Conversions.ToBoolean(MyProject.Computer.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options\\" + Name, "KeyCode", false)))
		{
			Shortcut.Alt = Conversions.ToBoolean(MyProject.Computer.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options\\" + Name, "Alt", false));
			Shortcut.Ctrl = Conversions.ToBoolean(MyProject.Computer.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options\\" + Name, "Ctrl", false));
			Shortcut.Shift = Conversions.ToBoolean(MyProject.Computer.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options\\" + Name, "Shift", false));
			Shortcut.KeyCode = Conversions.ToInteger(MyProject.Computer.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options\\" + Name, "KeyCode", 0));
		}
		return true;
	}

	private bool RustReady()
	{
		return true;
	}
	public void Init(string Path)
	{
		if (LoadWithRust(Path)) return; // PATCH: XML parsing handled by the Rust bridge
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.CheckCharacters = true;
		xmlReaderSettings.CloseInput = true;
		using XmlReader xmlReader = XmlReader.Create(Path, xmlReaderSettings);
		try
		{
			xmlReader.ReadStartElement("KeyLayout");
			Name = xmlReader.ReadElementString("Name");
			xmlReader.ReadStartElement("Shortcut");
			Shortcut.Alt = Conversions.ToBoolean(xmlReader.ReadElementString("Alt"));
			Shortcut.Ctrl = Conversions.ToBoolean(xmlReader.ReadElementString("Ctrl"));
			Shortcut.Shift = Conversions.ToBoolean(xmlReader.ReadElementString("Shift"));
			Shortcut.KeyCode = Conversions.ToInteger(xmlReader.ReadElementString("KeyCode"));
			xmlReader.ReadEndElement();
			if (Conversions.ToBoolean(MyProject.Computer.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options\\" + Name, "KeyCode", false)))
			{
				Shortcut.Alt = Conversions.ToBoolean(MyProject.Computer.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options\\" + Name, "Alt", false));
				Shortcut.Ctrl = Conversions.ToBoolean(MyProject.Computer.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options\\" + Name, "Ctrl", false));
				Shortcut.Shift = Conversions.ToBoolean(MyProject.Computer.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options\\" + Name, "Shift", false));
				Shortcut.KeyCode = Conversions.ToInteger(MyProject.Computer.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options\\" + Name, "KeyCode", 0));
			}
			IconName = xmlReader.ReadElementString("IconName");
			xmlReader.ReadStartElement("Keys");
			do
			{
				ArrayList arrayList = new ArrayList();
				if ((xmlReader.NodeType == XmlNodeType.Element) | (xmlReader.NodeType == XmlNodeType.Attribute))
				{
					int key = Conversions.ToInteger(xmlReader.GetAttribute("KeyCode"));
					arrayList.Add(xmlReader.GetAttribute("Normal_Option"));
					arrayList.Add(xmlReader.GetAttribute("Shift_Option"));
					xmlReader.Read();
					arrayList.Insert(0, xmlReader.ReadElementString("Normal"));
					arrayList.Insert(1, xmlReader.ReadElementString("Shift"));
					Key.Add(key, arrayList);
				}
				xmlReader.Read();
			}
			while (Operators.CompareString(xmlReader.Name, "Keys", TextCompare: false) != 0);
			xmlReader.ReadEndElement();
			xmlReader.ReadStartElement("Juks");
			do
			{
				if (xmlReader.NodeType == XmlNodeType.Element)
				{
					xmlReader.Read();
					string key2 = xmlReader.ReadElementString("Seq");
					string value = xmlReader.ReadElementString("Out");
					Juk.Add(key2, value);
				}
				xmlReader.Read();
			}
			while (Operators.CompareString(xmlReader.Name, "Juks", TextCompare: false) != 0);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
			xmlReader.Close();
		}
	}

	public void Update()
	{
		if (LoadWithRust(Path)) return; // PATCH: XML parsing handled by the Rust bridge
		Key.Clear();
		Juk.Clear();
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.CheckCharacters = true;
		xmlReaderSettings.CloseInput = true;
		using XmlReader xmlReader = XmlReader.Create(Path, xmlReaderSettings);
		try
		{
			xmlReader.ReadStartElement("KeyLayout");
			Name = xmlReader.ReadElementString("Name");
			xmlReader.ReadStartElement("Shortcut");
			Shortcut.Alt = Conversions.ToBoolean(xmlReader.ReadElementString("Alt"));
			Shortcut.Ctrl = Conversions.ToBoolean(xmlReader.ReadElementString("Ctrl"));
			Shortcut.Shift = Conversions.ToBoolean(xmlReader.ReadElementString("Shift"));
			Shortcut.KeyCode = Conversions.ToInteger(xmlReader.ReadElementString("KeyCode"));
			xmlReader.ReadEndElement();
			if (Conversions.ToBoolean(MyProject.Computer.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options\\" + Name, "Alt", false)))
			{
				Shortcut.Alt = Conversions.ToBoolean(MyProject.Computer.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options\\" + Name, "Alt", false));
				Shortcut.Ctrl = Conversions.ToBoolean(MyProject.Computer.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options\\" + Name, "Ctrl", false));
				Shortcut.Shift = Conversions.ToBoolean(MyProject.Computer.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options\\" + Name, "Shift", false));
				Shortcut.KeyCode = Conversions.ToInteger(MyProject.Computer.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options\\" + Name, "KeyCode", 0));
			}
			IconName = xmlReader.ReadElementString("IconName");
			xmlReader.ReadStartElement("Keys");
			do
			{
				ArrayList arrayList = new ArrayList();
				if ((xmlReader.NodeType == XmlNodeType.Element) | (xmlReader.NodeType == XmlNodeType.Attribute))
				{
					int key = Conversions.ToInteger(xmlReader.GetAttribute("KeyCode"));
					arrayList.Add(xmlReader.GetAttribute("Normal_Option"));
					arrayList.Add(xmlReader.GetAttribute("Shift_Option"));
					xmlReader.Read();
					arrayList.Insert(0, xmlReader.ReadElementString("Normal"));
					arrayList.Insert(1, xmlReader.ReadElementString("Shift"));
					Key.Add(key, arrayList);
				}
				xmlReader.Read();
			}
			while (Operators.CompareString(xmlReader.Name, "Keys", TextCompare: false) != 0);
			xmlReader.ReadEndElement();
			xmlReader.ReadStartElement("Juks");
			do
			{
				if (xmlReader.NodeType == XmlNodeType.Element)
				{
					xmlReader.Read();
					string key2 = xmlReader.ReadElementString("Seq");
					string value = xmlReader.ReadElementString("Out");
					Juk.Add(key2, value);
				}
				xmlReader.Read();
			}
			while (Operators.CompareString(xmlReader.Name, "Juks", TextCompare: false) != 0);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
			xmlReader.Close();
		}
	}
}
