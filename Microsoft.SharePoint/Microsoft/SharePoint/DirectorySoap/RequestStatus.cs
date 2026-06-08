using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.DirectorySoap
{
	// Token: 0x0200133E RID: 4926
	[XmlType(Namespace = "http://microsoft.com/webservices/SharePoint/SharepointEmailWS/")]
	[GeneratedCode("wsdl", "2.0.50727.42")]
	[Serializable]
	public enum RequestStatus
	{
		// Token: 0x04007412 RID: 29714
		Success,
		// Token: 0x04007413 RID: 29715
		PendingApproval,
		// Token: 0x04007414 RID: 29716
		ApprovalDenied,
		// Token: 0x04007415 RID: 29717
		DuplicateAlias,
		// Token: 0x04007416 RID: 29718
		InvalidArgument,
		// Token: 0x04007417 RID: 29719
		ServiceNotConfigured,
		// Token: 0x04007418 RID: 29720
		AccessDenied,
		// Token: 0x04007419 RID: 29721
		ServerUnavailable,
		// Token: 0x0400741A RID: 29722
		ObjectNotFound,
		// Token: 0x0400741B RID: 29723
		InvalidMember,
		// Token: 0x0400741C RID: 29724
		InternalError
	}
}
