using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x0200058B RID: 1419
	[DataContract(Name = "RoleMemberSearchDefinition", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[KnownType(typeof(RoleScopedMemberSearchDefinition))]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class RoleMemberSearchDefinition : SearchDefinition
	{
		// Token: 0x17000ED4 RID: 3796
		// (get) Token: 0x06003413 RID: 13331 RVA: 0x001F7C19 File Offset: 0x001F5E19
		// (set) Token: 0x06003414 RID: 13332 RVA: 0x001F7C21 File Offset: 0x001F5E21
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

		// Token: 0x17000ED5 RID: 3797
		// (get) Token: 0x06003415 RID: 13333 RVA: 0x001F7C2A File Offset: 0x001F5E2A
		// (set) Token: 0x06003416 RID: 13334 RVA: 0x001F7C32 File Offset: 0x001F5E32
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

		// Token: 0x17000ED6 RID: 3798
		// (get) Token: 0x06003417 RID: 13335 RVA: 0x001F7C3B File Offset: 0x001F5E3B
		// (set) Token: 0x06003418 RID: 13336 RVA: 0x001F7C43 File Offset: 0x001F5E43
		[DataMember]
		public Guid RoleObjectId
		{
			get
			{
				return this.RoleObjectIdField;
			}
			set
			{
				this.RoleObjectIdField = value;
			}
		}

		// Token: 0x04002360 RID: 9056
		private string[] IncludedPropertiesField;

		// Token: 0x04002361 RID: 9057
		private string[] MemberObjectTypesField;

		// Token: 0x04002362 RID: 9058
		private Guid RoleObjectIdField;
	}
}
