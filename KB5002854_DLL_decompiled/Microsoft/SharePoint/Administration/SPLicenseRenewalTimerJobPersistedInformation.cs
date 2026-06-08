using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("AF6026AC-890E-4CA4-8453-48EB6283D2C9")]
[Serializable]
internal class SPLicenseRenewalTimerJobPersistedInformation : SPPersistedObject
{
	[Persisted]
	private Dictionary<Guid, Guid> mappingsTickets;

	[Persisted]
	private int numberOfSubsequentJobFailures;

	internal Dictionary<Guid, Guid> MappingsTickets => mappingsTickets;

	internal int NumberOfSubsequentJobFailures
	{
		get
		{
			return numberOfSubsequentJobFailures;
		}
		set
		{
			numberOfSubsequentJobFailures = value;
		}
	}

	public SPLicenseRenewalTimerJobPersistedInformation()
	{
	}

	public SPLicenseRenewalTimerJobPersistedInformation(SPService parent)
		: base("SPLicenseRenewalTimerJobPersistedInformation" + parent.Id, parent)
	{
		mappingsTickets = new Dictionary<Guid, Guid>();
		numberOfSubsequentJobFailures = 0;
	}
}
