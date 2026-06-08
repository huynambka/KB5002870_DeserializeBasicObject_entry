namespace System.Web.Http.Routing.Constraints;

public class AlphaRouteConstraint : RegexRouteConstraint
{
	public AlphaRouteConstraint()
		: base("^[a-z]*$")
	{
	}
}
