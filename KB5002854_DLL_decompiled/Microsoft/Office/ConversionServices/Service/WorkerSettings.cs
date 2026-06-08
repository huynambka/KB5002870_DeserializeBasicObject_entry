using System;
using System.Collections.Generic;

namespace Microsoft.Office.ConversionServices.Service;

internal sealed class WorkerSettings : Dictionary<string, string>
{
	internal WorkerSettings()
		: base(30, (IEqualityComparer<string>)StringComparer.OrdinalIgnoreCase)
	{
	}

	internal void AddSetting(string name, IConvertible value)
	{
		Add(name.ToLowerInvariant(), value.ToString());
	}
}
