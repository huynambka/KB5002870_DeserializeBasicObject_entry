using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("9CACAA86-536C-4453-BA0A-1D6E13AF96F4")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPSolutionDailyResourceUsageJobDefinition : SPJobDefinition
{
	internal const string DefaultName = "job-solution-daily-resource-usage";

	public override string DisplayName => SPResource.GetString("TimerJobTitleSolutionDailyResourceUsage");

	public override string Description => SPResource.GetString("SPSolutionDailyResourceUsageJobDescription");

	public override bool EnableBackup => true;

	public SPSolutionDailyResourceUsageJobDefinition()
	{
	}

	public SPSolutionDailyResourceUsageJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication, null, SPJobLockType.ContentDatabase)
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
		SPWebApplication sPWebApplication = base.Parent as SPWebApplication;
		SPContentDatabase sPContentDatabase = sPWebApplication.ContentDatabases[targetInstanceId];
		SPSolutionDailyResourceUsageProcessor sPSolutionDailyResourceUsageProcessor = new SPSolutionDailyResourceUsageProcessor(sPContentDatabase.SqlSession);
		sPSolutionDailyResourceUsageProcessor.Execute();
	}
}
