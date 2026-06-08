using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x0200058D RID: 1421
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "UserSearchByStrongAuthenticationDefinition", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	internal class UserSearchByStrongAuthenticationDefinition : SearchDefinition
	{
		// Token: 0x17000ED8 RID: 3800
		// (get) Token: 0x0600341D RID: 13341 RVA: 0x001F7C6D File Offset: 0x001F5E6D
		// (set) Token: 0x0600341E RID: 13342 RVA: 0x001F7C75 File Offset: 0x001F5E75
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

		// Token: 0x17000ED9 RID: 3801
		// (get) Token: 0x0600341F RID: 13343 RVA: 0x001F7C7E File Offset: 0x001F5E7E
		// (set) Token: 0x06003420 RID: 13344 RVA: 0x001F7C86 File Offset: 0x001F5E86
		[DataMember]
		public bool RequirementUnsetOnly
		{
			get
			{
				return this.RequirementUnsetOnlyField;
			}
			set
			{
				this.RequirementUnsetOnlyField = value;
			}
		}

		// Token: 0x17000EDA RID: 3802
		// (get) Token: 0x06003421 RID: 13345 RVA: 0x001F7C8F File Offset: 0x001F5E8F
		// (set) Token: 0x06003422 RID: 13346 RVA: 0x001F7C97 File Offset: 0x001F5E97
		[DataMember]
		public StrongAuthenticationRequirement[] Requirements
		{
			get
			{
				return this.RequirementsField;
			}
			set
			{
				this.RequirementsField = value;
			}
		}

		// Token: 0x17000EDB RID: 3803
		// (get) Token: 0x06003423 RID: 13347 RVA: 0x001F7CA0 File Offset: 0x001F5EA0
		// (set) Token: 0x06003424 RID: 13348 RVA: 0x001F7CA8 File Offset: 0x001F5EA8
		[DataMember]
		public Guid? RoleObjectId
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

		// Token: 0x04002364 RID: 9060
		private string[] IncludedPropertiesField;

		// Token: 0x04002365 RID: 9061
		private bool RequirementUnsetOnlyField;

		// Token: 0x04002366 RID: 9062
		private StrongAuthenticationRequirement[] RequirementsField;

		// Token: 0x04002367 RID: 9063
		private Guid? RoleObjectIdField;
	}
}
