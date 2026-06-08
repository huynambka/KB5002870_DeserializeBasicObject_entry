using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021CA RID: 8650
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ThemeFontFace
	{
		// Token: 0x06015403 RID: 87043 RVA: 0x0082EE1D File Offset: 0x0082D01D
		private ThemeFontFace()
		{
		}

		// Token: 0x06015404 RID: 87044 RVA: 0x0082EE25 File Offset: 0x0082D025
		private ThemeFontFace(string name)
		{
			this.Name = name;
			this.IsWebFont = false;
		}

		// Token: 0x06015405 RID: 87045 RVA: 0x0082EE3C File Offset: 0x0082D03C
		private ThemeFontFace(string name, Uri eotUrl, Uri woffUrl, Uri ttfUrl, Uri svgUrl, Uri largeImageUrl, Uri smallImageUrl)
		{
			this.Name = name;
			this.EOTUrl = eotUrl;
			this.WOFFUrl = woffUrl;
			this.TTFUrl = ttfUrl;
			this.SVGUrl = svgUrl;
			this.LargeImageUrl = largeImageUrl;
			this.SmallImageUrl = smallImageUrl;
			this.IsWebFont = true;
		}

		// Token: 0x06015406 RID: 87046 RVA: 0x0082EE8B File Offset: 0x0082D08B
		public static ThemeFontFace Create(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return new ThemeFontFace(name);
		}

		// Token: 0x06015407 RID: 87047 RVA: 0x0082EEA4 File Offset: 0x0082D0A4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static ThemeFontFace Create(XPathNavigator xpnFontNode, XmlNamespaceManager nsm)
		{
			string value = xpnFontNode.SelectSingleNode("./@typeface", nsm).Value;
			if (value == null)
			{
				ULS.SendTraceTag(1407007U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error when parsing font XML: typeface attribute must be defined");
				throw new XmlException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingSPFontTypefaceAttribute", new object[0]));
			}
			XPathNavigator xpathNavigator = xpnFontNode.SelectSingleNode("./@eotsrc", nsm);
			XPathNavigator xpathNavigator2 = xpnFontNode.SelectSingleNode("./@woffsrc", nsm);
			XPathNavigator xpathNavigator3 = xpnFontNode.SelectSingleNode("./@ttfsrc", nsm);
			XPathNavigator xpathNavigator4 = xpnFontNode.SelectSingleNode("./@svgsrc", nsm);
			XPathNavigator xpathNavigator5 = xpnFontNode.SelectSingleNode("./@largeimgsrc", nsm);
			XPathNavigator xpathNavigator6 = xpnFontNode.SelectSingleNode("./@smallimgsrc", nsm);
			if ((xpathNavigator != null || xpathNavigator2 != null || xpathNavigator3 != null || xpathNavigator4 != null || xpathNavigator5 != null || xpathNavigator6 != null) && (xpathNavigator == null || xpathNavigator2 == null || xpathNavigator3 == null || xpathNavigator4 == null || xpathNavigator5 == null || xpathNavigator6 == null))
			{
				ULS.SendTraceTag(1407008U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error when parsing font XML for font '{0}': web-font attributes must either all be defined or all not defined", new object[] { value });
				throw new XmlException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingOrTooManyWebFontAttributes", new object[] { value }));
			}
			if (xpathNavigator == null)
			{
				return new ThemeFontFace(value);
			}
			Uri uri = ThemeFontFace.CreateSrcUri(xpathNavigator.Value, value, "eotsrc");
			Uri uri2 = ThemeFontFace.CreateSrcUri(xpathNavigator2.Value, value, "woffsrc");
			Uri uri3 = ThemeFontFace.CreateSrcUri(xpathNavigator3.Value, value, "ttfsrc");
			Uri uri4 = ThemeFontFace.CreateSrcUri(xpathNavigator4.Value, value, "svgsrc");
			Uri uri5 = ThemeFontFace.CreateSrcUri(xpathNavigator5.Value, value, "largeimgsrc");
			Uri uri6 = ThemeFontFace.CreateSrcUri(xpathNavigator6.Value, value, "smallimgsrc");
			return new ThemeFontFace(value, uri, uri2, uri3, uri4, uri5, uri6);
		}

		// Token: 0x06015408 RID: 87048 RVA: 0x0082F04C File Offset: 0x0082D24C
		private static Uri CreateSrcUri(string strUri, string fontName, string attributeName)
		{
			Uri uri = null;
			if (!Uri.TryCreate(strUri, UriKind.RelativeOrAbsolute, out uri))
			{
				ULS.SendTraceTag(1407009U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error when parsing font XML for font '{0}': URL for attribute '{1}' is invalid.", new object[] { fontName, attributeName });
				throw new UriFormatException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidWebFontSrcUrl", new object[] { fontName, attributeName }));
			}
			return uri;
		}

		// Token: 0x1700650F RID: 25871
		// (get) Token: 0x06015409 RID: 87049 RVA: 0x0082F0B2 File Offset: 0x0082D2B2
		// (set) Token: 0x0601540A RID: 87050 RVA: 0x0082F0BA File Offset: 0x0082D2BA
		public string Name { get; private set; }

		// Token: 0x17006510 RID: 25872
		// (get) Token: 0x0601540B RID: 87051 RVA: 0x0082F0C3 File Offset: 0x0082D2C3
		// (set) Token: 0x0601540C RID: 87052 RVA: 0x0082F0CB File Offset: 0x0082D2CB
		public bool IsWebFont { get; private set; }

		// Token: 0x17006511 RID: 25873
		// (get) Token: 0x0601540D RID: 87053 RVA: 0x0082F0D4 File Offset: 0x0082D2D4
		// (set) Token: 0x0601540E RID: 87054 RVA: 0x0082F0DC File Offset: 0x0082D2DC
		private Uri EOTUrl { get; set; }

		// Token: 0x17006512 RID: 25874
		// (get) Token: 0x0601540F RID: 87055 RVA: 0x0082F0E5 File Offset: 0x0082D2E5
		// (set) Token: 0x06015410 RID: 87056 RVA: 0x0082F0ED File Offset: 0x0082D2ED
		private Uri WOFFUrl { get; set; }

		// Token: 0x17006513 RID: 25875
		// (get) Token: 0x06015411 RID: 87057 RVA: 0x0082F0F6 File Offset: 0x0082D2F6
		// (set) Token: 0x06015412 RID: 87058 RVA: 0x0082F0FE File Offset: 0x0082D2FE
		private Uri TTFUrl { get; set; }

		// Token: 0x17006514 RID: 25876
		// (get) Token: 0x06015413 RID: 87059 RVA: 0x0082F107 File Offset: 0x0082D307
		// (set) Token: 0x06015414 RID: 87060 RVA: 0x0082F10F File Offset: 0x0082D30F
		private Uri SVGUrl { get; set; }

		// Token: 0x17006515 RID: 25877
		// (get) Token: 0x06015415 RID: 87061 RVA: 0x0082F118 File Offset: 0x0082D318
		// (set) Token: 0x06015416 RID: 87062 RVA: 0x0082F120 File Offset: 0x0082D320
		public Uri LargeImageUrl { get; private set; }

		// Token: 0x17006516 RID: 25878
		// (get) Token: 0x06015417 RID: 87063 RVA: 0x0082F129 File Offset: 0x0082D329
		// (set) Token: 0x06015418 RID: 87064 RVA: 0x0082F131 File Offset: 0x0082D331
		public Uri SmallImageUrl { get; private set; }

		// Token: 0x17006517 RID: 25879
		// (get) Token: 0x06015419 RID: 87065 RVA: 0x0082F13A File Offset: 0x0082D33A
		public string PreviewFontFaceBlock
		{
			get
			{
				if (!this.IsWebFont)
				{
					return null;
				}
				return this.GenerateFontFaceBlock(0);
			}
		}

		// Token: 0x0601541A RID: 87066 RVA: 0x0082F14D File Offset: 0x0082D34D
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x0601541B RID: 87067 RVA: 0x0082F158 File Offset: 0x0082D358
		public string GenerateFontFaceBlock(int clientTag)
		{
			if (!this.IsWebFont)
			{
				ULS.SendTraceTag(1407010U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GenerateFontFaceBlock is not a valid operation for web-safe fonts");
				throw new InvalidOperationException();
			}
			string text = "?ctag=" + clientTag.ToString(CultureInfo.InvariantCulture);
			string text2 = this.EOTUrl + text;
			string text3 = this.WOFFUrl + text;
			string text4 = this.TTFUrl + text;
			string text5 = this.SVGUrl + text + "#web";
			return string.Format(CultureInfo.InvariantCulture, "@font-face {{\r\n    font-family: \"{0}\";\r\n    src: url(\"{1}\");\r\n    src: local(\"{0}\"),\r\n         url(\"{2}\") format(\"embedded-opentype\"),\r\n         url(\"{3}\") format(\"woff\"),\r\n         url(\"{4}\") format(\"truetype\"),\r\n         url(\"{5}\") format(\"svg\");\r\n    font-style: normal;\r\n    font-weight: normal;\r\n}}", new object[]
			{
				this.Name,
				text2,
				text2 + "&x=0",
				text3,
				text4,
				text5
			});
		}

		// Token: 0x0601541C RID: 87068 RVA: 0x0082F224 File Offset: 0x0082D424
		internal string GenerateFontXml(string prefix, string family, string script)
		{
			if (family == null && script == null)
			{
				throw new ArgumentNullException("family");
			}
			if (family == null)
			{
				family = "font";
				script = string.Format(CultureInfo.InvariantCulture, " script=\"{0}\"", new object[] { SPHttpUtility.XmlValueEncode(script) });
			}
			else
			{
				script = string.Empty;
			}
			if (this.IsWebFont)
			{
				return string.Format(CultureInfo.InvariantCulture, "<{0}:{1}{2} typeface=\"{3}\" eotsrc=\"{4}\" woffsrc=\"{5}\" ttfsrc=\"{6}\" svgsrc=\"{7}\" largeimgsrc=\"{8}\" smallimgsrc=\"{9}\" />", new object[]
				{
					SPHttpUtility.XmlNameEncode(prefix),
					SPHttpUtility.XmlNameEncode(family),
					script,
					SPHttpUtility.XmlValueEncode(this.Name),
					SPHttpUtility.XmlValueEncode(this.EOTUrl.ToString()),
					SPHttpUtility.XmlValueEncode(this.WOFFUrl.ToString()),
					SPHttpUtility.XmlValueEncode(this.TTFUrl.ToString()),
					SPHttpUtility.XmlValueEncode(this.SVGUrl.ToString()),
					SPHttpUtility.XmlValueEncode(this.LargeImageUrl.ToString()),
					SPHttpUtility.XmlValueEncode(this.SmallImageUrl.ToString())
				});
			}
			return string.Format(CultureInfo.InvariantCulture, "<{0}:{1}{2} typeface=\"{3}\"/>", new object[]
			{
				SPHttpUtility.XmlNameEncode(prefix),
				SPHttpUtility.XmlNameEncode(family),
				script,
				SPHttpUtility.XmlValueEncode(this.Name)
			});
		}

		// Token: 0x0400DCA1 RID: 56481
		private const string FontFaceBlockFormat = "@font-face {{\r\n    font-family: \"{0}\";\r\n    src: url(\"{1}\");\r\n    src: local(\"{0}\"),\r\n         url(\"{2}\") format(\"embedded-opentype\"),\r\n         url(\"{3}\") format(\"woff\"),\r\n         url(\"{4}\") format(\"truetype\"),\r\n         url(\"{5}\") format(\"svg\");\r\n    font-style: normal;\r\n    font-weight: normal;\r\n}}";

		// Token: 0x0400DCA2 RID: 56482
		private const string WebSafeFontXmlFormat = "<{0}:{1}{2} typeface=\"{3}\"/>";

		// Token: 0x0400DCA3 RID: 56483
		private const string WebFontXmlFormat = "<{0}:{1}{2} typeface=\"{3}\" eotsrc=\"{4}\" woffsrc=\"{5}\" ttfsrc=\"{6}\" svgsrc=\"{7}\" largeimgsrc=\"{8}\" smallimgsrc=\"{9}\" />";

		// Token: 0x0400DCA4 RID: 56484
		private const string TypefaceXPath = "./@typeface";

		// Token: 0x0400DCA5 RID: 56485
		private const string EOTSrcXPath = "./@eotsrc";

		// Token: 0x0400DCA6 RID: 56486
		private const string WOFFSrcXPath = "./@woffsrc";

		// Token: 0x0400DCA7 RID: 56487
		private const string TTFSrcXPath = "./@ttfsrc";

		// Token: 0x0400DCA8 RID: 56488
		private const string SVGSrcXPath = "./@svgsrc";

		// Token: 0x0400DCA9 RID: 56489
		private const string LargeImgSrcXPath = "./@largeimgsrc";

		// Token: 0x0400DCAA RID: 56490
		private const string SmallImgSrcXPath = "./@smallimgsrc";
	}
}
