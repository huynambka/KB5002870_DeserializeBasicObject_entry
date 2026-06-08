using System;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001A5E RID: 6750
	internal class SPEdgeHeaderContext
	{
		// Token: 0x06010EC1 RID: 69313 RVA: 0x0068D9F7 File Offset: 0x0068BBF7
		public SPEdgeHeaderContext()
		{
			this._context = HttpContext.Current;
		}

		// Token: 0x06010EC2 RID: 69314 RVA: 0x0068DA0A File Offset: 0x0068BC0A
		public SPEdgeHeaderContext(HttpContext thisContext)
		{
			this._context = thisContext;
		}

		// Token: 0x06010EC3 RID: 69315 RVA: 0x0068DA19 File Offset: 0x0068BC19
		internal string GetRequestHeader(string headerName)
		{
			if (this._context != null)
			{
				return this._context.Request.Headers[headerName];
			}
			return null;
		}

		// Token: 0x06010EC4 RID: 69316 RVA: 0x0068DA3B File Offset: 0x0068BC3B
		internal Uri GetRequestUrl()
		{
			if (this._context != null)
			{
				return this._context.Request.Url;
			}
			return null;
		}

		// Token: 0x06010EC5 RID: 69317 RVA: 0x0068DA58 File Offset: 0x0068BC58
		internal string GetResponseHeader(string headerName)
		{
			try
			{
				if (this._context != null)
				{
					return this._context.Response.Headers[headerName];
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20256030U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Error getting header {0}. Exception:{1}", new object[] { headerName, ex });
			}
			return null;
		}

		// Token: 0x06010EC6 RID: 69318 RVA: 0x0068DAC4 File Offset: 0x0068BCC4
		internal void AddResponseHeader(string headerName, string stringValue)
		{
			try
			{
				if (this._context != null)
				{
					this._context.Response.AddHeader(headerName, stringValue);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20256031U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Error getting header {0}. value {1}. Exception:{2}", new object[] { headerName, stringValue, ex });
			}
		}

		// Token: 0x0400AD72 RID: 44402
		private readonly HttpContext _context;
	}
}
