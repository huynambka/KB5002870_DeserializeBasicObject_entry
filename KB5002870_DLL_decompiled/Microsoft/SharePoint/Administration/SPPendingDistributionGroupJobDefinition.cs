using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("4C3DA80C-D425-4463-A3EE-6039A9D91A7A")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPPendingDistributionGroupJobDefinition : SPJobDefinition
{
	public override string Description => SPResource.GetString("SPPendingDistributionGroupJobDescription");

	public override string DisplayName => SPResource.GetString("PendingDLsTimerJobTitle");

	public SPPendingDistributionGroupJobDefinition()
	{
	}

	public SPPendingDistributionGroupJobDefinition(string name, SPService service)
		: base(name, service, null, SPJobLockType.Job)
	{
	}

	public override void Execute(Guid targetInstanceId)
	{
		SPEmailMap sPEmailMap = new SPEmailMap();
		sPEmailMap.CleanUpListsMarkedForDeletion();
		sPEmailMap.CheckStatusOfPendingDistributionGroupRequests();
	}
}
