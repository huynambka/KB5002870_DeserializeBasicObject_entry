using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "Document", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public class Document
{
	[DataMember(IsRequired = true)]
	public string Identifier { get; set; }

	[DataMember(IsRequired = true)]
	public DocumentIdentifierType IdentifierType { get; set; }

	public Document()
	{
		IdentifierType = DocumentIdentifierType.WebUrl;
	}

	public Document(string id)
	{
		Identifier = id;
		IdentifierType = DocumentIdentifierType.WebUrl;
	}
}
