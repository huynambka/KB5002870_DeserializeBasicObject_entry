using System.Web.Http;
using System.Web.OData.Properties;

namespace System.Web.OData.Builder;

public class FunctionConfiguration : OperationConfiguration
{
	public override OperationKind Kind => OperationKind.Function;

	public new bool IsComposable
	{
		get
		{
			return base.IsComposable;
		}
		set
		{
			base.IsComposable = value;
		}
	}

	public override bool IsSideEffecting => false;

	public bool SupportedInFilter { get; set; }

	public bool SupportedInOrderBy { get; set; }

	public bool IncludeInServiceDocument { get; set; }

	internal FunctionConfiguration(ODataModelBuilder builder, string name)
		: base(builder, name)
	{
		IncludeInServiceDocument = true;
	}

	public FunctionConfiguration HasFunctionLink(Func<ResourceContext, Uri> functionLinkFactory, bool followsConventions)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		if (functionLinkFactory == null)
		{
			throw new ArgumentNullException("functionLinkFactory");
		}
		if (!IsBindable || (int)BindingParameter.TypeConfiguration.Kind != 2)
		{
			throw Error.InvalidOperation(SRResources.HasFunctionLinkRequiresBindToEntity, base.Name);
		}
		base.OperationLinkBuilder = new OperationLinkBuilder(functionLinkFactory, followsConventions);
		base.FollowsConventions = followsConventions;
		return this;
	}

	public Func<ResourceContext, Uri> GetFunctionLink()
	{
		if (base.OperationLinkBuilder == null)
		{
			return null;
		}
		return base.OperationLinkBuilder.LinkFactory;
	}

	public FunctionConfiguration HasFeedFunctionLink(Func<ResourceSetContext, Uri> functionLinkFactory, bool followsConventions)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		if (functionLinkFactory == null)
		{
			throw new ArgumentNullException("functionLinkFactory");
		}
		if (!IsBindable || (int)BindingParameter.TypeConfiguration.Kind != 4 || (int)((CollectionTypeConfiguration)BindingParameter.TypeConfiguration).ElementType.Kind != 2)
		{
			throw Error.InvalidOperation(SRResources.HasFunctionLinkRequiresBindToCollectionOfEntity, base.Name);
		}
		base.OperationLinkBuilder = new OperationLinkBuilder(functionLinkFactory, followsConventions);
		base.FollowsConventions = followsConventions;
		return this;
	}

	public Func<ResourceSetContext, Uri> GetFeedFunctionLink()
	{
		if (base.OperationLinkBuilder == null)
		{
			return null;
		}
		return base.OperationLinkBuilder.FeedLinkFactory;
	}

	public FunctionConfiguration ReturnsFromEntitySet<TEntityType>(string entitySetName) where TEntityType : class
	{
		ReturnsFromEntitySetImplementation<TEntityType>(entitySetName);
		return this;
	}

	public FunctionConfiguration ReturnsCollectionFromEntitySet<TElementEntityType>(string entitySetName) where TElementEntityType : class
	{
		ReturnsCollectionFromEntitySetImplementation<TElementEntityType>(entitySetName);
		return this;
	}

	public FunctionConfiguration Returns(Type clrReturnType)
	{
		if (clrReturnType == null)
		{
			throw Error.ArgumentNull("clrReturnType");
		}
		ReturnsImplementation(clrReturnType);
		return this;
	}

	public FunctionConfiguration Returns<TReturnType>()
	{
		return Returns(typeof(TReturnType));
	}

	public FunctionConfiguration ReturnsCollection<TReturnElementType>()
	{
		ReturnsCollectionImplementation<TReturnElementType>();
		return this;
	}

	public FunctionConfiguration SetBindingParameter(string name, IEdmTypeConfiguration bindingParameterType)
	{
		SetBindingParameterImplementation(name, bindingParameterType);
		return this;
	}

	public FunctionConfiguration ReturnsEntityViaEntitySetPath<TEntityType>(string entitySetPath) where TEntityType : class
	{
		if (string.IsNullOrEmpty(entitySetPath))
		{
			throw new ArgumentNullException("entitySetPath");
		}
		ReturnsEntityViaEntitySetPathImplementation<TEntityType>(entitySetPath.Split('/'));
		return this;
	}

	public FunctionConfiguration ReturnsEntityViaEntitySetPath<TEntityType>(params string[] entitySetPath) where TEntityType : class
	{
		ReturnsEntityViaEntitySetPathImplementation<TEntityType>(entitySetPath);
		return this;
	}

	public FunctionConfiguration ReturnsCollectionViaEntitySetPath<TElementEntityType>(string entitySetPath) where TElementEntityType : class
	{
		if (string.IsNullOrEmpty(entitySetPath))
		{
			throw new ArgumentNullException("entitySetPath");
		}
		ReturnsCollectionViaEntitySetPathImplementation<TElementEntityType>(entitySetPath.Split('/'));
		return this;
	}

	public FunctionConfiguration ReturnsCollectionViaEntitySetPath<TElementEntityType>(params string[] entitySetPath) where TElementEntityType : class
	{
		ReturnsCollectionViaEntitySetPathImplementation<TElementEntityType>(entitySetPath);
		return this;
	}
}
