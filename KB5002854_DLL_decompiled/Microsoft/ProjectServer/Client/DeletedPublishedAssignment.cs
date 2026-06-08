using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.DeletedPublishedAssignment", ServerTypeId = "{3ff47ea9-4e65-426a-87a9-10918521ffee}")]
public class DeletedPublishedAssignment : ClientObject
{
	[Remote]
	public DateTime DeletedDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DeletedDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["DeletedDate"];
		}
	}

	[Remote]
	public Guid Id
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Id");
			return (Guid)((ClientObject)this).ObjectData.Properties["Id"];
		}
	}

	[Remote]
	public Guid ProjectId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ProjectId");
			return (Guid)((ClientObject)this).ObjectData.Properties["ProjectId"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public DeletedPublishedAssignment(ClientRuntimeContext context, ObjectPath objectPath)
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
		case "DeletedDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DeletedDate"] = reader.ReadDateTime();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "ProjectId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ProjectId"] = reader.ReadGuid();
			break;
		}
		return flag;
	}
}
