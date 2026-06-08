using System.Web.Http;
using Microsoft.OData.Edm;

namespace System.Web.OData.Builder;

public class NavigationLinkBuilder
{
	public Func<ResourceContext, IEdmNavigationProperty, Uri> Factory { get; private set; }

	public bool FollowsConventions { get; private set; }

	public NavigationLinkBuilder(Func<ResourceContext, IEdmNavigationProperty, Uri> navigationLinkFactory, bool followsConventions)
	{
		if (navigationLinkFactory == null)
		{
			throw Error.ArgumentNull("navigationLinkFactory");
		}
		Factory = navigationLinkFactory;
		FollowsConventions = followsConventions;
	}
}
