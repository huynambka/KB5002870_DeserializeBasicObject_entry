using System;
using System.Web;

namespace Microsoft.Office.Access.Services;

internal sealed class FakeHttpWorkerRequest : HttpWorkerRequest
{
	private string m_hostName;

	private string m_appVPath;

	private string m_page;

	public FakeHttpWorkerRequest(string hostName, string appVPath, string page)
	{
		m_hostName = hostName;
		m_appVPath = appVPath;
		m_page = page;
	}

	public override void EndOfRequest()
	{
	}

	public override void FlushResponse(bool finalFlush)
	{
	}

	public override string GetHttpVerbName()
	{
		return "GET";
	}

	public override string GetHttpVersion()
	{
		return "HTTP/1.0";
	}

	public override string GetLocalAddress()
	{
		return "127.0.0.1";
	}

	public override int GetLocalPort()
	{
		return 80;
	}

	public override string GetQueryString()
	{
		return string.Empty;
	}

	public override string GetRawUrl()
	{
		return GetUriPath();
	}

	public override string GetRemoteAddress()
	{
		return "127.0.0.1";
	}

	public override int GetRemotePort()
	{
		return 0;
	}

	public override string GetServerName()
	{
		return m_hostName;
	}

	public override string GetUriPath()
	{
		string text = (m_appVPath.Equals("/") ? string.Empty : m_appVPath);
		return text + "/" + m_page;
	}

	public override void SendKnownResponseHeader(int index, string value)
	{
	}

	public override void SendResponseFromFile(IntPtr handle, long offset, long length)
	{
	}

	public override void SendResponseFromFile(string filename, long offset, long length)
	{
	}

	public override void SendResponseFromMemory(byte[] data, int length)
	{
	}

	public override void SendStatus(int statusCode, string statusDescription)
	{
	}

	public override void SendUnknownResponseHeader(string name, string value)
	{
	}
}
