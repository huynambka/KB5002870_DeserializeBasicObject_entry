using System;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Diagnostics;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPDiagnosticsEntry
{
	protected Guid m_PartitionId;

	protected Guid m_RowId;

	protected DateTime m_LogTime;

	protected string m_MachineName;

	public Guid ParitionId => m_PartitionId;

	public Guid RowId => m_RowId;

	public DateTime LogTime => m_LogTime;

	public string MachineName => m_MachineName;

	internal SPDiagnosticsEntry(SPKeyValuePairSerializationInfo info)
	{
		info.TryGetValue<Guid>("PartitionId", out m_PartitionId);
		info.TryGetValue<Guid>("RowId", out m_RowId);
		info.TryGetValue<DateTime>("LogTime", out m_LogTime);
		info.TryGetValue<string>("MachineName", out m_MachineName);
	}

	internal static SPKeyValuePairSerializationInfo GetKeyValuePairFromDataRecord(IDataRecord dataRecord)
	{
		SPKeyValuePairSerializationInfo sPKeyValuePairSerializationInfo = new SPKeyValuePairSerializationInfo();
		for (int i = 0; i < dataRecord.FieldCount; i++)
		{
			sPKeyValuePairSerializationInfo.AddValue(dataRecord.GetName(i), dataRecord.GetValue(i));
		}
		return sPKeyValuePairSerializationInfo;
	}
}
