using System;
using System.ServiceProcess;

namespace Microsoft.Office.Project.Server.Services;

internal abstract class ServiceInfoBase : IServiceInfo
{
	private string _serviceName;

	private string _displayName;

	private string _execPath;

	public string ServiceName => _serviceName;

	public string DisplayName => _displayName;

	public string ExecPath => _execPath;

	public ServiceInfoBase(string serviceName, string displayName, string execPath)
	{
		_serviceName = serviceName;
		_displayName = displayName;
		_execPath = execPath;
	}

	public abstract ServiceBase[] GetEvalServicesToRun(string serviceName, Guid sspGuid);

	public abstract ServiceBase[] GetUberServicesToRun(string serviceName, string execPath);

	public abstract IExecService GetExecServiceToRun(string serviceName, Guid sspGuid, string namedEvent, int parentProcessId);
}
