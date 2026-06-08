using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Marketplace;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class StorefrontBase : LayoutsPageBase
{
	protected delegate string TryGetOutput();

	internal const int MyAppsMaxNewApps = 8;

	internal const int MyAppsMaxApps = 241;

	protected string task;

	protected bool fullPage = true;

	private List<string> dataTasks = new List<string>
	{
		"GetApps", "GetPromotedApps", "GetCategories", "GetAppDetails", "AppDownload", "GetAppPrice", "GetAppReviews", "GetOfficeMarkets", "PostHug", "GetMyApps",
		"GetMyNewApps", "AppUpgrade", "GoToOfficeUrl", "CreateAppPrincipal"
	};

	private List<string> renderTasks = new List<string> { "OfficeRedirect", "SetCookie" };

	internal SPAppMetadataCatalogType Catalog
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			SPAppMetadataCatalogType result;
			return (SPAppMetadataCatalogType)((!Enum.TryParse<SPAppMetadataCatalogType>(GetFormParameter("catalog"), ignoreCase: true, out result)) ? 1 : ((int)result));
		}
	}

	internal SPAppSubtype AppSubTypeToQuery
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			if (ShowMOEs)
			{
				return (SPAppSubtype)27;
			}
			return (SPAppSubtype)16;
		}
	}

	internal virtual string PageName => "StorefrontBase";

	protected bool ShowMOEs
	{
		get
		{
			if (!IsCorporateCatalogSite)
			{
				return IsAdminSite;
			}
			return true;
		}
	}

	protected string AppName => GetFormParameter("AppName");

	protected string AssetId
	{
		get
		{
			string formParameter = GetFormParameter("ai");
			if (string.IsNullOrEmpty(formParameter))
			{
				formParameter = GetFormParameter("AssetID");
			}
			return formParameter;
		}
	}

	protected string ProductId => GetFormParameter("ProductID");

	protected string PurchaseLC => GetFormParameter("LC");

	protected string PurchaseReturnLicense => GetFormParameter("LicenseType");

	protected string PurchaseMarket => GetFormParameter("PM");

	protected string PurchaseReturnToken => GetFormParameter("Token");

	protected bool HasTask
	{
		get
		{
			if (!dataTasks.Contains(task))
			{
				return renderTasks.Contains(task);
			}
			return true;
		}
	}

	protected bool HasDataTask => dataTasks.Contains(task);

	protected bool HasRenderTask => renderTasks.Contains(task);

	protected bool IsCorporateCatalogSite => SPCorporateCuratedGallerySettingsFactory.IsSPCorporateCuratedGallery(SPContext.Current.Site);

	protected static bool IsAdminSite
	{
		get
		{
			if (!IsCentralAdmin)
			{
				return IsTenantAdmin;
			}
			return true;
		}
	}

	protected static bool IsCentralAdmin => SPContext.Current.Web.WebTemplateId == 3;

	protected static bool IsTenantAdmin => (int)SPContext.Current.Site.AdministrationSiteType == 1;

	protected bool CanInstallApps
	{
		get
		{
			if (TryGetNumberFormParameter("ci", out var num))
			{
				return num == 1;
			}
			try
			{
				return SPUtility.CanInstallApps();
			}
			catch (Exception ex)
			{
				if (MarketplaceUtilities.IsCriticalException(ex))
				{
					throw;
				}
				return false;
			}
		}
	}

	protected bool ValidDeployment
	{
		get
		{
			if (TryGetNumberFormParameter("vd", out var num))
			{
				return num == 1;
			}
			try
			{
				return SPUtility.IsValidAppInstallationConfiguration(SPContext.Current.Site);
			}
			catch (Exception ex)
			{
				if (MarketplaceUtilities.IsCriticalException(ex))
				{
					throw;
				}
				return false;
			}
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (SPContext.Current.Site.SiteSubscription != null)
		{
			ULS.SendTraceTag(2762256u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)50, "Starting storefront.aspx render for subcription id '{0}'.", new object[1] { SPContext.Current.Site.SiteSubscription.Id });
		}
		if (!HasTask || HasRenderTask)
		{
			string text;
			if ((text = task) != null && text == "SetCookie")
			{
				SetCookie();
			}
			((UnsecuredLayoutsPageBase)this).Render(writer);
			return;
		}
		string value = string.Empty;
		string reliabilityName = "Storefront Page Task - " + task;
		switch (task)
		{
		case "GetApps":
			value = TryRunTask(TaskGetApps, reliabilityName, TaggingUtilities.ReserveTag(6854615u), TaggingUtilities.ReserveTag(6854616u), TaggingUtilities.ReserveTag(6854617u));
			break;
		case "GetPromotedApps":
			value = TryRunTask(TaskGetPromoted, reliabilityName, TaggingUtilities.ReserveTag(6854618u), TaggingUtilities.ReserveTag(6854619u), TaggingUtilities.ReserveTag(6854620u));
			break;
		case "GetCategories":
			value = TryRunTask(TaskGetCategories, reliabilityName, TaggingUtilities.ReserveTag(6854621u), TaggingUtilities.ReserveTag(6854622u), TaggingUtilities.ReserveTag(6854623u));
			break;
		case "GetAppDetails":
			value = TryRunTask(TaskGetAppDetails, reliabilityName, TaggingUtilities.ReserveTag(6854624u), TaggingUtilities.ReserveTag(6854625u), TaggingUtilities.ReserveTag(6854626u));
			break;
		case "AppDownload":
			AppDownload(isUpgrade: false);
			break;
		case "AppUpgrade":
			AppDownload(isUpgrade: true);
			break;
		case "PostHug":
			PostHug();
			break;
		case "GetAppPrice":
			value = TryRunTask(TaskGetAppPrice, reliabilityName, TaggingUtilities.ReserveTag(6854627u), TaggingUtilities.ReserveTag(6854656u), TaggingUtilities.ReserveTag(6854657u));
			break;
		case "GetAppReviews":
			value = TryRunTask(TaskGetReviews, reliabilityName, TaggingUtilities.ReserveTag(6854658u), TaggingUtilities.ReserveTag(6854659u), TaggingUtilities.ReserveTag(6854660u));
			break;
		case "GetOfficeMarkets":
			value = TryRunTask(TaskGetOfficeMarkets, reliabilityName, TaggingUtilities.ReserveTag(6854661u), TaggingUtilities.ReserveTag(6854662u), TaggingUtilities.ReserveTag(6854663u));
			break;
		case "GetMyApps":
			value = TryRunTask(TaskGetMyApps, reliabilityName, TaggingUtilities.ReserveTag(6854664u), TaggingUtilities.ReserveTag(6854665u), TaggingUtilities.ReserveTag(6854666u));
			break;
		case "GetMyNewApps":
			value = TryRunTask(TaskGetMyNewApps, reliabilityName, TaggingUtilities.ReserveTag(6854667u), TaggingUtilities.ReserveTag(6854668u), TaggingUtilities.ReserveTag(6854669u));
			break;
		case "CreateAppPrincipal":
			value = TryRunTask(TaskCreateAppPrincipal, reliabilityName, TaggingUtilities.ReserveTag(18748257u), TaggingUtilities.ReserveTag(18748258u), TaggingUtilities.ReserveTag(18748259u));
			break;
		case "GoToOfficeUrl":
			GoToOfficeUrl();
			break;
		}
		((Page)this).Response.ContentType = "application/json";
		((Page)this).Response.Expires = -1;
		((Page)this).Response.CacheControl = "no-cache";
		((Page)this).Response.Headers["Pragma"] = "no-cache";
		((Page)this).Response.Cache.SetLastModified(DateTime.Now);
		writer.Write(value);
	}

	protected string TaskGetCategories()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected I4, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		string formParameter = GetFormParameter("cm");
		string formParameter2 = GetFormParameter("bm");
		List<OfficeCategory> list = null;
		SPAppMetadataCatalogType catalog = Catalog;
		switch ((int)catalog)
		{
		case 0:
			OfficeProxy.GetCategories(formParameter2, formParameter, ref list);
			break;
		case 1:
		case 3:
			list = TryGetCategoriesFromCorporateCatalog(Catalog);
			break;
		default:
		{
			SPOutOfBoxAppCatalog val = new SPOutOfBoxAppCatalog(SPContext.Current.Web);
			list = val.GetCategories();
			break;
		}
		}
		return Serializer.Shared.SerializeToJson((object)list);
	}

	protected string TaskGetApps()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected I4, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		string formParameter = GetFormParameter("category");
		bool flag = GetNumberFormParameter("free") == 1;
		string formParameter2 = GetFormParameter("sort");
		string formParameter3 = GetFormParameter("query");
		string formParameter4 = GetFormParameter("cm");
		string formParameter5 = GetFormParameter("bm");
		string formParameter6 = GetFormParameter("uci");
		List<SPAppMetadata> list = null;
		SPAppMetadataCatalogType catalog = Catalog;
		switch ((int)catalog)
		{
		case 0:
		{
			int num = default(int);
			OfficeProxy.GetApps(formParameter5, formParameter4, formParameter, flag, formParameter2, formParameter3, false, AppSubTypeToQuery, formParameter6, ref list, ref num);
			MarketplaceUtilities.CheckPrerequisites(list, SPContext.Current.Web);
			break;
		}
		case 1:
		{
			list = TryGetAppsFromCorporateCatalog(AppSubTypeToQuery, formParameter, formParameter2, formParameter3, 241, out var _);
			MarketplaceUtilities.CheckPrerequisites(list, SPContext.Current.Web);
			break;
		}
		default:
		{
			SPOutOfBoxAppCatalog val = new SPOutOfBoxAppCatalog(SPContext.Current.Web);
			list = val.GetApps(formParameter, formParameter3, 240);
			break;
		}
		}
		return Serializer.Shared.SerializeToJson((object)list);
	}

	protected string TaskGetPromoted()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected I4, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		string formParameter = GetFormParameter("category");
		bool flag = GetNumberFormParameter("free") == 1;
		string formParameter2 = GetFormParameter("sort");
		string formParameter3 = GetFormParameter("query");
		string formParameter4 = GetFormParameter("cm");
		string formParameter5 = GetFormParameter("bm");
		List<SPAppMetadata> list = null;
		SPAppMetadataCatalogType catalog = Catalog;
		switch ((int)catalog)
		{
		case 0:
		{
			int num = default(int);
			OfficeProxy.GetApps(formParameter5, formParameter4, formParameter, flag, formParameter2, formParameter3, true, AppSubTypeToQuery, ref list, ref num);
			MarketplaceUtilities.CheckPrerequisites(list, SPContext.Current.Web);
			break;
		}
		case 1:
			list = TryGetFeaturedAppsFromCorporateCatalog(AppSubTypeToQuery, 3);
			MarketplaceUtilities.CheckPrerequisites(list, SPContext.Current.Web);
			break;
		}
		return Serializer.Shared.SerializeToJson((object)list);
	}

	protected string TaskGetAppDetails()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected I4, but got Unknown
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Expected O, but got Unknown
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected O, but got Unknown
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected O, but got Unknown
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Expected O, but got Unknown
		string formParameter = GetFormParameter("appid");
		string formParameter2 = GetFormParameter("cm");
		string formParameter3 = GetFormParameter("bm");
		SPAppMetadataDetail val = null;
		SPAppMetadataCatalogType catalog = Catalog;
		switch ((int)catalog)
		{
		case 0:
		{
			TryGetNumberFormParameter("uirequest", out var num);
			OfficeProxy.GetAppDetails(SPContext.Current.Web, formParameter3, formParameter2, formParameter, num == 1, ref val);
			if (val != null)
			{
				SPAppLicense val4 = default(SPAppLicense);
				if (MarketplaceUtilities.TryGetAppLicense(SPContext.Current.Web, !IsAdminSite, val.ProductId, false, ref val4) && val4 != null)
				{
					val.License = OfficeLicense.Create(val4);
				}
				if (MarketplaceUtilities.TryGetAppLicense(SPContext.Current.Web, !IsAdminSite, val.ProductId, true, ref val4) && val4 != null)
				{
					val.ManageableLicense = OfficeLicense.Create(val4);
				}
			}
			MarketplaceUtilities.CheckPrerequisites(val, SPContext.Current.Web);
			ULS.SendTraceTag(4522433u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)50, "Checked prerequisites for app.");
			if (!val.BasicDetails.PrerequisitesMet)
			{
				ULS.SendTraceTag(4522434u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)20, "User did NOT meet prerequisites for app.");
			}
			break;
		}
		case 3:
			if (SPSiteCollectionCorporateCatalogAccessor.IsCorporateCatalogOn(SPContext.Current.Web, false))
			{
				SPSiteCollectionCorporateCatalogAccessor val5 = new SPSiteCollectionCorporateCatalogAccessor(SPContext.Current.Web);
				try
				{
					val = ((SPCorporateCatalogAccessorBase)val5).GetAppDetails(formParameter);
					MarketplaceUtilities.CheckPrerequisites(val, SPContext.Current.Web);
				}
				finally
				{
					((IDisposable)val5)?.Dispose();
				}
			}
			break;
		case 1:
			if (SPTenantCorporateCatalogAccessor.IsCorporateCatalogOn(SPContext.Current.Web))
			{
				SPTenantCorporateCatalogAccessor val3 = new SPTenantCorporateCatalogAccessor(SPContext.Current.Web);
				try
				{
					val = ((SPCorporateCatalogAccessorBase)val3).GetAppDetails(formParameter);
					MarketplaceUtilities.CheckPrerequisites(val, SPContext.Current.Web);
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			break;
		default:
		{
			SPOutOfBoxAppCatalog val2 = new SPOutOfBoxAppCatalog(SPContext.Current.Web);
			val = val2.GetAppDetails(formParameter);
			break;
		}
		}
		SPAppInstance val6 = default(SPAppInstance);
		if (val != null && MarketplaceUtilities.TryGetAppInstance(SPContext.Current.Web, val.ProductId, ref val6) && val6 != null)
		{
			val.Instance = SPAppInstanceMetadata.Create(val6);
			val.CheckUpgradeAvailable(val6);
		}
		if ((int)val.BasicDetails.Catalog == 0 && val.State == 0)
		{
			SPException ex = new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyKilledApp", new object[0]));
			((Exception)(object)ex).Data["StorefrontExpectedErrorTag"] = TaggingUtilities.ReserveTag(9180992u);
			((Exception)(object)ex).Data["StorefrontErrorHeader"] = "3";
			((Exception)(object)ex).Data["AssetId"] = val.BasicDetails.AssetId;
			ULS.SendTraceTag(6296075u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)15, "App with Asset ID {0} was requested by the user but has been killed on office.com.", new object[1] { val.BasicDetails.AssetId });
			throw ex;
		}
		return Serializer.Shared.SerializeToJson((object)val);
	}

	internal StorefrontHugState OfficeRedirectWithoutConfirm()
	{
		return (StorefrontHugState)4;
	}

	internal StorefrontHugState OfficeRedirect()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Invalid comparison between Unknown and I4
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Invalid comparison between Unknown and I4
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		SPReliabilityMonitor val = new SPReliabilityMonitor("Marketplace License Import", TaggingUtilities.ReserveTag(6341272u), TaggingUtilities.ReserveTag(6341273u), TaggingUtilities.ReserveTag(6341274u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			if (!IsUserAbleToPurchaseApps() || !IsUserAbleToInstallApps())
			{
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(579604932u), "User is not able to install apps.", (Dictionary<string, object>)null);
				return (StorefrontHugState)3;
			}
			CheckFormDigest();
			string assetId = AssetId;
			string formParameter = GetFormParameter("LC");
			string formParameter2 = GetFormParameter("PM");
			string formParameter3 = GetFormParameter("Token");
			if (string.IsNullOrEmpty(formParameter3))
			{
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(6341275u), "Token parameter was not found.", (Dictionary<string, object>)null);
				return (StorefrontHugState)3;
			}
			SPAppMetadataDetail val2 = null;
			try
			{
				OfficeProxy.GetAppDetails(formParameter2, formParameter, assetId, ref val2);
			}
			catch (Exception ex)
			{
				if (MarketplaceUtilities.IsCriticalException(ex))
				{
					((SPReliabilityMonitorBase)val).UnexpectedFailure(ex, (Dictionary<string, object>)null);
					throw;
				}
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(6341276u), ex, (Dictionary<string, object>)null);
				ULS.SendTraceTag(2762257u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)10, "Error while trying to get details of app during license import. assetId:{0}; eToken:{1}; exception:{2}", new object[3]
				{
					assetId,
					formParameter3,
					ex.ToString()
				});
				return (StorefrontHugState)2;
			}
			SPAppLicense val3 = default(SPAppLicense);
			RequestStatus val4 = default(RequestStatus);
			if (!MarketplaceUtilities.TryVerifyEntitlement(formParameter3, formParameter, ref val3, ref val4))
			{
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(6341277u), "License token failed validation: " + formParameter3, (Dictionary<string, object>)null);
				return (StorefrontHugState)2;
			}
			if ((int)val4 != 1)
			{
				if ((int)val4 == 9)
				{
					string text = $"Office.com returned server error during token validation. eToken:{formParameter3}";
					((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(6341278u), text, (Dictionary<string, object>)null);
					ULS.SendTraceTag(1980554u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)10, text);
					return (StorefrontHugState)2;
				}
				string text2 = $"The token failed Office.com validation. responseStatus:{val4}; eToken:{formParameter3}";
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(6341279u), text2, (Dictionary<string, object>)null);
				ULS.SendTraceTag(1869086u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)10, text2);
				return (StorefrontHugState)3;
			}
			if (!MarketplaceUtilities.TryImportLicense(SPContext.Current.Web, val3, formParameter, formParameter2, val2.BasicDetails.Title, val2.BasicDetails.ThumbnailUrl, val2.BasicDetails.Publisher, val2.SubType))
			{
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(6341280u), "Unable to import license.", (Dictionary<string, object>)null);
				return (StorefrontHugState)2;
			}
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			return (StorefrontHugState)0;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected void PostHug()
	{
		bool flag = GetNumberFormParameter("download") == 1;
		bool flag2 = GetNumberFormParameter("manage") == 1;
		string sourcePageUrl = SPUtility.GetSourcePageUrl();
		if (flag)
		{
			AppDownload(isUpgrade: false, autoRedirect: false);
			if (!flag2)
			{
				SPUtility.Redirect("viewlsts.aspx#newest", (SPRedirectFlags)5, HttpContext.Current);
			}
		}
		else if (!flag2)
		{
			SPUtility.Redirect(sourcePageUrl, (SPRedirectFlags)0, HttpContext.Current);
		}
		if (flag2)
		{
			string formParameter = GetFormParameter("ProductID");
			RedirectToLicenseDetails(formParameter);
		}
	}

	protected void AppDownload(bool isUpgrade)
	{
		AppDownload(isUpgrade, autoRedirect: true);
	}

	protected void AppDownload(bool isUpgrade, bool autoRedirect)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Invalid comparison between I4 and Unknown
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Expected O, but got Unknown
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected O, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		SPReliabilityMonitor val = new SPReliabilityMonitor("Marketplace App Download", TaggingUtilities.ReserveTag(6854670u), TaggingUtilities.ReserveTag(6854671u), TaggingUtilities.ReserveTag(6854672u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			CheckFormDigest();
			string formParameter = GetFormParameter("appid");
			if (!isUpgrade)
			{
				string text = null;
				string text2 = null;
				string text3 = null;
				if (string.IsNullOrEmpty(formParameter))
				{
					formParameter = GetFormParameter("ProductID");
					text = GetFormParameter("PM");
					text2 = GetFormParameter("LC");
					text3 = GetFormParameter("AssetID");
				}
				else
				{
					text = GetFormParameter("bm");
					text2 = GetFormParameter("cm");
					text3 = GetFormParameter("appcatalogid");
				}
				int num = int.Parse(GetFormParameter("catalog"));
				SPAppMetadataDetail val2 = null;
				if (num == 0)
				{
					if (string.IsNullOrEmpty(text3))
					{
						string text4 = "No appCatalogId provided.";
						((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(577611278u), text4, (Dictionary<string, object>)null);
						ULS.SendTraceTag(577611277u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)10, text4);
						throw new SPException(text4);
					}
					OfficeProxy.GetAppDetails(text, text2, text3, ref val2);
				}
				else
				{
					SPCorporateCatalogUtils val3 = new SPCorporateCatalogUtils();
					SPCorporateCatalogAccessorBase corporateCatalog = val3.GetCorporateCatalog((SPAppMetadataCatalogType)num, ((UnsecuredLayoutsPageBase)this).Web);
					try
					{
						val2 = corporateCatalog.GetAppDetails(string.IsNullOrEmpty(text3) ? formParameter : text3);
					}
					finally
					{
						((IDisposable)corporateCatalog)?.Dispose();
					}
				}
				Guid guid = Guid.Empty;
				if (val2 != null)
				{
					guid = val2.ProductId;
				}
				bool flag = false;
				string text5 = default(string);
				if (!SPAppPermissionProvider.GetCheckRequiredRightsResult(((UnsecuredLayoutsPageBase)this).Web, SPAppPermissionProvider.CreatePermissionsXElement(val2.BasicDetails.PermissionsXML), guid, val2.BasicDetails.PermissionsXML, ref flag, ref text5))
				{
					string text6 = "User doesn't have the right permission to install the app." + text5;
					((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(577611276u), text6, (Dictionary<string, object>)null);
					ULS.SendTraceTag(577611275u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)10, text6);
					throw new SPException(text6);
				}
			}
			CultureInfo cultureInfo = CultureInfo.InvariantCulture;
			if (!isUpgrade)
			{
				string formParameter2 = GetFormParameter("InstallationLocale");
				if (!string.IsNullOrWhiteSpace(formParameter2))
				{
					try
					{
						cultureInfo = CultureInfo.GetCultureInfo(formParameter2);
					}
					catch (CultureNotFoundException)
					{
						string text7 = $"Unsupported installation locale: {cultureInfo}";
						((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(6854673u), text7, (Dictionary<string, object>)null);
						ULS.SendTraceTag(3547740u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)10, text7);
						throw;
					}
				}
			}
			if (2 == (int)Catalog)
			{
				SPOutOfBoxAppCatalog val4 = new SPOutOfBoxAppCatalog(SPContext.Current.Web);
				Uri uri = val4.InstallApp(formParameter);
				if (uri != null)
				{
					((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
					SPUtility.Redirect(uri.ToString(), (SPRedirectFlags)0, HttpContext.Current);
					return;
				}
			}
			else
			{
				string formParameter3 = GetFormParameter("oID");
				MarketplaceUtilities.TriggerAppInstall(SPContext.Current.Web, formParameter, Catalog, formParameter3, isUpgrade, cultureInfo);
			}
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
			if (autoRedirect)
			{
				SPUtility.Redirect("viewlsts.aspx#newest", (SPRedirectFlags)5, HttpContext.Current);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected string TaskGetAppPrice()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		string formParameter = GetFormParameter("appid");
		string formParameter2 = GetFormParameter("cm");
		string formParameter3 = GetFormParameter("bm");
		bool flag = GetNumberFormParameter("forsitelicense") == 1;
		int result = -1;
		if (!int.TryParse(GetFormParameter("seats"), NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_Storefront_InvalidSeatsString", new object[0]));
		}
		string empty = string.Empty;
		string empty2 = string.Empty;
		string empty3 = string.Empty;
		bool flag2 = flag;
		OfficeProxy.GetPriceForApp(formParameter3, formParameter2, formParameter, result, flag, ref empty, ref empty2, ref empty3, ref flag2);
		return Serializer.Shared.SerializeToJson((object)new string[4]
		{
			empty,
			empty2,
			empty3,
			flag2.ToString(CultureInfo.InvariantCulture)
		});
	}

	protected string TaskGetReviews()
	{
		string formParameter = GetFormParameter("appid");
		string formParameter2 = GetFormParameter("sort");
		string formParameter3 = GetFormParameter("filter");
		string formParameter4 = GetFormParameter("cm");
		List<OfficeReview> list = default(List<OfficeReview>);
		OfficeProxy.GetReviewsForApp(formParameter4, formParameter, formParameter2, formParameter3, ref list);
		return Serializer.Shared.SerializeToJson((object)list);
	}

	protected string TaskGetOfficeMarkets()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		GetOfficeMarkets(((Page)this).Request, out var markets, out var validDefaults);
		if (validDefaults)
		{
			return Serializer.Shared.SerializeToJson((object)markets);
		}
		SPException ex = new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "StorefrontNoDefaultMarketError", new object[0]));
		((Exception)(object)ex).Data["StorefrontExpectedErrorTag"] = TaggingUtilities.ReserveTag(9180993u);
		((Exception)(object)ex).Data["StorefrontErrorHeader"] = "4";
		((Exception)(object)ex).Data["Markets"] = Serializer.Shared.SerializeToJson((object)markets);
		throw ex;
	}

	protected string TaskGetMyApps()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected I4, but got Unknown
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Expected O, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected O, but got Unknown
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		string formParameter = GetFormParameter("sort");
		string formParameter2 = GetFormParameter("query");
		SPMyAppsCatalogType val = (SPMyAppsCatalogType)(Enum.TryParse<SPMyAppsCatalogType>(GetFormParameter("myappscatalog"), ignoreCase: true, out val) ? ((int)val) : 0);
		List<SPAppMetadata> list = null;
		bool tooMany = false;
		SPAppRequestStatus requestStatus = (SPAppRequestStatus)4;
		bool flag = false;
		SPMyAppsCatalogType val2 = val;
		switch ((int)val2)
		{
		case 4:
			requestStatus = (SPAppRequestStatus)143;
			flag = true;
			break;
		case 3:
			list = GetManageableApps(formParameter, formParameter2, out tooMany);
			break;
		case 2:
			list = GetCorporateMyApps(AppSubTypeToQuery, formParameter, formParameter2, filtered: false, promoted: false, out tooMany);
			MarketplaceUtilities.AddAppInstances(SPContext.Current.Web, list);
			break;
		case 1:
			list = GetMergedMyApps(AppSubTypeToQuery, formParameter, formParameter2, filtered: false, promoted: false, out tooMany);
			MarketplaceUtilities.AddAppInstances(SPContext.Current.Web, list);
			break;
		default:
			list = GetMergedMyApps(AppSubTypeToQuery, formParameter, formParameter2, filtered: true, promoted: false, out tooMany);
			MarketplaceUtilities.AddAppInstances(SPContext.Current.Web, list);
			if (list != null)
			{
				list = list.FindAll(DontFilterApp);
			}
			break;
		}
		if (flag)
		{
			list = GetRequestedApps(requestStatus, formParameter, formParameter2, out tooMany);
		}
		if (tooMany)
		{
			ULS.SendTraceTag(2409736u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)20, "Too many apps were returned when getting apps from catalog {0}.", new object[1] { ((object)val).ToString() });
			SPException ex = new SPException();
			((Exception)(object)ex).Data["StorefrontExpectedErrorTag"] = TaggingUtilities.ReserveTag(9180994u);
			((Exception)(object)ex).Data["StorefrontErrorHeader"] = "2";
			throw ex;
		}
		if ((list == null || list.Count <= 0) && !string.IsNullOrEmpty(formParameter2))
		{
			int num = 0;
			try
			{
				GetOfficeMarkets(((Page)this).Request, out var markets, out var validDefaults);
				if (validDefaults)
				{
					string text = string.Empty;
					string text2 = string.Empty;
					foreach (OfficeMarket item in markets)
					{
						if (item.IsDefault)
						{
							if (item.IsBillingMarket)
							{
								text2 = item.CountryRegion;
							}
							else
							{
								text = item.Culture;
							}
						}
					}
					List<SPAppMetadata> list2 = default(List<SPAppMetadata>);
					OfficeProxy.GetApps(text2, text, string.Empty, false, string.Empty, formParameter2, false, AppSubTypeToQuery, ref list2, ref num);
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1622747u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)10, "Searching in Office.com after 'MyApps' returned zero results resulted in an exception: {0}", new object[1] { ex2.ToString() });
				if (MarketplaceUtilities.IsCriticalException(ex2))
				{
					throw;
				}
			}
			SPException ex3 = new SPException();
			((Exception)(object)ex3).Data["StorefrontExpectedErrorTag"] = TaggingUtilities.ReserveTag(9180995u);
			((Exception)(object)ex3).Data["StorefrontErrorHeader"] = "1";
			((Exception)(object)ex3).Data["MarketplaceResults"] = num.ToString(CultureInfo.CurrentCulture);
			throw ex3;
		}
		return Serializer.Shared.SerializeToJson((object)list);
	}

	protected string TaskGetMyNewApps()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected I4, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		SPMyAppsCatalogType val = (SPMyAppsCatalogType)(Enum.TryParse<SPMyAppsCatalogType>(GetFormParameter("myappscatalog"), ignoreCase: true, out val) ? ((int)val) : 0);
		List<SPAppMetadata> list = null;
		SPMyAppsCatalogType val2 = val;
		switch ((int)val2)
		{
		case 2:
		{
			list = GetCorporateMyApps(AppSubTypeToQuery, string.Empty, string.Empty, filtered: true, promoted: true, out var _);
			MarketplaceUtilities.AddAppInstances(SPContext.Current.Web, list);
			list = list.FindAll(DontFilterApp);
			break;
		}
		default:
			list = GetOOBMyApps(string.Empty, string.Empty, promoted: true);
			break;
		}
		return Serializer.Shared.SerializeToJson((object)list);
	}

	protected string TaskCreateAppPrincipal()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		int num = SPRequestParameterUtility.TryGetValue<int>(((Page)this).Request, "catalog");
		if (num != 1 && num != 3)
		{
			throw new ArgumentException("Client-side solutions can only come from the Corporate Catalog", "catalog");
		}
		string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "appcatalogid");
		SPCorporateCatalogUtils val = new SPCorporateCatalogUtils();
		SPCorporateCatalogAccessorBase corporateCatalog = val.GetCorporateCatalog((SPAppMetadataCatalogType)num, SPContext.Current.Web);
		SPAppMetadataDetail appDetails;
		try
		{
			appDetails = corporateCatalog.GetAppDetails(value);
		}
		finally
		{
			((IDisposable)corporateCatalog)?.Dispose();
		}
		if (!appDetails.BasicDetails.IsClientSideSolution)
		{
			throw new ArgumentException("TaskCreateAppPrincipal should be called only for client-side solutions", "appCatalogId");
		}
		string text = Guid.NewGuid().ToString("D");
		SPInternalAppPrincipalCreationParameters val2 = new SPInternalAppPrincipalCreationParameters(text, appDetails.BasicDetails.Title);
		SPAppPrincipal val3 = SPAppPrincipalManager.GetManager(((UnsecuredLayoutsPageBase)this).Web).CreateAppPrincipal(val2);
		return val3.AppPrincipalInfo.Name;
	}

	protected void GoToOfficeUrl()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		OfficeServiceUrlType val = (OfficeServiceUrlType)(Enum.TryParse<OfficeServiceUrlType>(GetFormParameter("osut"), ignoreCase: true, out val) ? ((int)val) : 0);
		string webserviceUrl = OfficeServiceUrls.GetWebserviceUrl(val);
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		string[] allKeys = ((Control)(object)this).Page.Request.Params.AllKeys;
		foreach (string text in allKeys)
		{
			if (text.StartsWith("SPStorefrontQueryStringForward", StringComparison.OrdinalIgnoreCase))
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					stringBuilder.Append("&");
				}
				string arg = text.Replace("SPStorefrontQueryStringForward", string.Empty);
				string formParameter = GetFormParameter(text);
				stringBuilder.AppendFormat("{0}={1}", arg, SPHttpUtility.UrlKeyValueEncode(formParameter));
			}
		}
		string formParameter2 = GetFormParameter("clid");
		string empty = string.Empty;
		try
		{
			CultureInfo cultureInfo = new CultureInfo(formParameter2);
			empty = cultureInfo.LCID.ToString(CultureInfo.InvariantCulture);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1980555u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)10, "The lc string (\"{0}\") sent from the client is incorrect, defaulting to 1033. Exception:{1}", new object[2]
			{
				formParameter2,
				ex.ToString()
			});
			throw;
		}
		string format = (flag ? "{0}={1}" : "&{0}={1}");
		stringBuilder.AppendFormat(format, "clid", empty);
		if (GetNumberFormParameter("SPDeployID") == 1)
		{
			stringBuilder.AppendFormat("&{0}={1}", "SPDeployID", MarketplaceUtilities.GetDeploymentId(SPContext.Current.Web).ToString("B", CultureInfo.InvariantCulture));
		}
		stringBuilder.AppendFormat("&{0}={1}", "client", OfficeProxy.ClientId);
		stringBuilder.AppendFormat("&{0}={1}", "cv", OfficeProxy.ContractVersion.ToString());
		OfficeProxySettings officeProxySettings = OfficeProxySettings.GetOfficeProxySettings();
		if ((SPPersistedObject)(object)officeProxySettings != (SPPersistedObject)null && !string.IsNullOrWhiteSpace(officeProxySettings.FederationProvider))
		{
			stringBuilder.AppendFormat("&{0}={1}", "fp", officeProxySettings.FederationProvider);
		}
		SPUtility.Redirect(webserviceUrl, (SPRedirectFlags)1, HttpContext.Current, stringBuilder.ToString());
	}

	protected void SetCookie()
	{
		string text = GetFormParameter("cm");
		try
		{
			text = new CultureInfo(text).Name;
		}
		catch (CultureNotFoundException)
		{
			ULS.SendTraceTag(3547742u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)10, "Unsupported content market: {0}", new object[1] { text });
			throw;
		}
		string text2 = GetFormParameter("bm");
		try
		{
			text2 = new RegionInfo(text2).Name;
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(3547744u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)10, "Unsupported billing market: {0}", new object[1] { text2 });
		}
		string key = "cm" + CultureInfo.CurrentUICulture.Name;
		((Page)this).Response.Cookies["StorefrontCookie"][key] = text;
		((Page)this).Response.Cookies["StorefrontCookie"]["bm"] = text2;
		((Page)this).Response.Cookies["StorefrontCookie"].Expires = DateTime.Now.AddYears(1);
		if (!SPFarm.CheckFlag((ServerDebugFlags)114))
		{
			Uri contextUri = SPAlternateUrl.ContextUri;
			if (contextUri != null && string.Equals(Uri.UriSchemeHttps, contextUri.Scheme, StringComparison.OrdinalIgnoreCase))
			{
				((Page)this).Response.Cookies["StorefrontCookie"].Secure = true;
			}
			((Page)this).Response.Cookies["StorefrontCookie"].HttpOnly = true;
		}
	}

	internal List<SPAppMetadata> GetMergedMyApps(SPAppSubtype subtype, string sort, string query, bool filtered, bool promoted, out bool tooMany)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		List<SPAppMetadata> list = new List<SPAppMetadata>();
		list.AddRange(GetOOBMyApps(sort, query, promoted));
		List<SPAppMetadata> corporateMyApps = GetCorporateMyApps(subtype, sort, query, filtered, promoted, out tooMany);
		if (tooMany)
		{
			return null;
		}
		if (promoted)
		{
			list = MergePromoted(list, corporateMyApps);
		}
		else
		{
			list = MergeSortedSPAppMetadataLists(list, corporateMyApps, StorefrontSortToSPAppSortingCriterion(sort));
			List<SPAppMetadata> entitledApps = GetEntitledApps(subtype, sort, query, filtered, out tooMany);
			if (tooMany)
			{
				return null;
			}
			list = MergeSortedSPAppMetadataLists(list, entitledApps, StorefrontSortToSPAppSortingCriterion(sort));
		}
		tooMany = false;
		return list;
	}

	internal List<SPAppMetadata> GetEntitledApps(SPAppSubtype subtype, string sort, string query, bool filtered, out bool tooMany)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected O, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected O, but got Unknown
		List<SPAppMetadata> list = new List<SPAppMetadata>();
		if (filtered && !IsUserAbleToInstallApps())
		{
			tooMany = false;
			return list;
		}
		try
		{
			SPAppLicenseManager val = new SPAppLicenseManager(SPContext.Current.Web);
			IEnumerable<SPQueryableBasicAppInfo> entitledApps = val.GetEntitledApps(subtype);
			SPComparableAppInfo[] array = new List<SPComparableAppInfo>((IEnumerable<SPComparableAppInfo>)entitledApps).ToArray();
			if (array.Length >= 2000)
			{
				tooMany = true;
				return list;
			}
			SPComparableAppInfo.SortAppInfos(array, StorefrontSortToSPAppSortingCriterion(sort));
			array = SPComparableAppInfo.SearchAppInfos(array, query);
			Dictionary<Guid, SPQueryableBasicAppInfo> dictionary = new Dictionary<Guid, SPQueryableBasicAppInfo>();
			SPComparableAppInfo[] array2 = array;
			foreach (SPComparableAppInfo val2 in array2)
			{
				SPQueryableBasicAppInfo val3 = (SPQueryableBasicAppInfo)(object)((val2 is SPQueryableBasicAppInfo) ? val2 : null);
				if (val3 != null)
				{
					dictionary.Add(val3.ProductId, val3);
				}
				if (dictionary.Count >= 241)
				{
					ULS.SendTraceTag(2409737u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)100, "SPAppLicenseManager.GetEntitledApps returned more than {0} apps.", new object[1] { 240 });
					break;
				}
			}
			IEnumerable<SPDisplayableEntitledAppInfo> enumerable = val.BulkGetEntitledAppInfos(dictionary);
			foreach (SPDisplayableEntitledAppInfo item in enumerable)
			{
				SPAppMetadata val4 = new SPAppMetadata();
				val4.Title = ((SPComparableAppInfo)item).AppName;
				val4.Publisher = item.ProviderName;
				val4.Catalog = (SPAppMetadataCatalogType)0;
				val4.ThumbnailUrl = item.IconUrl.ToString();
				val4.ProductId = ((SPQueryableBasicAppInfo)item).ProductId;
				val4.AssetId = item.AssetId;
				OfficeLicense val5 = new OfficeLicense();
				val5.AppearanceDate = ((SPComparableAppInfo)item).AppearanceDate;
				val5.BillingMarket = item.BillingMarket;
				val5.ContentMarket = item.ContentMarket;
				val4.License = val5;
				list.Add(val4);
			}
			MarketplaceUtilities.CheckPrerequisites(list, SPContext.Current.Web);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1413538u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)10, "An exception was thrown while trying to get the entitled apps. Exception:{0}", new object[1] { ex.ToString() });
			if (MarketplaceUtilities.IsCriticalException(ex))
			{
				throw;
			}
		}
		tooMany = false;
		return list;
	}

	internal static List<SPAppMetadata> GetManageableApps(string sort, string query, out bool tooMany)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected O, but got Unknown
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected O, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected I4, but got Unknown
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		List<SPAppMetadata> list = new List<SPAppMetadata>();
		try
		{
			SPAppLicenseManager val = new SPAppLicenseManager(SPContext.Current.Web);
			IEnumerable<SPQueryableManageableAppInfo> manageableApps = val.GetManageableApps();
			SPComparableAppInfo[] array = new List<SPComparableAppInfo>((IEnumerable<SPComparableAppInfo>)manageableApps).ToArray();
			if (array.Length >= 2000)
			{
				tooMany = true;
				return list;
			}
			SPComparableAppInfo.SortAppInfos(array, StorefrontSortToSPAppSortingCriterion(sort));
			array = SPComparableAppInfo.SearchAppInfos(array, query);
			Dictionary<Guid, SPQueryableManageableAppInfo> dictionary = new Dictionary<Guid, SPQueryableManageableAppInfo>();
			SPComparableAppInfo[] array2 = array;
			foreach (SPComparableAppInfo val2 in array2)
			{
				SPQueryableManageableAppInfo val3 = (SPQueryableManageableAppInfo)(object)((val2 is SPQueryableManageableAppInfo) ? val2 : null);
				if (val3 != null)
				{
					dictionary.Add(val3.ProductId, val3);
				}
				if (dictionary.Count >= 241)
				{
					ULS.SendTraceTag(2409738u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)100, "SPAppLicenseManager.GetManageableApps returned more than {0} apps.", new object[1] { 240 });
					break;
				}
			}
			IEnumerable<SPDisplayableManageableAppInfo> enumerable = val.BulkGetManageableAppInfos(dictionary);
			foreach (SPDisplayableManageableAppInfo item in enumerable)
			{
				SPAppLicense val4 = SPAppLicense.CreateAppLicenseFromEntitlementToken(item.RawXMLEntitlementToken, item.ContentMarket, item.BillingMarket, (XElement)null);
				SPAppMetadata val5 = new SPAppMetadata();
				val5.Title = ((SPComparableAppInfo)item).AppName;
				val5.Publisher = item.ProviderName;
				val5.Catalog = (SPAppMetadataCatalogType)0;
				val5.ThumbnailUrl = item.IconUrl.ToString();
				val5.ProductId = ((SPQueryableManageableAppInfo)item).ProductId;
				val5.AssetId = item.AssetId;
				OfficeLicense val6 = new OfficeLicense();
				val6.AppearanceDate = ((SPComparableAppInfo)item).AppearanceDate;
				val6.LicenseType = (int)((SPQueryableManageableAppInfo)item).LicenseType;
				val6.IsTokenExpired = ((SPQueryableManageableAppInfo)item).IsTokenExpired;
				val6.IsExpired = ((SPQueryableManageableAppInfo)item).IsLicenseExpired;
				val6.BillingMarket = item.BillingMarket;
				val6.ContentMarket = item.ContentMarket;
				val6.SubscriptionStatus = val4.SubscriptionStatus;
				val5.License = val6;
				list.Add(val5);
			}
			MarketplaceUtilities.CheckPrerequisites(list, SPContext.Current.Web);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1413539u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)10, "An exception was thrown while trying to get the entitled apps. Exception:{0}", new object[1] { ex.ToString() });
			if (MarketplaceUtilities.IsCriticalException(ex))
			{
				throw;
			}
		}
		tooMany = false;
		return list;
	}

	internal static List<SPAppMetadata> GetRequestedApps(SPAppRequestStatus requestStatus, string sort, string query, out bool tooMany)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		List<SPAppMetadata> list = new List<SPAppMetadata>();
		CorporateCatalogSortOption sort2 = StorefrontSortToCorporateCatalogSort(sort);
		list = TryGetRequestedApps(requestStatus, sort2, query, 241, out tooMany);
		if (tooMany)
		{
			return null;
		}
		return list;
	}

	internal List<SPAppMetadata> GetCorporateMyApps(SPAppSubtype subtype, string sort, string query, bool filtered, bool promoted, out bool tooMany)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		List<SPAppMetadata> result = new List<SPAppMetadata>();
		SPCorporateCatalogUtils val = new SPCorporateCatalogUtils();
		if ((!val.IsTenantCorporateCatalogOn(SPContext.Current.Web) && !val.IsSiteCollectionCorporateCatalogOn(SPContext.Current.Web)) || (filtered && !IsUserAbleToInstallApps()))
		{
			tooMany = false;
			return result;
		}
		if (promoted)
		{
			result = TryGetFeaturedAppsFromCorporateCatalog(subtype, 8);
		}
		else
		{
			result = TryGetAppsFromCorporateCatalog(subtype, string.Empty, sort, query, 241, out tooMany);
			if (tooMany)
			{
				return null;
			}
		}
		MarketplaceUtilities.CheckPrerequisites(result, SPContext.Current.Web);
		tooMany = false;
		return result;
	}

	internal static List<SPAppMetadata> GetOOBMyApps(string sort, string query, bool promoted)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		SPOutOfBoxAppCatalog val = new SPOutOfBoxAppCatalog(SPContext.Current.Web);
		val.Sorted = string.CompareOrdinal(sort, "0") == 0;
		if (promoted)
		{
			return val.GetPopularApps(8);
		}
		return val.GetApps(string.Empty, query, 2000);
	}

	private static List<OfficeCategory> TryGetCategoriesFromCorporateCatalog(SPAppMetadataCatalogType catalog)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		List<OfficeCategory> result = null;
		try
		{
			SPCorporateCatalogUtils val = new SPCorporateCatalogUtils();
			ISPCorporateCatalogAccessor corporateCatalog = (ISPCorporateCatalogAccessor)(object)val.GetCorporateCatalog(catalog, SPContext.Current.Web);
			try
			{
				result = corporateCatalog.GetCategories();
			}
			finally
			{
				((IDisposable)corporateCatalog)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1607008u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)10, "An exception was thrown while retrieving App categories from Corporate Catalog. {0}", new object[1] { ex.ToString() });
			if (MarketplaceUtilities.IsCriticalException(ex))
			{
				throw;
			}
			result = new List<OfficeCategory>();
		}
		return result;
	}

	private static List<SPAppMetadata> TryGetAppsFromCorporateCatalog(SPAppSubtype subtype, string category, string sort, string query, int maxApps, out bool tooMany)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		List<SPAppMetadata> list = null;
		CorporateCatalogSortOption val = StorefrontSortToCorporateCatalogSort(sort);
		tooMany = false;
		try
		{
			List<SPAppMetadata> list2 = new List<SPAppMetadata>();
			if (SPSiteCollectionCorporateCatalogAccessor.IsCorporateCatalogOn(SPContext.Current.Web, false))
			{
				SPSiteCollectionCorporateCatalogAccessor val2 = new SPSiteCollectionCorporateCatalogAccessor(SPContext.Current.Web);
				try
				{
					list2 = ((SPCorporateCatalogAccessorBase)val2).GetApps(subtype, category, val, query, (uint)maxApps, ref tooMany);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			if (SPTenantCorporateCatalogAccessor.IsCorporateCatalogOn(SPContext.Current.Web))
			{
				SPTenantCorporateCatalogAccessor val3 = new SPTenantCorporateCatalogAccessor(SPContext.Current.Web);
				try
				{
					if (list2.Count < maxApps)
					{
						list = ((SPCorporateCatalogAccessorBase)val3).GetApps(subtype, category, val, query, (uint)maxApps, ref tooMany);
						if (list2 != null && list2.Count > 0)
						{
							list = MergeSortedSPAppMetadataLists(list, list2, StorefrontSortToSPAppSortingCriterion(sort), maxApps);
						}
					}
					else
					{
						list = list2;
					}
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			else
			{
				list = list2;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1607009u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)10, "An exception was thrown while retrieving Apps from Corporate Catalog. {0}", new object[1] { ex.ToString() });
			if (MarketplaceUtilities.IsCriticalException(ex))
			{
				throw;
			}
			list = new List<SPAppMetadata>();
		}
		return list;
	}

	private static List<SPAppMetadata> TryGetFeaturedAppsFromCorporateCatalog(SPAppSubtype subtype, int maxApps)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		List<SPAppMetadata> result = null;
		try
		{
			SPTenantCorporateCatalogAccessor val = new SPTenantCorporateCatalogAccessor(SPContext.Current.Web);
			try
			{
				result = ((SPCorporateCatalogAccessorBase)val).GetFeaturedApps(subtype, (uint)maxApps);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1607010u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)10, "An exception was thrown while retrieving featured Apps from Corporate Catalog. {0}", new object[1] { ex.ToString() });
			if (MarketplaceUtilities.IsCriticalException(ex))
			{
				throw;
			}
			result = new List<SPAppMetadata>();
		}
		return result;
	}

	private static List<SPAppMetadata> TryGetRequestedApps(SPAppRequestStatus requestStatus, CorporateCatalogSortOption sort, string query, int maxApps, out bool tooMany)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		List<SPAppMetadata> list = null;
		tooMany = false;
		try
		{
			return SPAppRequestsAccessor.GetRequestedApps(SPContext.Current.Web, SPContext.Current.Web.CurrentUser, query, requestStatus, sort, (uint)maxApps, ref tooMany);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1980553u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)10, "An exception was thrown while retrieving requests from Request Catalog. {0}", new object[1] { ex.ToString() });
			if (MarketplaceUtilities.IsCriticalException(ex))
			{
				throw;
			}
			return new List<SPAppMetadata>();
		}
	}

	private static void GetOfficeMarkets(HttpRequest request, out List<OfficeMarket> markets, out bool validDefaults)
	{
		string text = null;
		string text2 = null;
		if (request.Cookies["StorefrontCookie"] != null)
		{
			string key = "cm" + CultureInfo.CurrentUICulture.Name;
			text = request.Cookies["StorefrontCookie"][key];
			text2 = request.Cookies["StorefrontCookie"]["bm"];
		}
		OfficeProxy.GetMarkets(text2, text, GetUserIP(HttpContext.Current), ref markets, ref validDefaults);
	}

	protected string TryRunTask(TryGetOutput taskMethod, string reliabilityName, uint startTag, uint successTag, uint unexpectedFailureTag)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		string result = string.Empty;
		SPReliabilityMonitor val = new SPReliabilityMonitor(reliabilityName, startTag, successTag, unexpectedFailureTag, (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			SPReliabilityMonitor val2 = new SPReliabilityMonitor("Storefront Page Task", TaggingUtilities.ReserveTag(6341281u), TaggingUtilities.ReserveTag(6341282u), TaggingUtilities.ReserveTag(6341283u), (SPLogType)0, (Dictionary<string, object>)null);
			try
			{
				result = taskMethod();
				((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
				((SPReliabilityMonitorBase)val2).Success((Dictionary<string, object>)null);
			}
			catch (Exception ex)
			{
				if (MarketplaceUtilities.IsCriticalException(ex))
				{
					((SPReliabilityMonitorBase)val).UnexpectedFailure(ex, (Dictionary<string, object>)null);
					((SPReliabilityMonitorBase)val2).UnexpectedFailure(ex, (Dictionary<string, object>)null);
					throw;
				}
				Exception ex2 = default(Exception);
				string errorMessageFromException = SPUtility.GetErrorMessageFromException(ex, false, ref ex2);
				bool flag = true;
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				if (ex.Data != null)
				{
					if (ex.Data.Contains("StorefrontErrorHeader"))
					{
						((Page)this).Response.Headers["StorefrontErrorHeader"] = ex.Data["StorefrontErrorHeader"].ToString();
						flag = false;
					}
					else
					{
						((Page)this).Response.Headers["StorefrontErrorHeader"] = "0";
					}
					foreach (DictionaryEntry datum in ex.Data)
					{
						dictionary.Add(datum.Key.ToString(), datum.Value.ToString());
					}
				}
				DictionaryForceSet(dictionary, "Message", errorMessageFromException);
				DictionaryForceSet(dictionary, "CorrelationId", SPMonitoredScope.Current.Id.ToString("B", CultureInfo.InvariantCulture));
				DictionaryForceSet(dictionary, "Date", DateTime.Now.ToString(CultureInfo.CurrentCulture));
				result = Serializer.Shared.SerializeToJson((object)dictionary);
				if (ex.Data != null && ex.Data.Contains("StorefrontExpectedErrorTag"))
				{
					((SPReliabilityMonitorBase)val).ExpectedFailure((uint)ex.Data["StorefrontExpectedErrorTag"], ex, (Dictionary<string, object>)null);
				}
				else
				{
					((SPReliabilityMonitorBase)val).UnexpectedFailure(ex, (Dictionary<string, object>)null);
				}
				((SPReliabilityMonitorBase)val2).ExpectedFailure(TaggingUtilities.ReserveTag(6341312u), ex, (Dictionary<string, object>)null);
				if (flag)
				{
					ULS.SendTraceTag(1112134u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)10, "An exception was thrown while running task '{0}'. {1}", new object[2]
					{
						task,
						ex.ToString()
					});
				}
				else
				{
					ULS.SendTraceTag(9180996u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)50, "An expected exception was thrown while running task '{0}'. {1}", new object[2]
					{
						task,
						ex.ToString()
					});
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return result;
	}

	internal string WriteStorefrontContext(StorefrontHugState hugPostBack)
	{
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		string empty = string.Empty;
		string sourcePageUrl = SPUtility.GetSourcePageUrl(ref empty);
		string text = "'{0}':'{1}'";
		string text2 = text + ",";
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(text2, "LicensePurchase", IsAdminSite.ToString(CultureInfo.InvariantCulture));
		stringBuilder.AppendFormat(text2, "WebLanguage", CultureInfo.CurrentUICulture.Name);
		stringBuilder.AppendFormat(text2, "Source", SPHttpUtility.EcmaScriptStringLiteralEncode(sourcePageUrl));
		stringBuilder.AppendFormat(text2, "SourceName", SPHttpUtility.EcmaScriptStringLiteralEncode(empty));
		stringBuilder.AppendFormat(text2, "ValidDeployment", ValidDeployment.ToString(CultureInfo.InvariantCulture));
		stringBuilder.AppendFormat(text2, "CanInstallApps", CanInstallApps.ToString(CultureInfo.InvariantCulture));
		stringBuilder.AppendFormat(text2, "IsAppWeb", SPContext.Current.Web.IsAppWeb.ToString(CultureInfo.InvariantCulture));
		stringBuilder.AppendFormat(text2, "InstallRights", SPAppAdministrationSecurityContext.CheckForInstallRights(SPContext.Current.Web).ToString(CultureInfo.InvariantCulture));
		stringBuilder.AppendFormat(text2, "ImportRights", SPAppLicenseManager.CheckForImportLicenseRights(SPContext.Current.Web).ToString(CultureInfo.InvariantCulture));
		stringBuilder.AppendFormat(text2, "FullPage", fullPage.ToString(CultureInfo.InvariantCulture));
		stringBuilder.AppendFormat(text2, "PageName", SPHttpUtility.EcmaScriptStringLiteralEncode(PageName));
		stringBuilder.AppendFormat(text2, "IsCorporateCatalogOn", SPTenantCorporateCatalogAccessor.IsCorporateCatalogOn(SPContext.Current.Web).ToString(CultureInfo.InvariantCulture));
		stringBuilder.AppendFormat(text2, "IsCentralAdmin", IsCentralAdmin);
		stringBuilder.AppendFormat(text2, "IsTenantAdmin", IsTenantAdmin);
		stringBuilder.AppendFormat(text2, "IsReadOnlyWeb", SPContext.Current.Web.Site.ReadOnly.ToString(CultureInfo.InvariantCulture));
		stringBuilder.AppendFormat(text2, "HasManageWeb", ((SPSecurableObject)SPContext.Current.Web).DoesUserHavePermissions((SPBasePermissions)1073741824).ToString(CultureInfo.InvariantCulture));
		stringBuilder.AppendFormat(text2, "HasManageList", ((SPSecurableObject)SPContext.Current.Web).DoesUserHavePermissions((SPBasePermissions)2048).ToString(CultureInfo.InvariantCulture));
		WriteSpecificStorefrontContext(hugPostBack, stringBuilder, text2);
		stringBuilder.AppendFormat(text, "ShowMOEs", ShowMOEs.ToString(CultureInfo.InvariantCulture));
		return string.Format(CultureInfo.InvariantCulture, "StorefrontContextParams={{{0}}}; function getStorefrontContext(){{return StorefrontContextParams;}}", new object[1] { stringBuilder.ToString() });
	}

	internal virtual void WriteSpecificStorefrontContext(StorefrontHugState hugPostBack, StringBuilder contextBuilder, string keyValueFormat)
	{
	}

	protected bool IsUserAbleToPurchaseApps()
	{
		try
		{
			if (IsCorporateCatalogSite || IsAdminSite)
			{
				return true;
			}
			return SPMarketplaceSettings.IsAppAcquisitionEnabled(SPContext.Current.Web);
		}
		catch (Exception ex)
		{
			if (MarketplaceUtilities.IsCriticalException(ex))
			{
				throw;
			}
			return true;
		}
	}

	protected int GetNumberFormParameter(string key)
	{
		int result = 0;
		string formParameter = GetFormParameter(key);
		int.TryParse(formParameter, NumberStyles.Integer, CultureInfo.InvariantCulture, out result);
		return result;
	}

	protected bool TryGetNumberFormParameter(string key, out int num)
	{
		num = 0;
		string formParameter = GetFormParameter(key);
		if (string.IsNullOrEmpty(formParameter))
		{
			return false;
		}
		int.TryParse(formParameter, NumberStyles.Integer, CultureInfo.InvariantCulture, out num);
		return true;
	}

	protected string GetFormParameter(string key)
	{
		return SPUtility.GetFormParameter(key);
	}

	protected static void CheckFormDigest()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PageSecurityValidationFailed", new object[0]));
		}
	}

	protected bool IsUserAbleToInstallApps()
	{
		if (SPAppAdministrationSecurityContext.CheckForInstallRights(SPContext.Current.Web) && CanInstallApps && ValidDeployment)
		{
			return !SPContext.Current.Web.IsAppWeb;
		}
		return false;
	}

	internal static void RedirectToAppDetails(string appId, SPAppMetadataCatalogType catalog, string billingMarket, string contentMarket)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		string text = StorefrontUrl.ConstructWebRelativeBaseUrl();
		string empty = string.Empty;
		string sourcePageUrl = SPUtility.GetSourcePageUrl(ref empty);
		string text2 = StorefrontUrl.ConstructDetailsQueryString(sourcePageUrl, empty, appId, catalog, billingMarket, contentMarket);
		SPUtility.Redirect(text, (SPRedirectFlags)0, HttpContext.Current, text2);
	}

	internal static void RedirectToLicenseDetails(string productId)
	{
		string format = "SpecificAppLicenseManagement.aspx?ProductId={0}";
		format = string.Format(CultureInfo.InvariantCulture, format, new object[1] { productId });
		if (IsCentralAdmin)
		{
			format = SPUrlUtility.CombineUrl(SPContext.Current.Web.Url, "/_admin/CA_" + format);
			SPUtility.Redirect(format, (SPRedirectFlags)0, HttpContext.Current);
			return;
		}
		if (IsTenantAdmin)
		{
			format = "TA_" + format;
		}
		SPUtility.Redirect(format, (SPRedirectFlags)5, HttpContext.Current);
	}

	internal static CorporateCatalogSortOption StorefrontSortToCorporateCatalogSort(string sort)
	{
		return (CorporateCatalogSortOption)(sort switch
		{
			"1" => 1, 
			_ => 0, 
		});
	}

	internal static SPAppSortingCriterion StorefrontSortToSPAppSortingCriterion(string sort)
	{
		return (SPAppSortingCriterion)(sort switch
		{
			"1" => 1, 
			_ => 0, 
		});
	}

	internal static List<SPAppMetadata> MergeSortedSPAppMetadataLists(List<SPAppMetadata> sortedlist1, List<SPAppMetadata> sortedlist2, SPAppSortingCriterion sortingCriterion)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return MergeSortedSPAppMetadataLists(sortedlist1, sortedlist2, sortingCriterion, int.MaxValue);
	}

	private static List<SPAppMetadata> MergeSortedSPAppMetadataLists(List<SPAppMetadata> sortedlist1, List<SPAppMetadata> sortedlist2, SPAppSortingCriterion sortingCriterion, int outputSize)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected I4, but got Unknown
		List<SPAppMetadata> list = new List<SPAppMetadata>();
		if (sortedlist1 == null || sortedlist2 == null)
		{
			return list;
		}
		int num = 0;
		int num2 = 0;
		while (num < sortedlist1.Count || num2 < sortedlist2.Count)
		{
			SPAppMetadata val = ((num < sortedlist1.Count) ? sortedlist1[num] : null);
			SPAppMetadata val2 = ((num2 < sortedlist2.Count) ? sortedlist2[num2] : null);
			bool flag = false;
			bool flag2 = false;
			if (val == null)
			{
				list.Add(val2);
				flag2 = true;
			}
			else if (val2 == null)
			{
				list.Add(val);
				flag = true;
			}
			else
			{
				switch ((int)sortingCriterion)
				{
				case 1:
					if (val.License == null)
					{
						list.Add(val);
						flag = true;
					}
					else if (val2.License == null)
					{
						list.Add(val2);
						flag2 = true;
					}
					else if (DateTime.Compare(val.License.AppearanceDate, val2.License.AppearanceDate) >= 0)
					{
						list.Add(val);
						flag = true;
					}
					else
					{
						list.Add(val2);
						flag2 = true;
					}
					break;
				default:
				{
					CaseInsensitiveComparer caseInsensitiveComparer = new CaseInsensitiveComparer(CultureInfo.CurrentCulture);
					if (caseInsensitiveComparer.Compare(val.Title, val2.Title) <= 0)
					{
						list.Add(val);
						flag = true;
					}
					else
					{
						list.Add(val2);
						flag2 = true;
					}
					break;
				}
				}
			}
			if (flag)
			{
				num++;
			}
			else
			{
				if (!flag2)
				{
					break;
				}
				num2++;
			}
			if (list.Count == outputSize)
			{
				break;
			}
		}
		return list;
	}

	internal static List<SPAppMetadata> MergePromoted(List<SPAppMetadata> sortedlist1, List<SPAppMetadata> sortedlist2)
	{
		if (sortedlist1 == null || sortedlist1.Count == 0)
		{
			return sortedlist2;
		}
		if (sortedlist2 == null || sortedlist2.Count == 0)
		{
			return sortedlist1;
		}
		List<SPAppMetadata> list = new List<SPAppMetadata>();
		int num = 0;
		int num2 = 0;
		bool flag = true;
		bool flag2 = true;
		do
		{
			if (flag)
			{
				list.Add(sortedlist1[num++]);
			}
			if (flag2)
			{
				list.Add(sortedlist2[num2++]);
			}
			flag = num < sortedlist1.Count;
			flag2 = num2 < sortedlist2.Count;
		}
		while (flag || flag2);
		return list;
	}

	internal static bool DontFilterApp(SPAppMetadata metadata)
	{
		bool flag = metadata.Instance != null && ((SPStorefrontData)metadata.Instance).HasData();
		if (metadata.PrerequisitesMet)
		{
			return !flag;
		}
		return false;
	}

	internal static void DictionaryForceSet(Dictionary<string, string> dictionary, string key, string value)
	{
		if (!dictionary.ContainsKey(key))
		{
			dictionary.Add(key, value);
		}
		else
		{
			dictionary[key] = value;
		}
	}

	internal static string GetUserIP(HttpContext context)
	{
		if (context == null)
		{
			return null;
		}
		HttpRequest request = context.Request;
		string text = request.ServerVariables["HTTP_X_FORWARDED_FOR"];
		if (string.IsNullOrEmpty(text))
		{
			text = request.ServerVariables["REMOTE_ADDR"];
		}
		return text;
	}
}
