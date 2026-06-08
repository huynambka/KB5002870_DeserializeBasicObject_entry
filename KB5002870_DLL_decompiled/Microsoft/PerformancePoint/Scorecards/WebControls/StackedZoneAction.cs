using System;
using System.Collections.Generic;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class StackedZoneAction
{
	private readonly IWebPartManagerInteraction _webPartManager;

	private readonly string _zoneId;

	private readonly List<ClientWebPart> _stackWebPartMembers = new List<ClientWebPart>();

	private readonly List<StackWebPart> _stackWebParts = new List<StackWebPart>();

	[CLSCompliant(false)]
	public StackedZoneAction(IWebPartManagerInteraction manager, string zoneId)
	{
		_webPartManager = manager;
		_zoneId = zoneId;
	}

	protected void Initialize()
	{
		WebPartZoneBase webPartZoneBase = _webPartManager.Zones[_zoneId];
		if (webPartZoneBase == null)
		{
			return;
		}
		foreach (WebPart webPart in webPartZoneBase.WebParts)
		{
			if (webPart is ClientWebPart)
			{
				_stackWebPartMembers.Add((ClientWebPart)webPart);
			}
			else if (webPart is StackWebPart)
			{
				_stackWebParts.Add(webPart as StackWebPart);
			}
		}
	}

	public void Execute()
	{
		Initialize();
		if (_stackWebParts.Count <= 0)
		{
			return;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		KeyValuePair<string, string> currentSelection = new KeyValuePair<string, string>(null, null);
		foreach (StackWebPart stackWebPart in _stackWebParts)
		{
			if (stackWebPart.CurrentSelection.Key != null)
			{
				currentSelection = stackWebPart.CurrentSelection;
				break;
			}
		}
		foreach (ClientWebPart stackWebPartMember in _stackWebPartMembers)
		{
			dictionary.Add(stackWebPartMember.ClientID, stackWebPartMember.Title);
			if (!stackWebPartMember.Hidden && (string.IsNullOrEmpty(currentSelection.Key) || stackWebPartMember.ClientID == currentSelection.Key))
			{
				currentSelection = new KeyValuePair<string, string>(stackWebPartMember.ClientID, stackWebPartMember.Title);
			}
		}
		foreach (StackWebPart stackWebPart2 in _stackWebParts)
		{
			stackWebPart2.CurrentSelection = currentSelection;
			stackWebPart2.SetStackOptions(dictionary);
		}
	}
}
