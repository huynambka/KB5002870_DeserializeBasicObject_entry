using System;
using System.IO;
using System.Threading.Tasks;
using System.Web;

namespace Microsoft.Office.Web.Common;

public abstract class BaseTemplateServiceRequestor
{
	public bool EnableRequestLogging { get; private set; }

	public string SessionId { get; private set; }

	public string BlankTemplateRootPath { get; set; }

	protected BaseTemplateServiceRequestor(HttpContextBase context)
	{
		EnableRequestLogging = context != null && AApplication.GetLogHostRequestsFromContext(context.ApplicationInstance.Context);
		SessionId = ((context != null) ? AApplication.GetUserSessionIdFromContext(context.ApplicationInstance.Context) : null);
	}

	protected BaseTemplateServiceRequestor(bool enableRequestLogging, string sessionId)
	{
		EnableRequestLogging = enableRequestLogging;
		SessionId = sessionId;
	}

	public virtual string GetTemplateServiceBaseUrl()
	{
		throw new NotImplementedException();
	}

	public virtual string GetAddinTemplateServiceBaseUrl()
	{
		throw new NotImplementedException();
	}

	public virtual async Task<MemoryStream> OpenResponseStreamFromUrlAsync(string url, string accept, string userAgent, int timeoutInMs, HttpRequestPerfTrackers perfTrackers, string operationName, Guid correlationGuid)
	{
		return await Task<MemoryStream>.Factory.StartNew(delegate
		{
			throw new NotImplementedException();
		});
	}
}
