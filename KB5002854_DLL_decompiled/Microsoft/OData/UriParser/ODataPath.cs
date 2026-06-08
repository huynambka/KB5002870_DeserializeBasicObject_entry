using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Microsoft.OData.UriParser;

[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "ODataPathCollection just doesn't sound right")]
public class ODataPath : IEnumerable<ODataPathSegment>, IEnumerable
{
	private readonly IList<ODataPathSegment> segments;

	public ODataPathSegment FirstSegment
	{
		get
		{
			if (segments.Count != 0)
			{
				return segments[0];
			}
			return null;
		}
	}

	public ODataPathSegment LastSegment
	{
		get
		{
			if (segments.Count != 0)
			{
				return segments[segments.Count - 1];
			}
			return null;
		}
	}

	public int Count => segments.Count;

	public ODataPath(IEnumerable<ODataPathSegment> segments)
	{
		ExceptionUtils.CheckArgumentNotNull(segments, "segments");
		this.segments = segments.ToList();
		if (this.segments.Any((ODataPathSegment s) => s == null))
		{
			throw Error.ArgumentNull("segments");
		}
	}

	public ODataPath(params ODataPathSegment[] segments)
		: this((IEnumerable<ODataPathSegment>)segments)
	{
	}

	public IEnumerator<ODataPathSegment> GetEnumerator()
	{
		return segments.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "We would rather ship the PathSegmentTranslator so that its more extensible later")]
	public IEnumerable<T> WalkWith<T>(PathSegmentTranslator<T> translator)
	{
		return segments.Select((ODataPathSegment segment) => segment.TranslateWith(translator));
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "We would rather ship the PathSegmentHandler so that its more extensible later")]
	public void WalkWith(PathSegmentHandler handler)
	{
		foreach (ODataPathSegment segment in segments)
		{
			segment.HandleWith(handler);
		}
	}

	internal bool Equals(ODataPath other)
	{
		ExceptionUtils.CheckArgumentNotNull(other, "other");
		if (segments.Count != other.segments.Count)
		{
			return false;
		}
		return !segments.Where((ODataPathSegment t, int i) => !t.Equals(other.segments[i])).Any();
	}

	internal void Add(ODataPathSegment newSegment)
	{
		ExceptionUtils.CheckArgumentNotNull(newSegment, "newSegment");
		segments.Add(newSegment);
	}
}
