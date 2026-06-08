using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.ServiceProcess;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Administration;

internal abstract class ProjectServiceInstanceBase : SPWindowsServiceInstance
{
	public ProjectServiceInstanceBase()
	{
	}

	public ProjectServiceInstanceBase(string name, SPServer server, SPWindowsService service)
		: base(name, server, service)
	{
	}

	public override void Provision()
	{
		_ = ((SPServiceInstance)this).Service;
		PSUtility.RunWithRetry(delegate
		{
			_003C_003En__FabricatedMethod2();
		}, delegate(Exception e)
		{
			if (e is InvalidOperationException ex)
			{
				if (!(ex.InnerException is Win32Exception { NativeErrorCode: 1053 }))
				{
					return false;
				}
				ULS.SendTraceTag(1714580790u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.High, "Service {0} failed to start in the alloted time", ((SPPersistedObject)((SPServiceInstance)this).Service).Name);
				return true;
			}
			if (e is System.ServiceProcess.TimeoutException)
			{
				ULS.SendTraceTag(565848u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.High, "Service {0} failed to start in the allotted time", ((SPPersistedObject)((SPServiceInstance)this).Service).Name);
				return true;
			}
			return false;
		}, 3, 10000);
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between I4 and Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between I4 and Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between I4 and Unknown
		if (4 != (int)serverRole && 2 != (int)serverRole)
		{
			return 1 == (int)serverRole;
		}
		return true;
	}

	[CompilerGenerated]
	private void _003C_003En__FabricatedMethod2()
	{
		((SPWindowsServiceInstance)this).Provision();
	}
}
