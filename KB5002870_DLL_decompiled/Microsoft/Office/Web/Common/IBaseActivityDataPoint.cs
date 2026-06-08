using System;
using Microsoft.Office.ServiceInfrastructure.Runtime.SystemHealth;

namespace Microsoft.Office.Web.Common;

public interface IBaseActivityDataPoint : IDisposable
{
	ActivityResult Result { get; set; }

	DateTime StartTime { get; set; }

	DateTime EndTime { get; set; }

	string Diagnostics { get; set; }

	SystemHealthDataSource DataSourceKind { get; set; }

	string LoggedActivityName { get; set; }
}
