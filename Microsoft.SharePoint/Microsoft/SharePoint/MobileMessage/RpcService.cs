using System;
using System.Collections.Generic;
using System.Net;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001582 RID: 5506
	internal class RpcService : OmsRpcSoapProtocol, IXmsService
	{
		// Token: 0x170044C9 RID: 17609
		// (get) Token: 0x0600E153 RID: 57683 RVA: 0x0058D262 File Offset: 0x0058B462
		// (set) Token: 0x0600E154 RID: 57684 RVA: 0x0058D26A File Offset: 0x0058B46A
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

		// Token: 0x170044CA RID: 17610
		// (get) Token: 0x0600E155 RID: 57685 RVA: 0x0058D273 File Offset: 0x0058B473
		// (set) Token: 0x0600E156 RID: 57686 RVA: 0x0058D27B File Offset: 0x0058B47B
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

		// Token: 0x170044CB RID: 17611
		// (get) Token: 0x0600E157 RID: 57687 RVA: 0x0058D284 File Offset: 0x0058B484
		public Dictionary<string, string> CustomHttpHeaders
		{
			get
			{
				return this.m_CustomHttpHeaders;
			}
		}

		// Token: 0x0600E158 RID: 57688 RVA: 0x0058D28C File Offset: 0x0058B48C
		public RpcService(string serviceUrl)
		{
			if (string.IsNullOrEmpty(serviceUrl))
			{
				throw new ArgumentException("Could not construct RpcWebServiceProxy with empty URL!");
			}
			base.Url = serviceUrl;
			base.UseDefaultCredentials = true;
			base.AllowAutoRedirect = true;
		}

		// Token: 0x0600E159 RID: 57689 RVA: 0x0058D2C8 File Offset: 0x0058B4C8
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

		// Token: 0x0600E15A RID: 57690 RVA: 0x0058D390 File Offset: 0x0058B590
		string IXmsService.GetServiceInfo()
		{
			string result = null;
			SecurityContext.RunAsProcess(delegate
			{
				result = this.GetServiceInfo();
			});
			return result;
		}

		// Token: 0x0600E15B RID: 57691 RVA: 0x0058D3EC File Offset: 0x0058B5EC
		string IXmsService.GetUserInfo(string xmsUser)
		{
			string result = null;
			SecurityContext.RunAsProcess(delegate
			{
				result = this.GetUserInfo(xmsUser);
			});
			return result;
		}

		// Token: 0x0600E15C RID: 57692 RVA: 0x0058D44C File Offset: 0x0058B64C
		string IXmsService.DeliverXms(string xmsData)
		{
			string result = null;
			SecurityContext.RunAsProcess(delegate
			{
				result = this.DeliverXms(xmsData);
			});
			return result;
		}

		// Token: 0x0600E15D RID: 57693 RVA: 0x0058D4AC File Offset: 0x0058B6AC
		string IXmsService.DeliverXmsBatch(string packageXml)
		{
			string result = null;
			SecurityContext.RunAsProcess(delegate
			{
				result = this.DeliverXmsBatch(packageXml);
			});
			return result;
		}

		// Token: 0x0600E15E RID: 57694 RVA: 0x0058D518 File Offset: 0x0058B718
		IAsyncResult IXmsService.BeginDeliverXmsBatch(string packageXml, AsyncCallback callback, object asyncState)
		{
			IAsyncResult result = null;
			SecurityContext.RunAsProcess(delegate
			{
				result = this.BeginDeliverXmsBatch(packageXml, callback, asyncState);
			});
			return result;
		}

		// Token: 0x0600E15F RID: 57695 RVA: 0x0058D588 File Offset: 0x0058B788
		string IXmsService.EndDeliverXmsBatch(IAsyncResult asyncResult)
		{
			string result = null;
			SecurityContext.RunAsProcess(delegate
			{
				result = this.EndDeliverXmsBatch(asyncResult);
			});
			return result;
		}

		// Token: 0x04008D8B RID: 36235
		private string m_RawCookies;

		// Token: 0x04008D8C RID: 36236
		private Dictionary<string, string> m_CustomHttpHeaders = new Dictionary<string, string>();
	}
}
