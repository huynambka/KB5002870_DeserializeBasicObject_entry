using System;
using System.IO;
using System.Net;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Query;

internal class HttpAsync
{
	private const int BUFFER_SIZE = 2048;

	private const int defaultTimeout = 20000;

	internal IAsyncResult Fetch(string url, WebProxy proxy, ICredentials credentials, HttpCallback callback, string errorUrl, CookieCollection cookies, string language)
	{
		HttpRequestState httpRequestState = new HttpRequestState(errorUrl);
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
		httpWebRequest.UseDefaultCredentials = false;
		httpWebRequest.CookieContainer = new CookieContainer();
		if (cookies != null)
		{
			httpWebRequest.CookieContainer.Add(cookies);
		}
		if (proxy != null)
		{
			httpWebRequest.Proxy = proxy;
		}
		if (language != null)
		{
			httpWebRequest.Headers.Add("Accept-Language", language);
		}
		httpWebRequest.Credentials = credentials;
		httpWebRequest.PreAuthenticate = true;
		httpRequestState.request = httpWebRequest;
		httpRequestState.appCallback = callback;
		return httpWebRequest.BeginGetResponse(RespCallback, httpRequestState);
	}

	private static void timeoutCallback(object state, bool timedOut)
	{
		if (timedOut && state is HttpWebRequest httpWebRequest)
		{
			httpWebRequest.Abort();
		}
	}

	private static void RespCallback(IAsyncResult asynchronousResult)
	{
		HttpRequestState httpRequestState = (HttpRequestState)asynchronousResult.AsyncState;
		HttpWebRequest request = httpRequestState.request;
		Stream stream = null;
		try
		{
			httpRequestState.response = (HttpWebResponse)request.EndGetResponse(asynchronousResult);
			string text = httpRequestState.response.ResponseUri.ToString();
			if (httpRequestState.errorPage != null && text.Contains(httpRequestState.errorPage))
			{
				Authorization authorization = AuthenticationManager.Authenticate("FormsAuth", request, request.Credentials);
				if (authorization != null)
				{
					httpRequestState.request = (HttpWebRequest)WebRequest.Create(request.RequestUri);
					httpRequestState.request.Credentials = request.Credentials;
					httpRequestState.request.CookieContainer = request.CookieContainer;
					httpRequestState.request.Proxy = request.Proxy;
					httpRequestState.response = (HttpWebResponse)httpRequestState.request.GetResponse();
					httpRequestState.errorPage = null;
				}
			}
			httpRequestState.errorPage = null;
			stream = (httpRequestState.streamResponse = httpRequestState.response.GetResponseStream());
			stream.BeginRead(httpRequestState.bufferRead, 0, 2048, ReadCallBack, httpRequestState);
		}
		catch (Exception ex)
		{
			try
			{
				ULS.SendTraceTag(1684827442u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception while finishing web request or starting web page read on {0}: {1}", "<PII myHttpWebRequest.RequestUri.ToString()>", ex.GetType());
				httpRequestState.exception = ex;
				if (httpRequestState.response != null)
				{
					httpRequestState.response.Close();
				}
				stream?.Close();
				httpRequestState.appCallback(null);
				httpRequestState.allDone.Set();
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1684827443u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception in cleanup callback in Respcallback {0}", ex2.GetType());
			}
		}
	}

	private static void ReadCallBack(IAsyncResult asyncResult)
	{
		HttpRequestState httpRequestState = (HttpRequestState)asyncResult.AsyncState;
		Stream stream = null;
		try
		{
			stream = httpRequestState.streamResponse;
			int num = stream.EndRead(asyncResult);
			char[] array = new char[2049];
			string text = null;
			int num2 = 0;
			if (num > 0)
			{
				Decoder decoder = httpRequestState.decoder;
				if (decoder == null)
				{
					decoder = Encoding.UTF8.GetDecoder();
					if (num > 2 && httpRequestState.bufferRead[0] == byte.MaxValue && httpRequestState.bufferRead[1] == 254)
					{
						if (num > 4 && httpRequestState.bufferRead[2] == 0 && httpRequestState.bufferRead[3] == 0)
						{
							decoder = Encoding.UTF32.GetDecoder();
							num2 = decoder.GetChars(httpRequestState.bufferRead, 4, num - 4, array, 0);
						}
						else
						{
							decoder = Encoding.Unicode.GetDecoder();
							num2 = decoder.GetChars(httpRequestState.bufferRead, 2, num - 2, array, 0);
						}
					}
					else if (num > 2 && httpRequestState.bufferRead[0] == 254 && httpRequestState.bufferRead[1] == byte.MaxValue)
					{
						decoder = Encoding.BigEndianUnicode.GetDecoder();
						num2 = decoder.GetChars(httpRequestState.bufferRead, 2, num - 2, array, 0);
					}
					else if (num > 4 && httpRequestState.bufferRead[0] == 0 && httpRequestState.bufferRead[1] == 0 && httpRequestState.bufferRead[2] == 254 && httpRequestState.bufferRead[3] == byte.MaxValue)
					{
						decoder = Encoding.UTF32.GetDecoder();
						num2 = decoder.GetChars(httpRequestState.bufferRead, 4, num - 4, array, 0);
					}
					else if (num > 3 && httpRequestState.bufferRead[0] == 239 && httpRequestState.bufferRead[1] == 187 && httpRequestState.bufferRead[1] == 191)
					{
						decoder = Encoding.UTF8.GetDecoder();
						num2 = decoder.GetChars(httpRequestState.bufferRead, 3, num - 3, array, 0);
					}
					else
					{
						num2 = decoder.GetChars(httpRequestState.bufferRead, 0, num, array, 0);
					}
					httpRequestState.decoder = decoder;
				}
				else
				{
					num2 = decoder.GetChars(httpRequestState.bufferRead, 0, num, array, 0);
				}
				text = new string(array);
				text = text.Substring(0, num2);
				httpRequestState.requestData.Append(text);
				stream.BeginRead(httpRequestState.bufferRead, 0, 2048, ReadCallBack, httpRequestState);
			}
			else
			{
				stream.Close();
				httpRequestState.response.Close();
				httpRequestState.appCallback(httpRequestState.requestData.ToString());
				httpRequestState.allDone.Set();
			}
		}
		catch (Exception ex)
		{
			try
			{
				httpRequestState.exception = ex;
				httpRequestState.response.Close();
				stream?.Close();
				httpRequestState.appCallback(null);
				httpRequestState.allDone.Set();
				ULS.SendTraceTag(1684827444u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception while reading web page {0}: {1}", "<PII myHttpWebRequest.RequestUri.ToString()>", ex.GetType());
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1684827445u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception in cleanup callback in ReadCallback {0}", ex2.GetType());
			}
		}
	}
}
