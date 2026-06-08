using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.ProjectEngagementTimephasedCollection", ServerTypeId = "{23e5a777-c215-45d1-8c27-6e376f9c1edb}")]
public class ProjectEngagementTimephasedCollection : ClientObjectCollection<ProjectEngagementTimephasedPeriod>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public ProjectEngagementTimephasedCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public ProjectEngagementTimephasedPeriod GetByStart(DateTime date)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new ProjectEngagementTimephasedPeriod(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByStart", new object[1] { date }));
	}
}
