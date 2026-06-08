using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;

namespace Microsoft.AnalysisServices.Streaming.Azure;

internal sealed class SSPMHttpTracer
{
	private string baseFolder;

	private string baseFileName;

	internal SSPMHttpTracer()
	{
		PrepareHttpTraceFolder();
	}

	internal void TraceHttpRequest(HttpWebRequest webRequest)
	{
		baseFileName = Path.Combine(baseFolder, $"{DateTime.Now:yyyy_MM_dd_HH_mm_ss_fff}-{Guid.NewGuid()}.txt");
		try
		{
			using FileStream fileStream = File.Open(baseFileName, FileMode.CreateNew, FileAccess.Write);
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string key in webRequest.Headers.Keys)
			{
				stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0} : {1}", new object[2]
				{
					key,
					webRequest.Headers[key]
				}));
			}
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "Uri : {0}", new object[1] { webRequest.RequestUri.ToString() }));
			byte[] bytes = Encoding.UTF8.GetBytes(stringBuilder.ToString());
			fileStream.Write(bytes, 0, bytes.Length);
		}
		catch
		{
		}
	}

	internal void TraceHttpResponse(WebResponse webResponse, MemoryStream memoryStream)
	{
		try
		{
			using FileStream fileStream = File.Open(baseFileName, FileMode.Append, FileAccess.Write);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("=========================================================================");
			stringBuilder.AppendLine("Http Response:");
			if (webResponse is HttpWebResponse httpWebResponse)
			{
				stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "Status Code : {0}", new object[1] { httpWebResponse.StatusCode.ToString() }));
			}
			foreach (string key in webResponse.Headers.Keys)
			{
				stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0} : {1}", new object[2]
				{
					key,
					webResponse.Headers[key]
				}));
			}
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			byte[] bytes = Encoding.UTF8.GetBytes(stringBuilder.ToString());
			fileStream.Write(bytes, 0, bytes.Length);
			fileStream.Write(memoryStream.ToArray(), 0, Convert.ToInt32(memoryStream.Length));
		}
		catch
		{
		}
	}

	internal void TraceHttpResponseError(WebException webException)
	{
		try
		{
			using FileStream fileStream = File.Open(baseFileName, FileMode.Append, FileAccess.Write);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("=========================================================================");
			stringBuilder.AppendLine("Http Response:");
			if (webException.Response == null)
			{
				stringBuilder.AppendLine("Error occurred: " + webException.Message);
			}
			else if (webException.Response is HttpWebResponse httpWebResponse)
			{
				stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "Status Code : {0}", new object[1] { httpWebResponse.StatusCode }));
				foreach (string key in httpWebResponse.Headers.Keys)
				{
					stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0} : {1}", new object[2]
					{
						key,
						httpWebResponse.Headers[key]
					}));
				}
				stringBuilder.AppendLine();
				stringBuilder.AppendLine();
				stringBuilder.AppendLine("Response Uri:" + httpWebResponse.ResponseUri.ToString());
				stringBuilder.AppendLine("Status Description:" + httpWebResponse.StatusDescription);
				stringBuilder.AppendLine("Message:" + webException.Message);
				if (webException.InnerException != null)
				{
					stringBuilder.AppendLine("Inner Exception:" + webException.InnerException.Message);
				}
			}
			byte[] bytes = Encoding.UTF8.GetBytes(stringBuilder.ToString());
			fileStream.Write(bytes, 0, bytes.Length);
		}
		catch
		{
		}
	}

	private void PrepareHttpTraceFolder()
	{
		try
		{
			baseFolder = Path.Combine(Path.GetPathRoot(Environment.SystemDirectory), "SSPM_HTTP_Debug");
			if (!Directory.Exists(baseFolder))
			{
				Directory.CreateDirectory(baseFolder);
			}
		}
		catch
		{
		}
	}
}
