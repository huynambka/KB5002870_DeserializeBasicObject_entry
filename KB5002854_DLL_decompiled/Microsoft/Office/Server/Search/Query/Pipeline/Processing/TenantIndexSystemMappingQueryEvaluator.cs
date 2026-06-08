using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.TenantMapping;
using Microsoft.Ceres.SearchCore.TenantMapping.Location;
using Microsoft.Ceres.SearchCore.Utils.Topology;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.ContentProcessing.Util;
using Microsoft.Office.Server.Search.Query.Pipeline.Operators;
using Microsoft.Office.Server.Search.TenantMapping;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Processing;

internal sealed class TenantIndexSystemMappingQueryEvaluator : ProducerEvaluator<TenantIndexSystemMappingQueryOperator>
{
	private readonly ITenantLocationLookup locationLookup;

	private readonly ITopologyConfiguration config;

	private readonly string constellationName;

	internal TenantIndexSystemMappingQueryEvaluator(ITopologyConfiguration config, string constellationName)
	{
		this.config = config;
		this.constellationName = constellationName;
		locationLookup = null;
	}

	private ITenantLocationLookup CreateLookup(IndexSystemIndexType type)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		SearchServiceApplicationAccessor val = new SearchServiceApplicationAccessor(SsaUtil.GetSearchServiceApplication(QueryPipelineEvaluatorBinder.LocalNode));
		IIndexSystemRepository indexSystems = DatabaseHelper.GetIndexSystems((ISearchServiceApplicationAccessor)(object)val, constellationName, config);
		ITenantDatabaseRepository tenantRepository = DatabaseHelper.GetTenantRepository((ISearchServiceApplicationAccessor)(object)val, constellationName, config);
		return TenantLookupFactory.CreateForQuery(indexSystems, type, tenantRepository, config);
	}

	protected override IRecordProducer GetProducer(TenantIndexSystemMappingQueryOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		ITenantLocationLookup val = locationLookup ?? CreateLookup(op.IndexSystemType);
		return (IRecordProducer)(object)new TenantIndexSystemMappingQueryProducer(op, type, val);
	}
}
