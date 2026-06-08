using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "ODataExpandPathCollection just doesn't sound right")]
public class ODataExpandPath : ODataPath
{
	public ODataExpandPath(IEnumerable<ODataPathSegment> segments)
		: base(segments)
	{
		ValidatePath();
	}

	public ODataExpandPath(params ODataPathSegment[] segments)
		: base(segments)
	{
		ValidatePath();
	}

	internal IEdmNavigationProperty GetNavigationProperty()
	{
		return ((NavigationPropertySegment)base.LastSegment).NavigationProperty;
	}

	private void ValidatePath()
	{
		int num = 0;
		bool flag = false;
		using IEnumerator<ODataPathSegment> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			ODataPathSegment current = enumerator.Current;
			if (current is TypeSegment)
			{
				if (num == base.Count - 1)
				{
					throw new ODataException(Strings.ODataExpandPath_OnlyLastSegmentMustBeNavigationProperty);
				}
			}
			else if (current is PropertySegment)
			{
				if (num == base.Count - 1)
				{
					throw new ODataException(Strings.ODataExpandPath_OnlyLastSegmentMustBeNavigationProperty);
				}
			}
			else
			{
				if (!(current is NavigationPropertySegment))
				{
					throw new ODataException(Strings.ODataExpandPath_InvalidExpandPathSegment(current.GetType().Name));
				}
				if (num < base.Count - 1 || flag)
				{
					throw new ODataException(Strings.ODataExpandPath_OnlyLastSegmentMustBeNavigationProperty);
				}
				flag = true;
			}
			num++;
		}
	}
}
