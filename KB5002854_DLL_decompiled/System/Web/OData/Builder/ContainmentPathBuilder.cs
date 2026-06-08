using System.Collections.Generic;
using System.Linq;
using System.Web.OData.Routing;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Builder;

internal class ContainmentPathBuilder
{
	private List<ODataPathSegment> _segments;

	public ODataPath TryComputeCanonicalContainingPath(ODataPath path)
	{
		_segments = path.Segments.ToList();
		RemoveAllTypeCasts();
		RemovePathSegmentsAfterTheLastNavigationProperty();
		RemoveRedundantContainingPathSegments();
		AddTypeCastsIfNecessary();
		if (_segments.Count > 0)
		{
			_segments.RemoveAt(_segments.Count - 1);
		}
		return new ODataPath((IEnumerable<ODataPathSegment>)_segments);
	}

	private void RemovePathSegmentsAfterTheLastNavigationProperty()
	{
		ODataPathSegment val = (ODataPathSegment)(object)_segments.OfType<NavigationPropertySegment>().LastOrDefault();
		List<ODataPathSegment> list = new List<ODataPathSegment>();
		foreach (ODataPathSegment segment in _segments)
		{
			list.Add(segment);
			if (segment == val)
			{
				break;
			}
		}
		_segments = list;
	}

	private void RemoveRedundantContainingPathSegments()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Invalid comparison between Unknown and I4
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		_segments.Reverse();
		NavigationPropertySegment val = null;
		List<ODataPathSegment> list = new List<ODataPathSegment>();
		foreach (ODataPathSegment segment in _segments)
		{
			val = (NavigationPropertySegment)(object)((segment is NavigationPropertySegment) ? segment : null);
			if (val != null)
			{
				EdmNavigationSourceKind val2 = ExtensionMethods.NavigationSourceKind(val.NavigationSource);
				if (((int)ExtensionMethods.TargetMultiplicity(val.NavigationProperty) == 3 && (int)val2 == 1) || (int)val2 == 2)
				{
					break;
				}
			}
			list.Insert(0, segment);
		}
		if (val != null)
		{
			IEdmNavigationSource navigationSource = val.NavigationSource;
			if ((int)ExtensionMethods.NavigationSourceKind(navigationSource) == 2)
			{
				SingletonSegment item = new SingletonSegment((IEdmSingleton)navigationSource);
				list.Insert(0, (ODataPathSegment)(object)item);
			}
			else
			{
				EntitySetSegment item2 = new EntitySetSegment((IEdmEntitySet)navigationSource);
				list.Insert(0, (ODataPathSegment)(object)item2);
			}
		}
		_segments = list;
	}

	private void RemoveAllTypeCasts()
	{
		List<ODataPathSegment> list = new List<ODataPathSegment>();
		foreach (ODataPathSegment segment in _segments)
		{
			if (!(segment is TypeSegment))
			{
				list.Add(segment);
			}
		}
		_segments = list;
	}

	private void AddTypeCastsIfNecessary()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		IEdmEntityType val = null;
		List<ODataPathSegment> list = new List<ODataPathSegment>();
		foreach (ODataPathSegment segment in _segments)
		{
			NavigationPropertySegment val2 = (NavigationPropertySegment)(object)((segment is NavigationPropertySegment) ? segment : null);
			if (val2 != null && val != null && ((IEdmStructuredType)val).FindProperty(((IEdmNamedElement)val2.NavigationProperty).Name) == null)
			{
				TypeSegment item = new TypeSegment((IEdmType)(object)((IEdmProperty)val2.NavigationProperty).DeclaringType, (IEdmNavigationSource)null);
				list.Add((ODataPathSegment)(object)item);
			}
			list.Add(segment);
			IEdmEntityType targetEntityType = GetTargetEntityType(segment);
			if (targetEntityType != null)
			{
				val = targetEntityType;
			}
		}
		_segments = list;
	}

	private static IEdmEntityType GetTargetEntityType(ODataPathSegment segment)
	{
		EntitySetSegment val = (EntitySetSegment)(object)((segment is EntitySetSegment) ? segment : null);
		if (val != null)
		{
			return ExtensionMethods.EntityType((IEdmNavigationSource)(object)val.EntitySet);
		}
		SingletonSegment val2 = (SingletonSegment)(object)((segment is SingletonSegment) ? segment : null);
		if (val2 != null)
		{
			return ExtensionMethods.EntityType((IEdmNavigationSource)(object)val2.Singleton);
		}
		NavigationPropertySegment val3 = (NavigationPropertySegment)(object)((segment is NavigationPropertySegment) ? segment : null);
		if (val3 != null)
		{
			return ExtensionMethods.EntityType(val3.NavigationSource);
		}
		return null;
	}
}
