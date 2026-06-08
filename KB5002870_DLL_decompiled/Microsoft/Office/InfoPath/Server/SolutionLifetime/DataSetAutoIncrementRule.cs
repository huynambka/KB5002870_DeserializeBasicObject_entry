using System;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DataSetAutoIncrementRule : DataSetRule
{
	private int _seed;

	private int _step;

	internal DataSetAutoIncrementRule(XmlSchemaElement schemaElement, Solution solution, XmlNamespaceManager namespaceManager)
		: base(schemaElement, solution, namespaceManager)
	{
		string unhandledAttributeValue = DataSetValidation.GetUnhandledAttributeValue(schemaElement, DataSetValidation._autoIncrementSeedAttributeName);
		string unhandledAttributeValue2 = DataSetValidation.GetUnhandledAttributeValue(schemaElement, DataSetValidation._autoIncrementStepAttributeName);
		if (!string.IsNullOrEmpty(unhandledAttributeValue))
		{
			_seed = Convert.ToInt32(unhandledAttributeValue, CultureInfo.InvariantCulture);
		}
		_step = 1;
		if (!string.IsNullOrEmpty(unhandledAttributeValue2))
		{
			_step = Convert.ToInt32(unhandledAttributeValue2, CultureInfo.InvariantCulture);
			if (_step == 0)
			{
				_step = 1;
			}
		}
		RegisterChangeHandler(solution);
	}

	internal DataSetAutoIncrementRule(EnhancedBinaryReader reader, Solution solution)
	{
		Deserialize(reader, solution);
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(_seed);
		writer.Write(_step);
	}

	internal new void Deserialize(EnhancedBinaryReader reader, Solution solution)
	{
		base.Deserialize(reader, solution);
		_seed = reader.ReadInt32();
		_step = reader.ReadInt32();
		RegisterChangeHandler(solution);
	}

	internal void RegisterChangeHandler(Solution solution)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		solution.DataObjects[string.Empty].InternalXmlEventsManagerBefore[_nodeXPath.Token].ChangingInternal += new XmlChangedEventHandler(BeforeChangingEventHandler);
		((XmlEvent)solution.DataObjects[string.Empty].InternalXmlEventsManagerAfter[_nodeXPath.Token]).Changed += new XmlChangedEventHandler(AfterChangedEventHandler);
	}

	internal int GenerateValue(XPathNavigator node, Document document)
	{
		bool valueExists;
		int num = GetCurrentMaxOrMinValue(node, out valueExists);
		if (document != null)
		{
			int dataSetAutoIncrementMaxOrMinValue = document.GetDataSetAutoIncrementMaxOrMinValue(_nodeName);
			if ((_step > 0 && dataSetAutoIncrementMaxOrMinValue >= num) || (_step < 0 && dataSetAutoIncrementMaxOrMinValue <= num))
			{
				num = dataSetAutoIncrementMaxOrMinValue;
				valueExists = true;
			}
		}
		int result = 0;
		if (!valueExists)
		{
			result = num;
		}
		else
		{
			try
			{
				result = checked(num + _step);
			}
			catch (OverflowException)
			{
				ThrowAutoIncrementException();
			}
		}
		return result;
	}

	internal void BeforeChangingEventHandler(object sender, XmlEventArgs xmlEventArgs)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)xmlEventArgs.Operation == 1 && string.IsNullOrEmpty(XPathNavigatorHost.UnWrap(xmlEventArgs.Site).Value))
		{
			Document document = null;
			if (xmlEventArgs is IXmlEventArgsInternal xmlEventArgsInternal)
			{
				document = xmlEventArgsInternal.Document;
			}
			GenerateValue(XPathNavigatorHost.UnWrap(xmlEventArgs.Site), document);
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
		if (string.IsNullOrEmpty(xPathNavigator.Value))
		{
			Document document = null;
			if (xmlEventArgs is IXmlEventArgsInternal xmlEventArgsInternal)
			{
				document = xmlEventArgsInternal.Document;
			}
			int num = GenerateValue(xPathNavigator, document);
			document?.AddToReadOnlyExclusionFields(xPathNavigator);
			EventChange.SetValue(xPathNavigator, Convert.ToString(num, CultureInfo.InvariantCulture));
			if (document != null)
			{
				document.SetDataSetAutoIncrementMaxOrMinValue(_nodeName, num);
				document.RemoveFromReadOnlyExclusionFields(xPathNavigator);
			}
		}
	}

	internal void ThrowAutoIncrementException()
	{
		string format = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataSetAutoIncrementError, InfoPathResourceManager.Conversion.ConvertToManaged);
		throw new CustomValidationException(string.Format(CultureInfo.InvariantCulture, format, new object[1] { _nodeName }));
	}

	internal int GetCurrentMaxOrMinValue(XPathNavigator node)
	{
		bool valueExists;
		return GetCurrentMaxOrMinValue(node, out valueExists);
	}

	internal int GetCurrentMaxOrMinValue(XPathNavigator node, out bool valueExists)
	{
		valueExists = false;
		XPathNavigator xPathNavigator = node.Clone();
		xPathNavigator.MoveToRoot();
		int num = _seed;
		XPathNodeIterator xPathNodeIterator = xPathNavigator.Select(_nodeXPath.ExpressionClone);
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			try
			{
				int num2 = Convert.ToInt32(item.Value, CultureInfo.InvariantCulture);
				if ((_step > 0 && num2 > num) || (_step < 0 && num2 < num))
				{
					num = num2;
				}
				valueExists = true;
			}
			catch (FormatException)
			{
			}
			catch (OverflowException)
			{
			}
		}
		return num;
	}

	internal void PopulateInitialAutoIncrementFields(XmlDocument xmlDocument)
	{
		XPathNavigator xPathNavigator = xmlDocument.CreateNavigator();
		xPathNavigator.MoveToRoot();
		XPathNodeIterator xPathNodeIterator = xPathNavigator.Select(_nodeXPath.ExpressionClone);
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			if (string.IsNullOrEmpty(item.Value))
			{
				XmlUtils.RemoveXsiNil(item);
				item.SetValue(Convert.ToString(GenerateValue(item, null), CultureInfo.InvariantCulture));
			}
		}
	}
}
