using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.WorkflowDesigner", ServerTypeId = "{0a351619-cd71-45a7-a308-5b899d34e8ce}")]
public class WorkflowDesigner : ClientObject
{
	[Remote]
	public WorkflowDesignerFieldCollection Fields
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			WorkflowDesignerFieldCollection workflowDesignerFieldCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Fields", out var value))
			{
				workflowDesignerFieldCollection = (WorkflowDesignerFieldCollection)value;
			}
			else
			{
				workflowDesignerFieldCollection = new WorkflowDesignerFieldCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Fields"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Fields"] = workflowDesignerFieldCollection;
			}
			return workflowDesignerFieldCollection;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public WorkflowDesigner(ClientRuntimeContext context, ObjectPath objectPath)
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
		string text;
		if ((text = peekedName) != null && text == "Fields")
		{
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Fields", (object)Fields, reader);
			((ClientObject)Fields).FromJson(reader);
		}
		return flag;
	}
}
