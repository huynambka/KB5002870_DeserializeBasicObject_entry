using System.Collections.Generic;
using System.Web.Http;
using System.Web.OData.Properties;

namespace System.Web.OData.Builder;

public class ActionConfiguration : OperationConfiguration
{
	public override OperationKind Kind => OperationKind.Action;

	public override bool IsSideEffecting => true;

	internal ActionConfiguration(ODataModelBuilder builder, string name)
		: base(builder, name)
	{
	}

	public ActionConfiguration HasActionLink(Func<ResourceContext, Uri> actionLinkFactory, bool followsConventions)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		if (actionLinkFactory == null)
		{
			throw new ArgumentNullException("actionLinkFactory");
		}
		if (!IsBindable || (int)BindingParameter.TypeConfiguration.Kind != 2)
		{
			throw Error.InvalidOperation(SRResources.HasActionLinkRequiresBindToEntity, base.Name);
		}
		base.OperationLinkBuilder = new OperationLinkBuilder(actionLinkFactory, followsConventions);
		base.FollowsConventions = followsConventions;
		return this;
	}

	public Func<ResourceContext, Uri> GetActionLink()
	{
		if (base.OperationLinkBuilder == null)
		{
			return null;
		}
		return base.OperationLinkBuilder.LinkFactory;
	}

	public ActionConfiguration HasFeedActionLink(Func<ResourceSetContext, Uri> actionLinkFactory, bool followsConventions)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		if (actionLinkFactory == null)
		{
			throw new ArgumentNullException("actionLinkFactory");
		}
		if (!IsBindable || (int)BindingParameter.TypeConfiguration.Kind != 4 || (int)((CollectionTypeConfiguration)BindingParameter.TypeConfiguration).ElementType.Kind != 2)
		{
			throw Error.InvalidOperation(SRResources.HasActionLinkRequiresBindToCollectionOfEntity, base.Name);
		}
		base.OperationLinkBuilder = new OperationLinkBuilder(actionLinkFactory, followsConventions);
		base.FollowsConventions = followsConventions;
		return this;
	}

	public Func<ResourceSetContext, Uri> GetFeedActionLink()
	{
		if (base.OperationLinkBuilder == null)
		{
			return null;
		}
		return base.OperationLinkBuilder.FeedLinkFactory;
	}

	public ActionConfiguration ReturnsFromEntitySet<TEntityType>(string entitySetName) where TEntityType : class
	{
		ReturnsFromEntitySetImplementation<TEntityType>(entitySetName);
		return this;
	}

	public ActionConfiguration ReturnsFromEntitySet<TEntityType>(EntitySetConfiguration<TEntityType> entitySetConfiguration) where TEntityType : class
	{
		if (entitySetConfiguration == null)
		{
			throw Error.ArgumentNull("entitySetConfiguration");
		}
		base.NavigationSource = entitySetConfiguration.EntitySet;
		base.ReturnType = base.ModelBuilder.GetTypeConfigurationOrNull(typeof(TEntityType));
		return this;
	}

	public ActionConfiguration ReturnsCollectionFromEntitySet<TElementEntityType>(string entitySetName) where TElementEntityType : class
	{
		ReturnsCollectionFromEntitySetImplementation<TElementEntityType>(entitySetName);
		return this;
	}

	public ActionConfiguration ReturnsCollectionFromEntitySet<TElementEntityType>(EntitySetConfiguration<TElementEntityType> entitySetConfiguration) where TElementEntityType : class
	{
		if (entitySetConfiguration == null)
		{
			throw Error.ArgumentNull("entitySetConfiguration");
		}
		Type typeFromHandle = typeof(IEnumerable<TElementEntityType>);
		base.NavigationSource = entitySetConfiguration.EntitySet;
		IEdmTypeConfiguration typeConfigurationOrNull = base.ModelBuilder.GetTypeConfigurationOrNull(typeof(TElementEntityType));
		base.ReturnType = new CollectionTypeConfiguration(typeConfigurationOrNull, typeFromHandle);
		return this;
	}

	public ActionConfiguration Returns(Type clrReturnType)
	{
		if (clrReturnType == null)
		{
			throw Error.ArgumentNull("clrReturnType");
		}
		IEdmTypeConfiguration typeConfigurationOrNull = base.ModelBuilder.GetTypeConfigurationOrNull(clrReturnType);
		if (typeConfigurationOrNull is EntityTypeConfiguration)
		{
			throw Error.InvalidOperation(SRResources.ReturnEntityWithoutEntitySet, typeConfigurationOrNull.FullName);
		}
		ReturnsImplementation(clrReturnType);
		return this;
	}

	public ActionConfiguration Returns<TReturnType>()
	{
		Type typeFromHandle = typeof(TReturnType);
		return Returns(typeFromHandle);
	}

	public ActionConfiguration ReturnsCollection<TReturnElementType>()
	{
		Type typeFromHandle = typeof(TReturnElementType);
		IEdmTypeConfiguration typeConfigurationOrNull = base.ModelBuilder.GetTypeConfigurationOrNull(typeFromHandle);
		if (typeConfigurationOrNull is EntityTypeConfiguration)
		{
			throw Error.InvalidOperation(SRResources.ReturnEntityCollectionWithoutEntitySet, typeConfigurationOrNull.FullName);
		}
		ReturnsCollectionImplementation<TReturnElementType>();
		return this;
	}

	public ActionConfiguration SetBindingParameter(string name, IEdmTypeConfiguration bindingParameterType)
	{
		SetBindingParameterImplementation(name, bindingParameterType);
		return this;
	}

	public ActionConfiguration ReturnsEntityViaEntitySetPath<TEntityType>(string entitySetPath) where TEntityType : class
	{
		if (string.IsNullOrEmpty(entitySetPath))
		{
			throw new ArgumentNullException("entitySetPath");
		}
		ReturnsEntityViaEntitySetPathImplementation<TEntityType>(entitySetPath.Split('/'));
		return this;
	}

	public ActionConfiguration ReturnsEntityViaEntitySetPath<TEntityType>(params string[] entitySetPath) where TEntityType : class
	{
		ReturnsEntityViaEntitySetPathImplementation<TEntityType>(entitySetPath);
		return this;
	}

	public ActionConfiguration ReturnsCollectionViaEntitySetPath<TElementEntityType>(string entitySetPath) where TElementEntityType : class
	{
		if (string.IsNullOrEmpty(entitySetPath))
		{
			throw new ArgumentNullException("entitySetPath");
		}
		ReturnsCollectionViaEntitySetPathImplementation<TElementEntityType>(entitySetPath.Split('/'));
		return this;
	}

	public ActionConfiguration ReturnsCollectionViaEntitySetPath<TElementEntityType>(params string[] entitySetPath) where TElementEntityType : class
	{
		ReturnsCollectionViaEntitySetPathImplementation<TElementEntityType>(entitySetPath);
		return this;
	}
}
