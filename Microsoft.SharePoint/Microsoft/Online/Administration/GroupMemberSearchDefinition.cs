using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000589 RID: 1417
	[DataContract(Name = "GroupMemberSearchDefinition", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GroupMemberSearchDefinition : SearchDefinition
	{
		// Token: 0x17000ECD RID: 3789
		// (get) Token: 0x06003403 RID: 13315 RVA: 0x001F7B92 File Offset: 0x001F5D92
		// (set) Token: 0x06003404 RID: 13316 RVA: 0x001F7B9A File Offset: 0x001F5D9A
		[DataMember]
		public Guid GroupObjectId
		{
			get
			{
				return this.GroupObjectIdField;
			}
			set
			{
				this.GroupObjectIdField = value;
			}
		}

		// Token: 0x17000ECE RID: 3790
		// (get) Token: 0x06003405 RID: 13317 RVA: 0x001F7BA3 File Offset: 0x001F5DA3
		// (set) Token: 0x06003406 RID: 13318 RVA: 0x001F7BAB File Offset: 0x001F5DAB
		[DataMember]
		public string[] IncludedProperties
		{
			get
			{
				return this.IncludedPropertiesField;
			}
			set
			{
				this.IncludedPropertiesField = value;
			}
		}

		// Token: 0x17000ECF RID: 3791
		// (get) Token: 0x06003407 RID: 13319 RVA: 0x001F7BB4 File Offset: 0x001F5DB4
		// (set) Token: 0x06003408 RID: 13320 RVA: 0x001F7BBC File Offset: 0x001F5DBC
		[DataMember]
		public string[] MemberObjectTypes
		{
			get
			{
				return this.MemberObjectTypesField;
			}
			set
			{
				this.MemberObjectTypesField = value;
			}
		}

		// Token: 0x04002359 RID: 9049
		private Guid GroupObjectIdField;

		// Token: 0x0400235A RID: 9050
		private string[] IncludedPropertiesField;

		// Token: 0x0400235B RID: 9051
		private string[] MemberObjectTypesField;
	}
}
