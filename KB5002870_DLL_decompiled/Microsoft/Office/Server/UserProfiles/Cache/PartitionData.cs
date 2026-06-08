using System;
using System.Collections;

namespace Microsoft.Office.Server.UserProfiles.Cache;

internal class PartitionData
{
	internal string m_AllPropertyIDs;

	internal string m_ExtendedPropertyIDs;

	internal Hashtable m_PropertyIdToNameMapForPartition;

	internal Hashtable m_PropertyNameToIdMapForPartition;

	internal DateTime m_TimeOfLatestChangeSeenUTC;

	internal long m_TokenOfLatestChangeSeen;

	internal PartitionData()
	{
	}
}
