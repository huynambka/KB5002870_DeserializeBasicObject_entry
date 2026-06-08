using System;
using System.Globalization;
using System.ServiceModel.Channels;
using Microsoft.Office.Web.Common;
using Microsoft.Office.Web.Common.RequestPipe;

namespace Microsoft.Office.Server.PowerPoint.Conversion;

internal sealed class ConversionServiceProxy : IConversionService
{
	private class RequestState
	{
		public readonly StreamConversionRequest Request;

		public readonly AsyncResult<StreamConversionResponse> AsyncResult;

		public IConversionService Service;

		public Uri ServiceUri;

		public uint TryCount;

		public Exception OriginalException;

		public RequestState(StreamConversionRequest request, AsyncResult<StreamConversionResponse> asyncResult)
		{
			Request = request;
			AsyncResult = asyncResult;
		}

		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "Request: {0}, Attempt: {1}, Uri: {2}", new object[3] { Request, TryCount, ServiceUri.AbsoluteUri });
		}
	}

	private IConversionServiceProvider m_serviceProvider;

	private const uint c_MaxTries = 3u;

	public ConversionServiceProxy(IConversionServiceProvider serviceProvider)
	{
		if (serviceProvider == null)
		{
			throw new ArgumentNullException("serviceProvider");
		}
		m_serviceProvider = serviceProvider;
	}

	public IAsyncResult BeginConvert(StreamConversionRequest request, AsyncCallback callback, object state)
	{
		using (new CorrelationStarter(request.Id))
		{
			AsyncResult<StreamConversionResponse> asyncResult = new AsyncResult<StreamConversionResponse>(callback, state);
			RequestState state2 = new RequestState(request, asyncResult);
			SendRequest(state2);
			return asyncResult;
		}
	}

	public StreamConversionResponse EndConvert(IAsyncResult result)
	{
		return ((AsyncResult<StreamConversionResponse>)result).WaitForCompletion();
	}

	private void SendRequest(RequestState state)
	{
		if (state.TryCount >= 3)
		{
			Log.TraceTag(1835495986u, (LogCategory)684, Log.Level.Error, "Request {0} failed {1} times, not retrying anymore.", state.Request, state.TryCount);
			state.AsyncResult.SetCompleted(state.OriginalException);
			return;
		}
		Uri endpointAddress = m_serviceProvider.GetEndpointAddress(state.Request.Id.ToString());
		if (endpointAddress == null)
		{
			Log.TraceTag(1835495987u, (LogCategory)684, Log.Level.Error, "Load balancer is out of URIs on attempt {0} of request {1}", state.TryCount, state.Request);
			state.AsyncResult.SetCompleted(state.OriginalException ?? new InvalidOperationException("No valid conversion service endpoint found. The service may not be running"));
			return;
		}
		try
		{
			state.ServiceUri = endpointAddress;
			Log.TraceTag(1835495988u, (LogCategory)684, Log.Level.Verbose, "Opening channel for {0}", state);
			state.Service = m_serviceProvider.GetService(endpointAddress);
			Log.TraceTag(1835495989u, (LogCategory)684, Log.Level.Verbose, "Sending {0}", state);
			state.Service.BeginConvert(state.Request, OnResponseReceived, state);
		}
		catch (Exception ex)
		{
			if (!NetUtils.IsCommunicationException(ex))
			{
				Log.TraceTag(1835495990u, (LogCategory)684, Log.Level.Error, "An exception occurred when sending {0}. Exception: {1}", state, ex);
				throw;
			}
			OnCommunicationFailed(state, ex);
		}
	}

	private void OnResponseReceived(IAsyncResult result)
	{
		RequestState requestState = (RequestState)result.AsyncState;
		IChannel channel = (IChannel)requestState.Service;
		Uri serviceUri = requestState.ServiceUri;
		using (new CorrelationStarter(requestState.Request.Id))
		{
			try
			{
				StreamConversionResponse streamConversionResponse = requestState.Service.EndConvert(result);
				requestState.AsyncResult.SetCompleted(streamConversionResponse);
				Log.TraceTag(1835495991u, (LogCategory)684, Log.Level.Verbose, "Got response {0} for {1}", streamConversionResponse.ToString(), requestState.ToString());
			}
			catch (Exception ex)
			{
				if (!NetUtils.IsCommunicationException(ex))
				{
					Log.TraceTag(1835495992u, (LogCategory)684, Log.Level.Error, "An exception occurred when processing the response for {0}. Exception: {1}", requestState, ex);
					throw;
				}
				OnCommunicationFailed(requestState, ex);
			}
			finally
			{
				CloseChannel(channel, serviceUri);
			}
		}
	}

	private void OnCommunicationFailed(RequestState state, Exception e)
	{
		Log.TraceTag(1835495993u, (LogCategory)684, Log.Level.Error, "Call to the backend failed for {0}. Will retry if possible. Exception: {1}", state, e);
		m_serviceProvider.ReportFailedEndpointAddress(state.ServiceUri);
		if (state.OriginalException == null)
		{
			state.OriginalException = e;
		}
		checked
		{
			state.TryCount++;
			SendRequest(state);
		}
	}

	private static void CloseChannel(IChannel channel, Uri uri)
	{
		try
		{
			channel?.Close();
		}
		catch (Exception ex)
		{
			Log.TraceTag(1835496240u, (LogCategory)684, Log.Level.Error, "An exception occurred when closing channel {0}. Exception: {1}", uri.AbsoluteUri, ex);
			if (!NetUtils.IsCommunicationException(ex))
			{
				throw;
			}
		}
	}
}
