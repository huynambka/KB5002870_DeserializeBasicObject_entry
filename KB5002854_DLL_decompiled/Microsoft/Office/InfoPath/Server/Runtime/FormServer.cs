using System;
using System.Reflection;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Runtime;

internal sealed class FormServer
{
	private static object _initializationLock = new object();

	private static FormServerPerfmonManager _perfmonManager;

	internal static bool IsPremium => SetupLicensing.IsProductInstalled(SetupLicensingConstants.Acid.OfficeServerPremiumTrial, SetupLicensingConstants.Acid.OfficeServerPremium);

	internal static FormServerPerfmonManager PerfmonManager
	{
		get
		{
			if (_perfmonManager == null)
			{
				lock (_initializationLock)
				{
					if (_perfmonManager == null)
					{
						_perfmonManager = new FormServerPerfmonManager();
					}
				}
			}
			return _perfmonManager;
		}
	}

	private FormServer()
	{
	}

	internal static void InitializeStaticObjects(bool initalizeUls)
	{
		lock (_initializationLock)
		{
			if (initalizeUls)
			{
				ULS.Initialize();
			}
			DomainUnloadHelper.EnsureDomainUnloadHandlerAttached();
		}
	}

	internal static Version GetVersion()
	{
		return Assembly.GetExecutingAssembly().GetName().Version;
	}
}
