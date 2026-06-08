using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Threading;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.Office.Server.ApplicationRegistry.Search;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal static class AppDomainRouter
{
	private const int LockTimeout = 100000;

	private static IDictionary<string, AppDomain> sspIdAppDomainMap = new Dictionary<string, AppDomain>();

	private static ReaderWriterLock sspIdAppDomainMapLock = new ReaderWriterLock();

	private static IDictionary<string, IDictionary<string, Pair<object, MethodInfo>>> sspIdMethodHashMap = new Dictionary<string, IDictionary<string, Pair<object, MethodInfo>>>();

	private static string defaultAppDomainSspId;

	private static object syncRoot = new object();

	internal static void PrepareMethod(string sspAppId, Type methodClass, string methodName, bool allowAppDomainCreation)
	{
		if (string.IsNullOrEmpty(sspAppId))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8594)), "sspAppId");
		}
		if (methodClass == null)
		{
			throw new ArgumentNullException("methodClass");
		}
		if (string.IsNullOrEmpty(methodName))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8595)), "methodName");
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(926250849u, ULSCat.msoulscat_SPS_BusinessData, "Preparing Method '" + methodName + "' on Type '" + methodClass.AssemblyQualifiedName + "' in AppDomain '" + AppDomain.CurrentDomain.FriendlyName + "' for SSP with Id '" + sspAppId + "'");
		}
		AppDomain sspAppDomain = GetSspAppDomain(sspAppId, allowAppDomainCreation);
		object obj = sspAppDomain.CreateInstanceAndUnwrap(Assembly.GetExecutingAssembly().FullName, methodClass.FullName, ignoreCase: false, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, null, null, null, null);
		MethodInfo method = obj.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		Pair<object, MethodInfo> value = new Pair<object, MethodInfo>(obj, method);
		IDictionary<string, Pair<object, MethodInfo>> dictionary = null;
		if (sspIdMethodHashMap.ContainsKey(sspAppId))
		{
			dictionary = sspIdMethodHashMap[sspAppId];
		}
		else
		{
			dictionary = new Dictionary<string, Pair<object, MethodInfo>>();
			sspIdMethodHashMap[sspAppId] = dictionary;
		}
		if (!dictionary.ContainsKey(methodName))
		{
			dictionary[methodName] = value;
			return;
		}
		throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8596), new object[2] { methodName, sspAppId }));
	}

	internal static bool UsesDefaultAppDomain(string sspAppId)
	{
		if (string.IsNullOrEmpty(sspAppId))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8594)), "sspAppId");
		}
		if (defaultAppDomainSspId == null)
		{
			lock (syncRoot)
			{
				if (defaultAppDomainSspId == null)
				{
					defaultAppDomainSspId = sspAppId;
					if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
					{
						PortalLog.LogStringTag(926250850u, ULSCat.msoulscat_SPS_BusinessData, "Using default AppDomain '" + AppDomain.CurrentDomain.FriendlyName + "' for SSP with Id '" + sspAppId + "'");
					}
				}
			}
		}
		return sspAppId.Equals(defaultAppDomainSspId);
	}

	internal static object ExecuteStatic(string sspAppId, string methodToExecuteName, Type typeWithMethodLogic, object[] args)
	{
		return ExecuteStatic(sspAppId, allowAppDomainCreation: false, methodToExecuteName, typeWithMethodLogic, args);
	}

	internal static object ExecuteStatic(string sspAppId, bool allowAppDomainCreation, string methodToExecuteName, Type typeWithMethodLogic, object[] args)
	{
		if (string.IsNullOrEmpty(sspAppId))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8594)), "sspAppId");
		}
		if (string.IsNullOrEmpty(methodToExecuteName))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8595)), "methodToExecuteName");
		}
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		GetSspAppDomain(sspAppId, allowAppDomainCreation);
		IDictionary<string, Pair<object, MethodInfo>> value = null;
		sspIdMethodHashMap.TryGetValue(sspAppId, out value);
		if (value == null)
		{
			lock (syncRoot)
			{
				sspIdMethodHashMap.TryGetValue(sspAppId, out value);
				if (value == null)
				{
					value = new Dictionary<string, Pair<object, MethodInfo>>();
					sspIdMethodHashMap[sspAppId] = value;
				}
			}
		}
		if (!value.ContainsKey(methodToExecuteName))
		{
			lock (syncRoot)
			{
				if (!value.ContainsKey(methodToExecuteName))
				{
					PrepareMethod(sspAppId, typeWithMethodLogic, methodToExecuteName, allowAppDomainCreation);
				}
			}
		}
		Pair<object, MethodInfo> pair = value[methodToExecuteName];
		try
		{
			return pair.Second.Invoke(pair.First, args);
		}
		catch (TargetInvocationException ex)
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(926250851u, ULSCat.msoulscat_SPS_BusinessData, "Error while executing method in parallel AppDomain: ");
				Exception ex2 = ex;
				int num = 1;
				while (ex2 != null)
				{
					PortalLog.LogStringTag(926250852u, ULSCat.msoulscat_SPS_BusinessData, "Inner exception " + num + ": ");
					PortalLog.LogStringTag(926250853u, ULSCat.msoulscat_SPS_BusinessData, ex2.ToString());
					ex2 = ex2.InnerException;
					num = checked(num + 1);
				}
			}
			throw ex.InnerException;
		}
	}

	internal static void UnloadSspAppDomain(string sspAppId)
	{
		if (string.IsNullOrEmpty(sspAppId))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8594)), "sspAppId");
		}
		AppDomain sspAppDomain = GetSspAppDomain(sspAppId, allowCreation: false);
		AppDomain.Unload(sspAppDomain);
		LockCookie? lockCookie = null;
		if (!sspIdAppDomainMapLock.IsReaderLockHeld)
		{
			sspIdAppDomainMapLock.AcquireWriterLock(100000);
		}
		else
		{
			lockCookie = sspIdAppDomainMapLock.UpgradeToWriterLock(100000);
		}
		try
		{
			sspIdAppDomainMap.Remove(sspAppId);
			sspIdMethodHashMap.Remove(sspAppId);
		}
		finally
		{
			if (!lockCookie.HasValue)
			{
				sspIdAppDomainMapLock.ReleaseWriterLock();
			}
			else
			{
				LockCookie lockCookie2 = lockCookie.Value;
				sspIdAppDomainMapLock.DowngradeFromWriterLock(ref lockCookie2);
			}
		}
		if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
		{
			PortalLog.LogStringTag(926250854u, ULSCat.msoulscat_SPS_BusinessData, "Unloaded AppDomain for secondary SSP with Id '" + sspAppId + "'");
		}
	}

	internal static void UnloadAll()
	{
		sspIdAppDomainMapLock.AcquireReaderLock(100000);
		ICollection<string> keys = sspIdAppDomainMap.Keys;
		string[] array = new string[keys.Count];
		keys.CopyTo(array, 0);
		string[] array2 = array;
		foreach (string sspAppId in array2)
		{
			UnloadSspAppDomain(sspAppId);
		}
		sspIdAppDomainMapLock.ReleaseReaderLock();
		defaultAppDomainSspId = null;
	}

	private static AppDomain GetSspAppDomain(string sspAppId, bool allowCreation)
	{
		if (sspAppId.Equals(defaultAppDomainSspId))
		{
			return AppDomain.CurrentDomain;
		}
		AppDomain appDomain = null;
		try
		{
			sspIdAppDomainMapLock.AcquireReaderLock(100000);
			if (sspIdAppDomainMap.ContainsKey(sspAppId))
			{
				appDomain = sspIdAppDomainMap[sspAppId];
			}
			else
			{
				if (!allowCreation)
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8597), new object[1] { sspAppId }), "sspAppId");
				}
				if (string.IsNullOrEmpty(defaultAppDomainSspId))
				{
					appDomain = AppDomain.CurrentDomain;
					defaultAppDomainSspId = sspAppId;
					if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
					{
						PortalLog.LogStringTag(926250855u, ULSCat.msoulscat_SPS_BusinessData, "Using default AppDomain '" + AppDomain.CurrentDomain.FriendlyName + "' for SSP with Id '" + sspAppId + "'");
					}
				}
				else
				{
					AppDomainSetup setupInformation = AppDomain.CurrentDomain.SetupInformation;
					appDomain = AppDomain.CreateDomain(sspAppId, null, setupInformation);
					LockCookie? lockCookie = sspIdAppDomainMapLock.UpgradeToWriterLock(100000);
					try
					{
						sspIdAppDomainMap[sspAppId] = appDomain;
					}
					finally
					{
						LockCookie lockCookie2 = lockCookie.Value;
						sspIdAppDomainMapLock.DowngradeFromWriterLock(ref lockCookie2);
					}
					if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
					{
						PortalLog.LogStringTag(926250856u, ULSCat.msoulscat_SPS_BusinessData, "Created AppDomain for secondary SSP with Id '" + sspAppId + "'");
					}
				}
			}
		}
		finally
		{
			sspIdAppDomainMapLock.ReleaseReaderLock();
		}
		return appDomain;
	}
}
