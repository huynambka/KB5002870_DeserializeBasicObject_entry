using System.Web.Http;

namespace System.Web.OData.Builder;

public class EntitySetConfiguration : NavigationSourceConfiguration
{
	private Func<ResourceSetContext, Uri> _feedSelfLinkFactory;

	public EntitySetConfiguration()
	{
	}

	public EntitySetConfiguration(ODataModelBuilder modelBuilder, Type entityClrType, string name)
		: base(modelBuilder, entityClrType, name)
	{
	}

	public EntitySetConfiguration(ODataModelBuilder modelBuilder, EntityTypeConfiguration entityType, string name)
		: base(modelBuilder, entityType, name)
	{
	}

	public virtual NavigationSourceConfiguration HasFeedSelfLink(Func<ResourceSetContext, Uri> feedSelfLinkFactory)
	{
		_feedSelfLinkFactory = feedSelfLinkFactory;
		return this;
	}

	public virtual Func<ResourceSetContext, Uri> GetFeedSelfLink()
	{
		return _feedSelfLinkFactory;
	}
}
public class EntitySetConfiguration<TEntityType> : NavigationSourceConfiguration<TEntityType> where TEntityType : class
{
	internal EntitySetConfiguration EntitySet => (EntitySetConfiguration)base.Configuration;

	internal EntitySetConfiguration(ODataModelBuilder modelBuilder, string name)
		: base(modelBuilder, (NavigationSourceConfiguration)new EntitySetConfiguration(modelBuilder, typeof(TEntityType), name))
	{
	}

	internal EntitySetConfiguration(ODataModelBuilder modelBuilder, EntitySetConfiguration configuration)
		: base(modelBuilder, (NavigationSourceConfiguration)configuration)
	{
	}

	public virtual void HasFeedSelfLink(Func<ResourceSetContext, string> feedSelfLinkFactory)
	{
		if (feedSelfLinkFactory == null)
		{
			throw Error.ArgumentNull("feedSelfLinkFactory");
		}
		EntitySet.HasFeedSelfLink((ResourceSetContext feedContext) => new Uri(feedSelfLinkFactory(feedContext)));
	}

	public virtual void HasFeedSelfLink(Func<ResourceSetContext, Uri> feedSelfLinkFactory)
	{
		if (feedSelfLinkFactory == null)
		{
			throw Error.ArgumentNull("feedSelfLinkFactory");
		}
		EntitySet.HasFeedSelfLink(feedSelfLinkFactory);
	}
}
