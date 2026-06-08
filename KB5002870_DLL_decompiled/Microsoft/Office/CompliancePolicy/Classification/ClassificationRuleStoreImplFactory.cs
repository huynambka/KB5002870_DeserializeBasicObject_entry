namespace Microsoft.Office.CompliancePolicy.Classification;

internal sealed class ClassificationRuleStoreImplFactory : IClassificationRuleStoreFactory
{
	public IClassificationRuleStore GetClassificationRuleStore(object workloadContext)
	{
		return new ClassificationRuleStoreImpl();
	}
}
