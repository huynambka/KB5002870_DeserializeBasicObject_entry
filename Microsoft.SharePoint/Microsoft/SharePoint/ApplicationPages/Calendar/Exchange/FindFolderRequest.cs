using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F19 RID: 3865
	[MessageContract(IsWrapped = false)]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[DebuggerStepThrough]
	internal class FindFolderRequest
	{
		// Token: 0x06009ED4 RID: 40660 RVA: 0x0040CB75 File Offset: 0x0040AD75
		public FindFolderRequest()
		{
		}

		// Token: 0x06009ED5 RID: 40661 RVA: 0x0040CB7D File Offset: 0x0040AD7D
		public FindFolderRequest(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, FindFolderType FindFolder)
		{
			this.ExchangeImpersonation = ExchangeImpersonation;
			this.SerializedSecurityContext = SerializedSecurityContext;
			this.MailboxCulture = MailboxCulture;
			this.RequestServerVersion = RequestServerVersion;
			this.FindFolder = FindFolder;
		}

		// Token: 0x04005AE4 RID: 23268
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ExchangeImpersonationType ExchangeImpersonation;

		// Token: 0x04005AE5 RID: 23269
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public SerializedSecurityContextType SerializedSecurityContext;

		// Token: 0x04005AE6 RID: 23270
		[XmlElement(DataType = "language")]
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public string MailboxCulture;

		// Token: 0x04005AE7 RID: 23271
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public RequestServerVersion RequestServerVersion;

		// Token: 0x04005AE8 RID: 23272
		[MessageBodyMember(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public FindFolderType FindFolder;
	}
}
