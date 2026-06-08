using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x0200058A RID: 1418
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ReferenceSearchDefinition", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	internal class ReferenceSearchDefinition : SearchDefinition
	{
		// Token: 0x17000ED0 RID: 3792
		// (get) Token: 0x0600340A RID: 13322 RVA: 0x001F7BCD File Offset: 0x001F5DCD
		// (set) Token: 0x0600340B RID: 13323 RVA: 0x001F7BD5 File Offset: 0x001F5DD5
		[DataMember]
		public bool BackReference
		{
			get
			{
				return this.BackReferenceField;
			}
			set
			{
				this.BackReferenceField = value;
			}
		}

		// Token: 0x17000ED1 RID: 3793
		// (get) Token: 0x0600340C RID: 13324 RVA: 0x001F7BDE File Offset: 0x001F5DDE
		// (set) Token: 0x0600340D RID: 13325 RVA: 0x001F7BE6 File Offset: 0x001F5DE6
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

		// Token: 0x17000ED2 RID: 3794
		// (get) Token: 0x0600340E RID: 13326 RVA: 0x001F7BEF File Offset: 0x001F5DEF
		// (set) Token: 0x0600340F RID: 13327 RVA: 0x001F7BF7 File Offset: 0x001F5DF7
		[DataMember]
		public Guid ObjectId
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

		// Token: 0x17000ED3 RID: 3795
		// (get) Token: 0x06003410 RID: 13328 RVA: 0x001F7C00 File Offset: 0x001F5E00
		// (set) Token: 0x06003411 RID: 13329 RVA: 0x001F7C08 File Offset: 0x001F5E08
		[DataMember]
		public string ReferenceType
		{
			get
			{
				return this.ReferenceTypeField;
			}
			set
			{
				this.ReferenceTypeField = value;
			}
		}

		// Token: 0x0400235C RID: 9052
		private bool BackReferenceField;

		// Token: 0x0400235D RID: 9053
		private string[] IncludedPropertiesField;

		// Token: 0x0400235E RID: 9054
		private Guid ObjectIdField;

		// Token: 0x0400235F RID: 9055
		private string ReferenceTypeField;
	}
}
