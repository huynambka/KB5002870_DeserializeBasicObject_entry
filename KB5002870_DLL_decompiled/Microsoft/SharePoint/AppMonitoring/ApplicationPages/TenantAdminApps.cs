using System;
using System.Web.UI;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationPages;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.AppMonitoring.ApplicationPages;

public class TenantAdminApps : WebAdminPageBase
{
	protected SPLinkButton AppsLandingPage_CorporateCatalogLink;

	protected SPLinkButton AppsLandingPage_PurchaseApps;

	protected SPLinkButton AppsLandingPage_ManageMarketplaceSettings;

	protected override void OnPreInit(EventArgs e)
	{
		((LayoutsPageBase)this).OnPreInit(e);
		((Control)(object)this).Page.MasterPageFile = ((UnsecuredLayoutsPageBase)this).Web.MasterUrl;
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Invalid comparison between Unknown and I4
		IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)(object)(SPOperationId)1097), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)(object)(SPComponentId)41), NullableEnum.op_Implicit((Enum)(object)(SPFeatureId)124), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)null), false, (string)null, default(Guid), default(Guid));
		((QosEventBase)val).SetResult((QosErrorType)0, (string)null, 0, (string)null);
		SPLogger.LogEvent((object)val, (SPLogLevel)4, "OnLoad", "d:\\dbs\\el\\zlt\\dev\\otools\\inc\\spdx\\spdxpost\\TenantAdminApps.aspx.cs", 56);
		((WebAdminPageBase)this).OnLoad(e);
		if ((int)SPContext.Current.Site.AdministrationSiteType != 1)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		string webLayoutsFolder = SPUtility.GetWebLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web);
		string text = SPHttpUtility.UrlKeyValueEncode(SPAlternateUrl.ContextUri.AbsoluteUri);
		AppsLandingPage_CorporateCatalogLink.NavigateUrl = SPUrlUtility.CombineUrl(webLayoutsFolder, "ta_ManageCorporateCatalog.aspx?Source=" + text);
		AppsLandingPage_PurchaseApps.NavigateUrl = SPUrlUtility.CombineUrl(webLayoutsFolder, "Storefront.aspx?Source=" + text);
		AppsLandingPage_ManageMarketplaceSettings.NavigateUrl = SPUrlUtility.CombineUrl(webLayoutsFolder, "ta_managemarketplacesettings.aspx?Source=" + text);
	}
}
