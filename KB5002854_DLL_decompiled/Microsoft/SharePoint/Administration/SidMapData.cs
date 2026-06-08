using System;
using System.Security.Principal;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal class SidMapData
{
	private SecurityIdentifier m_source;

	private SecurityIdentifier m_targetSID;

	private Guid m_target;

	private Guid m_subscriptionId;

	public SecurityIdentifier source => m_source;

	public SecurityIdentifier targetSID => m_targetSID;

	public Guid target => m_target;

	public Guid subscriptionId => m_subscriptionId;

	public SidMapData(SecurityIdentifier source, Guid target, Guid subscriptionId)
	{
		if (null == source)
		{
			ULS.SendTraceTag(20754561u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected null in source SecurityIdentifier.");
			throw new ArgumentNullException("source");
		}
		if (Guid.Empty == target)
		{
			ULS.SendTraceTag(20754562u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected empty target.");
			throw new ArgumentException(null, "target");
		}
		if (Guid.Empty == subscriptionId)
		{
			ULS.SendTraceTag(20754563u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected empty subscription ID.");
			throw new ArgumentException(null, "subscriptionId");
		}
		m_source = source;
		m_target = target;
		m_subscriptionId = subscriptionId;
	}

	public SidMapData(SecurityIdentifier source, SecurityIdentifier targetSID, Guid target, Guid subscriptionId)
		: this(source, target, subscriptionId)
	{
		if (null == targetSID)
		{
			ULS.SendTraceTag(20754564u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unexpected null in targetSID SecurityIdentifier.");
			throw new ArgumentNullException("targetSID");
		}
		m_targetSID = targetSID;
	}
}
