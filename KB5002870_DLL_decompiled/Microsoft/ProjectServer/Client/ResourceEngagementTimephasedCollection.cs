using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.ResourceEngagementTimephasedCollection", ServerTypeId = "{5d5a8bc5-b672-4a01-8b0e-042a41e3763e}")]
public class ResourceEngagementTimephasedCollection : ClientObjectCollection<ResourceEngagementTimephasedPeriod>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public ResourceEngagementTimephasedCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public ResourceEngagementTimephasedPeriod GetByStart(DateTime date)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new ResourceEngagementTimephasedPeriod(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByStart", new object[1] { date }));
	}
}
