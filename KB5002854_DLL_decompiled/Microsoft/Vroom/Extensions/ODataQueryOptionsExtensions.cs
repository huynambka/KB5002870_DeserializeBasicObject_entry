using System;
using System.Web.OData.Query;
using Microsoft.OneDrive.Utilities;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Extensions;

internal static class ODataQueryOptionsExtensions
{
	public static uint GetRowLimit(this ODataQueryOptions queryOptions, ISPSite site = null)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)queryOptions, "queryOptions");
		uint result = 200u;
		if (queryOptions.Top != null)
		{
			int value = queryOptions.Top.Value;
			if (value > 0)
			{
				uint val = ((site != null && site.WebApplication != null) ? site.WebApplication.MaxItemsPerThrottledOperation : 5000u);
				result = Math.Min((uint)value, val);
			}
		}
		return result;
	}
}
