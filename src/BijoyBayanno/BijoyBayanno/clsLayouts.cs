using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System.Text;
using BijoyBayanno.My;
using Microsoft.VisualBasic;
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

	// Set by LoadWithRust: false when the last file failed validation.
	public bool Valid;

	public string LastError = "";

	public clsLayouts()
	{
		Key = new Dictionary<int, ArrayList>();
		Juk = new Dictionary<string, string>();
	}

	private bool LoadWithRust(string layoutPath)
	{
		LastError = "";
		string blob = RustBridge.ParseLayout(layoutPath);
		if (string.IsNullOrEmpty(blob)) return false;
		string newName = null;
		string newIcon = null;
		LayoutShortcut newShortcut = default(LayoutShortcut);
		bool gotShortcut = false;
		Dictionary<int, ArrayList> newKey = new Dictionary<int, ArrayList>();
		Dictionary<string, string> newJuk = new Dictionary<string, string>();
		StringBuilder juks = new StringBuilder();
		foreach (string line in blob.Split('\n'))
		{
			string[] f = line.Split('\t');
			if (f.Length < 2) continue;
			if (f[0] == "N") newName = RustBridge.Unhex(f[1]);
			else if (f[0] == "I") newIcon = RustBridge.Unhex(f[1]);
			else if (f[0] == "S" && f.Length >= 5)
			{
				newShortcut.Alt = f[1] == "1";
				newShortcut.Ctrl = f[2] == "1";
				newShortcut.Shift = f[3] == "1";
				newShortcut.KeyCode = Conversions.ToInteger(f[4]);
				gotShortcut = true;
			}
			else if (f[0] == "K" && f.Length >= 6)
			{
				ArrayList a = new ArrayList();
				a.Add(RustBridge.Unhex(f[2]));
				a.Add(RustBridge.Unhex(f[3]));
				a.Add(RustBridge.Unhex(f[4]));
				a.Add(RustBridge.Unhex(f[5]));
				newKey[Conversions.ToInteger(f[1])] = a;
			}
			else if (f[0] == "J" && f.Length >= 3)
			{
				newJuk[RustBridge.Unhex(f[1])] = RustBridge.Unhex(f[2]);
				juks.Append(line).Append('\n');
			}
		}
		string error;
		if (!Validate(newName, newIcon, newKey, newJuk, gotShortcut ? newShortcut.KeyCode : 0, out error))
		{
			LastError = "Invalid layout '" + layoutPath + "': " + error;
			Valid = false;
			Interaction.MsgBox(LastError, MsgBoxStyle.Critical, "Bijoy Bayanno - Layout error");
			return false;
		}
		// Commit only after validation so a bad file can never replace a working layout.
		Name = newName;
		IconName = newIcon;
		Shortcut = newShortcut;
		Key.Clear();
		foreach (KeyValuePair<int, ArrayList> kv in newKey) Key.Add(kv.Key, kv.Value);
		Juk.Clear();
		foreach (KeyValuePair<string, string> kv in newJuk) Juk.Add(kv.Key, kv.Value);
		JukBlob = juks.ToString();
		Valid = true;
		if (Conversions.ToBoolean(MyProject.Computer.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options\\" + Name, "KeyCode", false)))
		{
			Shortcut.Alt = Conversions.ToBoolean(MyProject.Computer.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options\\" + Name, "Alt", false));
			Shortcut.Ctrl = Conversions.ToBoolean(MyProject.Computer.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options\\" + Name, "Ctrl", false));
			Shortcut.Shift = Conversions.ToBoolean(MyProject.Computer.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options\\" + Name, "Shift", false));
			Shortcut.KeyCode = Conversions.ToInteger(MyProject.Computer.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\BijoyBayanno\\Options\\" + Name, "KeyCode", 0));
		}
		return true;
	}

	private static bool Validate(string name, string icon, Dictionary<int, ArrayList> key, Dictionary<string, string> juk, int keyCode, out string error)
	{
		if (string.IsNullOrWhiteSpace(name)) { error = "missing <Name>"; return false; }
		if (string.IsNullOrWhiteSpace(icon)) { error = "missing <IconName>"; return false; }
		if (key == null || key.Count == 0) { error = "no <Key> entries"; return false; }
		if ((juk == null || juk.Count == 0) && (name == null || !name.EndsWith("Phonetic", StringComparison.OrdinalIgnoreCase))) { error = "no <Juk> entries"; return false; }
		if (keyCode <= 0) { error = "missing or invalid <Shortcut><KeyCode>"; return false; }
		error = "";
		return true;
	}

	public void Init(string Path)
	{
		if (LoadWithRust(Path)) return; // PATCH: XML parsing handled by the Rust bridge
		if (!string.IsNullOrEmpty(LastError)) return; // validation failed: keep previous layout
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
		if (!string.IsNullOrEmpty(LastError)) return; // validation failed: keep previous layout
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
			ProjectData.ClearProjectError();
		}
		finally
		{
			xmlReader.Close();
		}
	}
}
