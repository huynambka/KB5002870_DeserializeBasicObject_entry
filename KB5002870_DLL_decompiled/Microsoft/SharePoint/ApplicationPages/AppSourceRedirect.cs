using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Marketplace;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AppSourceRedirect : LayoutsPageBase
{
	protected PlaceHolder AppNotFoundSection;

	protected PlaceHolder AppTitleNotFoundSection;

	protected Label AppNotFoundLabel;

	protected HyperLink GoBackToHomeLink;

	private SPWeb currentWeb;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((LayoutsPageBase)this).OnPreInit(e);
		((Page)this).EnableViewStateMac = true;
	}

	protected override object LoadPageStateFromPersistenceMedium()
	{
		return LoadViewStateHelper.LoadViewStateOrNull(() => ((Page)this).LoadPageStateFromPersistenceMedium());
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Invalid comparison between Unknown and I4
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Invalid comparison between Unknown and I4
		((LayoutsPageBase)this).OnLoad(e);
		if (((Page)this).IsPostBack)
		{
			return;
		}
		string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "AppPrincipal");
		if (value == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingRequiredQueryString", new object[1] { "AppPrincipal" }));
		}
		AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(SPServiceContext.Current);
		SPAppAttributionData appAttributionData = proxy.GetAppAttributionData(value, CultureInfo.CurrentUICulture);
		if (appAttributionData == null || appAttributionData.AppInstanceMetadata == null || (appAttributionData.AppInstanceMetadata.ProductId == Guid.Empty && string.IsNullOrWhiteSpace(appAttributionData.AppInstanceMetadata.AssetId)))
		{
			FallbackPage();
			return;
		}
		SPAppPrincipalInstallationMetadata appInstanceMetadata = appAttributionData.AppInstanceMetadata;
		if ((int)appInstanceMetadata.AppSource == 1 && SPMarketplaceSettings.IsMarketplaceConnectionEnabled())
		{
			string text = StorefrontUrl.ConstructDetailsQueryString(GetSourceUrl(), SPResource.GetString(CultureInfo.CurrentUICulture, "Newsfeed_Title", new object[0]), appInstanceMetadata.AssetId, (SPAppMetadataCatalogType)0, string.Empty, appInstanceMetadata.ContentMarket);
			SPUtility.Redirect("storefront.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context, text);
		}
		else if ((int)appInstanceMetadata.AppSource == 2)
		{
			string text2 = StorefrontUrl.ConstructDetailsQueryString(GetSourceUrl(), SPResource.GetString(CultureInfo.CurrentUICulture, "Newsfeed_Title", new object[0]), appInstanceMetadata.ProductId.ToString(), (SPAppMetadataCatalogType)1, string.Empty, string.Empty);
			SPUtility.Redirect("storefront.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context, text2);
		}
		else
		{
			FallbackPage();
		}
	}

	protected void BtnOK_Click(object sender, EventArgs e)
	{
		SPUtility.Redirect(GetSourceUrl(), (SPRedirectFlags)0, ((Control)(object)this).Context);
	}

	private string GetSourceUrl()
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Source");
		if (string.IsNullOrWhiteSpace(value))
		{
			return GetCurrentWebUrl();
		}
		return value;
	}

	private string GetCurrentWebUrl()
	{
		if (currentWeb == null)
		{
			currentWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		}
		return currentWeb.Url;
	}

	private void FallbackPage()
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "PostSourceUri");
		bool flag = false;
		if (!string.IsNullOrWhiteSpace(value))
		{
			flag = true;
		}
		if (flag)
		{
			SPUtility.Redirect(value, (SPRedirectFlags)1, ((Control)(object)this).Context);
			return;
		}
		string value2 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "AppTitle");
		if (!string.IsNullOrWhiteSpace(value2))
		{
			string currentWebUrl = GetCurrentWebUrl();
			currentWebUrl = string.Format(CultureInfo.InvariantCulture, "{0}{1}AddAnApp.aspx#qry={2},mcg=1", new object[3]
			{
				currentWebUrl,
				SPUtility.LAYOUTS_LATESTVERSION,
				SPHttpUtility.UrlKeyValueEncode(value2)
			});
			string text = string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\">", new object[1] { SPHttpUtility.UrlPathEncode(currentWebUrl, true) });
			AppNotFoundLabel.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "AppSocial_AppNotFound", new object[2] { text, "</a>" });
			AppNotFoundSection.Visible = true;
		}
		else
		{
			AppTitleNotFoundSection.Visible = true;
			GoBackToHomeLink.NavigateUrl = SPHttpUtility.HtmlUrlAttributeEncode(GetSourceUrl());
		}
	}
}
