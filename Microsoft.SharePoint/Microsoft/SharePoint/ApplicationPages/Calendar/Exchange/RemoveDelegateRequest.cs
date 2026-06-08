using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F4F RID: 3919
	[MessageContract(IsWrapped = false)]
	[DebuggerStepThrough]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	internal class RemoveDelegateRequest
	{
		// Token: 0x06009F40 RID: 40768 RVA: 0x0040D41F File Offset: 0x0040B61F
		public RemoveDelegateRequest()
		{
		}

		// Token: 0x06009F41 RID: 40769 RVA: 0x0040D427 File Offset: 0x0040B627
		public RemoveDelegateRequest(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, RemoveDelegateType RemoveDelegate)
		{
			this.ExchangeImpersonation = ExchangeImpersonation;
			this.SerializedSecurityContext = SerializedSecurityContext;
			this.MailboxCulture = MailboxCulture;
			this.RequestServerVersion = RequestServerVersion;
			this.RemoveDelegate = RemoveDelegate;
		}

		// Token: 0x04005B9E RID: 23454
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ExchangeImpersonationType ExchangeImpersonation;

		// Token: 0x04005B9F RID: 23455
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public SerializedSecurityContextType SerializedSecurityContext;

		// Token: 0x04005BA0 RID: 23456
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		[XmlElement(DataType = "language")]
		public string MailboxCulture;

		// Token: 0x04005BA1 RID: 23457
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public RequestServerVersion RequestServerVersion;

		// Token: 0x04005BA2 RID: 23458
		[MessageBodyMember(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public RemoveDelegateType RemoveDelegate;
	}
}
