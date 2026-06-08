using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A92 RID: 2706
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("4C3DA80C-D425-4463-A3EE-6039A9D91A7A")]
	internal class SPPendingDistributionGroupJobDefinition : SPJobDefinition
	{
		// Token: 0x06007350 RID: 29520 RVA: 0x003528E0 File Offset: 0x00350AE0
		public SPPendingDistributionGroupJobDefinition()
		{
		}

		// Token: 0x06007351 RID: 29521 RVA: 0x003528E8 File Offset: 0x00350AE8
		public SPPendingDistributionGroupJobDefinition(string name, SPService service)
			: base(name, service, null, SPJobLockType.Job)
		{
		}

		// Token: 0x1700215A RID: 8538
		// (get) Token: 0x06007352 RID: 29522 RVA: 0x003528F4 File Offset: 0x00350AF4
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPPendingDistributionGroupJobDescription", new object[0]);
			}
		}

		// Token: 0x1700215B RID: 8539
		// (get) Token: 0x06007353 RID: 29523 RVA: 0x00352906 File Offset: 0x00350B06
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("PendingDLsTimerJobTitle", new object[0]);
			}
		}

		// Token: 0x06007354 RID: 29524 RVA: 0x00352918 File Offset: 0x00350B18
		public override void Execute(Guid targetInstanceId)
		{
			SPEmailMap spemailMap = new SPEmailMap();
			spemailMap.CleanUpListsMarkedForDeletion();
			spemailMap.CheckStatusOfPendingDistributionGroupRequests();
		}
	}
}
