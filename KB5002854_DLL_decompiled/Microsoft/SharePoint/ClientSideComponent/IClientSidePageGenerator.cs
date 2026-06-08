using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;

namespace Microsoft.SharePoint.ClientSideComponent;

public interface IClientSidePageGenerator
{
	void Initialize(Guid appComponentId = default(Guid), IEnumerable<Guid> componentIds = null, HttpResponse response = null, IClientSideDevCookie devCookie = null);

	[Obsolete("Use Render(HtmlTextWriter writer)")]
	string GetHtmlDocument();

	void GetPrefetchedData(HttpResponse response);

	[Obsolete("Use Render(HtmlTextWriter writer)")]
	void Render(HttpResponse response);

	void Render(HtmlTextWriter writer);

	void RenderScript(HtmlTextWriter writer, bool redirectOnError = false);

	void RenderJson();
}
