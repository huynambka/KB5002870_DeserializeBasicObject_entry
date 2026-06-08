using System.Diagnostics.CodeAnalysis;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class MetadataSegment : ODataPathSegment
{
	[SuppressMessage("Microsoft.Security", "CA2104:DoNotDeclareReadOnlyMutableReferenceTypes", Justification = "MetadataSegment is immutable")]
	public static readonly MetadataSegment Instance = new MetadataSegment();

	public override IEdmType EdmType => null;

	private MetadataSegment()
	{
		base.Identifier = "$metadata";
		base.TargetKind = RequestTargetKind.Metadata;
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
		return other is MetadataSegment;
	}
}
