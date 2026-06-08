using System;
using System.Collections.Generic;
using System.Web;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class Browser
{
	internal const int SPUIVersionV4 = 4;

	internal const int BrowserMajorVersionUnknown = -1;

	internal const BrowserType FirstBrowserType = BrowserType.None;

	internal const int NumberOfBrowsers = 9;

	private static readonly string[] BrowserNames = new string[6] { "None", "IE", "Safari", "Netscape", "Mobile", "IE7Strict" };

	internal static Dictionary<BrowserType, Browser> Browsers = GenerateBrowsers();

	internal static Dictionary<string, BrowserType> BrowserNameMap = GenerateBrowserNameMap();

	private string _name;

	private int _clientSideId;

	private BrowserType _type;

	private RenderType _renderType;

	private BrowserType _rootBrowserType;

	internal BrowserType Type => _type;

	internal int O14CompatibleType => _type switch
	{
		BrowserType.IE => 6, 
		BrowserType.Safari => 7, 
		BrowserType.Netscape => 8, 
		_ => (int)_type, 
	};

	internal string Name => _name;

	internal int ClientSideId => _clientSideId;

	internal RenderType RenderType => _renderType;

	internal BrowserType RootBrowserType => _rootBrowserType;

	internal string OverflowY
	{
		get
		{
			BrowserType type = _type;
			if (type == BrowserType.IE)
			{
				return "-ms-overflow-y";
			}
			return "overflow-y";
		}
	}

	internal string OverflowX
	{
		get
		{
			BrowserType type = _type;
			if (type == BrowserType.IE)
			{
				return "-ms-overflow-x";
			}
			return "overflow-x";
		}
	}

	internal string WordBreak
	{
		get
		{
			BrowserType type = _type;
			if (type == BrowserType.IE)
			{
				return "-ms-word-break";
			}
			return "word-break";
		}
	}

	internal string WordWrap
	{
		get
		{
			BrowserType type = _type;
			if (type == BrowserType.IE)
			{
				return "-ms-word-wrap";
			}
			return "word-wrap";
		}
	}

	internal string TextOverflow
	{
		get
		{
			BrowserType type = _type;
			if (type == BrowserType.IE)
			{
				return "-ms-text-overflow";
			}
			return "text-overflow";
		}
	}

	internal string LayoutGridType
	{
		get
		{
			BrowserType type = _type;
			if (type == BrowserType.IE)
			{
				return "-ms-layout-grid-type";
			}
			return "layout-grid-type";
		}
	}

	internal string LayoutGridChar
	{
		get
		{
			BrowserType type = _type;
			if (type == BrowserType.IE)
			{
				return "-ms-layout-grid-char";
			}
			return "layout-grid-char";
		}
	}

	internal string LayoutGridLine
	{
		get
		{
			BrowserType type = _type;
			if (type == BrowserType.IE)
			{
				return "-ms-layout-grid-line";
			}
			return "layout-grid-line";
		}
	}

	internal string LayoutGridMode
	{
		get
		{
			BrowserType type = _type;
			if (type == BrowserType.IE)
			{
				return "-ms-layout-grid-mode";
			}
			return "layout-grid-mode";
		}
	}

	internal bool IsStandard
	{
		get
		{
			if (RenderType == RenderType.Strict)
			{
				return Type != BrowserType.IE7Strict;
			}
			return false;
		}
	}

	private static Dictionary<BrowserType, Browser> GenerateBrowsers()
	{
		Dictionary<BrowserType, Browser> dictionary = new Dictionary<BrowserType, Browser>(EnumComparer.IntValue(BrowserType.None));
		dictionary.Add(BrowserType.None, new Browser(BrowserType.None, 0, RenderType.Quirks, BrowserType.None));
		dictionary.Add(BrowserType.IE, new Browser(BrowserType.IE, 1, RenderType.Strict, BrowserType.IE));
		dictionary.Add(BrowserType.Safari, new Browser(BrowserType.Safari, 2, RenderType.Strict, BrowserType.Safari));
		dictionary.Add(BrowserType.Netscape, new Browser(BrowserType.Netscape, 3, RenderType.Strict, BrowserType.Netscape));
		dictionary.Add(BrowserType.Mobile, new Browser(BrowserType.Mobile, 4, RenderType.Quirks, BrowserType.Mobile));
		dictionary.Add(BrowserType.IE7Strict, new Browser(BrowserType.IE7Strict, 1, RenderType.Strict, BrowserType.IE));
		return dictionary;
	}

	private static Dictionary<string, BrowserType> GenerateBrowserNameMap()
	{
		Dictionary<string, BrowserType> dictionary = new Dictionary<string, BrowserType>(StringComparer.OrdinalIgnoreCase);
		dictionary.Add("None", BrowserType.None);
		dictionary.Add("IE", BrowserType.IE);
		dictionary.Add("Safari", BrowserType.Safari);
		dictionary.Add("Netscape", BrowserType.Netscape);
		dictionary.Add("Mobile", BrowserType.Mobile);
		dictionary.Add("IE7Strict", BrowserType.IE7Strict);
		return dictionary;
	}

	internal Browser(BrowserType browserType, int clientSideId, RenderType renderType, BrowserType rootType)
	{
		_clientSideId = clientSideId;
		_type = browserType;
		_name = BrowserNames[(int)browserType];
		_renderType = renderType;
		_rootBrowserType = rootType;
	}

	internal static void DetectBrowserAndVersion(HttpContext context, int uiVersion, out Browser browser, out int majorVersion)
	{
		bool flag = uiVersion >= 4;
		BrowserType key;
		if (string.IsNullOrEmpty(context.Request.UserAgent))
		{
			key = BrowserType.None;
			majorVersion = -1;
		}
		else
		{
			majorVersion = context.Request.Browser.MajorVersion;
			if (context.Request.UserAgent.Contains(BrowserNames[2]))
			{
				key = BrowserType.Safari;
			}
			else if (string.Compare(context.Request.Browser.Browser, BrowserNames[1], StringComparison.OrdinalIgnoreCase) == 0 || context.Request.UserAgent.Contains("Trident"))
			{
				if (flag)
				{
					if (context.Request.UserAgent.Contains("Trident/6.0") || context.Request.UserAgent.Contains("Trident/7.0"))
					{
						key = BrowserType.IE;
						majorVersion = 10;
					}
					else if (context.Request.UserAgent.Contains("Trident/5.0"))
					{
						key = BrowserType.IE;
						majorVersion = 9;
					}
					else if (majorVersion > 7)
					{
						key = BrowserType.IE;
					}
					else if (majorVersion == 7 && context.Request.UserAgent.Contains("Trident"))
					{
						key = BrowserType.IE;
						majorVersion = 8;
					}
					else
					{
						key = BrowserType.IE7Strict;
					}
				}
				else
				{
					key = BrowserType.IE;
				}
			}
			else
			{
				key = ((string.Compare(context.Request.Browser.Browser, BrowserNames[3], StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(context.Request.Browser.Browser, "Mozilla", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(context.Request.Browser.Browser, "FireFox", StringComparison.OrdinalIgnoreCase) == 0 || context.Request.UserAgent.Contains("Mozilla")) ? BrowserType.Netscape : BrowserType.None);
			}
		}
		browser = Browsers[key];
	}

	internal static Browser DetectBrowser(HttpContext context, int uiVersion)
	{
		DetectBrowserAndVersion(context, uiVersion, out var browser, out var _);
		return browser;
	}
}
