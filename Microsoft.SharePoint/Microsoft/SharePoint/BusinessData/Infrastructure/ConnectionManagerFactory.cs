using System;
using System.Collections.Generic;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x020035FF RID: 13823
	internal class ConnectionManagerFactory
	{
		// Token: 0x06020267 RID: 131687 RVA: 0x00B218D8 File Offset: 0x00B1FAD8
		protected ConnectionManagerFactory()
		{
			BdcEventBroker.Instance.SubscribeRelationshipCacheInvalidation(new RelationshipCacheInvalidationDelegate(this.OnRelationshipCacheInvalidation));
		}

		// Token: 0x1700A4CC RID: 42188
		// (get) Token: 0x06020268 RID: 131688 RVA: 0x00B2190C File Offset: 0x00B1FB0C
		public static ConnectionManagerFactory Value
		{
			get
			{
				if (ConnectionManagerFactory.value == null)
				{
					lock (ConnectionManagerFactory.syncroot)
					{
						if (ConnectionManagerFactory.value == null)
						{
							ConnectionManagerFactory.value = new ConnectionManagerFactory();
						}
					}
				}
				return ConnectionManagerFactory.value;
			}
		}

		// Token: 0x06020269 RID: 131689 RVA: 0x00B2196C File Offset: 0x00B1FB6C
		public IConnectionManager GetConnectionManager(ILobSystemInstance systeminstance)
		{
			PortalLog.EnterFunctionTag(0, ULSCat.msoulscat_SPS_BusinessData, "ConnectionManagerFactory:GetConnectionManager");
			if (systeminstance == null)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ConnectionManagerFactory_cs0"));
			}
			uint num = (uint)systeminstance.Id;
			IConnectionManager connectionManager = null;
			this.rwlock.AcquireReaderLock(100000);
			try
			{
				if (!this.connectionManagers.ContainsKey(num))
				{
					LockCookie lockCookie = this.rwlock.UpgradeToWriterLock(100000);
					try
					{
						if (!this.connectionManagers.ContainsKey(num))
						{
							Type connectionManagerType = systeminstance.GetLobSystem().ConnectionManagerType;
							if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
							{
								PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Creating new ConnectionManager of type " + connectionManagerType.ToString(), new object[0]);
							}
							using (new SPMonitoredScope("Microsoft.SharePoint.BusinessData.Infrastructure.ConnectionManagerFactory.GetConnectionManager:  ConnectionManagerType : " + connectionManagerType))
							{
								PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
								permissionSet.Assert();
								try
								{
									try
									{
										connectionManager = (IConnectionManager)Activator.CreateInstance(connectionManagerType);
									}
									catch (TargetInvocationException ex)
									{
										if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
										{
											PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Error while instantiating connection manager: " + connectionManagerType.AssemblyQualifiedName, new object[0]);
											Exception ex2 = ex;
											int num2 = 1;
											while (ex2 != null)
											{
												PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num2 + ": ", new object[0]);
												PortalLog.LogStringTag(0, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString(), new object[0]);
												ex2 = ex2.InnerException;
												num2++;
											}
										}
										throw ex.InnerException;
									}
									finally
									{
										PermissionSet.RevertAssert();
									}
								}
								catch
								{
									throw;
								}
							}
							connectionManager.Initialize(systeminstance);
							this.connectionManagers[num] = connectionManager;
						}
					}
					finally
					{
						this.rwlock.DowngradeFromWriterLock(ref lockCookie);
					}
				}
				connectionManager = this.connectionManagers[num];
			}
			finally
			{
				this.rwlock.ReleaseReaderLock();
			}
			PortalLog.LeaveFunctionTag(0, ULSCat.msoulscat_SPS_BusinessData, "ConnectionManagerFactory:GetConnectionManager");
			return connectionManager;
		}

		// Token: 0x0602026A RID: 131690 RVA: 0x00B21BEC File Offset: 0x00B1FDEC
		internal void FlushConnectionManagerFactoryCache()
		{
			this.rwlock.AcquireWriterLock(100000);
			this.connectionManagers.Clear();
			this.rwlock.ReleaseWriterLock();
		}

		// Token: 0x0602026B RID: 131691 RVA: 0x00B21C14 File Offset: 0x00B1FE14
		internal void OnRelationshipCacheInvalidation(Type metadataObjectType, EventArgs e)
		{
			if (metadataObjectType.Equals(typeof(IMetadataObject)))
			{
				this.FlushConnectionManagerFactoryCache();
			}
		}

		// Token: 0x0401A4AD RID: 107693
		private const int LockTimeout = 100000;

		// Token: 0x0401A4AE RID: 107694
		private static volatile ConnectionManagerFactory value;

		// Token: 0x0401A4AF RID: 107695
		private Dictionary<uint, IConnectionManager> connectionManagers = new Dictionary<uint, IConnectionManager>();

		// Token: 0x0401A4B0 RID: 107696
		private ReaderWriterLock rwlock = new ReaderWriterLock();

		// Token: 0x0401A4B1 RID: 107697
		private static object syncroot = new object();
	}
}
