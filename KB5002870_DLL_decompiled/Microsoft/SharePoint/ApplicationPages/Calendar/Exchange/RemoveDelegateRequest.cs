using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[MessageContract(IsWrapped = false)]
internal class RemoveDelegateRequest
{
	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public ExchangeImpersonationType ExchangeImpersonation;

	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public SerializedSecurityContextType SerializedSecurityContext;

	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[XmlElement(DataType = "language")]
	public string MailboxCulture;

	[MessageHeader(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public RequestServerVersion RequestServerVersion;

	[MessageBodyMember(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages", Order = 0)]
	public RemoveDelegateType RemoveDelegate;

	public RemoveDelegateRequest()
	{
	}

	public RemoveDelegateRequest(ExchangeImpersonationType ExchangeImpersonation, SerializedSecurityContextType SerializedSecurityContext, string MailboxCulture, RequestServerVersion RequestServerVersion, RemoveDelegateType RemoveDelegate)
	{
		this.ExchangeImpersonation = ExchangeImpersonation;
		this.SerializedSecurityContext = SerializedSecurityContext;
		this.MailboxCulture = MailboxCulture;
		this.RequestServerVersion = RequestServerVersion;
		this.RemoveDelegate = RemoveDelegate;
	}
}
