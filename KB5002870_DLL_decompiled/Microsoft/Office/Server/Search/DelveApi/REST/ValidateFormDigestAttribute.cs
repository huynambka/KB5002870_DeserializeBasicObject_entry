using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.DelveApi.REST;

public sealed class ValidateFormDigestAttribute : FilterAttribute, IAuthorizationFilter, IFilter
{
	public Task<HttpResponseMessage> ExecuteAuthorizationFilterAsync(HttpActionContext actionContext, CancellationToken cancellationToken, Func<Task<HttpResponseMessage>> continuation)
	{
		//IL_000b: Expected O, but got Unknown
		bool flag = false;
		try
		{
			flag = SPUtility.ValidateFormDigest();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(8422939u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Form digest validation failed: {0}", ((Exception)(object)ex2).Message);
			flag = false;
		}
		if (!flag)
		{
			throw new MiddleTierBadRequestException(DelveApiErrorCode.FormDigestMissingOrInvalid, "The security validation for this request is invalid.");
		}
		return continuation();
	}
}
