using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DataSetValidation : IBinarySerializable
{
	internal const string _msDataNamespaceUri = "urn:schemas-microsoft-com:xml-msdata";

	internal const string _true = "true";

	private const string _multipleDataSetsXPathTemplate = "(namespace-uri(.)='{0}' and local-name(.)='{1}')";

	internal static readonly XmlQualifiedName _isDataSetAttributeName = new XmlQualifiedName("IsDataSet", "urn:schemas-microsoft-com:xml-msdata");

	internal static readonly XmlQualifiedName _primaryKeyAttributeName = new XmlQualifiedName("PrimaryKey", "urn:schemas-microsoft-com:xml-msdata");

	internal static readonly XmlQualifiedName _autoIncrementAttributeName = new XmlQualifiedName("AutoIncrement", "urn:schemas-microsoft-com:xml-msdata");

	internal static readonly XmlQualifiedName _autoIncrementSeedAttributeName = new XmlQualifiedName("AutoIncrementSeed", "urn:schemas-microsoft-com:xml-msdata");

	internal static readonly XmlQualifiedName _autoIncrementStepAttributeName = new XmlQualifiedName("AutoIncrementStep", "urn:schemas-microsoft-com:xml-msdata");

	internal static readonly XmlQualifiedName _readOnlyAttributeName = new XmlQualifiedName("ReadOnly", "urn:schemas-microsoft-com:xml-msdata");

	internal static readonly XmlQualifiedName _isNestedAttributeName = new XmlQualifiedName("IsNested", "urn:schemas-microsoft-com:xml-msdata");

	private List<DataSetConstraint> _dataSetConstraints;

	private List<DataSetRule> _dataSetRules;

	private ParsedXPath _dataSetNamesXPath;

	private DataSetValidation(List<DataSetConstraint> dataSetConstraints, List<DataSetRule> dataSetRules, List<XmlQualifiedName> dataSetNames, Solution solution)
	{
		_dataSetConstraints = dataSetConstraints;
		_dataSetRules = dataSetRules;
		if (dataSetNames.Count <= 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder("//*[");
		string value = string.Empty;
		foreach (XmlQualifiedName dataSetName in dataSetNames)
		{
			stringBuilder.Append(value);
			stringBuilder.AppendFormat("(namespace-uri(.)='{0}' and local-name(.)='{1}')", dataSetName.Namespace, dataSetName.Name);
			value = " or ";
		}
		stringBuilder.Append("]");
		_dataSetNamesXPath = solution.XPathManager.CreateXPath(stringBuilder.ToString(), new XmlNamespaceManager(new NameTable()), ConverterLogId.ConverterXPathParsingFailedDataAdapters, ConverterLogLocation.NoInformation());
	}

	private DataSetValidation()
	{
	}

	internal DataSetValidation(EnhancedBinaryReader reader, Solution solution)
	{
		Deserialize(reader, solution);
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_dataSetConstraints.Count);
		foreach (DataSetConstraint dataSetConstraint in _dataSetConstraints)
		{
			if (dataSetConstraint is DataSetKeyConstraint)
			{
				writer.Write(1);
			}
			else if (dataSetConstraint is DataSetUniqueConstraint)
			{
				writer.Write(0);
			}
			else if (dataSetConstraint is DataSetKeyRefConstraint)
			{
				writer.Write(2);
			}
			dataSetConstraint.Serialize(writer);
		}
		writer.Write(_dataSetRules.Count);
		foreach (DataSetRule dataSetRule in _dataSetRules)
		{
			if (dataSetRule is DataSetAutoIncrementRule)
			{
				writer.Write(0);
			}
			else if (dataSetRule is DataSetReadOnlyRule)
			{
				writer.Write(1);
			}
			dataSetRule.Serialize(writer);
		}
		writer.Write(_dataSetNamesXPath != null);
		if (_dataSetNamesXPath != null)
		{
			ParsedXPath.SerializationHelper.Serialize(writer, _dataSetNamesXPath);
		}
	}

	internal void Deserialize(EnhancedBinaryReader reader, Solution solution)
	{
		int num = reader.ReadInt32();
		_dataSetConstraints = new List<DataSetConstraint>();
		for (int i = 0; i < num; i++)
		{
			DataSetConstraint item = null;
			switch ((DataSetConstraintType)reader.ReadInt32())
			{
			case DataSetConstraintType.Unique:
				item = new DataSetUniqueConstraint(reader, solution);
				break;
			case DataSetConstraintType.Key:
				item = new DataSetKeyConstraint(reader, solution);
				break;
			case DataSetConstraintType.KeyRef:
				item = new DataSetKeyRefConstraint(reader, solution);
				break;
			}
			_dataSetConstraints.Add(item);
		}
		int num2 = reader.ReadInt32();
		_dataSetRules = new List<DataSetRule>();
		for (int j = 0; j < num2; j++)
		{
			DataSetRule item2 = null;
			switch ((DataSetRuleType)reader.ReadInt32())
			{
			case DataSetRuleType.AutoIncrement:
				item2 = new DataSetAutoIncrementRule(reader, solution);
				break;
			case DataSetRuleType.ReadOnly:
				item2 = new DataSetReadOnlyRule(reader, solution);
				break;
			}
			_dataSetRules.Add(item2);
		}
		if (reader.ReadBoolean())
		{
			ParsedXPath.SerializationHelper serializationHelper = new ParsedXPath.SerializationHelper(solution.XPathManager);
			_dataSetNamesXPath = serializationHelper.Deserialize(reader);
		}
		foreach (DataSetConstraint dataSetConstraint in _dataSetConstraints)
		{
			if (dataSetConstraint is DataSetKeyRefConstraint dataSetKeyRefConstraint)
			{
				dataSetKeyRefConstraint.OnAfterDeserialization(_dataSetConstraints, solution);
			}
		}
	}

	internal static DataSetValidation ParseDataSetConstraints(SchemaNavigator schemaNavigator, Solution solution)
	{
		List<DataSetConstraint> dataSetConstraints = new List<DataSetConstraint>();
		List<DataSetRule> dataSetRules = new List<DataSetRule>();
		List<XmlQualifiedName> dataSetNames = new List<XmlQualifiedName>();
		Dictionary<string, XmlSchemaElement> visitedElements = new Dictionary<string, XmlSchemaElement>(StringComparer.Ordinal);
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831953204u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Entering data set validation parse data set constraints. FormTemplate: {0}", (solution != null) ? solution.Information.Name.ToString() : string.Empty);
		}
		try
		{
			ParseDataSetConstraintsRecursive(schemaNavigator, null, solution, dataSetConstraints, dataSetRules, dataSetNames, visitedElements);
		}
		finally
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1831953205u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Leaving data set validation parse data set constraints. FormTemplate: {0}", (solution != null) ? solution.Information.Name.ToString() : string.Empty);
			}
		}
		return new DataSetValidation(dataSetConstraints, dataSetRules, dataSetNames, solution);
	}

	internal static string GetUnhandledAttributeValue(XmlSchemaAnnotated schemaItem, XmlQualifiedName attributeName)
	{
		string result = null;
		if (schemaItem.UnhandledAttributes != null)
		{
			XmlAttribute[] unhandledAttributes = schemaItem.UnhandledAttributes;
			foreach (XmlAttribute xmlAttribute in unhandledAttributes)
			{
				if (xmlAttribute.LocalName == attributeName.Name && xmlAttribute.NamespaceURI == attributeName.Namespace)
				{
					result = xmlAttribute.Value;
					break;
				}
			}
		}
		return result;
	}

	private static void BuildNamespaceManager(XmlSchemaObject schemaObject, XmlNamespaceManager namespaceManager)
	{
		XmlSchemaObject parent = schemaObject.Parent;
		if (parent != null)
		{
			BuildNamespaceManager(parent, namespaceManager);
		}
		if (schemaObject.Namespaces == null || schemaObject.Namespaces.Count <= 0)
		{
			return;
		}
		namespaceManager.PushScope();
		XmlQualifiedName[] array = schemaObject.Namespaces.ToArray();
		foreach (XmlQualifiedName xmlQualifiedName in array)
		{
			if (!string.IsNullOrEmpty(xmlQualifiedName.Name))
			{
				namespaceManager.AddNamespace(xmlQualifiedName.Name, xmlQualifiedName.Namespace);
			}
		}
	}

	private static void ParseDataSetConstraintsRecursive(SchemaNavigator currentSchemaNavigator, XmlQualifiedName dataSetRootNodeName, Solution solution, List<DataSetConstraint> dataSetConstraints, List<DataSetRule> dataSetRules, List<XmlQualifiedName> dataSetNames, Dictionary<string, XmlSchemaElement> visitedElements)
	{
		XmlQualifiedName xmlQualifiedName = null;
		XmlSchemaElement xmlSchemaElement = (XmlSchemaElement)currentSchemaNavigator.SchemaObject;
		if (xmlSchemaElement != null)
		{
			if (!string.IsNullOrEmpty(xmlSchemaElement.RefName.ToString()) || visitedElements.ContainsKey(xmlSchemaElement.QualifiedName.ToString()))
			{
				return;
			}
			visitedElements.Add(xmlSchemaElement.QualifiedName.ToString(), xmlSchemaElement);
			if (GetUnhandledAttributeValue(xmlSchemaElement, _isDataSetAttributeName) == "true")
			{
				xmlQualifiedName = xmlSchemaElement.QualifiedName;
				dataSetNames.Add(new XmlQualifiedName(xmlSchemaElement.QualifiedName.Name, xmlSchemaElement.QualifiedName.Namespace));
			}
			else
			{
				xmlQualifiedName = dataSetRootNodeName;
			}
			if (xmlQualifiedName != null)
			{
				XmlNamespaceManager namespaceManager = new XmlNamespaceManager(new NameTable());
				BuildNamespaceManager(xmlSchemaElement, namespaceManager);
				if (xmlSchemaElement.Constraints.Count > 0)
				{
					Dictionary<string, DataSetConstraint> dictionary = new Dictionary<string, DataSetConstraint>(StringComparer.Ordinal);
					Dictionary<string, DataSetConstraint> dictionary2 = new Dictionary<string, DataSetConstraint>(StringComparer.Ordinal);
					foreach (XmlSchemaObject constraint in xmlSchemaElement.Constraints)
					{
						XmlSchemaIdentityConstraint xmlSchemaIdentityConstraint = (XmlSchemaIdentityConstraint)constraint;
						if (constraint is XmlSchemaUnique)
						{
							DataSetConstraint dataSetConstraint = new DataSetUniqueConstraint(xmlSchemaIdentityConstraint, solution, namespaceManager, currentSchemaNavigator);
							dataSetConstraints.Add(dataSetConstraint);
							dictionary.Add(xmlSchemaIdentityConstraint.QualifiedName.ToString(), dataSetConstraint);
						}
						else if (constraint is XmlSchemaKey)
						{
							DataSetConstraint dataSetConstraint2 = new DataSetKeyConstraint(xmlSchemaIdentityConstraint, solution, namespaceManager, currentSchemaNavigator);
							dataSetConstraints.Add(dataSetConstraint2);
							dictionary.Add(xmlSchemaIdentityConstraint.QualifiedName.ToString(), dataSetConstraint2);
						}
						else if (constraint is XmlSchemaKeyref xmlSchemaKeyref && !dictionary2.ContainsKey(xmlSchemaKeyref.Refer.ToString()))
						{
							DataSetConstraint dataSetConstraint3 = new DataSetKeyRefConstraint(xmlSchemaIdentityConstraint, solution, namespaceManager, currentSchemaNavigator);
							dataSetConstraints.Add(dataSetConstraint3);
							dictionary2.Add(xmlSchemaKeyref.Refer.ToString(), dataSetConstraint3);
						}
					}
					foreach (KeyValuePair<string, DataSetConstraint> item in dictionary2)
					{
						string key = item.Key;
						DataSetKeyRefConstraint dataSetKeyRefConstraint = (DataSetKeyRefConstraint)item.Value;
						if (dictionary.TryGetValue(key, out var value))
						{
							dataSetKeyRefConstraint.SetKeyConstraint(value, solution);
						}
					}
				}
				if (GetUnhandledAttributeValue(xmlSchemaElement, _autoIncrementAttributeName) == "true")
				{
					dataSetRules.Add(new DataSetAutoIncrementRule(xmlSchemaElement, solution, namespaceManager));
				}
				if (GetUnhandledAttributeValue(xmlSchemaElement, _readOnlyAttributeName) == "true")
				{
					dataSetRules.Add(new DataSetReadOnlyRule(xmlSchemaElement, solution, namespaceManager));
				}
			}
		}
		SchemaNavigator schemaNavigator = (SchemaNavigator)currentSchemaNavigator.Clone();
		if (schemaNavigator.MoveToFirstChild())
		{
			do
			{
				ParseDataSetConstraintsRecursive(schemaNavigator, xmlQualifiedName, solution, dataSetConstraints, dataSetRules, dataSetNames, visitedElements);
			}
			while (schemaNavigator.MoveToNext());
		}
	}

	internal void ValidateAll(XmlDocument xmlDom)
	{
		foreach (DataSetConstraint dataSetConstraint in _dataSetConstraints)
		{
			dataSetConstraint.ValidateAll(xmlDom);
		}
	}

	internal bool IsKeyOrKeyRefField(XmlSchemaObject schemaObject)
	{
		foreach (DataSetConstraint dataSetConstraint in _dataSetConstraints)
		{
			if (dataSetConstraint.IsKeyOrKeyRefField(schemaObject))
			{
				return true;
			}
		}
		return false;
	}

	internal bool IsParentTableNode(XmlSchemaObject schemaObject)
	{
		foreach (DataSetConstraint dataSetConstraint in _dataSetConstraints)
		{
			if (dataSetConstraint is DataSetKeyRefConstraint dataSetKeyRefConstraint && dataSetKeyRefConstraint.IsParentTableNode(schemaObject))
			{
				return true;
			}
		}
		return false;
	}

	internal void InitializeAutoIncrementMaxOrMinValue(Document document)
	{
		foreach (DataSetRule dataSetRule in _dataSetRules)
		{
			if (dataSetRule is DataSetAutoIncrementRule dataSetAutoIncrementRule)
			{
				document.SetDataSetAutoIncrementMaxOrMinValue(dataSetAutoIncrementRule.NodeName, dataSetAutoIncrementRule.GetCurrentMaxOrMinValue(document.MainXml.CreateNavigator()));
			}
		}
	}

	internal void PopulateInitialAutoIncrementFields(XmlDocument xmlDocument)
	{
		foreach (DataSetRule dataSetRule in _dataSetRules)
		{
			if (dataSetRule is DataSetAutoIncrementRule dataSetAutoIncrementRule)
			{
				dataSetAutoIncrementRule.PopulateInitialAutoIncrementFields(xmlDocument);
			}
		}
	}

	internal void EnsureNoMultipleDataSets(XmlDocument xmlDocument, ConverterLog converterLog)
	{
		if (_dataSetNamesXPath == null)
		{
			return;
		}
		XPathNodeIterator xPathNodeIterator = xmlDocument.CreateNavigator().Select(_dataSetNamesXPath.ExpressionClone);
		if (xPathNodeIterator.Count <= 1)
		{
			return;
		}
		bool flag = true;
		string text = null;
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			if (text == null)
			{
				text = item.Name;
			}
			else if (string.CompareOrdinal(item.Name, text) != 0)
			{
				flag = false;
				break;
			}
		}
		if (!flag)
		{
			if (converterLog == null)
			{
				DataAdapterException ex = new DataAdapterExceptionNoInfo(DataAdapterExceptionType.Internal, string.Empty, DataAdapterKind.Query, InfoPathResourceManager.Ids.DataAdapterWebServiceMultipleDataSet);
				throw ex;
			}
			converterLog.Add(ConverterLogId.DataAdapterWebServiceMultipleDataSet, ConverterLogLocation.NoInformation());
		}
	}
}
