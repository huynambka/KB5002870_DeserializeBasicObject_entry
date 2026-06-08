using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

[Flags]
public enum WorkflowType
{
	None = 0,
	Assign = 1,
	Submit = 2
}
