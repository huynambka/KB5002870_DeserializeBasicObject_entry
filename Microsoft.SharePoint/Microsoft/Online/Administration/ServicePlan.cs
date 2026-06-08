using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005BF RID: 1471
	[DataContract(Name = "ServicePlan", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class ServicePlan : IExtensibleDataObject
	{
		// Token: 0x17000FB8 RID: 4024
		// (get) Token: 0x060035FF RID: 13823 RVA: 0x001F8C5D File Offset: 0x001F6E5D
		// (set) Token: 0x06003600 RID: 13824 RVA: 0x001F8C65 File Offset: 0x001F6E65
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

		// Token: 0x17000FB9 RID: 4025
		// (get) Token: 0x06003601 RID: 13825 RVA: 0x001F8C6E File Offset: 0x001F6E6E
		// (set) Token: 0x06003602 RID: 13826 RVA: 0x001F8C76 File Offset: 0x001F6E76
		[DataMember]
		public string ServiceName
		{
			get
			{
				return this.ServiceNameField;
			}
			set
			{
				this.ServiceNameField = value;
			}
		}

		// Token: 0x17000FBA RID: 4026
		// (get) Token: 0x06003603 RID: 13827 RVA: 0x001F8C7F File Offset: 0x001F6E7F
		// (set) Token: 0x06003604 RID: 13828 RVA: 0x001F8C87 File Offset: 0x001F6E87
		[DataMember]
		public Guid? ServicePlanId
		{
			get
			{
				return this.ServicePlanIdField;
			}
			set
			{
				this.ServicePlanIdField = value;
			}
		}

		// Token: 0x17000FBB RID: 4027
		// (get) Token: 0x06003605 RID: 13829 RVA: 0x001F8C90 File Offset: 0x001F6E90
		// (set) Token: 0x06003606 RID: 13830 RVA: 0x001F8C98 File Offset: 0x001F6E98
		[DataMember]
		public string ServiceType
		{
			get
			{
				return this.ServiceTypeField;
			}
			set
			{
				this.ServiceTypeField = value;
			}
		}

		// Token: 0x17000FBC RID: 4028
		// (get) Token: 0x06003607 RID: 13831 RVA: 0x001F8CA1 File Offset: 0x001F6EA1
		// (set) Token: 0x06003608 RID: 13832 RVA: 0x001F8CA9 File Offset: 0x001F6EA9
		[DataMember]
		public SkuTargetClass TargetClass
		{
			get
			{
				return this.TargetClassField;
			}
			set
			{
				this.TargetClassField = value;
			}
		}

		// Token: 0x04002505 RID: 9477
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002506 RID: 9478
		private string ServiceNameField;

		// Token: 0x04002507 RID: 9479
		private Guid? ServicePlanIdField;

		// Token: 0x04002508 RID: 9480
		private string ServiceTypeField;

		// Token: 0x04002509 RID: 9481
		private SkuTargetClass TargetClassField;
	}
}
