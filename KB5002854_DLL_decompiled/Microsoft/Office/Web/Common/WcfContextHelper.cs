using System;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace Microsoft.Office.Web.Common;

public class WcfContextHelper<TChannel> : IDisposable where TChannel : class
{
	private readonly Binding _binding;

	private readonly EndpointAddress _endpoint;

	private ChannelFactory<TChannel> _channelFactory;

	private bool _disposed;

	public WcfContextHelper(Binding binding, EndpointAddress endpoint)
	{
		if (binding == null)
		{
			throw new ArgumentNullException("binding");
		}
		if (endpoint == null)
		{
			throw new ArgumentNullException("endpoint");
		}
		_binding = binding;
		_endpoint = endpoint;
		_channelFactory = CreateFactory();
	}

	public object ExecuteOnChannel(Func<TChannel, object> callback)
	{
		if (callback == null)
		{
			throw new ArgumentNullException("callback");
		}
		IChannel channel = (IChannel)_channelFactory.CreateChannel();
		try
		{
			return callback((TChannel)channel);
		}
		finally
		{
			if (channel != null)
			{
				if (channel.State == CommunicationState.Opened)
				{
					channel.Close();
				}
				if (channel.State != CommunicationState.Closed)
				{
					channel.Abort();
				}
			}
		}
	}

	private ChannelFactory<TChannel> CreateFactory()
	{
		try
		{
			return new ChannelFactory<TChannel>(_binding, _endpoint);
		}
		catch (Exception innerException)
		{
			throw new ArgumentException("Unable to create ChannelFactory", innerException);
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (_disposed)
		{
			return;
		}
		if (disposing)
		{
			if (_channelFactory != null)
			{
				_channelFactory.Close();
			}
			_channelFactory = null;
		}
		_disposed = true;
	}

	~WcfContextHelper()
	{
		Dispose(disposing: false);
	}
}
