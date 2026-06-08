using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "SetLinkAction", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public enum SetLinkAction
{
	[EnumMember]
	None,
	[EnumMember]
	Generate,
	[EnumMember]
	Clear
}
