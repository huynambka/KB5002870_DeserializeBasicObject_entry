using System;
using System.Data;
using System.Globalization;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MiningDistribution : ISubordinateObject
{
	private DataRow miningDistributionRow;

	private MiningContentNode parentNode;

	private AdomdConnection connection;

	private PropertyCollection propertiesCollection;

	private MiningAttribute attribute;

	internal int ordinal;

	private MiningValue distValue;

	private int hashCode;

	private bool hashCodeCalculated;

	internal static string miningDistributionAttrNameColumn = "ATTRIBUTE_NAME";

	internal static string miningDistributionAttrValueColumn = "ATTRIBUTE_VALUE";

	internal static string miningDistributionSupportColumn = "SUPPORT";

	internal static string miningDistributionProbabilityColumn = "PROBABILITY";

	internal static string miningDistributionVarianceColumn = "VARIANCE";

	internal static string miningDistributionValueTypeColumn = "VALUETYPE";

	public MiningModel ParentMiningModel => parentNode.ParentMiningModel;

	public MiningContentNode ParentNode => parentNode;

	public string Name => AdomdUtils.GetProperty(miningDistributionRow, miningDistributionAttrNameColumn).ToString();

	public MiningAttribute Attribute
	{
		get
		{
			if (attribute == null)
			{
				string attributeDisplayName = AdomdUtils.GetProperty(miningDistributionRow, miningDistributionAttrNameColumn).ToString();
				attribute = new MiningAttribute(ParentMiningModel, attributeDisplayName);
			}
			return attribute;
		}
	}

	public MiningValue Value
	{
		get
		{
			if (distValue == null)
			{
				object property = AdomdUtils.GetProperty(miningDistributionRow, miningDistributionAttrValueColumn);
				int index = -1;
				if (ValueType == MiningValueType.Missing)
				{
					index = 0;
				}
				else if (ValueType == MiningValueType.Continuous)
				{
					index = 1;
				}
				distValue = new MiningValue(ValueType, index, property);
			}
			return distValue;
		}
	}

	public double Probability
	{
		get
		{
			object property = AdomdUtils.GetProperty(miningDistributionRow, miningDistributionProbabilityColumn);
			return Convert.ToDouble(property, CultureInfo.InvariantCulture);
		}
	}

	public double Variance
	{
		get
		{
			object property = AdomdUtils.GetProperty(miningDistributionRow, miningDistributionVarianceColumn);
			return Convert.ToDouble(property, CultureInfo.InvariantCulture);
		}
	}

	public double Support
	{
		get
		{
			object property = AdomdUtils.GetProperty(miningDistributionRow, miningDistributionSupportColumn);
			return Convert.ToDouble(property, CultureInfo.InvariantCulture);
		}
	}

	public MiningValueType ValueType => (MiningValueType)Convert.ToInt32(AdomdUtils.GetProperty(miningDistributionRow, miningDistributionValueTypeColumn).ToString(), CultureInfo.InvariantCulture);

	public PropertyCollection Properties
	{
		get
		{
			if (propertiesCollection == null)
			{
				propertiesCollection = new PropertyCollection(miningDistributionRow, this);
			}
			return propertiesCollection;
		}
	}

	object ISubordinateObject.Parent => parentNode;

	int ISubordinateObject.Ordinal => ordinal;

	Type ISubordinateObject.Type => typeof(MiningDistribution);

	internal MiningDistribution(AdomdConnection connection, DataRow miningDistributionRow, MiningContentNode parentNode)
	{
		this.connection = connection;
		this.miningDistributionRow = miningDistributionRow;
		this.parentNode = parentNode;
		propertiesCollection = null;
		distValue = null;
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
		return AdomdUtils.Equals(this, obj as ISubordinateObject);
	}

	public static bool operator ==(MiningDistribution o1, MiningDistribution o2)
	{
		return object.Equals(o1, o2);
	}

	public static bool operator !=(MiningDistribution o1, MiningDistribution o2)
	{
		return !(o1 == o2);
	}
}
