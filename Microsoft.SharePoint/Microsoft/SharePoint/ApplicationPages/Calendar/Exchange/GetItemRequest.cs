using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F37 RID: 3895
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[DebuggerStepThrough]
	[MessageContract(IsWrapped = false)]
	internal class GetItemRequest
	{
		// Token: 0x06009F10 RID: 40720 RVA: 0x0040D03B File Offset: 0x0040B23B
		public GetItemRequest()
		{
		}

		// Token: 0x06009F11 RID: 40721 RVA: 0x0040D043 File Offset: 0x0040B243
		public GetItemRequest(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, GetItemType GetItem)
		{
			this.ExchangeImpersonation = ExchangeImpersonation;
			this.SerializedSecurityContext = SerializedSecurityContext;
			this.MailboxCulture = MailboxCulture;
			this.RequestServerVersion = RequestServerVersion;
			this.GetItem = GetItem;
		}

		// Token: 0x04005B4A RID: 23370
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ExchangeImpersonationType ExchangeImpersonation;

		// Token: 0x04005B4B RID: 23371
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public SerializedSecurityContextType SerializedSecurityContext;

		// Token: 0x04005B4C RID: 23372
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		[XmlElement(DataType = "language")]
		public string MailboxCulture;

		// Token: 0x04005B4D RID: 23373
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public RequestServerVersion RequestServerVersion;

		// Token: 0x04005B4E RID: 23374
		[MessageBodyMember(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public GetItemType GetItem;
	}
}
