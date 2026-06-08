using System;
using System.ServiceProcess;

namespace Microsoft.Office.Project.Server.Services;

internal interface IServiceInfo
{
	string ServiceName { get; }

	string DisplayName { get; }

	string ExecPath { get; }

	ServiceBase[] GetEvalServicesToRun(string serviceName, Guid sspGuid);

	ServiceBase[] GetUberServicesToRun(string serviceName, string execPath);

	IExecService GetExecServiceToRun(string serviceName, Guid sspGuid, string namedEvent, int parentProcessId);
}
