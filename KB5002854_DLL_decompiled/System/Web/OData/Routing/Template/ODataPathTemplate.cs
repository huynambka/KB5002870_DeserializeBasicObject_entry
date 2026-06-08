using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Web.Http;

namespace System.Web.OData.Routing.Template;

public class ODataPathTemplate
{
	private ReadOnlyCollection<ODataPathSegmentTemplate> _segments;

	public ReadOnlyCollection<ODataPathSegmentTemplate> Segments => _segments;

	public ODataPathTemplate(params ODataPathSegmentTemplate[] segments)
		: this((IList<ODataPathSegmentTemplate>)segments)
	{
	}

	public ODataPathTemplate(IEnumerable<ODataPathSegmentTemplate> segments)
		: this(segments.AsList())
	{
	}

	public ODataPathTemplate(IList<ODataPathSegmentTemplate> segments)
	{
		if (segments == null)
		{
			throw Error.ArgumentNull("segments");
		}
		_segments = new ReadOnlyCollection<ODataPathSegmentTemplate>(segments);
	}

	public bool TryMatch(ODataPath path, IDictionary<string, object> values)
	{
		if (path.Segments.Count != Segments.Count)
		{
			return false;
		}
		for (int i = 0; i < Segments.Count; i++)
		{
			if (!Segments[i].TryMatch(path.Segments[i], values))
			{
				return false;
			}
		}
		return true;
	}
}
