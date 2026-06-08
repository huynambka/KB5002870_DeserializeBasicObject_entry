using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.InfoPath.Server.ApplicationPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class TenantWebProxyPage : LayoutsPageBase
{
	private CheckBox _enableWebServiceProxyChoice;

	protected CheckBox EnableWebServiceProxyChoice
	{
		get
		{
			return _enableWebServiceProxyChoice;
		}
		set
		{
			_enableWebServiceProxyChoice = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between I4 and Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		InfoPathHelper.EnsureFrameOptionsHeader(HttpContext.Current);
		((LayoutsPageBase)this).OnLoad(e);
		SPContext current = SPContext.Current;
		if (current == null)
		{
			throw new InvalidOperationException();
		}
		if (current.SiteSubscription == null)
		{
			throw new SPException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.TenantAdminAssociationError));
		}
		if (1 != (int)current.Site.AdministrationSiteType)
		{
			throw new SPException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.NonTenantAdministrationSite));
		}
		if (SPSiteSubscriptionSettingsManager.LocalOrThrow == null)
		{
			return;
		}
		((Control)(object)this).Context.Response.CacheControl = "no-cache";
		((Control)(object)this).Context.Response.Expires = -1;
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if (!SiteSubscriptionUtils.IsTenantAdminSite(SPContext.Current.Site))
			{
				throw new FileNotFoundException();
			}
			SPSiteSubscription siteSubscription = SPContext.Current.SiteSubscription;
			if (siteSubscription != null)
			{
				EnableWebServiceProxyChoice.Checked = SiteSubscriptionUtils.GetBooleanProperty("InfoPath_AllowWebService_Proxy", SPServiceContext.Current);
			}
		}
	}

	protected void ButtonOkClick(object sender, EventArgs e)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PageSecurityValidationFailed", new object[0]));
		}
		if (!((Page)this).IsValid)
		{
			return;
		}
		SPSiteSubscription siteSubscription = SPContext.Current.SiteSubscription;
		if (siteSubscription != null)
		{
			bool booleanProperty = SiteSubscriptionUtils.GetBooleanProperty("InfoPath_AllowWebService_Proxy", SPServiceContext.Current);
			if (EnableWebServiceProxyChoice.Checked != booleanProperty)
			{
				SiteSubscriptionUtils.SetBooleanProperty("InfoPath_AllowWebService_Proxy", siteSubscription, EnableWebServiceProxyChoice.Checked);
			}
			SiteSubscriptionUtils.SetBooleanProperty("IPFSWebProxyTenantAdminEnabled", siteSubscription, value: true);
			SPUtility.Redirect(SPContext.Current.Site.Url, (SPRedirectFlags)0, ((Control)(object)this).Context);
		}
	}
}
