using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

internal class CopyContext
{
	internal CopyFlags Flags { get; private set; }

	internal Dictionary<MetadataObject, MetadataObject> OriginalToCloneObjectMap { get; private set; }

	internal List<MetadataObject> CopiedObjects { get; private set; }

	internal CopyContext()
	{
		OriginalToCloneObjectMap = new Dictionary<MetadataObject, MetadataObject>();
		CopiedObjects = new List<MetadataObject>();
	}

	internal CopyContext(CopyFlags flags)
		: this()
	{
		Flags = flags;
	}
}
