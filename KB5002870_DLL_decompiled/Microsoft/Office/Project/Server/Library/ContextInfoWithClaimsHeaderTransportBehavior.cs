using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;

namespace Microsoft.Office.Project.Server.Library;

internal class ContextInfoWithClaimsHeaderTransportBehavior : IEndpointBehavior, IClientMessageInspector
{
	private class ContextInfoWithClaimsThreadMonitor : IDisposable
	{
		private readonly IClientChannel _channel;

		private bool _disposed;

		public ContextInfoWithClaimsThreadMonitor(IPSContextInfoInternal contextInfo, ISet<string> encodedClaims, IClientChannel channel)
		{
			if (contextInfo == null)
			{
				throw new ArgumentNullException("contextInfo");
			}
			if (encodedClaims == null)
			{
				throw new ArgumentNullException("encodedClaims");
			}
			_channel = channel;
			ContextInfoWithClaimsHeader value = new ContextInfoWithClaimsHeader(contextInfo, encodedClaims);
			if (!s_contextInfoWithClaimsHeadersByChannel.TryAdd(_channel, value))
			{
				throw new InvalidOperationException("unable to add contextInfoWithClaimsHeader for current channel");
			}
		}

		private void Dispose(bool disposing)
		{
			if (!_disposed)
			{
				_disposed = true;
				if (disposing && !s_contextInfoWithClaimsHeadersByChannel.TryRemove(_channel, out var _))
				{
					throw new InvalidOperationException("unable to remove context info with claims for the current channel");
				}
			}
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}
	}

	private static ConcurrentDictionary<IClientChannel, ContextInfoWithClaimsHeader> s_contextInfoWithClaimsHeadersByChannel = new ConcurrentDictionary<IClientChannel, ContextInfoWithClaimsHeader>();

	private static readonly ContextInfoWithClaimsHeaderTransportBehavior s_instance = new ContextInfoWithClaimsHeaderTransportBehavior();

	private ContextInfoWithClaimsHeaderTransportBehavior()
	{
	}

	public static ContextInfoWithClaimsHeaderTransportBehavior GetInstance()
	{
		return s_instance;
	}

	public void AddBindingParameters(ServiceEndpoint endpoint, BindingParameterCollection bindingParameters)
	{
	}

	public void ApplyClientBehavior(ServiceEndpoint endpoint, ClientRuntime clientRuntime)
	{
		clientRuntime.MessageInspectors.Add(this);
	}

	public void ApplyDispatchBehavior(ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher)
	{
	}

	public void Validate(ServiceEndpoint endpoint)
	{
	}

	public void AfterReceiveReply(ref Message reply, object correlationState)
	{
	}

	public object BeforeSendRequest(ref Message request, IClientChannel channel)
	{
		if (s_contextInfoWithClaimsHeadersByChannel.TryGetValue(channel, out var value))
		{
			MessageHeader header = MessageHeader.CreateHeader("ContextInfoWithClaimsHeader", "http://Microsoft.Office.Project.Server", ContextInfoWithClaimsHeader.SerializeToString(value));
			request.Headers.Add(header);
			return null;
		}
		throw new InvalidOperationException("Unable to locate ContextInfo for the specified channel");
	}

	public static IDisposable WithContextInfoWithClaims(IPSContextInfoInternal contextInfo, ISet<string> encodedClaims, IClientChannel channel)
	{
		return new ContextInfoWithClaimsThreadMonitor(contextInfo, encodedClaims, channel);
	}
}
