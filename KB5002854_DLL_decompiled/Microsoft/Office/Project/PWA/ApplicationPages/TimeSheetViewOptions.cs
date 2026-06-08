using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

internal class TimeSheetViewOptions
{
	private static HashSet<Guid> defaultViewFields = new HashSet<Guid>
	{
		ViewConstants.TimeViewTaskNameUID,
		ViewConstants.TimeViewProjectNameUID,
		ViewConstants.AssignmentActWork,
		ViewConstants.MyWorkDetailWorkUID
	};

	private static List<Guid> fieldsToAddToView = new List<Guid>
	{
		ViewConstants.TimeViewProjectNameUID,
		ViewConstants.TimeViewTaskNameUID,
		ViewConstants.TimeViewTaskHierarchyUID,
		ViewConstants.AssignmentActWork,
		ViewConstants.MyWorkDetailWorkUID
	};

	public static Guid[] FieldsToAddToView => fieldsToAddToView.ToArray();

	public static bool IsDefaultField(Guid fieldUid)
	{
		return defaultViewFields.Contains(fieldUid);
	}
}
