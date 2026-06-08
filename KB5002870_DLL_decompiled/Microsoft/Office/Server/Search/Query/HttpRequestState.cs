using System;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;

namespace Microsoft.Office.Server.Search.Query;

internal class HttpRequestState
{
	private const int BUFFER_SIZE = 2048;

	internal StringBuilder requestData;

	internal byte[] bufferRead;

	internal HttpWebRequest request;

	internal HttpWebResponse response;

	internal Stream streamResponse;

	internal HttpCallback appCallback;

	internal Exception exception;

	internal ManualResetEvent allDone;

	internal string errorPage;

	internal Decoder decoder;

	internal HttpRequestState(string errorUrl)
	{
		allDone = new ManualResetEvent(initialState: false);
		bufferRead = new byte[2048];
		requestData = new StringBuilder("");
		request = null;
		streamResponse = null;
		errorPage = errorUrl;
		decoder = null;
	}
}
