using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("f30ffb65-5972-4e33-923f-5f0acf79b2c4")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPUsageProvider : SPUsageDefinition, ILoggingProvider
{
	protected delegate bool TryParse<T>(string col, out T t);

	private bool m_UpdateRetentionPolicy;

	private static BinaryFormatter formatter = new BinaryFormatter();

	public override uint DaysToKeepDetailedData
	{
		get
		{
			return base.DaysToKeepDetailedData;
		}
		set
		{
			if (value < 0 || value > 31)
			{
				throw new ArgumentOutOfRangeException("value", value, SPResource.GetString("ValueOutOfRange", "DaysToKeepDetailedData", 0, (byte)31));
			}
			if (base.DaysToKeepDetailedData != value)
			{
				m_UpdateRetentionPolicy = true;
				base.DaysToKeepDetailedData = value;
			}
		}
	}

	public abstract string TableName { get; }

	public byte RetentionPeriod
	{
		get
		{
			return (byte)DaysToKeepDetailedData;
		}
		set
		{
			DaysToKeepDetailedData = value;
		}
	}

	public virtual bool ProvisionSchema => true;

	public abstract IList<SPColumnDefinition> Columns { get; }

	protected SPUsageProvider()
	{
	}

	protected SPUsageProvider(SPFarm farm)
		: base(farm)
	{
		base.DaysToKeepDetailedData = 7u;
		base.DaysToKeepUsageFiles = 5u;
	}

	protected SPUsageProvider(SPFarm farm, string instance)
		: base(farm, instance)
	{
		base.DaysToKeepDetailedData = 7u;
		base.DaysToKeepUsageFiles = 5u;
	}

	protected static T TryGetValueOrDefault<T>(string col, TryParse<T> parser) where T : new()
	{
		T t = new T();
		parser(col, out t);
		return t;
	}

	protected DateTime TryGetDateTime(string col)
	{
		DateTime result = default(DateTime);
		if (!DateTime.TryParseExact(col, "yyyy-MM-dd HH:mm:ss.fff", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None, out result))
		{
			ULS.SendTraceTag(2650304u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "{0}.TryGetDateTime(string) failed to convert ({1}) to DateTime type.", TypeName, col);
		}
		return result;
	}

	protected static object DeserializeBase64String(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return null;
		}
		byte[] buffer = Convert.FromBase64String(str);
		using MemoryStream serializationStream = new MemoryStream(buffer);
		return formatter.Deserialize(serializationStream);
	}

	public override void ImportEntries(IEnumerator<SPUsageEntry> usageEntries)
	{
		if (usageEntries == null)
		{
			return;
		}
		SPUsageApplicationProxy sPUsageApplicationProxy = SPUsageApplicationProxy.Default;
		if (sPUsageApplicationProxy == null)
		{
			ULS.SendTraceTag(943023714u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Failed to find a valid usage application proxy in the current context.");
			throw new InvalidOperationException(SPResource.GetString("SPUsageApplicationProxyNotFoundExceptionMessage"));
		}
		int usageInsertionTimeOut = sPUsageApplicationProxy.UsageApplication.UsageInsertionTimeOut;
		usageInsertionTimeOut = ((usageInsertionTimeOut <= 0 || usageInsertionTimeOut >= 2147483) ? 810 : (usageInsertionTimeOut - usageInsertionTimeOut / 10));
		using (new SPMonitoredScope("Entries Import Scope", (uint)(usageInsertionTimeOut * 1000)))
		{
			sPUsageApplicationProxy.UsageDataProcessor.BulkWriteEntries(this, usageEntries);
		}
	}

	public override void Update()
	{
		if (m_UpdateRetentionPolicy && base.WasCreated)
		{
			UpdateProviderRetentionPolicy();
			m_UpdateRetentionPolicy = false;
		}
		base.Update();
	}

	internal void CreateIndex(string indexName, IList<SPColumnDefinition> columns)
	{
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = "dbo.prc_EnsureIndexHelper";
		sqlCommand.Parameters.Add(new SqlParameter("@TypeName", SqlDbType.NVarChar, 100)).Value = TableName;
		sqlCommand.Parameters.Add(new SqlParameter("@IndexName", SqlDbType.NVarChar)).Value = indexName;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPColumnDefinition column in columns)
		{
			stringBuilder.Append(column.Name);
			if (column.IndexInASC)
			{
				stringBuilder.Append(" ASC,");
			}
			else
			{
				stringBuilder.Append(" DESC,");
			}
		}
		sqlCommand.Parameters.Add(new SqlParameter("@Columns", SqlDbType.NVarChar, 3000)).Value = stringBuilder.ToString();
		ULS.SendTraceTag(2373276u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Create Index for Usage Report with name ({0}) columns ({1}).", indexName, stringBuilder.ToString());
		try
		{
			SqlSession sqlSession = base.UsageApplication.UsageDatabase.SqlSession;
			sqlSession.ExecuteNonQuery(sqlCommand);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(2373277u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Create Index failed with {0}.", ex.Message);
		}
	}

	private void UpdateProviderRetentionPolicy()
	{
		SPUsageApplicationProxy sPUsageApplicationProxy = SPUsageApplicationProxy.Default;
		if (sPUsageApplicationProxy == null)
		{
			ULS.SendTraceTag(1630876208u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Failed to find a valid usage application proxy in the current context.");
			throw new InvalidOperationException(SPResource.GetString("SPUsageApplicationProxyNotFoundExceptionMessage"));
		}
		sPUsageApplicationProxy.UsageDataProcessor.UpdateRetentionPolicy(this);
	}

	public virtual void OnProvisioning()
	{
	}

	public virtual void OnUnprovisioning()
	{
	}

	public virtual int ExecuteNonQuery(SqlCommand command)
	{
		throw new NotImplementedException();
	}

	public virtual SqlDataReader ExecuteReader(SqlCommand command)
	{
		throw new NotImplementedException();
	}

	public virtual void CreateTable(string tableName, IList<SPColumnDefinition> columnDefs)
	{
		throw new NotImplementedException();
	}

	public virtual void WriteDataRowToServer(string tableName, IList<SPColumnDefinition> columns, DateTime logTime, string machineName, params object[] row)
	{
		throw new NotImplementedException();
	}

	public object[] ParseLogFileCommonEntry(string[] cols)
	{
		object[] array = new object[SPUsageEntry.CommonColumnCount];
		int num = 0;
		array[num] = TryGetValueOrDefault<Guid>(cols[num++], Guid.TryParse);
		array[num] = string.Copy(cols[num++]);
		array[num] = TryGetValueOrDefault<Guid>(cols[num++], Guid.TryParse);
		array[num] = TryGetDateTime(cols[num++]);
		array[num] = TryGetValueOrDefault<Guid>(cols[num++], Guid.TryParse);
		return array;
	}

	public virtual object[] ParseLogFileEntry(string line)
	{
		string[] array = null;
		try
		{
			if (Columns == null || Columns.Count == 0)
			{
				return null;
			}
			array = line.Split('\t');
			if (array.Length != Columns.Count + SPUsageEntry.CommonColumnCount)
			{
				ULS.SendTraceTag(857998u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Bad log file entry: ", line);
				return null;
			}
		}
		catch (NotImplementedException)
		{
			return null;
		}
		object[] array2 = new object[array.Length];
		object[] array3 = ParseLogFileCommonEntry(array);
		array3.CopyTo(array2, 0);
		int commonColumnCount = SPUsageEntry.CommonColumnCount;
		using IEnumerator<SPColumnDefinition> enumerator = Columns.GetEnumerator();
		while (enumerator.MoveNext())
		{
			switch (enumerator.Current.Type)
			{
			case SqlDbType.BigInt:
				array2[commonColumnCount] = TryGetValueOrDefault<long>(array[commonColumnCount++], long.TryParse);
				break;
			case SqlDbType.Bit:
				array2[commonColumnCount] = TryGetValueOrDefault<bool>(array[commonColumnCount++], bool.TryParse);
				break;
			case SqlDbType.DateTime:
			case SqlDbType.SmallDateTime:
			case SqlDbType.Date:
			case SqlDbType.DateTime2:
				array2[commonColumnCount] = TryGetDateTime(array[commonColumnCount++]);
				break;
			case SqlDbType.DateTimeOffset:
				array2[commonColumnCount] = TryGetValueOrDefault<DateTimeOffset>(array[commonColumnCount++], DateTimeOffset.TryParse);
				break;
			case SqlDbType.Decimal:
			case SqlDbType.Money:
			case SqlDbType.SmallMoney:
				array2[commonColumnCount] = TryGetValueOrDefault<decimal>(array[commonColumnCount++], decimal.TryParse);
				break;
			case SqlDbType.Float:
				array2[commonColumnCount] = TryGetValueOrDefault<double>(array[commonColumnCount++], double.TryParse);
				break;
			case SqlDbType.Int:
				array2[commonColumnCount] = TryGetValueOrDefault<int>(array[commonColumnCount++], int.TryParse);
				break;
			case SqlDbType.Real:
				array2[commonColumnCount] = TryGetValueOrDefault<float>(array[commonColumnCount++], float.TryParse);
				break;
			case SqlDbType.SmallInt:
				array2[commonColumnCount] = TryGetValueOrDefault<short>(array[commonColumnCount++], short.TryParse);
				break;
			case SqlDbType.Time:
				array2[commonColumnCount] = TryGetValueOrDefault<TimeSpan>(array[commonColumnCount++], TimeSpan.TryParse);
				break;
			case SqlDbType.TinyInt:
				array2[commonColumnCount] = TryGetValueOrDefault<byte>(array[commonColumnCount++], byte.TryParse);
				break;
			case SqlDbType.UniqueIdentifier:
				array2[commonColumnCount] = TryGetValueOrDefault<Guid>(array[commonColumnCount++], Guid.TryParse);
				break;
			case SqlDbType.Char:
			case SqlDbType.NChar:
			case SqlDbType.NText:
			case SqlDbType.NVarChar:
			case SqlDbType.Text:
			case SqlDbType.VarChar:
			case SqlDbType.Xml:
				array2[commonColumnCount] = string.Copy(array[commonColumnCount++]);
				break;
			case SqlDbType.Binary:
			case SqlDbType.Image:
			case SqlDbType.Timestamp:
			case SqlDbType.VarBinary:
				array2[commonColumnCount] = Convert.FromBase64String(array[commonColumnCount++]);
				break;
			case SqlDbType.Variant:
			case SqlDbType.Udt:
			case SqlDbType.Structured:
				array2[commonColumnCount] = DeserializeBase64String(array[commonColumnCount++]);
				break;
			default:
				throw new NotImplementedException();
			}
		}
		return array2;
	}

	internal static void EnsureUsageProviders()
	{
		SPUsageService local = SPUsageService.Local;
		if (!(null != local))
		{
			return;
		}
		foreach (SPServiceApplication application in local.Applications)
		{
			try
			{
				SPUsageApplication sPUsageApplication = application as SPUsageApplication;
				if (sPUsageApplication != null)
				{
					sPUsageApplication.ProvisionProviders(enableAll: false);
				}
			}
			catch
			{
				ULS.SendTraceTag(17319560u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Skipping ensuring UsageApplication");
			}
		}
	}

	public abstract SPUsageEntry ParseLogFileEntry(object[] value);
}
