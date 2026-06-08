using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("B2930EB1-4B06-473B-8DA8-B90F4BB1E532")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPSolutionResourceUsageUpdateJobDefinition : SPJobDefinition
{
	internal const string DefaultName = "job-solution-resource-usage-update";

	public override string DisplayName => SPResource.GetString("TimerJobTitleSolutionResourceUsageUpdate");

	public override string Description => SPResource.GetString("SPSolutionResourceUsageUpdateJobDescription");

	public override bool EnableBackup => true;

	public SPSolutionResourceUsageUpdateJobDefinition()
	{
	}

	public SPSolutionResourceUsageUpdateJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication, null, SPJobLockType.ContentDatabase)
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
		SPWebApplication sPWebApplication = base.Parent as SPWebApplication;
		SPContentDatabase sPContentDatabase = sPWebApplication.ContentDatabases[targetInstanceId];
		SPSolutionResourceUsageUpdateProcessor sPSolutionResourceUsageUpdateProcessor = new SPSolutionResourceUsageUpdateProcessor(sPContentDatabase.SqlSession);
		sPSolutionResourceUsageUpdateProcessor.Execute();
	}

	protected override void OnPreCreate()
	{
		base.OnPreCreate();
		if (base.Farm.InitializationSettings.GetValueOrDefault("SchResourceUsageUpdateTimerJobs", defaultValue: true))
		{
			base.Schedule = SPSchedule.FromString("every 5 minutes between 0 and 59");
		}
	}
}
