namespace Microsoft.AnalysisServices.BackEnd;

internal class DeclaredRelationshipPruner : ConflictPruner
{
	public DeclaredRelationshipPruner(RelationshipDetectionFlavor detectionFlavor)
		: base(detectionFlavor)
	{
		if (detectionFlavor == RelationshipDetectionFlavor.SinglePath)
		{
			base.PruneCycle = ConflictCasePruningAction.PruneAlways;
			base.PruneParallelEdge = ConflictCasePruningAction.PruneAlways;
			base.PruneMultiPath = ConflictCasePruningAction.PruneAlways;
			base.PruneDuplicateForeignKey = ConflictCasePruningAction.PruneAlways;
			base.SkipCandidatesWithDataContainmentSufficientTrue = false;
		}
	}
}
