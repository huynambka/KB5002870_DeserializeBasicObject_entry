using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.AnalysisServices.BackEnd;

public class RelationshipCreationCompletedEventArgs : ProgressChangedEventArgs
{
	public List<Relationship> CreatedRelationships { get; set; }

	public RelationshipCreationCompletedEventArgs()
		: this(new List<Relationship>())
	{
	}

	public RelationshipCreationCompletedEventArgs(List<Relationship> relationshipsToBeCreated)
		: base(100, RelationshipAutoDetectBackgroundWorker.TaskStatus.CreationCompleted)
	{
		CreatedRelationships = relationshipsToBeCreated;
	}
}
