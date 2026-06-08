using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class DynamicPathSegment : ODataPathSegment
{
	public override IEdmType EdmType => base.TargetEdmType;

	public DynamicPathSegment(string identifier)
	{
		ExceptionUtils.CheckArgumentNotNull(identifier, "identifier");
		base.Identifier = identifier;
		base.TargetEdmType = null;
		base.TargetKind = RequestTargetKind.Dynamic;
		base.SingleResult = true;
	}

	public DynamicPathSegment(string identifier, IEdmType edmType, IEdmNavigationSource navigationSource, bool singleResult)
	{
		ExceptionUtils.CheckArgumentNotNull(identifier, "identifier");
		base.Identifier = identifier;
		base.TargetEdmType = edmType;
		base.SingleResult = singleResult;
		base.TargetKind = edmType?.GetTargetKindFromType() ?? RequestTargetKind.Dynamic;
		base.TargetEdmNavigationSource = navigationSource;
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
		if (other is DynamicPathSegment dynamicPathSegment && dynamicPathSegment.Identifier == base.Identifier && dynamicPathSegment.EdmType == EdmType && dynamicPathSegment.TargetEdmNavigationSource == base.TargetEdmNavigationSource)
		{
			return dynamicPathSegment.SingleResult == base.SingleResult;
		}
		return false;
	}
}
