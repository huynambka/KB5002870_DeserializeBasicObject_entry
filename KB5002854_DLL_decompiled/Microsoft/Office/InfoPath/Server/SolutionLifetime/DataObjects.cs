using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DataObjects : ISolutionComponent, IBinarySerializable
{
	private Solution _solution;

	private Dictionary<string, DataObject> _items;

	internal int Count => _items.Count;

	internal DataObject this[string name]
	{
		get
		{
			if (!_items.ContainsKey(name) && SolutionInformation.IsConversionInProgress)
			{
				_solution.ConverterLog.Add(ConverterLogId.ConverterInvalidDataObject, ConverterLogLocation.NoInformation(), SPHttpUtility.HtmlEncode(name));
				return null;
			}
			return _items[name];
		}
	}

	internal DataObjects(Solution solution)
	{
		_solution = solution;
		_items = new Dictionary<string, DataObject>(StringComparer.Ordinal);
	}

	internal void AddMainDataObject()
	{
		DataObject dataObject = new DataObject(_solution);
		dataObject.Name = "";
		dataObject.InitOnLoad = true;
		Add(dataObject);
	}

	public IEnumerator GetEnumerator()
	{
		return _items.Values.GetEnumerator();
	}

	internal bool Contains(DataObject value)
	{
		return _items.ContainsValue(value);
	}

	internal bool ContainsKey(string name)
	{
		return _items.ContainsKey(name);
	}

	internal bool TryGetValue(string name, out DataObject value)
	{
		return _items.TryGetValue(name, out value);
	}

	internal void Add(DataObject dataObject)
	{
		_items.Add(dataObject.Name, dataObject);
	}

	public void Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
		AddMainDataObject();
		XPathNodeIterator xPathNodeIterator = documentClassNode.Select("xsf:dataObjects/xsf:dataObject/xsf:*[local-name(.) = 'query' or local-name(.) = 'submit']/xsf:*[local-name(.) = 'webServiceAdapter' or local-name(.) = 'adoAdapter' or local-name(.) = 'xmlFileAdapter' or local-name(.) = 'sharepointListAdapter'or local-name(.) = 'emailAdapter' or local-name(.) = 'davAdapter' or local-name(.) = 'useHttpHandler'or local-name(.) = 'submitToHostAdapter'or local-name(.) = 'sharepointListAdapterRW'or local-name(.) = 'bdcAdapter']", solutionNamespaceManager);
		while (xPathNodeIterator.MoveNext())
		{
			DataObject dataObject = new DataObject(_solution);
			XPathNavigator xPathNavigator = xPathNodeIterator.Current.Clone();
			xPathNavigator.MoveToParent();
			if (xPathNavigator.LocalName == "query")
			{
				dataObject.DataObjectKind = DataObject.Kind.Query;
			}
			else
			{
				dataObject.DataObjectKind = DataObject.Kind.Submit;
			}
			xPathNavigator.MoveToParent();
			dataObject.Name = xPathNavigator.GetAttribute("name", string.Empty);
			string attribute = xPathNavigator.GetAttribute("initOnLoad", string.Empty);
			dataObject.InitOnLoad = string.Compare(attribute, "yes", StringComparison.OrdinalIgnoreCase) == 0;
			dataObject.RootSchemaName = xPathNavigator.GetAttribute("schema", string.Empty);
			dataObject.DataAdapterName = xPathNodeIterator.Current.GetAttribute("name", string.Empty);
			dataObject.SchemaFiles = GetXmlSchemaFiles(dataObject, documentClassNode, solutionNamespaceManager);
			Add(dataObject);
		}
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteObjectMap(_items);
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
		reader.ReadObjectMap(_items, delegate(EnhancedBinaryReader innerReader, out DataObject newObject)
		{
			newObject = new DataObject(_solution, innerReader);
		});
	}

	private string[] GetXmlSchemaFiles(DataObject dataObject, XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager)
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		XPathNodeIterator xPathNodeIterator = documentClassNode.Select("xsf:dataObjects/xsf:dataObject/xsf:query//xsf:input/@source", solutionNamespaceManager);
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			list2.Add(item.Value);
		}
		foreach (SolutionFile value2 in _solution.Files.Values)
		{
			if (value2.Properties.TryGetValue("dataObject", out var value) && string.Equals(value.Value, dataObject.Name))
			{
				if (!list2.Contains(value2.Name))
				{
					list.Add(value2.Name);
				}
				if (value2.FindStringProperty("rootElement") != null)
				{
					XmlQualifiedName documentElement = new XmlQualifiedName(value2.FindStringProperty("rootElement"), value2.FindStringProperty("namespace"));
					dataObject.DocumentElement = documentElement;
				}
			}
		}
		if (!string.IsNullOrEmpty(dataObject.RootSchemaName) && !list.Contains(dataObject.RootSchemaName))
		{
			if (!_solution.Files.ContainsKey(dataObject.RootSchemaName))
			{
				_solution.ConverterLog.Add(ConverterLogId.ConverterPackageFileNotFound, ConverterLogLocation.NoInformation(), dataObject.RootSchemaName);
			}
			list.Add(dataObject.RootSchemaName);
		}
		return list.ToArray();
	}

	bool ISolutionComponent.ViewIsImmutableForFirstRequest()
	{
		bool result = true;
		foreach (DataObject value in _items.Values)
		{
			if (value.InitOnLoad && value.IsAuxDom)
			{
				result = false;
			}
		}
		return result;
	}
}
