using System;
using System.Data;
using System.Globalization;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MiningService : IAdomdBaseObject, IMetadataObject
{
	private BaseObjectData baseData;

	private DateTime populationTime;

	private MiningServiceParameterCollection miningServiceParameters;

	private PropertyCollection propertyCollection;

	private int hashCode;

	private bool hashCodeCalculated;

	internal static string miningServiceNameColumn = "SERVICE_NAME";

	internal static string miningServiceNameRest = miningServiceNameColumn;

	internal static string descriptionColumn = "DESCRIPTION";

	internal static string viewerTypeColumn = "VIEWER_TYPE";

	internal static string displayNameColumn = "SERVICE_DISPLAY_NAME";

	internal static string guidColumn = "GUID";

	internal static string predictionLimitColumn = "PREDICTION_LIMIT";

	internal static string supportedDistributionFlagsColumn = "SUPPORTED_DISTRIBUTION_FLAGS";

	internal static string supportedInputContentTypesColumn = "SUPPORTED_INPUT_CONTENT_TYPES";

	internal static string supportedPredictionContentTypesColumn = "SUPPORTED_PREDICTION_CONTENT_TYPES";

	internal static string supportedModelingFlagsColumn = "SUPPORTED_MODELING_FLAGS";

	internal static string trainingComplexityColumn = "TRAINING_COMPLEXITY";

	internal static string predictionComplexityColumn = "PREDICTION_COMPLEXITY";

	internal static string expectedQualityColumn = "EXPECTED_QUALITY";

	internal static string scalingColumn = "SCALING";

	internal static string controlColumn = "CONTROL";

	internal static string allowIncrementalInsertColumn = "ALLOW_INCREMENTAL_INSERT";

	internal static string allowPMMLInitializationColumn = "ALLOW_PMML_INITIALIZATION";

	internal static string allowDuplicateKeyColumn = "ALLOW_DUPLICATE_KEY";

	internal static string supportsDMDimensionsColumn = "MSOLAP_SUPPORTS_DATA_MINING_DIMENSIONS";

	internal static string supportsDrillthroughColumn = "MSOLAP_SUPPORTS_DRILLTHROUGH";

	public string Name => AdomdUtils.GetProperty(MiningServiceRow, miningServiceNameColumn).ToString();

	public string Description => AdomdUtils.GetProperty(MiningServiceRow, descriptionColumn).ToString();

	public string ViewerType => AdomdUtils.GetProperty(MiningServiceRow, viewerTypeColumn).ToString();

	public string DisplayName => AdomdUtils.GetProperty(MiningServiceRow, displayNameColumn).ToString();

	public string Guid => AdomdUtils.GetProperty(MiningServiceRow, guidColumn).ToString();

	public int PredictionLimit => Convert.ToInt32(AdomdUtils.GetProperty(MiningServiceRow, predictionLimitColumn).ToString(), 10);

	public MiningServiceTrainingComplexity TrainingComplexity => (MiningServiceTrainingComplexity)Convert.ToInt32(AdomdUtils.GetProperty(MiningServiceRow, trainingComplexityColumn).ToString(), 10);

	public MiningServicePredictionComplexity PredictionComplexity => (MiningServicePredictionComplexity)Convert.ToInt32(AdomdUtils.GetProperty(MiningServiceRow, predictionComplexityColumn).ToString(), 10);

	public MiningServiceExpectedQuality ExpectedQuality => (MiningServiceExpectedQuality)Convert.ToInt32(AdomdUtils.GetProperty(MiningServiceRow, expectedQualityColumn).ToString(), 10);

	public MiningServiceScaling Scaling => (MiningServiceScaling)Convert.ToInt32(AdomdUtils.GetProperty(MiningServiceRow, scalingColumn).ToString(), 10);

	public MiningServiceControl Control => (MiningServiceControl)Convert.ToInt32(AdomdUtils.GetProperty(MiningServiceRow, controlColumn).ToString(), 10);

	public bool AllowsIncrementalInsert => Convert.ToBoolean(AdomdUtils.GetProperty(MiningServiceRow, allowIncrementalInsertColumn), CultureInfo.InvariantCulture);

	public bool AllowsPMMLInitialization => Convert.ToBoolean(AdomdUtils.GetProperty(MiningServiceRow, allowPMMLInitializationColumn), CultureInfo.InvariantCulture);

	public bool AllowsDuplicateKey => Convert.ToBoolean(AdomdUtils.GetProperty(MiningServiceRow, allowDuplicateKeyColumn), CultureInfo.InvariantCulture);

	public bool SupportsDMDimensions => Convert.ToBoolean(AdomdUtils.GetProperty(MiningServiceRow, supportsDMDimensionsColumn), CultureInfo.InvariantCulture);

	public bool SupportsDrillthrough => Convert.ToBoolean(AdomdUtils.GetProperty(MiningServiceRow, supportsDrillthroughColumn), CultureInfo.InvariantCulture);

	public MiningColumnDistribution[] SupportedDistributionFlags
	{
		get
		{
			string text = AdomdUtils.GetProperty(MiningServiceRow, supportedDistributionFlagsColumn).ToString();
			string[] array = text.Split(',');
			MiningColumnDistribution[] array2 = new MiningColumnDistribution[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				string text2 = array[i];
				array2[i] = MiningModelColumn.DistributionFromString(text2.Trim());
			}
			return array2;
		}
	}

	public string[] SupportedInputContentTypes
	{
		get
		{
			string text = AdomdUtils.GetProperty(MiningServiceRow, supportedInputContentTypesColumn).ToString();
			string[] array = text.Split(',');
			string[] array2 = new string[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				string text2 = array[i];
				array2[i] = text2.Trim();
			}
			return array2;
		}
	}

	public string[] SupportedPredictionContentTypes
	{
		get
		{
			string text = AdomdUtils.GetProperty(MiningServiceRow, supportedPredictionContentTypesColumn).ToString();
			string[] array = text.Split(',');
			string[] array2 = new string[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				string text2 = array[i];
				array2[i] = text2.Trim();
			}
			return array2;
		}
	}

	public string[] SupportedModelingFlags
	{
		get
		{
			string text = AdomdUtils.GetProperty(MiningServiceRow, supportedModelingFlagsColumn).ToString();
			string[] array = text.Split(',');
			string[] array2 = new string[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				string text2 = array[i];
				array2[i] = text2.Trim();
			}
			return array2;
		}
	}

	public AdomdConnection ParentConnection => Connection;

	public MiningServiceParameterCollection AvailableParameters
	{
		get
		{
			if (miningServiceParameters == null)
			{
				miningServiceParameters = new MiningServiceParameterCollection(Connection, this);
			}
			else
			{
				miningServiceParameters.CollectionInternal.CheckCache();
			}
			return miningServiceParameters;
		}
	}

	public PropertyCollection Properties
	{
		get
		{
			if (propertyCollection == null)
			{
				propertyCollection = new PropertyCollection(MiningServiceRow, this);
			}
			return propertyCollection;
		}
	}

	AdomdConnection IAdomdBaseObject.Connection => baseData.Connection;

	bool IAdomdBaseObject.IsMetadata
	{
		get
		{
			return baseData.IsMetadata;
		}
		set
		{
			baseData.IsMetadata = value;
		}
	}

	object IAdomdBaseObject.MetadataData
	{
		get
		{
			return baseData.MetadataData;
		}
		set
		{
			baseData.MetadataData = value;
		}
	}

	IAdomdBaseObject IAdomdBaseObject.ParentObject
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	string IAdomdBaseObject.CubeName => Name;

	SchemaObjectType IAdomdBaseObject.SchemaObjectType => SchemaObjectType.ObjectTypeDimension;

	string IAdomdBaseObject.InternalUniqueName => Name;

	AdomdConnection IMetadataObject.Connection => Connection;

	string IMetadataObject.Catalog => baseData.Catalog;

	string IMetadataObject.SessionId => baseData.SessionID;

	string IMetadataObject.CubeName => Name;

	string IMetadataObject.UniqueName => Name;

	Type IMetadataObject.Type => typeof(MiningService);

	internal DataRow MiningServiceRow => (DataRow)baseData.MetadataData;

	internal DateTime PopulatedTime => populationTime;

	private AdomdConnection Connection => baseData.Connection;

	internal MiningService(DataRow miningServiceRow, AdomdConnection connection, DateTime populationTime, string catalog, string sessionId)
	{
		baseData = new BaseObjectData(connection, isMetadata: true, null, miningServiceRow, null, null, catalog, sessionId);
		this.populationTime = populationTime;
	}

	public override string ToString()
	{
		return Name;
	}

	public override int GetHashCode()
	{
		if (!hashCodeCalculated)
		{
			hashCode = AdomdUtils.GetHashCode(this);
			hashCodeCalculated = true;
		}
		return hashCode;
	}

	public override bool Equals(object obj)
	{
		return AdomdUtils.Equals(this, obj as IMetadataObject);
	}

	public static bool operator ==(MiningService o1, MiningService o2)
	{
		return object.Equals(o1, o2);
	}

	public static bool operator !=(MiningService o1, MiningService o2)
	{
		return !(o1 == o2);
	}
}
