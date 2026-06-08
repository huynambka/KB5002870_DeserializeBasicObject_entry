using System;
using System.Collections.Generic;

namespace Microsoft.OData;

internal sealed class InstanceAnnotationWriteTracker
{
	private readonly HashSet<string> writeStatus;

	public InstanceAnnotationWriteTracker()
	{
		writeStatus = new HashSet<string>(StringComparer.Ordinal);
	}

	public bool IsAnnotationWritten(string key)
	{
		return writeStatus.Contains(key);
	}

	public bool MarkAnnotationWritten(string key)
	{
		return writeStatus.Add(key);
	}
}
