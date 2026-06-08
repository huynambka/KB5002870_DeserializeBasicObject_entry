using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventXCollectionRemoveAll : Event
{
	private enum Arguments
	{
		ControlId,
		Unused1,
		Unused2,
		ArgumentCount
	}

	private string _controlId;

	internal override int NumberOfArguments => 3;

	internal override EventType Type => EventType.XCollectionRemoveAll;

	internal override bool ChangesDocument => true;

	internal EventXCollectionRemoveAll()
	{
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

	internal override void Play(Document document, BindingServices bindingServices, EventLogProcessor eventLogProcessor)
	{
		RemoveAll(document, bindingServices, _controlId);
	}

	private static void RemoveAll(Document document, BindingServices bindingServices, string controlId)
	{
		XPathNavigator context = bindingServices.CreateNavigator(bindingServices.GetNodeById(controlId));
		SnippetElement snippetElementById = bindingServices.GetSnippetElementById(controlId);
		if (snippetElementById == null)
		{
			return;
		}
		XmlToEdit xmlToEdit = snippetElementById.XmlToEdit[0];
		XPathNodeIterator xPathNodeIterator = bindingServices.SelectNodes(context, xmlToEdit.ItemXPath);
		if (xPathNodeIterator == null || xPathNodeIterator.Count <= 0)
		{
			return;
		}
		bool flag = !xPathNodeIterator.MoveNext();
		while (!flag)
		{
			XPathNavigator xPathNavigator = xPathNodeIterator.Current.Clone();
			flag = !xPathNodeIterator.MoveNext();
			try
			{
				xPathNavigator.DeleteSelf();
			}
			catch (SchemaValidationException)
			{
				if (document != null)
				{
					document.UserMessages.AddAlert(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.MobileRemovalFailed));
					break;
				}
				ULS.ShipAssertTag(1831892593u, ULSCat.msoulscat_formservices_runtime, condition: false);
				throw;
			}
		}
	}
}
