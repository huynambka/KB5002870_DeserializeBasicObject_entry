using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Script.Serialization;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty, ExcludeInterface = typeof(ISPTheme))]
[SubsetCallableType]
public sealed class SPTheme : ISPTheme
{
	private class SameRecolorImageAttributeComparer : EqualityComparer<ThemingAnnotations.RecolorImageAttribute>
	{
		public override bool Equals(ThemingAnnotations.RecolorImageAttribute lhs, ThemingAnnotations.RecolorImageAttribute rhs)
		{
			if (lhs.hashOverride == rhs.hashOverride && lhs.themeColor == rhs.themeColor && lhs.includeRectangle == rhs.includeRectangle)
			{
				return true;
			}
			return false;
		}

		public override int GetHashCode(ThemingAnnotations.RecolorImageAttribute ria)
		{
			return (ria.hashOverride + ria.themeColor).GetHashCode();
		}
	}

	internal class JavaScriptRectangleConverter : JavaScriptConverter
	{
		public override IEnumerable<Type> SupportedTypes => new Type[1] { typeof(Rectangle) };

		public override IDictionary<string, object> Serialize(object obj, JavaScriptSerializer serializer)
		{
			Rectangle rectangle = ((obj == null) ? new Rectangle(0, 0, 0, 0) : ((Rectangle)obj));
			Dictionary<string, object> dictionary = new Dictionary<string, object>(4);
			dictionary["x"] = rectangle.X;
			dictionary["y"] = rectangle.Y;
			dictionary["width"] = rectangle.Width;
			dictionary["height"] = rectangle.Height;
			return dictionary;
		}

		public override object Deserialize(IDictionary<string, object> dictionary, Type type, JavaScriptSerializer serializer)
		{
			object result = null;
			if (type == typeof(Rectangle))
			{
				result = new Rectangle((int)dictionary["x"], (int)dictionary["y"], (int)dictionary["width"], (int)dictionary["height"]);
			}
			return result;
		}
	}

	internal class ThemeColorConverter : JavaScriptConverter
	{
		public override IEnumerable<Type> SupportedTypes => new Type[1] { typeof(ThemeColor) };

		public override IDictionary<string, object> Serialize(object obj, JavaScriptSerializer serializer)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>(1);
			object value = null;
			if (obj != null && obj is ThemeColor)
			{
				ThemeColor themeColor = obj as ThemeColor;
				value = themeColor.DefaultColor;
			}
			dictionary["DefaultColor"] = value;
			return dictionary;
		}

		public override object Deserialize(IDictionary<string, object> dictionary, Type type, JavaScriptSerializer serializer)
		{
			object result = null;
			if (type == typeof(ThemeColor))
			{
				result = new ThemeColor(Color.FromArgb((int)dictionary["A"], (int)dictionary["R"], (int)dictionary["G"], (int)dictionary["B"]));
			}
			return result;
		}
	}

	internal class RecolorImageAttributeConverter : JavaScriptConverter
	{
		public override IEnumerable<Type> SupportedTypes => new Type[1] { typeof(ThemingAnnotations.RecolorImageAttribute) };

		public override IDictionary<string, object> Serialize(object obj, JavaScriptSerializer serializer)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>(10);
			ThemingAnnotations.RecolorImageAttribute recolorImageAttribute = ((obj == null) ? new ThemingAnnotations.RecolorImageAttribute() : ((ThemingAnnotations.RecolorImageAttribute)obj));
			if (!string.IsNullOrEmpty(recolorImageAttribute.lightThemeColor))
			{
				dictionary["lightThemeColor"] = recolorImageAttribute.lightThemeColor;
			}
			if (!string.IsNullOrEmpty(recolorImageAttribute.lightColor))
			{
				dictionary["lightColor"] = recolorImageAttribute.lightColor;
			}
			if (!string.IsNullOrEmpty(recolorImageAttribute.darkThemeColor))
			{
				dictionary["darkThemeColor"] = recolorImageAttribute.darkThemeColor;
			}
			if (!string.IsNullOrEmpty(recolorImageAttribute.darkColor))
			{
				dictionary["darkColor"] = recolorImageAttribute.darkColor;
			}
			dictionary["themeColor"] = recolorImageAttribute.themeColor;
			dictionary["method"] = recolorImageAttribute.method;
			if (recolorImageAttribute.detach)
			{
				dictionary["detach"] = recolorImageAttribute.detach;
			}
			dictionary["hashOverride"] = recolorImageAttribute.hashOverride;
			if (!recolorImageAttribute.includeRectangle.IsEmpty)
			{
				dictionary["includeRectangle"] = recolorImageAttribute.includeRectangle;
			}
			if (!recolorImageAttribute.excludeRectangle.IsEmpty)
			{
				dictionary["excludeRectangle"] = recolorImageAttribute.excludeRectangle;
			}
			return dictionary;
		}

		public override object Deserialize(IDictionary<string, object> dictionary, Type type, JavaScriptSerializer serializer)
		{
			ThemingAnnotations.RecolorImageAttribute recolorImageAttribute = new ThemingAnnotations.RecolorImageAttribute();
			if (type == typeof(ThemingAnnotations.RecolorImageAttribute))
			{
				recolorImageAttribute.lightThemeColor = dictionary["lightThemeColor"] as string;
				recolorImageAttribute.lightColor = dictionary["lightColor"] as string;
				recolorImageAttribute.darkThemeColor = dictionary["darkThemeColor"] as string;
				recolorImageAttribute.darkColor = dictionary["darkColor"] as string;
				recolorImageAttribute.themeColor = dictionary["themeColor"] as string;
				recolorImageAttribute.method = dictionary["method"] as string;
				recolorImageAttribute.detach = dictionary.ContainsKey("detach") && (bool)dictionary["detach"];
				recolorImageAttribute.hashOverride = dictionary["hashOverride"] as string;
				if (dictionary.ContainsKey("includeRectangle"))
				{
					recolorImageAttribute.includeRectangle = (Rectangle)dictionary["includeRectangle"];
				}
				if (dictionary.ContainsKey("excludeRectangle"))
				{
					recolorImageAttribute.excludeRectangle = (Rectangle)dictionary["excludeRectangle"];
				}
			}
			return recolorImageAttribute;
		}
	}

	private const string ThemePrimary = "ThemePrimary";

	private const string OutputFilename = "theme.sptheme";

	private string m_name;

	private SPColor m_colorPalette;

	private SPFont m_fontScheme;

	private Uri m_backgroundImageUri;

	private string m_uniqueIdentifier;

	private bool m_backgroundImageProcessed;

	private string m_backgroundImageOutputFileName;

	private bool m_isDefault;

	private bool m_applySiteThemeToSuiteNavigation;

	private static SPVolatileCache<int, SPVolatileCache<uint, List<ImageRules>>> s_ImageRulesCache = new SPVolatileCache<int, SPVolatileCache<uint, List<ImageRules>>>();

	private static SPVolatileCache<uint, IDictionary<string, string>> s_LocalizedColorNames = new SPVolatileCache<uint, IDictionary<string, string>>();

	private static readonly string[] s_ColorKeys = new string[42]
	{
		"Aqua", "Black", "Blue", "BlueGray", "BrightGreen", "Brown", "Coral", "DarkBlue", "DarkGreen", "DarkPurple",
		"DarkRed", "DarkTeal", "DarkYellow", "Gold", "Gray25", "Gray50", "Gray80", "Green", "IceBlue", "Indigo",
		"Lavender", "LightBlue", "LightGreen", "LightOrange", "LightTurquoise", "LightYellow", "Lime", "OliveGreen", "Orange", "PaleBlue",
		"Periwinkle", "Pink", "Plum", "Purple", "Red", "Rose", "SkyBlue", "Tan", "Teal", "Turquoise",
		"White", "Yellow"
	};

	private static readonly Guid IndexWebSPThemePrimaryKillSwitch = new Guid("911A3D1C-7213-4C2F-982E-E8FC069C08ED");

	public string Name => m_name;

	public Uri BackgroundImageUri
	{
		get
		{
			return m_backgroundImageUri;
		}
		internal set
		{
			m_backgroundImageUri = value;
		}
	}

	public string AccessibleDescription => m_colorPalette.AccessibleDescription;

	public bool IsInverted => m_colorPalette.IsInverted;

	public bool ApplySiteThemeToSuiteNavigation
	{
		get
		{
			return m_applySiteThemeToSuiteNavigation;
		}
		set
		{
			m_applySiteThemeToSuiteNavigation = value;
		}
	}

	internal bool BackgroundImageProcessed => m_backgroundImageProcessed;

	internal string BackgroundImageOutputFileName => m_backgroundImageOutputFileName;

	private string UniqueIdentifier
	{
		get
		{
			if (m_uniqueIdentifier == null)
			{
				m_uniqueIdentifier = m_colorPalette.ServerRelativeUrl ?? m_colorPalette.Name;
				if (m_fontScheme != null)
				{
					m_uniqueIdentifier = m_uniqueIdentifier + "|" + m_fontScheme.ServerRelativeUrl;
				}
				if (null != m_backgroundImageUri)
				{
					m_uniqueIdentifier = m_uniqueIdentifier + "|" + m_backgroundImageUri.ToString();
				}
			}
			return m_uniqueIdentifier;
		}
	}

	private SPTheme()
	{
	}

	private static List<ImageRules> ReduceDuplicates(IList<ImageRules> rulesList)
	{
		SameRecolorImageAttributeComparer comparer = new SameRecolorImageAttributeComparer();
		Dictionary<string, HashSet<ThemingAnnotations.RecolorImageAttribute>> dictionary = new Dictionary<string, HashSet<ThemingAnnotations.RecolorImageAttribute>>();
		foreach (ImageRules rules in rulesList)
		{
			if (dictionary.ContainsKey(rules.url))
			{
				HashSet<ThemingAnnotations.RecolorImageAttribute> hashSet = dictionary[rules.url];
				hashSet.UnionWith(rules.operations);
			}
			else
			{
				dictionary.Add(rules.url, new HashSet<ThemingAnnotations.RecolorImageAttribute>(rules.operations, comparer));
			}
		}
		List<ImageRules> list = new List<ImageRules>();
		foreach (KeyValuePair<string, HashSet<ThemingAnnotations.RecolorImageAttribute>> item in dictionary)
		{
			list.Add(new ImageRules(item.Key, new List<ThemingAnnotations.RecolorImageAttribute>(item.Value)));
		}
		return list;
	}

	private IList<ImageRules> GetImageRules(SPWeb web, uint lcid)
	{
		int compatibilityLevel = web.Site.CompatibilityLevel;
		if (!s_ImageRulesCache.ContainsKey(compatibilityLevel))
		{
			s_ImageRulesCache[compatibilityLevel] = new SPVolatileCache<uint, List<ImageRules>>();
		}
		SPVolatileCache<uint, List<ImageRules>> sPVolatileCache = s_ImageRulesCache[compatibilityLevel];
		if (!sPVolatileCache.ContainsKey(lcid))
		{
			if (lcid == 0)
			{
				sPVolatileCache[lcid] = ReduceDuplicates(ThemingProcessor.GetForegroundImageRules(web, this, 0u));
			}
			else
			{
				IList<ImageRules> imageRules = GetImageRules(web, 0u);
				IList<ImageRules> foregroundImageRules = ThemingProcessor.GetForegroundImageRules(web, this, lcid);
				List<ImageRules> rulesList = MergeImageRules(imageRules, foregroundImageRules);
				sPVolatileCache[lcid] = ReduceDuplicates(rulesList);
			}
		}
		IList<ImageRules> list = sPVolatileCache[lcid].AsReadOnly();
		List<ImageRules> customForegroundImageRules = ThemingProcessor.GetCustomForegroundImageRules(web, this, lcid);
		if (customForegroundImageRules.Count != 0)
		{
			return MergeImageRules(list, customForegroundImageRules).AsReadOnly();
		}
		return list;
	}

	private List<ImageRules> MergeImageRules(IList<ImageRules> first, IList<ImageRules> second)
	{
		List<ImageRules> list = new List<ImageRules>(first.Count + second.Count);
		list.AddRange(first);
		list.AddRange(second);
		return list;
	}

	private static IDictionary<string, string> GetColorNames(uint lcid)
	{
		if (!s_LocalizedColorNames.ContainsKey(lcid))
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(s_ColorKeys.Length);
			CultureInfo cultureInfo = CultureInfo.GetCultureInfo((int)lcid);
			string[] array = s_ColorKeys;
			foreach (string text in array)
			{
				dictionary.Add(text, ThemeColor.GetLocalizedColorName(text, cultureInfo));
			}
			s_LocalizedColorNames[lcid] = dictionary;
		}
		return s_LocalizedColorNames[lcid];
	}

	internal string ToJson(SPWeb web)
	{
		return ToJson(web, (uint)Thread.CurrentThread.CurrentUICulture.LCID);
	}

	internal string ToJson(SPWeb web, uint lcid)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		StringBuilder stringBuilder = new StringBuilder();
		Dictionary<string, object> dictionary = new Dictionary<string, object>(10);
		dictionary["Version"] = "1";
		dictionary["ThemeCacheToken"] = web.ThemeToken;
		dictionary["IsInverted"] = IsInverted;
		dictionary["IsDefault"] = m_isDefault;
		dictionary["NoImageRecoloring"] = m_isDefault;
		dictionary["BackgroundImageUri"] = BackgroundImageUri;
		dictionary["Palette"] = m_colorPalette;
		dictionary["Fonts"] = m_fontScheme;
		dictionary["ColorNames"] = GetColorNames(lcid);
		dictionary["ForegroundImageRules"] = GetImageRules(web, lcid);
		dictionary["ApplySiteThemeToSuiteNavigation"] = m_applySiteThemeToSuiteNavigation;
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		javaScriptSerializer.MaxJsonLength = 16777216;
		javaScriptSerializer.RegisterConverters(new JavaScriptConverter[4]
		{
			new JavaScriptColorConverter(rgbaOnly: true),
			new JavaScriptRectangleConverter(),
			new RecolorImageAttributeConverter(),
			new ThemeColorConverter()
		});
		javaScriptSerializer.Serialize(dictionary, stringBuilder);
		return stringBuilder.ToString();
	}

	public static SPTheme OpenFromXml(SPFile spthemeXml)
	{
		return OpenFromXml(spthemeXml, readPublishedVersion: false);
	}

	public static SPTheme OpenFromXml(SPFile spthemeXml, bool readPublishedVersion)
	{
		SPTheme sPTheme = null;
		if (spthemeXml != null && spthemeXml.Exists)
		{
			Stream stream = null;
			try
			{
				stream = ((!readPublishedVersion) ? spthemeXml.OpenBinaryStream() : SPFile.GetFileStream(spthemeXml.Web, SPResourcePath.FromDecodedUrlUnsafe(spthemeXml.Url), SPFileLevel.Published, (OpenBinaryFlags)0, null, out var _, out var _));
				XmlDocument xmlDocument = new XmlDocument();
				XmlReader reader = XmlReader.Create(stream);
				xmlDocument.Load(reader);
				XPathNavigator xPathNavigator = xmlDocument.CreateNavigator();
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xPathNavigator.NameTable);
				xmlNamespaceManager.AddNamespace("dml", "http://schemas.microsoft.com/sharepoint/");
				XPathNavigator xPathNavigator2 = xPathNavigator.SelectSingleNode("./dml:theme/@name", xmlNamespaceManager);
				if (xPathNavigator2 == null)
				{
					throw new XmlException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingSPThemeAttribute", "name"));
				}
				string value = xPathNavigator2.Value;
				XPathNavigator xPathNavigator3 = xPathNavigator.SelectSingleNode("./dml:theme/@colorPaletteUrl", xmlNamespaceManager);
				if (xPathNavigator3 == null)
				{
					throw new XmlException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingSPThemeAttribute", "colorPaletteUrl"));
				}
				string value2 = xPathNavigator3.Value;
				value2 = SPUrlUtility.CombineUrl("/" + SPUtility.GetUrlDirectory(spthemeXml.ServerRelativeUrl), value2);
				SPFile file = spthemeXml.Web.GetFile(value2);
				if (file == null || !file.Exists)
				{
					throw new FileNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPColorFileNotFound", spthemeXml.Name), value2);
				}
				XPathNavigator xPathNavigator4 = xPathNavigator.SelectSingleNode("./dml:theme/@applySiteThemeToSuiteNavigation", xmlNamespaceManager);
				bool applySiteThemeToSuiteNavigation = xPathNavigator4 != null && bool.Parse(xPathNavigator4.Value);
				SPFile sPFile = null;
				XPathNavigator xPathNavigator5 = xPathNavigator.SelectSingleNode("./dml:theme/@fontSchemeUrl", xmlNamespaceManager);
				if (xPathNavigator5 != null)
				{
					string value3 = xPathNavigator5.Value;
					value3 = SPUrlUtility.CombineUrl("/" + SPUtility.GetUrlDirectory(spthemeXml.ServerRelativeUrl), value3);
					sPFile = spthemeXml.Web.GetFile(value3);
					if (sPFile == null || !sPFile.Exists)
					{
						throw new FileNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPFontFileNotFound", spthemeXml.Name), value3);
					}
				}
				Uri backgroundImageUri = null;
				XPathNavigator xPathNavigator6 = xPathNavigator.SelectSingleNode("./dml:theme/@backgroundImageUrl", xmlNamespaceManager);
				if (xPathNavigator6 != null)
				{
					string value4 = xPathNavigator6.Value;
					value4 = SPUrlUtility.CombineUrl("/" + SPUtility.GetUrlDirectory(spthemeXml.ServerRelativeUrl), value4);
					try
					{
						backgroundImageUri = new Uri(value4, UriKind.Relative);
					}
					catch (UriFormatException ex)
					{
						ULS.SendExceptionTag(1669333u, ULSCat.msoulscat_WSS_General, ex, "Invalid background image URI '{0}' in sptheme file '{1}'", value4, spthemeXml.ServerRelativeUrl);
						throw new SPException(ex.Message, ex);
					}
				}
				sPTheme = Open(value, file, sPFile, backgroundImageUri);
				sPTheme.ApplySiteThemeToSuiteNavigation = applySiteThemeToSuiteNavigation;
			}
			catch (XmlException ex2)
			{
				ULS.SendExceptionTag(1669334u, ULSCat.msoulscat_WSS_General, ex2, "Invalid theme XML");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidSPThemeXml"), ex2);
			}
			finally
			{
				stream?.Close();
			}
		}
		return sPTheme;
	}

	public static SPTheme Open(string name, SPFile colorPaletteFile)
	{
		return Open(name, colorPaletteFile, null, null);
	}

	public static SPTheme Open(string name, SPFile colorPaletteFile, SPFile fontSchemeFile)
	{
		return Open(name, colorPaletteFile, fontSchemeFile, null);
	}

	public static SPTheme Open(string name, SPFile colorPaletteFile, SPFile fontSchemeFile, Uri backgroundImageUri)
	{
		SPTheme sPTheme = new SPTheme();
		sPTheme.m_name = name;
		sPTheme.m_colorPalette = SPColor.Open(colorPaletteFile, readPublishedVersion: true);
		if (fontSchemeFile != null)
		{
			sPTheme.m_fontScheme = SPFont.Open(fontSchemeFile, readPublishedVersion: true);
		}
		sPTheme.m_backgroundImageUri = backgroundImageUri;
		if (null != backgroundImageUri)
		{
			string urlLeafExtension = SPUtility.GetUrlLeafExtension(backgroundImageUri.ToString());
			switch (urlLeafExtension.ToUpperInvariant())
			{
			default:
				ULS.SendTraceTag(1669335u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "\"{0}\" is not a valid file extension for use as a background image in a theme", urlLeafExtension);
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidImageExtensionExceptionMessage"));
			case "BMP":
			case "GIF":
			case "JPG":
			case "JPEG":
			case "PNG":
			case "THEMEDBMP":
			case "THEMEDGIF":
			case "THEMEDJPG":
			case "THEMEDPNG":
				break;
			}
		}
		return sPTheme;
	}

	internal static SPTheme Open(string name, SPColor colorPalette, SPFont fontScheme, bool isDefault = false, bool applySiteThemeToSuiteNavigation = false)
	{
		SPTheme sPTheme = new SPTheme();
		sPTheme.m_name = name;
		sPTheme.m_colorPalette = colorPalette;
		sPTheme.m_fontScheme = fontScheme;
		sPTheme.m_isDefault = isDefault;
		sPTheme.m_applySiteThemeToSuiteNavigation = applySiteThemeToSuiteNavigation;
		return sPTheme;
	}

	internal ThemeColor GetThemeColorByName(string colorName)
	{
		if (!m_colorPalette.Colors.ContainsKey(colorName))
		{
			return null;
		}
		return m_colorPalette.Colors[colorName];
	}

	public Color GetThemeShadeByName(string colorName)
	{
		Color? themeShadeByNameOrNull = GetThemeShadeByNameOrNull(colorName, fixContrast: true);
		if (themeShadeByNameOrNull.HasValue)
		{
			return themeShadeByNameOrNull.Value;
		}
		throw new KeyNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidThemeColorName"));
	}

	public Color? GetThemeShadeByNameOrNull(string colorName)
	{
		return GetThemeShadeByNameOrNull(colorName, fixContrast: true);
	}

	public Color? GetThemeShadeByNameOrNull(string colorName, bool fixContrast)
	{
		return m_colorPalette.GetColorShadeByName(colorName, fixContrast);
	}

	public ThemeFont GetThemeFontByName(string fontName)
	{
		if (m_fontScheme == null)
		{
			return null;
		}
		return m_fontScheme.GetFont(fontName);
	}

	public void ApplyTo(SPWeb web, bool shareGenerated)
	{
		ApplyToInternal(web, shareGenerated, setWebTheme: true);
	}

	internal string ApplyToInternal(SPWeb web, bool shareGenerated, bool setWebTheme, string newThemedCssFolderName = null)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (web.Site.CompatibilityLevel < 15)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "FeatureUnsupportedInCurrentCompatibilityLevel"));
		}
		string newThemedCssFolderUrl = null;
		string oldThemedCssFolderUrl = null;
		ThemingSecurity.ElevatePrivileges(web, delegate(SPWeb elevatedWeb, SPSite elevatedSite)
		{
			oldThemedCssFolderUrl = elevatedWeb.ThemedCssFolderUrl;
			newThemedCssFolderUrl = ThmxTheme.GetThemedStylesFolderUrl(shareGenerated, elevatedWeb, UniqueIdentifier);
			if (!string.IsNullOrEmpty(newThemedCssFolderName))
			{
				newThemedCssFolderUrl = '/' + SPUtility.GetUrlDirectory(newThemedCssFolderUrl) + '/' + newThemedCssFolderName;
			}
			GenerateThemedStyles(shareGenerated, elevatedWeb, newThemedCssFolderUrl, alreadyElevated: true);
			if (setWebTheme)
			{
				if (!SPKillSwitch.IsActivated(IndexWebSPThemePrimaryKillSwitch, "02/28/2018", "IndexWebSPThemePrimaryKillSwitch"))
				{
					ThemeColor themeColorByName = GetThemeColorByName("themePrimary");
					string text;
					if (themeColorByName != null)
					{
						_ = themeColorByName.DefaultColor;
						text = ThemingColors.GetColorString(themeColorByName.DefaultColor, crunch: false);
					}
					else
					{
						text = string.Empty;
					}
					string value = text;
					elevatedWeb.AllProperties["ThemePrimary"] = value;
					if (!elevatedWeb.IndexedPropertyKeys.Contains("ThemePrimary"))
					{
						elevatedWeb.IndexedPropertyKeys.Add("ThemePrimary");
					}
				}
				ApplyGeneratedTheme(elevatedWeb, newThemedCssFolderUrl, oldThemedCssFolderUrl, alreadyElevated: true);
			}
		});
		return newThemedCssFolderUrl;
	}

	private void GenerateThemedStyles(bool shareGenerated, SPWeb web, string themedStylesFolder, bool alreadyElevated)
	{
		if (!alreadyElevated)
		{
			ThemingSecurity.ElevatePrivileges(web, delegate(SPWeb elevatedWeb, SPSite elevatedSite)
			{
				GenerateThemedStyles(shareGenerated, elevatedWeb, themedStylesFolder, alreadyElevated: true);
			});
		}
		SPFolder themedStylesFolder2 = ThmxTheme.GetThemedStylesFolder(shareGenerated, web, UniqueIdentifier, themedStylesFolder);
		if (ThemingUtils.UseClientSideThemingWithoutProcessingFiles(web))
		{
			SaveBackgroundImage(themedStylesFolder2);
		}
		else
		{
			ThemingProcessor themingProcessor = new ThemingProcessor(this, web, themedStylesFolder2);
			themingProcessor.Process(shareGenerated);
		}
		SaveCopy(themedStylesFolder2);
	}

	public static bool EnsureThemedStylesForLocales(SPWeb web, HashSet<int> languages)
	{
		ULS.SendTraceTag(2110150u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Ensuring themed styles for the following locales: {0}", string.Join(", ", languages));
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (web.ThemedCssFolderUrl == null)
		{
			return false;
		}
		if (languages == null || languages.Count == 0)
		{
			throw new ArgumentNullException("languages");
		}
		foreach (int language in languages)
		{
			try
			{
				new CultureInfo(language);
			}
			catch (ArgumentOutOfRangeException)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidLocaleException", language.ToString(CultureInfo.InvariantCulture)));
			}
			catch (CultureNotFoundException)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidLocaleException", language.ToString(CultureInfo.InvariantCulture)));
			}
		}
		bool ret = false;
		ThemingSecurity.ElevatePrivileges(web, delegate(SPWeb elevatedWeb, SPSite elevatedSite)
		{
			SPTheme sPTheme = OpenAppliedTheme(elevatedWeb, elevatedSite, alreadyElevated: true);
			if (sPTheme == null)
			{
				ret = false;
			}
			else
			{
				string themedCssFolderUrl = elevatedWeb.ThemedCssFolderUrl;
				SPFolder sPFolder = ((!ThmxTheme.IsThemeShared(elevatedWeb)) ? elevatedWeb.GetFolder(themedCssFolderUrl) : elevatedSite.RootWeb.GetFolder(themedCssFolderUrl));
				if (sPFolder == null)
				{
					ret = false;
				}
				else
				{
					TrimAlreadyGeneratedLanguages(sPFolder, languages);
					ThemingProcessor themingProcessor = new ThemingProcessor(sPTheme, elevatedWeb, sPFolder);
					themingProcessor.Process(languages);
					ret = true;
				}
			}
		});
		return ret;
	}

	private static void TrimAlreadyGeneratedLanguages(SPFolder outputFolder, HashSet<int> languages)
	{
		if (outputFolder == null)
		{
			throw new ArgumentNullException("outputFolder");
		}
		if (languages == null)
		{
			throw new ArgumentNullException("languages");
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int language in languages)
		{
			SPFile fileByUrlNoThrow = outputFolder.Files.GetFileByUrlNoThrow(SPUrlUtility.CombineUrl(outputFolder.ServerRelativeUrl, language + ".themedlcid"));
			if (fileByUrlNoThrow != null && fileByUrlNoThrow.Exists)
			{
				ULS.SendTraceTag(2110152u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Removing {0} from list of languages to generate themed styles for since themed files already exist for this language.", language);
				hashSet.Add(language);
			}
		}
		foreach (int item in hashSet)
		{
			languages.Remove(item);
		}
	}

	private void SaveCopy(SPFolder folder)
	{
		if (folder == null)
		{
			throw new ArgumentNullException("folder");
		}
		if (!folder.Exists)
		{
			throw new FileNotFoundException();
		}
		using MemoryStream memoryStream = new MemoryStream();
		XmlWriter xmlWriter = null;
		try
		{
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.Indent = true;
			xmlWriterSettings.NewLineOnAttributes = true;
			xmlWriter = XmlWriter.Create(memoryStream, xmlWriterSettings);
			xmlWriter.WriteStartElement("s", "theme", "http://schemas.microsoft.com/sharepoint/");
			xmlWriter.WriteAttributeString("xmlns", "s", null, "http://schemas.microsoft.com/sharepoint/");
			xmlWriter.WriteAttributeString("name", Name);
			m_colorPalette.SaveCopy(folder);
			xmlWriter.WriteAttributeString("colorPaletteUrl", "theme.spcolor");
			xmlWriter.WriteAttributeString("applySiteThemeToSuiteNavigation", (!m_applySiteThemeToSuiteNavigation) ? "False" : m_applySiteThemeToSuiteNavigation.ToString());
			if (m_fontScheme != null)
			{
				m_fontScheme.SaveCopy(folder);
				xmlWriter.WriteAttributeString("fontSchemeUrl", "theme.spfont");
			}
			if (null != m_backgroundImageUri && m_backgroundImageProcessed && m_backgroundImageOutputFileName != null)
			{
				xmlWriter.WriteAttributeString("backgroundImageUrl", m_backgroundImageOutputFileName.Replace("?ctag", string.Empty));
			}
			xmlWriter.WriteEndElement();
			xmlWriter.Flush();
		}
		finally
		{
			xmlWriter?.Close();
		}
		folder.Files.Add("theme.sptheme", memoryStream, overwrite: true);
	}

	internal static void ApplyGeneratedTheme(SPWeb web, string newThemedCssFolderUrl, string oldThemedCssFolderUrl)
	{
		ThemingSecurity.ElevatePrivileges(web, delegate(SPWeb elevatedWeb, SPSite elevatedSite)
		{
			ApplyGeneratedTheme(elevatedWeb, newThemedCssFolderUrl, oldThemedCssFolderUrl, alreadyElevated: true);
		});
	}

	private static void ApplyGeneratedTheme(SPWeb web, string newThemedCssFolderUrl, string oldThemedCssFolderUrl, bool alreadyElevated)
	{
		if (!alreadyElevated)
		{
			ApplyGeneratedTheme(web, newThemedCssFolderUrl, oldThemedCssFolderUrl);
		}
		web.ThemedCssFolderUrl = newThemedCssFolderUrl;
		OnPostApplyTheme(web, newThemedCssFolderUrl, oldThemedCssFolderUrl);
	}

	public static void OnPostApplyTheme(SPWeb web, string newThemedCssFolderUrl, string oldThemedCssFolderUrl)
	{
		if (!SPKillSwitch.IsActivated(IndexWebSPThemePrimaryKillSwitch, "02/28/2018", "IndexWebSPThemePrimaryKillSwitch"))
		{
			web.ClientTag++;
			web.Update();
			web.ClearMasterCssUrlCache();
		}
		else
		{
			web.ClearMasterCssUrlCache();
			web.ClientTag++;
			web.Update();
		}
		if (!string.Equals(oldThemedCssFolderUrl, newThemedCssFolderUrl, StringComparison.OrdinalIgnoreCase) && !ThmxTheme.IsThemeShared(web))
		{
			ThmxTheme.DeleteThemeFiles(web, oldThemedCssFolderUrl);
		}
		web.ClearMasterCssCaches();
	}

	public static void EnforceThemedStylesForWeb(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (web.ThemedCssFolderUrl != null)
		{
			bool isShared = ThmxTheme.IsThemeShared(web);
			ThemingSecurity.ElevatePrivileges(web, delegate(SPWeb elevatedWeb, SPSite elevatedSite)
			{
				SPTheme sPTheme = OpenAppliedTheme(elevatedWeb, elevatedSite, alreadyElevated: true);
				sPTheme.ApplyTo(elevatedWeb, isShared);
			});
		}
	}

	public static SPTheme OpenAppliedTheme(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		SPTheme sPTheme = null;
		try
		{
			return OpenAppliedTheme(web, web.Site, alreadyElevated: false);
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(2110153u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPTheme.OpenAppliedTheme failed because one or more files referenced by the SPTheme XML could not be found. Details: {0}", ex.Message);
			return null;
		}
		catch (SPException ex2)
		{
			ULS.SendTraceTag(2110154u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPTheme.OpenAppliedTheme failed due to an error when opening the SPTheme file. Details: {0}", ex2.Message);
			return null;
		}
	}

	internal static SPTheme OpenAppliedTheme(SPWeb web, SPSite site, bool alreadyElevated)
	{
		return OpenThemeFromFolder(web, site, alreadyElevated);
	}

	private static SPTheme OpenThemeFromFolder(SPWeb web, SPSite site, bool alreadyElevated, string cssFolderUrl = null)
	{
		if (!alreadyElevated)
		{
			SPTheme ret = null;
			ThemingSecurity.ElevatePrivileges(web, delegate(SPWeb elevatedWeb, SPSite elevatedSite)
			{
				ret = OpenThemeFromFolder(elevatedWeb, elevatedSite, alreadyElevated: true, cssFolderUrl);
			});
			return ret;
		}
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (string.IsNullOrEmpty(cssFolderUrl))
		{
			cssFolderUrl = web.ThemedCssFolderUrl;
		}
		if (cssFolderUrl == null)
		{
			return null;
		}
		bool flag = ThmxTheme.IsThemeShared(web, cssFolderUrl);
		SPTheme sPTheme = null;
		string strUrl = SPUrlUtility.CombineUrl(cssFolderUrl, "theme.sptheme");
		SPFile sPFile = null;
		sPFile = ((!flag) ? web.GetFile(strUrl) : site.RootWeb.GetFile(strUrl));
		if (sPFile == null || !sPFile.Exists)
		{
			return null;
		}
		return OpenFromXml(sPFile);
	}

	internal static SPTheme OpenRequestTheme(SPWeb web, bool alreadyElevated)
	{
		SPTheme result = null;
		try
		{
			string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ThemeOverride");
			result = OpenThemeFromFolder(web, web.Site, alreadyElevated, value);
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(5809224u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPTheme.OpenRequestTheme failed because one or more files referenced by the SPTheme XML could not be found. Details: {0}", ex.Message);
		}
		catch (SPException ex2)
		{
			ULS.SendTraceTag(5809225u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPTheme.OpenRequestTheme failed due to an error when opening the SPTheme file. Details: {0}", ex2.Message);
		}
		return result;
	}

	internal void SaveBackgroundImage(SPFolder outputFolder)
	{
		if (outputFolder == null || m_backgroundImageUri == null)
		{
			return;
		}
		Stream stream = null;
		MemoryStream memoryStream = null;
		try
		{
			string text = m_backgroundImageUri.ToString();
			stream = ThemingUtils.OpenImage(text, outputFolder, ThemingFileType.BackgroundImage);
			if (stream == null)
			{
				return;
			}
			bool flag = false;
			if (stream.Length > 153600)
			{
				using (Image image = Image.FromStream(stream))
				{
					if (ImageFormat.Bmp.Guid == image.RawFormat.Guid || ImageFormat.Jpeg.Guid == image.RawFormat.Guid)
					{
						memoryStream = new MemoryStream();
						ImageInfo.ResizeCompressAndSaveImage(image, memoryStream, ImageFormat.Jpeg, 80, 50, 1024);
						flag = true;
					}
				}
				if (flag)
				{
					stream.Close();
					stream = memoryStream;
					memoryStream = null;
				}
			}
			string text2 = (flag ? "jpeg" : SPUtility.GetUrlLeafExtension(text));
			string url = Guid.NewGuid().ToString() + "bkimage." + text2;
			string text3 = SPUrlUtility.CombineUrl(outputFolder.ServerRelativeUrl, ThmxTheme.GetUniqueNameFromUrl(url, null, maintainExtension: true, useFileName: true, true));
			SPFile sPFile = outputFolder.ParentWeb.GetFile(text3);
			if (sPFile != null && sPFile.Exists)
			{
				sPFile.SaveBinary(stream);
			}
			else
			{
				sPFile = outputFolder.Files.Add(text3, stream);
			}
			if (sPFile.DocumentLibrary != null && sPFile.Item.ParentList.ForceCheckout)
			{
				sPFile.CheckIn(string.Empty, SPCheckinType.MajorCheckIn);
			}
			m_backgroundImageOutputFileName = SPHttpUtility.UrlPathEncode(sPFile.Name, allowHashParameter: true, encodeUnicodeCharacters: true) + "?ctag";
			m_backgroundImageProcessed = true;
		}
		catch (SPException ex)
		{
			ULS.SendExceptionTag(1859614u, ULSCat.msoulscat_WSS_General, ex, "Could not save the background image to folder: {0}.", outputFolder.Url);
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(1669336u, ULSCat.msoulscat_WSS_General, ex2, "Could not save the background image to folder: {0}. Unexpected error.", outputFolder.Url);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidImageExceptionMessage"), ex2);
		}
		finally
		{
			stream?.Dispose();
			memoryStream?.Dispose();
		}
	}
}
