using System;

namespace Microsoft.Office.Project.Server.Library;

public class Activity
{
	public const int MAX_TASK_NUMBER_ALLOWED_TO_DISPLAY = 101;

	public const int PageModeEdit = 1;

	public static readonly Guid DEFAULT_WORKFLOW_FEATURE_UID = new Guid("6ABBC685-51BD-4999-946B-B2946FB80981");

	public static readonly Guid DEFAULT_WORKFLOW_UID = new Guid("EE314D94-4ED7-4a9c-870E-9DB60B379DB2");

	public static readonly Guid WORKFLOW_APPROVAL_TASKS_FEATURE_UID = new Guid("AD739F9E-1525-4DEC-A25E-10821CA70C95");

	public static readonly Guid PWAWORKFLOW_FEATURE_UID = new Guid("269DDB29-6CAD-4f0a-96A2-436029DB51DD");

	public static readonly Guid PWABICENTER_FEATURE_UID = new Guid("92B56C54-31DE-421D-AC0D-569FF7109D88");
}
