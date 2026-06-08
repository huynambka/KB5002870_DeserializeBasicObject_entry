using System;
using System.Web.UI;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ServiceWorkerPage : UnsecuredLayoutsPageBase
{
	private const string ServiceWorkerAllowedHeaderName = "Service-Worker-Allowed";

	private const string ServiceWorkerRootScope = "/";

	private void Reject()
	{
		((Page)this).Response.Clear();
		((Page)this).Response.ClearContent();
		((Page)this).Response.Flush();
		((Page)this).Response.End();
	}

	protected override void OnLoad(EventArgs e)
	{
		((Page)this).Response.ContentType = "text/javascript";
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexServiceWorker))
		{
			Reject();
			return;
		}
		((Page)this).Response.AddHeader("Service-Worker-Allowed", "/");
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
	}
}
