using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020011DD RID: 4573
	internal class ProjectPolicyInfo : IComparable<ProjectPolicyInfo>
	{
		// Token: 0x0600B690 RID: 46736 RVA: 0x0049510C File Offset: 0x0049330C
		internal ProjectPolicyInfo(string policyName, string policyDescription, SPContentTypeId policyId)
		{
			this.name = policyName;
			this.description = policyDescription;
			this.contentTypeId = policyId;
		}

		// Token: 0x170036F9 RID: 14073
		// (get) Token: 0x0600B691 RID: 46737 RVA: 0x00495129 File Offset: 0x00493329
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x170036FA RID: 14074
		// (get) Token: 0x0600B692 RID: 46738 RVA: 0x00495131 File Offset: 0x00493331
		public string Description
		{
			get
			{
				return this.description;
			}
		}

		// Token: 0x170036FB RID: 14075
		// (get) Token: 0x0600B693 RID: 46739 RVA: 0x00495139 File Offset: 0x00493339
		public SPContentTypeId ContentTypeId
		{
			get
			{
				return this.contentTypeId;
			}
		}

		// Token: 0x0600B694 RID: 46740 RVA: 0x00495141 File Offset: 0x00493341
		public int CompareTo(ProjectPolicyInfo other)
		{
			if (other == null)
			{
				return 1;
			}
			return string.Compare(this.Name, other.Name, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x04006B3C RID: 27452
		private string name;

		// Token: 0x04006B3D RID: 27453
		private string description;

		// Token: 0x04006B3E RID: 27454
		private SPContentTypeId contentTypeId;
	}
}
