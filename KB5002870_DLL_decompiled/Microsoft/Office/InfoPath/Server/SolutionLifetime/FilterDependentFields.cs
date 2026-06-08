using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.InfoPath.Server.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class FilterDependentFields : IBinarySerializable
{
	private List<ParsedXPath> _sourceFieldList;

	private ParsedXPath _targetField;

	private Solution _solution;

	private BaseControl _baseControl;

	private Dictionary<string, ParsedXPath> _sourcesToTargetsMap;

	internal FilterDependentFields(Solution solution, List<ParsedXPath> sourceFieldList, ParsedXPath targetField, Dictionary<string, ParsedXPath> sourcesToTargetsMap)
	{
		_solution = solution;
		_sourceFieldList = sourceFieldList;
		_targetField = targetField;
		_sourcesToTargetsMap = sourcesToTargetsMap;
	}

	internal FilterDependentFields(Solution solution, EnhancedBinaryReader reader)
	{
		_solution = solution;
		Deserialize(reader, solution);
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteCompressedInt(_sourceFieldList.Count);
		foreach (ParsedXPath sourceField in _sourceFieldList)
		{
			ParsedXPath.SerializationHelper.Serialize(writer, sourceField);
		}
		ParsedXPath.SerializationHelper.Serialize(writer, _targetField);
		writer.WriteCompressedInt(_sourcesToTargetsMap.Count);
		Dictionary<string, ParsedXPath>.Enumerator enumerator2 = _sourcesToTargetsMap.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			writer.Write(enumerator2.Current.Key);
			ParsedXPath.SerializationHelper.Serialize(writer, enumerator2.Current.Value);
		}
	}

	private void Deserialize(EnhancedBinaryReader reader, Solution solution)
	{
		int num = reader.ReadCompressedInt();
		_sourceFieldList = new List<ParsedXPath>(num);
		for (int i = 0; i < num; i++)
		{
			_sourceFieldList.Add(ParsedXPath.SerializationHelper.Deserialize(reader, solution.XPathManager));
		}
		_targetField = ParsedXPath.SerializationHelper.Deserialize(reader, solution.XPathManager);
		_sourcesToTargetsMap = new Dictionary<string, ParsedXPath>(StringComparer.Ordinal);
		int num2 = reader.ReadCompressedInt();
		for (int j = 0; j < num2; j++)
		{
			string key = reader.ReadString();
			ParsedXPath value = ParsedXPath.SerializationHelper.Deserialize(reader, solution.XPathManager);
			_sourcesToTargetsMap.Add(key, value);
		}
	}

	internal void TargetChangingInternal(object sender, XmlEventArgs xmlEventArgs)
	{
		if (!(Document.XmlForm is XmlFormHost { MainDocument: not null } xmlFormHost) || _baseControl == null || _baseControl.SnippetElement == null || _baseControl.SnippetElement.Type != SnippetEntryType.Repeating)
		{
			return;
		}
		SetupXPathNavigators(sender, xmlEventArgs, xmlFormHost, out var _, out var parentNavigator, out var childNavigator);
		if (parentNavigator != null && parentNavigator.MoveToParent())
		{
			IInfoPathNodeMetadata nodeMetadata = parentNavigator as IInfoPathNodeMetadata;
			if (_baseControl is CollectionControl && !(_baseControl is MultiSelectListBoxCollection))
			{
				List<int> newNodeNumberList = null;
				PreProcess(xmlEventArgs, parentNavigator, childNavigator, nodeMetadata, out newNodeNumberList);
				CheckSourceFields(sender, nodeMetadata, newNodeNumberList);
				Dictionary<int, bool> rowShouldFilterDictionary = EventXCollectionRefreshFilter.EvaluateRows(parentNavigator, _baseControl.SnippetElement);
				PostProcess(xmlEventArgs, nodeMetadata, newNodeNumberList, rowShouldFilterDictionary);
			}
		}
	}

	private void CheckSourceFields(object sender, IInfoPathNodeMetadata nodeMetadata, List<int> newNodeNumberList)
	{
		foreach (ParsedXPath sourceField in _sourceFieldList)
		{
			string expressionString = sourceField.ExpressionString;
			string text = string.Empty;
			string prefix = string.Empty;
			string a = string.Empty;
			XPathNavigator xPathNavigator = (XPathNavigator)sender;
			if (expressionString.Contains("/"))
			{
				text = expressionString.Substring(expressionString.LastIndexOf("/", StringComparison.Ordinal) + 1);
				if (text.Contains(":"))
				{
					prefix = text.Substring(0, text.IndexOf(":", StringComparison.Ordinal));
				}
				a = sourceField.NamespaceManager.LookupNamespace(prefix);
			}
			if (string.Equals(a, xPathNavigator.NamespaceURI, StringComparison.OrdinalIgnoreCase) && string.Equals(text, xPathNavigator.Name, StringComparison.OrdinalIgnoreCase))
			{
				newNodeNumberList.Clear();
			}
		}
		if (nodeMetadata.Metadata.FilterHasBeenExecuted)
		{
			newNodeNumberList.Clear();
			nodeMetadata.Metadata.FilterHasBeenExecuted = false;
		}
	}

	private void SetupXPathNavigators(object sender, XmlEventArgs xmlEventArgs, XmlFormHost xmlFormhost, out XPathNavigator navSender, out XPathNavigator parentNavigator, out XPathNavigator childNavigator)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Invalid comparison between Unknown and I4
		navSender = (XPathNavigator)sender;
		XPathNavigator xPathNavigator = XPathNavigatorHost.UnWrap(xmlEventArgs.Site);
		parentNavigator = null;
		Document mainDocument = xmlFormhost.MainDocument;
		if ((navSender.Name == xPathNavigator.Name && (int)xmlEventArgs.Operation == 0) || (int)xmlEventArgs.Operation == 4)
		{
			parentNavigator = FindTargetNavigator(mainDocument.MainXml, navSender);
			if (parentNavigator == null)
			{
				parentNavigator = xPathNavigator;
			}
		}
		childNavigator = null;
		if (parentNavigator == null && (int)xmlEventArgs.Operation == 1)
		{
			childNavigator = navSender.Clone();
			parentNavigator = navSender;
		}
	}

	private static void PreProcess(XmlEventArgs xmlEventArgs, XPathNavigator parentNavigator, XPathNavigator childNavigator, IInfoPathNodeMetadata nodeMetadata, out List<int> newNodeNumberList)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		newNodeNumberList = nodeMetadata.Metadata.FilterNewNodeList;
		if ((int)xmlEventArgs.Operation == 0 && newNodeNumberList != null)
		{
			newNodeNumberList.Clear();
		}
		int num = 0;
		XPathNodeIterator xPathNodeIterator = parentNavigator.SelectChildren(System.Xml.XPath.XPathNodeType.Element);
		if ((int)xmlEventArgs.Operation == 1 && childNavigator != null)
		{
			while (xPathNodeIterator.MoveNext() && xPathNodeIterator.Current.ComparePosition(childNavigator) != XmlNodeOrder.Same)
			{
				num++;
			}
			if (!newNodeNumberList.Contains(num))
			{
				newNodeNumberList.Add(num);
			}
		}
	}

	private static void PostProcess(XmlEventArgs xmlEventArgs, IInfoPathNodeMetadata nodeMetadata, List<int> newNodeNumberList, Dictionary<int, bool> rowShouldFilterDictionary)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)xmlEventArgs.Operation == 2)
		{
			FixupNewNodeList(newNodeNumberList, nodeMetadata);
		}
		if (!nodeMetadata.Metadata.FilterHasBeenExecuted)
		{
			foreach (int newNodeNumber in newNodeNumberList)
			{
				if (newNodeNumber != 0)
				{
					rowShouldFilterDictionary[newNodeNumber] = true;
				}
			}
		}
		else
		{
			newNodeNumberList.Clear();
		}
		nodeMetadata.Metadata.FilteredNodeList = rowShouldFilterDictionary;
	}

	private XPathNavigator FindTargetNavigator(XmlDocument xpathdoc, XPathNavigator navSource)
	{
		XPathNavigator target = null;
		InfoPathXmlDocument.OrderedWalk(xpathdoc, InfoPathXmlDocument.Root.Skip, InfoPathXmlDocument.UnspecifiedDefaultAttrs.Skip, delegate(int pos, XPathNavigator nav)
		{
			if (navSource.ComparePosition(nav) == XmlNodeOrder.Same)
			{
				Dictionary<string, ParsedXPath>.Enumerator enumerator = _sourcesToTargetsMap.GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Key.EndsWith(nav.Name))
					{
						ParsedXPath value = enumerator.Current.Value;
						XPathNodeIterator xPathNodeIterator = nav.Select(value.ExpressionString, value.NamespaceManager);
						if (xPathNodeIterator.MoveNext())
						{
							target = xPathNodeIterator.Current;
							break;
						}
					}
				}
			}
			return true;
		});
		return target;
	}

	private static void FixupNewNodeList(List<int> newNodeNumberList, IInfoPathNodeMetadata nodeMetaData)
	{
		int filterDeletedRow = nodeMetaData.Metadata.FilterDeletedRow;
		if (filterDeletedRow <= 0)
		{
			return;
		}
		int num = filterDeletedRow - 1;
		for (int i = 0; i < newNodeNumberList.Count; i++)
		{
			if (num == newNodeNumberList[i])
			{
				newNodeNumberList.Remove(num);
			}
			if (i < newNodeNumberList.Count && num < newNodeNumberList[i])
			{
				newNodeNumberList[i]--;
			}
		}
	}

	internal void Register()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		_solution.DataObjects[ParsedXPath.GetDom(_targetField, shouldNotBeRelative: false)].InternalXmlEventsManagerAfter[_targetField.Token].ChangingInternal += new XmlChangedEventHandler(TargetChangingInternal);
		foreach (ParsedXPath sourceField in _sourceFieldList)
		{
			_solution.DataObjects[ParsedXPath.GetDom(sourceField, shouldNotBeRelative: false)].InternalXmlEventsManagerAfter[sourceField.Token].ChangingInternal += new XmlChangedEventHandler(TargetChangingInternal);
		}
	}

	internal void Register(BaseControl baseControl)
	{
		_baseControl = baseControl;
		Register();
	}
}
