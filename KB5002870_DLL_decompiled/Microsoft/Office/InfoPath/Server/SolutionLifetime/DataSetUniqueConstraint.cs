using System.Collections.Generic;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class DataSetUniqueConstraint : DataSetConstraint
{
	protected bool _isPrimaryKey;

	internal DataSetUniqueConstraint(XmlSchemaIdentityConstraint constraint, Solution solution, XmlNamespaceManager namespaceManager, SchemaNavigator dataSetSchemaNavigator)
		: base(constraint, solution, namespaceManager, dataSetSchemaNavigator)
	{
		_isPrimaryKey = DataSetValidation.GetUnhandledAttributeValue(constraint, DataSetValidation._primaryKeyAttributeName) == "true";
	}

	internal DataSetUniqueConstraint(EnhancedBinaryReader reader, Solution solution)
	{
		Deserialize(reader, solution);
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(_isPrimaryKey);
	}

	internal new void Deserialize(EnhancedBinaryReader reader, Solution solution)
	{
		base.Deserialize(reader, solution);
		_isPrimaryKey = reader.ReadBoolean();
	}

	internal override void OnChange(object sender, XmlEventArgs xmlEventArgs)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if ((int)xmlEventArgs.Operation == 4 || (int)xmlEventArgs.Operation == 1)
		{
			ValidateOne(XPathNavigatorHost.UnWrap(xmlEventArgs.Site));
		}
	}

	internal override void ValidateAll(XmlDocument xmlDocument)
	{
		Dictionary<MultiFieldKey, int> dictionary = new Dictionary<MultiFieldKey, int>(DataSetConstraint._multiFieldKeyComparer);
		XPathNodeIterator selectorNodes = GetSelectorNodes(xmlDocument.CreateNavigator());
		foreach (XPathNavigator item in selectorNodes)
		{
			List<XPathNavigator> allFieldNodes = GetAllFieldNodes(item);
			MultiFieldKey multiFieldKey = new MultiFieldKey(allFieldNodes);
			if (!multiFieldKey.IsAnyFieldEmpty)
			{
				if (dictionary.ContainsKey(multiFieldKey))
				{
					ThrowKeyConstraintException();
				}
				dictionary.Add(multiFieldKey, 0);
			}
		}
	}

	internal override void ValidateOne(XPathNavigator xmlNode)
	{
		if (string.IsNullOrEmpty(xmlNode.Value))
		{
			return;
		}
		XPathNavigator xPathNavigator = xmlNode.Clone();
		xPathNavigator.MoveToRoot();
		XPathNodeIterator selectorNodes = GetSelectorNodes(xPathNavigator);
		XPathNavigator ancestorSelectorNode = DataSetConstraint.GetAncestorSelectorNode(xmlNode, selectorNodes);
		List<XPathNavigator> allFieldNodes = GetAllFieldNodes(ancestorSelectorNode);
		MultiFieldKey multiFieldKey = new MultiFieldKey(allFieldNodes);
		if (multiFieldKey.IsAnyFieldEmpty)
		{
			return;
		}
		foreach (XPathNavigator item in selectorNodes)
		{
			if (!item.IsSamePosition(ancestorSelectorNode))
			{
				List<XPathNavigator> allFieldNodes2 = GetAllFieldNodes(item);
				MultiFieldKey key = new MultiFieldKey(allFieldNodes2);
				if (DataSetConstraint._multiFieldKeyComparer.Equals(multiFieldKey, key))
				{
					ThrowKeyConstraintException();
				}
			}
		}
	}
}
