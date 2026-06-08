using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Administration;

[Guid("03475AB2-4923-436e-BE96-B2837035E7CE")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true, ApplyToMembers = false)]
internal sealed class LicensingJob : SPJobDefinition
{
	internal const string DefaultName = "job-licensing";

	public override string Description => StringResourceManager.GetString("LicensingJobDescription");

	public override string DisplayName => StringResourceManager.GetString("LicensingJobTitle");

	public LicensingJob()
	{
	}

	internal LicensingJob(string name, SPService service)
		: base(name, service, (SPServer)null, (SPJobLockType)0)
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
		Licensing.SyncConfigurationDatabase();
	}

	internal static void Register()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			SPService value = (SPService)(object)((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<OfficeServerService>();
			if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
			{
				LicensingJob value2 = ((SPPersistedObjectCollection<SPJobDefinition>)(object)value.JobDefinitions).GetValue<LicensingJob>("job-licensing");
				if ((SPPersistedObject)(object)value2 == (SPPersistedObject)null)
				{
					ULS.SendTraceTag(913336937u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Register Licensing job", null);
					value2 = new LicensingJob("job-licensing", value);
					((SPJobDefinition)value2).Schedule = (SPSchedule)new SPHourlySchedule();
					((SPPersistedObject)value2).Update();
					ULS.SendTraceTag(913336938u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Licensing Job registered", null);
				}
				return;
			}
			ULS.SendTraceTag(926447975u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Office Server service not found in farm.");
			throw new InvalidOperationException(StringResourceManager.GetString("Exception_LicensingJob_cs0"));
		}
		ULS.SendTraceTag(913336940u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Local farm not found.");
		throw new InvalidOperationException(StringResourceManager.GetString("Exception_LicensingJob_cs1"));
	}

	internal static void Unregister()
	{
		SPFarm local = SPFarm.Local;
		if (!((SPPersistedObject)(object)local != (SPPersistedObject)null))
		{
			return;
		}
		SPService value = (SPService)(object)((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<OfficeServerService>();
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			LicensingJob value2 = ((SPPersistedObjectCollection<SPJobDefinition>)(object)value.JobDefinitions).GetValue<LicensingJob>("job-licensing");
			if ((SPPersistedObject)(object)value2 != (SPPersistedObject)null)
			{
				ULS.SendTraceTag(913336941u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Unregistering Licensing Synchronizer timer job.");
				((SPPersistedObject)value2).Delete();
				ULS.SendTraceTag(913336942u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Unregistered Licensing Synchronizer timer job.");
			}
		}
	}
}
