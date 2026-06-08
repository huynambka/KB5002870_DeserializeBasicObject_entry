using System;
using System.ServiceModel.Channels;

namespace Microsoft.Office.Project.Server;

public sealed class ChannelWrapper<TChannel> : IDisposable where TChannel : class
{
	private TChannel _channel;

	public TChannel Channel => _channel;

	public ChannelWrapper(TChannel channel)
	{
		_channel = channel;
	}

	public void Dispose()
	{
		if (_channel != null)
		{
			ChannelHelper.CloseChannelNoThrow(_channel as IChannel);
			_channel = null;
		}
	}
}
