using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class NavigationPropertyLinkSegment : ODataPathSegment
{
	private readonly IEdmNavigationProperty navigationProperty;

	public IEdmNavigationProperty NavigationProperty => navigationProperty;

	public IEdmNavigationSource NavigationSource => base.TargetEdmNavigationSource;

	public override IEdmType EdmType => ((IEdmProperty)navigationProperty).Type.Definition;

	public NavigationPropertyLinkSegment(IEdmNavigationProperty navigationProperty, IEdmNavigationSource navigationSource)
	{
		ExceptionUtils.CheckArgumentNotNull<IEdmNavigationProperty>(navigationProperty, "navigationProperty");
		this.navigationProperty = navigationProperty;
		base.TargetEdmNavigationSource = navigationSource;
		base.Identifier = ((IEdmNamedElement)navigationProperty).Name;
		base.TargetEdmType = ((IEdmProperty)navigationProperty).Type.Definition;
		base.SingleResult = !EdmTypeSemantics.IsCollection(((IEdmProperty)navigationProperty).Type);
		base.TargetKind = RequestTargetKind.Resource;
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
		if (other is NavigationPropertyLinkSegment navigationPropertyLinkSegment)
		{
			return navigationPropertyLinkSegment.NavigationProperty == navigationProperty;
		}
		return false;
	}
}
