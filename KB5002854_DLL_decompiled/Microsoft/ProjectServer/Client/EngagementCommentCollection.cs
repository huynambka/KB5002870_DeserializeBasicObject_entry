using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.EngagementCommentCollection", ServerTypeId = "{d5043671-9047-43eb-a833-9d6b5407268b}")]
public class EngagementCommentCollection : ClientObjectCollection<EngagementComment>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public EngagementCommentCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public EngagementComment Add(string comment)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new EngagementComment(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Add", new object[1] { comment }));
	}
}
