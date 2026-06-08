using System;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017B5 RID: 6069
	internal class RestApiClient
	{
		// Token: 0x14000038 RID: 56
		// (add) Token: 0x0600FC3C RID: 64572 RVA: 0x00634BD4 File Offset: 0x00632DD4
		// (remove) Token: 0x0600FC3D RID: 64573 RVA: 0x00634C0C File Offset: 0x00632E0C
		public event EventHandler<RestApiClientWebRequestEventArgs> OnExecutingWebRequest;

		// Token: 0x14000039 RID: 57
		// (add) Token: 0x0600FC3E RID: 64574 RVA: 0x00634C44 File Offset: 0x00632E44
		// (remove) Token: 0x0600FC3F RID: 64575 RVA: 0x00634C7C File Offset: 0x00632E7C
		public event EventHandler<RestApiClientExceptionEventArgs> OnRetryingWebRequest;

		// Token: 0x1400003A RID: 58
		// (add) Token: 0x0600FC40 RID: 64576 RVA: 0x00634CB4 File Offset: 0x00632EB4
		// (remove) Token: 0x0600FC41 RID: 64577 RVA: 0x00634CEC File Offset: 0x00632EEC
		public event EventHandler<RestApiClientExceptionEventArgs> OnException;

		// Token: 0x0600FC42 RID: 64578 RVA: 0x00634D21 File Offset: 0x00632F21
		public HttpWebResponse Get(Uri resourceUri)
		{
			return this.Get(resourceUri, true);
		}

		// Token: 0x0600FC43 RID: 64579 RVA: 0x00634D94 File Offset: 0x00632F94
		public HttpWebResponse Get(Uri resourceUri, bool getJSON)
		{
			HttpWebResponse response = null;
			this.RunWithRetry(delegate
			{
				HttpWebRequest httpWebRequest = this.CreateRequest(resourceUri);
				if (!getJSON)
				{
					httpWebRequest.Accept = "application/xhtml+xml,application/xml;charset=UTF-8";
				}
				httpWebRequest.Method = "GET";
				this.FireOnExecutingWebRequestEvent(new RestApiClientWebRequestEventArgs(httpWebRequest));
				response = (HttpWebResponse)httpWebRequest.GetResponse();
			});
			return response;
		}

		// Token: 0x0600FC44 RID: 64580 RVA: 0x006350A4 File Offset: 0x006332A4
		public async Task<HttpWebResponse> GetAsync(Uri resourceUri)
		{
			HttpWebResponse response = null;
			await this.RunWithRetryAsync(async delegate
			{
				HttpWebRequest request = this.CreateRequest(resourceUri);
				request.Method = "GET";
				this.FireOnExecutingWebRequestEvent(new RestApiClientWebRequestEventArgs(request));
				response = (HttpWebResponse)(await request.GetResponseAsync());
			});
			return response;
		}

		// Token: 0x0600FC45 RID: 64581 RVA: 0x006350F4 File Offset: 0x006332F4
		public T Get<T>(Uri resourceUri) where T : class
		{
			T t;
			using (HttpWebResponse httpWebResponse = this.Get(resourceUri))
			{
				t = RestApiClientUtility.ReadObjectFromResponse<T>(httpWebResponse);
			}
			return t;
		}

		// Token: 0x0600FC46 RID: 64582 RVA: 0x00635244 File Offset: 0x00633444
		public async Task<T> GetAsync<T>(Uri resourceUri) where T : class
		{
			T t;
			using (HttpWebResponse response = await this.GetAsync(resourceUri))
			{
				t = RestApiClientUtility.ReadObjectFromResponse<T>(response);
			}
			return t;
		}

		// Token: 0x0600FC47 RID: 64583 RVA: 0x006353BC File Offset: 0x006335BC
		public HttpWebResponse Post(Uri resourceUri, string data, string httpMethod = null, bool postTunneling = true, string matchCondition = null)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			HttpWebResponse response = null;
			this.RunWithRetry(delegate
			{
				HttpWebRequest httpWebRequest = this.CreateRequest(resourceUri);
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
				this.FireOnExecutingWebRequestEvent(new RestApiClientWebRequestEventArgs(httpWebRequest));
				if (!string.IsNullOrEmpty(data))
				{
					byte[] bytes = Encoding.UTF8.GetBytes(data);
					httpWebRequest.ContentLength = (long)bytes.Length;
					using (Stream requestStream = httpWebRequest.GetRequestStream())
					{
						requestStream.Write(bytes, 0, bytes.Length);
						goto IL_00F0;
					}
				}
				httpWebRequest.ContentLength = 0L;
				IL_00F0:
				response = (HttpWebResponse)httpWebRequest.GetResponse();
			});
			return response;
		}

		// Token: 0x0600FC48 RID: 64584 RVA: 0x006358A4 File Offset: 0x00633AA4
		public async Task<HttpWebResponse> PostAsync(Uri resourceUri, string data, string httpMethod = null)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			HttpWebResponse response = null;
			await this.RunWithRetryAsync(async delegate
			{
				HttpWebRequest request = this.CreateRequest(resourceUri);
				request.Method = "POST";
				request.ContentType = "application/json;charset=UTF-8";
				if (!string.IsNullOrEmpty(httpMethod))
				{
					request.Headers.Add("X-HTTP-Method", httpMethod);
				}
				this.FireOnExecutingWebRequestEvent(new RestApiClientWebRequestEventArgs(request));
				if (!string.IsNullOrEmpty(data))
				{
					byte[] bytes = Encoding.UTF8.GetBytes(data);
					request.ContentLength = (long)bytes.Length;
					using (Stream requestStream = await request.GetRequestStreamAsync())
					{
						requestStream.Write(bytes, 0, bytes.Length);
						goto IL_019D;
					}
				}
				request.ContentLength = 0L;
				IL_019D:
				response = (HttpWebResponse)(await request.GetResponseAsync());
			});
			return response;
		}

		// Token: 0x0600FC49 RID: 64585 RVA: 0x00635904 File Offset: 0x00633B04
		public HttpWebResponse Post<T>(Uri resourceUri, T dataObject, string httpMethod = null, bool postTunneling = true, string matchCondition = null)
		{
			HttpWebResponse httpWebResponse;
			using (new MemoryStream())
			{
				if (dataObject == null)
				{
					throw new ArgumentNullException("dataObject");
				}
				string text = JsonConvert.SerializeObject(dataObject);
				httpWebResponse = this.Post(resourceUri, text, httpMethod, postTunneling, matchCondition);
			}
			return httpWebResponse;
		}

		// Token: 0x0600FC4A RID: 64586 RVA: 0x00635AB4 File Offset: 0x00633CB4
		public async Task<HttpWebResponse> PostAsync<T>(Uri resourceUri, T dataObject, string httpMethod = null)
		{
			HttpWebResponse httpWebResponse;
			using (new MemoryStream())
			{
				if (dataObject == null)
				{
					throw new ArgumentNullException("dataObject");
				}
				string data = JsonConvert.SerializeObject(dataObject);
				httpWebResponse = await this.PostAsync(resourceUri, data, httpMethod);
			}
			return httpWebResponse;
		}

		// Token: 0x0600FC4B RID: 64587 RVA: 0x00635B14 File Offset: 0x00633D14
		public TResult Post<TResult, TPayload>(Uri resourceUri, TPayload dataObject, string httpMethod = null) where TResult : class
		{
			TResult tresult;
			using (HttpWebResponse httpWebResponse = this.Post<TPayload>(resourceUri, dataObject, httpMethod, true, null))
			{
				tresult = RestApiClientUtility.ReadObjectFromResponse<TResult>(httpWebResponse);
			}
			return tresult;
		}

		// Token: 0x0600FC4C RID: 64588 RVA: 0x00635C74 File Offset: 0x00633E74
		public async Task<TResult> PostAsync<TResult, TPayload>(Uri resourceUri, TPayload dataObject, string httpMethod = null) where TResult : class
		{
			TResult tresult;
			using (HttpWebResponse response = await this.PostAsync<TPayload>(resourceUri, dataObject, httpMethod))
			{
				tresult = RestApiClientUtility.ReadObjectFromResponse<TResult>(response);
			}
			return tresult;
		}

		// Token: 0x17004D88 RID: 19848
		// (get) Token: 0x0600FC4D RID: 64589 RVA: 0x00635CD2 File Offset: 0x00633ED2
		// (set) Token: 0x0600FC4E RID: 64590 RVA: 0x00635CDA File Offset: 0x00633EDA
		public int RetryCount
		{
			get
			{
				return this.retryCount;
			}
			set
			{
				this.retryCount = value;
			}
		}

		// Token: 0x17004D89 RID: 19849
		// (get) Token: 0x0600FC4F RID: 64591 RVA: 0x00635CE3 File Offset: 0x00633EE3
		// (set) Token: 0x0600FC50 RID: 64592 RVA: 0x00635CEB File Offset: 0x00633EEB
		public int InitialRetryIntervalInSecond
		{
			get
			{
				return this.initialRetryIntervalInSecond;
			}
			set
			{
				this.initialRetryIntervalInSecond = value;
			}
		}

		// Token: 0x17004D8A RID: 19850
		// (get) Token: 0x0600FC51 RID: 64593 RVA: 0x00635CF4 File Offset: 0x00633EF4
		// (set) Token: 0x0600FC52 RID: 64594 RVA: 0x00635CFC File Offset: 0x00633EFC
		public ICredentials Credentials { get; set; }

		// Token: 0x0600FC53 RID: 64595 RVA: 0x00635D08 File Offset: 0x00633F08
		internal static string GetWebResponseText(HttpWebResponse webResponse)
		{
			string text;
			using (Stream responseStream = webResponse.GetResponseStream())
			{
				if (responseStream == null)
				{
					throw new ArgumentNullException("responseStream");
				}
				using (StreamReader streamReader = new StreamReader(responseStream, Encoding.UTF8))
				{
					text = streamReader.ReadToEnd();
				}
			}
			return text;
		}

		// Token: 0x0600FC54 RID: 64596 RVA: 0x00635D74 File Offset: 0x00633F74
		private HttpWebRequest CreateRequest(Uri uri)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(uri);
			httpWebRequest.Credentials = this.Credentials;
			httpWebRequest.Accept = "application/json; odata=nometadata";
			return httpWebRequest;
		}

		// Token: 0x0600FC55 RID: 64597 RVA: 0x00635FD0 File Offset: 0x006341D0
		private async Task RunWithRetryAsync(Func<Task> codeToRun)
		{
			int runCount = 0;
			int sleepIntervalInSecond = this.initialRetryIntervalInSecond;
			while (runCount < this.RetryCount)
			{
				try
				{
					await codeToRun();
					break;
				}
				catch (Exception ex)
				{
					runCount++;
					if (runCount >= this.RetryCount || !RestApiClient.IsTransient(ex))
					{
						this.FireOnExceptionEvent(new RestApiClientExceptionEventArgs(ex));
						throw;
					}
					this.FireOnRetryingWebRequestEvent(new RestApiClientExceptionEventArgs(ex));
				}
				await Task.Delay(sleepIntervalInSecond * 1000);
				if (sleepIntervalInSecond * 2 < 1800000)
				{
					sleepIntervalInSecond *= 2;
				}
			}
		}

		// Token: 0x0600FC56 RID: 64598 RVA: 0x00636020 File Offset: 0x00634220
		private void RunWithRetry(Action codeToRun)
		{
			int i = 0;
			int num = this.initialRetryIntervalInSecond;
			while (i < this.RetryCount)
			{
				try
				{
					codeToRun();
					break;
				}
				catch (Exception ex)
				{
					i++;
					if (i >= this.RetryCount || !RestApiClient.IsTransient(ex))
					{
						this.FireOnExceptionEvent(new RestApiClientExceptionEventArgs(ex));
						throw;
					}
					this.FireOnRetryingWebRequestEvent(new RestApiClientExceptionEventArgs(ex));
				}
				Thread.Sleep(num * 1000);
				if (num * 2 < 1800000)
				{
					num *= 2;
				}
			}
		}

		// Token: 0x0600FC57 RID: 64599 RVA: 0x006360A8 File Offset: 0x006342A8
		private static bool IsTransient(Exception ex)
		{
			WebException ex2 = ex as WebException;
			if (ex2 != null)
			{
				if (ex2.Status == WebExceptionStatus.ConnectionClosed || ex2.Status == WebExceptionStatus.Timeout || ex2.Status == WebExceptionStatus.RequestCanceled)
				{
					return true;
				}
				HttpWebResponse httpWebResponse = ex2.Response as HttpWebResponse;
				if (httpWebResponse == null || (httpWebResponse.StatusCode != HttpStatusCode.BadRequest && httpWebResponse.StatusCode != HttpStatusCode.NotFound && httpWebResponse.StatusCode != HttpStatusCode.Forbidden))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600FC58 RID: 64600 RVA: 0x00636118 File Offset: 0x00634318
		private void FireOnExecutingWebRequestEvent(RestApiClientWebRequestEventArgs args)
		{
			EventHandler<RestApiClientWebRequestEventArgs> onExecutingWebRequest = this.OnExecutingWebRequest;
			if (onExecutingWebRequest != null)
			{
				onExecutingWebRequest(this, args);
			}
		}

		// Token: 0x0600FC59 RID: 64601 RVA: 0x00636138 File Offset: 0x00634338
		private void FireOnRetryingWebRequestEvent(RestApiClientExceptionEventArgs args)
		{
			EventHandler<RestApiClientExceptionEventArgs> onRetryingWebRequest = this.OnRetryingWebRequest;
			if (onRetryingWebRequest != null)
			{
				onRetryingWebRequest(this, args);
			}
		}

		// Token: 0x0600FC5A RID: 64602 RVA: 0x00636158 File Offset: 0x00634358
		private void FireOnExceptionEvent(RestApiClientExceptionEventArgs args)
		{
			EventHandler<RestApiClientExceptionEventArgs> onException = this.OnException;
			if (onException != null)
			{
				onException(this, args);
			}
		}

		// Token: 0x04009B8D RID: 39821
		private const string HeaderAccept = "application/json; odata=nometadata";

		// Token: 0x04009B8E RID: 39822
		private const string HeaderContentType = "application/json;charset=UTF-8";

		// Token: 0x04009B8F RID: 39823
		private const string HeaderContentTypeXml = "application/xhtml+xml,application/xml;charset=UTF-8";

		// Token: 0x04009B90 RID: 39824
		private const string HeaderXHttpMethod = "X-HTTP-Method";

		// Token: 0x04009B91 RID: 39825
		private const string HeaderIfMatch = "IF-MATCH";

		// Token: 0x04009B92 RID: 39826
		private int retryCount = 3;

		// Token: 0x04009B93 RID: 39827
		private int initialRetryIntervalInSecond = 2;
	}
}
