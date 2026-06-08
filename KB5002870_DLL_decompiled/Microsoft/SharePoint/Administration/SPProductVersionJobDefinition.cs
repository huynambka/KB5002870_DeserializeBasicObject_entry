using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration;

[Guid("8F252F81-E991-4A30-8AA9-1E69397B62AD")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPProductVersionJobDefinition : SPJobDefinition
{
	internal static readonly string RegularName = "job-admin-product-version";

	internal static readonly string StartupName = "startup-job-admin-product-version";

	private static readonly string NeedCreateRegName = "CreateProductVersionJob";

	public static bool NeedToCreateJob
	{
		get
		{
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS");
				if (registryKey == null)
				{
					ULS.SendTraceTag(960051317u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Error opening reg key SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS");
					return false;
				}
				object value = registryKey.GetValue(NeedCreateRegName);
				if (value == null)
				{
					ULS.SendTraceTag(960051318u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, NeedCreateRegName + " not found");
					return false;
				}
				ULS.SendTraceTag(960051319u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, NeedCreateRegName + " found: " + value.ToString());
				return value.ToString() != "0";
			}
			catch (SecurityException ex)
			{
				ULS.SendTraceTag(960051320u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Error checking product version job " + ex.Message);
			}
			return false;
		}
		set
		{
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS", writable: true);
				if (registryKey == null)
				{
					ULS.SendTraceTag(960051321u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Error opening reg key SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS");
				}
				else
				{
					registryKey.SetValue(NeedCreateRegName, value ? "1" : "0");
				}
			}
			catch (SecurityException ex)
			{
				ULS.SendTraceTag(960051322u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Error setting NeedToCreateJob " + ex.Message);
			}
		}
	}

	public override string DisplayName
	{
		get
		{
			if (base.Server == null)
			{
				return SPResource.GetString("RegularProductVersionJobTitle");
			}
			return SPResource.GetString("StartupProductVersionJobTitle", base.Server.Address);
		}
	}

	public override string Description => SPResource.GetString("ProductVersionJobDescription");

	public SPProductVersionJobDefinition()
	{
	}

	internal SPProductVersionJobDefinition(SPFarm farm, SPServer server)
		: base(StartupName + server.Id.ToString(), farm.TimerService, server, SPJobLockType.None)
	{
		base.Schedule = new SPOneTimeSchedule(DateTime.Now);
	}

	internal SPProductVersionJobDefinition(SPFarm farm)
		: base(RegularName, farm.TimerService, null, SPJobLockType.None)
	{
		base.Schedule = SPSchedule.FromString("daily between 00:51:00 and 00:53:00");
	}

	public override void Execute(Guid targetInstanceId)
	{
		if (Name != RegularName)
		{
			SPAdministrationMutex sPAdministrationMutex = new SPAdministrationMutex("_MSIExecute");
			ULS.SendTraceTag(1718956082u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Waiting for Installer to finish before checking patches.");
			using (sPAdministrationMutex.Acquire())
			{
			}
			ULS.SendTraceTag(1718956083u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Finished waiting for Installer; now check patches.");
		}
		Guid id = SPServer.Local.Id;
		SPServerProductInfo.UpdateProductInfoInDatabase(id);
	}

	public override void Delete()
	{
		base.Delete();
		if (null != base.Server)
		{
			NeedToCreateJob = false;
		}
	}
}
