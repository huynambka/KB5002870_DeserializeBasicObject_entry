using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(Name = "SharePagePreviewByEmailFieldsData", IsBeta = true, ValueObject = true, ServerTypeId = "848BCECF-DD16-4694-86A5-AC9ABB70628D")]
[DataContract]
internal class SharePagePreviewByEmailFieldsData
{
	[ClientCallableProperty(Name = "recipientEmails")]
	[DataMember]
	public string[] RecipientEmails { get; set; }

	[ClientCallableProperty(Name = "message")]
	[DataMember]
	public string Message { get; set; }
}
