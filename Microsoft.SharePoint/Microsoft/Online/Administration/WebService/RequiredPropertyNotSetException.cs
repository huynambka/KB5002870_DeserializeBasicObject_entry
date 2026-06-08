using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000565 RID: 1381
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "RequiredPropertyNotSetException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class RequiredPropertyNotSetException : MsolAdministrationException
	{
		// Token: 0x17000E9C RID: 3740
		// (get) Token: 0x0600337F RID: 13183 RVA: 0x001F7741 File Offset: 0x001F5941
		// (set) Token: 0x06003380 RID: 13184 RVA: 0x001F7749 File Offset: 0x001F5949
		[DataMember]
		public string ParentObjectType
		{
			get
			{
				return this.ParentObjectTypeField;
			}
			set
			{
				this.ParentObjectTypeField = value;
			}
		}

		// Token: 0x17000E9D RID: 3741
		// (get) Token: 0x06003381 RID: 13185 RVA: 0x001F7752 File Offset: 0x001F5952
		// (set) Token: 0x06003382 RID: 13186 RVA: 0x001F775A File Offset: 0x001F595A
		[DataMember]
		public string PropertyName
		{
			get
			{
				return this.PropertyNameField;
			}
			set
			{
				this.PropertyNameField = value;
			}
		}

		// Token: 0x04002305 RID: 8965
		private string ParentObjectTypeField;

		// Token: 0x04002306 RID: 8966
		private string PropertyNameField;
	}
}
