using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("C726A96C-AF39-4254-B774-D9C7F7276758")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPRepairSiteJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string DefaultName = "job-repair-site";

	public override string DisplayName => SPResource.GetString("TimerJobTitleRepairSite");

	public override bool EnableBackup => true;

	public SPRepairSiteJobDefinition()
	{
	}

	public SPRepairSiteJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPContentDatabase db, SPJobState jobState)
	{
		if (!db.IsReadOnly && !db.SkipOrphanCheck && !jobState.ShouldStop)
		{
			db.RepairSiteOrphans(repair: true, force: false);
		}
	}
}
