using System;
using System.Globalization;
using System.Threading;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

internal abstract class AbstractConnectionManager : IConnectionManager
{
	public static int ConnectionPoolTimeout = 20000;

	protected int PoolSize = -1;

	protected Semaphore Pool;

	private int Count;

	protected bool IsThrottled;

	internal bool ShouldDisableIntranetConnections
	{
		get
		{
			bool? flag = SPFarm.Local.Properties["DisableIntranetCallsInBCS"] as bool?;
			if (flag.HasValue)
			{
				return flag == true;
			}
			return false;
		}
	}

	public virtual void Initialize(ILobSystemInstance lobSystemInstance)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		PortalLog.EnterFunctionTag(0, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:Initialize");
		if (lobSystemInstance == null)
		{
			throw new ArgumentNullException("lobSystemInstance");
		}
		INamedPropertyDictionary properties = ((IMetadataObject)lobSystemInstance).GetProperties();
		if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("NumberOfConnections"))
		{
			try
			{
				PoolSize = (int)((IReadOnlyDictionary<string, object>)(object)properties)["NumberOfConnections"];
			}
			catch (InvalidCastException ex)
			{
				throw new InvalidMetadataPropertyException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AbstractConnectionManager_cs0"), (Exception)ex);
			}
		}
		else
		{
			PoolSize = -1;
		}
		if (PoolSize < 1 && PoolSize != -1)
		{
			throw new InvalidOperationException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_AbstractConnectionManager_cs1"));
		}
		IsThrottled = PoolSize > -1;
		if (IsThrottled)
		{
			Pool = new Semaphore(PoolSize, PoolSize);
		}
		PortalLog.LeaveFunctionTag(0, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:Initialize");
	}

	public abstract object GetConnection();

	public abstract void CloseConnection(object connection);

	public virtual void FlushConnections()
	{
	}

	protected void IncrementPool()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		PortalLog.EnterFunctionTag(0, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:IncrementPool");
		if (IsThrottled)
		{
			if (!Pool.WaitOne(ConnectionPoolTimeout, exitContext: true))
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:IncrementPool - Out of connections");
				}
				throw new ConnectionPoolFullException(PoolSize);
			}
			Interlocked.Increment(ref Count);
			if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:IncrementPool - Count=" + Count);
			}
		}
		PortalLog.LeaveFunctionTag(0, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:IncrementPool");
	}

	protected void DecrementPool()
	{
		PortalLog.EnterFunctionTag(0, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:DecrementPool");
		if (IsThrottled)
		{
			int num = Pool.Release();
			Interlocked.Decrement(ref Count);
			if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:DecrementPool - Count=" + Count + " previous free=" + num);
			}
		}
		PortalLog.LeaveFunctionTag(0, ULSCat.msoulscat_SPS_BusinessData, "AbstractConnectionManager:DecrementPool");
	}

	public void RaiseAuthenticationException(Exception e)
	{
		string targetAppId = null;
		ISecureStoreProvider provider = RetrieveSecureStoreInformation(out targetAppId);
		RaiseAuthenticationException(e, provider, targetAppId);
	}

	protected virtual ISecureStoreProvider RetrieveSecureStoreInformation(out string targetAppId)
	{
		targetAppId = null;
		return null;
	}

	public static void RaiseAuthenticationException(Exception e, ISecureStoreProvider provider, string appId)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		string text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MessageExternalSystem"), new object[1] { e.Message });
		AuthenticationException ex = null;
		if (provider == null || string.IsNullOrEmpty(appId))
		{
			ex = new AuthenticationException(text, e);
		}
		else
		{
			ICredentialEntry val = (ICredentialEntry)(object)((provider is ICredentialEntry) ? provider : null);
			Uri uri = null;
			if (val != null)
			{
				try
				{
					using (new SPMonitoredScope("AbstractConnectionManager.RaiseAuthenticationException: ssoProviderType.GetCredentialManagementUrl: ssoProviderType : " + ((object)provider).GetType()))
					{
						uri = val.GetCredentialManagementUrl(appId);
					}
				}
				catch (SecureStoreException)
				{
				}
			}
			ex = (AuthenticationException)new SsoAuthenticationException(text, e, appId, uri);
		}
		throw ex;
	}
}
