using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.SearchCore.TenantMapping.Location;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.TenantMapping.CTS;

namespace Microsoft.Office.Server.Search.TenantMapping;

public sealed class TenantIndexSystemMappingBinder : AbstractEvaluatorBinder
{
	internal delegate List<SearchSetting> SearchSettingFetcher();

	private readonly ITenantLocationLookup tenantLocationLookup;

	internal TenantIndexSystemMappingBinder(ITenantLocationLookup tenantLocationLookup)
	{
		this.tenantLocationLookup = tenantLocationLookup;
	}

	public override Evaluator BindEvaluator(OperatorBase op, IEvaluationContext context)
	{
		if (op is TenantIndexSystemMappingFeedOperator)
		{
			return (Evaluator)(object)new TenantIndexSystemMappingFeedEvaluator(tenantLocationLookup, null);
		}
		return null;
	}

	protected override void AddBoundOperators()
	{
		((AbstractEvaluatorBinder)this).Add(typeof(TenantIndexSystemMappingFeedOperator));
	}
}
