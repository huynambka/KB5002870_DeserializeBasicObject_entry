namespace Cobalt;

public abstract class ContainedKnowledgeBuilder
{
	public abstract void Merge(ContainedKnowledge containedKnowledge);

	public abstract ContainedKnowledge FinishBuild();
}
