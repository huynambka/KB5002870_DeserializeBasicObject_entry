using System;
using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.NlpOperators;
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

[Operator("DLPQuerySensitiveTypeTranslation")]
[Serializable]
public class DLPQuerySensitiveTypeTranslationOperator : ScopeIteratorOperatorBase<DLPQuerySensitiveTypeTranslationOperator>
{
	private static FASTClassificationStoreBase _store = null;

	private static object _lockObj = new object();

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
						using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Create Old Rule Store for DLPQuerySensitiveTypeTranslationOperator", TaggingUtilities.ReserveTag(18466185u), TaggingUtilities.ReserveTag(18466186u), TaggingUtilities.ReserveTag(18466187u), (SPLogType)1);
						_store = (FASTClassificationStoreBase)new FASTClassificationStore();
						sPReliabilityMonitor.Success();
					}
				}
			}
			return _store;
		}
	}

	[Property(Name = "selectPropertiesFieldName")]
	public string SelectPropertiesFieldName { get; set; }

	[Property(Name = "tenantIdFieldName")]
	public string TenantIdFieldName { get; set; }

	[Property(Name = "propertyBagField")]
	public string PropertyBagFieldName { get; set; }

	public DLPQuerySensitiveTypeTranslationOperator()
	{
		base.QueryTreeFieldName = "QueryTree";
		base.OperatorMode = "ScopeIteration";
		base.ScopeNodeProcessMode = "ScopeNode";
		base.ScopesProvider = "Property";
		SelectPropertiesFieldName = "SelectProperties";
		TenantIdFieldName = "TenantId";
		PropertyBagFieldName = "PropertyBag";
		base.Scopes = new string[6] { "SensitiveType", "SensitiveMatchCount", "SensitiveMatchConfidence", "ClassificationType", "ClassificationCount", "ClassificationConfidence" };
	}

	protected override void ValidateProperties(OperatorStatus status, IList<Edge> inputEdges)
	{
		ValidationUtils.ValidateTypedInputFieldExistence(status, SelectPropertiesFieldName, (ITypeDescriptor)(object)BuiltInTypes.ListType((ITypeDescriptor)(object)BuiltInTypes.StringType), inputEdges);
		ValidationUtils.ValidateTypedInputFieldExistence(status, TenantIdFieldName, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
		ValidationUtils.ValidateTypedInputFieldExistence(status, PropertyBagFieldName, (ITypeDescriptor)(object)BuiltInTypes.BucketType, inputEdges);
	}
}
