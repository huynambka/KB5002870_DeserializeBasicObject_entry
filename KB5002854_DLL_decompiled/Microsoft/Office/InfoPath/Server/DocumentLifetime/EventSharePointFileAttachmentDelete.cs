using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class EventSharePointFileAttachmentDelete : Event
{
	private enum Arguments
	{
		ControlId = 0,
		ArgumentCount = 3
	}

	protected string _controlId;

	internal override int NumberOfArguments => 3;

	internal override EventType Type => EventType.SharePointFileAttachmentDelete;

	internal override bool ChangesDocument => true;

	internal EventSharePointFileAttachmentDelete()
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
		XPathNavigator nodeById = bindingServices.GetNodeById(_controlId);
		if (nodeById != null)
		{
			DeleteFromSessionState(document, nodeById);
			nodeById.DeleteSelf();
			bindingServices.UnmapControl(_controlId);
		}
	}

	private static void DeleteFromSessionState(Document document, XPathNavigator node)
	{
		InfoPathNodeMetadata infoPathNodeMetadata = ((!(node is IInfoPathNodeMetadata infoPathNodeMetadata2)) ? null : infoPathNodeMetadata2.Metadata);
		if (infoPathNodeMetadata != null)
		{
			bool sPFileAttachmentIsServerUrl = infoPathNodeMetadata.SPFileAttachmentIsServerUrl;
			string sPFileAttachmentSessionStateKey = infoPathNodeMetadata.SPFileAttachmentSessionStateKey;
			if (!sPFileAttachmentIsServerUrl && sPFileAttachmentSessionStateKey != null)
			{
				DocumentChildState.DeleteChildState(document, sPFileAttachmentSessionStateKey);
			}
		}
	}
}
