using System;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.Deployment;

internal class RestApiClient
{
	private const string HeaderAccept = "application/json; odata=nometadata";

	private const string HeaderContentType = "application/json;charset=UTF-8";

	private const string HeaderContentTypeXml = "application/xhtml+xml,application/xml;charset=UTF-8";

	private const string HeaderXHttpMethod = "X-HTTP-Method";

	private const string HeaderIfMatch = "IF-MATCH";

	private int retryCount = 3;

	private int initialRetryIntervalInSecond = 2;

	public int RetryCount
	{
		get
		{
			return retryCount;
		}
		set
		{
			retryCount = value;
		}
	}

	public int InitialRetryIntervalInSecond
	{
		get
		{
			return initialRetryIntervalInSecond;
		}
		set
		{
			initialRetryIntervalInSecond = value;
		}
	}

	public ICredentials Credentials { get; set; }

	public event EventHandler<RestApiClientWebRequestEventArgs> OnExecutingWebRequest;

	public event EventHandler<RestApiClientExceptionEventArgs> OnRetryingWebRequest;

	public event EventHandler<RestApiClientExceptionEventArgs> OnException;

	public HttpWebResponse Get(Uri resourceUri)
	{
		return Get(resourceUri, getJSON: true);
	}

	public HttpWebResponse Get(Uri resourceUri, bool getJSON)
	{
		HttpWebResponse response = null;
		RunWithRetry(delegate
		{
			HttpWebRequest httpWebRequest = CreateRequest(resourceUri);
			if (!getJSON)
			{
				httpWebRequest.Accept = "application/xhtml+xml,application/xml;charset=UTF-8";
			}
			httpWebRequest.Method = "GET";
			FireOnExecutingWebRequestEvent(new RestApiClientWebRequestEventArgs(httpWebRequest));
			response = (HttpWebResponse)httpWebRequest.GetResponse();
		});
		return response;
	}

	public async Task<HttpWebResponse> GetAsync(Uri resourceUri)
	{
		HttpWebResponse response = null;
		await RunWithRetryAsync(async delegate
		{
			HttpWebRequest request = CreateRequest(resourceUri);
			request.Method = "GET";
			FireOnExecutingWebRequestEvent(new RestApiClientWebRequestEventArgs(request));
			response = (HttpWebResponse)(await request.GetResponseAsync());
		});
		return response;
	}

	public T Get<T>(Uri resourceUri) where T : class
	{
		using HttpWebResponse response = Get(resourceUri);
		return RestApiClientUtility.ReadObjectFromResponse<T>(response);
	}

	public async Task<T> GetAsync<T>(Uri resourceUri) where T : class
	{
		using HttpWebResponse response = await GetAsync(resourceUri);
		return RestApiClientUtility.ReadObjectFromResponse<T>(response);
	}

	public HttpWebResponse Post(Uri resourceUri, string data, string httpMethod = null, bool postTunneling = true, string matchCondition = null)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		HttpWebResponse response = null;
		RunWithRetry(delegate
		{
			HttpWebRequest httpWebRequest = CreateRequest(resourceUri);
			httpWebRequest.ContentType = "application/json;charset=UTF-8";
			if (!postTunneling && !string.IsNullOrEmpty(httpMethod))
			{
				httpWebRequest.Method = httpMethod;
			}
			else
			{
				httpWebRequest.Method = "POST";
				if (!string.IsNullOrEmpty(httpMethod))
				{
					httpWebRequest.Headers.Add("X-HTTP-Method", httpMethod);
				}
				if (!string.IsNullOrEmpty(matchCondition))
				{
					httpWebRequest.Headers.Add("IF-MATCH", matchCondition);
				}
			}
			FireOnExecutingWebRequestEvent(new RestApiClientWebRequestEventArgs(httpWebRequest));
			if (!string.IsNullOrEmpty(data))
			{
				byte[] bytes = Encoding.UTF8.GetBytes(data);
				httpWebRequest.ContentLength = bytes.Length;
				using Stream stream = httpWebRequest.GetRequestStream();
				stream.Write(bytes, 0, bytes.Length);
			}
			else
			{
				httpWebRequest.ContentLength = 0L;
			}
			response = (HttpWebResponse)httpWebRequest.GetResponse();
		});
		return response;
	}

	public async Task<HttpWebResponse> PostAsync(Uri resourceUri, string data, string httpMethod = null)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		HttpWebResponse response = null;
		await RunWithRetryAsync(async delegate
		{
			HttpWebRequest request = CreateRequest(resourceUri);
			request.Method = "POST";
			request.ContentType = "application/json;charset=UTF-8";
			if (!string.IsNullOrEmpty(httpMethod))
			{
				request.Headers.Add("X-HTTP-Method", httpMethod);
			}
			FireOnExecutingWebRequestEvent(new RestApiClientWebRequestEventArgs(request));
			if (!string.IsNullOrEmpty(data))
			{
				byte[] bytes = Encoding.UTF8.GetBytes(data);
				request.ContentLength = bytes.Length;
				using Stream requestStream = await request.GetRequestStreamAsync();
				requestStream.Write(bytes, 0, bytes.Length);
			}
			else
			{
				request.ContentLength = 0L;
			}
			response = (HttpWebResponse)(await request.GetResponseAsync());
		});
		return response;
	}

	public HttpWebResponse Post<T>(Uri resourceUri, T dataObject, string httpMethod = null, bool postTunneling = true, string matchCondition = null)
	{
		using (new MemoryStream())
		{
			if (dataObject == null)
			{
				throw new ArgumentNullException("dataObject");
			}
			string data = JsonConvert.SerializeObject((object)dataObject);
			return Post(resourceUri, data, httpMethod, postTunneling, matchCondition);
		}
	}

	public async Task<HttpWebResponse> PostAsync<T>(Uri resourceUri, T dataObject, string httpMethod = null)
	{
		using (new MemoryStream())
		{
			if (dataObject == null)
			{
				throw new ArgumentNullException("dataObject");
			}
			string data = JsonConvert.SerializeObject((object)dataObject);
			return await PostAsync(resourceUri, data, httpMethod);
		}
	}

	public TResult Post<TResult, TPayload>(Uri resourceUri, TPayload dataObject, string httpMethod = null) where TResult : class
	{
		using HttpWebResponse response = Post(resourceUri, dataObject, httpMethod);
		return RestApiClientUtility.ReadObjectFromResponse<TResult>(response);
	}

	public async Task<TResult> PostAsync<TResult, TPayload>(Uri resourceUri, TPayload dataObject, string httpMethod = null) where TResult : class
	{
		using HttpWebResponse response = await PostAsync(resourceUri, dataObject, httpMethod);
		return RestApiClientUtility.ReadObjectFromResponse<TResult>(response);
	}

	internal static string GetWebResponseText(HttpWebResponse webResponse)
	{
		using Stream stream = webResponse.GetResponseStream();
		if (stream == null)
		{
			throw new ArgumentNullException("responseStream");
		}
		using StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
		return streamReader.ReadToEnd();
	}

	private HttpWebRequest CreateRequest(Uri uri)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(uri);
		httpWebRequest.Credentials = Credentials;
		httpWebRequest.Accept = "application/json; odata=nometadata";
		return httpWebRequest;
	}

	private async Task RunWithRetryAsync(Func<Task> codeToRun)
	{
		int runCount = 0;
		int sleepIntervalInSecond = initialRetryIntervalInSecond;
		while (runCount < RetryCount)
		{
			try
			{
				await codeToRun();
				break;
			}
			catch (Exception ex)
			{
				runCount++;
				if (runCount >= RetryCount || !IsTransient(ex))
				{
					FireOnExceptionEvent(new RestApiClientExceptionEventArgs(ex));
					throw;
				}
				FireOnRetryingWebRequestEvent(new RestApiClientExceptionEventArgs(ex));
			}
			await Task.Delay(sleepIntervalInSecond * 1000);
			if (sleepIntervalInSecond * 2 < 1800000)
			{
				sleepIntervalInSecond *= 2;
			}
		}
	}

	private void RunWithRetry(Action codeToRun)
	{
		int num = 0;
		int num2 = initialRetryIntervalInSecond;
		while (num < RetryCount)
		{
			try
			{
				codeToRun();
				break;
			}
			catch (Exception ex)
			{
				num++;
				if (num >= RetryCount || !IsTransient(ex))
				{
					FireOnExceptionEvent(new RestApiClientExceptionEventArgs(ex));
					throw;
				}
				FireOnRetryingWebRequestEvent(new RestApiClientExceptionEventArgs(ex));
			}
			Thread.Sleep(num2 * 1000);
			if (num2 * 2 < 1800000)
			{
				num2 *= 2;
			}
		}
	}

	private static bool IsTransient(Exception ex)
	{
		if (ex is WebException ex2)
		{
			if (ex2.Status == WebExceptionStatus.ConnectionClosed || ex2.Status == WebExceptionStatus.Timeout || ex2.Status == WebExceptionStatus.RequestCanceled)
			{
				return true;
			}
			if (!(ex2.Response is HttpWebResponse httpWebResponse) || (httpWebResponse.StatusCode != HttpStatusCode.BadRequest && httpWebResponse.StatusCode != HttpStatusCode.NotFound && httpWebResponse.StatusCode != HttpStatusCode.Forbidden))
			{
				return true;
			}
		}
		return false;
	}

	private void FireOnExecutingWebRequestEvent(RestApiClientWebRequestEventArgs args)
	{
		this.OnExecutingWebRequest?.Invoke(this, args);
	}

	private void FireOnRetryingWebRequestEvent(RestApiClientExceptionEventArgs args)
	{
		this.OnRetryingWebRequest?.Invoke(this, args);
	}

	private void FireOnExceptionEvent(RestApiClientExceptionEventArgs args)
	{
		this.OnException?.Invoke(this, args);
	}
}
