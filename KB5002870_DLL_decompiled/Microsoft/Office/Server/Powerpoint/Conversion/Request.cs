using System;
using System.IO;
using Microsoft.Office.Server.PowerPoint.Resources;
using Microsoft.Office.Web.Common;
using Microsoft.Office.Web.Conversion.ViewerInterface;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.PowerPoint.Conversion;

public abstract class Request
{
	private readonly StreamConversionRequest m_request;

	private readonly Stream m_output;

	internal Request(Stream input, string extension, ViewFormat format, ConversionSettings settings, Stream output)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		if (string.IsNullOrEmpty(extension))
		{
			throw new ArgumentNullException("extension");
		}
		if (!RequestUtility.IsValidExtension(extension))
		{
			throw new ArgumentException(ResourceManager.GetString("InvalidExtension"), "extension");
		}
		if (output == null)
		{
			throw new ArgumentNullException("output");
		}
		if (!input.CanRead)
		{
			throw new ArgumentException(ResourceManager.GetString("InvalidStream"), "input");
		}
		if (!output.CanWrite)
		{
			throw new ArgumentException(ResourceManager.GetString("InvalidStream"), "output");
		}
		m_request = RequestUtility.GetConversionRequest(input, extension, format, settings);
		m_output = output;
	}

	public IAsyncResult BeginConvert(SPServiceContext serviceContext, AsyncCallback callback, object state)
	{
		Log.TraceTag(1417872u, (LogCategory)684, Log.Level.Info, "Begining conversion request {0}", m_request.Id);
		return RequestUtility.BeginConvert(serviceContext, m_request, callback, state);
	}

	public void EndConvert(IAsyncResult result)
	{
		Log.TraceTag(1417873u, (LogCategory)684, Log.Level.Info, "Ending conversion request {0}", m_request.Id);
		using Stream stream = RequestUtility.EndConvert(result);
		try
		{
			Log.TraceTag(1417874u, (LogCategory)684, Log.Level.Info, "Copying response stream into output stream for request {0}", m_request.Id);
			stream.CopyTo(m_output, 65536);
		}
		catch (Exception ex)
		{
			Log.TraceTag(1417875u, (LogCategory)684, Log.Level.Error, "Could not copy response stream into output stream for request {0} due to exception {1}", m_request.Id, ex.ToString());
			throw;
		}
	}
}
