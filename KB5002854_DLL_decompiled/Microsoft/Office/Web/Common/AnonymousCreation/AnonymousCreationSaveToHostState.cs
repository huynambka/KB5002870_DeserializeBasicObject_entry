using System;
using System.IO;
using System.Web;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Common.AnonymousCreation;

[CLSCompliant(true)]
public class AnonymousCreationSaveToHostState
{
	public HttpContextBase HttpContext { get; private set; }

	public bool WroteResponse { get; set; }

	public BaseUser BaseUser { get; set; }

	public AnonymousCreationSaveToHostRequest Request { get; set; }

	public Guid SessionId { get; set; }

	public BaseDocument BaseDocument { get; set; }

	public MemoryStream FileStream { get; set; }

	public string RedirectUrl { get; set; }

	public AnonymousCreationSaveToHostState(HttpContextBase httpContext)
	{
		HttpContext = httpContext;
	}
}
