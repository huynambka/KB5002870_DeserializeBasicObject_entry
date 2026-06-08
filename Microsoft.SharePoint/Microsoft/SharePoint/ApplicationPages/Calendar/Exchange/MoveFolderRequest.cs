using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F27 RID: 3879
	[DebuggerStepThrough]
	[GeneratedCode("System.ServiceModel", "3.0.0.0")]
	[MessageContract(IsWrapped = false)]
	internal class MoveFolderRequest
	{
		// Token: 0x06009EF0 RID: 40688 RVA: 0x0040CDA3 File Offset: 0x0040AFA3
		public MoveFolderRequest()
		{
		}

		// Token: 0x06009EF1 RID: 40689 RVA: 0x0040CDAB File Offset: 0x0040AFAB
		public MoveFolderRequest(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, MoveFolderType MoveFolder)
		{
			this.ExchangeImpersonation = ExchangeImpersonation;
			this.SerializedSecurityContext = SerializedSecurityContext;
			this.MailboxCulture = MailboxCulture;
			this.RequestServerVersion = RequestServerVersion;
			this.MoveFolder = MoveFolder;
		}

		// Token: 0x04005B12 RID: 23314
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public ExchangeImpersonationType ExchangeImpersonation;

		// Token: 0x04005B13 RID: 23315
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public SerializedSecurityContextType SerializedSecurityContext;

		// Token: 0x04005B14 RID: 23316
		[XmlElement(DataType = "language")]
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public string MailboxCulture;

		// Token: 0x04005B15 RID: 23317
		[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
		public RequestServerVersion RequestServerVersion;

		// Token: 0x04005B16 RID: 23318
		[MessageBodyMember(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
		public MoveFolderType MoveFolder;
	}
}
