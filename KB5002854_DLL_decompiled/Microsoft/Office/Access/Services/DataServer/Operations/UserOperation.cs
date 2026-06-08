using System;
using System.Globalization;
using Microsoft.Office.Access.Services.WebService;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer.Operations;

internal abstract class UserOperation : Operation
{
	private OperationBehaviorAttribute m_operationBehavior = Operation.EmptyOperationBehavior;

	private CommandParameter m_commandParameter;

	private ExcelServiceBase m_serviceBase;

	private bool m_requiresInMemorySession;

	private string m_requestId;

	private SessionSite m_sessionSite;

	private bool m_hasBeenDepartedFrom;

	internal virtual string RequestId => m_requestId;

	internal override OperationBehaviorAttribute OperationBehavior => m_operationBehavior;

	internal CommandParameter CommandParameter
	{
		get
		{
			return m_commandParameter;
		}
		set
		{
			m_commandParameter = value;
		}
	}

	internal override SessionSite SessionSite
	{
		get
		{
			return m_sessionSite;
		}
		set
		{
			m_sessionSite = value;
		}
	}

	internal Request Request => ExcelServiceBase.Request;

	internal ExcelServiceBase ExcelServiceBase
	{
		get
		{
			return m_serviceBase;
		}
		set
		{
			m_serviceBase = value;
			if (m_serviceBase != null)
			{
				m_requiresInMemorySession = m_serviceBase.WebMethodBehavior.RequiresInMemorySession;
			}
		}
	}

	internal override bool NeedsSessionPreparation => m_requiresInMemorySession;

	internal virtual bool NeedWorkbookUntrimmed => true;

	internal override bool CanBeDepartedFrom => true;

	protected internal bool HasBeenDepartedFrom
	{
		get
		{
			return m_hasBeenDepartedFrom;
		}
		protected set
		{
			m_hasBeenDepartedFrom = value;
		}
	}

	internal UserOperation()
	{
	}

	public override string ToString()
	{
		WebMethodType? webMethodType = null;
		if (ExcelServiceBase != null)
		{
			webMethodType = ExcelServiceBase.WebMethodType;
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}, WebMethod: {1}", new object[2]
		{
			base.ToString(),
			webMethodType
		});
	}

	internal void SetOperationBehavior(OperationBehaviorAttribute operationBehavior)
	{
		m_operationBehavior = operationBehavior;
	}

	internal virtual void OnSessionReady()
	{
	}

	internal virtual void OnUserPrincipalReady()
	{
	}

	internal void SetRequestId()
	{
		m_requestId = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
		m_hasBeenDepartedFrom = true;
	}

	protected override void PreExecution()
	{
		base.PreExecution();
	}

	protected override void PostExecution()
	{
		base.PostExecution();
	}

	protected override void Finish()
	{
		if (base.Exception != null)
		{
			ReloadAsyncArgs reloadAsyncArgs = new ReloadAsyncArgs();
			try
			{
				reloadAsyncArgs.Exception = base.Exception;
				reloadAsyncArgs.SetCallback(base.FinishCallback);
				reloadAsyncArgs.OneTimeCallback(reloadAsyncArgs);
				return;
			}
			finally
			{
				reloadAsyncArgs.Dispose();
			}
		}
		WebMethodBehaviorAttribute webMethodBehavior = ExcelServiceBase.WebMethodBehavior;
		_ = m_requiresInMemorySession;
		ExcelServiceBase.PrepareCommandResultAsync(base.FinishCallback, webMethodBehavior);
	}

	protected override void ProcessException(Exception e)
	{
		if (e != null)
		{
			base.Exception = e;
		}
	}

	protected override void Dispose(bool disposing)
	{
		ULS.SendTraceTag(79307u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "UserOperation.Dispose: Disposing {0}.", this);
		base.Dispose(disposing);
	}
}
