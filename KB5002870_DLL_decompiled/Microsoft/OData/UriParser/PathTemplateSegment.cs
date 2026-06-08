using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class PathTemplateSegment : ODataPathSegment
{
	public string LiteralText { get; private set; }

	public override IEdmType EdmType => null;

	public PathTemplateSegment(string literalText)
	{
		LiteralText = literalText;
		base.Identifier = literalText;
		base.SingleResult = true;
		base.TargetKind = RequestTargetKind.Nothing;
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
}
