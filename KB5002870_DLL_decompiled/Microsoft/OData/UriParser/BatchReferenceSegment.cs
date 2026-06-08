using System.Diagnostics.CodeAnalysis;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class BatchReferenceSegment : ODataPathSegment
{
	private readonly IEdmType edmType;

	private readonly IEdmEntitySetBase entitySet;

	private readonly string contentId;

	public override IEdmType EdmType => edmType;

	public IEdmEntitySetBase EntitySet => entitySet;

	public string ContentId => contentId;

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "Rule only applies to ODataLib Serialization code.")]
	public BatchReferenceSegment(string contentId, IEdmType edmType, IEdmEntitySetBase entitySet)
	{
		ExceptionUtils.CheckArgumentNotNull<IEdmType>(edmType, "resultingType");
		ExceptionUtils.CheckArgumentNotNull(contentId, "contentId");
		if (!ODataPathParser.ContentIdRegex.IsMatch(contentId))
		{
			throw new ODataException(Strings.BatchReferenceSegment_InvalidContentID(contentId));
		}
		this.edmType = edmType;
		this.entitySet = entitySet;
		this.contentId = contentId;
		base.Identifier = ContentId;
		base.TargetEdmType = edmType;
		base.TargetEdmNavigationSource = (IEdmNavigationSource)(object)EntitySet;
		base.SingleResult = true;
		base.TargetKind = RequestTargetKind.Resource;
		if (entitySet != null)
		{
			ExceptionUtil.ThrowIfTypesUnrelated(edmType, (IEdmType)(object)ExtensionMethods.EntityType((IEdmNavigationSource)(object)entitySet), "BatchReferenceSegments");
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
		if (other is BatchReferenceSegment batchReferenceSegment && batchReferenceSegment.EdmType == edmType && batchReferenceSegment.EntitySet == entitySet)
		{
			return batchReferenceSegment.ContentId == contentId;
		}
		return false;
	}
}
