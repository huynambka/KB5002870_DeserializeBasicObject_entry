using System;
using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.RequestPipe;

public interface IEnvironment
{
	TimeSpan RequestTimeout { get; }

	string BackendAppServiceConfigName { get; }

	string BackendAppServiceHostAddress { get; }

	string AppServerHostExe { get; }

	string AppServerHostPath { get; }

	string AppChannelServiceHostAddress { get; }

	Dictionary<string, IWorkerDescription> WorkerDescriptions { get; }

	event EventHandler Updated;

	WorkerType GetWorkerType(string workerName);

	IWorkerDescription GetWorkerDescription(WorkerType workerType);
}
