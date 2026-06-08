using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F2B RID: 3883
	[MessageContract(IsWrapped = false)]
	[DebuggerStepThrough]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	internal class SubscribeRequest
	{
		// Token: 0x06009EF8 RID: 40696 RVA: 0x0040CE49 File Offset: 0x0040B049
		public SubscribeRequest()
		{
		}

		// Token: 0x06009EF9 RID: 40697 RVA: 0x0040CE51 File Offset: 0x0040B051
		public SubscribeRequest(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, SubscribeType Subscribe)
		{
			this.ExchangeImpersonation = ExchangeImpersonation;
			this.SerializedSecurityContext = SerializedSecurityContext;
			this.MailboxCulture = MailboxCulture;
			this.RequestServerVersion = RequestServerVersion;
			this.Subscribe = Subscribe;
		}

		// Token: 0x04005B20 RID: 23328
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ExchangeImpersonationType ExchangeImpersonation;

		// Token: 0x04005B21 RID: 23329
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public SerializedSecurityContextType SerializedSecurityContext;

		// Token: 0x04005B22 RID: 23330
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		[XmlElement(DataType = "language")]
		public string MailboxCulture;

		// Token: 0x04005B23 RID: 23331
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public RequestServerVersion RequestServerVersion;

		// Token: 0x04005B24 RID: 23332
		[MessageBodyMember(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public SubscribeType Subscribe;
	}
}
