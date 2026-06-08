using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.SPMigrationJobStatusCollection", ServerTypeId = "{b584e7ea-7fc7-4dd7-aaa6-45a098e356a6}")]
public sealed class SPMigrationJobStatusCollection : ClientObjectCollection<SPMigrationJobStatus>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPMigrationJobStatusCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}
}
