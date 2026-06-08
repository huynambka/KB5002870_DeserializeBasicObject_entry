using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "fd2a8cfe-6dff-4e20-bf37-680657c98446", ObjectIdentityPropertyName = "ObjectId", ObjectUrlPathPropertyName = "UrlPath", FactoryType = typeof(ProjectEngagementCommentObjectFactory), SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Engagements('{engagementid}')/Comments('{commentId}')")]
public class ProjectEngagementComment : EngagementComment
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Engagements('{engagementid}')/Comments('{commentId}')";
}
