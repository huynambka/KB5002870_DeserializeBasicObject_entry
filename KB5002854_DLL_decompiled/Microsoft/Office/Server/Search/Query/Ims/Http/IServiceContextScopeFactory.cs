using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Query.Ims.Http;

internal interface IServiceContextScopeFactory
{
	IDisposable GetServiceContextScope(SPServiceContext context);
}
