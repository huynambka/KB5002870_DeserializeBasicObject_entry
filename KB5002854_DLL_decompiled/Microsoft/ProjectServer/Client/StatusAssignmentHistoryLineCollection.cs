using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.StatusAssignmentHistoryLineCollection", ServerTypeId = "{6c4422d2-ad31-4d25-9f13-b3643e655ef0}")]
public class StatusAssignmentHistoryLineCollection : ClientObjectCollection<StatusAssignmentHistoryLine>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public StatusAssignmentHistoryLineCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public StatusAssignmentHistoryLine GetById(string objectId)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<string, StatusAssignmentHistoryLine> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetById", out var value))
		{
			dictionary = (Dictionary<string, StatusAssignmentHistoryLine>)value;
		}
		else
		{
			dictionary = new Dictionary<string, StatusAssignmentHistoryLine>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetById"] = dictionary;
		}
		StatusAssignmentHistoryLine value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(objectId, out value2))
		{
			return value2;
		}
		value2 = new StatusAssignmentHistoryLine(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetById", new object[1] { objectId }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[objectId] = value2;
		}
		return value2;
	}
}
