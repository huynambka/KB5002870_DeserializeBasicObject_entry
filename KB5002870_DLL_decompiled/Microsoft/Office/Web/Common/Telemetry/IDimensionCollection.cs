using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.Telemetry;

public interface IDimensionCollection
{
	IReadOnlyList<string> Names { get; }

	bool HasDimension(string name);

	string GetDimension(string name);

	bool TryGetDimension(string name, out string value);

	void UpdateDimension(string name, string value);

	bool TryUpdateDimension(string name, string value);
}
