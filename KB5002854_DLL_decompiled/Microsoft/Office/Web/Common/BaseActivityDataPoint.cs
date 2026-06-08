using System;
using Microsoft.Office.ServiceInfrastructure.Runtime.SystemHealth;

namespace Microsoft.Office.Web.Common;

public abstract class BaseActivityDataPoint : IBaseActivityDataPoint, IDisposable
{
	protected LogCategory LogCategory { get; set; }

	public ActivityResult Result { get; set; }

	public DateTime StartTime { get; set; }

	public DateTime EndTime { get; set; }

	public string Diagnostics { get; set; }

	public SystemHealthDataSource DataSourceKind { get; set; }

	public string LoggedActivityName { get; set; }

	public abstract void Dispose();
}
