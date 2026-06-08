using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DataSetKeyRefConstraint : DataSetConstraint
{
	private DataSetConstraint _keyConstraint;

	private bool _isNested;

	private XmlQualifiedName _keyRuleName;

	internal DataSetKeyRefConstraint(XmlSchemaIdentityConstraint constraint, Solution solution, XmlNamespaceManager namespaceManager, SchemaNavigator dataSetSchemaNavigator)
		: base(constraint, solution, namespaceManager, dataSetSchemaNavigator)
	{
		_isNested = DataSetValidation.GetUnhandledAttributeValue(constraint, DataSetValidation._isNestedAttributeName) == "true";
		RegisterAfterChangeEventIfNested(solution);
	}

	internal DataSetKeyRefConstraint(EnhancedBinaryReader reader, Solution solution)
	{
		Deserialize(reader, solution);
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.WriteStringOrNull(_keyConstraint.Name.Name);
		writer.WriteStringOrNull(_keyConstraint.Name.Namespace);
		writer.Write(_isNested);
	}

	internal new void Deserialize(EnhancedBinaryReader reader, Solution solution)
	{
		base.Deserialize(reader, solution);
		_keyRuleName = new XmlQualifiedName(reader.ReadStringOrNull(), reader.ReadStringOrNull());
		_isNested = reader.ReadBoolean();
		RegisterAfterChangeEventIfNested(solution);
	}

	internal void OnAfterDeserialization(List<DataSetConstraint> dataSetConstraints, Solution solution)
	{
		foreach (DataSetConstraint dataSetConstraint in dataSetConstraints)
		{
			if (dataSetConstraint.Name == _keyRuleName)
			{
				SetKeyConstraint(dataSetConstraint, solution);
				break;
			}
		}
		_keyRuleName = null;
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
		XPathNodeIterator selectorNodes = _keyConstraint.GetSelectorNodes(xmlDocument.CreateNavigator());
		foreach (XPathNavigator item in selectorNodes)
		{
			List<XPathNavigator> allFieldNodes = _keyConstraint.GetAllFieldNodes(item);
			MultiFieldKey key = new MultiFieldKey(allFieldNodes);
			dictionary.Add(key, 0);
		}
		XPathNodeIterator selectorNodes2 = GetSelectorNodes(xmlDocument.CreateNavigator());
		foreach (XPathNavigator item2 in selectorNodes2)
		{
			List<XPathNavigator> allFieldNodes2 = GetAllFieldNodes(item2);
			MultiFieldKey key2 = new MultiFieldKey(allFieldNodes2);
			if (!dictionary.ContainsKey(key2))
			{
				ThrowKeyKeyRefException(isKeyChange: false);
			}
		}
	}

	internal override void ValidateOne(XPathNavigator xmlNode)
	{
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
		XPathNodeIterator selectorNodes2 = _keyConstraint.GetSelectorNodes(xPathNavigator);
		foreach (XPathNavigator item in selectorNodes2)
		{
			if (!_isNested || item.IsDescendant(ancestorSelectorNode))
			{
				List<XPathNavigator> allFieldNodes2 = _keyConstraint.GetAllFieldNodes(item);
				MultiFieldKey key = new MultiFieldKey(allFieldNodes2);
				if (DataSetConstraint._multiFieldKeyComparer.Equals(multiFieldKey, key))
				{
					return;
				}
			}
		}
		ThrowKeyKeyRefException(isKeyChange: false);
	}

	internal void OnKeyChange(object sender, XmlEventArgs xmlEventArgs)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if ((int)xmlEventArgs.Operation == 2 || (int)xmlEventArgs.Operation == 4)
		{
			ValidateKeyChange(XPathNavigatorHost.UnWrap(xmlEventArgs.Site), xmlEventArgs.OldValue, XPathNavigatorHost.UnWrap((XPathNavigator)sender));
		}
	}

	internal void ValidateKeyChange(XPathNavigator xmlKeyNode, string oldValue, XPathNavigator sender)
	{
		XPathNavigator xPathNavigator = xmlKeyNode.Clone();
		xPathNavigator.MoveToRoot();
		if (xmlKeyNode.Value == oldValue)
		{
			return;
		}
		XPathNodeIterator selectorNodes = _keyConstraint.GetSelectorNodes(xPathNavigator);
		XPathNavigator ancestorSelectorNode = DataSetConstraint.GetAncestorSelectorNode(xmlKeyNode, selectorNodes);
		List<XPathNavigator> allFieldNodes = _keyConstraint.GetAllFieldNodes(ancestorSelectorNode);
		MultiFieldKey multiFieldKey = new MultiFieldKey(allFieldNodes, xmlKeyNode, oldValue);
		if (multiFieldKey.IsAnyFieldEmpty)
		{
			return;
		}
		XPathNodeIterator selectorNodes2 = GetSelectorNodes(xPathNavigator);
		foreach (XPathNavigator item in selectorNodes2)
		{
			List<XPathNavigator> allFieldNodes2 = GetAllFieldNodes(item);
			MultiFieldKey key = new MultiFieldKey(allFieldNodes2);
			if (DataSetConstraint._multiFieldKeyComparer.Equals(multiFieldKey, key) && !sender.IsDescendant(item))
			{
				ThrowKeyKeyRefException(isKeyChange: true);
			}
		}
	}

	internal void AfterChangedEventHandler(object sender, XmlEventArgs xmlEventArgs)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)xmlEventArgs.Operation != 1)
		{
			return;
		}
		XPathNavigator xPathNavigator = XPathNavigatorHost.UnWrap(xmlEventArgs.Site);
		XPathNavigator xPathNavigator2 = null;
		XPathNavigator xPathNavigator3 = xPathNavigator.Clone();
		xPathNavigator3.MoveToRoot();
		XPathNodeIterator selectorNodes = _keyConstraint.GetSelectorNodes(xPathNavigator3);
		foreach (XPathNavigator item in selectorNodes)
		{
			if (item.IsDescendant(xPathNavigator))
			{
				xPathNavigator2 = item;
				break;
			}
		}
		if (xPathNavigator2 == null)
		{
			return;
		}
		List<XPathNavigator> allFieldNodes = _keyConstraint.GetAllFieldNodes(xPathNavigator2);
		XPathNodeIterator selectorNodes2 = GetSelectorNodes(xPathNavigator3);
		XPathNavigator ancestorSelectorNode = DataSetConstraint.GetAncestorSelectorNode(xPathNavigator, selectorNodes2);
		List<XPathNavigator> allFieldNodes2 = GetAllFieldNodes(ancestorSelectorNode);
		XPathNavigator field = XPathNavigatorHost.UnWrap(xmlEventArgs.Site);
		int num = Math.Min(allFieldNodes.Count, allFieldNodes2.Count);
		int num2 = 0;
		Document document = null;
		if (xmlEventArgs is IXmlEventArgsInternal xmlEventArgsInternal)
		{
			document = xmlEventArgsInternal.Document;
		}
		while (num2 < num)
		{
			string value = allFieldNodes[num2].Value;
			string value2 = allFieldNodes2[num2].Value;
			if (value != value2)
			{
				document?.AddToReadOnlyExclusionFields(field);
				EventChange.SetValue(allFieldNodes2[num2], value);
				num2++;
				document.RemoveFromReadOnlyExclusionFields(field);
			}
			else
			{
				num2++;
			}
		}
	}

	internal void SetKeyConstraint(DataSetConstraint keyConstraint, Solution solution)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		_keyConstraint = keyConstraint;
		_keyConstraint.RegisterChangeHandler(solution, new XmlChangedEventHandler(OnKeyChange));
	}

	internal void ThrowKeyKeyRefException(bool isKeyChange)
	{
		string selectorName = base.SelectorName;
		StringBuilder stringBuilder = new StringBuilder();
		int count = base.FieldNames.Count;
		for (int i = 0; i < count; i++)
		{
			if (i != 0)
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.Append(base.FieldNames[i]);
		}
		string message;
		if (isKeyChange)
		{
			string format = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataSetKeyRefConstraintKeyError) + InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataSetKeyRefConstraintKeyErrorDetail, InfoPathResourceManager.Conversion.ConvertToManaged);
			message = string.Format(CultureInfo.InvariantCulture, format, new object[2]
			{
				selectorName,
				stringBuilder.ToString()
			});
		}
		else
		{
			string format2 = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataSetKeyRefConstraintKeyRefError, InfoPathResourceManager.Conversion.ConvertToManaged);
			string selectorName2 = _keyConstraint.SelectorName;
			StringBuilder stringBuilder2 = new StringBuilder();
			int count2 = _keyConstraint.FieldNames.Count;
			for (int j = 0; j < count2; j++)
			{
				if (j != 0)
				{
					stringBuilder2.Append(", ");
				}
				stringBuilder2.Append(_keyConstraint.FieldNames[j]);
			}
			message = string.Format(CultureInfo.InvariantCulture, format2, selectorName2, stringBuilder2.ToString(), selectorName, stringBuilder.ToString());
		}
		throw new CustomValidationException(message);
	}

	internal bool IsParentTableNode(XmlSchemaObject schemaObject)
	{
		return _keyConstraint.IsSelectorField(schemaObject);
	}

	internal void RegisterAfterChangeEventIfNested(Solution solution)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		if (_isNested)
		{
			((XmlEvent)solution.DataObjects[string.Empty].InternalXmlEventsManagerAfter[_combinedFieldXPaths[_combinedFieldXPaths.Count - 1].Token]).Changed += new XmlChangedEventHandler(AfterChangedEventHandler);
		}
	}
}
