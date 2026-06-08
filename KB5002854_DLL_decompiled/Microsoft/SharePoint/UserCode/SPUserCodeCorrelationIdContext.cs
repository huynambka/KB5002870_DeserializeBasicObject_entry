using System;
using System.Runtime.Remoting.Messaging;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
internal class SPUserCodeCorrelationIdContext : ILogicalThreadAffinative
{
	internal const string UserCodeCorrelationIdContextKey = "SP_USERCODE_CORRELATIONID_CONTEXT_ID";

	private Guid m_correlationId = Guid.Empty;

	internal Guid CorrelationId
	{
		get
		{
			return m_correlationId;
		}
		set
		{
			m_correlationId = value;
		}
	}

	internal SPUserCodeCorrelationIdContext(Guid correlationId)
	{
		m_correlationId = correlationId;
	}
}
