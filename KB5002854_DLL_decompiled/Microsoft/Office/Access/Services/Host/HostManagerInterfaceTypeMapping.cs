using System;
using System.Collections.Generic;

namespace Microsoft.Office.Access.Services.Host;

internal static class HostManagerInterfaceTypeMapping
{
	private const string DefaultHostAssemblyName = "Microsoft.Office.Access.Services.Moss";

	private static IEnumerable<HostManagerInterfaceType> s_interfaceTypeMapping = new HostManagerInterfaceType[6]
	{
		new HostManagerInterfaceType(typeof(IUserTokenPeer), "Microsoft.Office.Access.Services.Moss", "Microsoft.Office.Access.Services.MossHost.MossUserTokenPeer"),
		new HostManagerInterfaceType(typeof(IApplicationHostPeer), "Microsoft.Office.Access.Services.Moss", "Microsoft.Office.Access.Services.MossHost.MossApplicationHost"),
		new HostManagerInterfaceType(typeof(IAccessServicesHostInstance), "Microsoft.Office.Access.Services.Moss", "Microsoft.Office.Access.Services.MossHost.AccessServicesHost"),
		new HostManagerInterfaceType(typeof(IEncodingPeer), "Microsoft.Office.Access.Services.Moss", "Microsoft.Office.Access.Services.MossHost.MossEncodingPeer"),
		new HostManagerInterfaceType(typeof(IPackageManager), "Microsoft.Office.Access.Services.Moss", "Microsoft.Office.Access.Services.MossHost.MossPackageManager"),
		new HostManagerInterfaceType(typeof(IAccessFeatureFlightingStatus), "Microsoft.Office.Access.Services.Moss", "Microsoft.Office.Access.Services.MossHost.AccessFeatureFlightingStatus")
	};

	public static IEnumerable<HostManagerInterfaceType> Mappings
	{
		get
		{
			return s_interfaceTypeMapping;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			s_interfaceTypeMapping = value;
			HostManager.RebuildDefaultClassNameMap();
		}
	}
}
