using System;

namespace Microsoft.Office.Project.Server.Library;

[CLSCompliant(true)]
public enum ProjectSummaryDataValidationLevel
{
	None = 0,
	ValidateRequiredProjectCustomFields = 1,
	ValidateRequiredProjectDriverRatings = 2,
	ValidateAllRequiredProjectSummaryData = 255
}
