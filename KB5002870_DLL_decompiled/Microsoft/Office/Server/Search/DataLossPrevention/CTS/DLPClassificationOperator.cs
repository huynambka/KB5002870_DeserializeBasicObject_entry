using System;
using System.Collections.Generic;
using Microsoft.Ceres.DataLossPrevention.Common;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators;
using Microsoft.Ceres.Evaluation.Operators.Graphs;
using Microsoft.Ceres.Evaluation.Operators.PlugIns;
using Microsoft.Ceres.Evaluation.Operators.Utilities;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Office.CompliancePolicy.Classification;

namespace Microsoft.Office.Server.Search.DataLossPrevention.CTS;

[Operator("DLPClassification")]
[Serializable]
public class DLPClassificationOperator : TypedOperatorBase<DLPClassificationOperator>, ITransformationBasedOperator, IDLPClassificationOperator
{
	internal const string ContentBucketFieldNameProp = "contentBucketField";

	internal const string IsDocumentFieldNameProp = "isDocumentField";

	private int maxRulePackageCacheCount = -1;

	private int maxRulePackageCacheStorage = -1;

	private int performanceMonitorPollPeriod = -1;

	private int rulePackageCachePollPeriod = -1;

	private int rulePackageCacheRetrievalWaitTime = -1;

	private bool useLazyRegexCompilation;

	private bool useMemoryToImprovePerformance = true;

	private string lastScanProperty = "ClassificationLastScan";

	private string countProperty = "ClassificationCount";

	private string confidenceProperty = "ClassificationConfidence";

	private string typeProperty = "ClassificationType";

	private string contextProperty = "ClassificationContext";

	public TransformationSpecification Specification { get; private set; }

	[Property(Name = "maxRulePackageCacheCount")]
	public int MaxRulePackageCacheCount
	{
		get
		{
			return maxRulePackageCacheCount;
		}
		set
		{
			maxRulePackageCacheCount = value;
		}
	}

	[Property(Name = "maxRulePackageCacheStorage")]
	public int MaxRulePackageCacheStorage
	{
		get
		{
			return maxRulePackageCacheStorage;
		}
		set
		{
			maxRulePackageCacheStorage = value;
		}
	}

	[Property(Name = "performanceMonitorPollPeriod")]
	public int PerformanceMonitorPollPeriod
	{
		get
		{
			return performanceMonitorPollPeriod;
		}
		set
		{
			performanceMonitorPollPeriod = value;
		}
	}

	[Property(Name = "rulePackageCachePollPeriod")]
	public int RulePackageCachePollPeriod
	{
		get
		{
			return rulePackageCachePollPeriod;
		}
		set
		{
			rulePackageCachePollPeriod = value;
		}
	}

	[Property(Name = "rulePackageCacheRetrievalWaitTime")]
	public int RulePackageCacheRetrievalWaitTime
	{
		get
		{
			return rulePackageCacheRetrievalWaitTime;
		}
		set
		{
			rulePackageCacheRetrievalWaitTime = value;
		}
	}

	[Property(Name = "useLazyRegexCompilation")]
	public bool UseLazyRegexCompilation
	{
		get
		{
			return useLazyRegexCompilation;
		}
		set
		{
			useLazyRegexCompilation = value;
		}
	}

	[Property(Name = "useMemoryToImprovePerformance")]
	public bool UseMemoryToImprovePerformance
	{
		get
		{
			return useMemoryToImprovePerformance;
		}
		set
		{
			useMemoryToImprovePerformance = value;
		}
	}

	[Property(Name = "characterProcessingLimit")]
	public long CharacterProcessingLimit { get; set; }

	[Property(Name = "lastScanProperty")]
	public string LastScanProperty
	{
		get
		{
			return lastScanProperty;
		}
		set
		{
			lastScanProperty = value;
		}
	}

	[Property(Name = "countProperty")]
	public string CountProperty
	{
		get
		{
			return countProperty;
		}
		set
		{
			countProperty = value;
		}
	}

	[Property(Name = "confidenceProperty")]
	public string ConfidenceProperty
	{
		get
		{
			return confidenceProperty;
		}
		set
		{
			confidenceProperty = value;
		}
	}

	[Property(Name = "typeProperty")]
	public string TypeProperty
	{
		get
		{
			return typeProperty;
		}
		set
		{
			typeProperty = value;
		}
	}

	[Property(Name = "contextProperty")]
	public string ContextProperty
	{
		get
		{
			return contextProperty;
		}
		set
		{
			contextProperty = value;
		}
	}

	[Property(Name = "contentField")]
	public string ContentField { get; set; }

	[Property(Name = "contentBucketField")]
	public string ContentBucketField { get; set; }

	[Property(Name = "isDocumentField")]
	public string IsDocumentFieldName { get; set; }

	[Property(Name = "managedPropertiesField")]
	public string ManagedPropertiesField { get; set; }

	[Property(Name = "pathField")]
	public string PathField { get; set; }

	[Property(Name = "propertiesField")]
	public string PropertiesField { get; set; }

	[Property(Name = "tenantIdField")]
	public string TenantIdField { get; set; }

	[Property(Name = "idField")]
	public string IdField { get; set; }

	[Property(Name = "fileExtensionField")]
	public string FileExtensionField { get; set; }

	[Property(Name = "contentClassField")]
	public string ContentClassField { get; set; }

	[Property(Name = "uniqueIdField")]
	public string UniqueIdField { get; set; }

	internal ClassificationConfiguration ClassificationConfiguration
	{
		get
		{
			ClassificationConfiguration classificationConfiguration = new ClassificationConfiguration();
			if (maxRulePackageCacheCount > 0)
			{
				classificationConfiguration.MaxRulePackageCacheCount = maxRulePackageCacheCount;
			}
			if (maxRulePackageCacheStorage > 0)
			{
				classificationConfiguration.MaxRulePackageCacheStorage = maxRulePackageCacheStorage;
			}
			if (performanceMonitorPollPeriod > 0)
			{
				classificationConfiguration.PerformanceMonitorPollPeriod = performanceMonitorPollPeriod;
			}
			if (rulePackageCachePollPeriod > 0)
			{
				classificationConfiguration.RulePackageCachePollPeriod = rulePackageCachePollPeriod;
			}
			if (rulePackageCacheRetrievalWaitTime > 0)
			{
				classificationConfiguration.RulePackageCacheRetrievalWaitTime = rulePackageCacheRetrievalWaitTime;
			}
			classificationConfiguration.UseLazyRegexCompilation = useLazyRegexCompilation;
			classificationConfiguration.UseMemoryToImprovePerformance = useMemoryToImprovePerformance;
			return classificationConfiguration;
		}
	}

	protected override void ValidateAndType(OperatorStatus status, IList<Edge> inputEdges)
	{
		bool flag = ValidationUtils.ValidateInputExists(status, inputEdges);
		flag &= ValidationUtils.ValidatePropertySet(status, ContentField, "contentField");
		flag &= ValidationUtils.ValidatePropertySet(status, ContentBucketField, "contentBucketField");
		flag &= ValidationUtils.ValidatePropertySet(status, ManagedPropertiesField, "managedPropertiesField");
		flag &= ValidationUtils.ValidatePropertySet(status, PathField, "pathField");
		flag &= ValidationUtils.ValidatePropertySet(status, PropertiesField, "propertiesField");
		flag &= ValidationUtils.ValidatePropertySet(status, TenantIdField, "tenantIdField");
		flag &= ValidationUtils.ValidatePropertySet(status, IdField, "idField");
		flag &= ValidationUtils.ValidatePropertySet(status, FileExtensionField, "fileExtensionField");
		flag &= ValidationUtils.ValidatePropertySet(status, ContentClassField, "contentClassField");
		flag &= ValidationUtils.ValidatePropertySet(status, CharacterProcessingLimit, "characterProcessingLimit");
		flag &= ValidationUtils.ValidatePropertySet(status, UniqueIdField, "uniqueIdField");
		if (flag && CharacterProcessingLimit <= 0)
		{
			ULS.SendTraceTag(18359843u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)10, "DLPClassificationOperator.ValidateAndType :: Invalid configuration for characterProcessingLimit: {0}", new object[1] { CharacterProcessingLimit });
			flag = false;
		}
		flag &= ValidationUtils.ValidateTypedInputFieldExistence(status, ContentField, (ITypeDescriptor)(object)TextualType.Singleton, inputEdges);
		flag &= ValidationUtils.ValidateTypedInputFieldExistence(status, ContentBucketField, (ITypeDescriptor)(object)BuiltInTypes.BucketType, inputEdges);
		flag &= ValidationUtils.ValidateTypedInputFieldExistence(status, ManagedPropertiesField, (ITypeDescriptor)(object)BuiltInTypes.BucketType, inputEdges);
		flag &= ValidationUtils.ValidateTypedInputFieldExistence(status, PathField, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
		flag &= ValidationUtils.ValidateTypedInputFieldExistence(status, PropertiesField, (ITypeDescriptor)(object)BuiltInTypes.BucketType, inputEdges);
		flag &= ValidationUtils.ValidateTypedInputFieldExistence(status, TenantIdField, (ITypeDescriptor)(object)BuiltInTypes.GuidType, inputEdges);
		flag &= ValidationUtils.ValidateTypedInputFieldExistence(status, IdField, (ITypeDescriptor)(object)BuiltInTypes.Int64Type, inputEdges);
		flag &= ValidationUtils.ValidateTypedInputFieldExistence(status, FileExtensionField, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges);
		if (flag & ValidationUtils.ValidateTypedInputFieldExistence(status, ContentClassField, (ITypeDescriptor)(object)BuiltInTypes.StringType, inputEdges))
		{
			Specification = new TransformationSpecification();
			Specification.AddAll(0, inputEdges[0].RecordSetType);
			status.SetSingleOutput(Specification.MakeOutputType());
		}
	}
}
