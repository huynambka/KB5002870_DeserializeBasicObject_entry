using System;

namespace Microsoft.Office.Web.Common;

public interface IPerfMeasurementScoper : IDisposable
{
	IPerfMeasurement PerfMeasurement { get; }
}
