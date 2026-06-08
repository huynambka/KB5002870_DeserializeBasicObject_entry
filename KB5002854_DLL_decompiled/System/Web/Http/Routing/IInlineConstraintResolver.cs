namespace System.Web.Http.Routing;

public interface IInlineConstraintResolver
{
	IHttpRouteConstraint ResolveConstraint(string inlineConstraint);
}
