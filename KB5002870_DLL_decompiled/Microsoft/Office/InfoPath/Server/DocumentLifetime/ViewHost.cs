using System;
using System.Collections.Generic;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class ViewHost : View
{
	private Document _mainDocument;

	private XmlFormHost _xmlForm;

	public override ViewInfo ViewInfo
	{
		get
		{
			ViewInfo viewInfo = null;
			OMSecurityContext.ExecuteOMCall(_mainDocument.Solution, SecurityLevel.Domain, delegate
			{
				viewInfo = ((XmlForm)_xmlForm).ViewInfos[_mainDocument.CurrentView.Name];
			});
			return viewInfo;
		}
	}

	public override Window Window
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override SignatureLineCollection SignatureLines
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	internal ViewHost(Document document, XmlFormHost xmlForm)
	{
		_mainDocument = document;
		_xmlForm = xmlForm;
	}

	public override void Export(string fileUrl, ExportFormat format)
	{
		throw new NotImplementedException();
	}

	public override XPathNodeIterator GetSelectedNodes()
	{
		throw new NotImplementedException();
	}

	public override void ForceUpdate()
	{
		throw new NotImplementedException();
	}

	public override void DisableAutoUpdate()
	{
		throw new NotImplementedException();
	}

	public override void EnableAutoUpdate()
	{
		throw new NotImplementedException();
	}

	public override void ExecuteAction(ActionType action, string xmlToEdit)
	{
		throw new NotImplementedException();
	}

	public override void ExecuteAction(ActionType action)
	{
		throw new NotImplementedException();
	}

	public override XPathNodeIterator GetContextNodes()
	{
		throw new NotImplementedException();
	}

	public override XPathNodeIterator GetContextNodes(XPathNavigator nodeContext)
	{
		throw new NotImplementedException();
	}

	public override XPathNodeIterator GetContextNodes(XPathNavigator nodeContext, string controlId)
	{
		throw new NotImplementedException();
	}

	public override void SelectNodes(XPathNavigator startNode)
	{
		throw new NotImplementedException();
	}

	public override void SelectNodes(XPathNavigator startNode, XPathNavigator endNode)
	{
		throw new NotImplementedException();
	}

	public override void SelectNodes(XPathNavigator startNode, XPathNavigator endNode, string viewContext)
	{
		throw new NotImplementedException();
	}

	public override void SelectText(XPathNavigator xmlNode)
	{
		((View)this).SelectText(xmlNode, (string)null);
	}

	public override void SelectText(XPathNavigator xmlNode, string viewContext)
	{
		if (viewContext != null && (viewContext.Length == 0 || viewContext.Contains(" ")))
		{
			throw OMExceptionManager.CreateOMArgumentException("viewContext");
		}
		if (xmlNode == null)
		{
			throw OMExceptionManager.CreateOMArgumentException("xmlNode");
		}
		OMSecurityContext.ExecuteOMCall(_mainDocument.Solution, SecurityLevel.Domain, delegate
		{
			SelectControlText(XPathNavigatorHost.UnWrap(xmlNode), viewContext);
		});
	}

	public override void ShowMailItem(string destinationTo, string destinationCC, string destinationBcc, string subject, string body)
	{
		throw new NotImplementedException();
	}

	private void SelectControlText(XPathNavigator node, string ctrlId)
	{
		SnippetElement snippetElement = null;
		BaseControl baseControl = null;
		BindingServices bindingServices = new BindingServices(_mainDocument.MainXml, _mainDocument.Solution.XPathManager);
		EventLogProcessor.BuildBindingMap(bindingServices, _mainDocument.CurrentView.Snippet, _mainDocument.MainXml.CreateNavigator(), _mainDocument);
		string viewControlId;
		if (string.IsNullOrEmpty(ctrlId))
		{
			viewControlId = GetViewControlId(bindingServices, node);
			if (viewControlId == null)
			{
				throw OMExceptionManager.CreateInvalidControlSelectionException(viewControlId);
			}
		}
		else
		{
			viewControlId = GetViewControlId(bindingServices, ctrlId);
			XPathNavigator nodeById = bindingServices.GetNodeById(viewControlId);
			if (nodeById == null || !nodeById.Name.Equals(node.Name, StringComparison.OrdinalIgnoreCase))
			{
				throw OMExceptionManager.CreateInvalidControlSelectionException(ctrlId);
			}
		}
		snippetElement = bindingServices.GetSnippetElementById(viewControlId);
		if (snippetElement == null)
		{
			throw OMExceptionManager.CreateInvalidControlException(viewControlId);
		}
		baseControl = snippetElement.BaseControl;
		if (baseControl == null || baseControl.DisableEditing || !baseControl.ControlManifest.ContentEditable)
		{
			throw OMExceptionManager.CreateInvalidControlSelectionException(viewControlId);
		}
		_mainDocument.SelectingControlId = _mainDocument.HostInformation.FormID + "_" + viewControlId;
	}

	private static string GetViewControlId(BindingServices bindingServices, XPathNavigator node)
	{
		string text = null;
		Dictionary<string, BindingServices.NavigatorSnippetPair>.Enumerator enumerator = bindingServices.ControlToDataMap.GetEnumerator();
		while (enumerator.MoveNext())
		{
			BindingServices.NavigatorSnippetPair value = enumerator.Current.Value;
			string name = value.Navigator.Name;
			if (name.Equals(node.Name, StringComparison.OrdinalIgnoreCase))
			{
				if (!string.IsNullOrEmpty(text))
				{
					return null;
				}
				if (value.SnippetElement.ChildSnippetElements.Count == 0)
				{
					text = enumerator.Current.Key;
				}
			}
		}
		return text;
	}

	private static string GetViewControlId(BindingServices bindingServices, string ctrlId)
	{
		Dictionary<string, BindingServices.NavigatorSnippetPair>.Enumerator enumerator = bindingServices.ControlToDataMap.GetEnumerator();
		while (enumerator.MoveNext())
		{
			BindingServices.NavigatorSnippetPair value = enumerator.Current.Value;
			string ctrlId2 = value.SnippetElement.CtrlId;
			if (ctrlId2 != null && ctrlId2.Equals(ctrlId, StringComparison.OrdinalIgnoreCase))
			{
				return enumerator.Current.Key;
			}
		}
		return null;
	}
}
