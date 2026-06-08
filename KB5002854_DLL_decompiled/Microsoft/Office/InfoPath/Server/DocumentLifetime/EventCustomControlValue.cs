using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventCustomControlValue : Event
{
	private enum Arguments
	{
		ControlId,
		NewValue,
		Blank,
		ArgumentCount
	}

	protected string _controlId;

	protected string _newValue;

	private Document _document;

	private static string _insertedNodeString = "*[local-name()='{0}']";

	internal override int NumberOfArguments => 3;

	internal override EventType Type => EventType.CustomControlValue;

	internal override bool ChangesDocument => true;

	internal EventCustomControlValue()
	{
	}

	internal EventCustomControlValue(string controlId, string newValue)
	{
		if (string.IsNullOrEmpty(controlId))
		{
			throw new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InvalidEventChangeArguments));
		}
		_controlId = controlId;
		_newValue = newValue;
	}

	internal override List<EventBindingInfo> GetEventBindingInfo(BindingServices bindingServices, Dictionary<InfoPathXmlDocument, string> dataObjectDocuments)
	{
		return Event.GetEventBindingInfoFromControl(bindingServices, dataObjectDocuments, _controlId);
	}

	protected override bool TryParseArgument(int argumentIndex, string argument)
	{
		if (argumentIndex < 0 || argumentIndex >= NumberOfArguments)
		{
			return false;
		}
		switch ((Arguments)argumentIndex)
		{
		case Arguments.ControlId:
			_controlId = argument;
			break;
		case Arguments.NewValue:
			_newValue = argument;
			break;
		}
		return true;
	}

	private XPathNavigator PlayInternalCore(Document document, IInfoPathSupport supportControl, XPathNavigator node, string xmlToEdit, string insertXPath, bool insertIntoLocation)
	{
		char[] groupDelimiters = supportControl.GroupDelimiters;
		char[] fieldDelimiters = supportControl.FieldDelimiters;
		string[] array = null;
		InfoPathSupportImpl infoPathSupportImpl = supportControl as InfoPathSupportImpl;
		if (node != null && !supportControl.UpdatesDomDirectly)
		{
			while (node.HasChildren)
			{
				XPathNodeIterator xPathNodeIterator = node.SelectChildren(XPathNodeType.Element);
				if (!xPathNodeIterator.MoveNext())
				{
					break;
				}
				XPathNavigator xPathNavigator = xPathNodeIterator.Current.Clone();
				xPathNavigator.DeleteSelf();
			}
		}
		if (supportControl.DoesDataNeedValidation)
		{
			infoPathSupportImpl.SetDocumentAndNode(document, node);
			array = supportControl.ValidateData(_newValue);
		}
		else if (groupDelimiters != null && groupDelimiters.Length > 0)
		{
			array = _newValue.Split(groupDelimiters, StringSplitOptions.RemoveEmptyEntries);
		}
		if (array == null || array.Length == 0)
		{
			array = new string[1] { string.Empty };
		}
		using (new InfoPathXmlDocument.InternalBehaviorPermitted(document.MainXml, permitInternalBehavior: true))
		{
			if (supportControl.UpdatesDomDirectly)
			{
				return supportControl.UpdateDom(node, document.MainXml, array);
			}
		}
		XPathNodeIterator xPathNodeIterator2 = node.SelectChildren(XPathNodeType.Element);
		int count = 0;
		if (array != null && array.Length > 0)
		{
			if (xPathNodeIterator2.MoveNext())
			{
				if (array.Length > xPathNodeIterator2.Count)
				{
					count = array.Length - xPathNodeIterator2.Count;
				}
				InsertXmlAndData(node, xmlToEdit, insertXPath, insertIntoLocation, array, fieldDelimiters, count, infoPathSupportImpl);
			}
			else
			{
				count = array.Length;
				InsertXmlAndData(node, xmlToEdit, insertXPath, insertIntoLocation, array, fieldDelimiters, count, infoPathSupportImpl);
			}
		}
		return null;
	}

	private void PlayInternal(Document document, BindingServices bindingServices)
	{
		_document = document;
		if (bindingServices == null)
		{
			return;
		}
		XPathNavigator nodeById = bindingServices.GetNodeById(_controlId);
		if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			PlayInternalInPartialTrust(document, nodeById);
			return;
		}
		List<InfoPathDataBoundControl> dataBoundControlList = document.DataBoundControlList;
		foreach (InfoPathDataBoundControl item in dataBoundControlList)
		{
			if (item.BoundNode == null || !item.BoundNode.IsSamePosition(nodeById))
			{
				continue;
			}
			if (((CustomControl)item.SnippetElement.BaseControl).UseXmlDomToUpdateControl)
			{
				((CustomControl)item.SnippetElement.BaseControl).UseXmlDomToUpdateControl = false;
				break;
			}
			((InfoPathSupportImpl)item.InfoPathSupportControl).ControlProperties = item.SnippetElement.BaseControl.ObjectTagDictionary;
			string value = string.Empty;
			if (item.SnippetElement.BaseControl != null && item.SnippetElement.BaseControl.ObjectTagDictionary != null && !item.SnippetElement.BaseControl.ObjectTagDictionary.TryGetValue("NewNodeTemplate", out value))
			{
				value = item.XmlToEdit;
			}
			XPathNavigator xPathNavigator = PlayInternalCore(document, item.InfoPathSupportControl, nodeById, value, item.InfoPathSupportControl.GetInsertXPath, item.InfoPathSupportControl.InsertIntoLocation);
			if (item.InfoPathSupportControl.UpdatesDomDirectly && xPathNavigator != null)
			{
				item.BoundNode = xPathNavigator;
			}
			break;
		}
	}

	private void PlayInternalInPartialTrust(Document document, XPathNavigator node)
	{
		GlobalPTCContext item = GlobalStorage.GetItem<GlobalPTCContext>(GlobalItems.GlobalPTCData);
		int customControlIndex = document.CustomControlsState.GetCustomControlIndex(node, null);
		foreach (GlobalPTCContext.PartnerControlInfo partnerControl in item._partnerControls)
		{
			if (partnerControl.webControlIndex == customControlIndex)
			{
				PlayInternalCore(document, partnerControl.customControl, node, partnerControl.xmlToEdit, partnerControl.customControl.GetInsertXPath, partnerControl.customControl.InsertIntoLocation);
				break;
			}
		}
	}

	private void InsertXmlAndData(XPathNavigator node, string xmlToEdit, string insertXPath, bool insertIntoLocation, string[] groupsToBind, char[] fieldDelemiters, int count, InfoPathSupportImpl impl)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(_document.MainXml.NameTable);
		xmlNamespaceManager.AddNamespace("pc", "http://schemas.microsoft.com/office/infopath/2007/PartnerControls");
		for (int i = 0; i < count; i++)
		{
			node.AppendChild(xmlToEdit);
		}
		XPathNodeIterator xPathNodeIterator = node.SelectChildren(XPathNodeType.Element);
		int num = 0;
		while (xPathNodeIterator.MoveNext() && num + 1 <= groupsToBind.Length)
		{
			string[] array = null;
			bool flag = false;
			bool flag2 = false;
			if (fieldDelemiters != null && fieldDelemiters.Length > 0)
			{
				for (int j = 0; j < fieldDelemiters.Length; j++)
				{
					if (groupsToBind[num].Contains(new string(fieldDelemiters[j], 1)))
					{
						flag2 = true;
					}
				}
				if (flag2)
				{
					array = groupsToBind[num++].Split(fieldDelemiters, StringSplitOptions.RemoveEmptyEntries);
					if (array.Length > 0)
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				InsertMultiFieldValues(xPathNodeIterator.Current, array);
			}
			else if (insertIntoLocation && !flag)
			{
				string text = string.Format(CultureInfo.CurrentCulture, _insertedNodeString, new object[1] { insertXPath });
				if (!string.IsNullOrEmpty(text))
				{
					XPathNavigator xPathNavigator = xPathNodeIterator.Current.SelectSingleNode(text, xmlNamespaceManager);
					if (xPathNavigator != null)
					{
						EventChange.SetValue(xPathNavigator, groupsToBind[num++]);
					}
				}
			}
			else
			{
				XPathNodeIterator xPathNodeIterator2 = xPathNodeIterator.Current.SelectChildren(XPathNodeType.Element);
				if (xPathNodeIterator2.MoveNext() && num < groupsToBind.Length)
				{
					EventChange.SetValue(xPathNodeIterator2.Current, groupsToBind[num++]);
				}
			}
			impl.OnUpdate(xPathNodeIterator.Current);
		}
	}

	private static void InsertMultiFieldValues(XPathNavigator nodeNav, string[] fieldsToBind)
	{
		XPathNodeIterator xPathNodeIterator = nodeNav.SelectChildren(XPathNodeType.Element);
		int num = 0;
		while (xPathNodeIterator.MoveNext() && num < fieldsToBind.Length)
		{
			EventChange.SetValue(xPathNodeIterator.Current, fieldsToBind[num++]);
		}
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		PlayInternal(document, bindingServices);
	}
}
