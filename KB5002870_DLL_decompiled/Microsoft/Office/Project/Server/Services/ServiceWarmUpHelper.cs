using System;
using System.Threading;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Utility;

namespace Microsoft.Office.Project.Server.Services;

internal class ServiceWarmUpHelper
{
	private Thread _warmUpThread;

	private IPsiServiceApplication _psi;

	private Action _optionalWarmUpAction;

	private bool _warmUpAccessingList;

	private bool _terminated;

	public ServiceWarmUpHelper(IPsiServiceApplication psi)
	{
		_psi = psi;
	}

	public void WarmUpService(Action optionalWarmUpAction = null, bool warmUpAccessingList = false)
	{
		_warmUpAccessingList = warmUpAccessingList;
		_optionalWarmUpAction = optionalWarmUpAction;
		_warmUpThread = new Thread(WarmUpServiceProc);
		_warmUpThread.IsBackground = true;
		_warmUpThread.Start();
	}

	private void WarmUpServiceProc()
	{
		try
		{
			ULS.CorrelationStart();
			ULS.SendTraceTag(7725584u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ServiceWarmupHelper: starting warm up thread.");
			WarmUpUtil.WarmUpAll(_psi, _warmUpAccessingList);
			if (_optionalWarmUpAction != null)
			{
				_optionalWarmUpAction();
			}
		}
		catch (Exception ex)
		{
			if (!(ex is ThreadAbortException))
			{
				ULS.SendTraceTag(7725585u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "ServiceWarmupHelper: unexpected exception from service warm up : {0}.", ex);
			}
		}
		finally
		{
			ULS.SendTraceTag(7725586u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ServiceWarmupHelper: warm up thread finished.");
			ULS.CorrelationEnd();
		}
	}

	public void ForceShutdown()
	{
		if (!_terminated)
		{
			_terminated = true;
			ULS.SendTraceTag(7725587u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ServiceWarmupHelper: waiting for warm up thread to finish.");
			if (_warmUpThread != null)
			{
				_warmUpThread.Abort();
				_warmUpThread.Join();
			}
			ULS.SendTraceTag(7725588u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ServiceWarmupHelper: warm up thread finished.");
		}
	}
}
