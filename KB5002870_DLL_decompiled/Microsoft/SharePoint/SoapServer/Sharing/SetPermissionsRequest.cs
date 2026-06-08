using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "SetPermissionsOperationRequest", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public class SetPermissionsRequest
{
	[DataMember(IsRequired = true)]
	public SharingOperationBaseRequest BaseRequest { get; set; }

	[DataMember(IsRequired = true)]
	public Document Document { get; set; }

	[DataMember(IsRequired = true)]
	public List<RecipientRoleInfo> Recipients { get; internal set; }

	[DataMember(IsRequired = true)]
	public bool SendFeedNotification { get; set; }

	[DataMember(IsRequired = true)]
	public bool SendServerManagedNotification { get; set; }

	[DataMember(IsRequired = true)]
	public bool SendTokenizedLinkInNotifications { get; set; }

	[DataMember(IsRequired = false)]
	public string CustomMessageText { get; set; }

	[DataMember(IsRequired = true)]
	public PermissionMode PermissionMode { get; set; }

	public SetPermissionsRequest()
	{
		Recipients = null;
		SendFeedNotification = false;
		SendServerManagedNotification = false;
		SendTokenizedLinkInNotifications = false;
	}
}
