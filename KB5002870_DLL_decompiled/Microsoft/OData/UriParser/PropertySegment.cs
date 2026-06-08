using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class PropertySegment : ODataPathSegment
{
	private readonly IEdmStructuralProperty property;

	public IEdmStructuralProperty Property => property;

	public override IEdmType EdmType => ((IEdmProperty)Property).Type.Definition;

	public PropertySegment(IEdmStructuralProperty property)
	{
		ExceptionUtils.CheckArgumentNotNull<IEdmStructuralProperty>(property, "property");
		this.property = property;
		base.Identifier = ((IEdmNamedElement)property).Name;
		base.TargetEdmType = ((IEdmProperty)property).Type.Definition;
		base.SingleResult = !EdmTypeSemantics.IsCollection(((IEdmProperty)property).Type);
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
		if (other is PropertySegment propertySegment)
		{
			return propertySegment.Property == Property;
		}
		return false;
	}
}
