using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("D9777EF0-4E18-44CD-8BB6-FAA11536044A")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPSolutionResourceUsageLogJobDefinition : SPJobDefinition
{
	internal const string DefaultName = "job-solution-resource-usage-log";

	public override string DisplayName => SPResource.GetString("TimerJobTitleSolutionResourceUsageLog");

	public override string Description => SPResource.GetString("SPSolutionResourceUsageLogJobDescription");

	public override bool EnableBackup => true;

	public SPSolutionResourceUsageLogJobDefinition()
	{
	}

	public SPSolutionResourceUsageLogJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication, null, SPJobLockType.ContentDatabase)
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
		SPWebApplication sPWebApplication = base.Parent as SPWebApplication;
		SPContentDatabase sPContentDatabase = sPWebApplication.ContentDatabases[targetInstanceId];
		SPSolutionResourceUsageLogProcessor sPSolutionResourceUsageLogProcessor = new SPSolutionResourceUsageLogProcessor(sPContentDatabase.SqlSession);
		sPSolutionResourceUsageLogProcessor.Execute();
	}

	protected override void OnPreCreate()
	{
		base.OnPreCreate();
		if (base.Farm.InitializationSettings.GetValueOrDefault("SchResourceUsageLogTimerJobs", defaultValue: true))
		{
			base.Schedule = SPSchedule.FromString("every 3 minutes between 0 and 59");
		}
	}
}
