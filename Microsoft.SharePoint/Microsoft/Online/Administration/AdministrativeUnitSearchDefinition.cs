using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x0200058E RID: 1422
	[DataContract(Name = "AdministrativeUnitSearchDefinition", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class AdministrativeUnitSearchDefinition : SearchDefinition
	{
		// Token: 0x17000EDC RID: 3804
		// (get) Token: 0x06003426 RID: 13350 RVA: 0x001F7CB9 File Offset: 0x001F5EB9
		// (set) Token: 0x06003427 RID: 13351 RVA: 0x001F7CC1 File Offset: 0x001F5EC1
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

		// Token: 0x17000EDD RID: 3805
		// (get) Token: 0x06003428 RID: 13352 RVA: 0x001F7CCA File Offset: 0x001F5ECA
		// (set) Token: 0x06003429 RID: 13353 RVA: 0x001F7CD2 File Offset: 0x001F5ED2
		[DataMember]
		public Guid? UserObjectId
		{
			get
			{
				return this.UserObjectIdField;
			}
			set
			{
				this.UserObjectIdField = value;
			}
		}

		// Token: 0x17000EDE RID: 3806
		// (get) Token: 0x0600342A RID: 13354 RVA: 0x001F7CDB File Offset: 0x001F5EDB
		// (set) Token: 0x0600342B RID: 13355 RVA: 0x001F7CE3 File Offset: 0x001F5EE3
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

		// Token: 0x04002368 RID: 9064
		private string[] IncludedPropertiesField;

		// Token: 0x04002369 RID: 9065
		private Guid? UserObjectIdField;

		// Token: 0x0400236A RID: 9066
		private string UserPrincipalNameField;
	}
}
