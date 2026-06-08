using System;
using System.Globalization;

namespace Microsoft.Office.Project.DataEdit.NodeConsistencyChanges;

internal class CostAssignmentModifiedError : NodeConsistencyChangesErrorInfo
{
	public Guid AssignmentGuid { get; private set; }

	public CostAssignmentModifiedError(Guid assnUid)
		: base(NodeConsistencyChangesErrorCode.CostResourceAssignmentModified)
	{
		AssignmentGuid = assnUid;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Cost assignment {0} was modified", new object[1] { AssignmentGuid });
	}
}
