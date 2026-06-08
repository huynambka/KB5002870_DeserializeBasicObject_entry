using System;
using System.Collections;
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

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200218F RID: 8591
	[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty, ExcludeInterface = typeof(ISPTheme))]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class ThmxTheme : ISPTheme, IDisposable
	{
		// Token: 0x06015186 RID: 86406 RVA: 0x008202A1 File Offset: 0x0081E4A1
		private ThmxTheme()
		{
		}

		// Token: 0x170064B7 RID: 25783
		// (get) Token: 0x06015187 RID: 86407 RVA: 0x008202B5 File Offset: 0x0081E4B5
		[ScriptIgnore]
		public SPFile File
		{
			get
			{
				return this.m_themeFile;
			}
		}

		// Token: 0x170064B8 RID: 25784
		// (get) Token: 0x06015188 RID: 86408 RVA: 0x008202BD File Offset: 0x0081E4BD
		public string ServerRelativeUrl
		{
			get
			{
				if (this.m_themeFile != null)
				{
					return this.m_themeFile.ServerRelativeUrl;
				}
				return null;
			}
		}

		// Token: 0x170064B9 RID: 25785
		// (get) Token: 0x06015189 RID: 86409 RVA: 0x008202D4 File Offset: 0x0081E4D4
		internal string Url
		{
			get
			{
				if (this.m_themeFile == null)
				{
					return null;
				}
				string serverRelativeUrl = this.m_themeFile.Web.Site.RootWeb.ServerRelativeUrl;
				if (!this.m_themeFile.ServerRelativeUrl.StartsWith(serverRelativeUrl, StringComparison.OrdinalIgnoreCase))
				{
					return this.m_themeFile.Url;
				}
				string text = this.m_themeFile.ServerRelativeUrl.Substring(serverRelativeUrl.Length);
				if (text.StartsWith("/", StringComparison.Ordinal))
				{
					text = text.Substring(1);
				}
				return text;
			}
		}

		// Token: 0x170064BA RID: 25786
		// (get) Token: 0x0601518A RID: 86410 RVA: 0x00820354 File Offset: 0x0081E554
		[ScriptIgnore]
		public ThemeType ThemeType
		{
			get
			{
				if (this.m_themeFile != null && this.m_themeFile.ServerRelativeUrl.StartsWith(ThmxTheme.GetThemeGalleryUrl(this.m_themeFile.Web.Site), StringComparison.OrdinalIgnoreCase))
				{
					return ThemeType.GalleryTheme;
				}
				if (this.m_themeFile != null)
				{
					return ThemeType.UnmanagedTheme;
				}
				if (this.m_themePart != null)
				{
					return ThemeType.DetachedTheme;
				}
				return ThemeType.InvalidTheme;
			}
		}

		// Token: 0x170064BB RID: 25787
		// (get) Token: 0x0601518B RID: 86411 RVA: 0x008203A8 File Offset: 0x0081E5A8
		// (set) Token: 0x0601518C RID: 86412 RVA: 0x008203C5 File Offset: 0x0081E5C5
		public string Name
		{
			get
			{
				return this.m_navigator.SelectSingleNode("./dml:theme/@name", this.m_namespaces).Value;
			}
			set
			{
				this.m_navigator.SelectSingleNode("./dml:theme/@name", this.m_namespaces).SetValue(value);
			}
		}

		// Token: 0x0601518D RID: 86413 RVA: 0x008203E3 File Offset: 0x0081E5E3
		public Color GetThemeShadeByName(string themeColorName)
		{
			return this.GetThemeShadeByName(themeColorName, true);
		}

		// Token: 0x0601518E RID: 86414 RVA: 0x008203F0 File Offset: 0x0081E5F0
		public Color GetThemeShadeByName(string themeColorName, bool fixContrast)
		{
			Color? themeShadeByNameOrNull = this.GetThemeShadeByNameOrNull(themeColorName, fixContrast);
			if (themeShadeByNameOrNull != null)
			{
				return themeShadeByNameOrNull.Value;
			}
			throw new KeyNotFoundException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidThemeColorName", new object[0]));
		}

		// Token: 0x0601518F RID: 86415 RVA: 0x00820434 File Offset: 0x0081E634
		public Color? GetThemeShadeByNameOrNull(string themeColorName, bool fixContrast)
		{
			string[] array = themeColorName.Split(new char[] { '-' });
			int num = 0;
			string text;
			string text2;
			switch (text = array[0])
			{
			case "Dark1":
				text2 = "dk1";
				goto IL_0185;
			case "Dark2":
				text2 = "dk2";
				goto IL_0185;
			case "Light1":
				text2 = "lt1";
				goto IL_0185;
			case "Light2":
				text2 = "lt2";
				goto IL_0185;
			case "Accent1":
				text2 = "accent1";
				goto IL_0185;
			case "Accent2":
				text2 = "accent2";
				goto IL_0185;
			case "Accent3":
				text2 = "accent3";
				goto IL_0185;
			case "Accent4":
				text2 = "accent4";
				goto IL_0185;
			case "Accent5":
				text2 = "accent5";
				goto IL_0185;
			case "Accent6":
				text2 = "accent6";
				goto IL_0185;
			case "Hyperlink":
				text2 = "hlink";
				goto IL_0185;
			case "FollowedHyperlink":
				text2 = "folHlink";
				goto IL_0185;
			}
			text2 = array[0];
			IL_0185:
			if (array.Length > 1)
			{
				num = ThemingColors.GetShadeIndexFromShadeName(array[1]);
			}
			if (!this.m_colors.ContainsKey(text2))
			{
				return null;
			}
			ThemeColor themeColor = this.m_colors[text2];
			if (fixContrast && this.IsInverted && num != 0)
			{
				return new Color?(themeColor.Shades[themeColor.Shades.Count - num]);
			}
			return new Color?(themeColor.Shades[num]);
		}

		// Token: 0x170064BC RID: 25788
		// (get) Token: 0x06015190 RID: 86416 RVA: 0x00820638 File Offset: 0x0081E838
		public bool IsInverted
		{
			get
			{
				if (this.m_IsInverted == null)
				{
					if (this.LightColor1.IsDarkerThan(this.DarkColor1) && this.LightColor2.IsDarkerThan(this.DarkColor2))
					{
						this.m_IsInverted = new bool?(true);
					}
					else
					{
						this.m_IsInverted = new bool?(false);
					}
				}
				return this.m_IsInverted ?? false;
			}
		}

		// Token: 0x06015191 RID: 86417 RVA: 0x008206AB File Offset: 0x0081E8AB
		public ThemeFont GetThemeFontByName(string themeFontName)
		{
			if (themeFontName == "MajorFont")
			{
				return this.MajorFont;
			}
			if (themeFontName == "MinorFont")
			{
				return this.MinorFont;
			}
			return null;
		}

		// Token: 0x170064BD RID: 25789
		// (get) Token: 0x06015192 RID: 86418 RVA: 0x008206D6 File Offset: 0x0081E8D6
		public ThemeColor DarkColor1
		{
			get
			{
				return this.m_colors["dk1"];
			}
		}

		// Token: 0x170064BE RID: 25790
		// (get) Token: 0x06015193 RID: 86419 RVA: 0x008206E8 File Offset: 0x0081E8E8
		public ThemeColor DarkColor2
		{
			get
			{
				return this.m_colors["dk2"];
			}
		}

		// Token: 0x170064BF RID: 25791
		// (get) Token: 0x06015194 RID: 86420 RVA: 0x008206FA File Offset: 0x0081E8FA
		public ThemeColor LightColor1
		{
			get
			{
				return this.m_colors["lt1"];
			}
		}

		// Token: 0x170064C0 RID: 25792
		// (get) Token: 0x06015195 RID: 86421 RVA: 0x0082070C File Offset: 0x0081E90C
		public ThemeColor LightColor2
		{
			get
			{
				return this.m_colors["lt2"];
			}
		}

		// Token: 0x170064C1 RID: 25793
		// (get) Token: 0x06015196 RID: 86422 RVA: 0x0082071E File Offset: 0x0081E91E
		public ThemeColor AccentColor1
		{
			get
			{
				return this.m_colors["accent1"];
			}
		}

		// Token: 0x170064C2 RID: 25794
		// (get) Token: 0x06015197 RID: 86423 RVA: 0x00820730 File Offset: 0x0081E930
		public ThemeColor AccentColor2
		{
			get
			{
				return this.m_colors["accent2"];
			}
		}

		// Token: 0x170064C3 RID: 25795
		// (get) Token: 0x06015198 RID: 86424 RVA: 0x00820742 File Offset: 0x0081E942
		public ThemeColor AccentColor3
		{
			get
			{
				return this.m_colors["accent3"];
			}
		}

		// Token: 0x170064C4 RID: 25796
		// (get) Token: 0x06015199 RID: 86425 RVA: 0x00820754 File Offset: 0x0081E954
		public ThemeColor AccentColor4
		{
			get
			{
				return this.m_colors["accent4"];
			}
		}

		// Token: 0x170064C5 RID: 25797
		// (get) Token: 0x0601519A RID: 86426 RVA: 0x00820766 File Offset: 0x0081E966
		public ThemeColor AccentColor5
		{
			get
			{
				return this.m_colors["accent5"];
			}
		}

		// Token: 0x170064C6 RID: 25798
		// (get) Token: 0x0601519B RID: 86427 RVA: 0x00820778 File Offset: 0x0081E978
		public ThemeColor AccentColor6
		{
			get
			{
				return this.m_colors["accent6"];
			}
		}

		// Token: 0x170064C7 RID: 25799
		// (get) Token: 0x0601519C RID: 86428 RVA: 0x0082078A File Offset: 0x0081E98A
		public ThemeColor HyperlinkColor
		{
			get
			{
				return this.m_colors["hlink"];
			}
		}

		// Token: 0x170064C8 RID: 25800
		// (get) Token: 0x0601519D RID: 86429 RVA: 0x0082079C File Offset: 0x0081E99C
		public ThemeColor FollowedHyperlinkColor
		{
			get
			{
				return this.m_colors["folHlink"];
			}
		}

		// Token: 0x170064C9 RID: 25801
		// (get) Token: 0x0601519E RID: 86430 RVA: 0x008207AE File Offset: 0x0081E9AE
		public ThemeFont MajorFont
		{
			get
			{
				return this.m_majorFont;
			}
		}

		// Token: 0x170064CA RID: 25802
		// (get) Token: 0x0601519F RID: 86431 RVA: 0x008207B6 File Offset: 0x0081E9B6
		public ThemeFont MinorFont
		{
			get
			{
				return this.m_minorFont;
			}
		}

		// Token: 0x170064CB RID: 25803
		// (get) Token: 0x060151A0 RID: 86432 RVA: 0x008207C0 File Offset: 0x0081E9C0
		public string AccessibleDescription
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, SPResource.GetString("AccessibleThemeDescription", new object[0]), new object[]
				{
					ThemeColor.GetScreenNameForColor(this.DarkColor1.DefaultColor),
					ThemeColor.GetScreenNameForColor(this.LightColor1.DefaultColor),
					ThemeColor.GetScreenNameForColor(this.DarkColor2.DefaultColor),
					ThemeColor.GetScreenNameForColor(this.LightColor2.DefaultColor),
					ThemeColor.GetScreenNameForColor(this.AccentColor1.DefaultColor),
					ThemeColor.GetScreenNameForColor(this.AccentColor2.DefaultColor),
					ThemeColor.GetScreenNameForColor(this.AccentColor3.DefaultColor),
					ThemeColor.GetScreenNameForColor(this.AccentColor4.DefaultColor),
					ThemeColor.GetScreenNameForColor(this.AccentColor5.DefaultColor),
					ThemeColor.GetScreenNameForColor(this.AccentColor6.DefaultColor),
					ThemeColor.GetScreenNameForColor(this.HyperlinkColor.DefaultColor)
				});
			}
		}

		// Token: 0x060151A1 RID: 86433 RVA: 0x008208C4 File Offset: 0x0081EAC4
		public static ThmxTheme Open(SPSite site, string url)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			ThmxTheme thmxTheme;
			using (SPWeb spweb = site.OpenWeb(url, false))
			{
				SPFile file = spweb.GetFile(url);
				thmxTheme = ThmxTheme.Open(file);
			}
			return thmxTheme;
		}

		// Token: 0x060151A2 RID: 86434 RVA: 0x00820914 File Offset: 0x0081EB14
		public static ThmxTheme Open(SPSite site, SPResourcePath path)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			ThmxTheme thmxTheme;
			using (SPWeb spweb = site.OpenWeb(path, false))
			{
				SPFile file = spweb.GetFile(path);
				thmxTheme = ThmxTheme.Open(file);
			}
			return thmxTheme;
		}

		// Token: 0x060151A3 RID: 86435 RVA: 0x00820964 File Offset: 0x0081EB64
		public static ThmxTheme Open(SPFile themeFile)
		{
			return ThmxTheme.Open(themeFile, false, FileMode.Open, FileAccess.ReadWrite);
		}

		// Token: 0x060151A4 RID: 86436 RVA: 0x00820970 File Offset: 0x0081EB70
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
						goto IL_0093;
					}
					using (IEnumerator enumerator = themeFile.Versions.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							SPFileVersion spfileVersion = (SPFileVersion)obj;
							if (spfileVersion.IsCurrentVersion && spfileVersion.Level == SPFileLevel.Published)
							{
								stream = new MemoryStream(spfileVersion.OpenBinary());
							}
						}
						goto IL_0093;
					}
				}
				stream = themeFile.OpenBinaryStream();
				IL_0093:
				thmxTheme = ThmxTheme.Open(stream, mode, access);
				thmxTheme.m_themeFile = themeFile;
				thmxTheme.m_themeFileStream = stream;
			}
			return thmxTheme;
		}

		// Token: 0x060151A5 RID: 86437 RVA: 0x00820A38 File Offset: 0x0081EC38
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		public static ThmxTheme Open(Stream stream)
		{
			return ThmxTheme.Open(stream, FileMode.Open, FileAccess.Read);
		}

		// Token: 0x060151A6 RID: 86438 RVA: 0x00820A44 File Offset: 0x0081EC44
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.MarshalByRefObject)]
		public static ThmxTheme Open(Stream stream, FileMode mode, FileAccess access)
		{
			ThmxTheme thmxTheme;
			try
			{
				thmxTheme = ThmxTheme.Open(Package.Open(stream, mode, access));
			}
			catch (Exception ex)
			{
				throw new SPException("Invalid theme stream", ex);
			}
			return thmxTheme;
		}

		// Token: 0x060151A7 RID: 86439 RVA: 0x00820A80 File Offset: 0x0081EC80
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

		// Token: 0x060151A8 RID: 86440 RVA: 0x00820AAC File Offset: 0x0081ECAC
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		private void Initialize(Package thmxPackage)
		{
			this.m_thmxPackage = thmxPackage;
			PackagePart part = thmxPackage.GetPart(new Uri("/theme/theme/themeManager.xml", UriKind.Relative));
			if (string.Compare(part.ContentType, "application/vnd.openxmlformats-officedocument.themeManager+xml", StringComparison.Ordinal) == 0)
			{
				PackageRelationshipCollection relationshipsByType = part.GetRelationshipsByType("http://schemas.openxmlformats.org/officeDocument/2006/relationships/theme");
				using (IEnumerator<PackageRelationship> enumerator = relationshipsByType.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						PackageRelationship packageRelationship = enumerator.Current;
						if (packageRelationship.TargetMode != TargetMode.Internal)
						{
							throw new SPException(SPResource.GetString("ThemePackageExternalExceptionMessage", new object[0]));
						}
						this.m_themePart = thmxPackage.GetPart(PackUriHelper.ResolvePartUri(packageRelationship.SourceUri, packageRelationship.TargetUri));
					}
				}
			}
			if (this.m_themePart != null)
			{
				try
				{
					this.m_themeDocument = new XmlDocument();
					using (Stream stream = this.m_themePart.GetStream())
					{
						XmlReader xmlReader = XmlReader.Create(stream);
						this.m_themeDocument.Load(xmlReader);
						this.m_navigator = this.m_themeDocument.CreateNavigator();
						this.m_namespaces = new XmlNamespaceManager(this.m_navigator.NameTable);
						this.m_namespaces.AddNamespace("dml", "http://schemas.openxmlformats.org/drawingml/2006/main");
						XPathNodeIterator xpathNodeIterator = this.m_navigator.Select("./dml:theme/dml:themeElements/dml:clrScheme/*", this.m_namespaces);
						this.m_colors = new Dictionary<string, ThemeColor>();
						foreach (object obj in xpathNodeIterator)
						{
							XPathNavigator xpathNavigator = (XPathNavigator)obj;
							this.m_colors.Add(xpathNavigator.LocalName, new ThemeColor(xpathNavigator, this.m_namespaces));
						}
						XPathNavigator xpathNavigator2 = this.m_navigator.SelectSingleNode("./dml:theme/dml:themeElements/dml:fontScheme/dml:majorFont", this.m_namespaces);
						this.m_majorFont = new ThemeFont(xpathNavigator2, this.m_namespaces, true);
						XPathNavigator xpathNavigator3 = this.m_navigator.SelectSingleNode("./dml:theme/dml:themeElements/dml:fontScheme/dml:minorFont", this.m_namespaces);
						this.m_minorFont = new ThemeFont(xpathNavigator3, this.m_namespaces, true);
					}
				}
				catch (XmlException ex)
				{
					throw new SPException("Invalid theme XML", ex);
				}
			}
		}

		// Token: 0x060151A9 RID: 86441 RVA: 0x00820D20 File Offset: 0x0081EF20
		public void Save()
		{
			if (this.ThemeType == ThemeType.InvalidTheme)
			{
				throw new InvalidOperationException(SPResource.GetString("InvalidThemeExceptionMessage", new object[0]));
			}
			using (Stream stream = this.m_themePart.GetStream(FileMode.Create, FileAccess.Write))
			{
				this.m_themeDocument.Save(stream);
			}
			if (this.ThemeType != ThemeType.DetachedTheme)
			{
				this.m_thmxPackage.Flush();
				this.m_themeFile.SaveBinary(this.m_themeFileStream);
			}
		}

		// Token: 0x060151AA RID: 86442 RVA: 0x00820DA8 File Offset: 0x0081EFA8
		private void SaveCopy(SPFolder folder)
		{
			SPFile file = folder.ParentWeb.Site.RootWeb.GetFile(this.m_themeFile.ServerRelativePath);
			using (Stream stream = file.OpenBinaryStream())
			{
				folder.Files.Add("theme.thmx", stream, true);
			}
		}

		// Token: 0x060151AB RID: 86443 RVA: 0x00820E0C File Offset: 0x0081F00C
		public void Close()
		{
			if (this.m_thmxPackage != null)
			{
				try
				{
					this.m_thmxPackage.Close();
				}
				catch (NullReferenceException)
				{
				}
				catch (ObjectDisposedException)
				{
				}
				this.m_thmxPackage = null;
				this.m_themeFileStream = null;
			}
		}

		// Token: 0x060151AC RID: 86444 RVA: 0x00820E60 File Offset: 0x0081F060
		internal static void DeleteThemeFiles(SPWeb web, string cssFolderUrl)
		{
			if (web == null || cssFolderUrl == null)
			{
				return;
			}
			SPFolder spfolder;
			if (ThmxTheme.IsThemeShared(web, cssFolderUrl))
			{
				spfolder = web.Site.RootWeb.GetFolder(cssFolderUrl);
			}
			else
			{
				spfolder = web.GetFolder(cssFolderUrl);
			}
			if (spfolder != null && spfolder.Exists)
			{
				try
				{
					spfolder.Delete();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2159296U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "An exception was encountered while deleting old themed files. Message: \"{0}\", Stack trace: \"{1}\"", new object[] { ex.Message, ex.StackTrace });
				}
			}
		}

		// Token: 0x060151AD RID: 86445 RVA: 0x00820EF0 File Offset: 0x0081F0F0
		public void ApplyTo(SPWeb web, bool shareGenerated)
		{
			this.ApplyToInternal(web, shareGenerated, true);
		}

		// Token: 0x060151AE RID: 86446 RVA: 0x00820F70 File Offset: 0x0081F170
		internal string ApplyToInternal(SPWeb web, bool shareGenerated, bool setWebTheme)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (web.Site.CompatibilityLevel >= 15)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "FeatureUnsupportedInCurrentCompatibilityLevel", new object[0]));
			}
			if (this.ThemeType == ThemeType.InvalidTheme)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidThemeExceptionMessage", new object[0]));
			}
			if (this.ThemeType == ThemeType.DetachedTheme)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "DetachedThemeExceptionMessage", new object[0]));
			}
			string newThemedCssFolderUrl = null;
			string oldThemedCssFolderUrl = null;
			ThemingSecurity.ElevatePrivileges(web, delegate(SPWeb elevatedWeb, SPSite elevatedSite)
			{
				oldThemedCssFolderUrl = elevatedWeb.ThemedCssFolderUrl;
				newThemedCssFolderUrl = ThmxTheme.GetThemedStylesFolderUrl(shareGenerated, elevatedWeb, this.Url);
				this.GenerateThemedStyles(shareGenerated, elevatedWeb, newThemedCssFolderUrl);
				if (setWebTheme)
				{
					ThmxTheme.ApplyGeneratedTheme(elevatedWeb, newThemedCssFolderUrl, oldThemedCssFolderUrl, true);
				}
			});
			return newThemedCssFolderUrl;
		}

		// Token: 0x060151AF RID: 86447 RVA: 0x0082105C File Offset: 0x0081F25C
		internal static void ApplyGeneratedTheme(SPWeb web, string newThemedCssFolderUrl, string oldThemedCssFolderUrl)
		{
			ThemingSecurity.ElevatePrivileges(web, delegate(SPWeb elevatedWeb, SPSite elevatedSite)
			{
				ThmxTheme.ApplyGeneratedTheme(elevatedWeb, newThemedCssFolderUrl, oldThemedCssFolderUrl, true);
			});
		}

		// Token: 0x060151B0 RID: 86448 RVA: 0x00821090 File Offset: 0x0081F290
		private static void ApplyGeneratedTheme(SPWeb web, string newThemedCssFolderUrl, string oldThemedCssFolderUrl, bool alreadyElevated)
		{
			if (!alreadyElevated)
			{
				ThmxTheme.ApplyGeneratedTheme(web, newThemedCssFolderUrl, oldThemedCssFolderUrl);
			}
			web.ThemedCssFolderUrl = newThemedCssFolderUrl;
			web.ClearMasterCssUrlCache();
			web.ClientTag += 1;
			web.Update();
			if (!string.Equals(oldThemedCssFolderUrl, newThemedCssFolderUrl, StringComparison.OrdinalIgnoreCase) && !ThmxTheme.IsThemeShared(web))
			{
				ThmxTheme.DeleteThemeFiles(web, oldThemedCssFolderUrl);
			}
			web.ClearMasterCssCaches();
		}

		// Token: 0x060151B1 RID: 86449 RVA: 0x00821164 File Offset: 0x0081F364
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
			bool isShared = ThmxTheme.IsThemeShared(web);
			ThemingSecurity.ElevatePrivileges(web, delegate(SPWeb elevatedWeb, SPSite elevatedSite)
			{
				string text = SPUrlUtility.CombineUrl(elevatedWeb.ThemedCssFolderUrl, "theme.thmx");
				SPFile spfile;
				if (ThmxTheme.UsePath)
				{
					spfile = elevatedWeb.Site.RootWeb.GetFile(SPResourcePath.FromDecodedUrl(text));
				}
				else
				{
					spfile = elevatedWeb.Site.RootWeb.GetFile(text);
				}
				if (!spfile.Exists)
				{
					return;
				}
				ThmxTheme thmxTheme = ThmxTheme.Open(spfile);
				thmxTheme.ApplyTo(elevatedWeb, isShared);
			});
		}

		// Token: 0x060151B2 RID: 86450 RVA: 0x008211D0 File Offset: 0x0081F3D0
		public void GenerateThemedStyles(bool shareGenerated, SPWeb web)
		{
			if (web == null)
			{
				return;
			}
			ThemingSecurity.ElevatePrivileges(web, delegate(SPWeb elevatedWeb, SPSite elevatedSite)
			{
				this.GenerateThemedStyles(shareGenerated, web, null);
			});
		}

		// Token: 0x060151B3 RID: 86451 RVA: 0x0082127C File Offset: 0x0081F47C
		public void GenerateThemedStyles(bool shareGenerated, SPWeb web, string themedStylesFolder)
		{
			if (web == null)
			{
				return;
			}
			ThemingSecurity.ElevatePrivileges(web, delegate(SPWeb elevatedWeb, SPSite elevatedSite)
			{
				SPFolder themedStylesFolder2 = ThmxTheme.GetThemedStylesFolder(shareGenerated, web, this.ServerRelativeUrl, themedStylesFolder);
				ThemingProcessor themingProcessor = new ThemingProcessor(this, web, themedStylesFolder2);
				themingProcessor.Process(shareGenerated);
				this.SaveCopy(themedStylesFolder2);
			});
		}

		// Token: 0x060151B4 RID: 86452 RVA: 0x008212CB File Offset: 0x0081F4CB
		private void CheckThemeType()
		{
			if (this.ThemeType == ThemeType.InvalidTheme)
			{
				throw new InvalidOperationException(SPResource.GetString("InvalidThemeExceptionMessage", new object[0]));
			}
			if (this.ThemeType == ThemeType.DetachedTheme)
			{
				throw new InvalidOperationException(SPResource.GetString("DetachedThemeExceptionMessage", new object[0]));
			}
		}

		// Token: 0x060151B5 RID: 86453 RVA: 0x0082130A File Offset: 0x0081F50A
		public void ApplyTo(string cssUrl)
		{
			this.CheckThemeType();
			this.ApplyTo(SPResourcePath.FromNonCanonicalUrl(cssUrl));
		}

		// Token: 0x060151B6 RID: 86454 RVA: 0x0082147C File Offset: 0x0081F67C
		public void ApplyTo(SPResourcePath cssPath)
		{
			this.CheckThemeType();
			string cssUrl = cssPath.DecodedUrl;
			ThemingSecurity.ElevatePrivileges(this.m_themeFile.Web, delegate(SPWeb elevatedWebIn, SPSite elevatedSite)
			{
				SPWeb spweb = elevatedSite.OpenWeb(cssPath, false);
				string themedStylesFolderUrl = ThmxTheme.GetThemedStylesFolderUrl(true, spweb, this.Url);
				SPFolder themedStylesFolder = ThmxTheme.GetThemedStylesFolder(true, spweb, this.ServerRelativeUrl, themedStylesFolderUrl);
				ThemingProcessor themingProcessor = new ThemingProcessor(this, spweb, themedStylesFolder);
				Stream stream = null;
				try
				{
					if (cssUrl.StartsWith("/_layouts/", StringComparison.OrdinalIgnoreCase))
					{
						string text = HostingEnvironment.MapPath(cssUrl);
						if (!global::System.IO.File.Exists(text))
						{
							throw new ArgumentException(SPResource.GetString("NoCssExceptionMessage", new object[] { cssUrl }), "cssUrl");
						}
						stream = global::System.IO.File.Open(text, FileMode.Open);
					}
					else
					{
						SPFile file = spweb.GetFile(cssPath);
						if (!file.Exists)
						{
							throw new ArgumentException(SPResource.GetString("NoCssExceptionMessage", new object[] { cssUrl }), "cssUrl");
						}
						stream = file.OpenBinaryStream();
					}
					if (stream != null)
					{
						themingProcessor.Process(stream, cssUrl);
					}
				}
				catch (Exception ex)
				{
					throw new SPException("Error parsing CSS file: " + cssUrl, ex);
				}
				finally
				{
					if (stream != null)
					{
						stream.Close();
					}
				}
			});
			ULS.SendTraceTag(845363304U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Successfully applied theme: {0} to stylesheet: {1}", new object[] { this.ServerRelativeUrl, cssUrl });
		}

		// Token: 0x060151B7 RID: 86455 RVA: 0x00821500 File Offset: 0x0081F700
		internal unsafe static void RecolorImageDuotone(Bitmap image, ref Bitmap outputImage, ThemingAnnotations.RecolorImageAttribute ria, ISPTheme theme)
		{
			Rectangle includeRectangle = ria.includeRectangle;
			Rectangle excludeRectangle = ria.excludeRectangle;
			Color darkColorFromTheme = ThmxTheme.GetDarkColorFromTheme(ria, theme);
			Color lightColorFromTheme = ThmxTheme.GetLightColorFromTheme(ria, theme);
			int num = (int)darkColorFromTheme.R << 16;
			int num2 = (int)darkColorFromTheme.G << 16;
			int num3 = (int)darkColorFromTheme.B << 16;
			int num4 = (int)(lightColorFromTheme.R - darkColorFromTheme.R) << 8;
			int num5 = (int)(lightColorFromTheme.G - darkColorFromTheme.G) << 8;
			int num6 = (int)(lightColorFromTheme.B - darkColorFromTheme.B) << 8;
			int height = image.Height;
			int width = image.Width;
			Bitmap bitmap = ((outputImage == null) ? new Bitmap(width, height, PixelFormat.Format32bppArgb) : outputImage);
			BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
			try
			{
				byte* ptr = (byte*)bitmapData.Scan0.ToPointer();
				if (bitmapData.Stride < 0)
				{
					ptr += (IntPtr)bitmapData.Stride * (IntPtr)(height - 1);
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

		// Token: 0x060151B8 RID: 86456 RVA: 0x00821708 File Offset: 0x0081F908
		internal unsafe static void RecolorImageMonotone(Bitmap image, ref Bitmap outputImage, ThemingAnnotations.RecolorImageAttribute ria, ISPTheme theme)
		{
			Rectangle includeRectangle = ria.includeRectangle;
			Rectangle excludeRectangle = ria.excludeRectangle;
			Color themeShadeByName = theme.GetThemeShadeByName(ria.themeColor);
			string method;
			RecolorImageMethod recolorImageMethod;
			if ((method = ria.method) != null)
			{
				if (method == "Blending")
				{
					recolorImageMethod = RecolorImageMethod.Blending;
					goto IL_005C;
				}
				if (method == "Filling")
				{
					recolorImageMethod = RecolorImageMethod.Filling;
					goto IL_005C;
				}
				if (!(method == "Tinting"))
				{
				}
			}
			recolorImageMethod = RecolorImageMethod.Tinting;
			IL_005C:
			int height = image.Height;
			int width = image.Width;
			Bitmap bitmap = ((outputImage == null) ? new Bitmap(width, height, PixelFormat.Format32bppArgb) : outputImage);
			BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
			try
			{
				byte* ptr = (byte*)bitmapData.Scan0.ToPointer();
				if (bitmapData.Stride < 0)
				{
					ptr += (IntPtr)bitmapData.Stride * (IntPtr)(height - 1);
				}
				for (int i = 0; i < height; i++)
				{
					byte* ptr2 = ptr;
					for (int j = 0; j < width; j++)
					{
						if ((includeRectangle == Rectangle.Empty || includeRectangle.Contains(j, i)) && (excludeRectangle == Rectangle.Empty || !excludeRectangle.Contains(j, i)))
						{
							*(int*)ptr2 = ThmxTheme.GetNewMonotoneColor(image.GetPixel(j, i), themeShadeByName, recolorImageMethod).ToArgb();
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

		// Token: 0x060151B9 RID: 86457 RVA: 0x008218B8 File Offset: 0x0081FAB8
		private static Color GetNewMonotoneColor(Color originalColor, Color newColor, RecolorImageMethod method)
		{
			HslColor hslColor = HslColor.FromRgbColor(newColor);
			switch (method)
			{
			case RecolorImageMethod.Blending:
				return Color.FromArgb((int)originalColor.A, originalColor.R + newColor.R >> 1, originalColor.G + newColor.G >> 1, originalColor.B + newColor.B >> 1);
			case RecolorImageMethod.Filling:
				return Color.FromArgb((int)originalColor.A, newColor);
			}
			hslColor.Luminance = HslColor.FromRgbColor(originalColor).Luminance;
			return Color.FromArgb((int)originalColor.A, hslColor.ToRgbColor());
		}

		// Token: 0x060151BA RID: 86458 RVA: 0x00821958 File Offset: 0x0081FB58
		private static Color GetLightColorFromTheme(ThemingAnnotations.RecolorImageAttribute ria, ISPTheme theme)
		{
			if (ria.lightThemeColor != null)
			{
				return theme.GetThemeShadeByName(ria.lightThemeColor);
			}
			return ColorTranslator.FromHtml(ria.lightColor);
		}

		// Token: 0x060151BB RID: 86459 RVA: 0x0082197A File Offset: 0x0081FB7A
		private static Color GetDarkColorFromTheme(ThemingAnnotations.RecolorImageAttribute ria, ISPTheme theme)
		{
			if (ria.darkThemeColor != null)
			{
				return theme.GetThemeShadeByName(ria.darkThemeColor);
			}
			return ColorTranslator.FromHtml(ria.darkColor);
		}

		// Token: 0x060151BC RID: 86460 RVA: 0x0082199C File Offset: 0x0081FB9C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IDisposable.Dispose()
		{
			if (this.m_thmxPackage != null)
			{
				this.Close();
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x060151BD RID: 86461 RVA: 0x008219B2 File Offset: 0x0081FBB2
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ReadOnlyCollectionOfSPTypesParameter)]
		public static ReadOnlyCollection<ThmxTheme> GetManagedThemes(SPSite site)
		{
			return ThmxTheme.GetManagedThemesFromFolder(site, string.Empty);
		}

		// Token: 0x060151BE RID: 86462 RVA: 0x008219D4 File Offset: 0x0081FBD4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ReadOnlyCollectionOfSPTypesParameter)]
		public static ReadOnlyCollection<ThmxTheme> GetManagedThemesFromFolder(SPSite site, string strThemeFolder)
		{
			string themeGalleryUrl = ThmxTheme.GetThemeGalleryUrl(site);
			string text = (string.IsNullOrEmpty(strThemeFolder) ? themeGalleryUrl : (themeGalleryUrl + "/" + strThemeFolder));
			List<ThmxTheme> themesFromFolder = ThmxTheme.GetThemesFromFolder(site.RootWeb, text);
			themesFromFolder.Sort((ThmxTheme x, ThmxTheme y) => string.Compare(x.Name, y.Name, StringComparison.CurrentCultureIgnoreCase));
			return themesFromFolder.AsReadOnly();
		}

		// Token: 0x060151BF RID: 86463 RVA: 0x00821A38 File Offset: 0x0081FC38
		private static List<ThmxTheme> GetThemesFromFolder(SPWeb themesWeb, string folderUrl)
		{
			List<ThmxTheme> list = null;
			SPFolder folder = themesWeb.GetFolder(folderUrl);
			if (folder.Exists)
			{
				list = new List<ThmxTheme>(folder.Files.Count);
				using (IEnumerator enumerator = folder.Files.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						SPFile spfile = (SPFile)obj;
						if (!spfile.ServerRelativeUrl.EndsWith(".thmx", StringComparison.OrdinalIgnoreCase))
						{
							if (!spfile.ServerRelativeUrl.EndsWith(".spthmx", StringComparison.OrdinalIgnoreCase))
							{
								continue;
							}
						}
						try
						{
							ThmxTheme thmxTheme = ThmxTheme.Open(spfile, true, FileMode.Open, FileAccess.Read);
							list.Add(thmxTheme);
						}
						catch (SPException ex)
						{
							ULS.SendTraceTag(926312054U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to open theme file at: {0}, message: {1}.", new object[] { spfile.ServerRelativeUrl, ex.Message });
						}
					}
					return list;
				}
			}
			throw new ArgumentException("Unable to find an SPFolder at folderUrl: " + folderUrl);
		}

		// Token: 0x170064CC RID: 25804
		// (get) Token: 0x060151C0 RID: 86464 RVA: 0x00821B4C File Offset: 0x0081FD4C
		private static bool UsePath
		{
			get
			{
				return SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ThmxTheme.s_supportPoundPercent, "11/30/2016", "Support PoundPercent for Theming");
			}
		}

		// Token: 0x060151C1 RID: 86465 RVA: 0x00821B64 File Offset: 0x0081FD64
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
			SPWeb spweb = null;
			try
			{
				if (ThmxTheme.UsePath)
				{
					SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(text);
					spweb = web.Site.OpenWeb(spresourcePath, false);
					if (spweb.GetFile(spresourcePath).Exists)
					{
						return text;
					}
				}
				else
				{
					spweb = web.Site.OpenWeb(text, false);
					if (spweb.GetFile(text).Exists)
					{
						return text;
					}
				}
			}
			finally
			{
				if (spweb != null)
				{
					spweb.Close();
				}
			}
			return null;
		}

		// Token: 0x060151C2 RID: 86466 RVA: 0x00821C7C File Offset: 0x0081FE7C
		public static void SetThemeUrlForWeb(SPWeb web, string themeUrl, bool shareGenerated)
		{
			ThemingSecurity.ElevatePrivileges(web, delegate(SPWeb elevatedWeb, SPSite elevatedSite)
			{
				ThmxTheme thmxTheme = null;
				try
				{
					if (!string.IsNullOrEmpty(themeUrl))
					{
						thmxTheme = ThmxTheme.Open(elevatedWeb.Site, themeUrl);
						thmxTheme.ApplyTo(elevatedWeb, shareGenerated);
					}
					else
					{
						bool flag = !ThmxTheme.IsThemeShared(elevatedWeb);
						ThmxTheme.RemoveThemeFromWeb(elevatedWeb, flag);
					}
				}
				finally
				{
					if (thmxTheme != null)
					{
						thmxTheme.Close();
					}
				}
			});
		}

		// Token: 0x060151C3 RID: 86467 RVA: 0x00821D24 File Offset: 0x0081FF24
		public static void SetThemeUrlForWeb(SPWeb web, SPResourcePath themePath, bool shareGenerated)
		{
			ThemingSecurity.ElevatePrivileges(web, delegate(SPWeb elevatedWeb, SPSite elevatedSite)
			{
				ThmxTheme thmxTheme = null;
				try
				{
					if (!SPResourcePath.IsNullOrEmpty(themePath))
					{
						thmxTheme = ThmxTheme.Open(elevatedWeb.Site, themePath);
						thmxTheme.ApplyTo(elevatedWeb, shareGenerated);
					}
					else
					{
						bool flag = !ThmxTheme.IsThemeShared(elevatedWeb);
						ThmxTheme.RemoveThemeFromWeb(elevatedWeb, flag);
					}
				}
				finally
				{
					if (thmxTheme != null)
					{
						thmxTheme.Close();
					}
				}
			});
		}

		// Token: 0x060151C4 RID: 86468 RVA: 0x00821D57 File Offset: 0x0081FF57
		public static bool IsThemeShared(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			return web.ThemedCssFolderUrl != null && ThmxTheme.IsThemeShared(web, web.ThemedCssFolderUrl);
		}

		// Token: 0x060151C5 RID: 86469 RVA: 0x00821D80 File Offset: 0x0081FF80
		internal static bool IsThemeShared(SPWeb web, string themedCssFolderUrl)
		{
			string text = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, "_themes");
			return !themedCssFolderUrl.StartsWith(text, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x060151C6 RID: 86470 RVA: 0x00821DF4 File Offset: 0x0081FFF4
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
				elevatedWeb.ClientTag += 1;
				elevatedWeb.Update();
				if (deleteFiles)
				{
					ThmxTheme.DeleteThemeFiles(elevatedWeb, themedCssFolderUrl);
				}
			});
		}

		// Token: 0x060151C7 RID: 86471 RVA: 0x00821E2E File Offset: 0x0082002E
		public static void SetThemeUrlForWeb(SPWeb web, string themeUrl)
		{
			ThmxTheme.SetThemeUrlForWeb(web, themeUrl, true);
		}

		// Token: 0x170064CD RID: 25805
		// (get) Token: 0x060151C8 RID: 86472 RVA: 0x00821E38 File Offset: 0x00820038
		internal static string LayoutsLocalizedImagesPath
		{
			get
			{
				return "template\\layouts\\" + Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture) + "\\images";
			}
		}

		// Token: 0x060151C9 RID: 86473 RVA: 0x00821E70 File Offset: 0x00820070
		internal static string GetThemeGalleryUrl(SPSite site)
		{
			return SPUtility.UrlFromPrefixedUrlCore("~sitecollection/_catalogs/theme", null, site.ServerRelativeUrl);
		}

		// Token: 0x060151CA RID: 86474 RVA: 0x00821E84 File Offset: 0x00820084
		internal static string GetThemedStylesFolderRootUrl(bool shareGenerated, SPWeb web)
		{
			string text;
			string text2;
			if (shareGenerated)
			{
				text = ThmxTheme.GetThemeGalleryUrl(web.Site);
				text2 = "Themed";
			}
			else
			{
				text = web.ServerRelativeUrl;
				text2 = "_themes";
			}
			return SPUrlUtility.CombineUrl(text, text2);
		}

		// Token: 0x060151CB RID: 86475 RVA: 0x00821EC0 File Offset: 0x008200C0
		internal static string GetThemedStylesFolderUrl(bool shareGenerated, SPWeb web, string themeUrl)
		{
			string text;
			if (shareGenerated)
			{
				text = ThmxTheme.GetUniqueNameFromUrl(themeUrl, null, false, false, new bool?(web.Site.CompatibilityLevel >= 15));
			}
			else
			{
				text = web.ClientTag.ToString(CultureInfo.InvariantCulture);
			}
			return SPUrlUtility.CombineUrl(ThmxTheme.GetThemedStylesFolderRootUrl(shareGenerated, web), text);
		}

		// Token: 0x060151CC RID: 86476 RVA: 0x00821F18 File Offset: 0x00820118
		internal static SPFolder GetThemedStylesFolder(bool shareGenerated, SPWeb web, string themeUrl, string stylesFolderUrl)
		{
			SPFolder spfolder = null;
			string text = stylesFolderUrl ?? ThmxTheme.GetThemedStylesFolderUrl(shareGenerated, web, themeUrl);
			SPFolder spfolder2;
			if (shareGenerated)
			{
				SPWeb rootWeb = web.Site.RootWeb;
				spfolder2 = rootWeb.GetFolder(text);
				if (!spfolder2.Exists)
				{
					if (ThmxTheme.UsePath)
					{
						spfolder = rootWeb.GetFolder(SPResourcePath.FromDecodedUrl(SPUrlUtility.CombineUrl(ThmxTheme.GetThemeGalleryUrl(web.Site), "Themed")));
					}
					else
					{
						spfolder = rootWeb.GetFolder(SPUrlUtility.CombineUrl(ThmxTheme.GetThemeGalleryUrl(web.Site), "Themed"));
					}
					if (!spfolder.Exists)
					{
						SPFolder folder = rootWeb.GetFolder(ThmxTheme.GetThemeGalleryUrl(web.Site));
						if (!folder.Exists)
						{
							throw new SPException("Unable to fetch Theme Gallery root folder at: " + ThmxTheme.GetThemeGalleryUrl(web.Site));
						}
						spfolder = folder.SubFolders.Add("Themed");
					}
				}
			}
			else
			{
				spfolder2 = web.GetFolder(text);
				if (!spfolder2.Exists)
				{
					spfolder = web.GetFolder("_themes");
					if (!spfolder.Exists)
					{
						spfolder = web.RootFolder.SubFolders.Add("_themes");
					}
				}
			}
			if (!spfolder2.Exists)
			{
				spfolder2 = spfolder.SubFolders.Add(text);
			}
			return spfolder2;
		}

		// Token: 0x060151CD RID: 86477 RVA: 0x00822200 File Offset: 0x00820400
		internal static IEnumerable<string> GetThemableCssFilesFileSystem(string directoryPath, string searchPattern = "*.css")
		{
			foreach (string s in Directory.GetFiles(directoryPath, searchPattern, SearchOption.AllDirectories))
			{
				FileInfo fi = new FileInfo(s);
				if (ThemingUtils.ValidateFileSize(fi.Length, ThemingFileType.CSSFile, s, false))
				{
					yield return s;
				}
			}
			yield break;
		}

		// Token: 0x060151CE RID: 86478 RVA: 0x008226A8 File Offset: 0x008208A8
		internal static IEnumerable<KeyValuePair<string, byte[]>> GetThemableCssFilesDatabase(SPFolder folder)
		{
			foreach (object obj in folder.Files)
			{
				SPFile file = (SPFile)obj;
				if (file.ServerRelativeUrl.EndsWith(".css", StringComparison.OrdinalIgnoreCase))
				{
					KeyValuePair<string, byte[]>? ret = null;
					try
					{
						using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(file.FullUrl))
						{
							ULS.SendTraceTag(19736320U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Audit Noise Suppression for Theme css files. filename: {0}", new object[] { file.ServerRelativeUrl });
							if (file.Level == SPFileLevel.Published)
							{
								if (ThemingUtils.ValidateFileSize(file.Length, ThemingFileType.CSSFile, file.ServerRelativeUrl, false))
								{
									ret = new KeyValuePair<string, byte[]>?(new KeyValuePair<string, byte[]>(file.ServerRelativeUrl, file.OpenBinary()));
								}
							}
							else
							{
								SPFileVersionCollection versionsForLevel = file.GetVersionsForLevel(SPFileLevel.Published);
								if (versionsForLevel.Count == 0)
								{
									continue;
								}
								SPFileVersion spfileVersion = versionsForLevel[versionsForLevel.Count - 1];
								if (ThemingUtils.ValidateFileSize(spfileVersion.Length, ThemingFileType.CSSFile, file.ServerRelativeUrl, false))
								{
									ret = new KeyValuePair<string, byte[]>?(new KeyValuePair<string, byte[]>(file.ServerRelativeUrl, spfileVersion.OpenBinary()));
								}
							}
						}
					}
					catch
					{
						continue;
					}
					if (ret != null)
					{
						yield return ret.Value;
					}
				}
			}
			foreach (object obj2 in folder.SubFolders)
			{
				SPFolder subFolder = (SPFolder)obj2;
				foreach (KeyValuePair<string, byte[]> cssFile in ThmxTheme.GetThemableCssFilesDatabase(subFolder))
				{
					yield return cssFile;
				}
			}
			yield break;
		}

		// Token: 0x060151CF RID: 86479 RVA: 0x008226C8 File Offset: 0x008208C8
		internal static string GetStyleLibraryHashKey(string filename)
		{
			int num = filename.IndexOf("Style Library/", StringComparison.OrdinalIgnoreCase);
			if (num > 0)
			{
				return filename.Substring(num + "Style Library/".Length);
			}
			return filename;
		}

		// Token: 0x060151D0 RID: 86480 RVA: 0x008226FA File Offset: 0x008208FA
		public static string GetThemedCssUrl(string cssUrl, string themedCssFolderUrl)
		{
			return SPUrlUtility.CombineUrl(themedCssFolderUrl, ThmxTheme.GetUniqueNameFromUrl(cssUrl, null, true, true));
		}

		// Token: 0x060151D1 RID: 86481 RVA: 0x0082270C File Offset: 0x0082090C
		public static string GetThemedCssUrlForEncodedUrl(string encodedCssUrl, string themedCssFolderUrl)
		{
			string styleLibraryHashKey = ThmxTheme.GetStyleLibraryHashKey(SPHttpUtility.UrlPathDecode(encodedCssUrl, true));
			return ThmxTheme.GetThemedCssUrl(styleLibraryHashKey, themedCssFolderUrl);
		}

		// Token: 0x060151D2 RID: 86482 RVA: 0x00822730 File Offset: 0x00820930
		internal static string GetUniqueNameFromUrl(string url, bool maintainExtension)
		{
			return ThmxTheme.GetUniqueNameFromUrl(url, null, maintainExtension, false, null);
		}

		// Token: 0x060151D3 RID: 86483 RVA: 0x00822750 File Offset: 0x00820950
		internal static string GetUniqueNameFromUrl(string url, string extraHashMaterial, bool maintainExtension, bool useFileName)
		{
			return ThmxTheme.GetUniqueNameFromUrl(url, extraHashMaterial, maintainExtension, useFileName, null);
		}

		// Token: 0x060151D4 RID: 86484 RVA: 0x00822770 File Offset: 0x00820970
		internal static string GetUniqueNameFromUrl(string url, string extraHashMaterial, bool maintainExtension, bool useFileName, bool? isCompatibilityLevel15Up)
		{
			string text = SPUtility.GetUrlFileName(url);
			if (maintainExtension && (isCompatibilityLevel15Up == null || isCompatibilityLevel15Up.Value))
			{
				text = ThemingUtils.MaybeUpdateFileNameForThemedExtension(text);
			}
			int num = (maintainExtension ? text.LastIndexOf('.') : text.Length);
			if (!string.IsNullOrEmpty(SPUtility.SideBySideToken))
			{
				url = url.Replace("/" + SPUtility.SideBySideToken + "/", "/");
			}
			string text2 = url.ToUpperInvariant().Replace("THEMABLE/", string.Empty) + ((extraHashMaterial != null) ? extraHashMaterial : string.Empty);
			uint hashCode = (uint)text2.GetHashCode();
			if (useFileName)
			{
				return text.Insert(num, "-" + hashCode.ToString("X", CultureInfo.InvariantCulture));
			}
			return hashCode.ToString("X", CultureInfo.InvariantCulture);
		}

		// Token: 0x060151D5 RID: 86485 RVA: 0x00822848 File Offset: 0x00820A48
		public static string GetThemedCssReference(string canonicalCssReference, bool? enableTheming)
		{
			bool flag = true;
			SPContext spcontext = SPContext.Current;
			if (spcontext != null)
			{
				flag = ThmxTheme.IsThemeShared(spcontext.Web) || spcontext.Web.DoesUserHavePermissions(SPBasePermissions.OpenItems | SPBasePermissions.Open) || DeltaPage.IsStartPage;
			}
			if (!string.IsNullOrEmpty(canonicalCssReference) && flag && (enableTheming ?? false))
			{
				string text = null;
				string text2 = null;
				SPUtility.ResolveThemeOverrideAndShareGenerated(out text, out text2);
				bool flag2 = string.IsNullOrEmpty(text2) || text2.Equals("TRUE", StringComparison.OrdinalIgnoreCase);
				bool flag3 = false;
				string text3;
				if (!string.IsNullOrEmpty(text))
				{
					if (text.Equals("none", StringComparison.OrdinalIgnoreCase))
					{
						return canonicalCssReference;
					}
					if (SPContext.Current == null || SPContext.Current.Site == null || SPContext.Current.Site.CompatibilityLevel >= 15)
					{
						text3 = text;
					}
					else
					{
						text3 = ThmxTheme.GetThemedStylesFolderUrl(flag2, SPContext.Current.Web, text);
					}
					flag3 = true;
				}
				else
				{
					text3 = SPContext.Current.Web.ThemedCssFolderUrl;
				}
				if (!string.IsNullOrEmpty(text3))
				{
					int num;
					if ((num = canonicalCssReference.IndexOf('?')) < 0)
					{
						num = canonicalCssReference.Length;
					}
					string text4 = canonicalCssReference.Substring(0, num);
					string text5 = (flag3 ? string.Empty : ("?ctag=" + SPContext.Current.Web.ClientTag));
					return ThmxTheme.GetThemedCssUrlForEncodedUrl(text4, text3) + text5;
				}
			}
			return canonicalCssReference;
		}

		// Token: 0x170064CE RID: 25806
		// (get) Token: 0x060151D6 RID: 86486 RVA: 0x008229B8 File Offset: 0x00820BB8
		public Uri BackgroundImageUri
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0400DBB7 RID: 56247
		internal const string ThemeManagerUri = "/theme/theme/themeManager.xml";

		// Token: 0x0400DBB8 RID: 56248
		internal const string ThemeManagerContentType = "application/vnd.openxmlformats-officedocument.themeManager+xml";

		// Token: 0x0400DBB9 RID: 56249
		internal const string ThemeContentType = "application/vnd.openxmlformats-officedocument.theme+xml";

		// Token: 0x0400DBBA RID: 56250
		internal const string ThemeRelationshipType = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/theme";

		// Token: 0x0400DBBB RID: 56251
		internal const string SPThemeContentType = "application/vnd.openxmlformats-officedocument.sptheme+xml";

		// Token: 0x0400DBBC RID: 56252
		internal const string DrawingMLNamespace = "http://schemas.openxmlformats.org/drawingml/2006/main";

		// Token: 0x0400DBBD RID: 56253
		internal const string ThemeBorderWidthXPath = "/dml:borderScheme/dml:borderWidth";

		// Token: 0x0400DBBE RID: 56254
		internal const string ThemeBorderRadiusXPath = "/dml:borderScheme/dml:borderRadius";

		// Token: 0x0400DBBF RID: 56255
		internal const string ThemeElementsXPath = "./dml:theme/dml:themeElements";

		// Token: 0x0400DBC0 RID: 56256
		internal const string DarkColor1LocalName = "dk1";

		// Token: 0x0400DBC1 RID: 56257
		internal const string DarkColor2LocalName = "dk2";

		// Token: 0x0400DBC2 RID: 56258
		internal const string LightColor1LocalName = "lt1";

		// Token: 0x0400DBC3 RID: 56259
		internal const string LightColor2LocalName = "lt2";

		// Token: 0x0400DBC4 RID: 56260
		internal const string AccentColor1LocalName = "accent1";

		// Token: 0x0400DBC5 RID: 56261
		internal const string AccentColor2LocalName = "accent2";

		// Token: 0x0400DBC6 RID: 56262
		internal const string AccentColor3LocalName = "accent3";

		// Token: 0x0400DBC7 RID: 56263
		internal const string AccentColor4LocalName = "accent4";

		// Token: 0x0400DBC8 RID: 56264
		internal const string AccentColor5LocalName = "accent5";

		// Token: 0x0400DBC9 RID: 56265
		internal const string AccentColor6LocalName = "accent6";

		// Token: 0x0400DBCA RID: 56266
		internal const string HyperlinkColorLocalName = "hlink";

		// Token: 0x0400DBCB RID: 56267
		internal const string FollowedHyperlinkColorLocalName = "folHlink";

		// Token: 0x0400DBCC RID: 56268
		private const int MaxImageSize = 1048576;

		// Token: 0x0400DBCD RID: 56269
		private const string NameXPath = "./dml:theme/@name";

		// Token: 0x0400DBCE RID: 56270
		internal const string ThemeUrlKey = "SourceThemeUrl";

		// Token: 0x0400DBCF RID: 56271
		private const string ThemeGalleryUrl = "~sitecollection/_catalogs/theme";

		// Token: 0x0400DBD0 RID: 56272
		internal const string LayoutsImagesPath = "template\\images";

		// Token: 0x0400DBD1 RID: 56273
		private const string ThemedStylesRootFolderName = "Themed";

		// Token: 0x0400DBD2 RID: 56274
		internal const string WebThemedStylesUrl = "_themes";

		// Token: 0x0400DBD3 RID: 56275
		private const string ThmxCopyFile = "theme.thmx";

		// Token: 0x0400DBD4 RID: 56276
		private const string ThmxTempFile = "temp-{0}.spthmx";

		// Token: 0x0400DBD5 RID: 56277
		private const string DatabaseLocation = "Style Library/";

		// Token: 0x0400DBD6 RID: 56278
		private Package m_thmxPackage;

		// Token: 0x0400DBD7 RID: 56279
		private PackagePart m_themePart;

		// Token: 0x0400DBD8 RID: 56280
		private XmlDocument m_themeDocument;

		// Token: 0x0400DBD9 RID: 56281
		private XPathNavigator m_navigator;

		// Token: 0x0400DBDA RID: 56282
		private XmlNamespaceManager m_namespaces;

		// Token: 0x0400DBDB RID: 56283
		private Dictionary<string, ThemeColor> m_colors;

		// Token: 0x0400DBDC RID: 56284
		private ThemeFont m_majorFont;

		// Token: 0x0400DBDD RID: 56285
		private ThemeFont m_minorFont;

		// Token: 0x0400DBDE RID: 56286
		private SPFile m_themeFile;

		// Token: 0x0400DBDF RID: 56287
		private Stream m_themeFileStream;

		// Token: 0x0400DBE0 RID: 56288
		private bool? m_IsInverted = null;

		// Token: 0x0400DBE1 RID: 56289
		private static readonly Guid s_supportPoundPercent = new Guid("40830F58-1888-4A7F-87E2-318D758CAA19");
	}
}
