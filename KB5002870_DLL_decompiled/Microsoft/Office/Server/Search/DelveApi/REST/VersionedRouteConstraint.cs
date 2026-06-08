using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Web.Http;
using System.Web.Http.Routing;
using Microsoft.Office.Server.Search.DelveApi.Utils;

namespace Microsoft.Office.Server.Search.DelveApi.REST;

public class VersionedRouteConstraint : IHttpRouteConstraint
{
	private static readonly Regex VersionPattern = MiddleTierUtils.CreateCompiledRegex("^[v|V]\\d+$");

	private static readonly Regex OnlyNumbersPattern = MiddleTierUtils.CreateCompiledRegex("[^\\d]");

	public bool Match(HttpRequestMessage request, IHttpRoute route, string parameterName, IDictionary<string, object> values, HttpRouteDirection routeDirection)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (values.ContainsKey("version"))
		{
			if (!(values["version"] is string input) || !VersionPattern.IsMatch(input))
			{
				return false;
			}
			string s = OnlyNumbersPattern.Replace(input, string.Empty);
			if (!int.TryParse(s, out var result))
			{
				HttpResponseMessage httpResponseMessage = request.CreateExceptionResponseMessage(HttpStatusCode.BadRequest, "Incorrect API version format", DelveApiErrorCode.IncorrectApiVersionFormat);
				throw new HttpResponseException(httpResponseMessage);
			}
			if (result < 1 || result > 1)
			{
				HttpResponseMessage httpResponseMessage2 = request.CreateExceptionResponseMessage(HttpStatusCode.NotAcceptable, "Unsupported version requested.", DelveApiErrorCode.UnsupportedVersionRequested);
				throw new HttpResponseException(httpResponseMessage2);
			}
			values["version"] = result;
		}
		return true;
	}
}
