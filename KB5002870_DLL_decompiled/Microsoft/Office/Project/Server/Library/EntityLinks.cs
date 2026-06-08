using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Project.Server.Library;

public class EntityLinks
{
	[ClientCallableType(ServerTypeId = "66588479-9d66-4536-9065-575dba426f33", ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful))]
	public enum EntityLinkType
	{
		Conversation,
		Document,
		ExternalLink,
		Group,
		Plan
	}
}
