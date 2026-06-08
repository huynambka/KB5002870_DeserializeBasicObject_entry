using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005BB RID: 1467
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "StrongAuthenticationMethod", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class StrongAuthenticationMethod : IExtensibleDataObject
	{
		// Token: 0x17000FA9 RID: 4009
		// (get) Token: 0x060035DE RID: 13790 RVA: 0x001F8B46 File Offset: 0x001F6D46
		// (set) Token: 0x060035DF RID: 13791 RVA: 0x001F8B4E File Offset: 0x001F6D4E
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

		// Token: 0x17000FAA RID: 4010
		// (get) Token: 0x060035E0 RID: 13792 RVA: 0x001F8B57 File Offset: 0x001F6D57
		// (set) Token: 0x060035E1 RID: 13793 RVA: 0x001F8B5F File Offset: 0x001F6D5F
		[DataMember]
		public bool IsDefault
		{
			get
			{
				return this.IsDefaultField;
			}
			set
			{
				this.IsDefaultField = value;
			}
		}

		// Token: 0x17000FAB RID: 4011
		// (get) Token: 0x060035E2 RID: 13794 RVA: 0x001F8B68 File Offset: 0x001F6D68
		// (set) Token: 0x060035E3 RID: 13795 RVA: 0x001F8B70 File Offset: 0x001F6D70
		[DataMember]
		public string MethodType
		{
			get
			{
				return this.MethodTypeField;
			}
			set
			{
				this.MethodTypeField = value;
			}
		}

		// Token: 0x040024F1 RID: 9457
		private ExtensionDataObject extensionDataField;

		// Token: 0x040024F2 RID: 9458
		private bool IsDefaultField;

		// Token: 0x040024F3 RID: 9459
		private string MethodTypeField;
	}
}
