using System;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

internal class VolatileData
{
	public Guid DefaultResultSourceId;

	public DateTime QueryParametersLastModified;

	internal VolatileData()
	{
	}

	internal VolatileData(VolatileData source)
	{
		DefaultResultSourceId = source.DefaultResultSourceId;
		QueryParametersLastModified = source.QueryParametersLastModified;
	}
}
