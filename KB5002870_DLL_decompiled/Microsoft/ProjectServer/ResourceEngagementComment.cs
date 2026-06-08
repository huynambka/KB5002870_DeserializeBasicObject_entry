using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "7f70c43f-a1ec-4e6e-aa7b-b64f1de941a2", ObjectIdentityPropertyName = "ObjectId", ObjectUrlPathPropertyName = "UrlPath", FactoryType = typeof(ResourceEngagementCommentObjectFactory), SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')/Engagements('{engagementid}')/Comments('{commentId}')")]
public class ResourceEngagementComment : EngagementComment
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')/Engagements('{engagementid}')/Comments('{commentId}')";
}
