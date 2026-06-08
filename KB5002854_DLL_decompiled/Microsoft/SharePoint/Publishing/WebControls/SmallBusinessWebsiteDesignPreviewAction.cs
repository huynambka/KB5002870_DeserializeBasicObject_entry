using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Mobile;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SmallBusinessWebsiteDesignPreviewAction : SmallBusinessWebsiteControlBase, IFormDelegateControlSource
{
	private static void SetAlternateCssUrl(SPWeb web, DesignPackageInfo info)
	{
		string text = HttpContext.Current.Request.QueryString["layoutUrl"];
		if (text == null)
		{
			return;
		}
		string fileName = Path.GetFileName(text);
		string cssUrl = SmallBusinessWebsiteFeature.GetAlternateCssUrl(fileName);
		if (info.PackageGuid != Guid.Empty)
		{
			cssUrl = SPUrlUtility.CombineUrl(web.Site.GetSmallBusinessCurrentlyAppliedPackageUrl(info), cssUrl);
		}
		else
		{
			cssUrl = SPUrlUtility.CombineUrl(web.ServerRelativeUrl, "_catalogs/masterpage" + "/" + cssUrl);
		}
		if (!web.TryGetFile(cssUrl, out var _))
		{
			return;
		}
		CommonUtilities.RunWithElevatedSiteAndWebEx(web.Site, web, allowUnsafeUpdates: true, isImpersonationStateCheckBypassed: false, delegate(SPSite elevatedSite, SPWeb elevatedWeb, bool refreshSite)
		{
			CmsSecurityUtilities.RunWithAllowUnsafeUpdates(elevatedWeb, delegate
			{
				elevatedWeb.AlternateCssUrl = SmallBusinessWebsiteFeature.GetVersionedFileUrl(cssUrl);
				elevatedWeb.Update();
			});
		});
	}

	void IFormDelegateControlSource.OnFormInit(object objOfInterest)
	{
		ULS.SendTraceTag(2126277u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SmallBusinessWebsiteDesignPreviewAction: OnFormInit invoked.");
		if (!(objOfInterest is Tuple<SPWeb, StateBag> { Item1: var item } tuple))
		{
			ULS.SendTraceTag(2126278u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "objOfInterest was either null or an invalid type in SmallBusinessWebsiteDesignPreviewAction.OnFormInit");
		}
		else
		{
			if (item == null)
			{
				return;
			}
			StateBag item2 = tuple.Item2;
			if (item2 == null)
			{
				ULS.SendTraceTag(2126279u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "ViewState was null in SmallBusinessWebsiteDesignPreviewAction.OnFormInit");
				return;
			}
			item2["__ApplyMasterpageSettingToSystemMasterpage"] = false;
			item2["__OverrideThemesLocation"] = true;
			item2["__NewThemesLocation"] = "Installed Designs";
			ULS.SendTraceTag(2126280u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ViewState was updated in SmallBusinessWebsiteDesignPreviewAction.OnFormInit");
			string text = Page.Request["designGuid"];
			string text2 = Page.Request["designVersion"];
			DesignPackageInfo info;
			if (text != null && text2 != null && Guid.TryParse(text, out var result) && Version.TryParse(text2.Replace("v", ""), out var result2))
			{
				info = new DesignPackageInfo(string.Empty, result, result2.Major, result2.Minor);
				item2["designGuid"] = result;
				item2["designVersion"] = result2;
			}
			else
			{
				info = new DesignPackageInfo();
			}
			if (!Page.IsPostBack)
			{
				SetAlternateCssUrl(item, info);
			}
		}
	}

	private static void SetMobileMasterPage(SPWeb web)
	{
		string text = HttpContext.Current.Request.QueryString["layoutUrl"];
		if (text == null)
		{
			return;
		}
		string mobileMasterPageUrl = SmallBusinessWebsiteFeature.GetMobileMasterPageUrl(text);
		if (web.GetFile(mobileMasterPageUrl).Exists)
		{
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(web);
			if (publishingWeb.CustomMasterUrl is CustomMasterUrlProperty customMasterUrlProperty)
			{
				MasterPageMappingsFile masterPageMappingsFile = new MasterPageMappingsFile(web);
				masterPageMappingsFile["FallbackMobile"].MasterPageUrl = mobileMasterPageUrl;
				customMasterUrlProperty.SetMappingsFile = true;
				customMasterUrlProperty.MappingsFile = masterPageMappingsFile;
				masterPageMappingsFile.UpdateSingleChannel("FallbackMobile");
			}
		}
	}

	private static void CheckInFilesInPackage(SPWeb web, DesignPackageInfo info)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		SPFolder masterPageGalleryPackageFolder = DesignPackageUtilities.GetMasterPageGalleryPackageFolder(web, info);
		if (!masterPageGalleryPackageFolder.Exists)
		{
			return;
		}
		foreach (SPFile item in (SPBaseCollection)masterPageGalleryPackageFolder.Files)
		{
			SPFile val = item;
			if ((int)val.CheckOutType != 2)
			{
				ULS.SendTraceTag(2129987u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SmallBusinessWebsiteDesignPreviewAction: Publishing file: {0}", val.Name);
				val.CheckIn(string.Empty, (SPCheckinType)1);
			}
		}
	}

	void IFormDelegateControlSource.OnFormSave(object objOfInterest)
	{
		if (objOfInterest is Tuple<SPWeb, StateBag, SPListItem> { Item1: not null, Item2: not null, Item3: not null, Item1: var item } tuple)
		{
			SPSite site = item.Site;
			StateBag item2 = tuple.Item2;
			SPListItem item3 = tuple.Item3;
			if (((SPItem)item3).Fields.Contains(FieldId.SBWIncludeInPackage))
			{
				item3[FieldId.SBWIncludeInPackage] = false;
				ULS.SendTraceTag(2418721u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Current commposed look is set as non exportable in SmallBusinessWebsiteDesignPreviewAction.OnFormSave");
			}
			if (item2["designGuid"] != null && item2["designVersion"] != null)
			{
				Guid id = (Guid)item2["designGuid"];
				Version version = (Version)item2["designVersion"];
				DesignPackageInfo info = new DesignPackageInfo(string.Empty, id, version.Major, version.Minor);
				DesignPackage.Apply(site, info);
				CheckInFilesInPackage(item, info);
				ULS.SendTraceTag(2126283u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Package was applied in SmallBusinessWebsiteDesignPreviewAction.OnFormSave");
			}
			else
			{
				DesignPackage.Apply(site, new DesignPackageInfo());
				ULS.SendTraceTag(2418722u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Package was reset to Sharepoint OOB in SmallBusinessWebsiteDesignPreviewAction.OnFormSave");
			}
			SetMobileMasterPage(item);
		}
		else
		{
			ULS.SendTraceTag(2126282u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "objOfInterest was either null or an invalid type in SmallBusinessWebsiteDesignPreviewAction.OnFormSave");
		}
	}
}
