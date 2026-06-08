using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Query.Ims.Http;

internal class ServiceContextScopeFactory : IServiceContextScopeFactory
{
	public IDisposable GetServiceContextScope(SPServiceContext context)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		return (IDisposable)new SPServiceContextScope(context);
	}
}
