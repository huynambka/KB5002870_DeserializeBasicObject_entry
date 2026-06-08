using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020021EA RID: 8682
	internal static class ThemingUtils
	{
		// Token: 0x060154D7 RID: 87255 RVA: 0x008350CC File Offset: 0x008332CC
		internal static string MaybeUpdateFileNameForThemedExtension(string fileName)
		{
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				return fileName;
			}
			string text = null;
			try
			{
				text = Path.GetExtension(fileName);
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(2131208U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Couldn't get extension for file {0} due to invalid characters in the file name. File will be generated using its normal extension.", new object[] { fileName });
			}
			if (!string.IsNullOrEmpty(text))
			{
				text = text.TrimStart(new char[] { '.' });
				if (ThemingUtils.ThemedExtensionMap.ContainsKey(text))
				{
					return Path.ChangeExtension(fileName, ThemingUtils.ThemedExtensionMap[text]);
				}
			}
			return fileName;
		}

		// Token: 0x060154D8 RID: 87256 RVA: 0x00835160 File Offset: 0x00833360
		internal static bool ValidateFileSize(long size, ThemingFileType type, string filename, bool throwException)
		{
			if (type == ThemingFileType.BackgroundImage)
			{
				string text = SPUtility.GetUrlLeafExtension(filename);
				text = ((text == null) ? null : text.ToUpperInvariant());
				string text2;
				if ((text2 = text) != null && (text2 == "JPG" || text2 == "JPEG" || text2 == "BMP" || text2 == "THEMEDJPG" || text2 == "THEMEDBMP"))
				{
					return true;
				}
			}
			long num = 262144L;
			switch (type)
			{
			case ThemingFileType.CSSFile:
				num = 1048576L;
				break;
			case ThemingFileType.Image:
				num = 524288L;
				break;
			case ThemingFileType.BackgroundImage:
				num = 153600L;
				break;
			}
			if (size <= num)
			{
				return true;
			}
			string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "ThemableFileMaximumSizeExceeded", new object[] { filename, num });
			ULS.SendTraceTag(1681485616U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, @string);
			if (throwException)
			{
				throw new SPException(@string);
			}
			return false;
		}

		// Token: 0x060154D9 RID: 87257 RVA: 0x00835254 File Offset: 0x00833454
		internal static string GetDesignDataUrlScript(SPWeb web, StateBag overrideThemesProperties)
		{
			SPList catalog = web.GetCatalog(SPListTemplateType.DesignCatalog);
			SPList catalog2 = web.GetCatalog(SPListTemplateType.MasterPageCatalog);
			SPList catalog3 = web.Site.GetCatalog(SPListTemplateType.ThemeCatalog);
			int num = ThemingUtils.GenerateHashCode(catalog, catalog2, catalog3);
			int lcid = Thread.CurrentThread.CurrentUICulture.LCID;
			string text = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "designdata.ashx"));
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "?hashcode={0}&lcid={1}", new object[] { num, lcid });
			object obj = overrideThemesProperties["__OverrideThemesLocation"];
			string text2 = overrideThemesProperties["__NewThemesLocation"] as string;
			if (obj != null && text2 != null && (bool)obj && !string.IsNullOrEmpty(text2))
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&{0}={1}&{2}={3}", new object[]
				{
					"__OverrideThemesLocation",
					(bool)obj,
					"__NewThemesLocation",
					SPHttpUtility.UrlKeyValueEncode(text2)
				});
			}
			return "\r\n                function GetDesignDataHashUrl()\r\n                {\r\n                    return '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(text, true)) + stringBuilder.ToString() + "';\r\n                }\r\n            ";
		}

		// Token: 0x060154DA RID: 87258 RVA: 0x00835398 File Offset: 0x00833598
		private static int GenerateHashCode(SPList list1, SPList list2, SPList list3)
		{
			DateTime dateTime = ((list1 == null) ? DateTime.MinValue : list1.LastItemModifiedDate);
			DateTime dateTime2 = ((list2 == null) ? DateTime.MinValue : list2.LastItemModifiedDate);
			DateTime dateTime3 = ((list3 == null) ? DateTime.MinValue : list3.LastItemModifiedDate);
			DateTime dateTime4 = ((DateTime.Compare(dateTime, dateTime2) > 0) ? dateTime : dateTime2);
			return ((DateTime.Compare(dateTime4, dateTime3) > 0) ? dateTime4 : dateTime3).GetHashCode();
		}

		// Token: 0x060154DB RID: 87259 RVA: 0x00835404 File Offset: 0x00833604
		internal static void HideRibbonForPage(Page page)
		{
			SPRibbon current = SPRibbon.GetCurrent(page);
			if (current != null)
			{
				current.CommandUIVisible = false;
			}
		}

		// Token: 0x060154DC RID: 87260 RVA: 0x00835424 File Offset: 0x00833624
		private static string NormalizeLayoutsUrlToServerRelative(string strUrl)
		{
			if (strUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				int num = strUrl.IndexOf("/" + SPUtility.ContextLayoutsFolder + "/", StringComparison.OrdinalIgnoreCase);
				if (num > 0)
				{
					strUrl = strUrl.Substring(num);
				}
			}
			return strUrl;
		}

		// Token: 0x060154DD RID: 87261 RVA: 0x0083546C File Offset: 0x0083366C
		internal static Stream OpenImage(string imageUrl, SPFolder themeOutputFolder, ThemingFileType type)
		{
			if (imageUrl == null)
			{
				throw new ArgumentNullException("imageUrl");
			}
			if (type == ThemingFileType.CSSFile)
			{
				throw new ArgumentException("ThemingFileType.CSSFile is not a valid type for this method.", "type");
			}
			string text = "/" + SPUtility.ContextLayoutsFolder + "/";
			if (!SPKillSwitch.IsActivated(ThemingUtils.s_siteRelativeLayoutsFoldersInThemingUtilsOpenImage, "3/26/2016", "handleSiteRelativeLayoutsUrlsInThemingImages"))
			{
				imageUrl = ThemingUtils.NormalizeLayoutsUrlToServerRelative(imageUrl);
			}
			if (imageUrl.StartsWith(text, StringComparison.OrdinalIgnoreCase))
			{
				string contextImagesRoot = SPUtility.ContextImagesRoot;
				string text2;
				if (imageUrl.StartsWith(contextImagesRoot, StringComparison.OrdinalIgnoreCase))
				{
					text2 = SPUtility.GetCurrentGenericSetupPath(Path.Combine("template\\images", imageUrl.Substring(contextImagesRoot.Length).Replace('/', '\\')));
				}
				else
				{
					string localizedContextImagesRoot = SPUtility.LocalizedContextImagesRoot;
					if (imageUrl.StartsWith(localizedContextImagesRoot, StringComparison.OrdinalIgnoreCase))
					{
						text2 = SPUtility.GetCurrentGenericSetupPath(Path.Combine(ThmxTheme.LayoutsLocalizedImagesPath, imageUrl.Substring(localizedContextImagesRoot.Length).Replace('/', '\\')));
					}
					else
					{
						text2 = SPUtility.GetCurrentGenericSetupPath(Path.Combine("Template\\layouts", imageUrl.Substring(text.Length).Replace('/', '\\')));
					}
				}
				if (!string.IsNullOrEmpty(text2))
				{
					FileInfo fileInfo = new FileInfo(text2);
					ThemingUtils.ValidateFileSize(fileInfo.Length, type, text2, true);
					return File.Open(text2, FileMode.Open, FileAccess.Read, FileShare.Read);
				}
			}
			else
			{
				if (themeOutputFolder == null)
				{
					throw new ArgumentNullException("themeOutputFolder");
				}
				bool flag = SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ThemingUtils.s_supportPoundPercent, "11/30/2016", "Support PoundPercent for Theming");
				SPFile spfile = null;
				if (flag)
				{
					SPResourcePath spresourcePath = SPResourcePath.FromDecodedUrl(SPHttpUtility.UrlPathDecode(imageUrl, false));
					spfile = themeOutputFolder.ParentWeb.Site.RootWeb.GetFile(spresourcePath);
					if (spfile.Exists)
					{
						goto IL_0204;
					}
					using (SPWeb spweb = themeOutputFolder.ParentWeb.Site.OpenWeb(spresourcePath, false))
					{
						spfile = spweb.GetFile(imageUrl);
						goto IL_0204;
					}
				}
				spfile = themeOutputFolder.ParentWeb.Site.RootWeb.GetFile(imageUrl);
				if (!spfile.Exists)
				{
					imageUrl = SPHttpUtility.UrlPathDecode(imageUrl, true);
					using (SPWeb spweb2 = themeOutputFolder.ParentWeb.Site.OpenWeb(imageUrl, false))
					{
						spfile = spweb2.GetFile(imageUrl);
					}
				}
				IL_0204:
				if (spfile != null && spfile.Exists)
				{
					ThemingUtils.ValidateFileSize(spfile.Length, type, imageUrl, true);
					return spfile.OpenBinaryStream();
				}
			}
			return null;
		}

		// Token: 0x060154DE RID: 87262 RVA: 0x008356C0 File Offset: 0x008338C0
		internal static bool UseClientSideTheming(SPWeb web)
		{
			return ThemingUtils.IsFlightedFeatureEnabled(ExpFeatureId.ClientSideTheming) || ThemingUtils.IsFlightedFeatureEnabled(ExpFeatureId.ClientSideThemingOnRails) || ThemingUtils.IsModernSiteForClientSideTheming(web);
		}

		// Token: 0x060154DF RID: 87263 RVA: 0x008356DF File Offset: 0x008338DF
		internal static bool UseClientSideThemingWithoutProcessingFiles(SPWeb web)
		{
			return ThemingUtils.IsModernSiteForClientSideTheming(web) || (!ThemingUtils.isClientSideThemingOptOutFeatureActive(web) && ThemingUtils.UseClientSideTheming(web) && (ThemingUtils.IsFlightedFeatureEnabled(ExpFeatureId.ClientSideThemingLessDB) || ThemingUtils.IsFlightedFeatureEnabled(ExpFeatureId.ClientSideThemingLessDBOnRails)));
		}

		// Token: 0x060154E0 RID: 87264 RVA: 0x00835714 File Offset: 0x00833914
		internal static bool DetectMissingThemedCss(SPWeb web)
		{
			return ThemingUtils.isClientSideThemingOptOutFeatureActive(web) || ((ThemingUtils.IsFlightedFeatureEnabled(ExpFeatureId.ClientSideThemingLessDB) || ThemingUtils.IsFlightedFeatureEnabled(ExpFeatureId.ClientSideThemingLessDBOnRails)) && !ThemingUtils.IsFlightedFeatureEnabled(ExpFeatureId.ClientSideTheming) && !ThemingUtils.IsFlightedFeatureEnabled(ExpFeatureId.ClientSideThemingOnRails));
		}

		// Token: 0x060154E1 RID: 87265 RVA: 0x0083574D File Offset: 0x0083394D
		private static bool isClientSideThemingOptOutFeatureActive(SPWeb web)
		{
			return SPKillSwitch.IsActivated(ThemingUtils.CLIENTSIDETHEMINGOPTOUTKILLSWITCH, "03/10/2018", "ClientSideThemingOptOutFeatureKillswitch") || web.Site.Features[ThemingUtils.CLIENTSIDETHEMING_OPTOUT_FEATURE_GUID] != null;
		}

		// Token: 0x060154E2 RID: 87266 RVA: 0x00835784 File Offset: 0x00833984
		private static bool IsFlightedFeatureEnabled(ExpFeatureId featureId)
		{
			bool flag = false;
			if (SPContext.Current != null && SPUtility.IsCompatibilityLevel15Up && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, featureId))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x060154E3 RID: 87267 RVA: 0x008357B4 File Offset: 0x008339B4
		private static bool IsModernSiteForClientSideTheming(SPWeb web)
		{
			bool flag = false;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ClientSideThemingForModernSites) || ThemingUtils.IsFlightedFeatureEnabled(ExpFeatureId.ClientSideThemingForModernSites))
			{
				if (web == null && SPContext.Current != null)
				{
					web = SPContext.Current.Web;
				}
				flag = web != null && (web.WebTemplateId == 64 || web.WebTemplateId == 68 || (web.WebTemplateId == 1 && web.DoesUserHavePermissions(SPBasePermissions.Open) && web.Configuration == 3));
			}
			return flag;
		}

		// Token: 0x0400DD5C RID: 56668
		private const long MAXIMUM_FILESIZE_CSS = 1048576L;

		// Token: 0x0400DD5D RID: 56669
		private const long MAXIMUM_FILESIZE_IMAGE = 524288L;

		// Token: 0x0400DD5E RID: 56670
		private const long MAXIMUM_FILESIZE_GENERAL = 262144L;

		// Token: 0x0400DD5F RID: 56671
		internal const long MAXIMUM_FILESIZE_BACKGROUNDIMAGE = 153600L;

		// Token: 0x0400DD60 RID: 56672
		internal const string ImagePickerTempFolderListRelativeUrl = "Images";

		// Token: 0x0400DD61 RID: 56673
		internal const string KEY_PreviewThemedCssFolderUrl = "DesignPreviewThemedCssFolderUrl";

		// Token: 0x0400DD62 RID: 56674
		internal const string KEY_PreviewLayoutUrl = "DesignPreviewLayoutUrl";

		// Token: 0x0400DD63 RID: 56675
		internal const string SharePointNamespace = "http://schemas.microsoft.com/sharepoint/";

		// Token: 0x0400DD64 RID: 56676
		internal const string ThemeOverrideKey = "ThemeOverride";

		// Token: 0x0400DD65 RID: 56677
		internal const string ThemeOverrideNone = "none";

		// Token: 0x0400DD66 RID: 56678
		internal const SPBasePermissions DesignRightsRequired = SPBasePermissions.ViewListItems | SPBasePermissions.OpenItems | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.ApplyThemeAndBorder | SPBasePermissions.ApplyStyleSheets;

		// Token: 0x0400DD67 RID: 56679
		private static readonly Guid CLIENTSIDETHEMING_OPTOUT_FEATURE_GUID = new Guid("5138468E-3D76-4F72-9DE4-E029F1245A7B");

		// Token: 0x0400DD68 RID: 56680
		private static readonly Dictionary<string, string> ThemedExtensionMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			{ "css", "themedcss" },
			{ "bmp", "themedbmp" },
			{ "jpg", "themedjpg" },
			{ "jpeg", "themedjpg" },
			{ "png", "themedpng" },
			{ "gif", "themedgif" }
		};

		// Token: 0x0400DD69 RID: 56681
		private static readonly Guid s_siteRelativeLayoutsFoldersInThemingUtilsOpenImage = new Guid("A294DC4D-9826-423B-A869-775125904FBC");

		// Token: 0x0400DD6A RID: 56682
		private static readonly Guid s_supportPoundPercent = new Guid("301DAE63-4532-421A-BF02-4E744FE9B469");

		// Token: 0x0400DD6B RID: 56683
		private static Guid CLIENTSIDETHEMINGOPTOUTKILLSWITCH = new Guid("DDBF45B2-DC56-4133-936D-D7557CC59F93");
	}
}
