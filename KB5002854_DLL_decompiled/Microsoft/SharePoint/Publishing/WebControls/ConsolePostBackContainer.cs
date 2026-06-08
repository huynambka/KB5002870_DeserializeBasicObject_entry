using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[MdsCompliant(IsCompliant = true)]
internal class ConsolePostBackContainer : WebControl
{
	private Hashtable controlHash;

	public ConsolePostBackContainer(ConsoleNode rootNode)
	{
		controlHash = new Hashtable();
		addControlsToHashtable(rootNode);
		foreach (object value in controlHash.Values)
		{
			Control child = value as Control;
			Controls.Add(child);
		}
	}

	private ConsolePostBackContainer()
	{
	}

	private void addControlsToHashtable(ConsoleNode myNode)
	{
		if (myNode == null)
		{
			return;
		}
		if (myNode.Action != null)
		{
			if (controlHash.ContainsKey(myNode.Id))
			{
				controlHash.Remove(myNode.Id);
			}
			controlHash.Add(myNode.Id, myNode.Action);
		}
		foreach (ConsoleNode childConsoleNode in myNode.ChildConsoleNodes)
		{
			addControlsToHashtable(childConsoleNode);
		}
	}
}
