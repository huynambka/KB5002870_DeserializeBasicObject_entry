using System;
using BihConsumerInterop;
using Microsoft.Ceres.ContentEngine.NlpEvaluators;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Services.Diagnostics;
using Microsoft.Ceres.InteractionEngine.Operators.BuiltIn;
using Microsoft.Ceres.SearchCore.Admin.Model;
using Microsoft.Ceres.SearchCore.Services.Schema;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;

internal abstract class QueryNormalizerProducer<T> : ScopeIteratorProducerBase<T> where T : QueryNormalizerOperator<T>
{
	private static readonly BihConsumerRetail bihConsumerObject = new BihConsumerRetail(string.Empty, "QueryNormalizerProducer");

	private INodeLocal nodeLocal;

	private string nodeName;

	protected QueryNormalizerProducer(IEvaluationContext context)
		: base(context)
	{
	}

	protected override void Initialize()
	{
		base.Initialize();
		nodeLocal = ContextTransformationEvaluatorBinderSource.GetNodeLocal();
		nodeName = ((nodeLocal == null) ? "UnknownComponent" : nodeLocal.NodeProperties["Node.Name"].ToString());
	}

	protected string Normalize(Guid tenantId, Guid siteCollectionId, string indexSystem, string fieldName)
	{
		return GetPhysicalFieldName(tenantId, siteCollectionId, indexSystem, fieldName) ?? fieldName;
	}

	protected string Normalize(Guid tenantId, Guid siteCollectionId, string indexSystem, string fieldName, SchemaUsageAnalyzer classifier)
	{
		return GetPhysicalFieldName(tenantId, siteCollectionId, indexSystem, fieldName, classifier) ?? fieldName;
	}

	protected string GetPhysicalFieldName(Guid tenantId, Guid siteCollectionId, string indexSystem, string fieldName)
	{
		return GetPhysicalFieldName(tenantId, siteCollectionId, indexSystem, fieldName, null);
	}

	protected string GetPhysicalFieldName(Guid tenantId, Guid siteCollectionId, string indexSystem, string fieldName, SchemaUsageAnalyzer classifier)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		BehaviorPointData behaviorPointData = bihConsumerObject.BehaveAndGetData("QueryNormalizerProducer::Normalize");
		ISchemaCatalogLookup val = schemaCatalogLookup;
		if (behaviorPointData != null && string.Equals(behaviorPointData.String, "makeSchemaNull", StringComparison.InvariantCultureIgnoreCase))
		{
			val = null;
		}
		if (val == null)
		{
			Events.SendSchemaServiceNotAvailableEventForQueryNormalization();
			EvaluationException ex = new EvaluationException("Query normalization failed since schema service was not available.");
			ex.NodeName = nodeName;
			throw ex;
		}
		int schemaId = schemaCatalogLookup.GetSchemaId(tenantId, siteCollectionId, indexSystem);
		string physicalFieldName = schemaCatalogLookup.GetPhysicalFieldName(schemaId, fieldName);
		if (classifier != null)
		{
			IndexSystemField indexField = schemaCatalogLookup.GetIndexField(schemaId, fieldName);
			classifier.ClassifyProperty(schemaId, fieldName, physicalFieldName, (indexField != null) ? indexField.Pid : 0);
		}
		return physicalFieldName;
	}

	protected bool IsSortableField(Guid tenantId, Guid siteCollectionId, string indexSystem, string fieldName)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		ISchemaCatalogLookup val = schemaCatalogLookup;
		if (val == null)
		{
			Events.SendSchemaServiceNotAvailableEventForQueryNormalization();
			EvaluationException ex = new EvaluationException("Sortability check failed since schema service was not available.");
			ex.NodeName = nodeName;
			throw ex;
		}
		int schemaId = schemaCatalogLookup.GetSchemaId(tenantId, siteCollectionId, indexSystem);
		IndexSystemField indexField = schemaCatalogLookup.GetIndexField(schemaId, fieldName);
		if (indexField != null)
		{
			return (int)indexField.Sortable == 1;
		}
		return false;
	}
}
