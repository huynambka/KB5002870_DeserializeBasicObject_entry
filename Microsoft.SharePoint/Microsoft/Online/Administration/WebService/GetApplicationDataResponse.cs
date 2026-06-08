using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004DF RID: 1247
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetApplicationDataResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class GetApplicationDataResponse : Response
	{
		// Token: 0x17000E49 RID: 3657
		// (get) Token: 0x06003253 RID: 12883 RVA: 0x001F6D8E File Offset: 0x001F4F8E
		// (set) Token: 0x06003254 RID: 12884 RVA: 0x001F6D96 File Offset: 0x001F4F96
		[DataMember]
		public XmlElement ReturnValue
		{
			get
			{
				return this.ReturnValueField;
			}
			set
			{
				this.ReturnValueField = value;
			}
		}

		// Token: 0x040022B2 RID: 8882
		private XmlElement ReturnValueField;
	}
}
