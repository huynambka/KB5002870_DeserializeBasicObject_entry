using System.Collections.Generic;
using Cil;
using Cil.Config;

namespace Microsoft.SharePoint.Publishing.ReliabilityMonitoring;

internal class SiphonSinkConfiguration : IConfiguration
{
	private readonly IConfiguration configurationToCheck;

	public SiphonSinkConfiguration(IConfiguration configurationToCheck = null)
	{
		this.configurationToCheck = configurationToCheck;
	}

	public ShouldLogDecision ShouldLogEvent(LoggableEvent e)
	{
		return (ShouldLogDecision)2;
	}

	public IEnumerable<IEventSink> SinksForEvent(LoggableEvent e)
	{
		return null;
	}
}
