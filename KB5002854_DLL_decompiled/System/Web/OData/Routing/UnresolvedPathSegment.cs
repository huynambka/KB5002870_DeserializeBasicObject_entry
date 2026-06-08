using System.Web.Http;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing;

public class UnresolvedPathSegment : ODataPathSegment
{
	public virtual string SegmentKind => "unresolved";

	public string SegmentValue { get; private set; }

	public override IEdmType EdmType => null;

	public UnresolvedPathSegment(string segmentValue)
	{
		if (segmentValue == null)
		{
			throw Error.ArgumentNull("segmentValue");
		}
		SegmentValue = segmentValue;
	}

	public override string ToString()
	{
		return SegmentValue;
	}

	public override T TranslateWith<T>(PathSegmentTranslator<T> translator)
	{
		if (typeof(T) == typeof(string))
		{
			return (T)(object)SegmentValue;
		}
		return default(T);
	}

	public override void HandleWith(PathSegmentHandler handler)
	{
	}
}
