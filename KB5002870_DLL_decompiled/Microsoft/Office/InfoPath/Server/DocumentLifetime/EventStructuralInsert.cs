using System;
using System.Collections.Generic;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal abstract class EventStructuralInsert : Event
{
	protected enum Arguments
	{
		ContainerId,
		BeforeSiblingId,
		NewControlId,
		ArgumentCount
	}

	protected string _containerId;

	protected string _beforeSiblingId;

	protected string _newControlId;

	internal override int NumberOfArguments => 3;

	internal EventStructuralInsert()
	{
	}

	internal EventStructuralInsert(string containerId, string beforeSiblingId, string newControlId)
	{
		if (string.IsNullOrEmpty(containerId) || string.IsNullOrEmpty(newControlId))
		{
			throw new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.InvalidEventStructuralInsertArguments));
		}
		_containerId = containerId;
		_beforeSiblingId = beforeSiblingId;
		_newControlId = newControlId;
	}

	internal override List<EventBindingInfo> GetEventBindingInfo(BindingServices bindingServices, Dictionary<InfoPathXmlDocument, string> dataObjectDocuments)
	{
		return Event.GetEventBindingInfoFromSnippet(bindingServices, dataObjectDocuments, _containerId, returnBindingNode: false);
	}

	protected override bool TryParseArgument(int argumentIndex, string argument)
	{
		if (argumentIndex < 0 || argumentIndex >= NumberOfArguments)
		{
			return false;
		}
		switch ((Arguments)argumentIndex)
		{
		case Arguments.ContainerId:
			_containerId = argument;
			break;
		case Arguments.BeforeSiblingId:
			_beforeSiblingId = argument;
			break;
		case Arguments.NewControlId:
			_newControlId = argument;
			break;
		}
		return true;
	}

	protected static void InsertRelative(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor, ComponentType componentType, InsertAction insertAction, string containerId, string beforeSiblingId, string newControlId)
	{
		XPathNavigator xPathNavigator = null;
		XPathNavigator containerNodeIn = bindingServices.CreateNavigator(bindingServices.GetNodeById(containerId));
		XPathNavigator contextNodeIn = ((beforeSiblingId.Length == 0) ? null : bindingServices.CreateNavigator(bindingServices.GetNodeById(beforeSiblingId)));
		SnippetElement snippetElementById = bindingServices.GetSnippetElementById(containerId);
		if (snippetElementById != null && snippetElementById.XmlToEdit != null && snippetElementById.XmlToEdit.Length == 1)
		{
			EditingContext context = new EditingContext(componentType, insertAction, snippetElementById.XmlToEdit[0], containerNodeIn, contextNodeIn, bindingServices, document.XmlEventsNotifier, document);
			xPathNavigator = EditingCollection.InsertRelative(context);
			if (xPathNavigator == null)
			{
				document?.UserMessages.AddAlert(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.MobileInsertionFailed));
			}
		}
		if (xPathNavigator != null)
		{
			SnippetElement snippetElement = snippetElementById.ChildSnippetElements[0];
			eventLogProcessor.MapSnippetDynamically(newControlId, snippetElement, xPathNavigator.CreateNavigator());
		}
	}
}
