using System.Diagnostics;

namespace Microsoft.AnalysisServices.Tabular;

[DebuggerDisplay("{Name}")]
public abstract class NamedMetadataObject : MetadataObject
{
	public abstract string Name { get; set; }

	internal bool RenameRequestedThroughAPI
	{
		get
		{
			INamedMetadataObjectBody namedMetadataObjectBody = (INamedMetadataObjectBody)_Body;
			return namedMetadataObjectBody.RenameRequestedThroughAPI;
		}
	}

	public NamedMetadataObject(string name)
	{
		Name = name;
	}

	public NamedMetadataObject()
	{
	}
}
