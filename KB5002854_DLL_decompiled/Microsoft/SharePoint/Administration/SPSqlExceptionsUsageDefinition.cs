using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("DDA4B9F3-5646-3479-98A5-372594E5E756")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSqlExceptionsUsageDefinition : SPUsageProvider
{
	private const string ProviderName = "SqlExceptionsData";

	[Persisted]
	public int ExceptionThreshold = 500;

	[Persisted]
	private bool m_EnableForSuccessCollection = true;

	[Persisted]
	private DateTime m_EnableForSuccessCollectionSetTime = DateTime.MinValue;

	private List<SPColumnDefinition> m_Columns;

	public override string TableName => "SqlExceptionsData";

	public bool EnableForSuccessCollection
	{
		get
		{
			return m_EnableForSuccessCollection;
		}
		set
		{
			m_EnableForSuccessCollection = value;
			m_EnableForSuccessCollectionSetTime = DateTime.UtcNow;
		}
	}

	public DateTime EnableForSuccessCollectionSetTime => m_EnableForSuccessCollectionSetTime;

	public override IList<SPColumnDefinition> Columns
	{
		get
		{
			if (m_Columns == null)
			{
				List<SPColumnDefinition> list = new List<SPColumnDefinition>();
				list.Add(new SPColumnDefinition("DataSource", SqlDbType.NVarChar, 100));
				list.Add(new SPColumnDefinition("InitialCatalog", SqlDbType.NVarChar, 100));
				list.Add(new SPColumnDefinition("UserID", SqlDbType.NVarChar, 100));
				list.Add(new SPColumnDefinition("ExceptionNumber", SqlDbType.Int));
				list.Add(new SPColumnDefinition("Count", SqlDbType.Int));
				list.Add(new SPColumnDefinition("StartTime", SqlDbType.DateTime));
				list.Add(new SPColumnDefinition("EndTime", SqlDbType.DateTime));
				list.Add(new SPColumnDefinition("Retried", SqlDbType.Bit));
				list.Add(new SPColumnDefinition("ProcessName", SqlDbType.NVarChar, 100));
				m_Columns = list;
			}
			return m_Columns;
		}
	}

	public override Type UsageEntryType => typeof(SPSqlExceptionsUsageEntry);

	public override string Description => SPResource.GetString("SPSqlExceptionsUsageDefinitionDescription");

	public static SPSqlExceptionsUsageDefinition Local
	{
		get
		{
			if (SPFarm.Local == null || !SPFarm.Local.WasCreated)
			{
				return null;
			}
			return SPUsageDefinition.GetLocal<SPSqlExceptionsUsageDefinition>();
		}
	}

	public SPSqlExceptionsUsageDefinition()
	{
	}

	public SPSqlExceptionsUsageDefinition(SPFarm farm)
		: base(farm)
	{
		MaxTotalSizeInBytes = 10000000000000L;
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPSqlExceptionsUsageEntry(value);
	}
}
