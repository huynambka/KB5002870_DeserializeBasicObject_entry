using System;
using System.Globalization;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

internal class WorkerChannelFactory : IWorkerChannelFactory, IDisposable
{
	private ChannelFactory<IPCSPipe> _channelFactory;

	private bool _disposed;

	public WorkerChannelFactory(Guid workerId, PcsPort pcsPort, int responseSizeLimits, int requestTimeLimits)
	{
		if (workerId == Guid.Empty)
		{
			throw new ArgumentOutOfRangeException("workerId");
		}
		if (pcsPort == null)
		{
			throw new ArgumentNullException("pcsPort");
		}
		if (!pcsPort.IsValid)
		{
			throw new ArgumentException("invalid port received", "pcsPort");
		}
		string remoteAddress = string.Format(CultureInfo.InvariantCulture, "net.tcp://localhost:{0}/{1}", new object[2] { pcsPort.Id, workerId });
		CustomBinding binding = CalcServiceManager.CreateCalcServiceChannelCustomBinding(responseSizeLimits, requestTimeLimits, SecurityMode.None);
		_channelFactory = new ChannelFactory<IPCSPipe>(binding, remoteAddress);
		foreach (OperationDescription operation in _channelFactory.Endpoint.Contract.Operations)
		{
			DataContractSerializerOperationBehavior dataContractSerializerOperationBehavior = operation.Behaviors.Find<DataContractSerializerOperationBehavior>();
			if (dataContractSerializerOperationBehavior != null)
			{
				dataContractSerializerOperationBehavior.MaxItemsInObjectGraph = int.MaxValue;
			}
		}
	}

	public IWorkerChannel CreateChannel()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "WorkerChannelFactory");
		IPCSPipe channel = _channelFactory.CreateChannel();
		return new WorkerChannel(channel);
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			_disposed = true;
			if (disposing)
			{
				PSUtility.SafeDispose(ref _channelFactory);
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
