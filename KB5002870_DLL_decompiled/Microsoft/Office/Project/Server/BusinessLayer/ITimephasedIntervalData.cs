using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal interface ITimephasedIntervalData
{
	DateTime Date { get; }

	double Value { get; }
}
