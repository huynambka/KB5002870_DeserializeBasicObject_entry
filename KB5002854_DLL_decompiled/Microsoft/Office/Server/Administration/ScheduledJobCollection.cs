using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Administration;

internal sealed class ScheduledJobCollection : SqlCollectionBase
{
	private class SqlParameters
	{
		internal const string JobId = "@JobId";

		internal const string Assembly = "@Assembly";

		internal const string Class = "@Class";

		internal const string Recurrence = "@Recurrence";

		internal const string NextDueTime = "@NextDueTime";

		internal const string JobData = "@JobData";

		internal const string Disabled = "@Disabled";

		internal const string DisplayName = "@DisplayName";

		internal const string ReturnValue = "@RETURN_VALUE";
	}

	internal const int MaxColumnLength = 256;

	private IJobSchedulerApplication m_Parent;

	private SqlSession SqlSession => m_Parent.SqlSession;

	internal IJobSchedulerApplication Parent => m_Parent;

	public ScheduledJob this[Guid id]
	{
		get
		{
			if (Guid.Empty == id)
			{
				return null;
			}
			ScheduledJob scheduledJob = null;
			SqlCommand sqlCommand = new SqlCommand("dbo.proc_MIP_GetScheduledJobById");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.ReturnValue;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier);
			sqlParameter2.Value = id;
			using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand, CommandBehavior.SequentialAccess);
			if (sqlDataReader.Read())
			{
				if (!(CreateSqlCollectionItem(sqlDataReader) is ScheduledJob result))
				{
					throw new ArgumentOutOfRangeException("id");
				}
				return result;
			}
			throw new ArgumentOutOfRangeException("id");
		}
	}

	public ScheduledJobCollection(IJobSchedulerApplication parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		m_Parent = parent;
	}

	protected override SqlDataReader InitializeSqlCollection()
	{
		SqlCommand sqlCommand = new SqlCommand("dbo.proc_MIP_GetScheduledJobs");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		return SqlSession.ExecuteReader(sqlCommand, CommandBehavior.SequentialAccess);
	}

	protected override object CreateSqlCollectionItem(object obj)
	{
		if (!(obj is IDataRecord dataRecord))
		{
			ULS.SendTraceTag(913336946u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "[CreateSqlCollectionItem()] The input parameter is not of type IDataRecord");
			throw new ArgumentException(StringResourceManager.GetString("ScheduledJobCollection_InvalidParameter_Error"), "obj");
		}
		string text = dataRecord.GetString(0);
		string text2 = dataRecord.GetString(1);
		Assembly assembly = null;
		try
		{
			assembly = Assembly.Load(text);
		}
		catch (FileNotFoundException)
		{
		}
		if (null == assembly)
		{
			string[] array = text.Split(',');
			assembly = Assembly.LoadWithPartialName(array[0]);
		}
		if (null != assembly)
		{
			Type type = assembly.GetType(text2, throwOnError: true);
			if (null != type)
			{
				if (!type.IsSubclassOf(typeof(ScheduledJob)))
				{
					ULS.SendTraceTag(913336947u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Attempt to instantiate a class not derived from ScheduledJob.");
					throw new InvalidOperationException();
				}
				ULS.SendTraceTag(913336948u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "Instantiating scheduled job {0}", type.Name);
				object[] args = new object[2] { this, dataRecord };
				return type.InvokeMember(type.Name, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.CreateInstance, null, null, args, CultureInfo.CurrentCulture);
			}
		}
		ULS.SendTraceTag(1634756711u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "Could not instantiate a job of type '{0}' from assembly '{1}'", text2, text);
		return null;
	}

	public void Add(ScheduledJob job)
	{
		if (job == null)
		{
			throw new ArgumentNullException("job");
		}
		Type type = job.GetType();
		if (type.Assembly.FullName.Length > 256 || type.ToString().Length > 256)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString("ScheduledJobAssemblyNameTooLong"), new object[1] { 256 }), "job");
		}
		ULS.SendTraceTag(913336949u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "Adding scheduled job {0}", job.Name);
		SqlCommand sqlCommand = new SqlCommand("dbo.proc_MIP_AddScheduledJob");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier);
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@Assembly", SqlDbType.NVarChar, 256);
		SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@Class", SqlDbType.NVarChar, 256);
		SqlParameter sqlParameter4 = sqlCommand.Parameters.Add("@Recurrence", SqlDbType.NVarChar, 64);
		SqlParameter sqlParameter5 = sqlCommand.Parameters.Add("@NextDueTime", SqlDbType.DateTime);
		SqlParameter sqlParameter6 = sqlCommand.Parameters.Add("@JobData", SqlDbType.NText);
		SqlParameter sqlParameter7 = sqlCommand.Parameters.Add("@Disabled", SqlDbType.Bit);
		SqlParameter sqlParameter8 = sqlCommand.Parameters.Add("@DisplayName", SqlDbType.NVarChar, 256);
		sqlParameter.Value = job.Id;
		sqlParameter2.Value = type.Assembly.FullName;
		sqlParameter3.Value = type.ToString();
		sqlParameter4.Value = job.Recurrence;
		sqlParameter5.Value = job.NextOccurrence;
		sqlParameter6.Value = job.Data;
		sqlParameter7.Value = job.Disabled;
		sqlParameter8.Value = job.DisplayName;
		SqlParameter sqlParameter9 = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
		sqlParameter9.Direction = ParameterDirection.ReturnValue;
		SqlSession.ExecuteNonQuery(sqlCommand);
		if ((int)sqlParameter9.Value == 0)
		{
			job.Collection = this;
			ULS.SendTraceTag(913336950u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "Successfully added scheduled job {0} to collection", job.Name);
			return;
		}
		ULS.SendTraceTag(913336951u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Add() failed for scheduled job {0} with return code {1}", job.Name, sqlParameter9.Value);
		throw new InvalidOperationException();
	}

	public void Remove(Guid id)
	{
		ULS.SendTraceTag(913336952u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "Removing scheduled job with id - {0}", id.ToString());
		if (!(Guid.Empty == id))
		{
			SqlCommand sqlCommand = new SqlCommand("dbo.proc_MIP_RemoveScheduledJob");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.ReturnValue;
			sqlCommand.Parameters.AddWithValue("@JobId", id);
			SqlSession.ExecuteNonQuery(sqlCommand);
			if ((int)sqlParameter.Value != 0)
			{
				ULS.SendTraceTag(913336953u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Remove() failed for scheduled job {0} with return code {1}", id.ToString(), sqlParameter.Value);
				throw new InvalidOperationException();
			}
			ULS.SendTraceTag(913336954u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "Successfully removed scheduled job {0} from collection", id.ToString());
		}
	}

	internal void Update(ScheduledJob job)
	{
		if (job == null)
		{
			throw new ArgumentNullException("job");
		}
		ULS.SendTraceTag(913337136u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "Updating scheduled job {0}", job.Name);
		SqlCommand sqlCommand = new SqlCommand("dbo.proc_MIP_ModifyScheduledJob");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.ReturnValue;
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier);
		SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@Assembly", SqlDbType.NVarChar, 256);
		SqlParameter sqlParameter4 = sqlCommand.Parameters.Add("@Class", SqlDbType.NVarChar, 256);
		SqlParameter sqlParameter5 = sqlCommand.Parameters.Add("@Recurrence", SqlDbType.NVarChar, 64);
		SqlParameter sqlParameter6 = sqlCommand.Parameters.Add("@NextDueTime", SqlDbType.DateTime);
		SqlParameter sqlParameter7 = sqlCommand.Parameters.Add("@JobData", SqlDbType.NText);
		SqlParameter sqlParameter8 = sqlCommand.Parameters.Add("@Disabled", SqlDbType.Bit);
		SqlParameter sqlParameter9 = sqlCommand.Parameters.Add("@DisplayName", SqlDbType.NVarChar, 256);
		sqlParameter2.Value = job.Id;
		sqlParameter3.Value = job.GetType().Assembly.FullName;
		sqlParameter4.Value = job.GetType().ToString();
		sqlParameter5.Value = job.Recurrence;
		sqlParameter6.Value = job.NextOccurrence;
		sqlParameter7.Value = job.Data;
		sqlParameter8.Value = job.Disabled;
		sqlParameter9.Value = job.DisplayName;
		SqlSession.ExecuteNonQuery(sqlCommand);
		if ((int)sqlParameter.Value != 0)
		{
			ULS.SendTraceTag(913337137u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "Update() failed for scheduled job {0} with return code {1}", job.Name, sqlParameter.Value);
			throw new ArgumentException(StringResourceManager.GetString("ScheduledJobCollection_UpdateJobFailed_Error"), "job");
		}
		ULS.SendTraceTag(913337138u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "Successfully updated scheduled job {0}", job.Name);
	}

	internal ArrayList GetScheduledJobsInNextInterval(DateTime nextDueTime)
	{
		ULS.SendTraceTag(913337139u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "Entering GetScheduledJobsInNextInterval() for due time " + nextDueTime.ToLocalTime().ToString(CultureInfo.CurrentCulture));
		SqlCommand sqlCommand = new SqlCommand("dbo.proc_MIP_GetScheduledJobsInInterval");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@NextDueTime", SqlDbType.DateTime);
		sqlParameter.Value = nextDueTime;
		int num = 0;
		ArrayList arrayList = new ArrayList();
		using (SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sqlCommand, CommandBehavior.SequentialAccess))
		{
			while (sqlDataReader.Read())
			{
				try
				{
					object obj = CreateSqlCollectionItem(sqlDataReader);
					if (obj != null)
					{
						arrayList.Add(obj);
						num = checked(num + 1);
					}
				}
				catch (Exception ex)
				{
					ULSEvent.eventOSrvJobSchedulerFailed_ss.Send(null, ex.ToString());
				}
			}
		}
		foreach (ScheduledJob item in arrayList)
		{
			RefreshJob(item);
		}
		ULS.SendTraceTag(913337140u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "Exiting GetTimerJobsInNextInterval(). Found {0} jobs in interval", num);
		return arrayList;
	}

	internal void RefreshJob(ScheduledJob job)
	{
		ULS.SendTraceTag(913337141u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "Entering RefreshJob() for job {0} " + job.Name);
		if (job.Schedule == null || job.Schedule is SPOneTimeSchedule)
		{
			ULS.SendTraceTag(913337142u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "{0} is a non-recurring job and has been de-queued. No refresh necessary", job.Name);
			return;
		}
		DateTime nextOccurrenceFromNow = job.NextOccurrenceFromNow;
		ULS.SendTraceTag(913337143u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "Updating next due time for job {0} to {1}", job.Name, nextOccurrenceFromNow.ToLocalTime().ToString(CultureInfo.CurrentCulture));
		SqlCommand sqlCommand = new SqlCommand("dbo.proc_MIP_RefreshScheduledJob");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@JobId", SqlDbType.UniqueIdentifier);
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@NextDueTime", SqlDbType.DateTime);
		sqlParameter.Value = job.Id;
		sqlParameter2.Value = nextOccurrenceFromNow;
		SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
		sqlParameter3.Direction = ParameterDirection.ReturnValue;
		SqlSession.ExecuteNonQuery(sqlCommand);
		if ((int)sqlParameter3.Value != 0)
		{
			ULS.SendTraceTag(913337144u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.High, "RefreshJob() failed for scheduled job {0} with return code {1}", job.Name, sqlParameter3.Value);
			throw new ArgumentException(StringResourceManager.GetString("ScheduledJobCollection_RefreshJobFailed_Error"), "job");
		}
		ULS.SendTraceTag(913337145u, ULSCat.msoulscat_OSRV_SharedServices, ULSTraceLevel.Verbose, "Successfully refreshed scheduled job {0}", job.Name);
	}
}
