using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal class SPMachineKeyRotationJobDefinition : SPJobDefinition
{
	internal const string DefaultName = "job-config-machine-key-rotation";

	public override string DisplayName => SPResource.GetString("TimerJobTitleMachineKeyRotation");

	public override string Description => SPResource.GetString("SPMachineKeyRotationJobDefinitionJobDescription");

	public SPMachineKeyRotationJobDefinition()
	{
	}

	public SPMachineKeyRotationJobDefinition(string name)
		: base(name, SPFarm.Local.TimerService, null, SPJobLockType.Job)
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
		SPFarm local = SPFarm.Local;
		if (null != local && !local.ServerDebugFlags.Contains(53022))
		{
			SPWebServiceCollection sPWebServiceCollection = new SPWebServiceCollection(local);
			foreach (SPWebService item in sPWebServiceCollection)
			{
				foreach (SPWebApplication webApplication in item.WebApplications)
				{
					try
					{
						string validationKey = SPAspConfigurationFile.GenerateRandomMachineKey();
						string decryptionKey = SPAspConfigurationFile.GenerateRandomMachineKey();
						MachineKeyPersistedConfiguration.Persist(validationKey, decryptionKey, webApplication.Id);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(506304457u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Exception rotating machine key for web application: {0}. Error: {1}", webApplication.DisplayName, ex);
					}
				}
			}
			ULS.SendTraceTag(506304333u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Job for machine key rotation completed successfully.");
		}
		else
		{
			ULS.SendTraceTag(506304332u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "The flight MachineKeyRotation is off and the timer job is skipped");
		}
	}
}
