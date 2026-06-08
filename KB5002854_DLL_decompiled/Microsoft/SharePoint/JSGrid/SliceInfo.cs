using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Microsoft.SharePoint.JSGrid;

internal class SliceInfo
{
	public SerializeMode SerializeMode { get; private set; }

	public PagingFilter PagingFilter { get; private set; }

	private static IEnumerable<Range> GetRanges(IEnumerable<string> serializedRanges)
	{
		List<Range> list = new List<Range>();
		if (serializedRanges != null)
		{
			foreach (string serializedRange in serializedRanges)
			{
				string[] array = serializedRange.Split(',');
				list.Add(new Range(int.Parse(array[0], CultureInfo.InvariantCulture), int.Parse(array[1], CultureInfo.InvariantCulture)));
			}
		}
		return list;
	}

	public SliceInfo(int requestType, IEnumerable<string> rangeSpecification)
	{
		SerializeMode = (SerializeMode)Enum.ToObject(typeof(SerializeMode), requestType);
		if (rangeSpecification != null)
		{
			if (rangeSpecification.First().StartsWith("FirstVisible:", StringComparison.CurrentCultureIgnoreCase))
			{
				PagingFilter = new PagingFilter(int.Parse(rangeSpecification.First().Split(':').Skip(1)
					.First(), CultureInfo.InvariantCulture));
			}
			else
			{
				PagingFilter = new PagingFilter(GetRanges(rangeSpecification));
			}
		}
	}
}
