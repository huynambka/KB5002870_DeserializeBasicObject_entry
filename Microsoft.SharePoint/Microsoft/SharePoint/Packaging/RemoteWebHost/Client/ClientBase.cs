using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Packaging.RemoteWebHost.Client
{
	// Token: 0x02000D13 RID: 3347
	internal class ClientBase
	{
		// Token: 0x06008EDD RID: 36573 RVA: 0x003E241B File Offset: 0x003E061B
		public ClientBase(Uri serviceAddress, X509Certificate2 cert)
		{
			this.ServiceAddress = serviceAddress;
			this.ServiceCertificate = cert;
		}

		// Token: 0x06008EDE RID: 36574 RVA: 0x003E2431 File Offset: 0x003E0631
		public ClientBase(Uri serviceAddress, string username, string password)
		{
			this.ServiceAddress = serviceAddress;
			this.UserName = username;
			this.Password = password;
		}

		// Token: 0x17002ACE RID: 10958
		// (get) Token: 0x06008EDF RID: 36575 RVA: 0x003E244E File Offset: 0x003E064E
		// (set) Token: 0x06008EE0 RID: 36576 RVA: 0x003E2456 File Offset: 0x003E0656
		private protected Uri ServiceAddress { protected get; private set; }

		// Token: 0x17002ACF RID: 10959
		// (get) Token: 0x06008EE1 RID: 36577 RVA: 0x003E245F File Offset: 0x003E065F
		// (set) Token: 0x06008EE2 RID: 36578 RVA: 0x003E2467 File Offset: 0x003E0667
		private protected X509Certificate2 ServiceCertificate { protected get; private set; }

		// Token: 0x17002AD0 RID: 10960
		// (get) Token: 0x06008EE3 RID: 36579 RVA: 0x003E2470 File Offset: 0x003E0670
		// (set) Token: 0x06008EE4 RID: 36580 RVA: 0x003E2478 File Offset: 0x003E0678
		private protected string UserName { protected get; private set; }

		// Token: 0x17002AD1 RID: 10961
		// (get) Token: 0x06008EE5 RID: 36581 RVA: 0x003E2481 File Offset: 0x003E0681
		// (set) Token: 0x06008EE6 RID: 36582 RVA: 0x003E2489 File Offset: 0x003E0689
		private protected string Password { protected get; private set; }

		// Token: 0x17002AD2 RID: 10962
		// (get) Token: 0x06008EE7 RID: 36583 RVA: 0x003E2492 File Offset: 0x003E0692
		// (set) Token: 0x06008EE8 RID: 36584 RVA: 0x003E249A File Offset: 0x003E069A
		protected string VersionHeader { get; set; }

		// Token: 0x06008EE9 RID: 36585 RVA: 0x003E24A4 File Offset: 0x003E06A4
		protected T Get<T>(string pathAndQueryString)
		{
			ULS.SendTraceTag(0U, ClientBase.ULSCategory, ULSTraceLevel.Medium, "ClientBase.Get(): Sending GET request to {0}", new object[] { pathAndQueryString });
			HttpWebRequest httpWebRequest = this.CreateRequest(pathAndQueryString, "GET");
			return this.ProcessResponse<T>(httpWebRequest);
		}

		// Token: 0x06008EEA RID: 36586 RVA: 0x003E24E4 File Offset: 0x003E06E4
		protected T Post<T>(string pathAndQueryString, T data)
		{
			ULS.SendTraceTag(0U, ClientBase.ULSCategory, ULSTraceLevel.Medium, "ClientBase.Post<T>(): Sending POST request to {0}", new object[] { pathAndQueryString });
			HttpWebRequest httpWebRequest = this.CreateRequest(pathAndQueryString, "POST");
			ClientBase.WriteRequestStream<T>(httpWebRequest, data);
			return this.ProcessResponse<T>(httpWebRequest);
		}

		// Token: 0x06008EEB RID: 36587 RVA: 0x003E252C File Offset: 0x003E072C
		protected U Post<T, U>(string pathAndQueryString, T data)
		{
			ULS.SendTraceTag(0U, ClientBase.ULSCategory, ULSTraceLevel.Medium, "ClientBase.Post<T, U>(): Sending POST request to {0}", new object[] { pathAndQueryString });
			HttpWebRequest httpWebRequest = this.CreateRequest(pathAndQueryString, "POST");
			ClientBase.WriteRequestStream<T>(httpWebRequest, data);
			return this.ProcessResponse<U>(httpWebRequest);
		}

		// Token: 0x06008EEC RID: 36588 RVA: 0x003E2574 File Offset: 0x003E0774
		private T ProcessResponse<T>(HttpWebRequest request)
		{
			try
			{
				HttpWebResponse httpWebResponse = request.GetResponse() as HttpWebResponse;
				if (httpWebResponse != null)
				{
					using (httpWebResponse)
					{
						return ClientBase.ReadResponseStream<T>(httpWebResponse);
					}
				}
			}
			catch (WebException ex)
			{
				string text = ClientBase.LogException(ex);
				if (ex.Response != null)
				{
					ClientBase.ThrowOnUnExpectedStatusCode(ex.Response as HttpWebResponse, text, HttpStatusCode.OK);
				}
			}
			return default(T);
		}

		// Token: 0x06008EED RID: 36589 RVA: 0x003E25FC File Offset: 0x003E07FC
		protected void Put<T>(string pathAndQueryString, T data)
		{
			ULS.SendTraceTag(0U, ClientBase.ULSCategory, ULSTraceLevel.Medium, "ClientBase.Put(): Sending PUT request to {0}", new object[] { pathAndQueryString });
			HttpWebRequest httpWebRequest = this.CreateRequest(pathAndQueryString, "PUT");
			ClientBase.WriteRequestStream<T>(httpWebRequest, data);
			try
			{
				using (httpWebRequest.GetResponse())
				{
					ULS.SendTraceTag(0U, ClientBase.ULSCategory, ULSTraceLevel.Medium, "ClientBase: Put request successfully sent with query string {0}", new object[] { pathAndQueryString });
				}
			}
			catch (WebException ex)
			{
				string text = ClientBase.LogException(ex);
				if (ex.Response != null)
				{
					ClientBase.ThrowOnUnExpectedStatusCode(ex.Response as HttpWebResponse, text, HttpStatusCode.OK);
				}
			}
		}

		// Token: 0x06008EEE RID: 36590 RVA: 0x003E26B8 File Offset: 0x003E08B8
		protected void Delete(string pathAndQueryString)
		{
			ULS.SendTraceTag(0U, ClientBase.ULSCategory, ULSTraceLevel.Medium, "ClientBase.Dekete(): Sending Delete request to {0}", new object[] { pathAndQueryString });
			HttpWebRequest httpWebRequest = this.CreateRequest(pathAndQueryString, "DELETE");
			try
			{
				using (httpWebRequest.GetResponse())
				{
					ULS.SendTraceTag(0U, ClientBase.ULSCategory, ULSTraceLevel.Medium, "ClientBase: Deleted web site with query string {0}", new object[] { pathAndQueryString });
				}
			}
			catch (WebException ex)
			{
				string text = ClientBase.LogException(ex);
				if (ex.Response != null)
				{
					ClientBase.ThrowOnUnExpectedStatusCode(ex.Response as HttpWebResponse, text, HttpStatusCode.OK);
				}
			}
		}

		// Token: 0x06008EEF RID: 36591 RVA: 0x003E2774 File Offset: 0x003E0974
		private HttpWebRequest CreateRequest(string pathAndQuery, string verb)
		{
			ServicePointManager.ServerCertificateValidationCallback = (RemoteCertificateValidationCallback)Delegate.Combine(ServicePointManager.ServerCertificateValidationCallback, new RemoteCertificateValidationCallback((object param0, X509Certificate param1, X509Chain param2, SslPolicyErrors param3) => true));
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(this.ServiceAddress.ToString() + pathAndQuery);
			httpWebRequest.ContentType = "application/xml";
			httpWebRequest.Accept = "application/xml";
			httpWebRequest.Headers.Add("x-ms-request-id", ULS.CorrelationGetVisibleID().ToString());
			if (!string.IsNullOrEmpty(this.VersionHeader))
			{
				httpWebRequest.Headers.Add(this.VersionHeader);
			}
			if (this.ServiceCertificate != null)
			{
				httpWebRequest.ClientCertificates.Add(this.ServiceCertificate);
			}
			else
			{
				httpWebRequest.Credentials = new NetworkCredential(this.UserName, this.Password);
			}
			httpWebRequest.Method = verb;
			return httpWebRequest;
		}

		// Token: 0x06008EF0 RID: 36592 RVA: 0x003E2860 File Offset: 0x003E0A60
		private static void ThrowOnUnExpectedStatusCode(HttpWebResponse response, string responseMessage, HttpStatusCode expectedStatusCode)
		{
			if (response == null)
			{
				return;
			}
			if (response.StatusCode != expectedStatusCode)
			{
				ULS.SendTraceTag(2412941U, ClientBase.ULSCategory, ULSTraceLevel.High, "Encountered unexpected status code: {0}, was expecting : {1}", new object[] { response.StatusCode, expectedStatusCode });
				if (responseMessage == null)
				{
					Stream responseStream = response.GetResponseStream();
					if (responseStream.CanRead)
					{
						using (StreamReader streamReader = new StreamReader(responseStream))
						{
							responseMessage = streamReader.ReadToEnd();
						}
					}
				}
				AntaresDeploymentException ex = new AntaresDeploymentException(string.Format("Received Status Code {0} Status Message {1}", response.StatusCode, (responseMessage == null) ? string.Empty : responseMessage))
				{
					Recoverable = (response.StatusCode != HttpStatusCode.Conflict && response.StatusCode != HttpStatusCode.BadRequest && response.StatusCode != HttpStatusCode.NotFound)
				};
				if (!string.IsNullOrEmpty(responseMessage))
				{
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(responseMessage)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlTextReader.MoveToContent();
						if (xmlTextReader.ReadToDescendant("ExtendedCode"))
						{
							string text = xmlTextReader.ReadString();
							int num;
							if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
							{
								ex.ExtendedErrorCode = num;
							}
						}
					}
				}
				throw ex;
			}
		}

		// Token: 0x06008EF1 RID: 36593 RVA: 0x003E29C0 File Offset: 0x003E0BC0
		private static T ReadResponseStream<T>(HttpWebResponse response)
		{
			Stream responseStream;
			if (response.ContentLength == 0L || (responseStream = response.GetResponseStream()) == null)
			{
				return default(T);
			}
			T t;
			using (responseStream)
			{
				Type typeFromHandle = typeof(T);
				DataContractSerializer dataContractSerializer;
				if (!ClientBase.xmlSerializers.TryGetValue(typeFromHandle, out dataContractSerializer))
				{
					dataContractSerializer = new DataContractSerializer(typeFromHandle);
					ClientBase.xmlSerializers.TryAdd(typeFromHandle, dataContractSerializer);
				}
				t = (T)((object)dataContractSerializer.ReadObject(responseStream));
			}
			return t;
		}

		// Token: 0x06008EF2 RID: 36594 RVA: 0x003E2A4C File Offset: 0x003E0C4C
		private static void WriteRequestStream<T>(WebRequest request, T content)
		{
			if (content != null)
			{
				Type typeFromHandle = typeof(T);
				using (Stream requestStream = request.GetRequestStream())
				{
					DataContractSerializer dataContractSerializer;
					if (!ClientBase.xmlSerializers.TryGetValue(typeFromHandle, out dataContractSerializer))
					{
						dataContractSerializer = new DataContractSerializer(typeFromHandle);
						ClientBase.xmlSerializers.TryAdd(typeFromHandle, dataContractSerializer);
					}
					dataContractSerializer.WriteObject(requestStream, content);
					return;
				}
			}
			request.ContentLength = 0L;
		}

		// Token: 0x06008EF3 RID: 36595 RVA: 0x003E2AC8 File Offset: 0x003E0CC8
		internal static string LogException(Exception e)
		{
			string text = string.Empty;
			try
			{
				while (e != null)
				{
					WebException ex = e as WebException;
					if (ex != null && ex.Response != null)
					{
						using (Stream responseStream = ex.Response.GetResponseStream())
						{
							if (responseStream != null)
							{
								using (StreamReader streamReader = new StreamReader(responseStream))
								{
									text = streamReader.ReadToEnd();
									ULS.SendTraceTag(0U, ClientBase.ULSCategory, ULSTraceLevel.High, "ClientBase: WebException Caught:  {0}, {1}", new object[] { text, ex });
								}
							}
						}
					}
					e = e.InnerException;
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(0U, ClientBase.ULSCategory, ULSTraceLevel.High, "ClientBase: Exception caught trying to log WebException: {0}", new object[] { ex2.ToString() });
			}
			return text;
		}

		// Token: 0x04004FC6 RID: 20422
		private const string GetVerb = "GET";

		// Token: 0x04004FC7 RID: 20423
		private const string PostVerb = "POST";

		// Token: 0x04004FC8 RID: 20424
		private const string PutVerb = "PUT";

		// Token: 0x04004FC9 RID: 20425
		private const string DeleteVerb = "DELETE";

		// Token: 0x04004FCA RID: 20426
		private const string XmContentType = "application/xml";

		// Token: 0x04004FCB RID: 20427
		private const string RequestIdHeader = "x-ms-request-id";

		// Token: 0x04004FCC RID: 20428
		private static ConcurrentDictionary<Type, DataContractSerializer> xmlSerializers = new ConcurrentDictionary<Type, DataContractSerializer>();

		// Token: 0x04004FCD RID: 20429
		private static readonly ULSCatBase ULSCategory = ULSCat.msoulscat_WSS_AppDeployment;
	}
}
