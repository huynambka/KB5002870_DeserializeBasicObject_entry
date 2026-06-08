namespace Microsoft.AnalysisServices.BackEnd;

internal struct IndirectRelationship
{
	internal DataModelingTable table;

	internal Relationship relationship;

	internal IndirectRelationship(DataModelingTable table, Relationship relationship)
	{
		this.table = table;
		this.relationship = relationship;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is IndirectRelationship))
		{
			return false;
		}
		if (table == ((IndirectRelationship)obj).table)
		{
			return relationship.Equals(((IndirectRelationship)obj).relationship);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return table.GetHashCode() ^ relationship.GetHashCode();
	}
}
