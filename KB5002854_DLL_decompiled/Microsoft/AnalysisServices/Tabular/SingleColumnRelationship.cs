namespace Microsoft.AnalysisServices.Tabular;

public class SingleColumnRelationship : Relationship
{
	public new Column FromColumn
	{
		get
		{
			return base.FromColumn;
		}
		set
		{
			base.FromColumn = value;
			base.FromTable = value?.Table;
		}
	}

	public new Column ToColumn
	{
		get
		{
			return base.ToColumn;
		}
		set
		{
			base.ToColumn = value;
			base.ToTable = value?.Table;
		}
	}

	public new RelationshipEndCardinality FromCardinality
	{
		get
		{
			return base.FromCardinality;
		}
		set
		{
			base.FromCardinality = value;
		}
	}

	public new RelationshipEndCardinality ToCardinality
	{
		get
		{
			return base.ToCardinality;
		}
		set
		{
			base.ToCardinality = value;
		}
	}

	private void OnAfterConstructor()
	{
		base.Type = RelationshipType.SingleColumn;
	}

	public SingleColumnRelationship()
	{
		OnAfterConstructor();
	}

	internal override MetadataObject CreateObjectOfSameType()
	{
		return new SingleColumnRelationship();
	}
}
