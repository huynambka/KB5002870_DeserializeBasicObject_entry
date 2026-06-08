using System.Collections.Generic;

namespace Cobalt.CellStorage;

public class NoObjectGroupFactorer : ObjectGroupFactorer
{
	private readonly List<ObjectGroupNode> _objectGroupNodes;

	public NoObjectGroupFactorer(DataElementGraphUpdate update, SerialNumber originalSerialNumber)
		: base(update, originalSerialNumber)
	{
		_objectGroupNodes = new List<ObjectGroupNode>();
	}

	protected override void OnAddObject(RevisionBuilder.UpdatedObject updatedObject)
	{
		foreach (ObjectPartition newObject in updatedObject.NewObjects)
		{
			ObjectGroupNode newObjectGroupNode = GetNewObjectGroupNode();
			newObjectGroupNode.AddObject(newObject);
			_objectGroupNodes.Add(newObjectGroupNode);
		}
	}

	protected override IEnumerable<ObjectGroupNode> OnFinish()
	{
		return _objectGroupNodes;
	}
}
