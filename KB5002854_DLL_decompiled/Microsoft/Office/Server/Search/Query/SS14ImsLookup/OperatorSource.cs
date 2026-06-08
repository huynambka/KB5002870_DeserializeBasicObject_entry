using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Office.Server.Search.Query.Ims.Security;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;

namespace Microsoft.Office.Server.Search.Query.SS14ImsLookup;

[DynamicComponent]
public class OperatorSource : NamedPlugInSource<OperatorBase>
{
	protected override void AddPlugIns()
	{
		Add(typeof(AlternateAccessMapperOperator), () => new AlternateAccessMapperOperator());
		Add(typeof(URLNormalizationOperator), () => new URLNormalizationOperator());
		Add(typeof(RecommendationQueryPropertyOperator), () => new RecommendationQueryPropertyOperator());
		Add(typeof(Operator), () => new Operator());
		Add(typeof(ResultTableCollectionGeneratorOperator), () => new ResultTableCollectionGeneratorOperator());
		Add(typeof(ScopeFilterAdderOperator), () => new ScopeFilterAdderOperator());
		Add(typeof(DomainPolicyPreFilterOperator), () => new DomainPolicyPreFilterOperator());
		Add(typeof(DenyGuestPolicyPreFilterOperator), () => new DenyGuestPolicyPreFilterOperator());
		Add(typeof(PeopleSearchPreFilterOperator), () => new PeopleSearchPreFilterOperator());
		Add(typeof(SecurityTrimmerPostOperator), () => new SecurityTrimmerPostOperator());
		Add(typeof(SecurityTrimmerPreOperator), () => new SecurityTrimmerPreOperator());
		Add(typeof(SecurityTrimmerReduceOperator), () => new SecurityTrimmerReduceOperator());
		Add(typeof(RefinerObfuscatorOperator), () => new RefinerObfuscatorOperator());
		Add(typeof(SecondLevelColleaguesQueryPropertyOperator), () => new SecondLevelColleaguesQueryPropertyOperator());
		Add(typeof(TenantIndexSystemMappingQueryOperator), () => new TenantIndexSystemMappingQueryOperator());
	}
}
