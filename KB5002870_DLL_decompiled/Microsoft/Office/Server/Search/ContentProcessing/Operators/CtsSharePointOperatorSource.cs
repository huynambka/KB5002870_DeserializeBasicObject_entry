using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Office.Server.Search.DataLossPrevention.CTS;
using Microsoft.Office.Server.Search.TenantMapping.CTS;

namespace Microsoft.Office.Server.Search.ContentProcessing.Operators;

[DynamicComponent]
public class CtsSharePointOperatorSource : NamedPlugInSource<OperatorBase>
{
	internal static INodeLocal LocalNode { get; private set; }

	[Injected]
	public INodeLocal NodeLocal
	{
		get
		{
			return LocalNode;
		}
		set
		{
			LocalNode = value;
		}
	}

	protected override void AddPlugIns()
	{
		Add(typeof(ContentEnrichmentClientOperator), () => new ContentEnrichmentClientOperator());
		Add(typeof(TenantIndexSystemMappingFeedOperator), () => new TenantIndexSystemMappingFeedOperator());
		Add(typeof(HybridClaimsConverterOperator), () => (OperatorBase)(object)new HybridClaimsConverterOperator());
		Add(typeof(HybridMsPermissionOperator), () => (OperatorBase)(object)new HybridMsPermissionOperator());
		Add(typeof(HybridSidMapperOperator), () => (OperatorBase)(object)new HybridSidMapperOperator());
		Add(typeof(DLPClassificationOperator), () => new DLPClassificationOperator());
		Add(typeof(DLPExpressLaneClientOperator), () => new DLPExpressLaneClientOperator());
		Add(typeof(PolicyTagsPopulatorOperator), () => new PolicyTagsPopulatorOperator());
	}
}
