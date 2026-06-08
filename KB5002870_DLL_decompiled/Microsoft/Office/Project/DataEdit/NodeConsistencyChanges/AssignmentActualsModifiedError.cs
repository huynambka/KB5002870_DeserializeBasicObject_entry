using System;
using System.Globalization;

namespace Microsoft.Office.Project.DataEdit.NodeConsistencyChanges;

internal class AssignmentActualsModifiedError : NodeConsistencyChangesErrorInfo
{
	public Guid AssignmentGuid { get; private set; }

	public AssignmentActualsModifiedError(Guid assnUid)
		: base(NodeConsistencyChangesErrorCode.AssignmentActualsModified)
	{
		AssignmentGuid = assnUid;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Actuals for assignment {0} were modified", new object[1] { AssignmentGuid });
	}
}
