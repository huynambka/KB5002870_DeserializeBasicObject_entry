namespace Microsoft.Office.CompliancePolicy.Classification;

public interface IClassificationRuleStoreFactory
{
	IClassificationRuleStore GetClassificationRuleStore(object workloadContext);
}
