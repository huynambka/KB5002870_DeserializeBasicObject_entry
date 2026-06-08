namespace Microsoft.AnalysisServices.BackEnd;

public class RelationshipDetectionResult
{
	private Relationship[] _rels;

	private double _score;

	public Relationship[] Relationships => _rels;

	public double Score => _score;

	public RelationshipDetectionResult(Relationship[] relationships, double score)
	{
		_rels = relationships;
		_score = score;
	}
}
