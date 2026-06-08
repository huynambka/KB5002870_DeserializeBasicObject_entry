using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200042E RID: 1070
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetWellKnownGroupMembershipForUserByUpnRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class GetWellKnownGroupMembershipForUserByUpnRequest : Request
	{
		// Token: 0x17000D5C RID: 3420
		// (get) Token: 0x06002FC8 RID: 12232 RVA: 0x001F5849 File Offset: 0x001F3A49
		// (set) Token: 0x06002FC9 RID: 12233 RVA: 0x001F5851 File Offset: 0x001F3A51
		[DataMember]
		public string UserPrincipalName
		{
			get
			{
				return this.UserPrincipalNameField;
			}
			set
			{
				this.UserPrincipalNameField = value;
			}
		}

		// Token: 0x17000D5D RID: 3421
		// (get) Token: 0x06002FCA RID: 12234 RVA: 0x001F585A File Offset: 0x001F3A5A
		// (set) Token: 0x06002FCB RID: 12235 RVA: 0x001F5862 File Offset: 0x001F3A62
		[DataMember]
		public string[] WellKnownGroups
		{
			get
			{
				return this.WellKnownGroupsField;
			}
			set
			{
				this.WellKnownGroupsField = value;
			}
		}

		// Token: 0x040021C5 RID: 8645
		private string UserPrincipalNameField;

		// Token: 0x040021C6 RID: 8646
		private string[] WellKnownGroupsField;
	}
}
