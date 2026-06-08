using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class ThemeFontFace
{
	private const string FontFaceBlockFormat = "@font-face {{\r\n    font-family: \"{0}\";\r\n    src: url(\"{1}\");\r\n    src: local(\"{0}\"),\r\n         url(\"{2}\") format(\"embedded-opentype\"),\r\n         url(\"{3}\") format(\"woff\"),\r\n         url(\"{4}\") format(\"truetype\"),\r\n         url(\"{5}\") format(\"svg\");\r\n    font-style: normal;\r\n    font-weight: normal;\r\n}}";

	private const string WebSafeFontXmlFormat = "<{0}:{1}{2} typeface=\"{3}\"/>";

	private const string WebFontXmlFormat = "<{0}:{1}{2} typeface=\"{3}\" eotsrc=\"{4}\" woffsrc=\"{5}\" ttfsrc=\"{6}\" svgsrc=\"{7}\" largeimgsrc=\"{8}\" smallimgsrc=\"{9}\" />";

	private const string TypefaceXPath = "./@typeface";

	private const string EOTSrcXPath = "./@eotsrc";

	private const string WOFFSrcXPath = "./@woffsrc";

	private const string TTFSrcXPath = "./@ttfsrc";

	private const string SVGSrcXPath = "./@svgsrc";

	private const string LargeImgSrcXPath = "./@largeimgsrc";

	private const string SmallImgSrcXPath = "./@smallimgsrc";

	public string Name { get; private set; }

	public bool IsWebFont { get; private set; }

	private Uri EOTUrl { get; set; }

	private Uri WOFFUrl { get; set; }

	private Uri TTFUrl { get; set; }

	private Uri SVGUrl { get; set; }

	public Uri LargeImageUrl { get; private set; }

	public Uri SmallImageUrl { get; private set; }

	public string PreviewFontFaceBlock
	{
		get
		{
			if (!IsWebFont)
			{
				return null;
			}
			return GenerateFontFaceBlock(0);
		}
	}

	private ThemeFontFace()
	{
	}

	private ThemeFontFace(string name)
	{
		Name = name;
		IsWebFont = false;
	}

	private ThemeFontFace(string name, Uri eotUrl, Uri woffUrl, Uri ttfUrl, Uri svgUrl, Uri largeImageUrl, Uri smallImageUrl)
	{
		Name = name;
		EOTUrl = eotUrl;
		WOFFUrl = woffUrl;
		TTFUrl = ttfUrl;
		SVGUrl = svgUrl;
		LargeImageUrl = largeImageUrl;
		SmallImageUrl = smallImageUrl;
		IsWebFont = true;
	}

	public static ThemeFontFace Create(string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		return new ThemeFontFace(name);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public static ThemeFontFace Create(XPathNavigator xpnFontNode, XmlNamespaceManager nsm)
	{
		string value = xpnFontNode.SelectSingleNode("./@typeface", nsm).Value;
		if (value == null)
		{
			ULS.SendTraceTag(1407007u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error when parsing font XML: typeface attribute must be defined");
			throw new XmlException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingSPFontTypefaceAttribute"));
		}
		XPathNavigator xPathNavigator = xpnFontNode.SelectSingleNode("./@eotsrc", nsm);
		XPathNavigator xPathNavigator2 = xpnFontNode.SelectSingleNode("./@woffsrc", nsm);
		XPathNavigator xPathNavigator3 = xpnFontNode.SelectSingleNode("./@ttfsrc", nsm);
		XPathNavigator xPathNavigator4 = xpnFontNode.SelectSingleNode("./@svgsrc", nsm);
		XPathNavigator xPathNavigator5 = xpnFontNode.SelectSingleNode("./@largeimgsrc", nsm);
		XPathNavigator xPathNavigator6 = xpnFontNode.SelectSingleNode("./@smallimgsrc", nsm);
		if ((xPathNavigator != null || xPathNavigator2 != null || xPathNavigator3 != null || xPathNavigator4 != null || xPathNavigator5 != null || xPathNavigator6 != null) && (xPathNavigator == null || xPathNavigator2 == null || xPathNavigator3 == null || xPathNavigator4 == null || xPathNavigator5 == null || xPathNavigator6 == null))
		{
			ULS.SendTraceTag(1407008u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error when parsing font XML for font '{0}': web-font attributes must either all be defined or all not defined", value);
			throw new XmlException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingOrTooManyWebFontAttributes", value));
		}
		if (xPathNavigator == null)
		{
			return new ThemeFontFace(value);
		}
		Uri eotUrl = CreateSrcUri(xPathNavigator.Value, value, "eotsrc");
		Uri woffUrl = CreateSrcUri(xPathNavigator2.Value, value, "woffsrc");
		Uri ttfUrl = CreateSrcUri(xPathNavigator3.Value, value, "ttfsrc");
		Uri svgUrl = CreateSrcUri(xPathNavigator4.Value, value, "svgsrc");
		Uri largeImageUrl = CreateSrcUri(xPathNavigator5.Value, value, "largeimgsrc");
		Uri smallImageUrl = CreateSrcUri(xPathNavigator6.Value, value, "smallimgsrc");
		return new ThemeFontFace(value, eotUrl, woffUrl, ttfUrl, svgUrl, largeImageUrl, smallImageUrl);
	}

	private static Uri CreateSrcUri(string strUri, string fontName, string attributeName)
	{
		Uri result = null;
		if (!Uri.TryCreate(strUri, UriKind.RelativeOrAbsolute, out result))
		{
			ULS.SendTraceTag(1407009u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Error when parsing font XML for font '{0}': URL for attribute '{1}' is invalid.", fontName, attributeName);
			throw new UriFormatException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidWebFontSrcUrl", fontName, attributeName));
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return Name;
	}

	public string GenerateFontFaceBlock(int clientTag)
	{
		if (!IsWebFont)
		{
			ULS.SendTraceTag(1407010u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GenerateFontFaceBlock is not a valid operation for web-safe fonts");
			throw new InvalidOperationException();
		}
		string text = "?ctag=" + clientTag.ToString(CultureInfo.InvariantCulture);
		string text2 = string.Concat(EOTUrl, text);
		string text3 = string.Concat(WOFFUrl, text);
		string text4 = string.Concat(TTFUrl, text);
		string text5 = string.Concat(SVGUrl, text, "#web");
		return string.Format(CultureInfo.InvariantCulture, "@font-face {{\r\n    font-family: \"{0}\";\r\n    src: url(\"{1}\");\r\n    src: local(\"{0}\"),\r\n         url(\"{2}\") format(\"embedded-opentype\"),\r\n         url(\"{3}\") format(\"woff\"),\r\n         url(\"{4}\") format(\"truetype\"),\r\n         url(\"{5}\") format(\"svg\");\r\n    font-style: normal;\r\n    font-weight: normal;\r\n}}", Name, text2, text2 + "&x=0", text3, text4, text5);
	}

	internal string GenerateFontXml(string prefix, string family, string script)
	{
		if (family == null && script == null)
		{
			throw new ArgumentNullException("family");
		}
		if (family == null)
		{
			family = "font";
			script = string.Format(CultureInfo.InvariantCulture, " script=\"{0}\"", new object[1] { SPHttpUtility.XmlValueEncode(script) });
		}
		else
		{
			script = string.Empty;
		}
		if (IsWebFont)
		{
			return string.Format(CultureInfo.InvariantCulture, "<{0}:{1}{2} typeface=\"{3}\" eotsrc=\"{4}\" woffsrc=\"{5}\" ttfsrc=\"{6}\" svgsrc=\"{7}\" largeimgsrc=\"{8}\" smallimgsrc=\"{9}\" />", SPHttpUtility.XmlNameEncode(prefix), SPHttpUtility.XmlNameEncode(family), script, SPHttpUtility.XmlValueEncode(Name), SPHttpUtility.XmlValueEncode(EOTUrl.ToString()), SPHttpUtility.XmlValueEncode(WOFFUrl.ToString()), SPHttpUtility.XmlValueEncode(TTFUrl.ToString()), SPHttpUtility.XmlValueEncode(SVGUrl.ToString()), SPHttpUtility.XmlValueEncode(LargeImageUrl.ToString()), SPHttpUtility.XmlValueEncode(SmallImageUrl.ToString()));
		}
		return string.Format(CultureInfo.InvariantCulture, "<{0}:{1}{2} typeface=\"{3}\"/>", SPHttpUtility.XmlNameEncode(prefix), SPHttpUtility.XmlNameEncode(family), script, SPHttpUtility.XmlValueEncode(Name));
	}
}
