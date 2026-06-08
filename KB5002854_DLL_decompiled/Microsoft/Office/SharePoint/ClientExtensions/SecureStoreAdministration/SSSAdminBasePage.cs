using System;
using System.Web.UI;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.SharePoint.ClientExtensions.SecureStoreAdministration;

public class SSSAdminBasePage : GlobalAdminPageBase
{
	private string errorMessage = string.Empty;

	private SecureStoreServiceApplicationProxy currentProxy;

	private string serviceAppId;

	private string targetAppId;

	protected static readonly Type stringType = typeof(string);

	protected SecureStoreServiceApplicationProxy CurrentProxy
	{
		get
		{
			if ((SPPersistedObject)(object)currentProxy == (SPPersistedObject)null)
			{
				errorMessage = string.Empty;
				currentProxy = SSSAdminHelper.GetApplicationProxy(ServiceAppId, out errorMessage);
			}
			return currentProxy;
		}
	}

	protected string DefaultControlName { get; set; }

	protected bool IsPartitioned
	{
		get
		{
			if ((SPPersistedObject)(object)CurrentProxy == (SPPersistedObject)null)
			{
				throw new InvalidOperationException();
			}
			return SPServiceApplicationProxyUtilities.GetPartitionOptions((SPServiceApplicationProxy)(object)CurrentProxy) == SPPartitionOptions.UniquePartitionPerSubscription;
		}
	}

	protected string ServiceAppId
	{
		get
		{
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			if (string.IsNullOrEmpty(serviceAppId))
			{
				serviceAppId = ((Control)(object)this).Page.Request["AppId"];
				if (string.IsNullOrEmpty(serviceAppId))
				{
					throw new SPException(Resources.ResourceManager.GetString("SSSAdmin_NoServiceApplicationProxyID"));
				}
			}
			return serviceAppId;
		}
	}

	protected string TargetAppId
	{
		get
		{
			if (string.IsNullOrEmpty(targetAppId))
			{
				targetAppId = ((Control)(object)this).Page.Request["TargetAppId"];
			}
			return targetAppId;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		((GlobalAdminPageBase)this).OnLoad(e);
		if ((SPPersistedObject)(object)CurrentProxy == (SPPersistedObject)null)
		{
			throw new SPException(errorMessage);
		}
		LobiServerUtils.RegisterPageDefaultControl((Page)(object)this, ((object)this).GetType(), DefaultControlName);
	}
}
