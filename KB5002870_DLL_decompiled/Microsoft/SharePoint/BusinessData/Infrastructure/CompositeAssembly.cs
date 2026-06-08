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

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

internal class CompositeAssembly
{
	private const int LockTimeout = 300000;

	private static IDictionary<HashCode, CompositeAssembly> assembliesByFingerprint = new Dictionary<HashCode, CompositeAssembly>();

	private static ReaderWriterLock rwLock = new ReaderWriterLock();

	private IDictionary<string, Assembly> dependentAssemblies = new Dictionary<string, Assembly>(1);

	private IList<string> dependentAssemblyOrder;

	private Assembly mainAssembly;

	private object syncRoot = new object();

	public Assembly MainAssembly => mainAssembly;

	public static CompositeAssembly CreateCompositeAssembly(ILobSystemStruct lobSystemStruct, ProxyGenerationResult proxyGenerationResult)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		if (proxyGenerationResult == null)
		{
			throw new ArgumentNullException("proxyGenerationResult");
		}
		if (lobSystemStruct == null)
		{
			throw new ArgumentNullException("lobSystemStruct");
		}
		CompositeAssembly value = null;
		byte[] array = new byte[0];
		if (lobSystemStruct is IScopedNameProvider scopedNameProvider)
		{
			array = Encoding.Unicode.GetBytes(scopedNameProvider.ScopedName);
			ULS.SendTraceTag(1667315322u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Using scoped name '{0}' in Proxy Assembly fingerprint", new object[1] { scopedNameProvider.ScopedName }));
		}
		ULS.SendTraceTag(1667315504u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Computing CompositeAssembly fingerprint");
		byte[] fingerprint = proxyGenerationResult.Fingerprint;
		byte[] array2 = new byte[fingerprint.Length + array.Length];
		fingerprint.CopyTo(array2, 0);
		array.CopyTo(array2, fingerprint.Length);
		HashCode key = new HashCode(array2);
		rwLock.AcquireReaderLock(300000);
		try
		{
			assembliesByFingerprint.TryGetValue(key, out value);
			if (value == null)
			{
				value = BuildCompositeAssembly(lobSystemStruct, proxyGenerationResult);
				LockCookie lockCookie = rwLock.UpgradeToWriterLock(300000);
				try
				{
					assembliesByFingerprint[key] = value;
				}
				finally
				{
					rwLock.DowngradeFromWriterLock(ref lockCookie);
				}
			}
		}
		finally
		{
			rwLock.ReleaseReaderLock();
		}
		return value;
	}

	private static CompositeAssembly BuildCompositeAssembly(ILobSystemStruct lobSystemStruct, ProxyGenerationResult proxyGenerationResult)
	{
		GetAssemblyBytes(lobSystemStruct, proxyGenerationResult, out var mainAssemblyBytes, out var list);
		Assembly assembly;
		try
		{
			assembly = Assembly.Load(mainAssemblyBytes);
		}
		catch (BadImageFormatException innerException)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BadProxyImage"), new object[1] { lobSystemStruct.SystemUtilityType.FullName }), innerException);
		}
		CompositeAssembly compositeAssembly = new CompositeAssembly(assembly);
		if (list != null && list.Count > 0)
		{
			IList<string> list2 = new List<string>(list.Count);
			foreach (byte[] item in list)
			{
				Assembly assembly2 = Assembly.Load(item);
				list2.Add(assembly2.FullName);
				compositeAssembly.AddDependentAssembly(assembly2);
			}
			compositeAssembly.dependentAssemblyOrder = list2;
		}
		return compositeAssembly;
	}

	internal static void GetAssemblyBytes(ILobSystemStruct lobSystemStruct, ProxyGenerationResult proxyGenerationResult, out byte[] mainAssemblyBytes, out IList<byte[]> dependentAssemblies)
	{
		ISystemProxyAssemblyManager proxyAssemblyManager = GetProxyAssemblyManager(lobSystemStruct);
		mainAssemblyBytes = proxyGenerationResult.CompiledBytes;
		dependentAssemblies = null;
		if (proxyAssemblyManager == null)
		{
			return;
		}
		using (new SPMonitoredScope("Microsoft.SharePoint.BusinessData.Infrastructure.CompositeAssembly.BuildCompositeAssembly:  AssemblyManagerType : " + ((object)proxyAssemblyManager).GetType()))
		{
			PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
			permissionSet.Assert();
			try
			{
				try
				{
					mainAssemblyBytes = proxyAssemblyManager.RetreiveAssemblyBytes(proxyGenerationResult.CompiledBytes, ref dependentAssemblies);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(1667315505u, ULSCat.msoulscat_SPS_BusinessData, ex, "Unexpected exception when trying to retreive assembly bytes from SystemUtility of Type '{0}'", lobSystemStruct.SystemUtilityType.FullName);
					Exception ex2 = ex;
					int num = 1;
					while (ex2 != null)
					{
						ULS.SendTraceTag(1731355489u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception  at level {0}: {1}", num, ex2.ToString());
						ex2 = ex2.InnerException;
						num++;
					}
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_BadImplementationOfISystemProxyAssemblyManager"), new object[1] { lobSystemStruct.SystemUtilityType.FullName }), ex);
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
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemAdmin_BadImplementationOfISystemProxyAssemblyManager"), new object[1] { lobSystemStruct.SystemUtilityType.FullName }));
		}
	}

	public CompositeAssembly(Assembly assembly)
	{
		if (assembly == null)
		{
			throw new ArgumentNullException("assembly");
		}
		mainAssembly = assembly;
	}

	public void AddDependentAssembly(Assembly dependentAssembly)
	{
		if (dependentAssembly == null)
		{
			throw new ArgumentNullException("dependentAssembly");
		}
		lock (syncRoot)
		{
			dependentAssemblies[dependentAssembly.FullName] = dependentAssembly;
		}
	}

	public bool ContainsDependentAssembly(string assemblyName)
	{
		if (string.IsNullOrEmpty(assemblyName))
		{
			throw new ArgumentNullException("assemblyName");
		}
		return dependentAssemblies.ContainsKey(assemblyName);
	}

	public Assembly GetDependentAssembly(string assemblyName)
	{
		if (string.IsNullOrEmpty(assemblyName))
		{
			throw new ArgumentNullException("assemblyName");
		}
		return dependentAssemblies[assemblyName];
	}

	internal int GetDependentAssemblyOrder(string assemblyName)
	{
		if (dependentAssemblyOrder == null)
		{
			return -1;
		}
		for (int i = 0; i < dependentAssemblyOrder.Count; i++)
		{
			if (dependentAssemblyOrder[i].Equals(assemblyName, StringComparison.Ordinal))
			{
				return i;
			}
		}
		return -1;
	}

	private static ISystemProxyAssemblyManager GetProxyAssemblyManager(ILobSystemStruct lobSystem)
	{
		if (lobSystem == null)
		{
			throw new ArgumentNullException("lobSystem");
		}
		ISystemProxyAssemblyManager val = null;
		using (new SPMonitoredScope("Microsoft.SharePoint.BusinessData.Infrastructure.CompositeAssembly.GetProxyAssemblyManager:  lobSystem.SystemUtilityType : " + lobSystem.SystemUtilityType))
		{
			PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
			permissionSet.Assert();
			try
			{
				try
				{
					ULS.SendTraceTag(1667315506u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Creating ISystemProxyAssemblyManager from System utility.");
					object obj = Activator.CreateInstance(lobSystem.SystemUtilityType);
					val = (ISystemProxyAssemblyManager)((obj is ISystemProxyAssemblyManager) ? obj : null);
					ULS.SendTraceTag(1667315507u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Created assembly manager of Type '{0}' for LobSystem '{1}'", (val == null) ? "null" : ((object)val).ToString(), ((IMetadataStruct)lobSystem).Name);
					return val;
				}
				catch (TargetInvocationException ex)
				{
					ULS.SendTraceTag(1667315508u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Unable to instantiate System Utility of Type '{0}'", lobSystem.SystemUtilityType);
					Exception ex2 = ex;
					int num = 1;
					while (ex2 != null)
					{
						ULS.SendTraceTag(1667315509u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Inner exception {0} : ", num);
						ULS.SendTraceTag(1667315510u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex2.ToString());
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
	}
}
