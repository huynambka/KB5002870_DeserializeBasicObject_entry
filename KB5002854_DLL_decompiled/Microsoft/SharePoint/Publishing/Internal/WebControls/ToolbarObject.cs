using System;
using System.Collections;
using System.Globalization;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal abstract class ToolbarObject : WebControl
{
	private static byte instances;

	private Hashtable eventhandlers;

	private string userText;

	private string tooltip;

	private string hoveractivestyle;

	private string hoverinactivestyle;

	private bool displayState;

	private bool enabledState;

	public static byte Instances
	{
		get
		{
			lock (typeof(ToolbarObject))
			{
				return instances;
			}
		}
		set
		{
			lock (typeof(ToolbarObject))
			{
				instances = value;
			}
		}
	}

	public Hashtable EventHandlers => eventhandlers;

	public string Text
	{
		get
		{
			return userText;
		}
		set
		{
			userText = value;
		}
	}

	public string Title
	{
		get
		{
			return tooltip;
		}
		set
		{
			tooltip = value;
		}
	}

	public string HoverActiveStyle
	{
		get
		{
			if (!string.IsNullOrEmpty(hoveractivestyle))
			{
				return hoveractivestyle;
			}
			return "ms-menubuttonactivehover";
		}
		set
		{
			hoveractivestyle = value;
		}
	}

	public string HoverInActiveStyle
	{
		get
		{
			if (!string.IsNullOrEmpty(hoverinactivestyle))
			{
				return hoverinactivestyle;
			}
			return "ms-menubuttoninactivehover";
		}
		set
		{
			hoverinactivestyle = value;
		}
	}

	public bool DisplayState
	{
		get
		{
			return displayState;
		}
		set
		{
			displayState = value;
		}
	}

	public bool EnabledState
	{
		get
		{
			return enabledState;
		}
		set
		{
			enabledState = value;
		}
	}

	public bool RightAligned { get; set; }

	protected ToolbarObject()
	{
		byte num = Instances;
		checked
		{
			Instances = (byte)unchecked((int)checked(unchecked((uint)num) + 1u));
			ID = "ToolbarButton" + num;
			Text = "";
			Title = "";
			AccessKey = string.Empty;
			Width = Unit.Pixel(100);
			CssClass = "ms-menutoolbar";
			DisplayState = true;
			EnabledState = true;
			eventhandlers = new Hashtable();
		}
	}

	protected ToolbarObject(string id, string menuText, string title, string accessKey, string cssStyle, string width, bool displayState, bool enabledState)
	{
		checked
		{
			string iD;
			if (id != null)
			{
				iD = id;
			}
			else
			{
				byte num = Instances;
				Instances = (byte)unchecked((int)checked(unchecked((uint)num) + 1u));
				iD = "SMToolbarButton" + num;
			}
			ID = iD;
			Text = menuText;
			Title = (string.IsNullOrEmpty(title) ? menuText : title);
			AccessKey = accessKey;
			Width = Unit.Parse(width, CultureInfo.InvariantCulture);
			CssClass = (string.IsNullOrEmpty(cssStyle) ? "ms-menubuttoninactivehover" : cssStyle);
			DisplayState = displayState;
			EnabledState = enabledState;
			eventhandlers = new Hashtable();
		}
	}

	public void AttachEvent(string eventName, string script)
	{
		if (EventHandlers.ContainsKey(eventName))
		{
			EventHandlers.Remove(eventName);
		}
		EventHandlers.Add(eventName, script);
	}

	protected string UnderlineAccessKey()
	{
		int num = Text.IndexOf(AccessKey, StringComparison.Ordinal);
		if (num < 0)
		{
			return Text;
		}
		return Text.Substring(0, num) + "<u>" + Text.Substring(num, 1) + "</u>" + Text.Substring(checked(num + 1));
	}
}
