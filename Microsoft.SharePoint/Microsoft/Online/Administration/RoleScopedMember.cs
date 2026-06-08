using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005B1 RID: 1457
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "RoleScopedMember", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class RoleScopedMember : IExtensibleDataObject
	{
		// Token: 0x17000F50 RID: 3920
		// (get) Token: 0x06003523 RID: 13603 RVA: 0x001F8515 File Offset: 0x001F6715
		// (set) Token: 0x06003524 RID: 13604 RVA: 0x001F851D File Offset: 0x001F671D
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

		// Token: 0x17000F51 RID: 3921
		// (get) Token: 0x06003525 RID: 13605 RVA: 0x001F8526 File Offset: 0x001F6726
		// (set) Token: 0x06003526 RID: 13606 RVA: 0x001F852E File Offset: 0x001F672E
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

		// Token: 0x17000F52 RID: 3922
		// (get) Token: 0x06003527 RID: 13607 RVA: 0x001F8537 File Offset: 0x001F6737
		// (set) Token: 0x06003528 RID: 13608 RVA: 0x001F853F File Offset: 0x001F673F
		[DataMember]
		public string DisplayName
		{
			get
			{
				return this.DisplayNameField;
			}
			set
			{
				this.DisplayNameField = value;
			}
		}

		// Token: 0x17000F53 RID: 3923
		// (get) Token: 0x06003529 RID: 13609 RVA: 0x001F8548 File Offset: 0x001F6748
		// (set) Token: 0x0600352A RID: 13610 RVA: 0x001F8550 File Offset: 0x001F6750
		[DataMember]
		public Guid? ObjectId
		{
			get
			{
				return this.ObjectIdField;
			}
			set
			{
				this.ObjectIdField = value;
			}
		}

		// Token: 0x17000F54 RID: 3924
		// (get) Token: 0x0600352B RID: 13611 RVA: 0x001F8559 File Offset: 0x001F6759
		// (set) Token: 0x0600352C RID: 13612 RVA: 0x001F8561 File Offset: 0x001F6761
		[DataMember]
		public RoleMemberType RoleMemberType
		{
			get
			{
				return this.RoleMemberTypeField;
			}
			set
			{
				this.RoleMemberTypeField = value;
			}
		}

		// Token: 0x17000F55 RID: 3925
		// (get) Token: 0x0600352D RID: 13613 RVA: 0x001F856A File Offset: 0x001F676A
		// (set) Token: 0x0600352E RID: 13614 RVA: 0x001F8572 File Offset: 0x001F6772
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

		// Token: 0x04002493 RID: 9363
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002494 RID: 9364
		private Guid? AdministrativeUnitObjectIdField;

		// Token: 0x04002495 RID: 9365
		private string DisplayNameField;

		// Token: 0x04002496 RID: 9366
		private Guid? ObjectIdField;

		// Token: 0x04002497 RID: 9367
		private RoleMemberType RoleMemberTypeField;

		// Token: 0x04002498 RID: 9368
		private string UserPrincipalNameField;
	}
}
