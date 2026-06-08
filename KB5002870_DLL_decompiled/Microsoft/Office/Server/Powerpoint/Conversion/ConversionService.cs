using System;
using System.ServiceModel;
using System.Threading;
using Microsoft.Office.Web.Common;
using Microsoft.Office.Web.Common.RequestPipe;
using Microsoft.Office.Web.Common.Util;
using Microsoft.Office.Web.Conversion.Framework;

namespace Microsoft.Office.Server.PowerPoint.Conversion;

[ServiceBehavior(InstanceContextMode = InstanceContextMode.Single, ConcurrencyMode = ConcurrencyMode.Multiple)]
internal sealed class ConversionService : IConversionService, IDisposable
{
	private class ConversionState
	{
		public AsyncResult<StreamConversionResponse> AsyncResult;

		public StreamConversionSession Session;
	}

	private AppManager m_manager;

	private bool m_disposed;

	public ConversionService()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		ConversionMessageList.RegisterTypes();
		m_manager = new AppManager((IAppManagerEnvironment)new ConversionEnvironment());
	}

	public IAsyncResult BeginConvert(StreamConversionRequest request, AsyncCallback callback, object state)
	{
		AsyncResult<StreamConversionResponse> asyncResult = new AsyncResult<StreamConversionResponse>(callback, state);
		using (new CorrelationStarter(request.Id))
		{
			StreamConversionSession streamConversionSession = new StreamConversionSession(request, m_manager.LocalStore);
			m_manager.BeginProcessRequest((ConversionSession)(object)streamConversionSession, (AsyncCallback)OnConversionComplete, (object)new ConversionState
			{
				AsyncResult = asyncResult,
				Session = streamConversionSession
			});
			return asyncResult;
		}
	}

	private void OnConversionComplete(IAsyncResult result)
	{
		ConversionState conversionState = (ConversionState)result.AsyncState;
		try
		{
			ConversionResponse val = m_manager.EndProcessRequest(result);
			StreamConversionResponse streamConversionResponse = null;
			if (val.IsErrorResponse)
			{
				Log.TraceTag(295689u, (LogCategory)684, Log.Level.Error, "Conversion failed for request {0} with error {1}", val.RequestGuid, ((object)val).ToString());
				streamConversionResponse = new StreamConversionResponse(val.ErrorCode);
			}
			else
			{
				Log.TraceTag(295690u, (LogCategory)684, Log.Level.Info, "Conversion succeeded for request {0}", val.RequestGuid);
				streamConversionResponse = new StreamConversionResponse(conversionState.Session.GetResponseData());
			}
			conversionState.AsyncResult.SetCompleted(streamConversionResponse);
		}
		catch (Exception ex)
		{
			Log.TraceTag(1832481133u, (LogCategory)684, Log.Level.Error, "OnConversionComplete failed due to a fatal exception. {0}", ex);
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			conversionState.AsyncResult.SetCompleted(ex);
		}
	}

	public StreamConversionResponse EndConvert(IAsyncResult result)
	{
		return ((AsyncResult<StreamConversionResponse>)result).WaitForCompletion();
	}

	public void Dispose()
	{
		if (!m_disposed)
		{
			((BaseSandboxManager)(object)Interlocked.Exchange(ref m_manager, null))?.Dispose();
			m_disposed = true;
		}
	}
}
