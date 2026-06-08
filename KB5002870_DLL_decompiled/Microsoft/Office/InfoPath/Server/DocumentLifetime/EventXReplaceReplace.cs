using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class EventXReplaceReplace : Event
{
	private enum Arguments
	{
		ControlId,
		ReplaceWithId,
		NewControlId,
		ArgumentCount
	}

	private string _controlId;

	private string _replaceWithId;

	internal override int NumberOfArguments => 3;

	internal override EventType Type => EventType.XReplaceReplace;

	internal override bool ChangesDocument => true;

	internal EventXReplaceReplace()
	{
	}

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		XPathNavigator xPathNavigator = null;
		XPathNavigator xPathNavigator2 = bindingServices.CreateNavigator(bindingServices.GetNodeById(_controlId));
		XPathNavigator containerNodeIn = bindingServices.CreateNavigator(bindingServices.GetNodeById(_replaceWithId));
		SnippetElement snippetElementById = bindingServices.GetSnippetElementById(_replaceWithId);
		if (xPathNavigator2 != null && snippetElementById != null && snippetElementById.BaseControl is ChoiceSection choiceSection && !string.IsNullOrEmpty(choiceSection.ReplaceXmlToEdit))
		{
			XmlToEdit xmlToEdit = document.CurrentView.Editing.XmlToEditItems[choiceSection.ReplaceXmlToEdit];
			if (xmlToEdit != null)
			{
				EditingContext context = new EditingContext(ComponentType.Replace, InsertAction.Insert, xmlToEdit, containerNodeIn, xPathNavigator2, bindingServices, document.XmlEventsNotifier, document);
				xPathNavigator = EditingCollection.Replace(context);
			}
		}
		if (xPathNavigator == null)
		{
			throw new InfoPathControlNotFoundException();
		}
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
		case Arguments.ReplaceWithId:
			_replaceWithId = argument;
			break;
		}
		return true;
	}
}
