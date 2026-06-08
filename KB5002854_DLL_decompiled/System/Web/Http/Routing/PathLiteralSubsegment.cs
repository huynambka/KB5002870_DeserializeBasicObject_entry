namespace System.Web.Http.Routing;

internal sealed class PathLiteralSubsegment : PathSubsegment
{
	public string Literal { get; private set; }

	public PathLiteralSubsegment(string literal)
	{
		Literal = literal;
	}
}
