using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F3B RID: 3899
	[DebuggerStepThrough]
	[MessageContract(IsWrapped = false)]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	internal class DeleteItemRequest
	{
		// Token: 0x06009F18 RID: 40728 RVA: 0x0040D0E1 File Offset: 0x0040B2E1
		public DeleteItemRequest()
		{
		}

		// Token: 0x06009F19 RID: 40729 RVA: 0x0040D0E9 File Offset: 0x0040B2E9
		public DeleteItemRequest(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, DeleteItemType DeleteItem)
		{
			this.ExchangeImpersonation = ExchangeImpersonation;
			this.SerializedSecurityContext = SerializedSecurityContext;
			this.MailboxCulture = MailboxCulture;
			this.RequestServerVersion = RequestServerVersion;
			this.DeleteItem = DeleteItem;
		}

		// Token: 0x04005B58 RID: 23384
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ExchangeImpersonationType ExchangeImpersonation;

		// Token: 0x04005B59 RID: 23385
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public SerializedSecurityContextType SerializedSecurityContext;

		// Token: 0x04005B5A RID: 23386
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		[XmlElement(DataType = "language")]
		public string MailboxCulture;

		// Token: 0x04005B5B RID: 23387
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public RequestServerVersion RequestServerVersion;

		// Token: 0x04005B5C RID: 23388
		[MessageBodyMember(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public DeleteItemType DeleteItem;
	}
}
