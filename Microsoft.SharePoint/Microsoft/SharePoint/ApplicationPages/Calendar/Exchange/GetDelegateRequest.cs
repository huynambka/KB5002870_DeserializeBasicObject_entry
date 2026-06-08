using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F4B RID: 3915
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[DebuggerStepThrough]
	[MessageContract(IsWrapped = false)]
	internal class GetDelegateRequest
	{
		// Token: 0x06009F38 RID: 40760 RVA: 0x0040D379 File Offset: 0x0040B579
		public GetDelegateRequest()
		{
		}

		// Token: 0x06009F39 RID: 40761 RVA: 0x0040D381 File Offset: 0x0040B581
		public GetDelegateRequest(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, GetDelegateType GetDelegate)
		{
			this.ExchangeImpersonation = ExchangeImpersonation;
			this.SerializedSecurityContext = SerializedSecurityContext;
			this.MailboxCulture = MailboxCulture;
			this.RequestServerVersion = RequestServerVersion;
			this.GetDelegate = GetDelegate;
		}

		// Token: 0x04005B90 RID: 23440
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ExchangeImpersonationType ExchangeImpersonation;

		// Token: 0x04005B91 RID: 23441
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public SerializedSecurityContextType SerializedSecurityContext;

		// Token: 0x04005B92 RID: 23442
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		[XmlElement(DataType = "language")]
		public string MailboxCulture;

		// Token: 0x04005B93 RID: 23443
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public RequestServerVersion RequestServerVersion;

		// Token: 0x04005B94 RID: 23444
		[MessageBodyMember(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public GetDelegateType GetDelegate;
	}
}
