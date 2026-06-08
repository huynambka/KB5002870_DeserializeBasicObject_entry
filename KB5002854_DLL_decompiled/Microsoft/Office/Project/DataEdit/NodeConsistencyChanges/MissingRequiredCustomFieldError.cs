using System;
using System.Globalization;
using Microsoft.Office.Project.Constants;

namespace Microsoft.Office.Project.DataEdit.NodeConsistencyChanges;

internal class MissingRequiredCustomFieldError : NodeConsistencyChangesErrorInfo
{
	public int EntityType { get; private set; }

	public Guid EntityUid { get; private set; }

	public Guid CustomFieldUid { get; private set; }

	public MissingRequiredCustomFieldError(int entityType, Guid entityUid, Guid cfUid)
		: base(NodeConsistencyChangesErrorCode.MissingRequiredCustomField)
	{
		EntityType = entityType;
		EntityUid = entityUid;
		CustomFieldUid = cfUid;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0} {1} does not contain required custom field {1}\n", new object[3]
		{
			WinConst.GetEntityType(EntityType),
			EntityUid,
			CustomFieldUid
		});
	}
}
