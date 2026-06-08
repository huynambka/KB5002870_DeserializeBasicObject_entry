using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("4011FE03-0881-4211-8709-4BABC8A50EA2")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPSiteCacheClearJobDefinition : SPJobDefinition
{
	internal const string DefaultName = "job-sitelookup-clear";

	public override string DisplayName => SPResource.GetString("TimerJobTitleSiteLookupClear");

	public override string Description => SPResource.GetString("SPSiteCacheClearJobDefinitionJobDescription");

	public SPSiteCacheClearJobDefinition()
	{
	}

	public SPSiteCacheClearJobDefinition(SPWebApplication webapp)
		: base("job-sitelookup-clear", webapp, null, SPJobLockType.None)
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
		SPSiteCache.ClearAllLookupCaches();
	}
}
