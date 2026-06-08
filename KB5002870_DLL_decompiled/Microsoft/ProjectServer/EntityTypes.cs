using System;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "A5A44400-50A4-45CC-8D70-186019F739C1")]
public class EntityTypes
{
	internal const string UrlSegment = "EntityTypes";

	internal const string UrlPath = "ProjectServer/EntityTypes";

	private static Lazy<EntityTypes> _instance = new Lazy<EntityTypes>(() => new EntityTypes());

	internal static EntityTypes Instance => _instance.Value;

	[ClientCallableProperty]
	public Entity ProjectEntity => EntityCollection.Entities.ProjectEntity;

	[ClientCallableProperty]
	public Entity TaskEntity => EntityCollection.Entities.TaskEntity;

	[ClientCallableProperty]
	public Entity ResourceEntity => EntityCollection.Entities.ResourceEntity;

	[ClientCallableProperty]
	public Entity AssignmentEntity => EntityCollection.Entities.AssignmentEntity;

	private EntityTypes()
	{
	}
}
