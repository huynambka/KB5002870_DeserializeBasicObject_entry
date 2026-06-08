using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.Infrastructure;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class ConnectionManagerFactory
{
	private const int LockTimeout = 1000;

	private static volatile ConnectionManagerFactory value;

	private Dictionary<uint, IConnectionManager> connectionManagers = new Dictionary<uint, IConnectionManager>();

	private ReaderWriterLock rwlock = new ReaderWriterLock();

	private static object syncroot = new object();

	public static ConnectionManagerFactory Value
	{
		get
		{
			if (value == null)
			{
				lock (syncroot)
				{
					if (value == null)
					{
						value = new ConnectionManagerFactory();
					}
				}
			}
			return value;
		}
	}

	protected ConnectionManagerFactory()
	{
		BdcEventBroker.Instance.SubscribeObjectCacheInvalidation(OnObjectCacheInvalidation);
	}

	public IConnectionManager GetConnectionManager(LobSystemInstance systeminstance)
	{
		PortalLog.EnterFunctionTag(925986425u, ULSCat.msoulscat_SPS_BusinessData, "ConnectionManagerFactory:GetConnectionManager");
		if (systeminstance == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8997));
		}
		uint id = systeminstance.Id;
		IConnectionManager connectionManager = null;
		rwlock.AcquireReaderLock(1000);
		try
		{
			if (!connectionManagers.ContainsKey(id))
			{
				LockCookie lockCookie = rwlock.UpgradeToWriterLock(1000);
				try
				{
					if (!connectionManagers.ContainsKey(id))
					{
						Type connectionManagerType = systeminstance.GetLobSystem().ConnectionManagerType;
						if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
						{
							PortalLog.LogStringTag(925986426u, ULSCat.msoulscat_SPS_BusinessData, "Creating new ConnectionManager of type " + connectionManagerType.ToString());
						}
						try
						{
							connectionManager = (IConnectionManager)Activator.CreateInstance(connectionManagerType);
						}
						catch (TargetInvocationException ex)
						{
							if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
							{
								PortalLog.LogStringTag(925986608u, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating connection manager: " + connectionManagerType.AssemblyQualifiedName);
								Exception ex2 = ex;
								int num = 1;
								while (ex2 != null)
								{
									PortalLog.LogStringTag(925986609u, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ");
									PortalLog.LogStringTag(925986610u, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString());
									ex2 = ex2.InnerException;
									num = checked(num + 1);
								}
							}
							throw ex.InnerException;
						}
						connectionManager.Initialize(systeminstance.GetProperties());
						connectionManagers[id] = connectionManager;
					}
				}
				finally
				{
					rwlock.DowngradeFromWriterLock(ref lockCookie);
				}
			}
			connectionManager = connectionManagers[id];
		}
		finally
		{
			rwlock.ReleaseReaderLock();
		}
		PortalLog.LeaveFunctionTag(925986611u, ULSCat.msoulscat_SPS_BusinessData, "ConnectionManagerFactory:GetConnectionManager");
		return connectionManager;
	}

	internal void FlushConnectionManagerFactoryCache()
	{
		rwlock.AcquireWriterLock(1000);
		connectionManagers.Clear();
		rwlock.ReleaseWriterLock();
	}

	internal void OnObjectCacheInvalidation(Type metadataObjectType, EventArgs e)
	{
		if (metadataObjectType.Equals(typeof(MetadataObject)))
		{
			FlushConnectionManagerFactoryCache();
		}
	}
}
