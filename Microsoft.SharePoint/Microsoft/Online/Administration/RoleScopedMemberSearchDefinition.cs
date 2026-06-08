using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x0200058C RID: 1420
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "RoleScopedMemberSearchDefinition", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	internal class RoleScopedMemberSearchDefinition : RoleMemberSearchDefinition
	{
		// Token: 0x17000ED7 RID: 3799
		// (get) Token: 0x0600341A RID: 13338 RVA: 0x001F7C54 File Offset: 0x001F5E54
		// (set) Token: 0x0600341B RID: 13339 RVA: 0x001F7C5C File Offset: 0x001F5E5C
		[DataMember]
		public Guid? AdministrativeUnitObjectId
		{
			get
			{
				return this.AdministrativeUnitObjectIdField;
			}
			set
			{
				this.AdministrativeUnitObjectIdField = value;
			}
		}

		// Token: 0x04002363 RID: 9059
		private Guid? AdministrativeUnitObjectIdField;
	}
}
