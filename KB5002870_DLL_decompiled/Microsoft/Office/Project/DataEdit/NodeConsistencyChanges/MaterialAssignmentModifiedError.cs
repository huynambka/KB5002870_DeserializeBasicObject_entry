using System;
using System.Globalization;

namespace Microsoft.Office.Project.DataEdit.NodeConsistencyChanges;

internal class MaterialAssignmentModifiedError : NodeConsistencyChangesErrorInfo
{
	public Guid AssignmentGuid { get; private set; }

	public MaterialAssignmentModifiedError(Guid assnUid)
		: base(NodeConsistencyChangesErrorCode.MaterialResourceAssignmentModified)
	{
		AssignmentGuid = assnUid;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Material assignment {0} was modified", new object[1] { AssignmentGuid });
	}
}
