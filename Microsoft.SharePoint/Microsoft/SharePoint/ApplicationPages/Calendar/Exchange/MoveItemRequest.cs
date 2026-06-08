using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F41 RID: 3905
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[MessageContract(IsWrapped = false)]
	[DebuggerStepThrough]
	internal class MoveItemRequest
	{
		// Token: 0x06009F24 RID: 40740 RVA: 0x0040D1DA File Offset: 0x0040B3DA
		public MoveItemRequest()
		{
		}

		// Token: 0x06009F25 RID: 40741 RVA: 0x0040D1E2 File Offset: 0x0040B3E2
		public MoveItemRequest(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, MoveItemType MoveItem)
		{
			this.ExchangeImpersonation = ExchangeImpersonation;
			this.SerializedSecurityContext = SerializedSecurityContext;
			this.MailboxCulture = MailboxCulture;
			this.RequestServerVersion = RequestServerVersion;
			this.MoveItem = MoveItem;
		}

		// Token: 0x04005B6D RID: 23405
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ExchangeImpersonationType ExchangeImpersonation;

		// Token: 0x04005B6E RID: 23406
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public SerializedSecurityContextType SerializedSecurityContext;

		// Token: 0x04005B6F RID: 23407
		[XmlElement(DataType = "language")]
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public string MailboxCulture;

		// Token: 0x04005B70 RID: 23408
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public RequestServerVersion RequestServerVersion;

		// Token: 0x04005B71 RID: 23409
		[MessageBodyMember(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public MoveItemType MoveItem;
	}
}
