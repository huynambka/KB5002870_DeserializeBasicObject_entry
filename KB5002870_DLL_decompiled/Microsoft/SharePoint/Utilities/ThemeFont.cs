using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web.Script.Serialization;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class ThemeFont
{
	private const string FontXPath = "./dml:{0}";

	private const string FontFamilyLatin = "latin";

	private const string FontFamilyEa = "ea";

	private const string FontFamilyCs = "cs";

	private const string ScriptXPath = "./dml:font";

	internal const string FontScriptLatin = "Latn";

	private ThemeFontFace m_latinFont;

	private ThemeFontFace m_eaFont;

	private ThemeFontFace m_csFont;

	private Dictionary<string, ThemeFontFace> m_Fonts;

	private XPathNavigator m_xpnav;

	private XmlNamespaceManager m_xnsmgr;

	private bool m_legacyFont;

	[Obsolete("Use LatinFontFace instead")]
	[ScriptIgnore]
	[SubsetCallableIncludeObsoleteMember]
	public string LatinFont
	{
		get
		{
			return m_latinFont.Name;
		}
		set
		{
			ThemeFontFace themeFontFace = ThemeFontFace.Create(value);
			SetFontFaceForFamily("latin", m_xpnav, m_xnsmgr, themeFontFace);
			m_latinFont = themeFontFace;
		}
	}

	public ThemeFontFace LatinFontFace
	{
		get
		{
			return m_latinFont;
		}
		set
		{
			SetFontFaceForFamily("latin", m_xpnav, m_xnsmgr, value);
			m_latinFont = value;
		}
	}

	[Obsolete("Use EastAsianFontFace instead")]
	[ScriptIgnore]
	[SubsetCallableIncludeObsoleteMember]
	public string EastAsianFont
	{
		get
		{
			return m_eaFont.Name;
		}
		set
		{
			ThemeFontFace themeFontFace = ThemeFontFace.Create(value);
			SetFontFaceForFamily("ea", m_xpnav, m_xnsmgr, themeFontFace);
			m_eaFont = themeFontFace;
		}
	}

	public ThemeFontFace EastAsianFontFace
	{
		get
		{
			return m_eaFont;
		}
		set
		{
			SetFontFaceForFamily("ea", m_xpnav, m_xnsmgr, value);
			m_eaFont = value;
		}
	}

	[Obsolete("Use ComplexScriptFontFace instead")]
	[ScriptIgnore]
	[SubsetCallableIncludeObsoleteMember]
	public string ComplexScriptFont
	{
		get
		{
			return m_csFont.Name;
		}
		set
		{
			ThemeFontFace themeFontFace = ThemeFontFace.Create(value);
			SetFontFaceForFamily("cs", m_xpnav, m_xnsmgr, themeFontFace);
			m_csFont = themeFontFace;
		}
	}

	public ThemeFontFace ComplexScriptFontFace
	{
		get
		{
			return m_csFont;
		}
		set
		{
			SetFontFaceForFamily("cs", m_xpnav, m_xnsmgr, value);
			m_csFont = value;
		}
	}

	public ThemeFontFace CurrentLanguageFont => GetFontFaceForLanguage((uint)Thread.CurrentThread.CurrentUICulture.LCID);

	internal ThemeFont(XPathNavigator xpnav, XmlNamespaceManager xnsmgr, bool legacyFont = true)
	{
		m_Fonts = new Dictionary<string, ThemeFontFace>();
		m_xpnav = xpnav;
		m_xnsmgr = xnsmgr;
		m_legacyFont = legacyFont;
		Populate();
	}

	private static string MakeXPathFromElementName(string element)
	{
		return string.Format(CultureInfo.InvariantCulture, "./dml:{0}", new object[1] { element });
	}

	private static ThemeFontFace GetFontForFamily(string element, XPathNavigator nav, XmlNamespaceManager nsm)
	{
		XPathNavigator xpnFontNode = nav.SelectSingleNode(MakeXPathFromElementName(element), nsm);
		return ThemeFontFace.Create(xpnFontNode, nsm);
	}

	private void SetFontFaceForFamily(string element, XPathNavigator nav, XmlNamespaceManager nsm, ThemeFontFace value)
	{
		string newNode = value.GenerateFontXml(m_legacyFont ? "a" : "s", element, null);
		nav.SelectSingleNode(MakeXPathFromElementName(element), nsm).ReplaceSelf(newNode);
	}

	private void Populate()
	{
		m_latinFont = GetFontForFamily("latin", m_xpnav, m_xnsmgr);
		m_eaFont = GetFontForFamily("ea", m_xpnav, m_xnsmgr);
		m_csFont = GetFontForFamily("cs", m_xpnav, m_xnsmgr);
		XPathNodeIterator xPathNodeIterator = m_xpnav.Select("./dml:font", m_xnsmgr);
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			string attribute = item.GetAttribute("script", string.Empty);
			if (!m_Fonts.ContainsKey(attribute))
			{
				m_Fonts.Add(attribute, ThemeFontFace.Create(item, m_xnsmgr));
			}
			else
			{
				m_Fonts[attribute] = ThemeFontFace.Create(item, m_xnsmgr);
			}
		}
	}

	[Obsolete("Use GetFontFaceForScript instead")]
	[SubsetCallableIncludeObsoleteMember]
	public string GetFontForScript(string script)
	{
		return GetFontFaceForScript(script)?.Name;
	}

	public ThemeFontFace GetFontFaceForScript(string script)
	{
		if (script == null)
		{
			throw new ArgumentNullException("script");
		}
		if ("Latn" == script)
		{
			return LatinFontFace;
		}
		if (!m_Fonts.ContainsKey(script))
		{
			return null;
		}
		return m_Fonts[script];
	}

	[Obsolete("Use SetFontFaceForScript instead")]
	[SubsetCallableIncludeObsoleteMember]
	public void SetFontForScript(string script, string font)
	{
		SetFontFaceForScript(script, ThemeFontFace.Create(font));
	}

	public void SetFontFaceForScript(string script, ThemeFontFace font)
	{
		if (script == null)
		{
			throw new ArgumentNullException("script");
		}
		if (font == null)
		{
			throw new ArgumentNullException("font");
		}
		if ("Latn" == script)
		{
			LatinFontFace = font;
			return;
		}
		try
		{
			if (m_Fonts.ContainsKey(script))
			{
				m_Fonts[script] = font;
			}
			else
			{
				m_Fonts.Add(script, font);
			}
			XPathNavigator xPathNavigator = m_xpnav.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "{0}/[@script='{1}']", new object[2] { "./dml:font", script }), m_xnsmgr);
			string text = font.GenerateFontXml(m_legacyFont ? "a" : "s", null, script);
			if (xPathNavigator != null)
			{
				xPathNavigator.ReplaceSelf(text);
			}
			else
			{
				m_xpnav.AppendChild(text);
			}
		}
		catch
		{
			ULS.SendTraceTag(1684632112u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Could not update font {0} in the thmx file to new value ({1})", script, font.Name);
		}
	}

	[Obsolete("Use GetFontFaceForLanguage instead")]
	[SubsetCallableIncludeObsoleteMember]
	public string GetFontForLanguage(uint lcid)
	{
		return GetFontFaceForLanguage(lcid)?.Name;
	}

	public ThemeFontFace GetFontFaceForLanguage(uint lcid)
	{
		string scriptFromLCID = ThemeFontLanguageMaps.GetScriptFromLCID(lcid);
		string[] array = scriptFromLCID.Split(',');
		string[] array2 = array;
		foreach (string script in array2)
		{
			ThemeFontFace fontFaceForScript;
			if ((fontFaceForScript = GetFontFaceForScript(script)) != null)
			{
				return fontFaceForScript;
			}
		}
		return GetFontFaceForScript("Latn");
	}
}
