using System;
using System.Net.Http;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Application.Middleware;
using Microsoft.Vroom.Exceptions;
using Owin;

namespace Microsoft.Vroom.Application;

internal class VroomStartup : VroomStartupBase
{
	private readonly ISelma selma;

	public override string RoutePrefix => "_api/v2.1";

	public override string PathMatch => "/_vti_bin/client.svc/v2.1";

	public VroomStartup(ISelma selma)
		: base(selma)
	{
		this.selma = selma;
		FileServiceHelper.RegisterVroomExceptionConverter((Func<Exception, HttpResponseMessage>)VroomExceptionConverter.GetErrorResponseFromException);
	}

	protected override void AppConfiguration(IAppBuilder appBuilder)
	{
		AppBuilderUseExtensions.Use<InitializeSharePointMiddleware>(appBuilder, new object[1] { selma });
		AppBuilderUseExtensions.Use<InitializeVroomSPContextMiddleware>(appBuilder, new object[1] { selma });
		AppBuilderUseExtensions.Use<CacheControlMiddleware>(appBuilder, new object[1] { selma });
		AppBuilderUseExtensions.Use<VroomVersionHeaderMiddleware>(appBuilder, new object[1] { "2.1" });
	}
}
