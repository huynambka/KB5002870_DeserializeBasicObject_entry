using System;
using System.Collections.Generic;

namespace Cobalt.CellStorage;

public abstract class ObjectGroupFactorer
{
	private readonly DataElementGraphUpdate _update;

	private readonly SerialNumber _originalSerialNumber;

	private bool _finished;

	public static ObjectGroupFactorer GetFactorer(RevisionBuildStrategy revisionBuildStrategy, DataElementGraphUpdate update, SerialNumber originalSerialNumber)
	{
		return revisionBuildStrategy switch
		{
			RevisionBuildStrategy.SingleObjectGroup => new SingleObjectGroupFactorer(update, originalSerialNumber), 
			RevisionBuildStrategy.NoObjectGroupFactoring => new NoObjectGroupFactorer(update, originalSerialNumber), 
			_ => new IntelligentObjectGroupFactorer(update, originalSerialNumber), 
		};
	}

	protected ObjectGroupFactorer(DataElementGraphUpdate update, SerialNumber originalSerialNumber)
	{
		_update = update;
		_originalSerialNumber = originalSerialNumber;
	}

	public void AddObject(RevisionBuilder.UpdatedObject updatedObject)
	{
		if (_finished)
		{
			throw new InvalidOperationException("Finished");
		}
		OnAddObject(updatedObject);
	}

	public IEnumerable<ObjectGroupNode> Finish()
	{
		if (_finished)
		{
			throw new InvalidOperationException("Already finished");
		}
		IEnumerable<ObjectGroupNode> result = OnFinish();
		_finished = true;
		return result;
	}

	protected abstract void OnAddObject(RevisionBuilder.UpdatedObject updatedObject);

	protected abstract IEnumerable<ObjectGroupNode> OnFinish();

	protected ObjectGroupNode GetNewObjectGroupNode()
	{
		ObjectGroupNode objectGroupNode = new ObjectGroupNode(_update);
		objectGroupNode.OriginalRevisionSerialNumber = _originalSerialNumber;
		return objectGroupNode;
	}
}
