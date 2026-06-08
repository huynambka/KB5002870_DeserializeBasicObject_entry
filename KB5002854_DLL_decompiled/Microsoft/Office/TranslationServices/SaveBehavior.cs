using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.TranslationServices;

[ClientCallableType(ServerTypeId = "5C8BD3FC-DBDD-465C-B7D9-875513E3BE67", ValueObject = true)]
[DataContract(Namespace = "http://schemas.microsoft.com/office/server/translation/2010/11/service")]
public enum SaveBehavior
{
	[EnumMember]
	AppendIfPossible,
	[EnumMember]
	AlwaysOverwrite,
	[EnumMember]
	AppendOnly,
	[EnumMember]
	NeverOverwrite
}
