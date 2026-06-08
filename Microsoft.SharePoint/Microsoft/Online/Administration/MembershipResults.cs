using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005FB RID: 1531
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "MembershipResults", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class MembershipResults : IExtensibleDataObject
	{
		// Token: 0x170010A5 RID: 4261
		// (get) Token: 0x06003807 RID: 14343 RVA: 0x001F9D8A File Offset: 0x001F7F8A
		// (set) Token: 0x06003808 RID: 14344 RVA: 0x001F9D92 File Offset: 0x001F7F92
		public ExtensionDataObject ExtensionData
		{
			get
			{
				return this.extensionDataField;
			}
			set
			{
				this.extensionDataField = value;
			}
		}

		// Token: 0x170010A6 RID: 4262
		// (get) Token: 0x06003809 RID: 14345 RVA: 0x001F9D9B File Offset: 0x001F7F9B
		// (set) Token: 0x0600380A RID: 14346 RVA: 0x001F9DA3 File Offset: 0x001F7FA3
		[DataMember]
		public UserInformation Member
		{
			get
			{
				return this.MemberField;
			}
			set
			{
				this.MemberField = value;
			}
		}

		// Token: 0x170010A7 RID: 4263
		// (get) Token: 0x0600380B RID: 14347 RVA: 0x001F9DAC File Offset: 0x001F7FAC
		// (set) Token: 0x0600380C RID: 14348 RVA: 0x001F9DB4 File Offset: 0x001F7FB4
		[DataMember]
		public ObjectReference[] Memberships
		{
			get
			{
				return this.MembershipsField;
			}
			set
			{
				this.MembershipsField = value;
			}
		}

		// Token: 0x04002638 RID: 9784
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002639 RID: 9785
		private UserInformation MemberField;

		// Token: 0x0400263A RID: 9786
		private ObjectReference[] MembershipsField;
	}
}
