using System.Runtime.Serialization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint;

[DataContract(Name = "ServiceResourceConsumption", Namespace = "http://schemas.microsoft.com/sharepoint/servicecontext")]
internal sealed class SPServiceResourceConsumptionHeaderInfo
{
	internal const string HeaderName = "ServiceResourceConsumption";

	internal const string HeaderNamespace = "http://schemas.microsoft.com/sharepoint/servicecontext";

	[DataMember(Name = "TotalSqlQueryCount")]
	private int m_TotalSqlQueryCount;

	[DataMember(Name = "TotalSqlQueryDuration")]
	private int m_TotalSqlQueryDuration;

	[DataMember(Name = "CPUMCycles")]
	private long m_CPUMCycles;

	[DataMember(Name = "CPUDuration")]
	private long m_CPUDuration;

	[DataMember(Name = "ManagedMemoryBytes")]
	private long? m_ManagedMemoryBytes;

	[DataMember(Name = "ManagedMemoryBytesLOH")]
	private long? m_ManagedMemoryBytesLOH;

	[DataMember(Name = "ServerDuration")]
	private long m_ServerDuration;

	[DataMember(Name = "ServerName")]
	private string m_ServerName;

	public int TotalSqlQueryCount => m_TotalSqlQueryCount;

	public int TotalSqlQueryDuration => m_TotalSqlQueryDuration;

	public long CPUMCycles => m_CPUMCycles;

	public long CPUDuration => m_CPUDuration;

	public long? ManagedMemoryBytes => m_ManagedMemoryBytes;

	public long? ManagedMemoryBytesLOH => m_ManagedMemoryBytesLOH;

	public long ServerDuration => m_ServerDuration;

	public string ServerName => m_ServerName;

	private SPServiceResourceConsumptionHeaderInfo(int sqlQueryCount, int sqlQueryDuration, long cpuCycles, long cpuDuration, long? managedMemoryBytes, long? managedMemoryBytesLOH, long serverDuration, string serverName)
	{
		m_TotalSqlQueryCount = sqlQueryCount;
		m_TotalSqlQueryDuration = sqlQueryDuration;
		m_CPUMCycles = cpuCycles;
		m_CPUDuration = cpuDuration;
		m_ManagedMemoryBytes = managedMemoryBytes;
		m_ManagedMemoryBytesLOH = managedMemoryBytesLOH;
		m_ServerDuration = serverDuration;
		m_ServerName = serverName;
	}

	public static SPServiceResourceConsumptionHeaderInfo Create(SPRequestUsageEntry requestUsageEntry)
	{
		string serverName = string.Empty;
		try
		{
			serverName = SPServer.LocalOrThrow.Name;
		}
		catch
		{
		}
		return new SPServiceResourceConsumptionHeaderInfo(requestUsageEntry.QueryCount, (int)requestUsageEntry.QueryDurationSum, requestUsageEntry.CPUMCycles, requestUsageEntry.CPUDuration, requestUsageEntry.ManagedMemoryBytes, requestUsageEntry.ManagedMemoryBytesLOH, requestUsageEntry.Duration, serverName);
	}
}
