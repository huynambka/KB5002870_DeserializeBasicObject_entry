using System.Collections.Generic;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.Json;

internal class Annotation
{
	internal string Name { get; set; }

	internal long StartPosition { get; set; }

	internal long EndPosition { get; set; }

	internal Dictionary<string, string> Properties { get; set; }

	internal Annotation()
	{
		Properties = new Dictionary<string, string>();
	}
}
