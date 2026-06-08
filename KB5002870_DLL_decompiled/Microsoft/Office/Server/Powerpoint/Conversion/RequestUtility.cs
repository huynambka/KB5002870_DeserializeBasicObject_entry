using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Office.Server.PowerPoint.Administration;
using Microsoft.Office.Server.PowerPoint.Resources;
using Microsoft.Office.Web.Common;
using Microsoft.Office.Web.Common.RequestPipe;
using Microsoft.Office.Web.Common.Util;
using Microsoft.Office.Web.Conversion.ViewerInterface;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.PowerPoint.Conversion;

internal static class RequestUtility
{
	private class RequestState
	{
		public AsyncResult<Stream> AsyncResult;

		public IConversionService Service;
	}

	private const string c_powerPointExtensions = "pptx,potx,ppsx,pptm,potm,ppsm,ppt,pot,pps";

	private static HashSet<string> s_validExtensions = new HashSet<string>("pptx,potx,ppsx,pptm,potm,ppsm,ppt,pot,pps".Split(','), StringComparer.OrdinalIgnoreCase);

	public static StreamConversionRequest GetConversionRequest(Stream stream, string extension, ViewFormat format, ConversionSettings settings)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		return new StreamConversionRequest(stream, extension, format, settings);
	}

	public static IAsyncResult BeginConvert(SPServiceContext serviceContext, StreamConversionRequest request, AsyncCallback callback, object state)
	{
		AsyncResult<Stream> asyncResult = new AsyncResult<Stream>(callback, state);
		IConversionService conversionService = new ConversionServiceProxy(((IConversionServiceProvider)serviceContext.GetDefaultProxy(typeof(PowerPointConversionServiceApplicationProxy))) ?? throw new InvalidOperationException("ConversionServiceApplicationProxyNotFound"));
		conversionService.BeginConvert(request, OnResponseReceived, new RequestState
		{
			AsyncResult = asyncResult,
			Service = conversionService
		});
		return asyncResult;
	}

	public static Stream EndConvert(IAsyncResult result)
	{
		return ((AsyncResult<Stream>)result).WaitForCompletion();
	}

	private static void OnResponseReceived(IAsyncResult result)
	{
		RequestState requestState = (RequestState)result.AsyncState;
		try
		{
			StreamConversionResponse streamConversionResponse = requestState.Service.EndConvert(result);
			if (streamConversionResponse.Result == ConversionResult.Success)
			{
				requestState.AsyncResult.SetCompleted(streamConversionResponse.OutputData);
			}
			else
			{
				requestState.AsyncResult.SetCompleted(ConversionException.NewConversionException(ResourceManager.GetString("ConversionServiceFailed"), streamConversionResponse.Result));
			}
		}
		catch (Exception ex)
		{
			if (ExceptionUtils.IsFatalException(ex))
			{
				Log.TraceTag(598942u, (LogCategory)684, Log.Level.Error, "Request failed due to fatal exception {0}", ex.ToString());
				throw;
			}
			if (NetUtils.IsCommunicationException(ex) || ex is InvalidOperationException)
			{
				Log.TraceTag(598943u, (LogCategory)684, Log.Level.Error, "Request failed to due a connection problem. {0}", ex.ToString());
				requestState.AsyncResult.SetCompleted(ConversionException.NewConversionException(ResourceManager.GetString("ConversionServiceConnectionFailed"), ConversionResult.NoManagerAvailable, ex));
			}
			else
			{
				Log.TraceTag(598944u, (LogCategory)684, Log.Level.Error, "Request failed due to exception {0}", ex.ToString());
				requestState.AsyncResult.SetCompleted(ConversionException.NewConversionException(ResourceManager.GetString("ConversionServiceFailed"), ConversionResult.UnknownError, ex));
			}
		}
	}

	public static bool IsValidExtension(string extension)
	{
		if (!string.IsNullOrEmpty(extension))
		{
			if (extension.StartsWith(".", StringComparison.OrdinalIgnoreCase))
			{
				extension = extension.Substring(1);
			}
			if (s_validExtensions.Contains(extension))
			{
				return true;
			}
		}
		return false;
	}
}
