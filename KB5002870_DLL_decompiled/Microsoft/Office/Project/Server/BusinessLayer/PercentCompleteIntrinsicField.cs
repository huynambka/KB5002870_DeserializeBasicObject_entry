using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class PercentCompleteIntrinsicField : IntrinsicFieldAccess
{
	public override string PropertyName => ProjectPropertyIntrinsicField.PercentComplete;

	protected override Type GetFieldType(ProjectDataSet ds)
	{
		return typeof(int);
	}

	protected override object GetFieldValue(ProjectDataSet ds)
	{
		foreach (ProjectDataSet.TaskRow item in ds.Task)
		{
			if (item.TASK_UID == item.TASK_PARENT_UID)
			{
				if (!item.IsTASK_PCT_COMPNull())
				{
					return item.TASK_PCT_COMP;
				}
				break;
			}
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Missing intrinsic field: propertyName = {0}", new object[1] { PropertyName }), "ds");
	}

	protected override void SetFieldValue(ProjectDataSet ds, object value)
	{
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Read-only intrinsic field: propertyName = {0}", new object[1] { PropertyName }), "ds");
	}
}
