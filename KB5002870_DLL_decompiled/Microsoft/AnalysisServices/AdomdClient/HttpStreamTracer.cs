using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class HttpStreamTracer : IDisposable
{
	private FileStream requestFileStream;

	private FileStream responseFileStream;

	private bool requestHeaderSetOnce;

	private bool responseHeaderSetOnce;

	private bool compressedResponse;

	private int serial;

	private string baseFolder;

	private HttpStream baseHttpStream;

	private CompressedStream compressedStream;

	private bool disposed;

	internal HttpStreamTracer(HttpStream baseHttpStream)
	{
		this.baseHttpStream = baseHttpStream;
		requestFileStream = null;
		responseFileStream = null;
		PrepareHttpTraceFolder();
	}

	~HttpStreamTracer()
	{
		Dispose(disposing: false);
	}

	internal void CreateHttpTraceRequestFile()
	{
		CreateHttpTraceFile(request: true);
	}

	internal void CreateHttpTraceResponseFile()
	{
		CreateHttpTraceFile(request: false);
	}

	internal void WriteHttpTraceResponse(byte[] buffer, int offset, int size)
	{
		try
		{
			if (size == 0 || baseHttpStream.HttpStreamResponse == null)
			{
				return;
			}
			if (responseFileStream == null)
			{
				CreateHttpTraceFile(request: false);
			}
			if (!responseHeaderSetOnce)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "Status Code : {0}", baseHttpStream.HttpStreamResponse.StatusCode.ToString()));
				foreach (string key in baseHttpStream.HttpStreamResponse.Headers.Keys)
				{
					string text2 = baseHttpStream.HttpStreamResponse.Headers[key];
					stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0} : {1}", key, text2));
					if (!compressedResponse && !string.IsNullOrEmpty(text2) && key.Contains("Content-Type") && text2.IndexOf("xpress", StringComparison.OrdinalIgnoreCase) != -1)
					{
						compressedResponse = true;
					}
				}
				stringBuilder.AppendLine();
				stringBuilder.AppendLine();
				byte[] bytes = Encoding.UTF8.GetBytes(stringBuilder.ToString());
				responseFileStream.Write(bytes, 0, bytes.Length);
				responseHeaderSetOnce = true;
			}
			if (responseFileStream != null && size > 0)
			{
				if (compressedResponse)
				{
					compressedStream.BaseXmlaStream.Write(buffer, offset, size);
				}
				else
				{
					responseFileStream.Write(buffer, offset, size);
				}
				responseFileStream.Flush();
			}
		}
		catch
		{
		}
	}

	internal void WriteHttpTraceError(WebException webException)
	{
		try
		{
			if (responseFileStream == null)
			{
				CreateHttpTraceFile(request: false);
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (webException.Response == null)
			{
				stringBuilder.AppendLine("Error occurred: " + webException.Message);
			}
			else if (webException.Response is HttpWebResponse httpWebResponse)
			{
				stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "Status Code : {0}", httpWebResponse.StatusCode));
				foreach (string key in httpWebResponse.Headers.Keys)
				{
					stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0} : {1}", key, httpWebResponse.Headers[key]));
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
			if (responseFileStream != null)
			{
				byte[] bytes = Encoding.UTF8.GetBytes(stringBuilder.ToString());
				responseFileStream.Write(bytes, 0, bytes.Length);
				responseFileStream.Flush();
			}
		}
		catch
		{
		}
	}

	internal void WriteHttpTraceRequest(byte[] buffer, int offset, int size)
	{
		try
		{
			if (size == 0 || baseHttpStream.HttpStreamRequest == null)
			{
				return;
			}
			if (requestFileStream == null)
			{
				CreateHttpTraceFile(request: true);
			}
			if (!requestHeaderSetOnce)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string key in baseHttpStream.HttpStreamRequest.Headers.Keys)
				{
					stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0} : {1}", key, baseHttpStream.HttpStreamRequest.Headers[key]));
				}
				stringBuilder.AppendLine();
				stringBuilder.AppendLine();
				byte[] bytes = Encoding.UTF8.GetBytes(stringBuilder.ToString());
				requestFileStream.Write(bytes, 0, bytes.Length);
				requestHeaderSetOnce = true;
			}
			if (requestFileStream != null && size > 0)
			{
				requestFileStream.Write(buffer, offset, size);
				requestFileStream.Flush();
			}
		}
		catch
		{
		}
	}

	internal void CloseHttpTraceFiles()
	{
		CloseHttpTraceRequestFile();
		CloseHttpTraceResponseFile();
	}

	internal void CloseHttpTraceRequestFile()
	{
		CloseHttpTraceFile(request: true);
	}

	internal void CloseHttpTraceResponseFile()
	{
		CloseHttpTraceFile(request: false);
	}

	internal void PrepareHttpTraceFolder()
	{
		try
		{
			baseFolder = Path.Combine(Path.GetPathRoot(Environment.SystemDirectory), "XMLA_HTTP_Debug");
			string path = string.Format(CultureInfo.InvariantCulture, "{0:yyyy_MM_dd_HH_mm_ss_fff}-{1}", DateTime.Now, Guid.NewGuid());
			baseFolder = Path.Combine(baseFolder, path);
			if (!Directory.Exists(baseFolder))
			{
				Directory.CreateDirectory(baseFolder);
			}
		}
		catch
		{
		}
	}

	private void DecompressResponseAndWrite()
	{
		if (!compressedResponse)
		{
			return;
		}
		try
		{
			int num = Convert.ToInt32(compressedStream.BaseXmlaStream.Length);
			byte[] buffer = new byte[num];
			compressedStream.BaseXmlaStream.Seek(0L, SeekOrigin.Begin);
			int num2;
			do
			{
				num2 = compressedStream.Read(buffer, 0, num);
				if (num2 != 0)
				{
					responseFileStream.Write(buffer, 0, num2);
				}
			}
			while (num2 == num);
		}
		catch
		{
		}
	}

	private void CreateHttpTraceFile(bool request)
	{
		CloseHttpTraceFile(request);
		if (request)
		{
			requestHeaderSetOnce = false;
		}
		else
		{
			responseHeaderSetOnce = false;
			compressedResponse = false;
		}
		try
		{
			if (request)
			{
				string path = Path.Combine(baseFolder, string.Format(CultureInfo.InvariantCulture, "req_{0}.txt", ++serial));
				requestFileStream = File.Open(path, FileMode.CreateNew, FileAccess.Write);
				return;
			}
			string path2 = Path.Combine(baseFolder, string.Format(CultureInfo.InvariantCulture, "res_{0}.txt", serial));
			responseFileStream = File.Open(path2, FileMode.Append, FileAccess.Write);
			if (compressedStream != null)
			{
				compressedStream.Dispose();
			}
			compressedStream = new CompressedStream(new MemoryXmlaStream(DataType.CompressedXml), 1);
		}
		catch
		{
		}
	}

	private void CloseHttpTraceFile(bool request)
	{
		try
		{
			if (request)
			{
				if (requestFileStream != null)
				{
					requestFileStream.Close();
					requestFileStream.Dispose();
					requestFileStream = null;
				}
			}
			else if (responseFileStream != null)
			{
				DecompressResponseAndWrite();
				responseFileStream.Close();
				responseFileStream.Dispose();
				responseFileStream = null;
			}
		}
		catch
		{
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (disposed)
		{
			return;
		}
		if (disposing)
		{
			try
			{
				if (compressedStream != null)
				{
					compressedStream.Dispose();
				}
				if (requestFileStream != null)
				{
					requestFileStream.Dispose();
				}
				if (responseFileStream != null)
				{
					responseFileStream.Dispose();
				}
			}
			catch
			{
			}
		}
		disposed = true;
	}
}
