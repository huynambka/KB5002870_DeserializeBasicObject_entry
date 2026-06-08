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

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021C9 RID: 8649
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class ThemeFont
	{
		// Token: 0x060153EB RID: 87019 RVA: 0x0082E8F2 File Offset: 0x0082CAF2
		internal ThemeFont(XPathNavigator xpnav, XmlNamespaceManager xnsmgr, bool legacyFont = true)
		{
			this.m_Fonts = new Dictionary<string, ThemeFontFace>();
			this.m_xpnav = xpnav;
			this.m_xnsmgr = xnsmgr;
			this.m_legacyFont = legacyFont;
			this.Populate();
		}

		// Token: 0x060153EC RID: 87020 RVA: 0x0082E920 File Offset: 0x0082CB20
		private static string MakeXPathFromElementName(string element)
		{
			return string.Format(CultureInfo.InvariantCulture, "./dml:{0}", new object[] { element });
		}

		// Token: 0x060153ED RID: 87021 RVA: 0x0082E948 File Offset: 0x0082CB48
		private static ThemeFontFace GetFontForFamily(string element, XPathNavigator nav, XmlNamespaceManager nsm)
		{
			XPathNavigator xpathNavigator = nav.SelectSingleNode(ThemeFont.MakeXPathFromElementName(element), nsm);
			return ThemeFontFace.Create(xpathNavigator, nsm);
		}

		// Token: 0x060153EE RID: 87022 RVA: 0x0082E96C File Offset: 0x0082CB6C
		private void SetFontFaceForFamily(string element, XPathNavigator nav, XmlNamespaceManager nsm, ThemeFontFace value)
		{
			string text = value.GenerateFontXml(this.m_legacyFont ? "a" : "s", element, null);
			nav.SelectSingleNode(ThemeFont.MakeXPathFromElementName(element), nsm).ReplaceSelf(text);
		}

		// Token: 0x060153EF RID: 87023 RVA: 0x0082E9AC File Offset: 0x0082CBAC
		private void Populate()
		{
			this.m_latinFont = ThemeFont.GetFontForFamily("latin", this.m_xpnav, this.m_xnsmgr);
			this.m_eaFont = ThemeFont.GetFontForFamily("ea", this.m_xpnav, this.m_xnsmgr);
			this.m_csFont = ThemeFont.GetFontForFamily("cs", this.m_xpnav, this.m_xnsmgr);
			XPathNodeIterator xpathNodeIterator = this.m_xpnav.Select("./dml:font", this.m_xnsmgr);
			foreach (object obj in xpathNodeIterator)
			{
				XPathNavigator xpathNavigator = (XPathNavigator)obj;
				string attribute = xpathNavigator.GetAttribute("script", string.Empty);
				if (!this.m_Fonts.ContainsKey(attribute))
				{
					this.m_Fonts.Add(attribute, ThemeFontFace.Create(xpathNavigator, this.m_xnsmgr));
				}
				else
				{
					this.m_Fonts[attribute] = ThemeFontFace.Create(xpathNavigator, this.m_xnsmgr);
				}
			}
		}

		// Token: 0x17006508 RID: 25864
		// (get) Token: 0x060153F0 RID: 87024 RVA: 0x0082EAB8 File Offset: 0x0082CCB8
		// (set) Token: 0x060153F1 RID: 87025 RVA: 0x0082EAC8 File Offset: 0x0082CCC8
		[Obsolete("Use LatinFontFace instead")]
		[ScriptIgnore]
		[SubsetCallableIncludeObsoleteMember]
		public string LatinFont
		{
			get
			{
				return this.m_latinFont.Name;
			}
			set
			{
				ThemeFontFace themeFontFace = ThemeFontFace.Create(value);
				this.SetFontFaceForFamily("latin", this.m_xpnav, this.m_xnsmgr, themeFontFace);
				this.m_latinFont = themeFontFace;
			}
		}

		// Token: 0x17006509 RID: 25865
		// (get) Token: 0x060153F2 RID: 87026 RVA: 0x0082EAFB File Offset: 0x0082CCFB
		// (set) Token: 0x060153F3 RID: 87027 RVA: 0x0082EB03 File Offset: 0x0082CD03
		public ThemeFontFace LatinFontFace
		{
			get
			{
				return this.m_latinFont;
			}
			set
			{
				this.SetFontFaceForFamily("latin", this.m_xpnav, this.m_xnsmgr, value);
				this.m_latinFont = value;
			}
		}

		// Token: 0x1700650A RID: 25866
		// (get) Token: 0x060153F4 RID: 87028 RVA: 0x0082EB24 File Offset: 0x0082CD24
		// (set) Token: 0x060153F5 RID: 87029 RVA: 0x0082EB34 File Offset: 0x0082CD34
		[ScriptIgnore]
		[Obsolete("Use EastAsianFontFace instead")]
		[SubsetCallableIncludeObsoleteMember]
		public string EastAsianFont
		{
			get
			{
				return this.m_eaFont.Name;
			}
			set
			{
				ThemeFontFace themeFontFace = ThemeFontFace.Create(value);
				this.SetFontFaceForFamily("ea", this.m_xpnav, this.m_xnsmgr, themeFontFace);
				this.m_eaFont = themeFontFace;
			}
		}

		// Token: 0x1700650B RID: 25867
		// (get) Token: 0x060153F6 RID: 87030 RVA: 0x0082EB67 File Offset: 0x0082CD67
		// (set) Token: 0x060153F7 RID: 87031 RVA: 0x0082EB6F File Offset: 0x0082CD6F
		public ThemeFontFace EastAsianFontFace
		{
			get
			{
				return this.m_eaFont;
			}
			set
			{
				this.SetFontFaceForFamily("ea", this.m_xpnav, this.m_xnsmgr, value);
				this.m_eaFont = value;
			}
		}

		// Token: 0x1700650C RID: 25868
		// (get) Token: 0x060153F8 RID: 87032 RVA: 0x0082EB90 File Offset: 0x0082CD90
		// (set) Token: 0x060153F9 RID: 87033 RVA: 0x0082EBA0 File Offset: 0x0082CDA0
		[Obsolete("Use ComplexScriptFontFace instead")]
		[SubsetCallableIncludeObsoleteMember]
		[ScriptIgnore]
		public string ComplexScriptFont
		{
			get
			{
				return this.m_csFont.Name;
			}
			set
			{
				ThemeFontFace themeFontFace = ThemeFontFace.Create(value);
				this.SetFontFaceForFamily("cs", this.m_xpnav, this.m_xnsmgr, themeFontFace);
				this.m_csFont = themeFontFace;
			}
		}

		// Token: 0x1700650D RID: 25869
		// (get) Token: 0x060153FA RID: 87034 RVA: 0x0082EBD3 File Offset: 0x0082CDD3
		// (set) Token: 0x060153FB RID: 87035 RVA: 0x0082EBDB File Offset: 0x0082CDDB
		public ThemeFontFace ComplexScriptFontFace
		{
			get
			{
				return this.m_csFont;
			}
			set
			{
				this.SetFontFaceForFamily("cs", this.m_xpnav, this.m_xnsmgr, value);
				this.m_csFont = value;
			}
		}

		// Token: 0x1700650E RID: 25870
		// (get) Token: 0x060153FC RID: 87036 RVA: 0x0082EBFC File Offset: 0x0082CDFC
		public ThemeFontFace CurrentLanguageFont
		{
			get
			{
				return this.GetFontFaceForLanguage((uint)Thread.CurrentThread.CurrentUICulture.LCID);
			}
		}

		// Token: 0x060153FD RID: 87037 RVA: 0x0082EC14 File Offset: 0x0082CE14
		[Obsolete("Use GetFontFaceForScript instead")]
		[SubsetCallableIncludeObsoleteMember]
		public string GetFontForScript(string script)
		{
			ThemeFontFace fontFaceForScript = this.GetFontFaceForScript(script);
			if (fontFaceForScript == null)
			{
				return null;
			}
			return fontFaceForScript.Name;
		}

		// Token: 0x060153FE RID: 87038 RVA: 0x0082EC34 File Offset: 0x0082CE34
		public ThemeFontFace GetFontFaceForScript(string script)
		{
			if (script == null)
			{
				throw new ArgumentNullException("script");
			}
			if ("Latn" == script)
			{
				return this.LatinFontFace;
			}
			if (!this.m_Fonts.ContainsKey(script))
			{
				return null;
			}
			return this.m_Fonts[script];
		}

		// Token: 0x060153FF RID: 87039 RVA: 0x0082EC74 File Offset: 0x0082CE74
		[Obsolete("Use SetFontFaceForScript instead")]
		[SubsetCallableIncludeObsoleteMember]
		public void SetFontForScript(string script, string font)
		{
			this.SetFontFaceForScript(script, ThemeFontFace.Create(font));
		}

		// Token: 0x06015400 RID: 87040 RVA: 0x0082EC84 File Offset: 0x0082CE84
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
				this.LatinFontFace = font;
				return;
			}
			try
			{
				if (this.m_Fonts.ContainsKey(script))
				{
					this.m_Fonts[script] = font;
				}
				else
				{
					this.m_Fonts.Add(script, font);
				}
				XPathNavigator xpathNavigator = this.m_xpnav.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "{0}/[@script='{1}']", new object[] { "./dml:font", script }), this.m_xnsmgr);
				string text = font.GenerateFontXml(this.m_legacyFont ? "a" : "s", null, script);
				if (xpathNavigator != null)
				{
					xpathNavigator.ReplaceSelf(text);
				}
				else
				{
					this.m_xpnav.AppendChild(text);
				}
			}
			catch
			{
				ULS.SendTraceTag(1684632112U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Could not update font {0} in the thmx file to new value ({1})", new object[] { script, font.Name });
			}
		}

		// Token: 0x06015401 RID: 87041 RVA: 0x0082ED98 File Offset: 0x0082CF98
		[SubsetCallableIncludeObsoleteMember]
		[Obsolete("Use GetFontFaceForLanguage instead")]
		public string GetFontForLanguage(uint lcid)
		{
			ThemeFontFace fontFaceForLanguage = this.GetFontFaceForLanguage(lcid);
			if (fontFaceForLanguage == null)
			{
				return null;
			}
			return fontFaceForLanguage.Name;
		}

		// Token: 0x06015402 RID: 87042 RVA: 0x0082EDB8 File Offset: 0x0082CFB8
		public ThemeFontFace GetFontFaceForLanguage(uint lcid)
		{
			string scriptFromLCID = ThemeFontLanguageMaps.GetScriptFromLCID(lcid);
			string[] array = scriptFromLCID.Split(new char[] { ',' });
			foreach (string text in array)
			{
				ThemeFontFace fontFaceForScript;
				if ((fontFaceForScript = this.GetFontFaceForScript(text)) != null)
				{
					return fontFaceForScript;
				}
			}
			return this.GetFontFaceForScript("Latn");
		}

		// Token: 0x0400DC94 RID: 56468
		private const string FontXPath = "./dml:{0}";

		// Token: 0x0400DC95 RID: 56469
		private const string FontFamilyLatin = "latin";

		// Token: 0x0400DC96 RID: 56470
		private const string FontFamilyEa = "ea";

		// Token: 0x0400DC97 RID: 56471
		private const string FontFamilyCs = "cs";

		// Token: 0x0400DC98 RID: 56472
		private const string ScriptXPath = "./dml:font";

		// Token: 0x0400DC99 RID: 56473
		internal const string FontScriptLatin = "Latn";

		// Token: 0x0400DC9A RID: 56474
		private ThemeFontFace m_latinFont;

		// Token: 0x0400DC9B RID: 56475
		private ThemeFontFace m_eaFont;

		// Token: 0x0400DC9C RID: 56476
		private ThemeFontFace m_csFont;

		// Token: 0x0400DC9D RID: 56477
		private Dictionary<string, ThemeFontFace> m_Fonts;

		// Token: 0x0400DC9E RID: 56478
		private XPathNavigator m_xpnav;

		// Token: 0x0400DC9F RID: 56479
		private XmlNamespaceManager m_xnsmgr;

		// Token: 0x0400DCA0 RID: 56480
		private bool m_legacyFont;
	}
}
