using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using AngleSharp;
using AngleSharp.Dom;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Dom.Html;
using AngleSharp.Html;
using AngleSharp.Parser.Html;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.CodeBehind;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class TemplateRedirectionPage : PublishingCachablePage, IHttpHandler
{
	private class DummyPageHandlerFactory : PageHandlerFactory
	{
	}

	private struct ExceptionPropertiesInPublishing
	{
		public readonly uint DefaultUlsTag;

		public readonly uint DefaultReliabilityTag;

		public readonly uint ExtendedUlsTag;

		public readonly uint ExtendedReliabilityTag;

		public readonly bool IsExpectedDefault;

		public readonly string CheckedMessage;

		public ExceptionPropertiesInPublishing(uint defaultReliabilityTag, uint defaultUlsTag, uint extendedRliabilityTag, uint extendedUlsTag, bool isExpectedDefault = false, string checkedMessage = "")
		{
			DefaultReliabilityTag = defaultReliabilityTag;
			DefaultUlsTag = defaultUlsTag;
			ExtendedReliabilityTag = extendedRliabilityTag;
			ExtendedUlsTag = extendedUlsTag;
			IsExpectedDefault = isExpectedDefault;
			CheckedMessage = checkedMessage;
		}
	}

	public const string TemplatePageUrlToken = "~TemplatePageUrl";

	internal const string CustomMasterUrlToken = "~masterurl/custom.master";

	private const string ThreadAbortMessage = "Thread was being aborted.";

	internal const string AppliedPageLayoutsAssociatedCtKey = "AppliedPageLayoutsAssociatedCt";

	private const string PageLayoutViewFields = "<FieldRef Name='PublishingAssociatedContentType'/><FieldRef Name='Title'/>";

	private static string infiniteLoopErrorMsg = "ProcessRequest is falling into infinite loop";

	private string masterPageFile;

	private IHttpHandler handler;

	internal Dictionary<string, object> htmlParserErrorCodeCounts = new Dictionary<string, object>();

	private string templateRedirectionUrl;

	private static readonly Dictionary<string, ExceptionPropertiesInPublishing> ExceptionDictionary = new Dictionary<string, ExceptionPropertiesInPublishing>
	{
		{
			"Microsoft.Office.Server.UserProfiles.PartitionNotFoundException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909272u), TaggingUtilities.ReserveTag(17909273u), TaggingUtilities.ReserveTag(18358875u), TaggingUtilities.ReserveTag(18358876u), isExpectedDefault: true)
		},
		{
			"Microsoft.Office.Server.UserProfiles.UserNotFoundException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909274u), TaggingUtilities.ReserveTag(17909275u), TaggingUtilities.ReserveTag(18358877u), TaggingUtilities.ReserveTag(18358878u), isExpectedDefault: true)
		},
		{
			"Microsoft.SharePoint.Client.ResourceNotFoundException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909276u), TaggingUtilities.ReserveTag(17909277u), TaggingUtilities.ReserveTag(18358879u), TaggingUtilities.ReserveTag(18358880u), isExpectedDefault: true)
		},
		{
			"Microsoft.SharePoint.Publishing.InvalidPageLayoutException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909278u), TaggingUtilities.ReserveTag(17909279u), TaggingUtilities.ReserveTag(18358881u), TaggingUtilities.ReserveTag(18358882u))
		},
		{
			"Microsoft.SharePoint.Publishing.InvalidPublishingWebException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909280u), TaggingUtilities.ReserveTag(17909281u), TaggingUtilities.ReserveTag(18358883u), TaggingUtilities.ReserveTag(18358912u))
		},
		{
			"Microsoft.SharePoint.Publishing.WebControls.SummaryLinkWebPartException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909282u), TaggingUtilities.ReserveTag(17909283u), TaggingUtilities.ReserveTag(18358913u), TaggingUtilities.ReserveTag(18358914u))
		},
		{
			"Microsoft.SharePoint.SPFileCheckOutException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909312u), TaggingUtilities.ReserveTag(17909313u), TaggingUtilities.ReserveTag(18358915u), TaggingUtilities.ReserveTag(18358916u))
		},
		{
			"Microsoft.SharePoint.SPException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909314u), TaggingUtilities.ReserveTag(17909315u), TaggingUtilities.ReserveTag(18358917u), TaggingUtilities.ReserveTag(18358918u), isExpectedDefault: true, Resources.GetString("ClassicPublishingInvalidCanary"))
		},
		{
			"Microsoft.SharePoint.Taxonomy.TermStoreOperationException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909316u), TaggingUtilities.ReserveTag(17909317u), TaggingUtilities.ReserveTag(18358919u), TaggingUtilities.ReserveTag(18358920u))
		},
		{
			"Microsoft.SharePoint.WebPartPages.WebPartPageUserException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909318u), TaggingUtilities.ReserveTag(17909319u), TaggingUtilities.ReserveTag(18358921u), TaggingUtilities.ReserveTag(18358922u))
		},
		{
			"System.ArgumentNullException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909320u), TaggingUtilities.ReserveTag(17909321u), TaggingUtilities.ReserveTag(18358923u), TaggingUtilities.ReserveTag(18358924u))
		},
		{
			"System.ArgumentOutOfRangeException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909322u), TaggingUtilities.ReserveTag(17909323u), TaggingUtilities.ReserveTag(18358925u), TaggingUtilities.ReserveTag(18358926u))
		},
		{
			"System.ArgumentException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909324u), TaggingUtilities.ReserveTag(17909325u), TaggingUtilities.ReserveTag(18358927u), TaggingUtilities.ReserveTag(18358928u))
		},
		{
			"System.Collections.Generic.KeyNotFoundException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909326u), TaggingUtilities.ReserveTag(17909327u), TaggingUtilities.ReserveTag(18358929u), TaggingUtilities.ReserveTag(18358930u))
		},
		{
			"System.Data.EvaluateException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909328u), TaggingUtilities.ReserveTag(17909329u), TaggingUtilities.ReserveTag(18358931u), TaggingUtilities.ReserveTag(18358932u))
		},
		{
			"System.Data.SqlClient.SqlException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909330u), TaggingUtilities.ReserveTag(17909331u), TaggingUtilities.ReserveTag(18358933u), TaggingUtilities.ReserveTag(18358934u))
		},
		{
			"System.FormatException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909332u), TaggingUtilities.ReserveTag(17909333u), TaggingUtilities.ReserveTag(18358935u), TaggingUtilities.ReserveTag(18358936u))
		},
		{
			"System.IndexOutOfRangeException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909334u), TaggingUtilities.ReserveTag(17909335u), TaggingUtilities.ReserveTag(18358937u), TaggingUtilities.ReserveTag(18358938u))
		},
		{
			"System.InvalidCastException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909336u), TaggingUtilities.ReserveTag(17909337u), TaggingUtilities.ReserveTag(18358939u), TaggingUtilities.ReserveTag(18358940u))
		},
		{
			"System.InvalidOperationException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909338u), TaggingUtilities.ReserveTag(17909339u), TaggingUtilities.ReserveTag(18358941u), TaggingUtilities.ReserveTag(18358942u))
		},
		{
			"System.IO.DirectoryNotFoundException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909340u), TaggingUtilities.ReserveTag(17909341u), TaggingUtilities.ReserveTag(18358943u), TaggingUtilities.ReserveTag(18358944u))
		},
		{
			"System.IO.FileNotFoundException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909342u), TaggingUtilities.ReserveTag(17909343u), TaggingUtilities.ReserveTag(18358945u), TaggingUtilities.ReserveTag(18358946u))
		},
		{
			"System.IO.IOException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909344u), TaggingUtilities.ReserveTag(17909345u), TaggingUtilities.ReserveTag(18358947u), TaggingUtilities.ReserveTag(18358976u))
		},
		{
			"System.MissingMethodException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909346u), TaggingUtilities.ReserveTag(17909347u), TaggingUtilities.ReserveTag(18358977u), TaggingUtilities.ReserveTag(18358978u))
		},
		{
			"System.Net.Sockets.SocketException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909376u), TaggingUtilities.ReserveTag(17909377u), TaggingUtilities.ReserveTag(18358979u), TaggingUtilities.ReserveTag(18358980u))
		},
		{
			"System.NotSupportedException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909378u), TaggingUtilities.ReserveTag(17909379u), TaggingUtilities.ReserveTag(18358981u), TaggingUtilities.ReserveTag(18358982u))
		},
		{
			"System.NullReferenceException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(21569755u), TaggingUtilities.ReserveTag(21569756u), TaggingUtilities.ReserveTag(17909380u), TaggingUtilities.ReserveTag(17909381u), isExpectedDefault: true, "RegisterRibbonTabs")
		},
		{
			"System.ComponentModel.Win32Exception",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909382u), TaggingUtilities.ReserveTag(17909383u), TaggingUtilities.ReserveTag(18358985u), TaggingUtilities.ReserveTag(18358986u))
		},
		{
			"System.Runtime.InteropServices.COMException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909384u), TaggingUtilities.ReserveTag(17909385u), TaggingUtilities.ReserveTag(18358987u), TaggingUtilities.ReserveTag(18358988u), isExpectedDefault: true, Resources.GetString("ClassicPublishingInvalidCanary"))
		},
		{
			"System.Security.Cryptography.CryptographicException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909386u), TaggingUtilities.ReserveTag(17909387u), TaggingUtilities.ReserveTag(18358989u), TaggingUtilities.ReserveTag(18358990u))
		},
		{
			"System.TimeoutException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909388u), TaggingUtilities.ReserveTag(17909389u), TaggingUtilities.ReserveTag(18358991u), TaggingUtilities.ReserveTag(18358992u), isExpectedDefault: true)
		},
		{
			"System.ServiceProcess.TimeoutException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(18387297u), TaggingUtilities.ReserveTag(18387298u), TaggingUtilities.ReserveTag(18387299u), TaggingUtilities.ReserveTag(18387328u), isExpectedDefault: true)
		},
		{
			"System.Web.HttpException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909390u), TaggingUtilities.ReserveTag(17909391u), TaggingUtilities.ReserveTag(18358993u), TaggingUtilities.ReserveTag(18358994u))
		},
		{
			"System.Web.UI.ViewStateException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909392u), TaggingUtilities.ReserveTag(17909393u), TaggingUtilities.ReserveTag(18358995u), TaggingUtilities.ReserveTag(18358996u))
		},
		{
			"System.Xml.XmlException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909394u), TaggingUtilities.ReserveTag(17909395u), TaggingUtilities.ReserveTag(18358997u), TaggingUtilities.ReserveTag(18358998u))
		},
		{
			"Microsoft.SharePoint.WebPartPages.WebPartException",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(18220366u), TaggingUtilities.ReserveTag(18220367u), TaggingUtilities.ReserveTag(18358999u), TaggingUtilities.ReserveTag(18359000u), isExpectedDefault: true, "Thread was being aborted.")
		},
		{
			"System.Exception",
			new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(17909396u), TaggingUtilities.ReserveTag(17909397u), TaggingUtilities.ReserveTag(18359001u), TaggingUtilities.ReserveTag(18359002u))
		}
	};

	private static Guid oobPackGuidStr = Guid.Empty;

	private static readonly Dictionary<SPContentTypeId, string> DefaultPageLayoutsAssociatedCt = new Dictionary<SPContentTypeId, string>
	{
		{
			SmallBusinessWebsiteContentTypeId.Page,
			"_catalogs/masterpage/SBFullPageLayout.aspx"
		},
		{
			SmallBusinessWebsiteContentTypeId.MultiAreaPage,
			"_catalogs/masterpage/SBTwoRowTwoColumnLayout.aspx"
		}
	};

	internal static SPContext CurrentContext
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected O, but got Unknown
			SPContext current = SPContext.Current;
			if (current == null)
			{
				SPException ex = new SPException(Resources.GetString("ErrorInvalidSPContextCurrent"));
				ULS.SendTraceTag(930046517u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "TemplateRedirectionPage.ComputeRedirectionVirtualPath(): Exception: SPContext.Current is null");
				throw ex;
			}
			return current;
		}
	}

	private string RedirectionUrl
	{
		get
		{
			if (templateRedirectionUrl == null)
			{
				templateRedirectionUrl = ComputeRedirectionVirtualPath(this);
			}
			return templateRedirectionUrl;
		}
	}

	public override string MasterPageFile
	{
		get
		{
			if (handler != null && masterPageFile == null && handler is Page page)
			{
				masterPageFile = page.MasterPageFile;
			}
			return masterPageFile;
		}
		set
		{
			masterPageFile = value;
		}
	}

	public bool IsReusable => false;

	private static bool ShouldFindUrlMatchesForCurrentUser
	{
		get
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Invalid comparison between Unknown and I4
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Invalid comparison between Unknown and I4
			bool flag = false;
			if (!SPKillSwitch.IsActivated(new Guid("{2116AE7D-7862-4523-9A8C-AFB3C3F53D60}"), "3/30/2017", "FasterCDNProcessing"))
			{
				if (SPContext.IsCurrentContextInitialized && SPContext.Current != null && SPContext.Current.File != null)
				{
					flag = (int)SPContext.Current.File.Level == 255;
				}
			}
			else
			{
				flag = (int)ConsoleUtilities.ContextualFile.Level == 255;
			}
			bool flag2 = HttpContext.Current.Request.QueryString["NoAutoReWrites"] != null;
			if (!flag)
			{
				return !flag2;
			}
			return false;
		}
	}

	private static string GetPathFromUrlValue(SPFieldUrlValue urlValue, ICacheManager cm)
	{
		string text = null;
		if (!string.IsNullOrEmpty(urlValue.Url))
		{
			Microsoft.SharePoint.Publishing.Internal.ThreadSafeCache<string, object> masterPageGalleryCache = cm.MasterPageGalleryCache;
			object value2;
			string value = (string)(masterPageGalleryCache.TryGetValue("masterPageGalleryUrl", out value2) ? (value2 as string) : (masterPageGalleryCache["masterPageGalleryUrl"] = ((cm.ObjectFactory == null || cm.ObjectFactory.RootArea == null) ? CommonUtilities.ConcatUrls(SPContext.Current.Site.RootWeb.ServerRelativeUrl, "_catalogs/masterpage") : CommonUtilities.ConcatUrls(cm.ObjectFactory.RootArea.Url, "_catalogs/masterpage"))));
			Uri uri = new Uri(urlValue.Url);
			string text2 = Uri.UnescapeDataString(CommonUtilities.EnsureUrlStartsWithSlash(uri.LocalPath));
			if (text2.StartsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				text = uri.LocalPath;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(930046516u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TemplateRedirectionPage.GetPathFromUrlValue(): Invalid page layout field value = '{0}'", (urlValue.Url != null) ? urlValue.Url : "null");
			throw new InvalidPageLayoutException(Resources.GetString("ErrorPageLayoutFieldInvalid"));
		}
		return text;
	}

	internal static string ComputeRedirectionVirtualPath(TemplateRedirectionPage basePage)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		DisplayControlModes displayControlModes = PublishingCachablePage.DetermineDisplayControlModes();
		SPContext currentContext = CurrentContext;
		if ((int)displayControlModes.displayMode == 1 && (int)displayControlModes.controlMode == 1)
		{
			currentContext.LoadContentTypes = false;
		}
		PublishingCachablePage.SetContextProperties();
		object obj = default(object);
		SPFieldUrlValue val = ((!SPContext.Current.GetValueFromPageData("PublishingPageLayout", ref obj)) ? new SPFieldUrlValue((string)((SPItem)currentContext.ListItem)["PublishingPageLayout"]) : new SPFieldUrlValue((string)obj));
		object obj2 = null;
		if (SPContext.Current.GetValueFromPageData("BaseName", ref obj2))
		{
			SPContext.Current.ListItemDisplayName = obj2.ToString();
		}
		else if (SPContext.Current.GetValueFromPageData("BaseName", ref obj2))
		{
			SPContext.Current.ListItemDisplayName = obj2.ToString();
		}
		string text;
		if (PublishingPage.IsDisconnectedPublishingPageUrl(val.Url))
		{
			text = val.Url;
		}
		else
		{
			ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
			text = GetPathFromUrlValue(val, managerForContextSite);
		}
		if (currentContext.Site.IsSmallBusinessWebsite() && DesignPackageUtilities.IsAssetPartOfInstalledDesigns(text))
		{
			DesignPackageInfo packinfo = DesignPackageUtilities.GetCurrentlyAppliedPackage(currentContext.Site);
			if (!oobPackGuidStr.Equals(packinfo.PackageGuid))
			{
				bool flag = true;
				bool flag2 = true;
				if (ParseInstalledDesignFolderSubtree(text, out var packageGuid, out var _, out var minorVersion))
				{
					flag2 = packageGuid.Equals(packinfo.PackageGuid);
					flag = minorVersion == packinfo.MinorVersion;
				}
				if (!flag2 || !flag)
				{
					text = SwapPageLayoutForAssociatedContentType(currentContext, ref packinfo);
				}
			}
		}
		if (PublishingPage.IsDisconnectedPublishingPageUrl(text))
		{
			SPListItem listItem = SPContext.Current.ListItem;
			ULS.SendTraceTag(947549488u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TemplateRedirectionPage.CombineVirtualPaths(): Attempting to display a Page that is still disconnected: '{0}'", (listItem.Url != null) ? listItem.Url : "null");
			if (((SPSecurableObject)listItem).DoesUserHavePermissions(PageSettingsPage.RequiredRightsMask))
			{
				string text2 = SPUtility.GetWebLayoutsFolder(listItem.Web) + "PageSettings.aspx?Page=" + ((SPItem)listItem).ID.ToString(CultureInfo.InvariantCulture);
				SPUtility.TransferToErrorPage(Resources.GetString("ErrorCannotDisplayPageWhenDisconnectedGoHereToFix"), Resources.GetString("ErrorCannotDisplayPageWhenDisconnectedGoHereToFixLinkText"), text2);
			}
			SPUtility.TransferToErrorPage(Resources.GetString("ErrorCannotDisplayPageWhenDisconnected"));
		}
		if (basePage != null && !((Page)(object)basePage).IsCallback && !((Page)(object)basePage).IsPostBack)
		{
			PublishingHttpModule.MarkRequestForCaching();
		}
		return text;
	}

	private static string SwapPageLayoutForAssociatedContentType(SPContext context, ref DesignPackageInfo packinfo)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, SPContentTypeId> dictionary = CurrentlyAppliedPageLayoutsAssociatedCt(context.Site, packinfo);
		SPListItem listItem = context.ListItem;
		PublishingPage publishingPage = new PublishingPage(listItem);
		string stringProperty = CommonUtilities.GetStringProperty(listItem.Properties, "PublishingPageLayoutName", string.Empty);
		SPContentTypeId id = publishingPage.ContentType.Parent.Id;
		string text;
		if (stringProperty != null && dictionary.ContainsKey(stringProperty) && dictionary[stringProperty] == id)
		{
			text = BuildPageLayoutUrl(context.Web, packinfo, stringProperty);
			ULS.SendTraceTag(1388827u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TemplateRedirectionPage.CombineVirtualPaths(): Attempting to redirect the page layout to the current package's page layout that has same name and content type: '{0}'", text);
		}
		else
		{
			text = TryMatchingRequestToPageLayout(context, packinfo, id, dictionary);
			ULS.SendTraceTag(1388828u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TemplateRedirectionPage.CombineVirtualPaths(): Attempting to redirect the page layout to the current package's page layout that has different name but same content type: '{0}'", text);
		}
		SavePageLayoutSettingForNextRequests(context, text);
		return text;
	}

	private static string TryMatchingRequestToPageLayout(SPContext context, DesignPackageInfo packinfo, SPContentTypeId associatedContentTypeId, Dictionary<string, SPContentTypeId> currentlyAppliedPageLayoutsCT)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		string result = string.Empty;
		if (currentlyAppliedPageLayoutsCT.ContainsValue(associatedContentTypeId))
		{
			foreach (string key in currentlyAppliedPageLayoutsCT.Keys)
			{
				if (currentlyAppliedPageLayoutsCT[key] == associatedContentTypeId)
				{
					result = BuildPageLayoutUrl(context.Web, packinfo, key);
					break;
				}
			}
		}
		else
		{
			string oobPageLayoutByContentType = GetOobPageLayoutByContentType(associatedContentTypeId);
			if (!string.IsNullOrEmpty(oobPageLayoutByContentType))
			{
				result = oobPageLayoutByContentType;
			}
		}
		return result;
	}

	private static void SavePageLayoutSettingForNextRequests(SPContext context, string selectedPageLayoutUrl)
	{
		ULS.SendTraceTag(1388829u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TemplateRedirectionPage.CombineVirtualPaths(): Attempt to save selected page layout to Context.ListItem[PublishingPageLayout] for further requests: '{0}'", selectedPageLayoutUrl);
		CommonUtilities.RunWithElevatedSiteAndWebEx(context.Site, context.Site.RootWeb, allowUnsafeUpdates: true, isImpersonationStateCheckBypassed: false, delegate
		{
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Expected O, but got Unknown
			PublishingPage currentPage = PublishingPage.GetPublishingPage(context.ListItem);
			currentPage.ListItem[FieldId.PageLayout] = (object)new SPFieldUrlValue(selectedPageLayoutUrl);
			try
			{
				CmsSecurityUtilities.RunWithAllowUnsafeUpdates(currentPage.PublishingWeb.Web, delegate
				{
					using (EventReceiverUtility.GetDisabledEventFiringScope())
					{
						currentPage.ListItem.SystemUpdate(false);
					}
				});
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1680329u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "TemplateRedirectionPage.CombineVirtualPaths(): Error encountered when trying to save selected page layout. Exception message: '{0}'", ex.Message);
			}
		});
	}

	private static string BuildPageLayoutUrl(SPWeb web, DesignPackageInfo packInfo, string pageLayoutName)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2]
		{
			DesignPackageUtilities.GetMasterPageGalleryPackageFolder(web, packInfo).ServerRelativeUrl,
			pageLayoutName
		});
	}

	private static bool ParseInstalledDesignFolderSubtree(string url, out Guid packageGuid, out int majorVersion, out int minorVersion)
	{
		bool flag = false;
		packageGuid = Guid.Empty;
		majorVersion = (minorVersion = 0);
		bool result = false;
		int num = url.IndexOf("Installed Designs", 0, StringComparison.OrdinalIgnoreCase);
		if (num < 0)
		{
			return false;
		}
		string text = url.Substring(checked(num + "Installed Designs".Length + 1));
		string[] array = text.Split(new string[1] { "/" }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length > 1)
		{
			if (!Guid.TryParse(array[0], out packageGuid))
			{
				return false;
			}
			if (!string.IsNullOrWhiteSpace(array[1]))
			{
				string[] array2 = array[1].Replace("v", "").Split(new string[1] { "." }, StringSplitOptions.None);
				if (array2.Length > 1 && int.TryParse(array2[0], out majorVersion) && int.TryParse(array2[1], out minorVersion))
				{
					result = majorVersion > 0;
				}
			}
		}
		return result;
	}

	public void ProcessRequest(HttpContext context)
	{
		SPUserEngagement.WriteLog("RenderPagePortalPublishing", (Dictionary<string, object>)null);
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("RenderPagePortalPublishing", TaggingUtilities.ReserveTag(17384899u), TaggingUtilities.ReserveTag(17384900u), TaggingUtilities.ReserveTag(17384901u), (SPLogType)0);
		try
		{
			IHttpHandlerFactory httpHandlerFactory = new DummyPageHandlerFactory();
			handler = httpHandlerFactory.GetHandler(null, null, RedirectionUrl, null);
			if (!context.Items.Contains("RecursionDepth"))
			{
				context.Items.Add("RecursionDepth", 0);
			}
			else
			{
				int num = Convert.ToInt32(context.Items["RecursionDepth"], CultureInfo.InvariantCulture);
				if (num >= 20)
				{
					throw new SPRecusionDepthExceededException(infiniteLoopErrorMsg);
				}
				context.Items["RecursionDepth"] = (num = checked(num + 1));
			}
			if (base.IsHtmlParserFeatureEnabled)
			{
				ProcessRequestUsingHtmlParser(context, this);
			}
			else
			{
				handler.ProcessRequest(context);
			}
			handler = null;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("MasterPageFile", ((Page)(object)this).MasterPageFile);
			dictionary.Add("RedirectionUrl", RedirectionUrl);
			Dictionary<string, object> properties = dictionary;
			sPReliabilityMonitor.Success(properties);
		}
		catch (ThreadAbortException ex)
		{
			string stackTrace = ex.StackTrace;
			ULS.SendTraceTag(17399962u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Caught a thread abort exception in TemplateRedirectionPage.ProcessRequest, the exception may be expected. stack trace={0}", stackTrace);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20328580u), ex);
			throw;
		}
		catch (SPRecusionDepthExceededException ex2)
		{
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(25200671u), ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, infiniteLoopErrorMsg);
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
			dictionary2.Add("MasterPageFile", ((Page)(object)this).MasterPageFile);
			dictionary2.Add("RedirectionUrl", RedirectionUrl);
			Dictionary<string, object> properties2 = dictionary2;
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20590739u), ex2, properties2);
			throw new Exception();
		}
		catch (Exception exception)
		{
			ProcessException(exception, sPReliabilityMonitor);
			throw;
		}
	}

	internal void HandleHtmlParserError(object sender, Event ev)
	{
		HtmlErrorEvent val = (HtmlErrorEvent)(object)((ev is HtmlErrorEvent) ? ev : null);
		if (val != null)
		{
			string key = val.Code.ToString();
			if (htmlParserErrorCodeCounts.TryGetValue(key, out var value))
			{
				int num = Convert.ToInt32(value);
				htmlParserErrorCodeCounts[key] = checked(num++);
			}
			else
			{
				htmlParserErrorCodeCounts.Add(key, 1);
			}
		}
	}

	private static void ProcessRequestUsingHtmlParser(HttpContext context, TemplateRedirectionPage page)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ProcessRequestUsingHtmlParser", TaggingUtilities.ReserveTag(20046796u), TaggingUtilities.ReserveTag(20046797u), TaggingUtilities.ReserveTag(20046798u), (SPLogType)0);
		try
		{
			IHtmlDocument val = ProcessRequestAndParseResponse(context, page);
			if (PublishingCachablePage.IsFlightEnabled(SPContext.Current, ExpFeatureId.WexClassicPublishingPerfPerformHtmlFixup))
			{
				PerformHtmlFixup(val, page);
			}
			((INode)val).AppendChild((INode)(object)((IDocument)val).CreateComment("UsingHtmlParser"));
			((IMarkupFormattable)val).ToHtml(context.Response.Output, HtmlMarkupFormatter.Instance);
			sPReliabilityMonitor.Success();
		}
		catch (ThreadAbortException ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20046799u), ex);
			throw ex;
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20046800u), ex2);
			ULS.SendExceptionTag(TaggingUtilities.ReserveTag(25200705u), ULSCat.msoulscat_CMS_Publishing, ex2, "Unexpected Failure during ProcessRequestUsingHtmlParser");
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(25200706u), ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Retry running ProcessRequest without HTML Parser");
			page.handler.ProcessRequest(context);
		}
	}

	private static IHtmlDocument ProcessRequestAndParseResponse(HttpContext context, TemplateRedirectionPage page)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected O, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Expected O, but got Unknown
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected O, but got Unknown
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected O, but got Unknown
		IHtmlDocument result = null;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ProcessRequestAndParseResponse", TaggingUtilities.ReserveTag(19961427u), TaggingUtilities.ReserveTag(19961428u), TaggingUtilities.ReserveTag(19961429u), (SPLogType)0);
		try
		{
			HtmlParser val2;
			if (PublishingCachablePage.IsFlightEnabled(SPContext.Current, ExpFeatureId.WexClassicPublishingPerfParseHtmlResponseWithCss))
			{
				IConfiguration val = ConfigurationExtensions.WithCss((IConfiguration)new Configuration((IEnumerable<object>)null), (Action<CssStyleEngine>)null);
				val2 = new HtmlParser(val);
			}
			else
			{
				val2 = new HtmlParser();
			}
			val2.Context.ParseError += new DomEventHandler(page.HandleHtmlParserError);
			using SPChunkedStream sPChunkedStream = new SPChunkedStream();
			using StreamWriter writer = new StreamWriter(sPChunkedStream);
			using HtmlTextWriter htmlTextWriter = new HtmlTextWriter(writer);
			TextWriter output = context.Response.Output;
			try
			{
				context.Response.Output = htmlTextWriter;
				using (SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor("ProcessRequestAndParseResponse.ProcessRequest", TaggingUtilities.ReserveTag(20464541u), TaggingUtilities.ReserveTag(20464542u), TaggingUtilities.ReserveTag(20464543u), (SPLogType)0))
				{
					SPMonitoredScope val3 = new SPMonitoredScope("ProcessRequestAndParseResponse.ProcessRequest", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
					{
						(ISPScopedPerformanceMonitor)new SPCPUCycleCounter(),
						(ISPScopedPerformanceMonitor)new SPExecutionTimeCounter()
					});
					try
					{
						page.handler.ProcessRequest(context);
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
					sPReliabilityMonitor2.Success();
				}
				htmlTextWriter.Flush();
				sPChunkedStream.Position = 0L;
				using (SPReliabilityMonitor sPReliabilityMonitor3 = new SPReliabilityMonitor("ProcessRequestAndParseResponse.Parse", TaggingUtilities.ReserveTag(20464544u), TaggingUtilities.ReserveTag(20464545u), TaggingUtilities.ReserveTag(20464546u), (SPLogType)0))
				{
					SPMonitoredScope val4 = new SPMonitoredScope("ProcessRequestAndParseResponse.Parse", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
					{
						(ISPScopedPerformanceMonitor)new SPCPUCycleCounter(),
						(ISPScopedPerformanceMonitor)new SPExecutionTimeCounter()
					});
					try
					{
						result = val2.Parse((Stream)sPChunkedStream);
					}
					finally
					{
						((IDisposable)val4)?.Dispose();
					}
					if (page.htmlParserErrorCodeCounts.Count > 0)
					{
						SPUserEngagement.WriteDiagnosticEvent("ClassicPublishing_HandleHtmlParserError", page.htmlParserErrorCodeCounts);
					}
					sPReliabilityMonitor3.Success();
				}
				sPReliabilityMonitor.Success();
				return result;
			}
			finally
			{
				context.Response.Output = output;
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(TaggingUtilities.ReserveTag(25200707u), ULSCat.msoulscat_CMS_Publishing, ex, "Unexpected Failure during ProcessRequestAndParseResponse");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19961432u), ex);
			throw ex;
		}
	}

	private static void PerformHtmlFixup(IHtmlDocument document, TemplateRedirectionPage page)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PerformHtmlFixup", TaggingUtilities.ReserveTag(19961433u), TaggingUtilities.ReserveTag(19961434u), TaggingUtilities.ReserveTag(19961435u), (SPLogType)0);
		try
		{
			SPMonitoredScope val = new SPMonitoredScope("PerformHtmlFixup.IsCheckedOutToCurrentUser", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[4]
			{
				(ISPScopedPerformanceMonitor)new SPRequestUsageCounter(0),
				(ISPScopedPerformanceMonitor)new SPSqlQueryCounter(1),
				(ISPScopedPerformanceMonitor)new SPCPUCycleCounter(),
				(ISPScopedPerformanceMonitor)new SPExecutionTimeCounter()
			});
			try
			{
				bool flag = ConsoleUtilities.IsCheckedOutToCurrentUser(ConsoleUtilities.ContextualFile);
				bool flag2 = HttpContext.Current.Request.QueryString["NoAutoReWrites"] != null;
				if (flag || flag2)
				{
					sPReliabilityMonitor.Success(new Dictionary<string, object>
					{
						{ "IsCheckedOutToCurrentUser", flag },
						{ "NoAutoReWrites", flag2 }
					});
					ULS.SendTraceTag(TaggingUtilities.ReserveTag(25200708u), ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PerformHtmlFixup: skip rewrites when the current page is Checkout by the current user OR the user specified the Disable query string");
					return;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(TaggingUtilities.ReserveTag(25200709u), ULSCat.msoulscat_CMS_Publishing, ex, "Unexpected Failure during PerformHtmlFixup");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19961438u), ex);
		}
	}

	private static void LogException(Exception exception, SPReliabilityMonitor monitor, uint relibilityTag, uint ulsTag, bool isExpectedException)
	{
		if (isExpectedException)
		{
			ULS.SendTraceTag(ulsTag, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Exception while processing request in TemplateRedirectionPage.ProcessRequest {0}", exception.ToString());
			monitor.ExpectedFailure(relibilityTag, exception);
		}
		else
		{
			ULS.SendTraceTag(ulsTag, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Exception while processing request in TemplateRedirectionPage.ProcessRequest {0}", exception.ToString());
			monitor.UnexpectedFailure(relibilityTag, exception);
		}
	}

	private void ProcessException(Exception exception, SPReliabilityMonitor monitor)
	{
		if (exception == null)
		{
			return;
		}
		string fullName = exception.GetType().FullName;
		if (fullName == "System.Web.HttpUnhandledException" && exception.InnerException != null)
		{
			exception = exception.InnerException;
			fullName = exception.GetType().FullName;
		}
		if (ExceptionDictionary.ContainsKey(fullName))
		{
			ExceptionPropertiesInPublishing exceptionPropertiesInPublishing = ExceptionDictionary[fullName];
			exceptionPropertiesInPublishing = ReClassifyHttpException(exceptionPropertiesInPublishing, fullName, exception);
			if (exceptionPropertiesInPublishing.CheckedMessage == "" || exception.Message.Contains(exceptionPropertiesInPublishing.CheckedMessage) || (!string.IsNullOrEmpty(exception.StackTrace) && exception.StackTrace.Contains(exceptionPropertiesInPublishing.CheckedMessage)))
			{
				LogException(exception, monitor, exceptionPropertiesInPublishing.DefaultReliabilityTag, exceptionPropertiesInPublishing.DefaultUlsTag, exceptionPropertiesInPublishing.IsExpectedDefault);
			}
			else
			{
				LogException(exception, monitor, exceptionPropertiesInPublishing.ExtendedReliabilityTag, exceptionPropertiesInPublishing.ExtendedUlsTag, !exceptionPropertiesInPublishing.IsExpectedDefault);
			}
		}
		else
		{
			ExceptionPropertiesInPublishing exceptionPropertiesInPublishing2 = ExceptionDictionary["System.Exception"];
			LogException(exception, monitor, exceptionPropertiesInPublishing2.DefaultReliabilityTag, exceptionPropertiesInPublishing2.DefaultUlsTag, exceptionPropertiesInPublishing2.IsExpectedDefault);
		}
	}

	private static string GetOobPageLayoutByContentType(SPContentTypeId associatedContentTypeId)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (DefaultPageLayoutsAssociatedCt.ContainsKey(associatedContentTypeId))
		{
			return DefaultPageLayoutsAssociatedCt[associatedContentTypeId];
		}
		return null;
	}

	private static Dictionary<string, SPContentTypeId> CurrentlyAppliedPageLayoutsAssociatedCt(SPSite site, DesignPackageInfo packInfo)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (DesignPackageUtilities.GetItemFromPropertyBag(site, "AppliedPageLayoutsAssociatedCt") is Dictionary<string, SPContentTypeId> result)
		{
			return result;
		}
		Dictionary<string, SPContentTypeId> dictionary = new Dictionary<string, SPContentTypeId>();
		SPFolder masterPageGalleryPackageFolder = DesignPackageUtilities.GetMasterPageGalleryPackageFolder(site.RootWeb, packInfo);
		IEnumerable<PageLayout> pageLayoutsInPackagingFolder = GetPageLayoutsInPackagingFolder(site, masterPageGalleryPackageFolder);
		foreach (PageLayout item in pageLayoutsInPackagingFolder)
		{
			dictionary.Add(item.Name, item.AssociatedContentTypeId);
		}
		DesignPackageUtilities.SetItemFromPropertyBag(site, "AppliedPageLayoutsAssociatedCt", dictionary);
		return dictionary;
	}

	private static IEnumerable<PageLayout> GetPageLayoutsInPackagingFolder(SPSite site, SPFolder masterPageGalleryPackageFolder)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		PublishingSite publishingSite = new PublishingSite(site);
		SPContentType val = CommonUtilities.FindContentTypeOnList(((SPList)publishingSite.LayoutsDocumentLibrary).ContentTypes, ContentTypeId.PageLayout);
		StringBuilder stringBuilder = new StringBuilder("<Where><And>");
		QueryBuilderHelper.AddToQuery(stringBuilder, excludeObsolete: true, ((object)val.Id/*cast due to .constrained prefix*/).ToString());
		QueryBuilderHelper.AddMatchFileExtensionToQuery(stringBuilder, "aspx");
		stringBuilder.Append("</And></Where>");
		SPQuery val2 = new SPQuery();
		val2.ViewAttributes = "Scope=\"Recursive\"";
		val2.RowLimit = 0u;
		val2.Folder = masterPageGalleryPackageFolder;
		val2.Query = stringBuilder.ToString();
		val2.ViewFields = "<FieldRef Name='PublishingAssociatedContentType'/><FieldRef Name='Title'/>";
		return new PageLayoutCollection((SPList)(object)publishingSite.LayoutsDocumentLibrary, val2);
	}

	private static ExceptionPropertiesInPublishing ReClassifyHttpException(ExceptionPropertiesInPublishing exceptionPropertiesInPublishing, string exceptionType, Exception exception)
	{
		ExceptionPropertiesInPublishing result = exceptionPropertiesInPublishing;
		if (exceptionType == "System.Web.HttpException")
		{
			HttpException ex = exception as HttpException;
			if (ex.ErrorCode == -2147467259)
			{
				result = new ExceptionPropertiesInPublishing(TaggingUtilities.ReserveTag(22848858u), TaggingUtilities.ReserveTag(22848859u), TaggingUtilities.ReserveTag(22848860u), TaggingUtilities.ReserveTag(22848861u));
			}
		}
		return result;
	}
}
