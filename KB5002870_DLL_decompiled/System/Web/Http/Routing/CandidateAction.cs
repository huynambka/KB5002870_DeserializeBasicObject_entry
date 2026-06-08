using System.Diagnostics;
using System.Globalization;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http.Routing;

[DebuggerDisplay("{DebuggerToString()}")]
internal class CandidateAction
{
	public HttpActionDescriptor ActionDescriptor { get; set; }

	public int Order { get; set; }

	public decimal Precedence { get; set; }

	public bool MatchName(string actionName)
	{
		return string.Equals(ActionDescriptor.ActionName, actionName, StringComparison.OrdinalIgnoreCase);
	}

	public bool MatchVerb(HttpMethod method)
	{
		return ActionDescriptor.SupportedHttpMethods.Contains(method);
	}

	internal string DebuggerToString()
	{
		return string.Format(CultureInfo.CurrentCulture, "{0}, Order={1}, Prec={2}", new object[3] { ActionDescriptor.ActionName, Order, Precedence });
	}
}
