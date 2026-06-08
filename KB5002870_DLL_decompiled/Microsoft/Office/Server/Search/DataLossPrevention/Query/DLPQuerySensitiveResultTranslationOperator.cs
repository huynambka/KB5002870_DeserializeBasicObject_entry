using System;
using System.Collections.Generic;
using Microsoft.Ceres.DataLossPrevention.Common;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Office.Server.Search.DataLossPrevention.Common;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.DataLossPrevention.Query;

[Operator("DLPQuerySensitiveResultTranslation")]
[Serializable]
public class DLPQuerySensitiveResultTranslationOperator : TypedOperatorBase<DLPQuerySensitiveResultTranslationOperator>, ITransformationBasedOperator
{
	private static FASTClassificationStoreBase _store = null;

	private static object _lockObj = new object();

	[Property(Name = "cultureField")]
	public string CultureFieldName { get; set; }

	[Property(Name = "otherField")]
	public string OtherFieldName { get; set; }

	[Property(Name = "partitionIdField")]
	public string PartitionIdFieldName { get; set; }

	[Property(Name = "realmField")]
	public string RealmFieldName { get; set; }

	internal static FASTClassificationStoreBase Store
	{
		get
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Expected O, but got Unknown
			if (CustomClassificationUtils.IsUnifiedCustomClassificationEnabled())
			{
				return DLPUtilities.GetRuleStoreForQuery();
			}
			if (_store == null || _store.NeedToRefreshExternalCache(Guid.Empty))
			{
				lock (_lockObj)
				{
					if (_store == null || _store.NeedToRefreshExternalCache(Guid.Empty))
					{
						using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Create Old Rule Store for DLPQuerySensitiveResultTranslationOperator", TaggingUtilities.ReserveTag(18466182u), TaggingUtilities.ReserveTag(18466183u), TaggingUtilities.ReserveTag(18466184u), (SPLogType)1);
						_store = (FASTClassificationStoreBase)new FASTClassificationStore();
						sPReliabilityMonitor.Success();
					}
				}
			}
			return _store;
		}
	}

	public TransformationSpecification Specification { get; private set; }

	public DLPQuerySensitiveResultTranslationOperator()
	{
		CultureFieldName = "Culture";
		PartitionIdFieldName = "PartitionId";
		OtherFieldName = "Other";
		RealmFieldName = "Realm";
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		if (status == null)
		{
			throw new ArgumentNullException("status");
		}
		if (inputEdges == null)
		{
			throw new ArgumentNullException("inputEdges");
		}
		if (ValidationUtils.ValidateInputExists(status, inputEdges))
		{
			ValidationUtils.ValidateTypedInputFieldExistence(status, CultureFieldName, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, OtherFieldName, (ITypeDescriptor)(object)BuiltInTypes.BucketType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, PartitionIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			ValidationUtils.ValidateTypedInputFieldExistence(status, RealmFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
			Specification = new TransformationSpecification();
			Specification.AddAll(0, inputEdges[0].RecordSetType);
			status.SetSingleOutput(Specification.MakeOutputType());
		}
	}
}
