using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Administration;

internal sealed class StateSqlSession : SqlSession, IDisposable
{
	public const int ID_LENGTH = 512;

	public const int SQL_VARBINARY_MAX = -1;

	private SqlConnection _sqlConnection;

	private static string ScopedHash
	{
		get
		{
			string text = SPSiteSubscriptionIdentifier.op_Implicit(SPServiceContext.Current.SiteSubscriptionId).ToString("D", CultureInfo.InvariantCulture);
			if (ULS.ShouldTrace(ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(2402381u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "StateSqlSession.ScopedHash ({0})", text);
			}
			return text;
		}
	}

	private SqlConnection Connection
	{
		get
		{
			if (_sqlConnection == null)
			{
				_sqlConnection = OpenConnection();
			}
			return _sqlConnection;
		}
	}

	private static string GetIdFromKey(StateKey key)
	{
		return key.Id.ToString("N", CultureInfo.InvariantCulture) + "_" + ScopedHash;
	}

	private static void ValidateKey(StateKey key)
	{
		if (key == null)
		{
			ULS.SendTraceTag(1651323240u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateSqlSession.ValidateKey() No key specified.");
			throw new ArgumentNullException("key");
		}
		if ((SPPersistedObject)(object)key.Database == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1651323242u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateSqlSession.ValidateKey() Null database for key {0}.", key.ToString());
			throw new StateServiceLocalizedException();
		}
	}

	internal static void SetAndReleaseItemBytesExclusive(StateKey key, byte[] buf, int timeout, int lockId, bool newItem)
	{
		int num = buf.Length;
		ValidateKey(key);
		try
		{
			using StateSqlSession stateSqlSession = new StateSqlSession(key.Database);
			SqlCommand sqlCommand = null;
			try
			{
				if (newItem)
				{
					sqlCommand = new SqlCommand("proc_AddItem", stateSqlSession.Connection);
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.Add(new SqlParameter("@id", SqlDbType.NVarChar, 512));
					sqlCommand.Parameters.Add(new SqlParameter("@item", SqlDbType.VarBinary, -1));
					sqlCommand.Parameters.Add(new SqlParameter("@timeout", SqlDbType.Int));
				}
				else
				{
					sqlCommand = new SqlCommand("proc_UpdateItem", stateSqlSession.Connection);
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.Parameters.Add(new SqlParameter("@id", SqlDbType.NVarChar, 512));
					sqlCommand.Parameters.Add(new SqlParameter("@item", SqlDbType.VarBinary, -1));
					sqlCommand.Parameters.Add(new SqlParameter("@timeout", SqlDbType.Int));
					sqlCommand.Parameters.Add(new SqlParameter("@lockCookie", SqlDbType.Int));
				}
				sqlCommand.Parameters[0].Value = GetIdFromKey(key);
				sqlCommand.Parameters[1].Size = num;
				sqlCommand.Parameters[1].Value = buf;
				sqlCommand.Parameters[2].Value = timeout;
				if (!newItem)
				{
					sqlCommand.Parameters[3].Value = lockId;
					if (ULS.ShouldTrace(ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose))
					{
						ULS.SendTraceTag(2402382u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "StateSqlSession.SetAndReleaseItemBytesExclusive: Executing {0} with ID {1} in database {2} (Size: {3}, Timeout: {4}, LockId: {5})", sqlCommand.CommandText, sqlCommand.Parameters[0].Value, ((object)key.Database).ToString(), num, timeout, lockId);
					}
				}
				else if (ULS.ShouldTrace(ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(2402383u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "StateSqlSession.SetAndReleaseItemBytesExclusive: Executing {0} with ID {1} in database {2} (Size: {3}, Timeout: {4})", sqlCommand.CommandText, sqlCommand.Parameters[0].Value, ((object)key.Database).ToString(), num, timeout);
				}
				sqlCommand.ExecuteNonQuery();
				if (ULS.ShouldTrace(ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(2402384u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "StateSqlSession.SetAndReleaseItemBytesExclusive: Completed ({0})", sqlCommand.Parameters[0].Value);
				}
			}
			finally
			{
				((IDisposable)sqlCommand)?.Dispose();
			}
		}
		catch (SqlException ex)
		{
			ULSEvent.eventStateServiceExceptionThrown_ss.Send(key.ToString(), ex.Message);
			ULS.SendTraceTag(1651323244u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateSqlSession.SetAndReleaseItemBytesExclusive(): Exception for key {0}. Details: {1}", key.ToString(), ex.Message);
			throw new StateServiceLocalizedException();
		}
	}

	private static byte[] GetItemBytesInternal(StateKey key, SqlCommand cmd, out bool locked, out TimeSpan lockAgeInSeconds, out int lockId)
	{
		byte[] array = null;
		locked = false;
		lockId = 0;
		lockAgeInSeconds = TimeSpan.Zero;
		cmd.Parameters[0].Value = GetIdFromKey(key);
		cmd.Parameters[1].Value = Convert.DBNull;
		cmd.Parameters[2].Value = Convert.DBNull;
		cmd.Parameters[3].Value = Convert.DBNull;
		cmd.Parameters[4].Value = Convert.DBNull;
		if (ULS.ShouldTrace(ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(2402385u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "StateSqlSession.GetItemBytesInternal: Executing {0} with ID {1} in database {2}", cmd.CommandText, cmd.Parameters[0].Value, ((object)key.Database).ToString());
		}
		cmd.ExecuteNonQuery();
		if (Convert.IsDBNull(cmd.Parameters[2].Value))
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(2402386u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "StateSqlSession.GetItemBytesInternal: {0} completed with no data returned (locked: {1}, lockDate: {2}, lockCookie: {3}).", cmd.CommandText, (cmd.Parameters[2].Value != null) ? cmd.Parameters[2].Value : "<null>", (cmd.Parameters[3].Value != null) ? cmd.Parameters[3].Value : "<null>", (cmd.Parameters[4].Value != null) ? cmd.Parameters[4].Value : "<null>");
			}
			return null;
		}
		locked = (bool)cmd.Parameters[2].Value;
		lockId = (int)cmd.Parameters[4].Value;
		if (locked)
		{
			lockAgeInSeconds = new TimeSpan(0, 0, (int)cmd.Parameters[3].Value);
			ULS.SendTraceTag(1651323243u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateSqlSession.GetItemBytesInternal() Locked row in database for key {0} for {1} seconds (lockCookie: {2})", key.ToString(), lockAgeInSeconds.TotalSeconds, lockId);
			return null;
		}
		array = (byte[])cmd.Parameters[1].Value;
		if (ULS.ShouldTrace(ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(2402387u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "StateSqlSession.GetItemBytesInternal: {0} completed with length {1}", cmd.CommandText, (array != null) ? array.Length.ToString(CultureInfo.InvariantCulture) : "<null object>");
		}
		return array;
	}

	internal static byte[] GetItemBytes(StateKey key, bool obtainLock, out bool locked, out TimeSpan lockAgeInSeconds, out int lockId)
	{
		ValidateKey(key);
		try
		{
			using StateSqlSession stateSqlSession = new StateSqlSession(key.Database);
			using SqlCommand sqlCommand = new SqlCommand(obtainLock ? "proc_GetItemWithLock" : "proc_GetItemWithoutLock", stateSqlSession.Connection);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@id", SqlDbType.NVarChar, 512));
			SqlParameter sqlParameter = sqlCommand.Parameters.Add(new SqlParameter("@item", SqlDbType.VarBinary, -1));
			sqlParameter.Direction = ParameterDirection.Output;
			sqlParameter = sqlCommand.Parameters.Add(new SqlParameter("@locked", SqlDbType.Bit));
			sqlParameter.Direction = ParameterDirection.Output;
			sqlParameter = sqlCommand.Parameters.Add(new SqlParameter("@lockAgeInSeconds", SqlDbType.Int));
			sqlParameter.Direction = ParameterDirection.Output;
			sqlParameter = sqlCommand.Parameters.Add(new SqlParameter("@lockCookie", SqlDbType.Int));
			sqlParameter.Direction = ParameterDirection.Output;
			return GetItemBytesInternal(key, sqlCommand, out locked, out lockAgeInSeconds, out lockId);
		}
		catch (SqlException ex)
		{
			ULSEvent.eventStateServiceExceptionThrown_ss.Send(key.ToString(), ex.Message);
			ULS.SendTraceTag(1651980135u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateSqlSession.GetItemBytes(): Exception for key {0}. Details: {1}", key.ToString(), ex.Message);
			throw new StateServiceLocalizedException();
		}
	}

	internal static void ReleaseItemBytesExclusive(StateKey key, int lockId)
	{
		ValidateKey(key);
		try
		{
			using StateSqlSession stateSqlSession = new StateSqlSession(key.Database);
			using SqlCommand sqlCommand = new SqlCommand("proc_ReleaseItemLock", stateSqlSession.Connection);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@id", SqlDbType.NVarChar, 512));
			sqlCommand.Parameters.Add(new SqlParameter("@lockCookie", SqlDbType.Int));
			sqlCommand.Parameters[0].Value = GetIdFromKey(key);
			sqlCommand.Parameters[1].Value = lockId;
			if (ULS.ShouldTrace(ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(2402388u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "StateSqlSession.ReleaseItemBytesExclusive: Executing {0} with ID {1} in database {2} (lockId: {3})", sqlCommand.CommandText, sqlCommand.Parameters[0].Value, ((object)key.Database).ToString(), lockId);
			}
			sqlCommand.ExecuteNonQuery();
			if (ULS.ShouldTrace(ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(2402389u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "StateSqlSession.ReleaseItemBytesExclusive: Completed ({0})", sqlCommand.Parameters[0].Value);
			}
		}
		catch (SqlException ex)
		{
			ULSEvent.eventStateServiceExceptionThrown_ss.Send(key.ToString(), ex.Message);
			ULS.SendTraceTag(1651980136u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateSqlSession.ReleaseItemBytesExclusive(): Exception for key {0}. Details: {1}", key.ToString(), ex.Message);
			throw new StateServiceLocalizedException();
		}
	}

	internal static void RemoveItemBytes(StateKey key, int lockId)
	{
		ValidateKey(key);
		try
		{
			using StateSqlSession stateSqlSession = new StateSqlSession(key.Database);
			using SqlCommand sqlCommand = new SqlCommand("proc_DeleteItem", stateSqlSession.Connection);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@id", SqlDbType.NVarChar, 512));
			sqlCommand.Parameters.Add(new SqlParameter("@lockCookie", SqlDbType.Int));
			sqlCommand.Parameters[0].Value = GetIdFromKey(key);
			sqlCommand.Parameters[1].Value = lockId;
			if (ULS.ShouldTrace(ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(2402390u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "StateSqlSession.RemoveItemBytes: Executing {0} with ID {1} in database {2} (lockId: {3})", sqlCommand.CommandText, sqlCommand.Parameters[0].Value, ((object)key.Database).ToString(), lockId);
			}
			sqlCommand.ExecuteNonQuery();
			if (ULS.ShouldTrace(ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(2402391u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "StateSqlSession.RemoveItemBytes: Completed ({0})", sqlCommand.Parameters[0].Value);
			}
		}
		catch (SqlException ex)
		{
			ULSEvent.eventStateServiceExceptionThrown_ss.Send(key.ToString(), ex.Message);
			ULS.SendTraceTag(1651980137u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateSqlSession.RemoveItemBytes(): Exception for key {0}. Details: {1}", key.ToString(), ex.Message);
			throw new StateServiceLocalizedException();
		}
	}

	internal static void ResetItemTimeout(StateKey key)
	{
		ValidateKey(key);
		try
		{
			using StateSqlSession stateSqlSession = new StateSqlSession(key.Database);
			using SqlCommand sqlCommand = new SqlCommand("proc_RefreshItemExpiration", stateSqlSession.Connection);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add(new SqlParameter("@id", SqlDbType.NVarChar, 512));
			sqlCommand.Parameters[0].Value = GetIdFromKey(key);
			if (ULS.ShouldTrace(ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(2402392u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "StateSqlSession.ResetItemTimeout: Executing {0} with ID {1} in database {2}", sqlCommand.CommandText, sqlCommand.Parameters[0].Value, ((object)key.Database).ToString());
			}
			sqlCommand.ExecuteNonQuery();
			if (ULS.ShouldTrace(ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(2402393u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "StateSqlSession.ResetItemTimeout: Completed ({0})", sqlCommand.Parameters[0].Value);
			}
		}
		catch (SqlException ex)
		{
			ULSEvent.eventStateServiceExceptionThrown_ss.Send(key.ToString(), ex.Message);
			ULS.SendTraceTag(1651980138u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateSqlSession.ResetItemTimeout(): Exception for key {0}. Details: {1}", key.ToString(), ex.Message);
			throw new StateServiceLocalizedException();
		}
	}

	internal static void DeleteExpiredSessions(StateDatabase db)
	{
		try
		{
			using StateSqlSession stateSqlSession = new StateSqlSession(db);
			using SqlCommand sqlCommand = new SqlCommand("proc_DeleteExpiredItems", stateSqlSession.Connection);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			if (ULS.ShouldTrace(ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(2402394u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "StateSqlSession.DeleteExpiredSessions: Executing {0} in database {1}", sqlCommand.CommandText, ((object)db).ToString());
			}
			sqlCommand.ExecuteNonQuery();
			if (ULS.ShouldTrace(ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(2402395u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Verbose, "StateSqlSession.DeleteExpiredSessions: Completed ({0})", ((object)db).ToString());
			}
		}
		catch (SqlException ex)
		{
			ULSEvent.eventStateServiceExceptionThrown_ss.Send(string.Empty, ex.Message);
			ULS.SendTraceTag(1651980139u, ULSCat.msoulscat_stateservice, ULSTraceLevel.Medium, "StateSqlSession.DeleteExpiredSessions(): Exception for database {0}. Details: {1}", ((SPPersistedObject)db).Name, ex.Message);
			throw new StateServiceLocalizedException();
		}
	}

	private StateSqlSession(StateDatabase database)
		: base(((SPDatabase)database).DatabaseConnectionString)
	{
	}

	void IDisposable.Dispose()
	{
		if (_sqlConnection != null)
		{
			_sqlConnection.Close();
			_sqlConnection = null;
		}
	}
}
