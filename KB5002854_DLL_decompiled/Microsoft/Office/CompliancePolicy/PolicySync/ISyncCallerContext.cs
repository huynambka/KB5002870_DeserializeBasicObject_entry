namespace Microsoft.Office.CompliancePolicy.PolicySync;

public interface ISyncCallerContext
{
	string PartnerName { get; }

	new string ToString();
}
