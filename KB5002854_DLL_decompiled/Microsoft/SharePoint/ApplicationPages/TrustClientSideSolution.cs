using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class TrustClientSideSolution : LayoutsPageBase
{
	private const string ItemId = "itemId";

	private const string ListId = "listId";

	protected Label LabelAppTitle;

	protected Image ImgGenericAppIcon;

	protected Image ImgAppIcon;

	protected Label externalContentText;

	protected Label skipFeatureDeploymentText;

	protected Label skipFeaturePloymentToggleWarningText;

	protected Label webApiPermissionRequestText;

	protected Label siteCollectionAppCatalogDisabledWarningText;

	protected CheckBox skipFeatureDeployment;

	protected Button okButton;

	private static readonly Guid ClientSideAssetPackagingDomainKillSwitch = new Guid("{3FD964BD-D173-444f-A097-E2E0BB3E0598}");

	private SPList currentList;

	private SPListItem currentItem;

	protected string PageTitle { get; set; }

	private SPListItem CurrentItem
	{
		get
		{
			if (currentItem == null)
			{
				int value = SPRequestParameterUtility.GetValue<int>(((Page)this).Request, "itemId");
				currentItem = CorporateCatalog.GetItemById(value);
			}
			return currentItem;
		}
	}

	private SPList CorporateCatalog
	{
		get
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			if (currentList == null)
			{
				Guid value = SPRequestParameterUtility.GetValue<Guid>(((Page)this).Request, "listId");
				currentList = SPContext.Current.Web.Lists.GetListById(value, false);
				if (currentList == null)
				{
					ULS.SendTraceTag(18614169u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)20, "The current list does not exist {0}.", new object[1] { value });
					throw new SPException();
				}
			}
			return currentList;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected O, but got Unknown
		((LayoutsPageBase)this).OnLoad(e);
		bool flag = false;
		siteCollectionAppCatalogDisabledWarningText.Visible = false;
		if (!SPKillSwitch.IsActivated(SPCorporateCatalogAccessorBase.SiteCollectionCatalogKillSwitch, "10/31/2016", "Enable site collection app catalog") && SPContext.Current.Web.Features[GuidConstants.CorporateCatalogFeatureID] == null)
		{
			flag = true;
			SPTenantCorporateCatalogAccessor val = new SPTenantCorporateCatalogAccessor(SPContext.Current.Web);
			if (!val.IsSiteCollectionAppCatalogApproved(false, SPContext.Current.Site.ID))
			{
				okButton.Enabled = false;
				siteCollectionAppCatalogDisabledWarningText.Visible = true;
				PageTitle = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("SiteCollectionAppCatalogDisabledTitle", new object[0]));
				siteCollectionAppCatalogDisabledWarningText.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("SiteCollectionAppCatalogDisabledWarning", new object[0]));
			}
		}
		SPCorporateCatalogAppMetadataDetail val2 = new SPCorporateCatalogAppMetadataDetail(CurrentItem, SPContext.Current.Web, (SPAppMetadataCatalogType)((!flag) ? 1 : 3));
		PageTitle = string.Format(CultureInfo.CurrentUICulture, ((UnsecuredLayoutsPageBase)this).GetResourceString("appinv_doyoutrust", new object[0]), new object[1] { SPHttpUtility.HtmlEncode(((SPAppMetadataDetail)val2).BasicDetails.Title) });
		string thumbnailUrl = ((SPAppMetadataDetail)val2).BasicDetails.ThumbnailUrl;
		if (string.IsNullOrEmpty(thumbnailUrl))
		{
			ImgAppIcon.Visible = false;
			ImgGenericAppIcon.Visible = true;
		}
		else
		{
			ImgAppIcon.ImageUrl = thumbnailUrl;
			ImgAppIcon.Visible = true;
			ImgGenericAppIcon.Visible = false;
		}
		LabelAppTitle.Text = SPHttpUtility.HtmlEncode(((SPAppMetadataDetail)val2).BasicDetails.Title);
		string text = (string)CurrentItem[GuidConstants.ExternalContentDomainsFieldID];
		if (!SPKillSwitch.IsActivated(ClientSideAssetPackagingDomainKillSwitch, "11/2/2017", "Show SharePoint Online as the domain when assets are packaged with the sppkg file") && text.ToString().ToUpperInvariant().Equals("HTTPS://SPCLIENTSIDEASSETLIBRARY/"))
		{
			externalContentText.Text = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "SharePointOnlineGenericDomain", new object[0]));
		}
		else
		{
			externalContentText.Text = SPHttpUtility.HtmlEncode(text);
		}
		if (SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.DeployEverywhereKillSwitch, "6/15/2017", "Kill switch for the turn on everywhere feature"))
		{
			skipFeatureDeployment.Visible = false;
			skipFeatureDeploymentText.Visible = false;
			skipFeaturePloymentToggleWarningText.Visible = false;
			okButton.OnClientClick = "SP.UI.ModalDialog.get_childDialog().close(SP.UI.DialogResult.OK); return false;";
		}
		else
		{
			skipFeatureDeploymentText.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("AppInstallInstantDeploymentLabel", new object[0]));
			skipFeaturePloymentToggleWarningText.Visible = false;
			if (!((SPAppMetadataDetail)val2).BasicDetails.PackageDefaultSkipFeatureDeployment)
			{
				skipFeatureDeployment.Style["display"] = "none";
				skipFeatureDeploymentText.Style["display"] = "none";
			}
			else if (CurrentItem[GuidConstants.SkipFeatureDeploymentFieldID] != null && (bool)CurrentItem[GuidConstants.SkipFeatureDeploymentFieldID])
			{
				skipFeatureDeployment.Checked = true;
				skipFeaturePloymentToggleWarningText.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("SkipFeatureDeploymentToggleWarningLabel", new object[0]));
				skipFeaturePloymentToggleWarningText.Visible = true;
			}
			okButton.OnClientClick = "var modalDialog = SP.UI.ModalDialog.get_childDialog(); var dialogDocument = modalDialog.get_frameElement().contentDocument || modalDialog.get_frameElement().contentWindow.document; modalDialog.set_returnValue(dialogDocument.getElementById('" + skipFeatureDeployment.ClientID + "').checked); modalDialog.close(SP.UI.DialogResult.OK); return false;";
		}
		webApiPermissionRequestText.Visible = false;
		if (!SPKillSwitch.IsActivated(SPAppManifest.WebApiPermissionRequestsValidationKillSwitch, "10/24/17", "Enable WebApiPermissionRequests Package Validation") && CurrentItem[GuidConstants.WebApiPermissionRequestsFieldID] != null && (bool)CurrentItem[GuidConstants.WebApiPermissionRequestsFieldID])
		{
			webApiPermissionRequestText.Text = (flag ? SPResource.GetString(CultureInfo.CurrentCulture, "SiteCollectionAppCatalogWebApiPermissionRequestsText", new object[0]) : SPResource.GetString(CultureInfo.CurrentCulture, "TenantAppCatalogWebApiPermissionRequestsText", new object[0]));
			webApiPermissionRequestText.Visible = true;
		}
		SPClientSideCachedThirdPartyComponentProvider.AddDisableCacheCookieToRequest();
	}
}
