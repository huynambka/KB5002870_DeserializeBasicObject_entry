using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

internal class ServerImpact
{
	private List<ObjectId> deletedObjectIds = new List<ObjectId>();

	private List<MetadataObject> affectedObjects = new List<MetadataObject>();

	public List<ObjectId> DeletedObjectIds => deletedObjectIds;

	public List<MetadataObject> AffectedObjects => affectedObjects;

	public bool IsUnknown { get; internal set; }

	public bool ContainsFullModel { get; internal set; }

	public long CurrentModelVersion { get; internal set; }
}
