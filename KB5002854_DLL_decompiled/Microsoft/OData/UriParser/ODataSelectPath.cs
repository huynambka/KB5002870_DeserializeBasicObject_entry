using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.OData.UriParser;

[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "ODataSelectPathCollection just doesn't sound right")]
public class ODataSelectPath : ODataPath
{
	public ODataSelectPath(IEnumerable<ODataPathSegment> segments)
		: base(segments)
	{
		ValidatePath();
	}

	public ODataSelectPath(params ODataPathSegment[] segments)
		: base(segments)
	{
		ValidatePath();
	}

	private void ValidatePath()
	{
		int num = 0;
		if (base.Count == 1 && base.FirstSegment is TypeSegment)
		{
			throw new ODataException(Strings.ODataSelectPath_CannotOnlyHaveTypeSegment);
		}
		using IEnumerator<ODataPathSegment> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			ODataPathSegment current = enumerator.Current;
			if (current is NavigationPropertySegment)
			{
				if (num != base.Count - 1)
				{
					throw new ODataException(Strings.ODataSelectPath_NavPropSegmentCanOnlyBeLastSegment);
				}
			}
			else
			{
				if (!(current is OperationSegment))
				{
					if (current is DynamicPathSegment || current is PropertySegment || current is TypeSegment)
					{
						num++;
						continue;
					}
					throw new ODataException(Strings.ODataSelectPath_InvalidSelectPathSegmentType(current.GetType().Name));
				}
				if (num != base.Count - 1)
				{
					throw new ODataException(Strings.ODataSelectPath_OperationSegmentCanOnlyBeLastSegment);
				}
			}
			num++;
		}
	}
}
