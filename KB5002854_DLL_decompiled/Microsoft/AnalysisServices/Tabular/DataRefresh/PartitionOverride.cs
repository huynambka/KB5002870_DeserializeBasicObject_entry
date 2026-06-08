namespace Microsoft.AnalysisServices.Tabular.DataRefresh;

public class PartitionOverride : IObjectOverride
{
	private PartitionSourceOverride source;

	private Partition replacementPartition;

	public PartitionSourceOverride Source
	{
		get
		{
			return source;
		}
		set
		{
			source = value;
			if (value == null)
			{
				replacementPartition.Source = null;
			}
			else
			{
				replacementPartition.Source = value.GetReplacementPartitionSource();
			}
		}
	}

	public Partition OriginalObject { get; set; }

	internal ObjectPath OriginalObjectPath { get; set; }

	ObjectType IObjectOverride.ObjectType => ObjectType.Partition;

	MetadataObject IObjectOverride.OriginalObject => OriginalObject;

	ObjectPath IObjectOverride.OriginalObjectPath => OriginalObjectPath;

	MetadataObject IObjectOverride.ReplacementObject => replacementPartition;

	public PartitionOverride()
	{
		replacementPartition = new Partition();
	}

	private bool TryResolveOriginalObjectPath(Model model)
	{
		Utils.Verify(OriginalObjectPath != null);
		OriginalObjectPath.Normalize();
		MetadataObject metadataObject = ObjectTreeHelper.LocateObjectByPath(OriginalObjectPath, model);
		if (!(metadataObject is Partition))
		{
			return false;
		}
		OriginalObject = (Partition)metadataObject;
		return true;
	}

	bool IObjectOverride.TryResolveOriginalObjectPath(Model model)
	{
		return TryResolveOriginalObjectPath(model);
	}
}
