using System;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.Server.Search.Administration.TopologyExport;

public sealed class QueryTopologySettings
{
	private List<PropertyStoreSettings> propertyStores;

	private List<QueryPartitionSettings> partitions;

	public List<PropertyStoreSettings> PropertyStores
	{
		get
		{
			if (propertyStores == null)
			{
				propertyStores = new List<PropertyStoreSettings>();
			}
			return propertyStores;
		}
	}

	public List<QueryPartitionSettings> Partitions
	{
		get
		{
			if (partitions == null)
			{
				partitions = new List<QueryPartitionSettings>();
			}
			return partitions;
		}
	}

	internal void FromXml(XmlNode xmlNode, XmlNamespaceManager nsmgr)
	{
		propertyStores = new List<PropertyStoreSettings>();
		foreach (XmlNode item in xmlNode.SelectNodes("./t:PropertyStores/t:PropertyStore", nsmgr))
		{
			PropertyStoreSettings propertyStoreSettings = new PropertyStoreSettings();
			propertyStoreSettings.FromXml(item);
			propertyStores.Add(propertyStoreSettings);
		}
		partitions = new List<QueryPartitionSettings>();
		foreach (XmlNode item2 in xmlNode.SelectNodes("./t:QueryPartitions/t:QueryPartition", nsmgr))
		{
			QueryPartitionSettings queryPartitionSettings = new QueryPartitionSettings();
			queryPartitionSettings.FromXml(item2, propertyStores, nsmgr);
			partitions.Add(queryPartitionSettings);
		}
	}

	internal void WriteXml(XmlWriter writer, TopologySettingsXmlOptions options)
	{
		writer.WriteStartElement("PropertyStores");
		foreach (PropertyStoreSettings propertyStore in PropertyStores)
		{
			writer.WriteStartElement("PropertyStore");
			propertyStore.WriteXml(writer, options);
			writer.WriteEndElement();
		}
		writer.WriteEndElement();
		writer.WriteStartElement("QueryPartitions");
		foreach (QueryPartitionSettings partition in Partitions)
		{
			writer.WriteStartElement("QueryPartition");
			partition.WriteXml(writer, options);
			writer.WriteEndElement();
		}
		writer.WriteEndElement();
	}

	internal void Validate()
	{
		if (Partitions.Count < 1 || Partitions.Count > 256)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.InvalidNumberOfIndexPartitions));
		}
		foreach (QueryPartitionSettings partition in Partitions)
		{
			if (partition.QueryComponents.Count == 0)
			{
				throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.QueryComponentsAreNotCreated));
			}
			if (partition.PropertyStore == null)
			{
				throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.PropertyStoreIsNotSet));
			}
		}
	}
}
