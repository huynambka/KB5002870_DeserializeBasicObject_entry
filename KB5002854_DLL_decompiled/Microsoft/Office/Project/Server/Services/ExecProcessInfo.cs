using System;

namespace Microsoft.Office.Project.Server.Services;

internal class ExecProcessInfo
{
	public string ExecPath { get; private set; }

	public Guid SAGuid { get; private set; }

	public string ServiceAppName { get; private set; }

	public string ServiceName { get; private set; }

	public int WaitHandleIndex { get; private set; }

	public ExecProcessInfo(IExecProcess execProcess)
	{
		ExecPath = execProcess.ExecPath;
		SAGuid = execProcess.SAGuid;
		ServiceAppName = execProcess.ServiceAppName;
		ServiceName = execProcess.ServiceName;
		WaitHandleIndex = execProcess.WaitHandleIndex;
	}
}
