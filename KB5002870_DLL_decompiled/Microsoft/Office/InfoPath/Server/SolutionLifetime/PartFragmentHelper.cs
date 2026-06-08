using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class PartFragmentHelper
{
	internal enum PartMapType
	{
		ChildrenOnly,
		WholeSubtree
	}

	internal class PartFragment : IBinarySerializable
	{
		private ParsedXPath _match;

		private ParsedXPath _replaceWith;

		private string _dataObject;

		private ParsedXPath _filter;

		private bool _submitAsString;

		private bool _entireDoc;

		private PartMapType _partMapType;

		internal ParsedXPath Match => _match;

		internal ParsedXPath ReplaceWith => _replaceWith;

		internal string DataObject => _dataObject;

		internal ParsedXPath Filter => _filter;

		internal bool SubmitAsString => _submitAsString;

		internal bool EntireDoc => _entireDoc;

		internal PartMapType PartMapType => _partMapType;

		internal PartFragment(EnhancedBinaryReader reader, Solution solution)
		{
			Deserialize(reader, solution);
		}

		internal PartFragment(ParsedXPath match, ParsedXPath replaceWith, string dataObject, ParsedXPath filter, bool submitAsString, bool entireDoc, PartMapType partMapType)
		{
			_match = match;
			_replaceWith = replaceWith;
			_dataObject = dataObject;
			_filter = filter;
			_submitAsString = submitAsString;
			_entireDoc = entireDoc;
			_partMapType = partMapType;
		}

		public void Serialize(EnhancedBinaryWriter writer)
		{
			ParsedXPath.SerializationHelper.Serialize(writer, _match);
			ParsedXPath.SerializationHelper.Serialize(writer, _replaceWith);
			writer.WriteStringOrNull(_dataObject);
			ParsedXPath.SerializationHelper.Serialize(writer, _filter);
			writer.Write(_submitAsString);
			writer.Write(_entireDoc);
			writer.Write((int)_partMapType);
		}

		public void Deserialize(EnhancedBinaryReader reader, Solution solution)
		{
			ParsedXPath.SerializationHelper serializationHelper = new ParsedXPath.SerializationHelper(solution.XPathManager);
			_match = serializationHelper.Deserialize(reader);
			_replaceWith = serializationHelper.Deserialize(reader);
			_dataObject = reader.ReadStringOrNull();
			_filter = serializationHelper.Deserialize(reader);
			_submitAsString = reader.ReadBoolean();
			_entireDoc = reader.ReadBoolean();
			_partMapType = (PartMapType)reader.ReadInt32();
		}
	}

	private enum CopyWhichNodes
	{
		IncludingRoot,
		ChildrenOnly
	}

	private static void CopyNodesAsString(DataAdapter adapter, XPathNavigator sourceNode, XPathNavigator targetNode, CopyWhichNodes copyWhichNodes)
	{
		string value;
		switch (sourceNode.NodeType)
		{
		case System.Xml.XPath.XPathNodeType.Element:
			value = ((copyWhichNodes != CopyWhichNodes.ChildrenOnly) ? sourceNode.OuterXml : sourceNode.InnerXml);
			break;
		case System.Xml.XPath.XPathNodeType.Attribute:
			if (copyWhichNodes == CopyWhichNodes.ChildrenOnly)
			{
				value = sourceNode.Value;
				break;
			}
			throw new DataAdapterException(adapter, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterPartFragmentNodeNotAbleToCopyBySpecifiedMethod);
		default:
			throw new DataAdapterException(adapter, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterPartFragmentNodeNotAbleToCopyBySpecifiedMethod);
		}
		targetNode.SetValue(value);
	}

	private static void CopyEntireDocAsString(XPathNavigator sourceNode, XPathNavigator targetNode)
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (StringWriter output = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
		{
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.OmitXmlDeclaration = true;
			using XmlWriter xmlWriter = XmlWriter.Create(output, xmlWriterSettings);
			xmlWriter.WriteRaw("<?xml version='1.0'?>");
			sourceNode.WriteSubtree(xmlWriter);
		}
		targetNode.SetValue(stringBuilder.ToString());
	}

	private static void CopyNode(XPathNavigator sourceNode, XPathNavigator targetNode)
	{
		using XmlWriter writer = targetNode.AppendChild();
		GenericUtils.WriteNode(writer, sourceNode);
	}

	internal static void CopyChildNodes(XPathNavigator sourceNode, XPathNavigator targetNode)
	{
		XPathNodeIterator xPathNodeIterator = sourceNode.SelectChildren(System.Xml.XPath.XPathNodeType.All);
		if (xPathNodeIterator.Count <= 0)
		{
			return;
		}
		using XmlWriter writer = targetNode.AppendChild();
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			GenericUtils.WriteNode(writer, item);
		}
	}

	internal static bool ApplyPartFragmentGather(DataAdapter adapter, XPathNavigator sourceDOM, Microsoft.Office.InfoPath.Server.DocumentLifetime.DataObjects dataObjects, XPathNavigator targetDOM, PartFragment[] partFragments, out bool[] areDataSets)
	{
		Solution solution = adapter.Solution;
		areDataSets = null;
		if (partFragments == null)
		{
			return false;
		}
		areDataSets = new bool[partFragments.Length];
		for (int i = 0; i < partFragments.Length; i++)
		{
			PartFragment partFragment = partFragments[i];
			XPathNavigator xPathNavigator = targetDOM.SelectSingleNode(partFragment.Match.ExpressionClone);
			if (xPathNavigator == null)
			{
				throw new DataAdapterException(adapter, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterPartFragmentMatchOrReplaceWithDoesNotExist);
			}
			WebServiceHelper.MakeXmlNodeEmpty(xPathNavigator);
			XPathNavigator xPathNavigator2 = (string.IsNullOrEmpty(partFragment.DataObject) ? sourceDOM.CreateNavigator() : dataObjects[partFragment.DataObject].Xml.CreateNavigator());
			xPathNavigator2.MoveToRoot();
			XPathNavigator xPathNavigator3 = xPathNavigator2.SelectSingleNode(partFragment.ReplaceWith.ExpressionClone);
			if (xPathNavigator3 == null)
			{
				throw new DataAdapterException(adapter, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterPartFragmentMatchOrReplaceWithDoesNotExist);
			}
			if (partFragment.EntireDoc)
			{
				if (partFragment.SubmitAsString)
				{
					CopyEntireDocAsString(xPathNavigator3, xPathNavigator);
				}
				else
				{
					xPathNavigator.PrependChildElement(null, "IPDocument", "http://schemas.microsoft.com/office/infopath/2003/dataFormSolution", null);
					xPathNavigator.MoveToFirstChild();
					CopyChildNodes(xPathNavigator3, xPathNavigator);
				}
				areDataSets[i] = false;
				continue;
			}
			if (partFragment.Filter != null)
			{
				XPathNavigator xPathNavigator4 = xPathNavigator3.SelectSingleNode(partFragment.Filter.ExpressionClone);
				if (xPathNavigator4 == null)
				{
					continue;
				}
				bool flag = IsDataSetNode(solution, xPathNavigator3);
				if (flag)
				{
					areDataSets[i] = flag;
				}
				if (partFragment.SubmitAsString || xPathNavigator4.NodeType == System.Xml.XPath.XPathNodeType.Attribute)
				{
					CopyNodesAsString(adapter, xPathNavigator4, xPathNavigator, CopyWhichNodes.IncludingRoot);
					continue;
				}
				if (xPathNavigator4.NodeType == System.Xml.XPath.XPathNodeType.Root)
				{
					throw new DataAdapterException(adapter, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterPartFragmentNodeNotAbleToCopyBySpecifiedMethod);
				}
				CopyNode(xPathNavigator4, xPathNavigator);
				continue;
			}
			bool flag2 = IsDataSetNode(solution, xPathNavigator3);
			if (flag2)
			{
				areDataSets[i] = flag2;
			}
			if (partFragment.SubmitAsString || xPathNavigator3.NodeType == System.Xml.XPath.XPathNodeType.Attribute)
			{
				CopyNodesAsString(adapter, xPathNavigator3, xPathNavigator, (!flag2) ? CopyWhichNodes.ChildrenOnly : CopyWhichNodes.IncludingRoot);
				continue;
			}
			if (xPathNavigator3.NodeType == System.Xml.XPath.XPathNodeType.Root)
			{
				throw new DataAdapterException(adapter, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterPartFragmentNodeNotAbleToCopyBySpecifiedMethod);
			}
			if (flag2)
			{
				CopyNode(xPathNavigator3, xPathNavigator);
			}
			else
			{
				CopyChildNodes(xPathNavigator3, xPathNavigator);
			}
		}
		return true;
	}

	private static PartFragment ParsePartFragment(Solution solution, XPathNavigator partFragmentNode)
	{
		ParsedXPath match = null;
		string text = "";
		ParsedXPath replaceWith = null;
		string text2 = null;
		string text3 = "";
		ParsedXPath filter = null;
		bool submitAsString = false;
		bool flag = false;
		PartMapType partMapType = PartMapType.ChildrenOnly;
		string attribute = partFragmentNode.GetAttribute("match", string.Empty);
		if (!string.IsNullOrEmpty(attribute))
		{
			match = solution.XPathManager.CreateXPath(attribute, XPathManager.GetNamespaceManagerFromNavigator(partFragmentNode.Clone().SelectSingleNode("@match")), ConverterLogId.ConverterXPathParsingFailedDataAdapters, ConverterLogLocation.Manifest(partFragmentNode));
		}
		else
		{
			solution.ConverterLog.Add(ConverterLogId.DataAdapterConversionErrorPartFragmentMissingMatch, ConverterLogLocation.Manifest(partFragmentNode));
		}
		attribute = partFragmentNode.GetAttribute("replaceWith", string.Empty);
		text = attribute;
		if (!string.IsNullOrEmpty(attribute))
		{
			replaceWith = solution.XPathManager.CreateXPath(attribute, XPathManager.GetNamespaceManagerFromNavigator(partFragmentNode.Clone().SelectSingleNode("@replaceWith")), ConverterLogId.ConverterXPathParsingFailedDataAdapters, ConverterLogLocation.Manifest(partFragmentNode));
		}
		else
		{
			solution.ConverterLog.Add(ConverterLogId.DataAdapterConversionErrorPartFragmentMissingReplaceWith, ConverterLogLocation.Manifest(partFragmentNode));
		}
		attribute = partFragmentNode.GetAttribute("filter", string.Empty);
		text3 = attribute;
		if (!string.IsNullOrEmpty(attribute))
		{
			filter = solution.XPathManager.CreateXPath(attribute, XPathManager.GetNamespaceManagerFromNavigator(partFragmentNode.Clone().SelectSingleNode("@filter")), ConverterLogId.ConverterXPathParsingFailedDataAdapters, ConverterLogLocation.Manifest(partFragmentNode));
		}
		attribute = partFragmentNode.GetAttribute("dataObject", string.Empty);
		if (!string.IsNullOrEmpty(attribute))
		{
			text2 = attribute;
		}
		attribute = partFragmentNode.GetAttribute("sendAsString", string.Empty);
		if (!string.IsNullOrEmpty(attribute))
		{
			submitAsString = attribute.Equals("yes", StringComparison.OrdinalIgnoreCase);
		}
		flag = string.IsNullOrEmpty(text2) && string.IsNullOrEmpty(text3) && string.Equals(text, "/", StringComparison.Ordinal);
		partMapType = (string.Equals(text3, ".") ? PartMapType.WholeSubtree : PartMapType.ChildrenOnly);
		return new PartFragment(match, replaceWith, text2, filter, submitAsString, flag, partMapType);
	}

	internal static PartFragment[] ParsePartFragments(Solution solution, XPathNavigator partFragmentsNode)
	{
		List<PartFragment> list = new List<PartFragment>();
		foreach (XPathNavigator item2 in partFragmentsNode.SelectChildren(System.Xml.XPath.XPathNodeType.Element))
		{
			PartFragment item = ParsePartFragment(solution, item2);
			list.Add(item);
		}
		PartFragment[] array = new PartFragment[list.Count];
		list.CopyTo(array);
		return array;
	}

	internal static bool IsDataSetNode(Solution solution, XPathNavigator node)
	{
		DatabaseHelper.GetSchemaXml(node.NamespaceURI, solution, "", out var originalSchema, out var _);
		if (originalSchema != null)
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
			xmlNamespaceManager.AddNamespace("msdata", "urn:schemas-microsoft-com:xml-msdata");
			XPathNavigator xPathNavigator = originalSchema.SelectSingleNode("//*[local-name(.) = 'element'][@name = '" + node.LocalName + "'][@msdata:IsDataSet = 'true']", xmlNamespaceManager);
			if (xPathNavigator != null)
			{
				return true;
			}
		}
		return false;
	}
}
