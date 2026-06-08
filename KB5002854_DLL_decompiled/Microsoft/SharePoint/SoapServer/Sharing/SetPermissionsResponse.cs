using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "SetPermissionsOperationResponse", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public class SetPermissionsResponse
{
	[DataMember(IsRequired = false)]
	public List<RecipientErrorInfo> FailedRecipients { get; internal set; }
}
