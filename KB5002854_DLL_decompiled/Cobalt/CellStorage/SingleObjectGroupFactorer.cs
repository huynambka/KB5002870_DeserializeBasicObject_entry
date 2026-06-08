using System.Collections.Generic;
using Cobalt.Base.Collections;

namespace Cobalt.CellStorage;

public class SingleObjectGroupFactorer : ObjectGroupFactorer
{
	private readonly ObjectGroupNode _singleObjectGroupNode;

	public SingleObjectGroupFactorer(DataElementGraphUpdate update, SerialNumber originalSerialNumber)
		: base(update, originalSerialNumber)
	{
		_singleObjectGroupNode = GetNewObjectGroupNode();
	}

	protected override void OnAddObject(RevisionBuilder.UpdatedObject updatedObject)
	{
		foreach (ObjectPartition newObject in updatedObject.NewObjects)
		{
			_singleObjectGroupNode.AddObject(newObject);
		}
	}

	protected override IEnumerable<ObjectGroupNode> OnFinish()
	{
		return _singleObjectGroupNode.AsEnumerable();
	}
}
