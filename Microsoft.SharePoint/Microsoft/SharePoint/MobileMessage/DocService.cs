using System;
using System.Collections.Generic;
using System.Net;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001580 RID: 5504
	internal class DocService : OmsDocSoapProtocol, IXmsService
	{
		// Token: 0x170044C6 RID: 17606
		// (get) Token: 0x0600E124 RID: 57636 RVA: 0x0058C91E File Offset: 0x0058AB1E
		// (set) Token: 0x0600E125 RID: 57637 RVA: 0x0058C926 File Offset: 0x0058AB26
		public string ServiceUrl
		{
			get
			{
				return base.Url;
			}
			set
			{
				base.Url = value;
			}
		}

		// Token: 0x170044C7 RID: 17607
		// (get) Token: 0x0600E126 RID: 57638 RVA: 0x0058C92F File Offset: 0x0058AB2F
		// (set) Token: 0x0600E127 RID: 57639 RVA: 0x0058C937 File Offset: 0x0058AB37
		public string RawCookies
		{
			get
			{
				return this.m_RawCookies;
			}
			set
			{
				this.m_RawCookies = value;
			}
		}

		// Token: 0x170044C8 RID: 17608
		// (get) Token: 0x0600E128 RID: 57640 RVA: 0x0058C940 File Offset: 0x0058AB40
		public Dictionary<string, string> CustomHttpHeaders
		{
			get
			{
				return this.m_CustomHttpHeaders;
			}
		}

		// Token: 0x0600E129 RID: 57641 RVA: 0x0058C948 File Offset: 0x0058AB48
		public DocService(string serviceUrl)
		{
			if (string.IsNullOrEmpty(serviceUrl))
			{
				throw new ArgumentException("Could not construct DocWebServiceProxy with empty URL!");
			}
			base.Url = serviceUrl;
			base.UseDefaultCredentials = true;
			base.AllowAutoRedirect = true;
		}

		// Token: 0x0600E12A RID: 57642 RVA: 0x0058C984 File Offset: 0x0058AB84
		protected override WebRequest GetWebRequest(Uri uri)
		{
			HttpWebRequest httpWebRequest = base.GetWebRequest(uri) as HttpWebRequest;
			if (httpWebRequest == null)
			{
				return base.GetWebRequest(uri);
			}
			foreach (KeyValuePair<string, string> keyValuePair in this.CustomHttpHeaders)
			{
				httpWebRequest.Headers.Add(keyValuePair.Key, keyValuePair.Value);
			}
			if (!string.IsNullOrEmpty(this.RawCookies))
			{
				OmsSoapProtocolUtility omsSoapProtocolUtility = new OmsSoapProtocolUtility();
				omsSoapProtocolUtility.AddCookiesToHttpHeader(httpWebRequest, this.RawCookies);
			}
			httpWebRequest.ConnectionGroupName = "OmsSoapProtocol";
			return httpWebRequest;
		}

		// Token: 0x0600E12B RID: 57643 RVA: 0x0058CA4C File Offset: 0x0058AC4C
		string IXmsService.GetServiceInfo()
		{
			string result = null;
			SecurityContext.RunAsProcess(delegate
			{
				result = this.GetServiceInfo();
			});
			return result;
		}

		// Token: 0x0600E12C RID: 57644 RVA: 0x0058CAA8 File Offset: 0x0058ACA8
		string IXmsService.GetUserInfo(string xmsUser)
		{
			string result = null;
			SecurityContext.RunAsProcess(delegate
			{
				result = this.GetUserInfo(xmsUser);
			});
			return result;
		}

		// Token: 0x0600E12D RID: 57645 RVA: 0x0058CB08 File Offset: 0x0058AD08
		string IXmsService.DeliverXms(string xmsData)
		{
			string result = null;
			SecurityContext.RunAsProcess(delegate
			{
				result = this.DeliverXms(xmsData);
			});
			return result;
		}

		// Token: 0x0600E12E RID: 57646 RVA: 0x0058CB68 File Offset: 0x0058AD68
		string IXmsService.DeliverXmsBatch(string packageXml)
		{
			string result = null;
			SecurityContext.RunAsProcess(delegate
			{
				result = this.DeliverXmsBatch(packageXml);
			});
			return result;
		}

		// Token: 0x0600E12F RID: 57647 RVA: 0x0058CBD4 File Offset: 0x0058ADD4
		IAsyncResult IXmsService.BeginDeliverXmsBatch(string packageXml, AsyncCallback callback, object asyncState)
		{
			IAsyncResult result = null;
			SecurityContext.RunAsProcess(delegate
			{
				result = this.BeginDeliverXmsBatch(packageXml, callback, asyncState);
			});
			return result;
		}

		// Token: 0x0600E130 RID: 57648 RVA: 0x0058CC44 File Offset: 0x0058AE44
		string IXmsService.EndDeliverXmsBatch(IAsyncResult asyncResult)
		{
			string result = null;
			SecurityContext.RunAsProcess(delegate
			{
				result = this.EndDeliverXmsBatch(asyncResult);
			});
			return result;
		}

		// Token: 0x04008D81 RID: 36225
		private string m_RawCookies;

		// Token: 0x04008D82 RID: 36226
		private Dictionary<string, string> m_CustomHttpHeaders = new Dictionary<string, string>();
	}
}
