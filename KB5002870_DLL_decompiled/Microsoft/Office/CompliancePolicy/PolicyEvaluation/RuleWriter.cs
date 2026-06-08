using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

internal class RuleWriter
{
	private readonly IVersionTable versionTable;

	public RuleWriter(IVersionTable versionTable)
	{
		this.versionTable = versionTable;
	}

	public void WriteToStream(RulePackageData data, Stream stream)
	{
		ArgumentValidator.ThrowIfNull("data", data);
		ArgumentValidator.ThrowIfNull("stream", stream);
		ArgumentValidator.ThrowIfNull("data.Rules", data.Rule);
		Version minVersion = VersionHelper.CalculateMinimumRequiredVersion(data, versionTable);
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.OmitXmlDeclaration = true;
		XmlWriterSettings settings = xmlWriterSettings;
		using XmlWriter writer = XmlWriter.Create(stream, settings);
		Write(data, minVersion, writer);
	}

	public string GetRuleXml(RulePackageData data)
	{
		using MemoryStream memoryStream = new MemoryStream();
		WriteToStream(data, memoryStream);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		using StreamReader streamReader = new StreamReader(memoryStream);
		return streamReader.ReadToEnd();
	}

	private void Write(RulePackageData data, Version minVersion, XmlWriter writer)
	{
		writer.WriteStartElement("rule");
		writer.WriteAttributeString("name", data.Rule.Name);
		Write(data.Rule.AttributeData, writer, "name");
		writer.WriteStartElement("version");
		writer.WriteAttributeString("requiredMinVersion", minVersion.ToString());
		Write(data.Rule, writer);
		Write(data.PropertiesData, writer);
		writer.WriteEndElement();
		writer.WriteEndElement();
	}

	private void Write(PolicyRuleData data, XmlWriter writer)
	{
		if (data.RuleTags != null && data.RuleTags.Count > 0)
		{
			writer.WriteStartElement("tags");
			data.RuleTags.ForEach(delegate(Dictionary<string, string> item)
			{
				writer.WriteStartElement("tag");
				Write(item, writer);
				writer.WriteEndElement();
			});
			writer.WriteEndElement();
		}
		writer.WriteStartElement("condition");
		Write(data.ConditionData, writer);
		writer.WriteEndElement();
		Write(data.ActionsData, writer);
	}

	private void Write(ConditionData data, XmlWriter writer)
	{
		writer.WriteStartElement(data.Name);
		Write(data.Properties, writer);
		if (GetCount(data.TextEntries) != 0 && GetCount(data.KeyValueEntries) != 0)
		{
			throw new CompliancePolicyValidationException($"Condition data cannot contain text and key value pair entries. Condition = {data.Name}");
		}
		foreach (string item in data.TextEntries ?? EmptyCollections<string>.EmptyList)
		{
			writer.WriteStartElement("value");
			writer.WriteValue(item);
			writer.WriteEndElement();
		}
		foreach (List<KeyValuePair<string, string>> item2 in data.KeyValueEntries ?? EmptyCollections<List<KeyValuePair<string, string>>>.EmptyList)
		{
			writer.WriteStartElement("keyValues");
			item2.ForEach(delegate(KeyValuePair<string, string> pair)
			{
				writer.WriteStartElement("keyValue");
				writer.WriteAttributeString("key", pair.Key);
				writer.WriteAttributeString("value", pair.Value);
				writer.WriteEndElement();
			});
			writer.WriteEndElement();
		}
		foreach (ConditionData item3 in data.SubConditionsData ?? EmptyCollections<ConditionData>.EmptyList)
		{
			Write(item3, writer);
		}
		writer.WriteEndElement();
	}

	private void Write(IEnumerable<ActionData> data, XmlWriter writer)
	{
		foreach (ActionData item in data ?? Enumerable.Empty<ActionData>())
		{
			Write(item, writer);
		}
	}

	private void Write(ActionData data, XmlWriter writer)
	{
		writer.WriteStartElement("action");
		writer.WriteAttributeString("name", data.Name);
		Write(data.Properties, writer, "name");
		Write(data.Arguments, writer);
		writer.WriteEndElement();
	}

	private void Write(PropertiesPackageData data, XmlWriter writer)
	{
		if (data != null && (GetCount(data.FunctionalPropertiesData) != 0 || GetCount(data.NumericPropertiesData) != 0 || GetCount(data.TextPropertiesData) != 0 || GetCount(data.TextScanPropertiesData) != 0))
		{
			writer.WriteStartElement("properties");
			(data.FunctionalPropertiesData ?? EmptyCollections<FunctionalProcessorData>.EmptyList).ForEach(delegate(FunctionalProcessorData item)
			{
				Write(item, writer);
			});
			(data.TextPropertiesData ?? EmptyCollections<TextFeatureExtractorData>.EmptyList).ForEach(delegate(TextFeatureExtractorData item)
			{
				Write(item, writer);
			});
			(data.NumericPropertiesData ?? EmptyCollections<NumericFeatureExtractorData>.EmptyList).ForEach(delegate(NumericFeatureExtractorData item)
			{
				Write(item, writer);
			});
			(data.TextScanPropertiesData ?? EmptyCollections<TextScanProcessorData>.EmptyList).ForEach(delegate(TextScanProcessorData item)
			{
				Write(item, writer);
			});
			writer.WriteEndElement();
		}
	}

	private void Write(FunctionalProcessorData data, XmlWriter writer)
	{
		writer.WriteStartElement("functionalProperty");
		writer.WriteAttributeString("id", data.Id);
		writer.WriteAttributeString("extractor", data.Name);
		Write(data.Properties, writer, "id", "extractor");
		writer.WriteEndElement();
	}

	private void Write(TextScanProcessorData data, XmlWriter writer)
	{
		writer.WriteStartElement("textScanProperty");
		writer.WriteAttributeString("id", data.Id);
		writer.WriteAttributeString("extractor", data.Name);
		Write(data.Properties, writer, "id", "extractor");
		if (!string.IsNullOrEmpty(data.Value))
		{
			writer.WriteStartElement("value");
			writer.WriteValue(data.Value);
			writer.WriteEndElement();
		}
		writer.WriteEndElement();
	}

	private void Write(TextFeatureExtractorData data, XmlWriter writer)
	{
		writer.WriteStartElement("textProperty");
		writer.WriteAttributeString("id", data.Id);
		writer.WriteAttributeString("extractor", data.Name);
		Write(data.Properties, writer, "id", "extractor");
		writer.WriteEndElement();
	}

	private void Write(NumericFeatureExtractorData data, XmlWriter writer)
	{
		writer.WriteStartElement("numericProperty");
		writer.WriteAttributeString("id", data.Id);
		writer.WriteAttributeString("extractor", data.Name);
		Write(data.Properties, writer, "id", "extractor");
		writer.WriteEndElement();
	}

	private void Write(List<ArgumentData> data, XmlWriter writer)
	{
		foreach (ArgumentData item in data ?? EmptyCollections<ArgumentData>.EmptyList)
		{
			if (GetCount(item.Values) > 0 && !string.IsNullOrEmpty(item.Value))
			{
				throw new CompliancePolicyValidationException(string.Format("Argument data cannot contain both value and values. Value = {0}, Values = {1}", item.Value, string.Join(";", item.Values)));
			}
			writer.WriteStartElement("argument");
			if (GetCount(item.Values) <= 0)
			{
				if (string.IsNullOrEmpty(item.Value))
				{
					writer.WriteAttributeString("value", string.Empty);
				}
				else
				{
					writer.WriteAttributeString("value", item.Value);
				}
			}
			else
			{
				item.Values.ForEach(delegate(string item)
				{
					writer.WriteStartElement("value");
					writer.WriteValue(item);
					writer.WriteEndElement();
				});
			}
			writer.WriteEndElement();
		}
	}

	private void Write(IDictionary<string, string> data, XmlWriter writer, params string[] keysToSkip)
	{
		if (data == null)
		{
			return;
		}
		keysToSkip = keysToSkip ?? EmptyCollections<string>.EmptyArray;
		foreach (KeyValuePair<string, string> item in data.Where((KeyValuePair<string, string> item) => !keysToSkip.Contains(item.Key)))
		{
			writer.WriteAttributeString(item.Key, item.Value);
		}
	}

	private int GetCount<T>(List<T> list)
	{
		return list?.Count ?? 0;
	}
}
