using System;
using System.Threading;
using System.Windows.Forms;
using Microsoft.AnalysisServices.BackEnd.Telemetry;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class EngineGate
{
	private const int DOEVENTS_FREQUENCY = 50;

	private static Semaphore engineSemaphore = new Semaphore(1, 1);

	private static volatile GeminiThreadType lockHolderThreadType;

	private static volatile DataModelingSandbox lockHolderSandbox;

	private EventHandler CurrentLockDisposingEventHandler;

	internal EventHandler Blocked;

	internal EventHandler Unblocked;

	internal EngineGate()
	{
		CurrentLockDisposingEventHandler = CurrentLockDisposing;
	}

	internal EngineLock GetEngineLock(DataModelingSandbox sandbox)
	{
		Func<DataModelingSandbox> getSandbox = () => sandbox;
		using ITelemetryScope scope = TelemetryFacade.CreateTelemetryScope(getSandbox, "GetEngineLock");
		bool flag = false;
		bool flag2 = true;
		while (!engineSemaphore.WaitOne(50, exitContext: false))
		{
			if (flag2)
			{
				TelemetryFacade.AddContextToTelemetryScope(() => sandbox, "Blocked", () => true, scope, sensitive: false);
				flag2 = false;
			}
			if (lockHolderSandbox == sandbox && lockHolderThreadType == CurrentGeminiThread.Type)
			{
				TelemetryFacade.AddContextToTelemetryScope(() => sandbox, "Deadlock", () => true, scope, sensitive: false);
				throw new CriticalTransactionException(StorageSR.Critical_Deadlock_EngineLock);
			}
			if (!flag)
			{
				OnBlocked();
				flag = true;
			}
			try
			{
				Application.DoEvents();
			}
			catch (Exception)
			{
			}
		}
		if (flag)
		{
			OnUnblocked();
		}
		lockHolderThreadType = CurrentGeminiThread.Type;
		lockHolderSandbox = sandbox;
		EngineLock engineLock = new EngineLock();
		engineLock.Disposing = (EventHandler)Delegate.Combine(engineLock.Disposing, CurrentLockDisposingEventHandler);
		return engineLock;
	}

	internal EngineLock TryGetEngineLock(DataModelingSandbox sandbox)
	{
		EngineLock engineLock = null;
		if (engineSemaphore.WaitOne(0, exitContext: false))
		{
			lockHolderThreadType = CurrentGeminiThread.Type;
			lockHolderSandbox = sandbox;
			engineLock = new EngineLock();
			EngineLock engineLock2 = engineLock;
			engineLock2.Disposing = (EventHandler)Delegate.Combine(engineLock2.Disposing, CurrentLockDisposingEventHandler);
		}
		return engineLock;
	}

	private void CurrentLockDisposing(object source, EventArgs e)
	{
		using (TelemetryFacade.CreateTelemetryScope(() => lockHolderSandbox, "DisposingCurrentLock"))
		{
			lockHolderThreadType = GeminiThreadType.Unknown;
			lockHolderSandbox = null;
			engineSemaphore.Release(1);
		}
	}

	private void OnBlocked()
	{
		if (Blocked != null)
		{
			try
			{
				Blocked(this, EventArgs.Empty);
			}
			catch (Exception)
			{
			}
		}
	}

	private void OnUnblocked()
	{
		if (Unblocked != null)
		{
			try
			{
				Unblocked(this, EventArgs.Empty);
			}
			catch (Exception)
			{
			}
		}
	}
}
