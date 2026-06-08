using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("22566F45-F0C6-452e-892C-BB9B186C8AA6")]
internal class SPRecycleBinCleanupJobDefinition : SPNativeDatabaseJobDefinition
{
	internal const string DefaultName = "job-recycle-bin-cleanup";

	public override string DisplayName => SPResource.GetString("TimerJobTitleRecycleBin");

	internal override SPJobTypeNative JobType => SPJobTypeNative.RecycleBinCleanup;

	public override bool EnableBackup => true;

	public SPRecycleBinCleanupJobDefinition()
	{
	}

	public SPRecycleBinCleanupJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}
}
