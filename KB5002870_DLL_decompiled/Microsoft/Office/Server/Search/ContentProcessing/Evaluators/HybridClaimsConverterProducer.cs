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

public class HybridClaimsConverterProducer : AbstractClaimsConverterProducer<HybridClaimsConverterOperator>
{
	private readonly HybridSpoAclMapper hybridSpoAclMapper;

	private readonly MsoSpoAclMapper msoSpoAclMapper;

	private readonly AbstractTenantClaimMapperFactory claimMapperFactory;

	internal static Guid DuplicateUnifiedGroupClaimAsObjectIdInAclKillSwitch2 = new Guid("FE0B891C-0CD2-4650-AA9A-22CAB0859BB4");

	internal static Guid TWSPerTenantHybridMappingKillSwitch2 = new Guid("DDE48812-1FE6-4852-9991-066A68E03290");

	private int isExternalContentPosition;

	protected override void Initialize()
	{
		base.Initialize();
		isExternalContentPosition = ((RecordProducerBase<HybridClaimsConverterOperator>)(object)this).InputProperties.RecordSetType.RecordType.Position(((RecordProducerBase<HybridClaimsConverterOperator>)(object)this).Operator.IsExternalContentFieldName);
		ULS.SendTraceTag(7476500u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, (isExternalContentPosition >= 0) ? "{0}: ACL Mapping will be enabled per document, based on the \"{1}\" field" : "{0}: ACL Mapping will be disabled for all documents, as input record schema lacks the field \"{1}\"", new object[2]
		{
			((OperatorBase)(object)((RecordProducerBase<HybridClaimsConverterOperator>)(object)this).Operator).FullLabel,
			((RecordProducerBase<HybridClaimsConverterOperator>)(object)this).Operator.IsExternalContentFieldName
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

	internal HybridClaimsConverterProducer(INodeLocal nodeLocal, AbstractTenantClaimMapperFactory claimMapperFactory, HybridSpoAclMapper hybridSpoAclMapper)
	{
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(6853399u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)200, "HybridClaimsConverterProducer: Creating an instance");
		}
		this.hybridSpoAclMapper = ((hybridSpoAclMapper != null) ? hybridSpoAclMapper : AclMapperFactory.CreateHybridSpoAclMapper(nodeLocal));
		msoSpoAclMapper = AclMapperFactory.CreateMsoSpoAclMapper(nodeLocal);
		this.claimMapperFactory = claimMapperFactory;
	}

	public override ClaimsCollection MapAcls(ClaimsCollection claims, Guid tenantId, IRecord record)
	{
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		bool? flag = IsExternalContent(record);
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(6853400u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)200, "{0}: MapAcls called. IsExternalContent: {1}. DisableMsoSpoAclMapper: {2}", new object[3]
			{
				((OperatorBase)(object)((RecordProducerBase<HybridClaimsConverterOperator>)(object)this).Operator).FullLabel,
				flag,
				msoSpoAclMapper.DisableMsoSpoAclMapper
			});
		}
		if (!flag.HasValue || !flag.Value)
		{
			if (msoSpoAclMapper.DisableMsoSpoAclMapper)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(17182869u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)200, "{0}: MapAcls - returning original claims for internal content", new object[1] { ((OperatorBase)(object)((RecordProducerBase<HybridClaimsConverterOperator>)(object)this).Operator).FullLabel });
				}
			}
			else
			{
				claims = msoSpoAclMapper.Map(tenantId, claims);
			}
			if (!SPKillSwitch.IsActivated(DuplicateUnifiedGroupClaimAsObjectIdInAclKillSwitch2, "2017-11-03", "DuplicateUnifiedGroupClaimAsObjectIdInAclKillSwitch2"))
			{
				ClaimsCollection val = new ClaimsCollection();
				foreach (ClaimsCollectionEntry claim in claims)
				{
					if ("http://schemas.microsoft.com/office/2013/10/unifiedgroupid".Equals(claim.Claim.ClaimType, StringComparison.OrdinalIgnoreCase) && "ClaimProvider:federateddirectoryclaimprovider".Equals(claim.Claim.OriginalIssuer, StringComparison.OrdinalIgnoreCase) && "http://www.w3.org/2001/XMLSchema#string".Equals(claim.Claim.ValueType, StringComparison.OrdinalIgnoreCase) && "SharePoint".Equals(claim.Claim.Issuer, StringComparison.OrdinalIgnoreCase))
					{
						string value = claim.Claim.Value;
						if (Guid.TryParse(value, out var _))
						{
							val.AddClaim("http://schemas.microsoft.com/office/2015/11/groupobjectid", value, "http://www.w3.org/2001/XMLSchema#string", "SharePoint", "ClaimProvider:Tenant", claim.IsDeny);
						}
					}
				}
				claims.UnionWith(val);
			}
			return claims;
		}
		return hybridSpoAclMapper.Map(tenantId, claims);
	}

	public override IClaimMappingContext GetCustomDecoderMapperForDocument(IRecord record)
	{
		if (SPKillSwitch.IsActivated(TWSPerTenantHybridMappingKillSwitch2, "2018-01-10", "TWSPerTenantHybridMappingKillSwitch2"))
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
		return (IClaimMappingContext)(object)new HybridClaimsConverterMapper(((OperatorBase)(object)((RecordProducerBase<HybridClaimsConverterOperator>)(object)this).Operator).FullLabel, claimTypeMap, tenantClaimMapper, hybridSpoAclMapper);
	}
}
