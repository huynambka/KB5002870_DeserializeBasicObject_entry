using System;
using System.Globalization;
using System.ServiceProcess;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Services;

internal class ServiceProgram
{
	private enum Opcode
	{
		RunEvalService,
		RunUberService,
		RunExecutable,
		Install,
		Uninstall
	}

	private IServiceInfo _serviceInfo;

	public ServiceProgram(IServiceInfo serviceInfo)
	{
		_serviceInfo = serviceInfo;
	}

	public void Run(string[] args)
	{
		Opcode opcode = Opcode.RunUberService;
		opcode = Opcode.RunUberService;
		string serviceName = _serviceInfo.ServiceName;
		string text = string.Empty;
		Guid sspGuid = Guid.Empty;
		int parentProcessId = 0;
		int num = 0;
		if (args.Length > 0)
		{
			while (num < args.Length)
			{
				if (args[num] == "-ssp")
				{
					sspGuid = new Guid(args[num + 1]);
					num += 2;
				}
				else if (args[num] == "-exec")
				{
					opcode = Opcode.RunExecutable;
					num++;
				}
				else if (args[num] == "-ewh")
				{
					text = args[num + 1];
					num += 2;
				}
				else if (args[num] == "-ppid")
				{
					parentProcessId = int.Parse(args[num + 1]);
					num += 2;
				}
				else
				{
					num++;
				}
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = sspGuid.ToString(string.Empty, CultureInfo.InvariantCulture);
		}
		switch (opcode)
		{
		case Opcode.RunUberService:
			try
			{
				ServiceBase.Run(_serviceInfo.GetUberServicesToRun(serviceName, _serviceInfo.ExecPath));
				ULS.SendTraceTag(4039135u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "Successfully started Uber Service Run. Service Name: '{0}', Exec Path: '{1}'", serviceName, _serviceInfo.ExecPath);
				break;
			}
			catch (Exception ex2)
			{
				GeneralExceptionHandler.SendTraceTag(4039136u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Monitorable, ex2, "Exception while running Uber Service. Service Name: '{0}', Exec Path: '{1}', Exception: '{2}'", serviceName, _serviceInfo.ExecPath, ex2.Message);
				ULSEvent.eventPsServiceRunUberServiceException.Send(serviceName, _serviceInfo.ExecPath, ex2.Message);
				throw;
			}
		case Opcode.RunExecutable:
		{
			IExecService execService = null;
			try
			{
				execService = _serviceInfo.GetExecServiceToRun(serviceName, sspGuid, text, parentProcessId);
				ULS.SendTraceTag(4039137u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "Successfully got the Exec Service to Run. Service Name: '{0}', Exec Path: '{1}'", serviceName, _serviceInfo.ExecPath);
				execService.Start();
				execService.Stop();
				break;
			}
			catch (Exception ex)
			{
				GeneralExceptionHandler.SendTraceTag(4039138u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Monitorable, ex, "Exception while running Exec Service. Service Name: '{0}', Exec Path: '{1}', Exception: '{2}'", serviceName, _serviceInfo.ExecPath, ex.Message);
				ULSEvent.eventPsServiceGetExecServiceException.Send(serviceName, _serviceInfo.ExecPath, ex.Message);
				throw;
			}
			finally
			{
				IDisposable disposable = execService as IDisposable;
				PSUtility.SafeDispose(ref disposable);
			}
		}
		}
	}
}
