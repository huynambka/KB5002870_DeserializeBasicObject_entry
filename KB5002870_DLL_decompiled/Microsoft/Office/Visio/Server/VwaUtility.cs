using System;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Web;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.Visio.Server.GraphicsServer;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.Office.Visio.Server;

internal sealed class VwaUtility
{
	internal abstract class ResourceUriProvider
	{
		public abstract string CreateCommonFontUri(string fontName);

		public abstract string CreateDocumentFontUri(string fontName);

		public abstract string CreateImageUri(string imageName);
	}

	internal class BrowserResourceUriProvider : ResourceUriProvider
	{
		public override string CreateCommonFontUri(string fontName)
		{
			return CreateCommonFontUrl(fontName);
		}

		public override string CreateDocumentFontUri(string fontName)
		{
			return Path.GetFileName(fontName);
		}

		public override string CreateImageUri(string imageName)
		{
			throw new NotImplementedException();
		}
	}

	internal class RasterizerResourceUriProvider : ResourceUriProvider
	{
		private string commonFontFolder;

		public RasterizerResourceUriProvider(string commonFontFolder)
		{
			this.commonFontFolder = commonFontFolder;
		}

		public override string CreateCommonFontUri(string fontName)
		{
			string text = Path.Combine(commonFontFolder, Path.GetFileName(fontName));
			return text.Replace("\\", "/");
		}

		public override string CreateDocumentFontUri(string fontName)
		{
			return Path.GetFileName(fontName);
		}

		public override string CreateImageUri(string imageName)
		{
			return Path.GetFileName(imageName);
		}
	}

	internal const string LinkHtmlFormat = "<link rel=\"stylesheet\" text=\"text/css\" href=\"{0}\" />";

	internal const string CommonFontMark = "CommonFonts";

	internal const string OffSrvRegistryKey = "SOFTWARE\\Microsoft\\Office Server\\16.0";

	internal const string TemplatePath = "TemplatePath";

	internal const string CommonFontsFolderRelativePath = "LAYOUTS\\inc\\CommonFonts";

	internal static readonly char[] UrlSplitChars = new char[1] { '/' };

	private static string commonFontsFolderAbsolutePath;

	internal static string CurrentUserName => HttpContext.Current?.User?.Identity?.Name;

	internal static int CurrentUserID
	{
		get
		{
			int result = 0;
			if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null)
			{
				result = ((SPMember)SPContext.Current.Web.CurrentUser).ID;
			}
			return result;
		}
	}

	internal static string CurrentWebServerRelativeUrl
	{
		get
		{
			string text = null;
			if (SPContext.Current != null && SPContext.Current.Web != null)
			{
				text = SPContext.Current.Web.ServerRelativeUrl;
			}
			if (text != null)
			{
				if (text.Length > 0 && text.EndsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					text = text.Substring(0, checked(text.Length - 1));
				}
				if (text.Length > 0 && !text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					text = string.Format(CultureInfo.InvariantCulture, "/{0}", new object[1] { text });
				}
			}
			else
			{
				text = string.Empty;
			}
			return text;
		}
	}

	internal static int ContextCompatibilityLevel
	{
		get
		{
			string text = ConfigurationManager.AppSettings["VwaCompatLevel"];
			if (string.IsNullOrEmpty(text) || !int.TryParse(text, out var result))
			{
				return SPUtility.ContextCompatibilityLevel;
			}
			return result;
		}
	}

	internal static string CommonFontsFolder
	{
		get
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected O, but got Unknown
			if (commonFontsFolderAbsolutePath != null)
			{
				return commonFontsFolderAbsolutePath;
			}
			string templateFolder = string.Empty;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0");
				templateFolder = (string)registryKey.GetValue("TemplatePath", string.Empty);
			});
			commonFontsFolderAbsolutePath = Path.Combine(templateFolder, "LAYOUTS\\inc\\CommonFonts");
			return commonFontsFolderAbsolutePath;
		}
	}

	private VwaUtility()
	{
	}

	public static XmlReaderSettings CreateSafeXmlReaderSettings()
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.XmlResolver = null;
		xmlReaderSettings.CloseInput = true;
		return xmlReaderSettings;
	}

	public static XmlReader CreateSafeXmlReader(Stream input)
	{
		XmlReaderSettings settings = CreateSafeXmlReaderSettings();
		return XmlReader.Create(input, settings);
	}

	public static XmlReader CreateSafeXmlReader(string input)
	{
		XmlReaderSettings settings = CreateSafeXmlReaderSettings();
		StringReader stringReader = new StringReader(input);
		try
		{
			XmlReader result = XmlReader.Create(stringReader, settings);
			stringReader = null;
			return result;
		}
		finally
		{
			stringReader?.Dispose();
		}
	}

	public static void SafeLoadXml(string input, XmlDocument output)
	{
		using XmlReader reader = CreateSafeXmlReader(input);
		output.Load(reader);
	}

	public static XPathDocument CreateSafeXPathDocument(Stream input)
	{
		using XmlReader reader = CreateSafeXmlReader(input);
		return new XPathDocument(reader);
	}

	public static XPathDocument CreateSafeXPathDocument(string input)
	{
		using XmlReader reader = CreateSafeXmlReader(input);
		return new XPathDocument(reader);
	}

	internal static string CreateVisioHttpHandlerBaseUrl()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}/{1}/VisioWebAccess/{2}", new object[3]
		{
			CurrentWebServerRelativeUrl,
			SPUtility.ContextLayoutsFolder,
			GetHttpHandlerName()
		});
	}

	internal static string GetHttpHandlerName()
	{
		if (14 == ContextCompatibilityLevel)
		{
			return "GetDiagram.vdw";
		}
		return "VisioWebAccess.ashx";
	}

	internal static string CreateCommonFontUrl(string fontName)
	{
		return string.Format(CultureInfo.InvariantCulture, "/{0}/inc/CommonFonts/{1}", new object[2]
		{
			SPUtility.ContextLayoutsFolder,
			Path.GetFileName(fontName)
		});
	}

	internal static string CreateLayoutVwaFileUrl(string fileName)
	{
		return string.Format(CultureInfo.InvariantCulture, "/{0}/images/{1}", new object[2]
		{
			SPUtility.ContextLayoutsFolder,
			Path.GetFileName(fileName)
		});
	}

	internal static void UpdateResourceUri(XmlDocument xamlDoc, ResourceUriProvider uriProvider)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xamlDoc.NameTable);
		xmlNamespaceManager.AddNamespace("xaml", "http://schemas.microsoft.com/winfx/2006/xaml/presentation");
		XmlNodeList xmlNodeList = xamlDoc.SelectNodes("//xaml:Glyphs", xmlNamespaceManager);
		foreach (XmlNode item in xmlNodeList)
		{
			XmlAttribute xmlAttribute = item.Attributes["FontUri"];
			string value = xmlAttribute.Value;
			if (value.Contains("CommonFonts"))
			{
				xmlAttribute.Value = uriProvider.CreateCommonFontUri(value);
				item.Attributes.RemoveNamedItem("Indices");
			}
			else
			{
				xmlAttribute.Value = uriProvider.CreateDocumentFontUri(value);
			}
		}
	}

	internal static void ValidateRasterDiagram(RasterDiagram diagram)
	{
		Exception ex = new InvalidOperationException();
		if (diagram == null)
		{
			throw ex;
		}
		if (diagram.Image != null != (diagram.DataSources == null))
		{
			throw ex;
		}
		if (diagram.Image != null && (diagram.ShapeInfo == null || diagram.AreaMaps == null))
		{
			throw ex;
		}
	}

	internal static void ValidateVectorDiagram(VectorDiagram diagram)
	{
		Exception ex = new InvalidOperationException();
		if (diagram == null)
		{
			throw ex;
		}
		if (diagram.OutputPage != null != (diagram.DataSources == null))
		{
			throw ex;
		}
		if (diagram.OutputPage != null && (diagram.OutputPage.Xaml == null || diagram.OutputPage.ShapeInfo == null))
		{
			throw ex;
		}
	}

	internal static void ProcessRasterDiagram(RasterDiagram diagram)
	{
		XmlDocument xmlDocument = new XmlDocument();
		SafeLoadXml(diagram.AreaMaps, xmlDocument);
		XmlDocument xmlDocument2 = new XmlDocument();
		SafeLoadXml(diagram.ShapeInfo, xmlDocument2);
		string value = (VisioProxyContext.Default.CurrentFileRequiresCheckout ? "1" : "0");
		AppendDocumentAttribute(xmlDocument2, "RequiresCheckout", value);
		XmlNode xmlNode = xmlDocument2.SelectSingleNode("/Page");
		XmlNode xmlNode2 = xmlDocument.SelectSingleNode("/Page/Shapes");
		if (xmlNode2 != null)
		{
			XmlNode newChild = xmlDocument2.ImportNode(xmlNode2, deep: true);
			xmlNode.AppendChild(newChild);
		}
		diagram.ShapeInfo = xmlDocument2.OuterXml;
		diagram.AreaMaps = null;
	}

	internal static void ProcessVectorDiagram(VectorDiagram diagram)
	{
		XmlDocument xmlDocument = new XmlDocument();
		SafeLoadXml(diagram.OutputPage.Xaml, xmlDocument);
		UpdateResourceUri(xmlDocument, new BrowserResourceUriProvider());
		string value = (VisioProxyContext.Default.CurrentFileRequiresCheckout ? "1" : "0");
		string shapeInfo = AppendDocumentAttribute(diagram.OutputPage.ShapeInfo, "RequiresCheckout", value);
		diagram.OutputPage.Xaml = xmlDocument.OuterXml;
		diagram.OutputPage.ShapeInfo = shapeInfo;
	}

	internal static void AppendDocumentAttribute(XmlDocument xmlDoc, string name, string value)
	{
		XmlAttribute xmlAttribute = xmlDoc.CreateAttribute(name);
		xmlAttribute.Value = value;
		xmlDoc.DocumentElement.Attributes.Append(xmlAttribute);
	}

	internal static string AppendDocumentAttribute(string docString, string name, string value)
	{
		int num = docString.IndexOf("<Page", StringComparison.OrdinalIgnoreCase);
		if (num < 0)
		{
			throw new InvalidOperationException();
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(docString.Substring(0, num));
		stringBuilder.Append("<Page");
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, " {0}=\"{1}\"", new object[2] { name, value }));
		stringBuilder.Append(docString.Substring(checked(num + "<Page".Length)));
		return stringBuilder.ToString();
	}

	internal static void CompressEncodePage(HttpContext context)
	{
		HttpResponse response = context.Response;
		string text = context.Request.Headers["Accept-Encoding"];
		if (!string.IsNullOrEmpty(text))
		{
			if (text.Contains("gzip"))
			{
				response.Filter = new GZipStream(response.Filter, CompressionMode.Compress);
				response.AppendHeader("Content-Encoding", "gzip");
			}
			else if (text.Contains("deflate"))
			{
				response.Filter = new DeflateStream(response.Filter, CompressionMode.Compress);
				response.AppendHeader("Content-Encoding", "deflate");
			}
		}
	}

	internal static string XPathEscapeSingleQuote(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return "''";
		}
		char c = str[0];
		bool flag = c == '\'';
		StringBuilder stringBuilder = new StringBuilder("concat(");
		stringBuilder.Append(flag ? '"' : '\'');
		stringBuilder.Append(c);
		for (int i = 1; i < str.Length; i = checked(i + 1))
		{
			char c2 = c;
			c = str[i];
			if (c == '\'')
			{
				flag = true;
				if (c2 != '\'')
				{
					stringBuilder.Append("',\"");
				}
			}
			else if (c2 == '\'')
			{
				stringBuilder.Append("\",'");
			}
			stringBuilder.Append(c);
		}
		if (flag)
		{
			stringBuilder.Append((c == '\'') ? "\")" : "')");
			return stringBuilder.ToString();
		}
		return '\'' + str + '\'';
	}
}
