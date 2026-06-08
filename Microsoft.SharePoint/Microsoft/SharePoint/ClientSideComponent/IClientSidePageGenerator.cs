using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200104C RID: 4172
	public interface IClientSidePageGenerator
	{
		// Token: 0x0600A939 RID: 43321
		void Initialize(Guid appComponentId = default(Guid), IEnumerable<Guid> componentIds = null, HttpResponse response = null, IClientSideDevCookie devCookie = null);

		// Token: 0x0600A93A RID: 43322
		[Obsolete("Use Render(HtmlTextWriter writer)")]
		string GetHtmlDocument();

		// Token: 0x0600A93B RID: 43323
		void GetPrefetchedData(HttpResponse response);

		// Token: 0x0600A93C RID: 43324
		[Obsolete("Use Render(HtmlTextWriter writer)")]
		void Render(HttpResponse response);

		// Token: 0x0600A93D RID: 43325
		void Render(HtmlTextWriter writer);

		// Token: 0x0600A93E RID: 43326
		void RenderScript(HtmlTextWriter writer, bool redirectOnError = false);

		// Token: 0x0600A93F RID: 43327
		void RenderJson();
	}
}
