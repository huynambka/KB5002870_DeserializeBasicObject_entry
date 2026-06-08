using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Security.Permissions;
using System.Threading;
using System.Web.Hosting;
using System.Web.Script.Serialization;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty, ExcludeInterface = typeof(ISPTheme))]
[SubsetCallableType]
public class ThmxTheme : ISPTheme, IDisposable
{
	internal const string ThemeManagerUri = "/theme/theme/themeManager.xml";

	internal const string ThemeManagerContentType = "application/vnd.openxmlformats-officedocument.themeManager+xml";

	internal const string ThemeContentType = "application/vnd.openxmlformats-officedocument.theme+xml";

	internal const string ThemeRelationshipType = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/theme";

	internal const string SPThemeContentType = "application/vnd.openxmlformats-officedocument.sptheme+xml";

	internal const string DrawingMLNamespace = "http://schemas.openxmlformats.org/drawingml/2006/main";

	internal const string ThemeBorderWidthXPath = "/dml:borderScheme/dml:borderWidth";

	internal const string ThemeBorderRadiusXPath = "/dml:borderScheme/dml:borderRadius";

	internal const string ThemeElementsXPath = "./dml:theme/dml:themeElements";

	internal const string DarkColor1LocalName = "dk1";

	internal const string DarkColor2LocalName = "dk2";

	internal const string LightColor1LocalName = "lt1";

	internal const string LightColor2LocalName = "lt2";

	internal const string AccentColor1LocalName = "accent1";

	internal const string AccentColor2LocalName = "accent2";

	internal const string AccentColor3LocalName = "accent3";

	internal const string AccentColor4LocalName = "accent4";

	internal const string AccentColor5LocalName = "accent5";

	internal const string AccentColor6LocalName = "accent6";

	internal const string HyperlinkColorLocalName = "hlink";

	internal const string FollowedHyperlinkColorLocalName = "folHlink";

	private const int MaxImageSize = 1048576;

	private const string NameXPath = "./dml:theme/@name";

	internal const string ThemeUrlKey = "SourceThemeUrl";

	private const string ThemeGalleryUrl = "~sitecollection/_catalogs/theme";

	internal const string LayoutsImagesPath = "template\\images";

	private const string ThemedStylesRootFolderName = "Themed";

	internal const string WebThemedStylesUrl = "_themes";

	private const string ThmxCopyFile = "theme.thmx";

	private const string ThmxTempFile = "temp-{0}.spthmx";

	private const string DatabaseLocation = "Style Library/";

	private Package m_thmxPackage;

	private PackagePart m_themePart;

	private XmlDocument m_themeDocument;

	private XPathNavigator m_navigator;

	private XmlNamespaceManager m_namespaces;

	private Dictionary<string, ThemeColor> m_colors;

	private ThemeFont m_majorFont;

	private ThemeFont m_minorFont;

	private SPFile m_themeFile;

	private Stream m_themeFileStream;

	private bool? m_IsInverted = null;

	private static readonly Guid s_supportPoundPercent = new Guid("40830F58-1888-4A7F-87E2-318D758CAA19");

	[ScriptIgnore]
	public SPFile File => m_themeFile;

	public string ServerRelativeUrl
	{
		get
		{
			if (m_themeFile != null)
			{
				return m_themeFile.ServerRelativeUrl;
			}
			return null;
		}
	}

	internal string Url
	{
		get
		{
			if (m_themeFile == null)
			{
				return null;
			}
			string serverRelativeUrl = m_themeFile.Web.Site.RootWeb.ServerRelativeUrl;
			if (!m_themeFile.ServerRelativeUrl.StartsWith(serverRelativeUrl, StringComparison.OrdinalIgnoreCase))
			{
				return m_themeFile.Url;
			}
			string text = m_themeFile.ServerRelativeUrl.Substring(serverRelativeUrl.Length);
			if (text.StartsWith("/", StringComparison.Ordinal))
			{
				text = text.Substring(1);
			}
			return text;
		}
	}

	[ScriptIgnore]
	public ThemeType ThemeType
	{
		get
		{
			if (m_themeFile != null && m_themeFile.ServerRelativeUrl.StartsWith(GetThemeGalleryUrl(m_themeFile.Web.Site), StringComparison.OrdinalIgnoreCase))
			{
				return ThemeType.GalleryTheme;
			}
			if (m_themeFile != null)
			{
				return ThemeType.UnmanagedTheme;
			}
			if (m_themePart != null)
			{
				return ThemeType.DetachedTheme;
			}
			return ThemeType.InvalidTheme;
		}
	}

	public string Name
	{
		get
		{
			return m_navigator.SelectSingleNode("./dml:theme/@name", m_namespaces).Value;
		}
		set
		{
			m_navigator.SelectSingleNode("./dml:theme/@name", m_namespaces).SetValue(value);
		}
	}

	public bool IsInverted
	{
		get
		{
			if (!m_IsInverted.HasValue)
			{
				if (LightColor1.IsDarkerThan(DarkColor1) && LightColor2.IsDarkerThan(DarkColor2))
				{
					m_IsInverted = true;
				}
				else
				{
					m_IsInverted = false;
				}
			}
			return m_IsInverted ?? false;
		}
	}

	public ThemeColor DarkColor1 => m_colors["dk1"];

	public ThemeColor DarkColor2 => m_colors["dk2"];

	public ThemeColor LightColor1 => m_colors["lt1"];

	public ThemeColor LightColor2 => m_colors["lt2"];

	public ThemeColor AccentColor1 => m_colors["accent1"];

	public ThemeColor AccentColor2 => m_colors["accent2"];

	public ThemeColor AccentColor3 => m_colors["accent3"];

	public ThemeColor AccentColor4 => m_colors["accent4"];

	public ThemeColor AccentColor5 => m_colors["accent5"];

	public ThemeColor AccentColor6 => m_colors["accent6"];

	public ThemeColor HyperlinkColor => m_colors["hlink"];

	public ThemeColor FollowedHyperlinkColor => m_colors["folHlink"];

	public ThemeFont MajorFont => m_majorFont;

	public ThemeFont MinorFont => m_minorFont;

	public string AccessibleDescription => string.Format(CultureInfo.InvariantCulture, SPResource.GetString("AccessibleThemeDescription"), ThemeColor.GetScreenNameForColor(DarkColor1.DefaultColor), ThemeColor.GetScreenNameForColor(LightColor1.DefaultColor), ThemeColor.GetScreenNameForColor(DarkColor2.DefaultColor), ThemeColor.GetScreenNameForColor(LightColor2.DefaultColor), ThemeColor.GetScreenNameForColor(AccentColor1.DefaultColor), ThemeColor.GetScreenNameForColor(AccentColor2.DefaultColor), ThemeColor.GetScreenNameForColor(AccentColor3.DefaultColor), ThemeColor.GetScreenNameForColor(AccentColor4.DefaultColor), ThemeColor.GetScreenNameForColor(AccentColor5.DefaultColor), ThemeColor.GetScreenNameForColor(AccentColor6.DefaultColor), ThemeColor.GetScreenNameForColor(HyperlinkColor.DefaultColor));

	private static bool UsePath => SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_supportPoundPercent, "11/30/2016", "Support PoundPercent for Theming");

	internal static string LayoutsLocalizedImagesPath => "template\\layouts\\" + Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture) + "\\images";

	public Uri BackgroundImageUri => null;

	private ThmxTheme()
	{
	}

	public Color GetThemeShadeByName(string themeColorName)
	{
		return GetThemeShadeByName(themeColorName, fixContrast: true);
	}

	public Color GetThemeShadeByName(string themeColorName, bool fixContrast)
	{
		Color? themeShadeByNameOrNull = GetThemeShadeByNameOrNull(themeColorName, fixContrast);
		if (themeShadeByNameOrNull.HasValue)
		{
			return themeShadeByNameOrNull.Value;
		}
		throw new KeyNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidThemeColorName"));
	}

	public Color? GetThemeShadeByNameOrNull(string themeColorName, bool fixContrast)
	{
		string[] array = themeColorName.Split('-');
		string text = null;
		int num = 0;
		text = array[0] switch
		{
			"Dark1" => "dk1", 
			"Dark2" => "dk2", 
			"Light1" => "lt1", 
			"Light2" => "lt2", 
			"Accent1" => "accent1", 
			"Accent2" => "accent2", 
			"Accent3" => "accent3", 
			"Accent4" => "accent4", 
			"Accent5" => "accent5", 
			"Accent6" => "accent6", 
			"Hyperlink" => "hlink", 
			"FollowedHyperlink" => "folHlink", 
			_ => array[0], 
		};
		if (array.Length > 1)
		{
			num = ThemingColors.GetShadeIndexFromShadeName(array[1]);
		}
		if (!m_colors.ContainsKey(text))
		{
			return null;
		}
		ThemeColor themeColor = m_colors[text];
		if (fixContrast && IsInverted && num != 0)
		{
			return themeColor.Shades[themeColor.Shades.Count - num];
		}
		return themeColor.Shades[num];
	}

	public ThemeFont GetThemeFontByName(string themeFontName)
	{
		if (themeFontName == "MajorFont")
		{
			return MajorFont;
		}
		if (themeFontName == "MinorFont")
		{
			return MinorFont;
		}
		return null;
	}

	public static ThmxTheme Open(SPSite site, string url)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		using SPWeb sPWeb = site.OpenWeb(url, requireExactUrl: false);
		SPFile file = sPWeb.GetFile(url);
		return Open(file);
	}

	public static ThmxTheme Open(SPSite site, SPResourcePath path)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		using SPWeb sPWeb = site.OpenWeb(path, requireExactUrl: false);
		SPFile file = sPWeb.GetFile(path);
		return Open(file);
	}

	public static ThmxTheme Open(SPFile themeFile)
	{
		return Open(themeFile, readPublishedVersion: false, FileMode.Open, FileAccess.ReadWrite);
	}

	public static ThmxTheme Open(SPFile themeFile, bool readPublishedVersion, FileMode mode, FileAccess access)
	{
		ThmxTheme thmxTheme = null;
		if (themeFile != null && themeFile.Exists)
		{
			Stream stream = null;
			if (readPublishedVersion)
			{
				if (themeFile.Level == SPFileLevel.Published && themeFile.Versions.Count == 0)
				{
					stream = themeFile.OpenBinaryStream();
				}
				else
				{
					foreach (SPFileVersion version in themeFile.Versions)
					{
						if (version.IsCurrentVersion && version.Level == SPFileLevel.Published)
						{
							stream = new MemoryStream(version.OpenBinary());
						}
					}
				}
			}
			else
			{
				stream = themeFile.OpenBinaryStream();
			}
			thmxTheme = Open(stream, mode, access);
			thmxTheme.m_themeFile = themeFile;
			thmxTheme.m_themeFileStream = stream;
		}
		return thmxTheme;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public static ThmxTheme Open(Stream stream)
	{
		return Open(stream, FileMode.Open, FileAccess.Read);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
	public static ThmxTheme Open(Stream stream, FileMode mode, FileAccess access)
	{
		try
		{
			return Open(Package.Open(stream, mode, access));
		}
		catch (Exception innerEx)
		{
			throw new SPException("Invalid theme stream", innerEx);
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public static ThmxTheme Open(Package thmxPackage)
	{
		if (thmxPackage == null)
		{
			throw new ArgumentNullException("thmxPackage");
		}
		ThmxTheme thmxTheme = new ThmxTheme();
		thmxTheme.Initialize(thmxPackage);
		return thmxTheme;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	private void Initialize(Package thmxPackage)
	{
		m_thmxPackage = thmxPackage;
		PackagePart part = thmxPackage.GetPart(new Uri("/theme/theme/themeManager.xml", UriKind.Relative));
		if (string.Compare(part.ContentType, "application/vnd.openxmlformats-officedocument.themeManager+xml", StringComparison.Ordinal) == 0)
		{
			PackageRelationshipCollection relationshipsByType = part.GetRelationshipsByType("http://schemas.openxmlformats.org/officeDocument/2006/relationships/theme");
			using IEnumerator<PackageRelationship> enumerator = relationshipsByType.GetEnumerator();
			if (enumerator.MoveNext())
			{
				PackageRelationship current = enumerator.Current;
				if (current.TargetMode != TargetMode.Internal)
				{
					throw new SPException(SPResource.GetString("ThemePackageExternalExceptionMessage"));
				}
				m_themePart = thmxPackage.GetPart(PackUriHelper.ResolvePartUri(current.SourceUri, current.TargetUri));
			}
		}
		if (m_themePart == null)
		{
			return;
		}
		try
		{
			m_themeDocument = new XmlDocument();
			using Stream input = m_themePart.GetStream();
			XmlReader reader = XmlReader.Create(input);
			m_themeDocument.Load(reader);
			m_navigator = m_themeDocument.CreateNavigator();
			m_namespaces = new XmlNamespaceManager(m_navigator.NameTable);
			m_namespaces.AddNamespace("dml", "http://schemas.openxmlformats.org/drawingml/2006/main");
			XPathNodeIterator xPathNodeIterator = m_navigator.Select("./dml:theme/dml:themeElements/dml:clrScheme/*", m_namespaces);
			m_colors = new Dictionary<string, ThemeColor>();
			foreach (XPathNavigator item in xPathNodeIterator)
			{
				m_colors.Add(item.LocalName, new ThemeColor(item, m_namespaces));
			}
			XPathNavigator xpnav = m_navigator.SelectSingleNode("./dml:theme/dml:themeElements/dml:fontScheme/dml:majorFont", m_namespaces);
			m_majorFont = new ThemeFont(xpnav, m_namespaces);
			XPathNavigator xpnav2 = m_navigator.SelectSingleNode("./dml:theme/dml:themeElements/dml:fontScheme/dml:minorFont", m_namespaces);
			m_minorFont = new ThemeFont(xpnav2, m_namespaces);
		}
		catch (XmlException innerEx)
		{
			throw new SPException("Invalid theme XML", innerEx);
		}
	}

	public void Save()
	{
		if (ThemeType == ThemeType.InvalidTheme)
		{
			throw new InvalidOperationException(SPResource.GetString("InvalidThemeExceptionMessage"));
		}
		using (Stream outStream = m_themePart.GetStream(FileMode.Create, FileAccess.Write))
		{
			m_themeDocument.Save(outStream);
		}
		if (ThemeType != ThemeType.DetachedTheme)
		{
			m_thmxPackage.Flush();
			m_themeFile.SaveBinary(m_themeFileStream);
		}
	}

	private void SaveCopy(SPFolder folder)
	{
		SPFile file = folder.ParentWeb.Site.RootWeb.GetFile(m_themeFile.ServerRelativePath);
		using Stream file2 = file.OpenBinaryStream();
		folder.Files.Add("theme.thmx", file2, overwrite: true);
	}

	public void Close()
	{
		if (m_thmxPackage != null)
		{
			try
			{
				m_thmxPackage.Close();
			}
			catch (NullReferenceException)
			{
			}
			catch (ObjectDisposedException)
			{
			}
			m_thmxPackage = null;
			m_themeFileStream = null;
		}
	}

	internal static void DeleteThemeFiles(SPWeb web, string cssFolderUrl)
	{
		if (web == null || cssFolderUrl == null)
		{
			return;
		}
		SPFolder sPFolder = ((!IsThemeShared(web, cssFolderUrl)) ? web.GetFolder(cssFolderUrl) : web.Site.RootWeb.GetFolder(cssFolderUrl));
		if (sPFolder == null || !sPFolder.Exists)
		{
			return;
		}
		try
		{
			sPFolder.Delete();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2159296u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "An exception was encountered while deleting old themed files. Message: \"{0}\", Stack trace: \"{1}\"", ex.Message, ex.StackTrace);
		}
	}

	public void ApplyTo(SPWeb web, bool shareGenerated)
	{
		ApplyToInternal(web, shareGenerated, setWebTheme: true);
	}

	internal string ApplyToInternal(SPWeb web, bool shareGenerated, bool setWebTheme)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (web.Site.CompatibilityLevel >= 15)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "FeatureUnsupportedInCurrentCompatibilityLevel"));
		}
		if (ThemeType == ThemeType.InvalidTheme)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidThemeExceptionMessage"));
		}
		if (ThemeType == ThemeType.DetachedTheme)
		{
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "DetachedThemeExceptionMessage"));
		}
		string newThemedCssFolderUrl = null;
		string oldThemedCssFolderUrl = null;
		ThemingSecurity.ElevatePrivileges(web, delegate(SPWeb elevatedWeb, SPSite elevatedSite)
		{
			oldThemedCssFolderUrl = elevatedWeb.ThemedCssFolderUrl;
			newThemedCssFolderUrl = GetThemedStylesFolderUrl(shareGenerated, elevatedWeb, Url);
			GenerateThemedStyles(shareGenerated, elevatedWeb, newThemedCssFolderUrl);
			if (setWebTheme)
			{
				ApplyGeneratedTheme(elevatedWeb, newThemedCssFolderUrl, oldThemedCssFolderUrl, alreadyElevated: true);
			}
		});
		return newThemedCssFolderUrl;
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
		web.ClearMasterCssUrlCache();
		web.ClientTag++;
		web.Update();
		if (!string.Equals(oldThemedCssFolderUrl, newThemedCssFolderUrl, StringComparison.OrdinalIgnoreCase) && !IsThemeShared(web))
		{
			DeleteThemeFiles(web, oldThemedCssFolderUrl);
		}
		web.ClearMasterCssCaches();
	}

	public static void EnforceThemedStylesForWeb(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (web.ThemedCssFolderUrl == null)
		{
			return;
		}
		bool isShared = IsThemeShared(web);
		ThemingSecurity.ElevatePrivileges(web, delegate(SPWeb elevatedWeb, SPSite elevatedSite)
		{
			string text = SPUrlUtility.CombineUrl(elevatedWeb.ThemedCssFolderUrl, "theme.thmx");
			SPFile sPFile = ((!UsePath) ? elevatedWeb.Site.RootWeb.GetFile(text) : elevatedWeb.Site.RootWeb.GetFile(SPResourcePath.FromDecodedUrl(text)));
			if (sPFile.Exists)
			{
				ThmxTheme thmxTheme = Open(sPFile);
				thmxTheme.ApplyTo(elevatedWeb, isShared);
			}
		});
	}

	public void GenerateThemedStyles(bool shareGenerated, SPWeb web)
	{
		if (web != null)
		{
			ThemingSecurity.ElevatePrivileges(web, delegate
			{
				GenerateThemedStyles(shareGenerated, web, null);
			});
		}
	}

	public void GenerateThemedStyles(bool shareGenerated, SPWeb web, string themedStylesFolder)
	{
		if (web != null)
		{
			ThemingSecurity.ElevatePrivileges(web, delegate
			{
				SPFolder themedStylesFolder2 = GetThemedStylesFolder(shareGenerated, web, ServerRelativeUrl, themedStylesFolder);
				ThemingProcessor themingProcessor = new ThemingProcessor(this, web, themedStylesFolder2);
				themingProcessor.Process(shareGenerated);
				SaveCopy(themedStylesFolder2);
			});
		}
	}

	private void CheckThemeType()
	{
		if (ThemeType == ThemeType.InvalidTheme)
		{
			throw new InvalidOperationException(SPResource.GetString("InvalidThemeExceptionMessage"));
		}
		if (ThemeType == ThemeType.DetachedTheme)
		{
			throw new InvalidOperationException(SPResource.GetString("DetachedThemeExceptionMessage"));
		}
	}

	public void ApplyTo(string cssUrl)
	{
		CheckThemeType();
		ApplyTo(SPResourcePath.FromNonCanonicalUrl(cssUrl));
	}

	public void ApplyTo(SPResourcePath cssPath)
	{
		CheckThemeType();
		string cssUrl = cssPath.DecodedUrl;
		ThemingSecurity.ElevatePrivileges(m_themeFile.Web, delegate(SPWeb elevatedWebIn, SPSite elevatedSite)
		{
			SPWeb sPWeb = elevatedSite.OpenWeb(cssPath, requireExactUrl: false);
			string themedStylesFolderUrl = GetThemedStylesFolderUrl(shareGenerated: true, sPWeb, Url);
			SPFolder themedStylesFolder = GetThemedStylesFolder(shareGenerated: true, sPWeb, ServerRelativeUrl, themedStylesFolderUrl);
			ThemingProcessor themingProcessor = new ThemingProcessor(this, sPWeb, themedStylesFolder);
			Stream stream = null;
			try
			{
				if (cssUrl.StartsWith("/_layouts/", StringComparison.OrdinalIgnoreCase))
				{
					string path = HostingEnvironment.MapPath(cssUrl);
					if (!System.IO.File.Exists(path))
					{
						throw new ArgumentException(SPResource.GetString("NoCssExceptionMessage", cssUrl), "cssUrl");
					}
					stream = System.IO.File.Open(path, FileMode.Open);
				}
				else
				{
					SPFile file = sPWeb.GetFile(cssPath);
					if (!file.Exists)
					{
						throw new ArgumentException(SPResource.GetString("NoCssExceptionMessage", cssUrl), "cssUrl");
					}
					stream = file.OpenBinaryStream();
				}
				if (stream != null)
				{
					themingProcessor.Process(stream, cssUrl);
				}
			}
			catch (Exception innerEx)
			{
				throw new SPException("Error parsing CSS file: " + cssUrl, innerEx);
			}
			finally
			{
				stream?.Close();
			}
		});
		ULS.SendTraceTag(845363304u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Successfully applied theme: {0} to stylesheet: {1}", ServerRelativeUrl, cssUrl);
	}

	internal unsafe static void RecolorImageDuotone(Bitmap image, ref Bitmap outputImage, ThemingAnnotations.RecolorImageAttribute ria, ISPTheme theme)
	{
		Rectangle includeRectangle = ria.includeRectangle;
		Rectangle excludeRectangle = ria.excludeRectangle;
		Color darkColorFromTheme = GetDarkColorFromTheme(ria, theme);
		Color lightColorFromTheme = GetLightColorFromTheme(ria, theme);
		int num = darkColorFromTheme.R << 16;
		int num2 = darkColorFromTheme.G << 16;
		int num3 = darkColorFromTheme.B << 16;
		int num4 = lightColorFromTheme.R - darkColorFromTheme.R << 8;
		int num5 = lightColorFromTheme.G - darkColorFromTheme.G << 8;
		int num6 = lightColorFromTheme.B - darkColorFromTheme.B << 8;
		int height = image.Height;
		int width = image.Width;
		Bitmap bitmap = ((outputImage == null) ? new Bitmap(width, height, PixelFormat.Format32bppArgb) : outputImage);
		BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
		try
		{
			byte* ptr = (byte*)bitmapData.Scan0.ToPointer();
			if (bitmapData.Stride < 0)
			{
				ptr += (nint)bitmapData.Stride * (nint)(height - 1);
			}
			for (int i = 0; i < height; i++)
			{
				byte* ptr2 = ptr;
				for (int j = 0; j < width; j++)
				{
					if ((includeRectangle == Rectangle.Empty || includeRectangle.Contains(j, i)) && (excludeRectangle == Rectangle.Empty || !excludeRectangle.Contains(j, i)))
					{
						int luminance = HslColor.GetLuminance(image.GetPixel(j, i));
						*(int*)ptr2 = Color.FromArgb(num + num4 * luminance >> 16, num2 + num5 * luminance >> 16, num3 + num6 * luminance >> 16).ToArgb();
					}
					else if (outputImage == null)
					{
						*(int*)ptr2 = image.GetPixel(j, i).ToArgb();
					}
					ptr2 += 4;
				}
				ptr += Math.Abs(bitmapData.Stride);
			}
		}
		finally
		{
			bitmap.UnlockBits(bitmapData);
			if (outputImage == null)
			{
				outputImage = bitmap;
			}
		}
	}

	internal unsafe static void RecolorImageMonotone(Bitmap image, ref Bitmap outputImage, ThemingAnnotations.RecolorImageAttribute ria, ISPTheme theme)
	{
		Rectangle includeRectangle = ria.includeRectangle;
		Rectangle excludeRectangle = ria.excludeRectangle;
		Color themeShadeByName = theme.GetThemeShadeByName(ria.themeColor);
		RecolorImageMethod method = ria.method switch
		{
			"Blending" => RecolorImageMethod.Blending, 
			"Filling" => RecolorImageMethod.Filling, 
			_ => RecolorImageMethod.Tinting, 
		};
		int height = image.Height;
		int width = image.Width;
		Bitmap bitmap = ((outputImage == null) ? new Bitmap(width, height, PixelFormat.Format32bppArgb) : outputImage);
		BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
		try
		{
			byte* ptr = (byte*)bitmapData.Scan0.ToPointer();
			if (bitmapData.Stride < 0)
			{
				ptr += (nint)bitmapData.Stride * (nint)(height - 1);
			}
			for (int i = 0; i < height; i++)
			{
				byte* ptr2 = ptr;
				for (int j = 0; j < width; j++)
				{
					if ((includeRectangle == Rectangle.Empty || includeRectangle.Contains(j, i)) && (excludeRectangle == Rectangle.Empty || !excludeRectangle.Contains(j, i)))
					{
						*(int*)ptr2 = GetNewMonotoneColor(image.GetPixel(j, i), themeShadeByName, method).ToArgb();
					}
					else if (outputImage == null)
					{
						*(int*)ptr2 = image.GetPixel(j, i).ToArgb();
					}
					ptr2 += 4;
				}
				ptr += Math.Abs(bitmapData.Stride);
			}
		}
		finally
		{
			bitmap.UnlockBits(bitmapData);
			if (outputImage == null)
			{
				outputImage = bitmap;
			}
		}
	}

	private static Color GetNewMonotoneColor(Color originalColor, Color newColor, RecolorImageMethod method)
	{
		HslColor hslColor = HslColor.FromRgbColor(newColor);
		switch (method)
		{
		case RecolorImageMethod.Blending:
			return Color.FromArgb(originalColor.A, originalColor.R + newColor.R >> 1, originalColor.G + newColor.G >> 1, originalColor.B + newColor.B >> 1);
		case RecolorImageMethod.Filling:
			return Color.FromArgb(originalColor.A, newColor);
		default:
			hslColor.Luminance = HslColor.FromRgbColor(originalColor).Luminance;
			return Color.FromArgb(originalColor.A, hslColor.ToRgbColor());
		}
	}

	private static Color GetLightColorFromTheme(ThemingAnnotations.RecolorImageAttribute ria, ISPTheme theme)
	{
		if (ria.lightThemeColor != null)
		{
			return theme.GetThemeShadeByName(ria.lightThemeColor);
		}
		return ColorTranslator.FromHtml(ria.lightColor);
	}

	private static Color GetDarkColorFromTheme(ThemingAnnotations.RecolorImageAttribute ria, ISPTheme theme)
	{
		if (ria.darkThemeColor != null)
		{
			return theme.GetThemeShadeByName(ria.darkThemeColor);
		}
		return ColorTranslator.FromHtml(ria.darkColor);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDisposable.Dispose()
	{
		if (m_thmxPackage != null)
		{
			Close();
		}
		GC.SuppressFinalize(this);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ReadOnlyCollectionOfSPTypesParameter)]
	public static ReadOnlyCollection<ThmxTheme> GetManagedThemes(SPSite site)
	{
		return GetManagedThemesFromFolder(site, string.Empty);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ReadOnlyCollectionOfSPTypesParameter)]
	public static ReadOnlyCollection<ThmxTheme> GetManagedThemesFromFolder(SPSite site, string strThemeFolder)
	{
		string themeGalleryUrl = GetThemeGalleryUrl(site);
		string folderUrl = (string.IsNullOrEmpty(strThemeFolder) ? themeGalleryUrl : (themeGalleryUrl + "/" + strThemeFolder));
		List<ThmxTheme> themesFromFolder = GetThemesFromFolder(site.RootWeb, folderUrl);
		themesFromFolder.Sort((ThmxTheme x, ThmxTheme y) => string.Compare(x.Name, y.Name, StringComparison.CurrentCultureIgnoreCase));
		return themesFromFolder.AsReadOnly();
	}

	private static List<ThmxTheme> GetThemesFromFolder(SPWeb themesWeb, string folderUrl)
	{
		List<ThmxTheme> list = null;
		SPFolder folder = themesWeb.GetFolder(folderUrl);
		if (folder.Exists)
		{
			list = new List<ThmxTheme>(folder.Files.Count);
			{
				foreach (SPFile file in folder.Files)
				{
					if (file.ServerRelativeUrl.EndsWith(".thmx", StringComparison.OrdinalIgnoreCase) || file.ServerRelativeUrl.EndsWith(".spthmx", StringComparison.OrdinalIgnoreCase))
					{
						try
						{
							ThmxTheme item = Open(file, readPublishedVersion: true, FileMode.Open, FileAccess.Read);
							list.Add(item);
						}
						catch (SPException ex)
						{
							ULS.SendTraceTag(926312054u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to open theme file at: {0}, message: {1}.", file.ServerRelativeUrl, ex.Message);
						}
					}
				}
				return list;
			}
		}
		throw new ArgumentException("Unable to find an SPFolder at folderUrl: " + folderUrl);
	}

	public static string GetThemeUrlForWeb(SPWeb web)
	{
		if (web == null)
		{
			return null;
		}
		string themedCssFolderUrl = web.ThemedCssFolderUrl;
		if (string.IsNullOrEmpty(themedCssFolderUrl))
		{
			return null;
		}
		string text = SPUrlUtility.CombineUrl(themedCssFolderUrl, "theme.thmx");
		SPWeb sPWeb = null;
		try
		{
			if (UsePath)
			{
				SPResourcePath path = SPResourcePath.FromDecodedUrl(text);
				sPWeb = web.Site.OpenWeb(path, requireExactUrl: false);
				if (sPWeb.GetFile(path).Exists)
				{
					return text;
				}
			}
			else
			{
				sPWeb = web.Site.OpenWeb(text, requireExactUrl: false);
				if (sPWeb.GetFile(text).Exists)
				{
					return text;
				}
			}
		}
		finally
		{
			sPWeb?.Close();
		}
		return null;
	}

	public static void SetThemeUrlForWeb(SPWeb web, string themeUrl, bool shareGenerated)
	{
		ThemingSecurity.ElevatePrivileges(web, delegate(SPWeb elevatedWeb, SPSite elevatedSite)
		{
			ThmxTheme thmxTheme = null;
			try
			{
				if (!string.IsNullOrEmpty(themeUrl))
				{
					thmxTheme = Open(elevatedWeb.Site, themeUrl);
					thmxTheme.ApplyTo(elevatedWeb, shareGenerated);
				}
				else
				{
					bool deleteFiles = !IsThemeShared(elevatedWeb);
					RemoveThemeFromWeb(elevatedWeb, deleteFiles);
				}
			}
			finally
			{
				thmxTheme?.Close();
			}
		});
	}

	public static void SetThemeUrlForWeb(SPWeb web, SPResourcePath themePath, bool shareGenerated)
	{
		ThemingSecurity.ElevatePrivileges(web, delegate(SPWeb elevatedWeb, SPSite elevatedSite)
		{
			ThmxTheme thmxTheme = null;
			try
			{
				if (!SPResourcePath.IsNullOrEmpty(themePath))
				{
					thmxTheme = Open(elevatedWeb.Site, themePath);
					thmxTheme.ApplyTo(elevatedWeb, shareGenerated);
				}
				else
				{
					bool deleteFiles = !IsThemeShared(elevatedWeb);
					RemoveThemeFromWeb(elevatedWeb, deleteFiles);
				}
			}
			finally
			{
				thmxTheme?.Close();
			}
		});
	}

	public static bool IsThemeShared(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (web.ThemedCssFolderUrl == null)
		{
			return false;
		}
		return IsThemeShared(web, web.ThemedCssFolderUrl);
	}

	internal static bool IsThemeShared(SPWeb web, string themedCssFolderUrl)
	{
		string value = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, "_themes");
		return !themedCssFolderUrl.StartsWith(value, StringComparison.OrdinalIgnoreCase);
	}

	public static void RemoveThemeFromWeb(SPWeb web, bool deleteFiles)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		ThemingSecurity.ElevatePrivileges(web, delegate(SPWeb elevatedWeb, SPSite elevatedSite)
		{
			string themedCssFolderUrl = elevatedWeb.ThemedCssFolderUrl;
			elevatedWeb.ThemedCssFolderUrl = null;
			elevatedWeb.ClientTag++;
			elevatedWeb.Update();
			if (deleteFiles)
			{
				DeleteThemeFiles(elevatedWeb, themedCssFolderUrl);
			}
		});
	}

	public static void SetThemeUrlForWeb(SPWeb web, string themeUrl)
	{
		SetThemeUrlForWeb(web, themeUrl, shareGenerated: true);
	}

	internal static string GetThemeGalleryUrl(SPSite site)
	{
		return SPUtility.UrlFromPrefixedUrlCore("~sitecollection/_catalogs/theme", null, site.ServerRelativeUrl);
	}

	internal static string GetThemedStylesFolderRootUrl(bool shareGenerated, SPWeb web)
	{
		string text = null;
		string text2 = null;
		if (shareGenerated)
		{
			text = GetThemeGalleryUrl(web.Site);
			text2 = "Themed";
		}
		else
		{
			text = web.ServerRelativeUrl;
			text2 = "_themes";
		}
		return SPUrlUtility.CombineUrl(text, text2);
	}

	internal static string GetThemedStylesFolderUrl(bool shareGenerated, SPWeb web, string themeUrl)
	{
		string text = null;
		return SPUrlUtility.CombineUrl(additionalNodes: (!shareGenerated) ? web.ClientTag.ToString(CultureInfo.InvariantCulture) : GetUniqueNameFromUrl(themeUrl, null, maintainExtension: false, useFileName: false, web.Site.CompatibilityLevel >= 15), baseUrlPath: GetThemedStylesFolderRootUrl(shareGenerated, web));
	}

	internal static SPFolder GetThemedStylesFolder(bool shareGenerated, SPWeb web, string themeUrl, string stylesFolderUrl)
	{
		SPFolder sPFolder = null;
		SPFolder sPFolder2 = null;
		string text = stylesFolderUrl ?? GetThemedStylesFolderUrl(shareGenerated, web, themeUrl);
		if (shareGenerated)
		{
			SPWeb rootWeb = web.Site.RootWeb;
			sPFolder = rootWeb.GetFolder(text);
			if (!sPFolder.Exists)
			{
				sPFolder2 = ((!UsePath) ? rootWeb.GetFolder(SPUrlUtility.CombineUrl(GetThemeGalleryUrl(web.Site), "Themed")) : rootWeb.GetFolder(SPResourcePath.FromDecodedUrl(SPUrlUtility.CombineUrl(GetThemeGalleryUrl(web.Site), "Themed"))));
				if (!sPFolder2.Exists)
				{
					SPFolder folder = rootWeb.GetFolder(GetThemeGalleryUrl(web.Site));
					if (!folder.Exists)
					{
						throw new SPException("Unable to fetch Theme Gallery root folder at: " + GetThemeGalleryUrl(web.Site));
					}
					sPFolder2 = folder.SubFolders.Add("Themed");
				}
			}
		}
		else
		{
			sPFolder = web.GetFolder(text);
			if (!sPFolder.Exists)
			{
				sPFolder2 = web.GetFolder("_themes");
				if (!sPFolder2.Exists)
				{
					sPFolder2 = web.RootFolder.SubFolders.Add("_themes");
				}
			}
		}
		if (!sPFolder.Exists)
		{
			sPFolder = sPFolder2.SubFolders.Add(text);
		}
		return sPFolder;
	}

	internal static IEnumerable<string> GetThemableCssFilesFileSystem(string directoryPath, string searchPattern = "*.css")
	{
		try
		{
			string[] files = Directory.GetFiles(directoryPath, searchPattern, SearchOption.AllDirectories);
			foreach (string s in files)
			{
				FileInfo fi = new FileInfo(s);
				if (ThemingUtils.ValidateFileSize(fi.Length, ThemingFileType.CSSFile, s, throwException: false))
				{
					yield return s;
				}
			}
		}
		finally
		{
		}
	}

	internal static IEnumerable<KeyValuePair<string, byte[]>> GetThemableCssFilesDatabase(SPFolder folder)
	{
		foreach (SPFile file in folder.Files)
		{
			if (!file.ServerRelativeUrl.EndsWith(".css", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			KeyValuePair<string, byte[]>? ret = null;
			try
			{
				using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(file.FullUrl))
				{
					ULS.SendTraceTag(19736320u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Audit Noise Suppression for Theme css files. filename: {0}", file.ServerRelativeUrl);
					if (file.Level == SPFileLevel.Published)
					{
						if (ThemingUtils.ValidateFileSize(file.Length, ThemingFileType.CSSFile, file.ServerRelativeUrl, throwException: false))
						{
							ret = new KeyValuePair<string, byte[]>(file.ServerRelativeUrl, file.OpenBinary());
						}
						goto IL_0194;
					}
					SPFileVersionCollection versionsForLevel = file.GetVersionsForLevel(SPFileLevel.Published);
					if (versionsForLevel.Count == 0)
					{
						continue;
					}
					SPFileVersion sPFileVersion = versionsForLevel[versionsForLevel.Count - 1];
					if (ThemingUtils.ValidateFileSize(sPFileVersion.Length, ThemingFileType.CSSFile, file.ServerRelativeUrl, throwException: false))
					{
						ret = new KeyValuePair<string, byte[]>(file.ServerRelativeUrl, sPFileVersion.OpenBinary());
					}
					goto IL_0194;
				}
			}
			catch
			{
			}
			continue;
			IL_0194:
			if (ret.HasValue)
			{
				yield return ret.Value;
			}
		}
		foreach (SPFolder subFolder in folder.SubFolders)
		{
			foreach (KeyValuePair<string, byte[]> item in GetThemableCssFilesDatabase(subFolder))
			{
				yield return item;
			}
		}
	}

	internal static string GetStyleLibraryHashKey(string filename)
	{
		int num = filename.IndexOf("Style Library/", StringComparison.OrdinalIgnoreCase);
		if (num > 0)
		{
			return filename.Substring(num + "Style Library/".Length);
		}
		return filename;
	}

	public static string GetThemedCssUrl(string cssUrl, string themedCssFolderUrl)
	{
		return SPUrlUtility.CombineUrl(themedCssFolderUrl, GetUniqueNameFromUrl(cssUrl, null, maintainExtension: true, useFileName: true));
	}

	public static string GetThemedCssUrlForEncodedUrl(string encodedCssUrl, string themedCssFolderUrl)
	{
		string styleLibraryHashKey = GetStyleLibraryHashKey(SPHttpUtility.UrlPathDecode(encodedCssUrl, allowHashParameter: true));
		return GetThemedCssUrl(styleLibraryHashKey, themedCssFolderUrl);
	}

	internal static string GetUniqueNameFromUrl(string url, bool maintainExtension)
	{
		return GetUniqueNameFromUrl(url, null, maintainExtension, useFileName: false, null);
	}

	internal static string GetUniqueNameFromUrl(string url, string extraHashMaterial, bool maintainExtension, bool useFileName)
	{
		return GetUniqueNameFromUrl(url, extraHashMaterial, maintainExtension, useFileName, null);
	}

	internal static string GetUniqueNameFromUrl(string url, string extraHashMaterial, bool maintainExtension, bool useFileName, bool? isCompatibilityLevel15Up)
	{
		string text = SPUtility.GetUrlFileName(url);
		if (maintainExtension && (!isCompatibilityLevel15Up.HasValue || isCompatibilityLevel15Up.Value))
		{
			text = ThemingUtils.MaybeUpdateFileNameForThemedExtension(text);
		}
		int startIndex = (maintainExtension ? text.LastIndexOf('.') : text.Length);
		if (!string.IsNullOrEmpty(SPUtility.SideBySideToken))
		{
			url = url.Replace("/" + SPUtility.SideBySideToken + "/", "/");
		}
		string text2 = url.ToUpperInvariant().Replace("THEMABLE/", string.Empty) + ((extraHashMaterial != null) ? extraHashMaterial : string.Empty);
		uint hashCode = (uint)text2.GetHashCode();
		if (useFileName)
		{
			return text.Insert(startIndex, "-" + hashCode.ToString("X", CultureInfo.InvariantCulture));
		}
		return hashCode.ToString("X", CultureInfo.InvariantCulture);
	}

	public static string GetThemedCssReference(string canonicalCssReference, bool? enableTheming)
	{
		bool flag = true;
		SPContext current = SPContext.Current;
		if (current != null)
		{
			flag = IsThemeShared(current.Web) || current.Web.DoesUserHavePermissions(SPBasePermissions.OpenItems | SPBasePermissions.Open) || DeltaPage.IsStartPage;
		}
		if (!string.IsNullOrEmpty(canonicalCssReference) && flag && (enableTheming ?? false))
		{
			string text = null;
			string themeOverride = null;
			string strShareGenerated = null;
			SPUtility.ResolveThemeOverrideAndShareGenerated(out themeOverride, out strShareGenerated);
			bool shareGenerated = string.IsNullOrEmpty(strShareGenerated) || strShareGenerated.Equals("TRUE", StringComparison.OrdinalIgnoreCase);
			bool flag2 = false;
			if (!string.IsNullOrEmpty(themeOverride))
			{
				if (themeOverride.Equals("none", StringComparison.OrdinalIgnoreCase))
				{
					return canonicalCssReference;
				}
				text = ((SPContext.Current != null && SPContext.Current.Site != null && SPContext.Current.Site.CompatibilityLevel < 15) ? GetThemedStylesFolderUrl(shareGenerated, SPContext.Current.Web, themeOverride) : themeOverride);
				flag2 = true;
			}
			else
			{
				text = SPContext.Current.Web.ThemedCssFolderUrl;
			}
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = canonicalCssReference;
				int length;
				if ((length = text2.IndexOf('?')) < 0)
				{
					length = text2.Length;
				}
				text2 = text2.Substring(0, length);
				string text3 = (flag2 ? string.Empty : ("?ctag=" + SPContext.Current.Web.ClientTag));
				return GetThemedCssUrlForEncodedUrl(text2, text) + text3;
			}
		}
		return canonicalCssReference;
	}
}
