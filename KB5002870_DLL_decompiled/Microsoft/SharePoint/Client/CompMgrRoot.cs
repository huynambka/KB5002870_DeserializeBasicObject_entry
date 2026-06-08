using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using Microsoft.SPExtensions.ISPCompMgr;

namespace Microsoft.SharePoint.Client;

public static class CompMgrRoot
{
	internal static string typeNameExpMgr = "SPComponent.ExpMgr";

	internal static string typeNameCompMgr = "SPComponent.CompMgr";

	internal static string defaultSetName = "production";

	internal static string appName = "SharePoint";

	internal static ICompMgr compMgr = null;

	internal static IExpMgr expMgr = null;

	private static object lockObject = new object();

	internal static void ULSTrace(string msg, TraceLevel level)
	{
		ClientServiceHost clientServiceHost = ClientServiceHost.CreateServiceHost();
		clientServiceHost.SendTraceTag(19257170u, level, msg);
	}

	internal static void MyCompMgrInit(object obj, object data)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		ICompMgr val = (ICompMgr)((obj is ICompMgr) ? obj : null);
		Dictionary<string, TypeInitDelegate> dictionary = data as Dictionary<string, TypeInitDelegate>;
		((ICompMgrInit)val).SetInstallPath(new InstallPathDelegate(MyInstallPath));
		((ICompMgrInit)val).SetLogger(new LoggerDelegate(MyULSTracer));
		((ICompMgrInit)val).SetAppName(appName);
		val.SetRing(new RingDelegate(MyRing));
		val.SetThumbPrint(new ThumbprintDelegate(MyThumbPrint));
		val.SetRevertToSelf(new RevertToSelfDelegate(MyRevertToSelf));
		((ICompMgrInit)val).GetAllData((string)null);
		val.SetTypeInit(typeNameCompMgr, new TypeInitDelegate(MyCompMgrInit));
		val.SetQOSLogger(new QOSLoggerDelegate(MyQosLogger));
		if (dictionary == null)
		{
			return;
		}
		foreach (string key in dictionary.Keys)
		{
			val.SetTypeInit(key, dictionary[key]);
		}
	}

	internal static void MyExpMgrInit(object obj, object data)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_0055: Expected O, but got Unknown
		//IL_0055: Expected O, but got Unknown
		IExpMgr val = (IExpMgr)((obj is IExpMgr) ? obj : null);
		val.SetLogger(new LoggerDelegate(MyULSTracer));
		val.SetRevertToSelf(new RevertToSelfDelegate(MyRevertToSelf));
		val.SetExpRules(new UserIDDelegate(MyUserID), new CookieDelegate(MyCookie), new TenantDelegate(MyTenant));
	}

	internal static void MyULSTracer(string message, short traceLevel)
	{
		ClientServiceHost clientServiceHost = ClientServiceHost.CreateServiceHost();
		clientServiceHost.SendTraceTag(18706639u, (TraceLevel)traceLevel, message);
	}

	internal static void MyQosLogger(string message, bool failed, bool cumulative)
	{
		ClientServiceHost clientServiceHost = ClientServiceHost.CreateServiceHost();
		clientServiceHost.SendQosMessage(message, failed, cumulative);
	}

	internal static string MyInstallPath()
	{
		ClientServiceHost clientServiceHost = ClientServiceHost.CreateServiceHost();
		return clientServiceHost.GetInstallPath();
	}

	internal static string MyRing()
	{
		ClientServiceHost clientServiceHost = ClientServiceHost.CreateServiceHost();
		return clientServiceHost.GetRing();
	}

	internal static string MyThumbPrint()
	{
		ClientServiceHost clientServiceHost = ClientServiceHost.CreateServiceHost();
		return clientServiceHost.GetThumbprint();
	}

	internal static IDisposable MyRevertToSelf()
	{
		ClientServiceHost clientServiceHost = ClientServiceHost.CreateServiceHost();
		return clientServiceHost.CMRevertToSelf();
	}

	internal static string MyUserID()
	{
		ClientServiceHost clientServiceHost = ClientServiceHost.CreateServiceHost();
		return clientServiceHost.GetUserID();
	}

	internal static string MyCookie()
	{
		ClientServiceHost clientServiceHost = ClientServiceHost.CreateServiceHost();
		return clientServiceHost.GetCookie();
	}

	internal static string MyTenant()
	{
		ClientServiceHost clientServiceHost = ClientServiceHost.CreateServiceHost();
		return clientServiceHost.GetTenant();
	}

	private static bool EnsureComponents()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		bool result = false;
		try
		{
			if (compMgr == null)
			{
				lock (lockObject)
				{
					if (compMgr == null)
					{
						ICompMgr val = null;
						ULSTrace("Component Mananger Root: Initializing the component manager root.", TraceLevel.Info);
						ICompMgrInit val2 = (ICompMgrInit)(object)new CompMgr();
						val2.SetLogger(new LoggerDelegate(MyULSTracer));
						val2.SetInstallPath(new InstallPathDelegate(MyInstallPath));
						val2.SetAppName(appName);
						string text = val2.FindProductionCompSetPath();
						ULSTrace("Component Mananger Root: Find the real component manager.", TraceLevel.Info);
						if (val2.GetAllData(text))
						{
							ULSTrace("Component Mananger Root: Load the real component manager.", TraceLevel.Info);
							val = val2.Reload();
							ULSTrace("Component Mananger Root: Init the real component manager.", TraceLevel.Info);
							MyCompMgrInit(val, null);
							ULSTrace("Component Mananger Root: Load the experiment manager.", TraceLevel.Info);
							val.SetTypeInit(typeNameExpMgr, new TypeInitDelegate(MyExpMgrInit));
							object obj = val.RetrieveInstance(defaultSetName, typeNameExpMgr);
							expMgr = (IExpMgr)((obj is IExpMgr) ? obj : null);
							compMgr = val;
							ULSTrace("Component Mananger Root: Loaded the experiment manager.", TraceLevel.Info);
						}
					}
				}
			}
			if (compMgr != null && expMgr != null)
			{
				result = true;
			}
			else
			{
				ULSTrace("Component Mananger Root: Something went wrong loading the component manager.", TraceLevel.Error);
				compMgr = null;
				expMgr = null;
			}
		}
		catch (Exception ex)
		{
			ClientServiceHost clientServiceHost = ClientServiceHost.CreateServiceHost();
			clientServiceHost.SendTraceTag(18706640u, TraceLevel.Error, ex.Message);
			compMgr = null;
			expMgr = null;
		}
		return result;
	}

	public static object CreateInstance(string type)
	{
		if (EnsureComponents())
		{
			expMgr.ProcessMessages(compMgr);
			return compMgr.CreateInstance(expMgr.GetExpName(compMgr), type);
		}
		return null;
	}

	public static object CreateInstanceWithKey(string type, string keyIn)
	{
		if (EnsureComponents())
		{
			expMgr.ProcessMessages(compMgr);
			return compMgr.CreateInstance(expMgr.GetExpNameFromKey(compMgr, keyIn), type);
		}
		return null;
	}

	public static object RetrieveInstance(string type)
	{
		if (EnsureComponents())
		{
			expMgr.ProcessMessages(compMgr);
			return compMgr.RetrieveInstance(expMgr.GetExpName(compMgr), type);
		}
		return null;
	}

	public static Assembly GetExpAssembly(string assemblyName)
	{
		Assembly result = null;
		if (EnsureComponents())
		{
			result = compMgr.GetExpAssembly(expMgr.GetExpName(compMgr), assemblyName);
		}
		return result;
	}

	public static IEnumerable<Assembly> GetExpAssemblies(string assemblyName)
	{
		if (EnsureComponents() && compMgr != null)
		{
			return compMgr.GetExpAssemblies(expMgr.GetExpName(compMgr));
		}
		return null;
	}
}
