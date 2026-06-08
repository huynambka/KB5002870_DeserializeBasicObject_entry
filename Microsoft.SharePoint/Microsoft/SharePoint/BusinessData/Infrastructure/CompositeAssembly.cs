using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x020035FD RID: 13821
	internal class CompositeAssembly
	{
		// Token: 0x06020255 RID: 131669 RVA: 0x00B207CC File Offset: 0x00B1E9CC
		public static CompositeAssembly CreateCompositeAssembly(ILobSystemStruct lobSystemStruct, ProxyGenerationResult proxyGenerationResult)
		{
			if (proxyGenerationResult == null)
			{
				throw new ArgumentNullException("proxyGenerationResult");
			}
			if (lobSystemStruct == null)
			{
				throw new ArgumentNullException("lobSystemStruct");
			}
			CompositeAssembly compositeAssembly = null;
			byte[] array = new byte[0];
			IScopedNameProvider scopedNameProvider = lobSystemStruct as IScopedNameProvider;
			if (scopedNameProvider != null)
			{
				array = Encoding.Unicode.GetBytes(scopedNameProvider.ScopedName);
				ULS.SendTraceTag(1667315322U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Using scoped name '{0}' in Proxy Assembly fingerprint", new object[] { scopedNameProvider.ScopedName }));
			}
			ULS.SendTraceTag(1667315504U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Computing CompositeAssembly fingerprint");
			byte[] fingerprint = proxyGenerationResult.Fingerprint;
			byte[] array2 = new byte[fingerprint.Length + array.Length];
			fingerprint.CopyTo(array2, 0);
			array.CopyTo(array2, fingerprint.Length);
			HashCode hashCode = new HashCode(array2);
			CompositeAssembly.rwLock.AcquireReaderLock(300000);
			try
			{
				CompositeAssembly.assembliesByFingerprint.TryGetValue(hashCode, out compositeAssembly);
				if (compositeAssembly == null)
				{
					compositeAssembly = CompositeAssembly.BuildCompositeAssembly(lobSystemStruct, proxyGenerationResult);
					LockCookie lockCookie = CompositeAssembly.rwLock.UpgradeToWriterLock(300000);
					try
					{
						CompositeAssembly.assembliesByFingerprint[hashCode] = compositeAssembly;
					}
					finally
					{
						CompositeAssembly.rwLock.DowngradeFromWriterLock(ref lockCookie);
					}
				}
			}
			finally
			{
				CompositeAssembly.rwLock.ReleaseReaderLock();
			}
			return compositeAssembly;
		}

		// Token: 0x06020256 RID: 131670 RVA: 0x00B20918 File Offset: 0x00B1EB18
		private static CompositeAssembly BuildCompositeAssembly(ILobSystemStruct lobSystemStruct, ProxyGenerationResult proxyGenerationResult)
		{
			byte[] array;
			IList<byte[]> list;
			CompositeAssembly.GetAssemblyBytes(lobSystemStruct, proxyGenerationResult, out array, out list);
			Assembly assembly;
			try
			{
				assembly = Assembly.Load(array);
			}
			catch (BadImageFormatException ex)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BadProxyImage"), new object[] { lobSystemStruct.SystemUtilityType.FullName }), ex);
			}
			CompositeAssembly compositeAssembly = new CompositeAssembly(assembly);
			if (list != null && list.Count > 0)
			{
				IList<string> list2 = new List<string>(list.Count);
				foreach (byte[] array2 in list)
				{
					Assembly assembly2 = Assembly.Load(array2);
					list2.Add(assembly2.FullName);
					compositeAssembly.AddDependentAssembly(assembly2);
				}
				compositeAssembly.dependentAssemblyOrder = list2;
			}
			return compositeAssembly;
		}

		// Token: 0x06020257 RID: 131671 RVA: 0x00B20A08 File Offset: 0x00B1EC08
		internal static void GetAssemblyBytes(ILobSystemStruct lobSystemStruct, ProxyGenerationResult proxyGenerationResult, out byte[] mainAssemblyBytes, out IList<byte[]> dependentAssemblies)
		{
			ISystemProxyAssemblyManager proxyAssemblyManager = CompositeAssembly.GetProxyAssemblyManager(lobSystemStruct);
			mainAssemblyBytes = proxyGenerationResult.CompiledBytes;
			dependentAssemblies = null;
			if (proxyAssemblyManager != null)
			{
				using (new SPMonitoredScope("Microsoft.SharePoint.BusinessData.Infrastructure.CompositeAssembly.BuildCompositeAssembly:  AssemblyManagerType : " + proxyAssemblyManager.GetType()))
				{
					PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
					permissionSet.Assert();
					try
					{
						try
						{
							mainAssemblyBytes = proxyAssemblyManager.RetreiveAssemblyBytes(proxyGenerationResult.CompiledBytes, out dependentAssemblies);
						}
						catch (Exception ex)
						{
							ULS.SendExceptionTag(1667315505U, ULSCat.msoulscat_SPS_BusinessData, ex, "Unexpected exception when trying to retreive assembly bytes from SystemUtility of Type '{0}'", new object[] { lobSystemStruct.SystemUtilityType.FullName });
							Exception ex2 = ex;
							int num = 1;
							while (ex2 != null)
							{
								ULS.SendTraceTag(1731355489U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception  at level {0}: {1}", new object[]
								{
									num,
									ex2.ToString()
								});
								ex2 = ex2.InnerException;
								num++;
							}
							throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_BadImplementationOfISystemProxyAssemblyManager"), new object[] { lobSystemStruct.SystemUtilityType.FullName }), ex);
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
				if (mainAssemblyBytes == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_BadImplementationOfISystemProxyAssemblyManager"), new object[] { lobSystemStruct.SystemUtilityType.FullName }));
				}
			}
		}

		// Token: 0x06020258 RID: 131672 RVA: 0x00B20BA4 File Offset: 0x00B1EDA4
		public CompositeAssembly(Assembly assembly)
		{
			if (assembly == null)
			{
				throw new ArgumentNullException("assembly");
			}
			this.mainAssembly = assembly;
		}

		// Token: 0x1700A4C9 RID: 42185
		// (get) Token: 0x06020259 RID: 131673 RVA: 0x00B20BDE File Offset: 0x00B1EDDE
		public Assembly MainAssembly
		{
			get
			{
				return this.mainAssembly;
			}
		}

		// Token: 0x0602025A RID: 131674 RVA: 0x00B20BE8 File Offset: 0x00B1EDE8
		public void AddDependentAssembly(Assembly dependentAssembly)
		{
			if (dependentAssembly == null)
			{
				throw new ArgumentNullException("dependentAssembly");
			}
			lock (this.syncRoot)
			{
				this.dependentAssemblies[dependentAssembly.FullName] = dependentAssembly;
			}
		}

		// Token: 0x0602025B RID: 131675 RVA: 0x00B20C48 File Offset: 0x00B1EE48
		public bool ContainsDependentAssembly(string assemblyName)
		{
			if (string.IsNullOrEmpty(assemblyName))
			{
				throw new ArgumentNullException("assemblyName");
			}
			return this.dependentAssemblies.ContainsKey(assemblyName);
		}

		// Token: 0x0602025C RID: 131676 RVA: 0x00B20C69 File Offset: 0x00B1EE69
		public Assembly GetDependentAssembly(string assemblyName)
		{
			if (string.IsNullOrEmpty(assemblyName))
			{
				throw new ArgumentNullException("assemblyName");
			}
			return this.dependentAssemblies[assemblyName];
		}

		// Token: 0x0602025D RID: 131677 RVA: 0x00B20C8C File Offset: 0x00B1EE8C
		internal int GetDependentAssemblyOrder(string assemblyName)
		{
			if (this.dependentAssemblyOrder == null)
			{
				return -1;
			}
			for (int i = 0; i < this.dependentAssemblyOrder.Count; i++)
			{
				if (this.dependentAssemblyOrder[i].Equals(assemblyName, StringComparison.Ordinal))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0602025E RID: 131678 RVA: 0x00B20CD4 File Offset: 0x00B1EED4
		private static ISystemProxyAssemblyManager GetProxyAssemblyManager(ILobSystemStruct lobSystem)
		{
			if (lobSystem == null)
			{
				throw new ArgumentNullException("lobSystem");
			}
			ISystemProxyAssemblyManager systemProxyAssemblyManager = null;
			using (new SPMonitoredScope("Microsoft.SharePoint.BusinessData.Infrastructure.CompositeAssembly.GetProxyAssemblyManager:  lobSystem.SystemUtilityType : " + lobSystem.SystemUtilityType))
			{
				PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
				permissionSet.Assert();
				try
				{
					try
					{
						ULS.SendTraceTag(1667315506U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Creating ISystemProxyAssemblyManager from System utility.");
						systemProxyAssemblyManager = Activator.CreateInstance(lobSystem.SystemUtilityType) as ISystemProxyAssemblyManager;
						ULS.SendTraceTag(1667315507U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Created assembly manager of Type '{0}' for LobSystem '{1}'", new object[]
						{
							(systemProxyAssemblyManager == null) ? "null" : systemProxyAssemblyManager.ToString(),
							lobSystem.Name
						});
					}
					catch (TargetInvocationException ex)
					{
						ULS.SendTraceTag(1667315508U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Unable to instantiate System Utility of Type '{0}'", new object[] { lobSystem.SystemUtilityType });
						Exception ex2 = ex;
						int num = 1;
						while (ex2 != null)
						{
							ULS.SendTraceTag(1667315509U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Inner exception {0} : ", new object[] { num });
							ULS.SendTraceTag(1667315510U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex2.ToString());
							ex2 = ex2.InnerException;
							num++;
						}
						throw;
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
			return systemProxyAssemblyManager;
		}

		// Token: 0x0401A4A0 RID: 107680
		private const int LockTimeout = 300000;

		// Token: 0x0401A4A1 RID: 107681
		private static IDictionary<HashCode, CompositeAssembly> assembliesByFingerprint = new Dictionary<HashCode, CompositeAssembly>();

		// Token: 0x0401A4A2 RID: 107682
		private static ReaderWriterLock rwLock = new ReaderWriterLock();

		// Token: 0x0401A4A3 RID: 107683
		private IDictionary<string, Assembly> dependentAssemblies = new Dictionary<string, Assembly>(1);

		// Token: 0x0401A4A4 RID: 107684
		private IList<string> dependentAssemblyOrder;

		// Token: 0x0401A4A5 RID: 107685
		private Assembly mainAssembly;

		// Token: 0x0401A4A6 RID: 107686
		private object syncRoot = new object();
	}
}
