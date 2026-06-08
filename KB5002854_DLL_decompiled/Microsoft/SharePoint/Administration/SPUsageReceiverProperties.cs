using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUsageReceiverProperties
{
	private SPUsageDefinition m_UsageDefinition;

	private IEnumerator<SPUsageEntry> m_UsageEntries;

	public SPUsageDefinition UsageDefinition => m_UsageDefinition;

	public IEnumerator<SPUsageEntry> UsageEntries => m_UsageEntries;

	internal SPUsageReceiverProperties(SPUsageDefinition usageDefinition, IEnumerator<SPUsageEntry> usageEntries)
	{
		if (usageDefinition == null)
		{
			throw new ArgumentNullException("usageDefinition");
		}
		m_UsageDefinition = usageDefinition;
		m_UsageEntries = usageEntries;
	}
}
