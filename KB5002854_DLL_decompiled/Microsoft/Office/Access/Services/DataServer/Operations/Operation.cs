using System;

namespace Microsoft.Office.Access.Services.DataServer.Operations;

internal abstract class Operation : MandatoryDisposeObject
{
	internal delegate void OperationCompleteHandler();

	internal static readonly OperationBehaviorAttribute EmptyOperationBehavior = new OperationBehaviorAttribute();

	internal static readonly OperationBehaviorAttribute EmptyOperationOutOfBandBehavior = new OperationBehaviorAttribute(OperationBehaviorType.OutOfBand);

	internal static readonly OperationBehaviorAttribute EmptyOperationConcurrentBehavior = new OperationBehaviorAttribute(OperationBehaviorType.ConcurrentRequest);

	private Exception m_exception;

	private SessionSite m_sessionSite;

	internal virtual OperationBehaviorAttribute OperationBehavior => EmptyOperationBehavior;

	internal Exception Exception
	{
		get
		{
			return m_exception;
		}
		set
		{
			m_exception = value;
		}
	}

	internal bool HasError => Exception != null;

	internal virtual SessionSite SessionSite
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

	internal virtual bool NeedsSessionPreparation => false;

	internal virtual bool CanBeDepartedFrom => false;

	internal event OperationCompleteHandler OperationComplete;

	internal Operation()
	{
	}

	public override string ToString()
	{
		return base.ToString();
	}

	internal void RunOperationAsync()
	{
		if (ShouldExecute())
		{
			PreExecution();
			StartExecution();
		}
		else
		{
			Finish();
		}
	}

	internal virtual bool ShouldExecute()
	{
		return true;
	}

	internal virtual void VerifyArguments()
	{
	}

	internal virtual void OnRemoveFromPendingPrematurely()
	{
	}

	protected abstract void StartExecution();

	protected virtual void PreExecution()
	{
	}

	protected virtual void PostExecution()
	{
	}

	protected virtual void Finish()
	{
		FinishCallback(null);
	}

	protected virtual void ProcessException(Exception e)
	{
	}

	protected void FinishCallback(ReloadAsyncArgs args)
	{
		PostExecution();
		if (args != null && args.Exception != null)
		{
			ProcessException(args.Exception);
		}
		if (this.OperationComplete != null)
		{
			this.OperationComplete();
		}
	}
}
