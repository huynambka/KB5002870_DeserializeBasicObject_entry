using System;
using System.Collections.Generic;
using Cil;
using Cil.Config;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Publishing.ReliabilityMonitoring;

internal class KillSwitchConfiguration : IConfiguration
{
	private readonly Guid killSwitch;

	private readonly string lastModifiedDate;

	private readonly string label;

	public KillSwitchConfiguration(Guid killSwitch, string lastModifiedDate, string label)
	{
		this.killSwitch = killSwitch;
		this.lastModifiedDate = lastModifiedDate;
		this.label = label;
	}

	public ShouldLogDecision ShouldLogEvent(LoggableEvent e)
	{
		if (!SPKillSwitch.IsActivated(killSwitch, lastModifiedDate, label))
		{
			return (ShouldLogDecision)2;
		}
		return (ShouldLogDecision)1;
	}

	public IEnumerable<IEventSink> SinksForEvent(LoggableEvent e)
	{
		return null;
	}
}
