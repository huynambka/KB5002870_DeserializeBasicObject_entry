using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000830 RID: 2096
	[DataContract]
	public class SPReplica
	{
		// Token: 0x0600563D RID: 22077 RVA: 0x0029BF61 File Offset: 0x0029A161
		public SPReplica(string name, SPAvailabilityGroup parent)
		{
			this.m_name = name;
			this.Group = parent;
		}

		// Token: 0x1700180A RID: 6154
		// (get) Token: 0x0600563E RID: 22078 RVA: 0x0029BF77 File Offset: 0x0029A177
		public string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x1700180B RID: 6155
		// (get) Token: 0x0600563F RID: 22079 RVA: 0x0029BF7F File Offset: 0x0029A17F
		public bool Synchronous
		{
			get
			{
				return this.Group.ReplicaIsSynchronous(this.Name);
			}
		}

		// Token: 0x0400349D RID: 13469
		private SPAvailabilityGroup Group;

		// Token: 0x0400349E RID: 13470
		private string m_name;
	}
}
