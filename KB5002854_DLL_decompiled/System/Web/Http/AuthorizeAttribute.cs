using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Principal;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using System.Web.Http.Properties;

namespace System.Web.Http;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = true)]
public class AuthorizeAttribute : AuthorizationFilterAttribute
{
	private static readonly string[] _emptyArray = new string[0];

	private readonly object _typeId = new object();

	private string _roles;

	private string[] _rolesSplit = _emptyArray;

	private string _users;

	private string[] _usersSplit = _emptyArray;

	public string Roles
	{
		get
		{
			return _roles ?? string.Empty;
		}
		set
		{
			_roles = value;
			_rolesSplit = SplitString(value);
		}
	}

	public override object TypeId => _typeId;

	public string Users
	{
		get
		{
			return _users ?? string.Empty;
		}
		set
		{
			_users = value;
			_usersSplit = SplitString(value);
		}
	}

	protected virtual bool IsAuthorized(HttpActionContext actionContext)
	{
		if (actionContext == null)
		{
			throw Error.ArgumentNull("actionContext");
		}
		IPrincipal principal = actionContext.ControllerContext.RequestContext.Principal;
		if (principal == null || principal.Identity == null || !principal.Identity.IsAuthenticated)
		{
			return false;
		}
		if (_usersSplit.Length > 0 && !_usersSplit.Contains(principal.Identity.Name, StringComparer.OrdinalIgnoreCase))
		{
			return false;
		}
		if (_rolesSplit.Length > 0 && !_rolesSplit.Any(principal.IsInRole))
		{
			return false;
		}
		return true;
	}

	public override void OnAuthorization(HttpActionContext actionContext)
	{
		if (actionContext == null)
		{
			throw Error.ArgumentNull("actionContext");
		}
		if (!SkipAuthorization(actionContext) && !IsAuthorized(actionContext))
		{
			HandleUnauthorizedRequest(actionContext);
		}
	}

	protected virtual void HandleUnauthorizedRequest(HttpActionContext actionContext)
	{
		if (actionContext == null)
		{
			throw Error.ArgumentNull("actionContext");
		}
		actionContext.Response = actionContext.ControllerContext.Request.CreateErrorResponse(HttpStatusCode.Unauthorized, SRResources.RequestNotAuthorized);
	}

	private static bool SkipAuthorization(HttpActionContext actionContext)
	{
		if (!actionContext.ActionDescriptor.GetCustomAttributes<AllowAnonymousAttribute>().Any())
		{
			return actionContext.ControllerContext.ControllerDescriptor.GetCustomAttributes<AllowAnonymousAttribute>().Any();
		}
		return true;
	}

	internal static string[] SplitString(string original)
	{
		if (string.IsNullOrEmpty(original))
		{
			return _emptyArray;
		}
		IEnumerable<string> source = from piece in original.Split(',')
			let trimmed = piece.Trim()
			where !string.IsNullOrEmpty(trimmed)
			select trimmed;
		return source.ToArray();
	}
}
