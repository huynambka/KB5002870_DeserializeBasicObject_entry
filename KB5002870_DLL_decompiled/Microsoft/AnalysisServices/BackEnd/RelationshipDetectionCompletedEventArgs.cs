using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.AnalysisServices.BackEnd;

public class RelationshipDetectionCompletedEventArgs : ProgressChangedEventArgs
{
	public List<Relationship> DetectedRelationships { get; set; }

	public RelationshipDetectionCompletedEventArgs()
		: this(new List<Relationship>())
	{
	}

	public RelationshipDetectionCompletedEventArgs(List<Relationship> relationshipsToBeCreated)
		: base(50, RelationshipAutoDetectBackgroundWorker.TaskStatus.DetectionCompleted)
	{
		DetectedRelationships = relationshipsToBeCreated;
	}
}
