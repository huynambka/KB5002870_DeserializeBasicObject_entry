using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Administration;

[Guid("F423E69C-1DF3-4181-BABD-B5146760C84C")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true, ApplyToMembers = false)]
internal sealed class PsiServiceInstance : SPIisWebServiceInstance
{
	private const int MaxProvisionRetry = 3;

	private const int ProvisionRetryIntervalSeconds = 15;

	public override string TypeName => PrjAdminResourceManager.GetLocalizedString("projectapplicationservice_description");

	internal static ProjectQueueServiceInstance QueueServiceInstance => ((SPPersistedObjectCollection<SPServiceInstance>)(object)SPServer.Local.ServiceInstances).GetValue<ProjectQueueServiceInstance>();

	internal static ProjectEventServiceInstance EventServiceInstance => ((SPPersistedObjectCollection<SPServiceInstance>)(object)SPServer.Local.ServiceInstances).GetValue<ProjectEventServiceInstance>();

	internal static ProjectCalcServiceInstance CalcServiceInstance => ((SPPersistedObjectCollection<SPServiceInstance>)(object)SPServer.Local.ServiceInstances).GetValue<ProjectCalcServiceInstance>();

	public PsiServiceInstance()
	{
	}

	public PsiServiceInstance(SPServer server, PsiService service)
		: base(server, (SPIisWebService)(object)service)
	{
	}

	public PsiServiceInstance(string name, SPServer server, PsiService service)
		: base(server, (SPIisWebService)(object)service)
	{
	}

	public override void Provision()
	{
		try
		{
			ULS.SendTraceTag(913652089u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Beginning ProjectApplicationServiceInstance.Provision()");
			PSUtility.RunWithRetry(delegate
			{
				_003C_003En__FabricatedMethod2();
				if ((SPPersistedObject)(object)QueueServiceInstance != (SPPersistedObject)null && (SPPersistedObject)(object)EventServiceInstance != (SPPersistedObject)null && (SPPersistedObject)(object)CalcServiceInstance != (SPPersistedObject)null)
				{
					((SPPersistedObject)QueueServiceInstance).Provision();
					((SPPersistedObject)EventServiceInstance).Provision();
					((SPPersistedObject)CalcServiceInstance).Provision();
				}
			}, null, 3, 15);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(913652090u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ex);
			throw;
		}
		finally
		{
			ULS.SendTraceTag(913662256u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Ending ProjectApplicationServiceInstance.Provision()");
		}
	}

	public override void Unprovision()
	{
		try
		{
			ULS.SendTraceTag(913662257u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Beginning ProjectApplicationServiceInstance.Unprovision()");
			PSUtility.RunWithRetry(delegate
			{
				if ((SPPersistedObject)(object)QueueServiceInstance != (SPPersistedObject)null && (SPPersistedObject)(object)EventServiceInstance != (SPPersistedObject)null && (SPPersistedObject)(object)CalcServiceInstance != (SPPersistedObject)null)
				{
					((SPPersistedObject)QueueServiceInstance).Unprovision();
					((SPPersistedObject)EventServiceInstance).Unprovision();
					((SPPersistedObject)CalcServiceInstance).Unprovision();
				}
				_003C_003En__FabricatedMethod5();
			}, null, 3, 15);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(913662258u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ex);
			throw;
		}
		finally
		{
			ULS.SendTraceTag(913662259u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Ending ProjectApplicationServiceInstance.Unprovision()");
		}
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
		((SPIisWebServiceInstance)this).Provision();
	}

	[CompilerGenerated]
	private void _003C_003En__FabricatedMethod5()
	{
		((SPIisWebServiceInstance)this).Unprovision();
	}
}
