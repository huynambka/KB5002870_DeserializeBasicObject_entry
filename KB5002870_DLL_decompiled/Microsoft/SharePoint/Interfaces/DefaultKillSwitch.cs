using System;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Interfaces;

internal class DefaultKillSwitch : IKillSwitch
{
	private Guid guid;

	private string date;

	private string label;

	public DefaultKillSwitch(Guid guid, string date, string label)
	{
		this.guid = guid;
		this.date = date;
		this.label = label;
	}

	public virtual bool IsActivated()
	{
		return SPKillSwitch.IsActivated(guid, date, label);
	}
}
