using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.PlanAssignmentIntervalCollection", ServerTypeId = "{e7218c7f-92de-4ac6-ac89-9e89bb9b78d7}")]
public class PlanAssignmentIntervalCollection : ClientObjectCollection<PlanAssignmentInterval>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public PlanAssignmentIntervalCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public PlanAssignmentInterval GetById(string id)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<string, PlanAssignmentInterval> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetById", out var value))
		{
			dictionary = (Dictionary<string, PlanAssignmentInterval>)value;
		}
		else
		{
			dictionary = new Dictionary<string, PlanAssignmentInterval>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetById"] = dictionary;
		}
		PlanAssignmentInterval value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(id, out value2))
		{
			return value2;
		}
		value2 = new PlanAssignmentInterval(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetById", new object[1] { id }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[id] = value2;
		}
		return value2;
	}

	[Remote]
	public PlanAssignmentInterval GetByStart(DateTime start)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new PlanAssignmentInterval(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByStart", new object[1] { start }));
	}
}
