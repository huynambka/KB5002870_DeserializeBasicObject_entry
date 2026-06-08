using System;
using Microsoft.Ceres.SearchCore.Services;

namespace Microsoft.Ceres.SearchCore.JournalShipper.CallbackManager;

internal sealed class IdToStringCallbackMapper : ICallbackManager
{
	private sealed class ReceiverLock
	{
	}

	private readonly ReceiverLock mutex = new ReceiverLock();

	private readonly IReceiverRegistry receivers;

	private readonly INamedCallbackManager callbackManager;

	internal IdToStringCallbackMapper(IReceiverRegistry receivers, INamedCallbackManager callbackManager)
	{
		this.receivers = receivers;
		this.callbackManager = callbackManager;
	}

	public void RegisteredReceiver(string receiver, int receiverId)
	{
		lock (mutex)
		{
			receivers.RegisterReceiver(receiver, receiverId);
		}
	}

	public void UnRegisteredReceiver(string receiver, int receiverId)
	{
		lock (mutex)
		{
			receivers.UnRegisterReceiver(receiver, receiverId);
		}
	}

	private string GetReceiverName(int receiverId)
	{
		lock (mutex)
		{
			return receivers.GetReceiverName(receiverId);
		}
	}

	public void GenerationPrepared(GenerationId generation, int receiverId)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		string receiverName = GetReceiverName(receiverId);
		if (receiverName != null)
		{
			callbackManager.GenerationPrepared(generation, receiverName);
		}
	}

	public void GenerationEnded(GenerationId generation, int receiverId)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		string receiverName = GetReceiverName(receiverId);
		if (receiverName != null)
		{
			callbackManager.GenerationEnded(generation, receiverName);
		}
	}

	public void RefreshReplicationStatus()
	{
		callbackManager.RefreshReplicationStatus();
	}

	public void StartGeneration(GenerationId generation)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		callbackManager.StartGeneration(generation);
	}

	public void EndGeneration(GenerationId generation)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		callbackManager.EndGeneration(generation);
	}

	public void RollbackGeneration(GenerationId generation)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		callbackManager.RollbackGeneration(generation);
	}

	public void Close()
	{
		callbackManager.Close();
	}

	public void RecoveryFinished(GenerationId generation)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		callbackManager.RecoveryFinished(generation);
	}

	public TimeSpan AwaitPrepareGeneration()
	{
		return callbackManager.AwaitPrepareGeneration();
	}
}
