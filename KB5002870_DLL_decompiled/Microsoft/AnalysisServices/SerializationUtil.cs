using System;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

internal class SerializationUtil
{
	private class NestedUtil
	{
		internal static readonly SerializationUtil instance;

		static NestedUtil()
		{
			instance = new SerializationUtil();
		}
	}

	private const DesignXmlSerializerOptions SerializerOptions = (DesignXmlSerializerOptions)15;

	private static readonly JaXmlSerializer SerializerFullWithReadOnly;

	private static readonly JaXmlSerializer SerializerFullWithoutReadOnly;

	private static readonly JaXmlSerializer SerializerPartialWithReadOnly;

	private static readonly JaXmlSerializer SerializerPartialWithoutReadOnly;

	public static SerializationUtil Utility => NestedUtil.instance;

	private SerializationUtil()
	{
	}

	static SerializationUtil()
	{
		//IL_0669: Unknown result type (might be due to invalid IL or missing references)
		//IL_0673: Expected O, but got Unknown
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Expected O, but got Unknown
		//IL_0683: Unknown result type (might be due to invalid IL or missing references)
		//IL_068d: Expected O, but got Unknown
		//IL_0690: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Expected O, but got Unknown
		XmlAttributeOverrides xmlAttributeOverrides = new XmlAttributeOverrides();
		XmlAttributeOverrides xmlAttributeOverrides2 = new XmlAttributeOverrides();
		XmlAttributeOverrides xmlAttributeOverrides3 = new XmlAttributeOverrides();
		XmlAttributes attributes = new XmlAttributes
		{
			XmlIgnore = true
		};
		AddXmlAttributes(typeof(AggregationDesign), "EstimatedPerformanceGain", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Cube), "MeasureGroups", attributes, null, xmlAttributeOverrides2, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Cube), "MdxScripts", attributes, null, xmlAttributeOverrides2, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Cube), "Perspectives", attributes, null, xmlAttributeOverrides2, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Cube), "CubePermissions", attributes, null, xmlAttributeOverrides2, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Database), "Assemblies", attributes, null, xmlAttributeOverrides2, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Database), "Cubes", attributes, null, xmlAttributeOverrides2, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Database), "DatabasePermissions", attributes, null, xmlAttributeOverrides2, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Database), "DataSources", attributes, null, xmlAttributeOverrides2, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Database), "DataSourceViews", attributes, null, xmlAttributeOverrides2, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Database), "Dimensions", attributes, null, xmlAttributeOverrides2, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Database), "EstimatedSize", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Database), "LastUpdate", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Database), "MiningStructures", attributes, null, xmlAttributeOverrides2, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Database), "Roles", attributes, null, xmlAttributeOverrides2, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Database), "ImagePath", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Database), "ImageUniqueID", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Database), "ImageUrl", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Database), "Version", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(DataSource), "ConnectionStringSecurity", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(DataSource), "DataSourcePermissions", attributes, null, xmlAttributeOverrides2, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Dimension), "CurrentStorageMode", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Dimension), "DimensionPermissions", attributes, null, xmlAttributeOverrides2, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Dimension), "ProcessingRecommendation", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Dimension), "CurrentStringStoresCompatibilityLevel", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Dimension), "ProcessingState", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(DimensionAttribute), "ProcessingState", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(DimensionAttribute), "AttributeHierarchyProcessingState", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Hierarchy), "ProcessingState", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Hierarchy), "StructureType", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Partition), "CurrentStringStoresCompatibilityLevel", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(ImpersonationInfo), "ImpersonationInfoSecurity", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(MajorObject), "CreatedTimestamp", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(MajorObject), "LastSchemaUpdate", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(MeasureGroup), "AggregationDesigns", attributes, null, xmlAttributeOverrides2, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(MeasureGroup), "EstimatedSize", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(MeasureGroup), "Partitions", attributes, null, xmlAttributeOverrides2, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(ReferenceMeasureGroupDimension), "ProcessingState", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(MiningModel), "MiningModelPermissions", attributes, null, xmlAttributeOverrides2, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(MiningStructure), "MiningModels", attributes, null, xmlAttributeOverrides2, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(MiningStructure), "MiningStructurePermissions", attributes, null, xmlAttributeOverrides2, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(MiningStructure), "HoldoutActualSize", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Partition), "CurrentStorageMode", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Partition), "EstimatedSize", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(ProcessableMajorObject), "LastProcessed", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(ProcessableMajorObject), "State", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Relationship), "ProcessingState", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Server), "Assemblies", attributes, null, xmlAttributeOverrides2, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Server), "Databases", attributes, null, xmlAttributeOverrides2, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Server), "Edition", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Server), "EditionID", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Server), "ProductLevel", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Server), "ProductName", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Server), "Roles", attributes, null, xmlAttributeOverrides2, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Server), "ServerMode", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Server), "DefaultCompatibilityLevel", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Server), "ServerLocation", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Server), "Traces", attributes, null, xmlAttributeOverrides2, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(Server), "Version", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(ServerProperty), "Type", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(ServerProperty), "DefaultValue", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(ServerProperty), "PendingValue", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(ServerProperty), "RequiresRestart", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(ServerProperty), "IsReadOnly", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(ServerProperty), "DisplayFlag", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(ServerProperty), "Category", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		AddXmlAttributes(typeof(ServerProperty), "Units", attributes, xmlAttributeOverrides, null, xmlAttributeOverrides3);
		SerializerFullWithReadOnly = new JaXmlSerializer((DesignXmlSerializerOptions)15);
		SerializerFullWithoutReadOnly = new JaXmlSerializer(xmlAttributeOverrides, (DesignXmlSerializerOptions)15);
		SerializerPartialWithReadOnly = new JaXmlSerializer(xmlAttributeOverrides2, (DesignXmlSerializerOptions)15);
		SerializerPartialWithoutReadOnly = new JaXmlSerializer(xmlAttributeOverrides3, (DesignXmlSerializerOptions)15);
	}

	private static void AddXmlAttributes(Type type, string member, XmlAttributes attributes, XmlAttributeOverrides o1, XmlAttributeOverrides o2, XmlAttributeOverrides o3)
	{
		if (o1 == null)
		{
			o2.Add(type, member, attributes);
		}
		else
		{
			o1.Add(type, member, attributes);
		}
		o3.Add(type, member, attributes);
	}

	internal JaXmlSerializer GetSerializer(bool writeMajorChildren, bool writeReadOnlyProperties)
	{
		if (writeMajorChildren)
		{
			if (!writeReadOnlyProperties)
			{
				return SerializerFullWithoutReadOnly;
			}
			return SerializerFullWithReadOnly;
		}
		if (!writeReadOnlyProperties)
		{
			return SerializerPartialWithoutReadOnly;
		}
		return SerializerPartialWithReadOnly;
	}

	internal JaXmlSerializer GetSerializer(ObjectExpansion expansion)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)expansion != 0)
		{
			return SerializerPartialWithoutReadOnly;
		}
		return SerializerFullWithoutReadOnly;
	}

	internal JaXmlSerializer GetSerializerFullWithReadOnly()
	{
		return SerializerFullWithReadOnly;
	}
}
