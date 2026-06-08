using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Xml.Linq;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005BA RID: 1466
	[DataContract(Name = "ServiceInformation", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ServiceInformation : IExtensibleDataObject
	{
		// Token: 0x17000FA6 RID: 4006
		// (get) Token: 0x060035D7 RID: 13783 RVA: 0x001F8B0B File Offset: 0x001F6D0B
		// (set) Token: 0x060035D8 RID: 13784 RVA: 0x001F8B13 File Offset: 0x001F6D13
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

		// Token: 0x17000FA7 RID: 4007
		// (get) Token: 0x060035D9 RID: 13785 RVA: 0x001F8B1C File Offset: 0x001F6D1C
		// (set) Token: 0x060035DA RID: 13786 RVA: 0x001F8B24 File Offset: 0x001F6D24
		[DataMember]
		public ArrayOfXElement ServiceElements
		{
			get
			{
				return this.ServiceElementsField;
			}
			set
			{
				this.ServiceElementsField = value;
			}
		}

		// Token: 0x17000FA8 RID: 4008
		// (get) Token: 0x060035DB RID: 13787 RVA: 0x001F8B2D File Offset: 0x001F6D2D
		// (set) Token: 0x060035DC RID: 13788 RVA: 0x001F8B35 File Offset: 0x001F6D35
		[DataMember]
		public string ServiceInstance
		{
			get
			{
				return this.ServiceInstanceField;
			}
			set
			{
				this.ServiceInstanceField = value;
			}
		}

		// Token: 0x040024EE RID: 9454
		private ExtensionDataObject extensionDataField;

		// Token: 0x040024EF RID: 9455
		private ArrayOfXElement ServiceElementsField;

		// Token: 0x040024F0 RID: 9456
		private string ServiceInstanceField;
	}
}
