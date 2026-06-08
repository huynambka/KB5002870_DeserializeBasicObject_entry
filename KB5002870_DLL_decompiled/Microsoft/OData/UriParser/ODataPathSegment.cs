using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public abstract class ODataPathSegment
{
	public abstract IEdmType EdmType { get; }

	public string Identifier { get; set; }

	internal bool SingleResult { get; set; }

	internal IEdmNavigationSource TargetEdmNavigationSource { get; set; }

	internal IEdmType TargetEdmType { get; set; }

	internal RequestTargetKind TargetKind { get; set; }

	internal ODataPathSegment(ODataPathSegment other)
	{
		CopyValuesFrom(other);
	}

	protected ODataPathSegment()
	{
	}

	public abstract T TranslateWith<T>(PathSegmentTranslator<T> translator);

	public abstract void HandleWith(PathSegmentHandler handler);

	internal virtual bool Equals(ODataPathSegment other)
	{
		return object.ReferenceEquals(this, other);
	}

	internal void CopyValuesFrom(ODataPathSegment other)
	{
		Identifier = other.Identifier;
		SingleResult = other.SingleResult;
		TargetEdmNavigationSource = other.TargetEdmNavigationSource;
		TargetKind = other.TargetKind;
		TargetEdmType = other.TargetEdmType;
	}
}
