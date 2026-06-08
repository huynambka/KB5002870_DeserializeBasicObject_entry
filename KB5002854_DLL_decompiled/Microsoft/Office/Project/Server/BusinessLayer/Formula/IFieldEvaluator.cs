using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal interface IFieldEvaluator
{
	TextConverter TextConverter { get; }

	int DefaultDurationUnits { get; }

	object GetData(int entityId, Guid nodeId, int fieldId);

	BasicCalendar GetCalendar(string name);

	BasicCalendar GetBasicStandardCalendar();

	int GetProjectFirstDayOfWeek();

	IPlatformContext GetPlatformContext();
}
