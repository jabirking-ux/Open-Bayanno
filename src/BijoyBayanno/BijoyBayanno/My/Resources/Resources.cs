using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace BijoyBayanno.My.Resources;

[DebuggerNonUserCode]
[HideModuleName]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
[CompilerGenerated]
[StandardModule]
internal sealed class Resources
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (object.ReferenceEquals(resourceMan, null))
			{
				ResourceManager resourceManager = new global::BijoyBayanno.SidecarResourceManager("BijoyBayanno.Resources", typeof(Resources).Assembly);
				resourceMan = resourceManager;
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	internal static Icon BanN
	{
		get
		{
			object objectValue = RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("BanN", resourceCulture));
			return (Icon)objectValue;
		}
	}

	internal static Bitmap Bar
	{
		get
		{
			object objectValue = RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Bar", resourceCulture));
			return (Bitmap)objectValue;
		}
	}

	internal static Bitmap Capture
	{
		get
		{
			object objectValue = RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Capture", resourceCulture));
			return (Bitmap)objectValue;
		}
	}

	internal static Bitmap Close
	{
		get
		{
			object objectValue = RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Close", resourceCulture));
			return (Bitmap)objectValue;
		}
	}

	internal static Bitmap Close2
	{
		get
		{
			object objectValue = RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Close2", resourceCulture));
			return (Bitmap)objectValue;
		}
	}

	internal static Bitmap Close3
	{
		get
		{
			object objectValue = RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Close3", resourceCulture));
			return (Bitmap)objectValue;
		}
	}

	internal static Bitmap DragBar
	{
		get
		{
			object objectValue = RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("DragBar", resourceCulture));
			return (Bitmap)objectValue;
		}
	}

	internal static Bitmap kb
	{
		get
		{
			object objectValue = RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("kb", resourceCulture));
			return (Bitmap)objectValue;
		}
	}

	internal static Bitmap Main
	{
		get
		{
			object objectValue = RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Main", resourceCulture));
			return (Bitmap)objectValue;
		}
	}

	internal static Bitmap Main16
	{
		get
		{
			object objectValue = RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Main16", resourceCulture));
			return (Bitmap)objectValue;
		}
	}

	internal static Bitmap Minimize
	{
		get
		{
			object objectValue = RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Minimize", resourceCulture));
			return (Bitmap)objectValue;
		}
	}

	internal static Bitmap show
	{
		get
		{
			object objectValue = RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("show", resourceCulture));
			return (Bitmap)objectValue;
		}
	}

	internal static Bitmap SysTray
	{
		get
		{
			object objectValue = RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("SysTray", resourceCulture));
			return (Bitmap)objectValue;
		}
	}

	internal static Bitmap tools
	{
		get
		{
			object objectValue = RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("tools", resourceCulture));
			return (Bitmap)objectValue;
		}
	}

	internal static Bitmap TopBar
	{
		get
		{
			object objectValue = RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("TopBar", resourceCulture));
			return (Bitmap)objectValue;
		}
	}

	internal static Bitmap Win
	{
		get
		{
			object objectValue = RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("Win", resourceCulture));
			return (Bitmap)objectValue;
		}
	}

	internal static Bitmap XKey
	{
		get
		{
			object objectValue = RuntimeHelpers.GetObjectValue(ResourceManager.GetObject("XKey", resourceCulture));
			return (Bitmap)objectValue;
		}
	}
}
