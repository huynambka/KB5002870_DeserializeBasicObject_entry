using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class TypeSegment : ODataPathSegment
{
	private readonly IEdmType edmType;

	private readonly IEdmNavigationSource navigationSource;

	public override IEdmType EdmType => edmType;

	public IEdmNavigationSource NavigationSource => navigationSource;

	public TypeSegment(IEdmType actualType, IEdmNavigationSource navigationSource)
		: this(actualType, (IEdmType)((navigationSource == null) ? ((object)actualType) : ((object)ExtensionMethods.EntityType(navigationSource))), navigationSource)
	{
	}

	public TypeSegment(IEdmType actualType, IEdmType expectedType, IEdmNavigationSource navigationSource)
	{
		ExceptionUtils.CheckArgumentNotNull<IEdmType>(actualType, "actualType");
		ExceptionUtils.CheckArgumentNotNull<IEdmType>(expectedType, "expectedType");
		edmType = actualType;
		this.navigationSource = navigationSource;
		base.TargetEdmType = expectedType;
		base.TargetEdmNavigationSource = navigationSource;
		if (navigationSource != null)
		{
			ExceptionUtil.ThrowIfTypesUnrelated(actualType, expectedType, "TypeSegments");
		}
	}

	public override T TranslateWith<T>(PathSegmentTranslator<T> translator)
	{
		ExceptionUtils.CheckArgumentNotNull(translator, "translator");
		return translator.Translate(this);
	}

	public override void HandleWith(PathSegmentHandler handler)
	{
		ExceptionUtils.CheckArgumentNotNull(handler, "handler");
		handler.Handle(this);
	}

	internal override bool Equals(ODataPathSegment other)
	{
		ExceptionUtils.CheckArgumentNotNull(other, "other");
		if (other is TypeSegment typeSegment)
		{
			return typeSegment.EdmType == EdmType;
		}
		return false;
	}
}
