using System.Collections.Generic;
using System.Windows;
using Microsoft.AnalysisServices.BackEnd.Telemetry;

namespace Microsoft.AnalysisServices.BackEnd;

public interface IAddinInterface
{
	IPowerPivotFacade Facade { get; }

	void NotifyModelChange(IEnumerable<ImpactEntry> entries);

	void SetConnectionUsedByPowerView(string connectionName, bool used);

	void SetConnectionAutodelete(string connectionName, bool autoDelete);

	string GetModelConnectionString();

	bool IsSubscribedUser();

	bool IsDogfoodUser();

	ITelemetryScope CreateTelemertyScope(string scopeName);

	bool IsHostAllowedByEDP(string dataSource);

	bool IsPasteAllowedByEDP();

	bool SetClipboard(DataObject obj);

	bool InvokeMethod(string methodName, object[] parameters, out object returnValue);
}
