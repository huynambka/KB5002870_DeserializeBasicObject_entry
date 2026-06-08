using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Office.Server.Search.ContentProcessing.AclMapper;
using Microsoft.Office.Server.Search.ContentProcessing.Operators;

namespace Microsoft.Office.Server.Search.ContentProcessing.Evaluators;

public class HybridMsPermissionEvaluator : ProducerEvaluator<HybridMsPermissionOperator>
{
	private INodeLocal nodeLocal;

	private readonly AbstractTenantClaimMapperFactory claimMapperFactory;

	private readonly HybridSpoAclMapper mapper;

	public HybridMsPermissionEvaluator(INodeLocal nodeLocal, AbstractTenantClaimMapperFactory claimMapperFactory)
		: this(nodeLocal, claimMapperFactory, null)
	{
	}

	public HybridMsPermissionEvaluator(INodeLocal nodeLocal, AbstractTenantClaimMapperFactory claimMapperFactory, HybridSpoAclMapper mapper)
	{
		this.nodeLocal = nodeLocal;
		this.claimMapperFactory = claimMapperFactory;
		this.mapper = mapper;
	}

	protected override IRecordProducer GetProducer(HybridMsPermissionOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new HybridMsPermissionProducer(nodeLocal, claimMapperFactory, mapper);
	}
}
