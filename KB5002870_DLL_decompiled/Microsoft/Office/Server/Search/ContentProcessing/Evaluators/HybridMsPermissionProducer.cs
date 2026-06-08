using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Processing.Security;
using Microsoft.Ceres.ContentEngine.SecurityUtil;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Office.Server.Search.ContentProcessing.AclMapper;
using Microsoft.Office.Server.Search.ContentProcessing.Operators;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.ContentProcessing.Evaluators;

internal class HybridMsPermissionProducer : AbstractMsPermissionProducer<HybridMsPermissionOperator>
{
	private readonly AbstractTenantClaimMapperFactory claimMapperFactory;

	private readonly HybridSpoAclMapper mapper;

	private int isExternalContentPosition;

	protected override void Initialize()
	{
		base.Initialize();
		isExternalContentPosition = ((RecordProducerBase<HybridMsPermissionOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<HybridMsPermissionOperator>)(object)this).Operator.IsExternalContentFieldName);
		ULS.SendTraceTag(7476501u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, (isExternalContentPosition >= 0) ? "{0}: ACL Mapping will be enabled per document, based on the \"{1}\" field" : "{0}: ACL Mapping will be disabled for all documents, as input record schema lacks the field \"{1}\"", new object[2]
		{
			((OperatorBase)(object)((RecordProducerBase<HybridMsPermissionOperator>)(object)this).Operator).FullLabel,
			((RecordProducerBase<HybridMsPermissionOperator>)(object)this).Operator.IsExternalContentFieldName
		});
	}

	protected bool? IsExternalContent(IRecord record)
	{
		IBooleanField val = (IBooleanField)((isExternalContentPosition >= 0 && record != null) ? /*isinst with value type is only supported in some contexts*/: null);
		if (val == null)
		{
			return null;
		}
		return val.NullableBooleanValue;
	}

	internal HybridMsPermissionProducer(INodeLocal nodeLocal, AbstractTenantClaimMapperFactory claimMapperFactory, HybridSpoAclMapper mapper)
	{
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(6853401u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)200, "HybridMsPermissionProducer: Creating an instance.");
		}
		this.mapper = ((mapper != null) ? mapper : AclMapperFactory.CreateHybridSpoAclMapper(nodeLocal));
		this.claimMapperFactory = claimMapperFactory;
	}

	public override ClaimsCollection MapAcls(ClaimsCollection claims, Guid tenantId, IRecord record)
	{
		bool? flag = IsExternalContent(record);
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(6853402u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)200, "{0}, HybridMsPermissionProducer.MapAcls called. IsExternalContent: {1}", new object[2]
			{
				((OperatorBase)(object)((RecordProducerBase<HybridMsPermissionOperator>)(object)this).Operator).FullLabel,
				flag
			});
		}
		if (!flag.HasValue || !flag.Value)
		{
			return claims;
		}
		return mapper.Map(tenantId, claims);
	}

	public override IClaimMappingContext GetCustomDecoderMapperForDocument(IRecord record)
	{
		if (SPKillSwitch.IsActivated(HybridClaimsConverterProducer.TWSPerTenantHybridMappingKillSwitch2, "2018-01-10", "TWSPerTenantHybridMappingKillSwitch2"))
		{
			return null;
		}
		bool? flag = IsExternalContent(record);
		if (!flag.HasValue || !flag.Value)
		{
			return null;
		}
		Guid tenantId = base.GetTenantId(record);
		TenantClaimMapper tenantClaimMapper = null;
		IDictionary<char, string> claimTypeMap = null;
		if (claimMapperFactory != null)
		{
			tenantClaimMapper = claimMapperFactory.GetClaimMapperForTenant(tenantId);
			if (tenantClaimMapper != null)
			{
				claimTypeMap = SecurityConstants.SpDefaultClaimTypes;
			}
		}
		return (IClaimMappingContext)(object)new HybridClaimsConverterMapper(((OperatorBase)(object)((RecordProducerBase<HybridMsPermissionOperator>)(object)this).Operator).FullLabel, claimTypeMap, tenantClaimMapper, mapper);
	}
}
