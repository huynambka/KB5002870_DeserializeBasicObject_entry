using System.Diagnostics.CodeAnalysis;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class CountSegment : ODataPathSegment
{
	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "CountSegment is immutable")]
	public static readonly CountSegment Instance = new CountSegment();

	public override IEdmType EdmType => ((IEdmTypeReference)EdmCoreModel.Instance.GetInt32(false)).Definition;

	private CountSegment()
	{
		base.Identifier = "$count";
		base.SingleResult = true;
		base.TargetKind = RequestTargetKind.PrimitiveValue;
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
		return other is CountSegment;
	}
}
