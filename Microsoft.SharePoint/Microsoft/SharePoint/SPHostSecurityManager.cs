using System;
using System.Security;
using System.Security.Policy;

namespace Microsoft.SharePoint
{
	// Token: 0x020014B3 RID: 5299
	internal class SPHostSecurityManager : HostSecurityManager
	{
		// Token: 0x170041AB RID: 16811
		// (get) Token: 0x0600D6C8 RID: 54984 RVA: 0x0054E3B1 File Offset: 0x0054C5B1
		public override HostSecurityManagerOptions Flags
		{
			get
			{
				return HostSecurityManagerOptions.HostAppDomainEvidence;
			}
		}

		// Token: 0x0600D6C9 RID: 54985 RVA: 0x0054E3B4 File Offset: 0x0054C5B4
		public override Evidence ProvideAppDomainEvidence(Evidence inputEvidence)
		{
			if (inputEvidence == null)
			{
				inputEvidence = new Evidence();
			}
			if (inputEvidence.GetHostEvidence<Zone>() == null)
			{
				Zone zone = new Zone(SecurityZone.MyComputer);
				inputEvidence.AddHostEvidence<Zone>(zone);
			}
			return inputEvidence;
		}
	}
}
