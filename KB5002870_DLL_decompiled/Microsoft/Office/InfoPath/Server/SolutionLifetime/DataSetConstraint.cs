using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal abstract class DataSetConstraint : IBinarySerializable
{
	protected XmlQualifiedName _ruleName;

	protected ParsedXPath _selectorXPath;

	protected List<ParsedXPath> _fieldXPaths;

	protected List<ParsedXPath> _combinedFieldXPaths;

	protected string _selectorName;

	protected StringCollection _fieldNames;

	protected List<XmlSchemaObject> _selectorSchemaObjects;

	protected List<XmlSchemaObject> _fieldSchemaObjects;

	protected static readonly MultiFieldKeyComparer _multiFieldKeyComparer = new MultiFieldKeyComparer();

	internal XmlQualifiedName Name => _ruleName;

	internal string SelectorName => _selectorName;

	internal StringCollection FieldNames => _fieldNames;

	internal DataSetConstraint(XmlSchemaIdentityConstraint constraint, Solution solution, XmlNamespaceManager namespaceManager, SchemaNavigator dataSetSchemaNavigator)
	{
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Expected O, but got Unknown
		_ruleName = constraint.QualifiedName;
		_selectorXPath = solution.XPathManager.CreateXPath(constraint.Selector.XPath, namespaceManager, ConverterLogId.ConverterXPathParsingFailedDataAdapters, ConverterLogLocation.NoInformation());
		_fieldXPaths = new List<ParsedXPath>();
		_combinedFieldXPaths = new List<ParsedXPath>();
		foreach (XmlSchemaObject field in constraint.Fields)
		{
			string xPath = ((XmlSchemaXPath)field).XPath;
			_fieldXPaths.Add(solution.XPathManager.CreateXPath(xPath, namespaceManager, ConverterLogId.ConverterXPathParsingFailedDataAdapters, ConverterLogLocation.NoInformation()));
			_combinedFieldXPaths.Add(solution.XPathManager.CreateXPath(constraint.Selector.XPath + "/" + xPath, namespaceManager, ConverterLogId.ConverterXPathParsingFailedDataAdapters, ConverterLogLocation.NoInformation()));
		}
		FindAllSelectorAndFieldSchemaNavigators(dataSetSchemaNavigator);
		if (_selectorSchemaObjects != null && _selectorSchemaObjects.Count > 0)
		{
			_selectorName = ((XmlSchemaElement)_selectorSchemaObjects[0]).Name;
		}
		_fieldNames = new StringCollection();
		foreach (XmlSchemaObject fieldSchemaObject in _fieldSchemaObjects)
		{
			if (fieldSchemaObject is XmlSchemaElement xmlSchemaElement)
			{
				_fieldNames.Add(xmlSchemaElement.Name);
			}
			else
			{
				_fieldNames.Add(((XmlSchemaAttribute)fieldSchemaObject).Name);
			}
		}
		RegisterChangeHandler(solution, new XmlChangedEventHandler(OnChange));
	}

	internal DataSetConstraint()
	{
	}

	public virtual void Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteStringOrNull(_ruleName.Name);
		writer.WriteStringOrNull(_ruleName.Namespace);
		ParsedXPath.SerializationHelper.Serialize(writer, _selectorXPath);
		writer.WriteObjectList(_fieldXPaths, ParsedXPath.SerializationHelper.Serialize);
		writer.WriteObjectList(_combinedFieldXPaths, ParsedXPath.SerializationHelper.Serialize);
		writer.WriteStringOrNull(_selectorName);
		writer.Write(_fieldNames.Count);
		StringEnumerator enumerator = _fieldNames.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				writer.WriteStringOrNull(current);
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	internal void Deserialize(EnhancedBinaryReader reader, Solution solution)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		ParsedXPath.SerializationHelper serializationHelper = new ParsedXPath.SerializationHelper(solution.XPathManager);
		_ruleName = new XmlQualifiedName(reader.ReadStringOrNull(), reader.ReadStringOrNull());
		_selectorXPath = serializationHelper.Deserialize(reader);
		_fieldXPaths = new List<ParsedXPath>();
		reader.ReadObjectList(_fieldXPaths, serializationHelper.Deserialize);
		_combinedFieldXPaths = new List<ParsedXPath>();
		reader.ReadObjectList(_combinedFieldXPaths, serializationHelper.Deserialize);
		_selectorName = reader.ReadStringOrNull();
		int num = reader.ReadInt32();
		_fieldNames = new StringCollection();
		for (int i = 0; i < num; i++)
		{
			_fieldNames.Add(reader.ReadStringOrNull());
		}
		RegisterChangeHandler(solution, new XmlChangedEventHandler(OnChange));
	}

	internal abstract void OnChange(object sender, XmlEventArgs xmlEventArgs);

	internal abstract void ValidateAll(XmlDocument xmlDocument);

	internal abstract void ValidateOne(XPathNavigator xmlNode);

	internal XPathNodeIterator GetSelectorNodes(XPathNavigator xmlNode)
	{
		return xmlNode.Select(_selectorXPath.ExpressionClone);
	}

	internal List<XPathNavigator> GetAllFieldNodes(XPathNavigator selector)
	{
		List<XPathNavigator> list = new List<XPathNavigator>();
		foreach (ParsedXPath fieldXPath in _fieldXPaths)
		{
			list.Add(selector.SelectSingleNode(fieldXPath.ExpressionClone));
		}
		return list;
	}

	internal static XPathNavigator GetAncestorSelectorNode(XPathNavigator xmlNode, XPathNodeIterator allSelectors)
	{
		foreach (XPathNavigator allSelector in allSelectors)
		{
			if (allSelector.IsDescendant(xmlNode))
			{
				return allSelector;
			}
		}
		return null;
	}

	internal void RegisterChangeHandler(Solution solution, XmlChangedEventHandler handler)
	{
		foreach (ParsedXPath combinedFieldXPath in _combinedFieldXPaths)
		{
			solution.DataObjects[string.Empty].InternalXmlEventsManagerBefore[combinedFieldXPath.Token].ChangingInternal += handler;
		}
	}

	internal void ThrowKeyConstraintException()
	{
		string format = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataSetKeyConstraintError, InfoPathResourceManager.Conversion.ConvertToManaged);
		string selectorName = SelectorName;
		StringBuilder stringBuilder = new StringBuilder();
		int count = FieldNames.Count;
		for (int i = 0; i < count; i++)
		{
			if (i != 0)
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.Append(FieldNames[i]);
		}
		throw new CustomValidationException(string.Format(CultureInfo.InvariantCulture, format, new object[2]
		{
			selectorName,
			stringBuilder.ToString()
		}));
	}

	internal void FindAllSelectorAndFieldSchemaNavigators(SchemaNavigator dataSetSchemaNavigator)
	{
		XPathNodeIterator xPathNodeIterator = dataSetSchemaNavigator.Select(_selectorXPath.ExpressionClone);
		_selectorSchemaObjects = new List<XmlSchemaObject>();
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			_selectorSchemaObjects.Add(((SchemaNavigator)item).SchemaObject);
		}
		_fieldSchemaObjects = new List<XmlSchemaObject>();
		foreach (ParsedXPath fieldXPath in _fieldXPaths)
		{
			foreach (SchemaNavigator item2 in xPathNodeIterator)
			{
				XPathNodeIterator xPathNodeIterator2 = item2.Select(fieldXPath.ExpressionClone);
				foreach (XPathNavigator item3 in xPathNodeIterator2)
				{
					_fieldSchemaObjects.Add(((SchemaNavigator)item3).SchemaObject);
				}
			}
		}
	}

	internal bool IsKeyOrKeyRefField(XmlSchemaObject schemaObject)
	{
		return _fieldSchemaObjects.Contains(schemaObject);
	}

	internal bool IsSelectorField(XmlSchemaObject schemaObject)
	{
		return _selectorSchemaObjects.Contains(schemaObject);
	}
}
