using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.WorkflowDesignerFieldCollection", ServerTypeId = "{f6c78e12-490c-415b-9cda-0aaad4464a00}")]
public class WorkflowDesignerFieldCollection : ClientObjectCollection<WorkflowDesignerField>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public WorkflowDesignerFieldCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public WorkflowDesignerField GetById(string objectId)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<string, WorkflowDesignerField> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetById", out var value))
		{
			dictionary = (Dictionary<string, WorkflowDesignerField>)value;
		}
		else
		{
			dictionary = new Dictionary<string, WorkflowDesignerField>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetById"] = dictionary;
		}
		WorkflowDesignerField value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(objectId, out value2))
		{
			return value2;
		}
		value2 = new WorkflowDesignerField(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetById", new object[1] { objectId }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[objectId] = value2;
		}
		return value2;
	}
}
