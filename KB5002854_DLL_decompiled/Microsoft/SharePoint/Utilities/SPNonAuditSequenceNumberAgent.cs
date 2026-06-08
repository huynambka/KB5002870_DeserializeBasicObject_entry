using Microsoft.SharePoint.Utilities.SequenceNumbers;

namespace Microsoft.SharePoint.Utilities;

internal class SPNonAuditSequenceNumberAgent : SPSequenceNumberAgent
{
	private const string AgentName = "SPNonAudit";

	internal static readonly SPNonAuditSequenceNumberAgent LocalAgent;

	static SPNonAuditSequenceNumberAgent()
	{
		LocalAgent = new SPNonAuditSequenceNumberAgent();
	}

	private SPNonAuditSequenceNumberAgent()
		: base("SPNonAudit")
	{
	}
}
