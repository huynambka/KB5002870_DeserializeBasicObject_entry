namespace Microsoft.AnalysisServices.BackEnd;

public sealed class RelationshipProgress
{
	private Relationship relationship;

	private bool isExceptionOccurred;

	private StorageException relationshipException;

	private int totalNumber;

	private int numberSoFar;

	private RelationshipActionType actionType;

	private ProcessRelationshipType relationshipType;

	private string fromTable;

	private string fromColumn;

	private string toTable;

	private string toColumn;

	public Relationship Relationship => relationship;

	public bool IsExceptionOccurred => isExceptionOccurred;

	public StorageException RelationshipException => relationshipException;

	public int TotalNumber
	{
		get
		{
			return totalNumber;
		}
		internal set
		{
			totalNumber = value;
		}
	}

	public int NumberSoFar => numberSoFar;

	public RelationshipActionType ActionType => actionType;

	public ProcessRelationshipType RelationshipType => relationshipType;

	public string FromTable => fromTable;

	public string FromColumn => fromColumn;

	public string ToTable => toTable;

	public string ToColumn => toColumn;

	public RelationshipProgress(Relationship relationship)
	{
		this.relationship = relationship;
	}

	internal void UpdateProgress(int doneSoFar, RelationshipActionType relationshipActionType, ProcessRelationshipType relType, string fromTbl, string fromCol, string toTbl, string toCol)
	{
		lock (this)
		{
			numberSoFar = doneSoFar;
			actionType = relationshipActionType;
			relationshipType = relType;
			fromTable = fromTbl;
			fromColumn = fromCol;
			toTable = toTbl;
			toColumn = toCol;
		}
	}

	internal void SetException(StorageException exception)
	{
		lock (this)
		{
			isExceptionOccurred = true;
			relationshipException = exception;
		}
	}
}
