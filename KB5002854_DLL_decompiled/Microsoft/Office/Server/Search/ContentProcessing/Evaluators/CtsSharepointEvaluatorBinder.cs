using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.Operators.Security;
using Microsoft.Ceres.ContentEngine.Processing.Security;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Office.Server.Search.ContentProcessing.AclMapper;
using Microsoft.Office.Server.Search.ContentProcessing.Hybrid;
using Microsoft.Office.Server.Search.ContentProcessing.Operators;
using Microsoft.Office.Server.Search.DataLossPrevention.CTS;
using Microsoft.Office.Server.Search.TenantMapping.CTS;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.Server.Search.ContentProcessing.Evaluators;

[DynamicComponent]
public class CtsSharepointEvaluatorBinder : AbstractContainerManaged
{
	private class CtsSharepointEvaluatorBinderImpl : AbstractEvaluatorBinder
	{
		private readonly INodeLocal nodeLocal;

		private readonly Lazy<ISidLookupService> sidLookupService;

		private readonly AbstractTenantClaimMapperFactory claimMapperFactory;

		private readonly Lazy<string> constellationName;

		public CtsSharepointEvaluatorBinderImpl(INodeLocal nodeLocal, Lazy<ISidLookupService> sidLookupService)
		{
			this.nodeLocal = nodeLocal;
			this.sidLookupService = sidLookupService;
			claimMapperFactory = new DatabaseTenantClaimMapperFactory(nodeLocal);
			Func<string> valueFactory = () => nodeLocal.NodeProperties["Managed.SystemManager.ConstellationName"] as string;
			constellationName = new Lazy<string>(valueFactory);
		}

		public override Evaluator BindEvaluator(OperatorBase op, IEvaluationContext context)
		{
			if (op is ContentEnrichmentClientOperator)
			{
				return (Evaluator)(object)new ContentEnrichmentClientEvaluator();
			}
			if (op is TenantIndexSystemMappingFeedOperator)
			{
				return (Evaluator)(object)new TenantIndexSystemMappingFeedEvaluator(constellationName.Value);
			}
			if (op is HybridClaimsConverterOperator)
			{
				return (Evaluator)(object)new HybridClaimsConverterEvaluator(nodeLocal, claimMapperFactory);
			}
			if (op is HybridMsPermissionOperator)
			{
				return (Evaluator)(object)new HybridMsPermissionEvaluator(nodeLocal, claimMapperFactory);
			}
			if (op is HybridSidMapperOperator)
			{
				return (Evaluator)(object)new HybridSidMapperEvaluator(sidLookupService.Value);
			}
			if (op is DLPClassificationOperator)
			{
				return (Evaluator)(object)new DLPClassificationEvaluator();
			}
			if (op is DLPExpressLaneClientOperator)
			{
				return (Evaluator)(object)new DLPExpressLaneClientEvaluator();
			}
			if (op is PolicyTagsPopulatorOperator)
			{
				return (Evaluator)(object)new PolicyTagsPopulatorEvaluator();
			}
			return null;
		}

		protected override void AddBoundOperators()
		{
			((AbstractEvaluatorBinder)this).Add(typeof(ContentEnrichmentClientOperator));
			((AbstractEvaluatorBinder)this).Add(typeof(DLPClassificationOperator));
			((AbstractEvaluatorBinder)this).Add(typeof(DLPExpressLaneClientOperator));
			((AbstractEvaluatorBinder)this).Add(typeof(PolicyTagsPopulatorOperator));
			((AbstractEvaluatorBinder)this).Add(typeof(TenantIndexSystemMappingFeedOperator));
			((AbstractEvaluatorBinder)this).Add(typeof(HybridClaimsConverterOperator));
			((AbstractEvaluatorBinder)this).Add(typeof(HybridMsPermissionOperator));
			((AbstractEvaluatorBinder)this).Add(typeof(HybridSidMapperOperator));
		}
	}

	internal static INodeLocal LocalNode { get; private set; }

	private static Lazy<ISidLookupService> SidLookupService { get; set; }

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
			SidLookupService = new Lazy<ISidLookupService>(() => AclMapperFactory.CreateOnPremSidLookupService(value));
		}
	}

	[Exposed]
	public IEvaluatorBinder SharePointEvaluatorBinder
	{
		get
		{
			RegisterClaimsData();
			return (IEvaluatorBinder)(object)new CtsSharepointEvaluatorBinderImpl(NodeLocal, SidLookupService);
		}
	}

	private void RegisterClaimsData()
	{
		if (AbstractClaimsConverterProducer<ClaimsConverterOperator>.RegisteredClaimTypes != null && AbstractClaimsConverterProducer<HybridClaimsConverterOperator>.RegisteredClaimTypes != null)
		{
			return;
		}
		SPClaimProviderManager local = SPClaimProviderManager.Local;
		if (!((SPPersistedObject)(object)local != (SPPersistedObject)null))
		{
			return;
		}
		Dictionary<char, string> dictionary = new Dictionary<char, string>();
		foreach (KeyValuePair<char, string> claimTypeEncoding in local.GetClaimTypeEncodings())
		{
			dictionary.Add(claimTypeEncoding.Key, claimTypeEncoding.Value);
		}
		if (AbstractClaimsConverterProducer<ClaimsConverterOperator>.RegisteredClaimTypes == null)
		{
			AbstractClaimsConverterProducer<ClaimsConverterOperator>.RegisteredClaimTypes = dictionary;
		}
		if (AbstractClaimsConverterProducer<HybridClaimsConverterOperator>.RegisteredClaimTypes == null)
		{
			AbstractClaimsConverterProducer<HybridClaimsConverterOperator>.RegisteredClaimTypes = dictionary;
		}
	}
}
