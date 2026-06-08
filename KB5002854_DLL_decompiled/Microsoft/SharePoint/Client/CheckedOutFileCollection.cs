using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.CheckedOutFileCollection", ServerTypeId = "{41f73d00-1c59-49a6-a3ed-dd0982f80d24}")]
public class CheckedOutFileCollection : ClientObjectCollection<CheckedOutFile>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public CheckedOutFileCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public CheckedOutFile GetByPath(ResourcePath path)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && path == null)
		{
			throw ClientUtility.CreateArgumentNullException("path");
		}
		return new CheckedOutFile(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByPath", new object[1] { path }));
	}
}
