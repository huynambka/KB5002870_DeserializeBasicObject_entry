using System.Web.Http;

namespace System.Web.OData.Builder;

public class OperationLinkBuilder
{
	private Func<ResourceContext, Uri> _linkFactory;

	private readonly Func<ResourceSetContext, Uri> _feedLinkFactory;

	internal Func<ResourceContext, Uri> LinkFactory => _linkFactory;

	internal Func<ResourceSetContext, Uri> FeedLinkFactory => _feedLinkFactory;

	public bool FollowsConventions { get; private set; }

	public OperationLinkBuilder(Func<ResourceContext, Uri> linkFactory, bool followsConventions)
	{
		if (linkFactory == null)
		{
			throw Error.ArgumentNull("linkFactory");
		}
		_linkFactory = linkFactory;
		FollowsConventions = followsConventions;
	}

	public OperationLinkBuilder(Func<ResourceSetContext, Uri> linkFactory, bool followsConventions)
	{
		if (linkFactory == null)
		{
			throw Error.ArgumentNull("linkFactory");
		}
		_feedLinkFactory = linkFactory;
		FollowsConventions = followsConventions;
	}

	public virtual Uri BuildLink(ResourceContext context)
	{
		if (_linkFactory == null)
		{
			return null;
		}
		return _linkFactory(context);
	}

	public virtual Uri BuildLink(ResourceSetContext context)
	{
		if (_feedLinkFactory == null)
		{
			return null;
		}
		return _feedLinkFactory(context);
	}
}
