using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Turtle;

public class TurtleTransactionImpact
{
	public List<DeletedSubtreeImpactEntry> DeletedSubTrees;

	public List<MetadataObject> AllDeletedObjects;

	public HashSet<MetadataObject> NewSubTrees;

	public List<MetadataObject> AllNewObjects;

	public List<ModificationImpactEntry> ModifiedObjects;

	public bool IsUnknown { get; private set; }

	internal TurtleTransactionImpact()
		: this(isUnknown: false)
	{
	}

	internal static TurtleTransactionImpact CreateEmpty()
	{
		return new TurtleTransactionImpact();
	}

	internal static TurtleTransactionImpact CreateUnknown()
	{
		return new TurtleTransactionImpact(isUnknown: true);
	}

	private TurtleTransactionImpact(bool isUnknown)
	{
		IsUnknown = isUnknown;
		if (!isUnknown)
		{
			AllDeletedObjects = new List<MetadataObject>();
			AllNewObjects = new List<MetadataObject>();
			DeletedSubTrees = new List<DeletedSubtreeImpactEntry>();
			NewSubTrees = new HashSet<MetadataObject>();
			ModifiedObjects = new List<ModificationImpactEntry>();
		}
	}
}
