using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class ValueSegment : ODataPathSegment
{
	private readonly IEdmType edmType;

	public override IEdmType EdmType => edmType;

	public ValueSegment(IEdmType previousType)
	{
		base.Identifier = "$value";
		base.SingleResult = true;
		if (previousType is IEdmCollectionType)
		{
			throw new ODataException(Strings.PathParser_CannotUseValueOnCollection);
		}
		if (previousType is IEdmEntityType)
		{
			edmType = ((IEdmTypeReference)EdmCoreModel.Instance.GetStream(false)).Definition;
		}
		else
		{
			edmType = previousType;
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
		if (other is ValueSegment valueSegment)
		{
			return valueSegment.EdmType == edmType;
		}
		return false;
	}
}
