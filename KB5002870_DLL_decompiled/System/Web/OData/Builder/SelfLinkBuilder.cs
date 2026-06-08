using System.Web.Http;

namespace System.Web.OData.Builder;

public class SelfLinkBuilder<T>
{
	public Func<ResourceContext, T> Factory { get; private set; }

	public bool FollowsConventions { get; private set; }

	public SelfLinkBuilder(Func<ResourceContext, T> linkFactory, bool followsConventions)
	{
		if (linkFactory == null)
		{
			throw Error.ArgumentNull("linkFactory");
		}
		Factory = linkFactory;
		FollowsConventions = followsConventions;
	}
}
