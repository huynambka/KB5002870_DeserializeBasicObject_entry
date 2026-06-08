using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.EntityTypes", ServerTypeId = "{a5a44400-50a4-45cc-8d70-186019f739c1}")]
public class EntityTypes : ClientObject
{
	[Remote]
	public EntityType AssignmentEntity
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			EntityType entityType;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("AssignmentEntity", out var value))
			{
				entityType = (EntityType)value;
			}
			else
			{
				entityType = new EntityType(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "AssignmentEntity"));
				((ClientObject)this).ObjectData.ClientObjectProperties["AssignmentEntity"] = entityType;
			}
			return entityType;
		}
	}

	[Remote]
	public EntityType ProjectEntity
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			EntityType entityType;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("ProjectEntity", out var value))
			{
				entityType = (EntityType)value;
			}
			else
			{
				entityType = new EntityType(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "ProjectEntity"));
				((ClientObject)this).ObjectData.ClientObjectProperties["ProjectEntity"] = entityType;
			}
			return entityType;
		}
	}

	[Remote]
	public EntityType ResourceEntity
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			EntityType entityType;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("ResourceEntity", out var value))
			{
				entityType = (EntityType)value;
			}
			else
			{
				entityType = new EntityType(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "ResourceEntity"));
				((ClientObject)this).ObjectData.ClientObjectProperties["ResourceEntity"] = entityType;
			}
			return entityType;
		}
	}

	[Remote]
	public EntityType TaskEntity
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			EntityType entityType;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("TaskEntity", out var value))
			{
				entityType = (EntityType)value;
			}
			else
			{
				entityType = new EntityType(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "TaskEntity"));
				((ClientObject)this).ObjectData.ClientObjectProperties["TaskEntity"] = entityType;
			}
			return entityType;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public EntityTypes(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = ((ClientObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "AssignmentEntity":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("AssignmentEntity", (object)AssignmentEntity, reader);
			((ClientObject)AssignmentEntity).FromJson(reader);
			break;
		case "ProjectEntity":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("ProjectEntity", (object)ProjectEntity, reader);
			((ClientObject)ProjectEntity).FromJson(reader);
			break;
		case "ResourceEntity":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("ResourceEntity", (object)ResourceEntity, reader);
			((ClientObject)ResourceEntity).FromJson(reader);
			break;
		case "TaskEntity":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("TaskEntity", (object)TaskEntity, reader);
			((ClientObject)TaskEntity).FromJson(reader);
			break;
		}
		return flag;
	}
}
