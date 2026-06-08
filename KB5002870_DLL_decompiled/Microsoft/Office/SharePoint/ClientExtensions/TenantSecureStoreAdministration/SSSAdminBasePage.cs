using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.SharePoint.ClientExtensions.TenantSecureStoreAdministration;

public class SSSAdminBasePage : LayoutsPageBase
{
	private SecureStoreServiceApplicationProxy currentProxy;

	protected SecureStoreServiceApplicationProxy CurrentProxy
	{
		get
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			if ((SPPersistedObject)(object)currentProxy == (SPPersistedObject)null)
			{
				SPServiceContext current = SPServiceContext.Current;
				if (current == (SPServiceContext)null)
				{
					ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "No default SPServiceContext found.");
					throw new InvalidOperationException();
				}
				ref SecureStoreServiceApplicationProxy reference = ref currentProxy;
				SPServiceApplicationProxy defaultProxy = current.GetDefaultProxy(typeof(SecureStoreServiceApplicationProxy));
				reference = (SecureStoreServiceApplicationProxy)(object)((defaultProxy is SecureStoreServiceApplicationProxy) ? defaultProxy : null);
				if ((SPPersistedObject)null == (SPPersistedObject)(object)currentProxy)
				{
					throw new SPException(Resources.ResourceManager.GetString("SSSAdmin_DefaultProxyNotFound", CultureInfo.CurrentUICulture));
				}
				if (SPServiceApplicationProxyUtilities.GetPartitionOptions((SPServiceApplicationProxy)(object)currentProxy) == SPPartitionOptions.UnPartitioned)
				{
					currentProxy = null;
					throw new SPException(Resources.ResourceManager.GetString("SSSAdmin_ServiceAppNotPartitioned", CultureInfo.CurrentUICulture));
				}
			}
			return currentProxy;
		}
	}

	protected string DefaultControlName { get; set; }

	protected override void OnLoad(EventArgs e)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between I4 and Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		SPContext current = SPContext.Current;
		if (current == null)
		{
			throw new InvalidOperationException();
		}
		if (current.SiteSubscription == null)
		{
			throw new SPException(Resources.ResourceManager.GetString("SSSAdmin_TenantAdminNoSiteSubscription", CultureInfo.CurrentUICulture));
		}
		if (1 != (int)current.Site.AdministrationSiteType)
		{
			throw new SPException(Resources.ResourceManager.GetString("SSSAdmin_NonTenantAdministrationSite", CultureInfo.CurrentUICulture));
		}
		SPFeature val = SPContext.Current.Web.Features[new Guid("B738400A-F08A-443d-96FA-A852D0356BBA")];
		if (val == null)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Secure Store Tenant admin feature is not enabled.");
			throw new SPException(Resources.ResourceManager.GetString("SSSAdmin_TenantAdminFeatureNotActivated", CultureInfo.CurrentUICulture));
		}
		LobiServerUtils.RegisterPageDefaultControl((Page)(object)this, ((object)this).GetType(), DefaultControlName);
	}
}
