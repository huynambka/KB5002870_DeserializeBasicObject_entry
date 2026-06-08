using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal class SliceInfo
{
	public SerializeMode SerializeMode { get; private set; }

	public PagingFilter PagingFilter { get; private set; }

	private static IEnumerable<Range> GetRanges(IEnumerable<string> serializedRanges)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		List<Range> list = new List<Range>();
		if (serializedRanges != null)
		{
			foreach (string serializedRange in serializedRanges)
			{
				string[] array = serializedRange.Split(',');
				try
				{
					list.Add(new Range(int.Parse(array[0], CultureInfo.InvariantCulture), int.Parse(array[1], CultureInfo.InvariantCulture)));
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(1589524u, ULSCat.msoulscat_PS_ProjectResource, ex, "SliceInfo GetRange(): serializedRange part[0]-{0}, part[1]-{1}", array[0], array[1]);
					throw;
				}
			}
		}
		return list;
	}

	public SliceInfo(int requestType, IEnumerable<string> rangeSpecification)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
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
