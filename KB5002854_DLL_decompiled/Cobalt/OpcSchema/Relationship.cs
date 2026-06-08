namespace Cobalt.OpcSchema;

public abstract class Relationship : AdvancedObjectNode
{
	private string _id;

	private string _relationshipType;

	public string Id
	{
		get
		{
			return _id;
		}
		set
		{
			_id = value;
			SetDirty();
		}
	}

	public string RelationshipType
	{
		get
		{
			return _relationshipType;
		}
		set
		{
			_relationshipType = value;
			SetDirty();
		}
	}

	protected Relationship()
	{
	}

	protected Relationship(ObjectId objectId)
		: base(objectId)
	{
	}

	public override void OnClearDirtyState()
	{
	}
}
