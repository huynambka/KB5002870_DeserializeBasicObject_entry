using System;

namespace Microsoft.Office.Server.Infrastructure;

internal class ChannelInvoke<TChannel> : IDisposable where TChannel : class
{
	internal Microsoft.Office.Server.Infrastructure.ChannelInvokeSettings Settings
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal ChannelInvoke(Microsoft.Office.Server.Infrastructure.ChannelInvokeSettings channelInvokeSettings)
	{
	}

	public void Dispose()
	{
	}

	internal void ExecuteOnChannel(string operationName, Action<TChannel> codeBlock)
	{
	}

	internal void ExecuteOnChannel(string operationName, Action<TChannel> codeBlock, Microsoft.Office.Server.Infrastructure.ChannelInvokeSettings channelInvokeSettings)
	{
	}
}
