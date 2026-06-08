using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal abstract class EventStructuralRemove : Event
{
	protected enum Arguments
	{
		ControlId,
		Unused1,
		Unused2,
		ArgumentCount
	}

	protected string _controlId;

	internal override int NumberOfArguments => 3;

	internal EventStructuralRemove()
	{
	}

	internal EventStructuralRemove(string controlId)
	{
		if (controlId == null || controlId.Length == 0)
		{
			throw new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InvalidEventStructuralRemoveArguments));
		}
		_controlId = controlId;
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
		if (argumentIndex == 0)
		{
			_controlId = argument;
		}
		return true;
	}

	protected static void Remove(Document document, BindingServices bindingServices, string controlId)
	{
		SnippetElement snippetElementById = bindingServices.GetSnippetElementById(controlId);
		XPathNavigator nodeById = bindingServices.GetNodeById(controlId);
		XPathNavigator xPathNavigator = bindingServices.CreateNavigator(nodeById);
		try
		{
			if (snippetElementById != null && snippetElementById.BaseControl is MultiSelectListBoxContainer)
			{
				MultiSelectListBoxCollection multiSelectListBoxCollection = snippetElementById.Parent.BaseControl as MultiSelectListBoxCollection;
				string value = xPathNavigator.Value;
				XPathNavigator xPathNavigator2 = xPathNavigator.Clone();
				if (xPathNavigator2.MoveToParent())
				{
					XPathNodeIterator xPathNodeIterator = xPathNavigator2.SelectChildren(XPathNodeType.Element);
					XPathNavigator[] array = new XPathNavigator[xPathNodeIterator.Count];
					while (xPathNodeIterator.MoveNext())
					{
						array[xPathNodeIterator.CurrentPosition - 1] = xPathNodeIterator.Current.Clone();
					}
					XPathNavigator nodeById2 = bindingServices.GetNodeById(controlId);
					bool flag = false;
					multiSelectListBoxCollection.CreateOptionLists(nodeById2, out var values, out var _);
					flag = values.Contains(value);
					XPathNavigator[] array2 = array;
					foreach (XPathNavigator xPathNavigator3 in array2)
					{
						if (xPathNavigator3.Value == value && flag)
						{
							xPathNavigator3.DeleteSelf();
						}
					}
					if (!flag)
					{
						xPathNavigator.DeleteSelf();
					}
				}
			}
			else
			{
				if (snippetElementById != null)
				{
					SnippetElement parent = snippetElementById.Parent;
					if (parent != null && parent.BaseControl != null && parent.BaseControl.HasFilters)
					{
						XPathNavigator xPathNavigator4 = xPathNavigator.Clone();
						if (xPathNavigator4.MoveToParent())
						{
							XPathNodeIterator xPathNodeIterator2 = xPathNavigator4.SelectChildren(XPathNodeType.Element);
							IInfoPathNodeMetadata infoPathNodeMetadata = xPathNavigator4 as IInfoPathNodeMetadata;
							while (xPathNodeIterator2.MoveNext())
							{
								if (xPathNodeIterator2.Current.ComparePosition(xPathNavigator) == XmlNodeOrder.Same)
								{
									infoPathNodeMetadata.Metadata.FilterDeletedRow = xPathNodeIterator2.CurrentPosition;
								}
							}
						}
					}
				}
				xPathNavigator.DeleteSelf();
			}
		}
		catch (SchemaValidationException)
		{
			if (document == null)
			{
				ULS.ShipAssertTag(1831892584u, ULSCat.msoulscat_formservices_runtime, condition: false);
				throw;
			}
			document.UserMessages.AddAlert(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.MobileRemovalFailed));
		}
		bindingServices.UnmapControl(controlId);
	}
}
