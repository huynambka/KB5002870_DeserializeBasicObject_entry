using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPAzureAccessControlReadDelegationResponse
{
	private List<SPAzureAccessControlDelegation> m_Delegation;

	public List<SPAzureAccessControlDelegation> Delegation
	{
		get
		{
			return m_Delegation;
		}
		set
		{
			m_Delegation = value;
		}
	}
}
