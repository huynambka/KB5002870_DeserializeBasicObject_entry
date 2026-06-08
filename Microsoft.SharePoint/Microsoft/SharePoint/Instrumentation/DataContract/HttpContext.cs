using System;
using System.Runtime.Serialization;
using System.Web;

namespace Microsoft.SharePoint.Instrumentation.DataContract
{
	// Token: 0x02001BB2 RID: 7090
	[DataContract(Name = "HttpContext", Namespace = "System.Web")]
	internal class HttpContext
	{
		// Token: 0x060119C6 RID: 72134 RVA: 0x006D3237 File Offset: 0x006D1437
		public HttpContext()
		{
			this.Request = new HttpRequest();
			this.Response = new HttpResponse();
		}

		// Token: 0x060119C7 RID: 72135 RVA: 0x006D3258 File Offset: 0x006D1458
		public HttpContext(HttpContext httpContext)
		{
			if (httpContext != null)
			{
				this.Request = new HttpRequest(httpContext.Request);
				this.Response = new HttpResponse(httpContext.Response);
				return;
			}
			this.Request = new HttpRequest();
			this.Response = new HttpResponse();
		}

		// Token: 0x17005628 RID: 22056
		// (get) Token: 0x060119C8 RID: 72136 RVA: 0x006D32A7 File Offset: 0x006D14A7
		// (set) Token: 0x060119C9 RID: 72137 RVA: 0x006D32AF File Offset: 0x006D14AF
		[DataMember(Name = "Request")]
		public HttpRequest Request { get; set; }

		// Token: 0x17005629 RID: 22057
		// (get) Token: 0x060119CA RID: 72138 RVA: 0x006D32B8 File Offset: 0x006D14B8
		// (set) Token: 0x060119CB RID: 72139 RVA: 0x006D32C0 File Offset: 0x006D14C0
		[DataMember(Name = "Response")]
		public HttpResponse Response { get; set; }
	}
}
