using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000455 RID: 1109
	[DebuggerStepThrough]
	[DataContract(Name = "SetApplicationDataRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class SetApplicationDataRequest : Request
	{
		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x0600306D RID: 12397 RVA: 0x001F5DB0 File Offset: 0x001F3FB0
		// (set) Token: 0x0600306E RID: 12398 RVA: 0x001F5DB8 File Offset: 0x001F3FB8
		[DataMember]
		public string ApplicationKey
		{
			get
			{
				return this.ApplicationKeyField;
			}
			set
			{
				this.ApplicationKeyField = value;
			}
		}

		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x0600306F RID: 12399 RVA: 0x001F5DC1 File Offset: 0x001F3FC1
		// (set) Token: 0x06003070 RID: 12400 RVA: 0x001F5DC9 File Offset: 0x001F3FC9
		[DataMember]
		public XmlElement ApplicationValue
		{
			get
			{
				return this.ApplicationValueField;
			}
			set
			{
				this.ApplicationValueField = value;
			}
		}

		// Token: 0x04002204 RID: 8708
		private string ApplicationKeyField;

		// Token: 0x04002205 RID: 8709
		private XmlElement ApplicationValueField;
	}
}
