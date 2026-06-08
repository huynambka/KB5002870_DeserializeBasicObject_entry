using System;
using System.IO;
using System.Net;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Administration;

namespace Microsoft.SharePoint.Publishing.Internal.Administration;

internal class HttpDataTransfer
{
	private const int DefaultFileBufferSize = 65536;

	private const int DefaultResponseBufferSize = 256;

	private const string DefaultResponseEncoding = "utf-8";

	private const int DefaultTimeout = 86400000;

	private const string DownloadMethod = "GET";

	private const string UploadMethod = "POST";

	private int fileBufferSize = 65536;

	private int responseBufferSize = 256;

	private string responseEncoding = "utf-8";

	private int timeout = 86400000;

	private ICredentials credentials;

	public int FileBufferSize
	{
		get
		{
			return fileBufferSize;
		}
		set
		{
			fileBufferSize = value;
		}
	}

	public int ResponseBufferSize
	{
		get
		{
			return responseBufferSize;
		}
		set
		{
			responseBufferSize = value;
		}
	}

	public string ResponseEncoding
	{
		get
		{
			return responseEncoding;
		}
		set
		{
			responseEncoding = value;
		}
	}

	public int Timeout
	{
		get
		{
			return timeout;
		}
		set
		{
			timeout = value;
		}
	}

	internal ICredentials Credentials
	{
		get
		{
			return credentials;
		}
		set
		{
			credentials = value;
		}
	}

	public HttpDataTransfer()
	{
	}

	public HttpDataTransfer(int fileBufferSize, int responseBufferSize, string responseEncoding, int timeout)
	{
		this.fileBufferSize = fileBufferSize;
		this.responseBufferSize = responseBufferSize;
		this.responseEncoding = responseEncoding;
		this.timeout = timeout;
	}

	private ICredentials GetCredentialsToUse()
	{
		if (credentials != null)
		{
			return credentials;
		}
		return CredentialCache.DefaultNetworkCredentials;
	}

	public string DownloadToCacheFile(string sourceUrl)
	{
		Uri uri = new Uri(sourceUrl);
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.InternetCache), Path.GetFileName(uri.LocalPath));
		DownloadToFile(sourceUrl, text);
		return text;
	}

	public void DownloadToFile(string sourceUrl, string destinationFilePath)
	{
		FileStream fileStream = null;
		HttpWebResponse httpWebResponse = null;
		Stream stream = null;
		try
		{
			ULS.SendTraceTag(828859960u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "Downloading file from '{0}' to '{1}'", sourceUrl, destinationFilePath);
			WebRequest webRequest = WebRequest.Create(sourceUrl);
			webRequest.Method = "GET";
			webRequest.Timeout = Timeout;
			webRequest.PreAuthenticate = true;
			webRequest.Credentials = GetCredentialsToUse();
			webRequest.Headers.Add("SOAPAction", "foo");
			httpWebResponse = (HttpWebResponse)webRequest.GetResponse();
			if (httpWebResponse.StatusCode == HttpStatusCode.OK)
			{
				stream = httpWebResponse.GetResponseStream();
				fileStream = new FileStream(destinationFilePath, FileMode.Create, FileAccess.Write, FileShare.None);
				byte[] buffer = new byte[ResponseBufferSize];
				for (int num = stream.Read(buffer, 0, ResponseBufferSize); num > 0; num = stream.Read(buffer, 0, ResponseBufferSize))
				{
					fileStream.Write(buffer, 0, num);
				}
				ULS.SendTraceTag(828859961u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "Download complete from '{0}' to '{1}'", sourceUrl, destinationFilePath);
				return;
			}
			throw new ContentDeploymentException(httpWebResponse.StatusDescription);
		}
		finally
		{
			if (fileStream != null)
			{
				fileStream.Close();
				fileStream = null;
			}
			if (httpWebResponse != null)
			{
				httpWebResponse.Close();
				httpWebResponse = null;
			}
			if (stream != null)
			{
				stream.Close();
				stream = null;
			}
		}
	}

	public void UploadFile(string sourceFilePath, string postToUrl, out string responseXml)
	{
		HttpWebResponse httpWebResponse = null;
		try
		{
			ULS.SendTraceTag(828860001u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "Uploading file '{0}' to '{1}'", sourceFilePath, postToUrl);
			WebRequest webRequest = WebRequest.Create(postToUrl);
			webRequest.Method = "POST";
			webRequest.Timeout = Timeout;
			FileInfo fileInfo = new FileInfo(sourceFilePath);
			webRequest.ContentLength = fileInfo.Length;
			webRequest.PreAuthenticate = true;
			webRequest.Credentials = GetCredentialsToUse();
			webRequest.Headers.Add("SOAPAction", "foo");
			using (Stream stream = webRequest.GetRequestStream())
			{
				using FileStream input = new FileStream(sourceFilePath, FileMode.Open, FileAccess.Read);
				using BinaryReader binaryReader = new BinaryReader(input);
				byte[] buffer = new byte[FileBufferSize];
				for (int num = binaryReader.Read(buffer, 0, FileBufferSize); num > 0; num = binaryReader.Read(buffer, 0, FileBufferSize))
				{
					stream.Write(buffer, 0, num);
				}
				stream.Flush();
			}
			httpWebResponse = (HttpWebResponse)webRequest.GetResponse();
			responseXml = GetResponseXML(httpWebResponse);
			ULS.SendTraceTag(828860002u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "Uploaded file '{0}' to '{1}'", sourceFilePath, postToUrl);
		}
		finally
		{
			httpWebResponse?.Close();
		}
	}

	public void UploadXml(string xml, string postToUrl, out string responseXml)
	{
		Stream stream = null;
		HttpWebResponse httpWebResponse = null;
		try
		{
			ULS.SendTraceTag(828860003u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "Uploading Xml data to '{0}'", postToUrl);
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(postToUrl);
			httpWebRequest.Method = "POST";
			httpWebRequest.Timeout = Timeout;
			httpWebRequest.PreAuthenticate = true;
			httpWebRequest.Credentials = GetCredentialsToUse();
			ASCIIEncoding aSCIIEncoding = new ASCIIEncoding();
			byte[] bytes = aSCIIEncoding.GetBytes(xml);
			httpWebRequest.ContentLength = bytes.Length;
			stream = httpWebRequest.GetRequestStream();
			stream.Write(bytes, 0, bytes.Length);
			stream.Close();
			stream = null;
			httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			responseXml = GetResponseXML(httpWebResponse);
			ULS.SendTraceTag(828860004u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "Uploaded Xml data to '{0}'", postToUrl);
		}
		finally
		{
			if (stream != null)
			{
				stream.Close();
				stream = null;
			}
			if (httpWebResponse != null)
			{
				httpWebResponse.Close();
				httpWebResponse = null;
			}
		}
	}

	private string GetResponseXML(HttpWebResponse webResponse)
	{
		Stream stream = null;
		StreamReader streamReader = null;
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (webResponse.StatusCode == HttpStatusCode.OK)
			{
				stream = webResponse.GetResponseStream();
				Encoding encoding = Encoding.GetEncoding(ResponseEncoding);
				streamReader = new StreamReader(stream, encoding);
				char[] array = new char[ResponseBufferSize];
				for (int num = streamReader.Read(array, 0, ResponseBufferSize); num > 0; num = streamReader.Read(array, 0, ResponseBufferSize))
				{
					stringBuilder.Append(array, 0, num);
				}
				stream.Close();
				stream = null;
				streamReader.Close();
				streamReader = null;
				return stringBuilder.ToString();
			}
			throw new ContentDeploymentException(webResponse.StatusDescription);
		}
		finally
		{
			if (stream != null)
			{
				stream.Close();
				stream = null;
			}
			if (streamReader != null)
			{
				streamReader.Close();
				streamReader = null;
			}
		}
	}
}
