using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.TenantMapping;
using Microsoft.Ceres.SearchCore.TenantMapping.Location;
using Microsoft.Ceres.SearchCore.Utils.Topology;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.Office.Server.Search.ContentProcessing.Evaluators;
using Microsoft.Office.Server.Search.ContentProcessing.Util;

namespace Microsoft.Office.Server.Search.TenantMapping.CTS;

internal sealed class TenantIndexSystemMappingFeedEvaluator : ProducerEvaluator<TenantIndexSystemMappingFeedOperator>
{
	private readonly ITenantLocationLookup locationLookup;

	private readonly string constellationName;

	internal TenantIndexSystemMappingFeedEvaluator(string constellationName)
		: this(null, constellationName)
	{
	}

	internal TenantIndexSystemMappingFeedEvaluator(ITenantLocationLookup locationLookup, string constellationName)
	{
		this.locationLookup = locationLookup;
		this.constellationName = constellationName;
	}

	private ITenantLocationLookup CreateLookup(IndexSystemIndexType type)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		SearchServiceApplicationAccessor ssa = new SearchServiceApplicationAccessor(SsaUtil.GetSearchServiceApplication(CtsSharepointEvaluatorBinder.LocalNode));
		IIndexSystemRepository indexSystems = DatabaseHelper.GetIndexSystems(ssa, constellationName);
		ITenantDatabaseRepository tenantRepository = DatabaseHelper.GetTenantRepository(ssa, constellationName);
		ITopologyConfiguration settings = SearchTopology.GetSettings(ssa);
		return TenantLookupFactory.CreateForFeed(indexSystems, type, tenantRepository, settings);
	}

	protected override IRecordProducer GetProducer(TenantIndexSystemMappingFeedOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		ITenantLocationLookup tenantLocationLookup = locationLookup ?? CreateLookup(op.IndexSystemType);
		SearchServiceApplication ssa = null;
		if (op.AbortFeedOnScsEnabled)
		{
			ssa = SsaUtil.GetSearchServiceApplication(CtsSharepointEvaluatorBinder.LocalNode);
		}
		return (IRecordProducer)(object)new TenantIndexSystemMappingFeedProducer(op, type, tenantLocationLookup, ssa);
	}
}
