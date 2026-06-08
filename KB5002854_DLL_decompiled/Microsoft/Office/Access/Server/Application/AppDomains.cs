using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Application;

internal static class AppDomains
{
	[ComImport]
	[Guid("CB2F6723-AB3A-11d2-9C40-00C04FA30A3E")]
	private class CorRuntimeHost
	{
	}

	[Guid("CB2F6722-AB3A-11D2-9C40-00C04FA30A3E")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface ICorRuntimeHost
	{
		void CreateLogicalThreadState();

		void DeleteLogicalThreadState();

		void SwitchInLogicalThreadState();

		void SwitchOutLogicalThreadState();

		void LocksHeldByLogicalThread();

		void MapFile();

		void GetConfiguration();

		void Start();

		void Stop();

		void CreateDomain();

		void GetDefaultDomain();

		void EnumDomains(out IntPtr enumHandle);

		void NextDomain(IntPtr enumHandle, [MarshalAs(UnmanagedType.IUnknown)] ref object appDomain);

		void CloseEnum(IntPtr enumHandle);

		void CreateDomainEx();

		void CreateDomainSetup();

		void CreateEvidence();

		void UnloadDomain();

		void CurrentDomain();
	}

	private static List<AppDomain> loadedDomains;

	private static AppDomain defaultDomain;

	public static AppDomain DefaultDomain
	{
		get
		{
			if (defaultDomain == null)
			{
				ULS.SendTraceTag(17949474u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "AppDomains.DefaultDomain: defaultDomain is null. Initializing.");
				if (loadedDomains == null)
				{
					ULS.SendTraceTag(17949475u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "AppDomains.DefaultDomain: loadedDomains is null. Initializing.");
					loadedDomains = LoadDomains();
				}
				foreach (AppDomain loadedDomain in loadedDomains)
				{
					if (loadedDomain.IsDefaultAppDomain())
					{
						ULS.SendTraceTag(17949504u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "AppDomains.DefaultDomain: Found default AppDomain '{0}'", loadedDomain.FriendlyName);
						defaultDomain = loadedDomain;
						break;
					}
				}
			}
			ULS.ShipAssertTag(17949505u, ULSCat.msoulscat_ACCSRV14_Administration, defaultDomain != null, "AppDomains.DefaultDomain: the default domain must not be null");
			return defaultDomain;
		}
	}

	internal static List<AppDomain> LoadDomains()
	{
		ICorRuntimeHost corRuntimeHost = (ICorRuntimeHost)new CorRuntimeHost();
		List<AppDomain> list = new List<AppDomain>();
		try
		{
			IntPtr enumHandle = IntPtr.Zero;
			corRuntimeHost.EnumDomains(out enumHandle);
			try
			{
				object appDomain = null;
				corRuntimeHost.NextDomain(enumHandle, ref appDomain);
				while (appDomain != null)
				{
					AppDomain appDomain2 = (AppDomain)appDomain;
					ULS.SendTraceTag(17949506u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "Found AppDomain: FriendlyName='{0}', Default={1}", appDomain2.FriendlyName, appDomain2.IsDefaultAppDomain());
					list.Add(appDomain2);
					appDomain = null;
					corRuntimeHost.NextDomain(enumHandle, ref appDomain);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17949507u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.High, "Unexpected exception enumerating AppDomains: {0}", ex.ToString());
			}
			finally
			{
				corRuntimeHost.CloseEnum(enumHandle);
			}
		}
		finally
		{
			Marshal.ReleaseComObject(corRuntimeHost);
		}
		return list;
	}
}
