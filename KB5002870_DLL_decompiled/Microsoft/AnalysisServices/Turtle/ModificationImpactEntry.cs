namespace Microsoft.AnalysisServices.Turtle;

public class ModificationImpactEntry
{
	public MetadataObject OldObject { get; private set; }

	public MetadataObject NewObject { get; private set; }

	public ulong PropertyMask { get; private set; }

	public ModificationImpactEntry(MetadataObject oldObj, MetadataObject newObj, ulong propertyMask)
	{
		OldObject = oldObj;
		NewObject = newObj;
		PropertyMask = propertyMask;
	}
}
