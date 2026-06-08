using System;
using System.Threading.Tasks;
using Microsoft.OneDrive.Utilities;
using Microsoft.Owin;

namespace Microsoft.Vroom.Application.Middleware;

internal class VroomVersionHeaderMiddleware : OwinMiddleware
{
	private readonly string version;

	public VroomVersionHeaderMiddleware(OwinMiddleware next, string version)
		: base(next)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)version, "version");
		this.version = version;
	}

	public override async Task Invoke(IOwinContext context)
	{
		if (((OwinMiddleware)this).Next != null)
		{
			await ((OwinMiddleware)this).Next.Invoke(context);
		}
		try
		{
			context.Response.Headers["X-VroomVersion"] = version;
		}
		catch (Exception)
		{
		}
	}
}
