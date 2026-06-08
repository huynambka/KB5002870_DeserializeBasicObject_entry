using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUserProfileADImportUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private DateTime m_ImportStartTime;

	private string m_DcName;

	private DateTime m_ImportEndTime;

	private long m_ImportSuccessCount;

	private long m_ImportFailureCount;

	private long m_ImportIgnoredCount;

	private long m_ImportTimeSpentInDirectory;

	private long m_ImportTimeSpentInProfile;

	private long m_ImportTimeSpentInDefrag;

	private long m_ImportDefragCount;

	private long m_ImportMaxDefragTime;

	private long m_RetrySuccessCount;

	private long m_RetryFailureCount;

	private long m_RetryIgnoredCount;

	private long m_RetryTimeSpentInDirectory;

	private long m_RetryTimeSpentInProfile;

	private string m_Message1;

	private string m_Message2;

	private string m_Message3;

	private string m_Message4;

	private string m_Message5;

	private string m_Message6;

	private string m_Message7;

	private string m_Message8;

	private long m_NumTenants;

	private long m_NumOUs;

	private long m_ExportAdds;

	private long m_ExportDeletes;

	private long m_ExportUpdates;

	private long m_TotalUsersInDB;

	private long m_TotalGroupsInDB;

	private byte m_TerminationCode;

	private long m_TotalUsersImported;

	private long m_TotalGroupsImported;

	public override Type ParentType => typeof(SPUserProfileADImportUsageDefinition);

	public DateTime ImportStartTime
	{
		get
		{
			return m_ImportStartTime;
		}
		set
		{
			m_ImportStartTime = value;
		}
	}

	public string DcName
	{
		get
		{
			return m_DcName;
		}
		set
		{
			m_DcName = value;
		}
	}

	public DateTime ImportEndTime
	{
		get
		{
			return m_ImportEndTime;
		}
		set
		{
			m_ImportEndTime = value;
		}
	}

	public long ImportSuccessCount
	{
		get
		{
			return m_ImportSuccessCount;
		}
		set
		{
			m_ImportSuccessCount = value;
		}
	}

	public long ImportFailureCount
	{
		get
		{
			return m_ImportFailureCount;
		}
		set
		{
			m_ImportFailureCount = value;
		}
	}

	public long ImportIgnoredCount
	{
		get
		{
			return m_ImportIgnoredCount;
		}
		set
		{
			m_ImportIgnoredCount = value;
		}
	}

	public long ImportTimeSpentInDirectory
	{
		get
		{
			return m_ImportTimeSpentInDirectory;
		}
		set
		{
			m_ImportTimeSpentInDirectory = value;
		}
	}

	public long ImportTimeSpentInProfile
	{
		get
		{
			return m_ImportTimeSpentInProfile;
		}
		set
		{
			m_ImportTimeSpentInProfile = value;
		}
	}

	public long ImportTimeSpentInDefrag
	{
		get
		{
			return m_ImportTimeSpentInDefrag;
		}
		set
		{
			m_ImportTimeSpentInDefrag = value;
		}
	}

	public long ImportDefragCount
	{
		get
		{
			return m_ImportDefragCount;
		}
		set
		{
			m_ImportDefragCount = value;
		}
	}

	public long ImportMaxDefragTime
	{
		get
		{
			return m_ImportMaxDefragTime;
		}
		set
		{
			m_ImportMaxDefragTime = value;
		}
	}

	public long RetrySuccessCount
	{
		get
		{
			return m_RetrySuccessCount;
		}
		set
		{
			m_RetrySuccessCount = value;
		}
	}

	public long RetryFailureCount
	{
		get
		{
			return m_RetryFailureCount;
		}
		set
		{
			m_RetryFailureCount = value;
		}
	}

	public long RetryIgnoredCount
	{
		get
		{
			return m_RetryIgnoredCount;
		}
		set
		{
			m_RetryIgnoredCount = value;
		}
	}

	public long RetryTimeSpentInDirectory
	{
		get
		{
			return m_RetryTimeSpentInDirectory;
		}
		set
		{
			m_RetryTimeSpentInDirectory = value;
		}
	}

	public long RetryTimeSpentInProfile
	{
		get
		{
			return m_RetryTimeSpentInProfile;
		}
		set
		{
			m_RetryTimeSpentInProfile = value;
		}
	}

	public string Message1
	{
		get
		{
			return m_Message1;
		}
		set
		{
			m_Message1 = value;
		}
	}

	public string Message2
	{
		get
		{
			return m_Message2;
		}
		set
		{
			m_Message2 = value;
		}
	}

	public string Message3
	{
		get
		{
			return m_Message3;
		}
		set
		{
			m_Message3 = value;
		}
	}

	public string Message4
	{
		get
		{
			return m_Message4;
		}
		set
		{
			m_Message4 = value;
		}
	}

	public string Message5
	{
		get
		{
			return m_Message5;
		}
		set
		{
			m_Message5 = value;
		}
	}

	public string Message6
	{
		get
		{
			return m_Message6;
		}
		set
		{
			m_Message6 = value;
		}
	}

	public string Message7
	{
		get
		{
			return m_Message7;
		}
		set
		{
			m_Message7 = value;
		}
	}

	public string Message8
	{
		get
		{
			return m_Message8;
		}
		set
		{
			m_Message8 = value;
		}
	}

	public long NumTenants
	{
		get
		{
			return m_NumTenants;
		}
		set
		{
			m_NumTenants = value;
		}
	}

	public long NumOUs
	{
		get
		{
			return m_NumOUs;
		}
		set
		{
			m_NumOUs = value;
		}
	}

	public long ExportAdds
	{
		get
		{
			return m_ExportAdds;
		}
		set
		{
			m_ExportAdds = value;
		}
	}

	public long ExportDeletes
	{
		get
		{
			return m_ExportDeletes;
		}
		set
		{
			m_ExportDeletes = value;
		}
	}

	public long ExportUpdates
	{
		get
		{
			return m_ExportUpdates;
		}
		set
		{
			m_ExportUpdates = value;
		}
	}

	public long TotalUsersInDB
	{
		get
		{
			return m_TotalUsersInDB;
		}
		set
		{
			m_TotalUsersInDB = value;
		}
	}

	public long TotalGroupsInDB
	{
		get
		{
			return m_TotalGroupsInDB;
		}
		set
		{
			m_TotalGroupsInDB = value;
		}
	}

	public byte TerminationCode
	{
		get
		{
			return m_TerminationCode;
		}
		set
		{
			m_TerminationCode = value;
		}
	}

	public long TotalUsersImported
	{
		get
		{
			return m_TotalUsersImported;
		}
		set
		{
			m_TotalUsersImported = value;
		}
	}

	public long TotalGroupsImported
	{
		get
		{
			return m_TotalGroupsImported;
		}
		set
		{
			m_TotalGroupsImported = value;
		}
	}

	public SPUserProfileADImportUsageEntry()
	{
	}

	internal SPUserProfileADImportUsageEntry(SPKeyValuePairSerializationInfo info)
	{
		info.TryGetValue<DateTime>("ImportStartTime", out m_ImportStartTime);
		info.TryGetValue<string>("DcName", out m_DcName);
		info.TryGetValue<DateTime>("ImportEndTime", out m_ImportEndTime);
		info.TryGetValue<long>("ImportSuccessCount", out m_ImportSuccessCount);
		info.TryGetValue<long>("ImportFailureCount", out m_ImportFailureCount);
		info.TryGetValue<long>("ImportIgnoredCount", out m_ImportIgnoredCount);
		info.TryGetValue<long>("ImportTimeSpentInDirectory", out m_ImportTimeSpentInDirectory);
		info.TryGetValue<long>("ImportTimeSpentInProfile", out m_ImportTimeSpentInProfile);
		info.TryGetValue<long>("ImportTimeSpentInDefrag", out m_ImportTimeSpentInDefrag);
		info.TryGetValue<long>("ImportDefragCount", out m_ImportDefragCount);
		info.TryGetValue<long>("ImportMaxDefragTime", out m_ImportMaxDefragTime);
		info.TryGetValue<long>("RetrySuccessCount", out m_RetrySuccessCount);
		info.TryGetValue<long>("RetryFailureCount", out m_RetryFailureCount);
		info.TryGetValue<long>("RetryIgnoredCount", out m_RetryIgnoredCount);
		info.TryGetValue<long>("RetryTimeSpentInDirectory", out m_RetryTimeSpentInDirectory);
		info.TryGetValue<long>("RetryTimeSpentInProfile", out m_RetryTimeSpentInProfile);
		info.TryGetValue<string>("Message1", out m_Message1);
		info.TryGetValue<string>("Message2", out m_Message2);
		info.TryGetValue<string>("Message3", out m_Message3);
		info.TryGetValue<string>("Message4", out m_Message4);
		info.TryGetValue<string>("Message5", out m_Message5);
		info.TryGetValue<string>("Message6", out m_Message6);
		info.TryGetValue<string>("Message7", out m_Message7);
		info.TryGetValue<string>("Message8", out m_Message8);
		info.TryGetValue<long>("NumTenants", out m_NumTenants);
		info.TryGetValue<long>("NumOUs", out m_NumOUs);
		info.TryGetValue<long>("ExportAdds", out m_ExportAdds);
		info.TryGetValue<long>("ExportDeletes", out m_ExportDeletes);
		info.TryGetValue<long>("ExportUpdates", out m_ExportUpdates);
		info.TryGetValue<long>("TotalUsersInDB", out m_TotalUsersInDB);
		info.TryGetValue<long>("TotalGroupsInDB", out m_TotalGroupsInDB);
		info.TryGetValue<byte>("TerminationCode", out m_TerminationCode);
		info.TryGetValue<long>("TotalUsersImported", out m_TotalUsersImported);
		info.TryGetValue<long>("TotalGroupsImported", out m_TotalGroupsImported);
	}

	public SPUserProfileADImportUsageEntry(object[] value)
		: base(value)
	{
		m_ImportStartTime = (DateTime)value[SPUsageEntry.CommonColumnCount];
		m_DcName = (string)value[SPUsageEntry.CommonColumnCount + 1];
		m_ImportEndTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 2];
		m_ImportSuccessCount = (long)value[SPUsageEntry.CommonColumnCount + 3];
		m_ImportFailureCount = (long)value[SPUsageEntry.CommonColumnCount + 4];
		m_ImportIgnoredCount = (long)value[SPUsageEntry.CommonColumnCount + 5];
		m_ImportTimeSpentInDirectory = (long)value[SPUsageEntry.CommonColumnCount + 6];
		m_ImportTimeSpentInProfile = (long)value[SPUsageEntry.CommonColumnCount + 7];
		m_ImportTimeSpentInDefrag = (long)value[SPUsageEntry.CommonColumnCount + 8];
		m_ImportDefragCount = (long)value[SPUsageEntry.CommonColumnCount + 9];
		m_ImportMaxDefragTime = (long)value[SPUsageEntry.CommonColumnCount + 10];
		m_RetrySuccessCount = (long)value[SPUsageEntry.CommonColumnCount + 11];
		m_RetryFailureCount = (long)value[SPUsageEntry.CommonColumnCount + 12];
		m_RetryIgnoredCount = (long)value[SPUsageEntry.CommonColumnCount + 13];
		m_RetryTimeSpentInDirectory = (long)value[SPUsageEntry.CommonColumnCount + 14];
		m_RetryTimeSpentInProfile = (long)value[SPUsageEntry.CommonColumnCount + 15];
		m_Message1 = (string)value[SPUsageEntry.CommonColumnCount + 16];
		m_Message2 = (string)value[SPUsageEntry.CommonColumnCount + 17];
		m_Message3 = (string)value[SPUsageEntry.CommonColumnCount + 18];
		m_Message4 = (string)value[SPUsageEntry.CommonColumnCount + 19];
		m_Message5 = (string)value[SPUsageEntry.CommonColumnCount + 20];
		m_Message6 = (string)value[SPUsageEntry.CommonColumnCount + 21];
		m_Message7 = (string)value[SPUsageEntry.CommonColumnCount + 22];
		m_Message8 = (string)value[SPUsageEntry.CommonColumnCount + 23];
		m_NumTenants = (long)value[SPUsageEntry.CommonColumnCount + 24];
		m_NumOUs = (long)value[SPUsageEntry.CommonColumnCount + 25];
		m_ExportAdds = (long)value[SPUsageEntry.CommonColumnCount + 26];
		m_ExportDeletes = (long)value[SPUsageEntry.CommonColumnCount + 27];
		m_ExportUpdates = (long)value[SPUsageEntry.CommonColumnCount + 28];
		m_TotalUsersInDB = (long)value[SPUsageEntry.CommonColumnCount + 29];
		m_TotalGroupsInDB = (long)value[SPUsageEntry.CommonColumnCount + 30];
		m_TerminationCode = (byte)value[SPUsageEntry.CommonColumnCount + 31];
		m_TotalUsersImported = (long)value[SPUsageEntry.CommonColumnCount + 32];
		m_TotalGroupsImported = (long)value[SPUsageEntry.CommonColumnCount + 33];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("ImportStartTime", m_ImportStartTime);
		info.AddValue("DcName", m_DcName);
		info.AddValue("ImportEndTime", m_ImportEndTime);
		info.AddValue("ImportSuccessCount", m_ImportSuccessCount);
		info.AddValue("ImportFailureCount", m_ImportFailureCount);
		info.AddValue("ImportIgnoredCount", m_ImportIgnoredCount);
		info.AddValue("ImportTimeSpentInDirectory", m_ImportTimeSpentInDirectory);
		info.AddValue("ImportTimeSpentInProfile", m_ImportTimeSpentInProfile);
		info.AddValue("ImportTimeSpentInDefrag", m_ImportTimeSpentInDefrag);
		info.AddValue("ImportDefragCount", m_ImportDefragCount);
		info.AddValue("ImportMaxDefragTime", m_ImportMaxDefragTime);
		info.AddValue("RetrySuccessCount", m_RetrySuccessCount);
		info.AddValue("RetryFailureCount", m_RetryFailureCount);
		info.AddValue("RetryIgnoredCount", m_RetryIgnoredCount);
		info.AddValue("RetryTimeSpentInDirectory", m_RetryTimeSpentInDirectory);
		info.AddValue("RetryTimeSpentInProfile", m_RetryTimeSpentInProfile);
		info.AddValue("Message1", m_Message1);
		info.AddValue("Message2", m_Message2);
		info.AddValue("Message3", m_Message3);
		info.AddValue("Message4", m_Message4);
		info.AddValue("Message5", m_Message5);
		info.AddValue("Message6", m_Message6);
		info.AddValue("Message7", m_Message7);
		info.AddValue("Message8", m_Message8);
		info.AddValue("NumTenants", m_NumTenants);
		info.AddValue("NumOUs", m_NumOUs);
		info.AddValue("ExportAdds", m_ExportAdds);
		info.AddValue("ExportDeletes", m_ExportDeletes);
		info.AddValue("ExportUpdates", m_ExportUpdates);
		info.AddValue("TotalUsersInDB", m_TotalUsersInDB);
		info.AddValue("TotalGroupsInDB", m_TotalGroupsInDB);
		info.AddValue("TerminationCode", m_TerminationCode);
		info.AddValue("TotalUsersImported", m_TotalUsersImported);
		info.AddValue("TotalGroupsImported", m_TotalGroupsImported);
	}

	public string AddMessage(string format, params object[] args)
	{
		string text = string.Format(CultureInfo.InvariantCulture, format, args);
		if (string.IsNullOrEmpty(m_Message1))
		{
			m_Message1 = text;
		}
		else if (string.IsNullOrEmpty(m_Message2))
		{
			m_Message2 = text;
		}
		else if (string.IsNullOrEmpty(m_Message3))
		{
			m_Message3 = text;
		}
		else if (string.IsNullOrEmpty(m_Message4))
		{
			m_Message4 = text;
		}
		else if (string.IsNullOrEmpty(m_Message5))
		{
			m_Message5 = text;
		}
		else if (string.IsNullOrEmpty(m_Message6))
		{
			m_Message6 = text;
		}
		else if (string.IsNullOrEmpty(m_Message7))
		{
			m_Message7 = text;
		}
		else if (string.IsNullOrEmpty(m_Message8))
		{
			m_Message8 = text;
		}
		return text;
	}
}
