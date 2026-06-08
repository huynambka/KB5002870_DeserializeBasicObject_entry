using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Web.Http;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing;

[ODataPathParameterBinding]
public class ODataPath
{
	private readonly ReadOnlyCollection<ODataPathSegment> _segments;

	private readonly IEdmType _edmType;

	private readonly IEdmNavigationSource _navigationSource;

	private readonly string _pathTemplate;

	private readonly string _pathLiteral;

	public IEdmType EdmType => _edmType;

	public IEdmNavigationSource NavigationSource => _navigationSource;

	public ReadOnlyCollection<ODataPathSegment> Segments => _segments;

	public virtual string PathTemplate => _pathTemplate;

	internal ODataPath ODLPath { get; set; }

	public ODataPath(params ODataPathSegment[] segments)
		: this((IEnumerable<ODataPathSegment>)segments)
	{
	}

	public ODataPath(IEnumerable<ODataPathSegment> segments)
	{
		if (segments == null)
		{
			throw Error.ArgumentNull("segments");
		}
		IList<ODataPathSegment> list = (segments as IList<ODataPathSegment>) ?? segments.ToList();
		_edmType = (list.Any() ? list.Last().EdmType : null);
		_segments = new ReadOnlyCollection<ODataPathSegment>(list);
		ODataPathSegmentHandler oDataPathSegmentHandler = new ODataPathSegmentHandler();
		foreach (ODataPathSegment item in list)
		{
			if (item is UnresolvedPathSegment segment)
			{
				oDataPathSegmentHandler.Handle(segment);
			}
			else
			{
				item.HandleWith((PathSegmentHandler)(object)oDataPathSegmentHandler);
			}
		}
		_navigationSource = oDataPathSegmentHandler.NavigationSource;
		_pathTemplate = oDataPathSegmentHandler.PathTemplate;
		_pathLiteral = oDataPathSegmentHandler.PathLiteral;
	}

	public override string ToString()
	{
		return _pathLiteral;
	}
}
