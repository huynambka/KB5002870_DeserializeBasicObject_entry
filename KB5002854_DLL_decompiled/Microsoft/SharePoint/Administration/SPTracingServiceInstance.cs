using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration;

[Guid("B3CEA58C-2167-49dd-8526-3833F6ADF7B4")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPTracingServiceInstance : SPWindowsServiceInstance
{
	internal static SPTracingServiceInstance Local => SPServer.Local.ServiceInstances.GetValue<SPTracingServiceInstance>();

	public SPTracingServiceInstance()
	{
	}

	internal SPTracingServiceInstance(string name, SPServer server, SPTracingService service)
		: base(name, server, service)
	{
		Status = SPObjectStatus.Online;
	}

	internal static void StaticStart()
	{
		try
		{
			string localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS", "LogDir");
			localMachineRegistryValue = Environment.ExpandEnvironmentVariables(localMachineRegistryValue);
			Directory.CreateDirectory(localMachineRegistryValue);
			SPServer.GivePermissions(new DirectoryInfo(localMachineRegistryValue), WellKnownSidType.LocalServiceSid, FileSystemRights.Read | FileSystemRights.Write | FileSystemRights.Delete);
			SPWindowsServiceInstance.Enable(SPConstants.TraceServiceName, autoStart: true);
			SPAdvApi32.StartService(SPConstants.TraceServiceName);
		}
		catch (Exception)
		{
		}
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		if (SPServerRole.SingleServerFarm != serverRole && SPServerRole.Application != serverRole && SPServerRole.WebFrontEnd != serverRole && SPServerRole.DistributedCache != serverRole && SPServerRole.Search != serverRole)
		{
			return SPServerRole.Custom == serverRole;
		}
		return true;
	}
}
