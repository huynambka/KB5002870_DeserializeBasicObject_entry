using System.Collections.Generic;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal class ODataPathInfo
{
	private readonly IEdmType targetEdmType;

	private readonly IEdmNavigationSource targetNavigationSource;

	private readonly IEnumerable<ODataPathSegment> segments;

	public IEdmType TargetEdmType => targetEdmType;

	public IEdmNavigationSource TargetNavigationSource => targetNavigationSource;

	public IEnumerable<ODataPathSegment> Segments => segments;

	public IEdmStructuredType TargetStructuredType => (IEdmStructuredType)targetEdmType;

	public ODataPathInfo(ODataPath odataPath)
	{
		ODataPathSegment oDataPathSegment = odataPath.LastSegment;
		ODataPathSegment oDataPathSegment2 = null;
		IEnumerator<ODataPathSegment> enumerator = odataPath.GetEnumerator();
		int num = 0;
		while (++num < odataPath.Count && enumerator.MoveNext())
		{
		}
		oDataPathSegment2 = enumerator.Current;
		if (oDataPathSegment != null)
		{
			if (oDataPathSegment is KeySegment || oDataPathSegment is CountSegment)
			{
				oDataPathSegment = oDataPathSegment2;
			}
			targetNavigationSource = oDataPathSegment.TargetEdmNavigationSource;
			targetEdmType = oDataPathSegment.TargetEdmType;
			if (targetEdmType != null)
			{
				IEdmType obj = targetEdmType;
				IEdmCollectionType val = (IEdmCollectionType)(object)((obj is IEdmCollectionType) ? obj : null);
				if (val != null)
				{
					targetEdmType = val.ElementType.Definition;
				}
			}
		}
		segments = odataPath;
	}

	public ODataPathInfo(IEdmType targetEdmType, IEdmNavigationSource targetNavigationSource)
	{
		this.targetEdmType = targetEdmType;
		this.targetNavigationSource = targetNavigationSource;
		segments = new List<ODataPathSegment>();
	}
}
