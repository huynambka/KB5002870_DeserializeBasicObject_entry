using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer.Operations;

internal class OperationSite
{
	internal class ExecuteContainedOperationAsyncArgs : AsyncArgs
	{
		internal ExecuteContainedOperationAsyncArgs()
		{
		}

		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}
	}

	internal const int NeverDepart = 0;

	private Operation m_operation;

	private ExecuteContainedOperationAsyncArgs m_asyncArgs;

	private LinkedListNode<OperationSite> m_node;

	private OperationQueue.QueueOperationAsyncArgs m_queueOperationAsyncArgs;

	private DateTime m_creationTime;

	private ExcelServerThreadPool.ExecutionState m_executionState;

	private bool m_autoDispose;

	private TimeStamp m_timeStamp = new TimeStamp(stamp: true);

	private int m_departureTimeout;

	internal bool AutoDispose => m_autoDispose;

	internal ExcelServerThreadPool.ExecutionState ExecutionState => m_executionState;

	internal DateTime CreationTime => m_creationTime;

	internal OperationQueue.QueueOperationAsyncArgs QueueOperationAsyncArgs
	{
		get
		{
			return m_queueOperationAsyncArgs;
		}
		set
		{
			m_queueOperationAsyncArgs = value;
		}
	}

	internal Operation Operation => m_operation;

	internal LinkedListNode<OperationSite> Node
	{
		get
		{
			return m_node;
		}
		set
		{
			m_node = value;
		}
	}

	internal OperationBehaviorAttribute Behavior => m_operation.OperationBehavior;

	internal bool ShouldBeDepartedFrom
	{
		get
		{
			if (m_departureTimeout != 0)
			{
				return m_timeStamp.HasExpiredMs(m_departureTimeout);
			}
			return false;
		}
	}

	internal event AsyncHandler<ExecuteContainedOperationAsyncArgs> ExecuteContainedOperationComplete;

	internal OperationSite(Operation operation, bool autoDispose, int departureTimeout)
	{
		m_operation = operation;
		m_operation.OperationComplete += Operation_OperationComplete;
		m_creationTime = DateTime.Now;
		m_autoDispose = autoDispose;
		m_departureTimeout = departureTimeout;
		if (!m_operation.CanBeDepartedFrom && departureTimeout != 0)
		{
			throw new SessionException(AccessServerMessageId.InternalError);
		}
	}

	public override string ToString()
	{
		string result = "OperationSite[null]";
		if (Operation != null)
		{
			result = string.Format(CultureInfo.InvariantCulture, "OperationSite[{0}]", new object[1] { Operation });
		}
		return result;
	}

	internal void InheritExecutionState()
	{
		m_executionState = ExcelServerThreadPool.CreateDeferredQueuableExecutionState();
	}

	internal void ExecuteContainedOperationAsync(object userState)
	{
		m_asyncArgs = new ExecuteContainedOperationAsyncArgs();
		m_asyncArgs.UserState = userState;
		try
		{
			if (Operation.NeedsSessionPreparation)
			{
				UserOperation userOperation = (UserOperation)Operation;
				userOperation.ExcelServiceBase.SessionSite.Session.PrepareAsync(userOperation, PrepareComplete, null);
			}
			else
			{
				PrepareAndRunOperation();
			}
		}
		catch (Exception)
		{
			m_asyncArgs.Dispose();
			m_asyncArgs = null;
			throw;
		}
	}

	private void FinalizeExecuteContainedOperation()
	{
		try
		{
			if (this.ExecuteContainedOperationComplete != null)
			{
				this.ExecuteContainedOperationComplete(m_asyncArgs);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(79267u, UlsInformation.CalculationServer, ULSTraceLevel.Unexpected, "OperationSite.FinalizeExecuteContainedOperation: There was an exception when calling the callback. Error was: {0}", ex);
			throw;
		}
		finally
		{
			m_asyncArgs.Dispose();
			m_asyncArgs = null;
			if (AutoDispose)
			{
				Operation.Dispose();
			}
		}
	}

	private void PrepareComplete(Session.PrepareAsyncArgs args)
	{
		bool flag = false;
		try
		{
			if (args.HasError)
			{
				m_asyncArgs.Exception = args.Exception;
				flag = true;
			}
			else
			{
				PrepareAndRunOperation();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(79296u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "OperationSite.PrepareComplete: Caught Exception when running operation {0}. Error was {1}", Operation, ex);
			m_asyncArgs.Exception = ex;
			flag = true;
		}
		finally
		{
			ULS.SendTraceTag(79297u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "OperationSite.PrepareComplete: Finished with executing operation for {0}", Operation);
			if (flag)
			{
				FinalizeExecuteContainedOperation();
			}
		}
	}

	private void PrepareAndRunOperation()
	{
		Operation.VerifyArguments();
		if (Operation is UserOperation userOperation)
		{
			userOperation.ExcelServiceBase.PrepareForOperationExecution(userOperation);
		}
		ULS.SendTraceTag(79298u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "OperationSite.PrepareAndRunOperation: Starting to run operation {0}", Operation);
		Operation.RunOperationAsync();
	}

	private void Operation_OperationComplete()
	{
		try
		{
			if (Operation.Exception != null)
			{
				m_asyncArgs.Exception = Operation.Exception;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(79300u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "OperationSite.Operation_OperationComplete: There was an exception when calling the callback. Error was: {0}", ex);
			m_asyncArgs.Exception = ex;
		}
		finally
		{
			FinalizeExecuteContainedOperation();
		}
	}
}
