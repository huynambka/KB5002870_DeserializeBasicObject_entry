using System;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration;

internal class SPLock
{
	internal const int HeartBeatRate = 15;

	private static object s_SessionMaintenanceLock = new object();

	private static SPVolatileCache<Guid, SPSiteUpgradeSessionRecord> s_SiteSessionLocks = new SPVolatileCache<Guid, SPSiteUpgradeSessionRecord>("Site Upgrade Session Locks");

	private static Thread s_SessionMaintenanceThread = null;

	private static ManualResetEvent s_EventStopThread = new ManualResetEvent(initialState: false);

	private static ManualResetEvent s_EventThreadStopped = new ManualResetEvent(initialState: false);

	internal static bool Acquire(SqlSession sqlsession, SPLockType type, string objectname, ref Guid lockid, ref string server, ref string commandline, bool force)
	{
		try
		{
			ULS.SendTraceTag(895579444u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Acquiring a server lock. Type = {0}, Server = {1}, name = {2}", type.ToString(), server, objectname);
			if (sqlsession != null)
			{
				using (SqlCommand command = new SqlCommand("                \r\n            IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[Locks]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                CREATE TABLE [dbo].[Locks] (\r\n                    [LockId] uniqueidentifier NOT NULL,\r\n                    [Type] int NOT NULL,\r\n                    [Server] nvarchar(1024) NOT NULL,\r\n                    [Object] nvarchar(1024) NOT NULL,\r\n                    [ProcessId] int NOT NULL,\r\n                    [ThreadId] int NOT NULL,\r\n                    [Created] datetime NOT NULL,\r\n                    [Updated] datetime NOT NULL,\r\n                    [Flags] int,\r\n                    [CommandLine] nvarchar(1024),\r\n                    [Resource] varbinary(max) NULL,\r\n\r\n                    CONSTRAINT Locks_PK PRIMARY KEY CLUSTERED (LockId, Type)\r\n                )\r\n            END\r\n            "))
				{
					sqlsession.ExecuteNonQuery(command);
				}
				using SqlCommand sqlCommand = new SqlCommand("            \r\n            DECLARE @ServerLock nvarchar(1024)                \r\n            DECLARE @ProcessIdLock int\r\n            DECLARE @ThreadIdLock int\r\n            DECLARE @LockId uniqueidentifier\r\n            DECLARE @bLockIsOpen bit\r\n            DECLARE @bLockAlreadyAcquired bit\r\n            DECLARE @Status int\r\n            DECLARE @CommandLineLock nvarchar(1024)\r\n\r\n            BEGIN TRANSACTION\r\n            \r\n                /* Remove all existing locks if force is true */\r\n                IF (@bForce = 1)\r\n                BEGIN\r\n                    DELETE FROM\r\n                        Locks\r\n                    WHERE\r\n                        Type = @LockType\r\n\r\n                    IF (@@ERROR <> 0)\r\n                    BEGIN\r\n                        IF(@@TRANCOUNT > 0) ROLLBACK TRANSACTION\r\n                        RETURN\r\n                    END\r\n                END\r\n                       \r\n\r\n                IF (@Object = '')\r\n                BEGIN\r\n                    /* If acquiring a global lock, there should not be any existing object locks */\r\n                    SELECT\r\n                        @LockId = LockId, \r\n                        @ServerLock = Server,\r\n                        @CommandLineLock = CommandLine,\r\n                        @ProcessIdLock = ProcessId,\r\n                        @ThreadIdLock = ThreadId\r\n                    FROM\r\n                        Locks WITH (TABLOCKX)\r\n                    WHERE\r\n                        Type = @LockType AND\r\n                        @Object <> ''                        \r\n                END\r\n                ELSE\r\n                BEGIN\r\n                    /* If acquiring a object lock, there should not be any existing global locks */\r\n                    SELECT\r\n                        @LockId = LockId, \r\n                        @ServerLock = Server,\r\n                        @CommandLineLock = CommandLine,\r\n                        @ProcessIdLock = ProcessId,\r\n                        @ThreadIdLock = ThreadId\r\n                    FROM\r\n                        Locks WITH (TABLOCKX)\r\n                    WHERE\r\n                        Type = @LockType AND\r\n                        @Object = ''                        \r\n                END\r\n                \r\n                IF (@LockId IS NOT NULL)\r\n                BEGIN\r\n                    SET @Status = 0 /*SPLockStatus.Locked*/\r\n                END\r\n                ELSE                    \r\n                BEGIN\r\n                    SELECT \r\n                        @LockId = LockId, \r\n                        @ServerLock = Server,\r\n                        @CommandLineLock = CommandLine,\r\n                        @ProcessIdLock = ProcessId,\r\n                        @ThreadIdLock = ThreadId\r\n                    FROM \r\n                        Locks \r\n                    WHERE \r\n                        Type = @LockType AND\r\n                        Object = @Object\r\n                    \r\n                    IF (@ServerLock IS NULL)\r\n                        SET @bLockIsOpen = 1\r\n                    ELSE IF (@ServerLock = @Server AND @ProcessIdLock = @ProcessId AND @ThreadIdLock = @ThreadId)\r\n                        SET @bLockAlreadyAcquired = 1\r\n                    IF (@bLockIsOpen = 1)\r\n                    BEGIN\r\n                        /* we don't have a lock right now. we will create a new row for that */\r\n                        SET @LockId = NEWID()                        \r\n                        INSERT INTO \r\n                            Locks (\r\n                                LockId,\r\n                                Type, \r\n                                Server,\r\n                                ProcessId,\r\n                                ThreadId,\r\n                                Object,\r\n                                Created,\r\n                                Updated,\r\n                                Flags,\r\n                                CommandLine,\r\n                                Resource\r\n                                )\r\n                        VALUES (\r\n                            @LockId,\r\n                            @LockType,\r\n                            @Server,\r\n                            @ProcessId,\r\n                            @ThreadId,\r\n                            @Object,\r\n                            GETUTCDATE(),\r\n                            GETUTCDATE(),\r\n                            @Flags,\r\n                            @CommandLine,\r\n                            NULL)\r\n\r\n                        IF (@@ERROR <> 0)\r\n                        BEGIN\r\n                            IF(@@TRANCOUNT > 0) ROLLBACK TRANSACTION\r\n                            RETURN\r\n                        END\r\n\r\n                        SET @Status = 1 /* SPLockStatus.Open */ \r\n                        SET @ServerLock = @Server\r\n                        SET @CommandLineLock = @CommandLine\r\n                    END\r\n                    ELSE IF (@bLockAlreadyAcquired = 1)\r\n                    BEGIN\r\n                        SET @Status = 2 /* SPLockStatus.Aquired */\r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        SET @Status = 0 /* SPLockStatus.Locked */\r\n                    END\r\n                END\r\n\r\n            COMMIT TRANSACTION\r\n\r\n            SELECT @Status, @LockId, @ServerLock, @CommandLineLock\r\n            ");
				sqlCommand.Parameters.AddWithValue("@LockType", type);
				sqlCommand.Parameters.AddWithValue("@Server", server);
				sqlCommand.Parameters.AddWithValue("@bForce", force ? 1 : 0);
				sqlCommand.Parameters.AddWithValue("@ProcessId", SPKernel32.GetCurrentProcessId());
				sqlCommand.Parameters.AddWithValue("@ThreadId", SPKernel32.GetCurrentThreadId());
				sqlCommand.Parameters.AddWithValue("@Object", objectname);
				sqlCommand.Parameters.AddWithValue("@Flags", 0);
				string text = Environment.CommandLine;
				if (text.Length > 1024)
				{
					text = text.Substring(0, 1024);
				}
				sqlCommand.Parameters.AddWithValue("@CommandLine", text);
				using SqlDataReader sqlDataReader = sqlsession.ExecuteReader(sqlCommand);
				sqlDataReader.Read();
				int @int = sqlDataReader.GetInt32(0);
				lockid = sqlDataReader.GetGuid(1);
				server = sqlDataReader.GetString(2);
				commandline = sqlDataReader.GetString(3);
				if (@int == 2 || @int == 1)
				{
					ULS.SendTraceTag(895579445u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully acquired a server lock. status = {0}, type = {1}, server = {2}, name = {3}.", @int.ToString(CultureInfo.InvariantCulture), type.ToString(), server, objectname);
					return true;
				}
				ULS.SendTraceTag(895579446u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Failed to acquire a server lock. status = {0}, type = {1}, name = {2}, server returned = {3}, command line returned = {4}", @int.ToString(CultureInfo.InvariantCulture), type.ToString(), objectname, server, commandline);
			}
			else
			{
				ULS.SendTraceTag(895579447u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", "Failed to acquire a server lock. Invalid SqlSession.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(895579448u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Exception occured during acquiring a server lock. {0}", ex);
			throw;
		}
		return false;
	}

	internal static void Release(SqlSession sqlsession, SPLockType type, Guid lockid)
	{
		try
		{
			ULS.SendTraceTag(895579489u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Releasing a server lock");
			if (sqlsession != null)
			{
				using (SqlCommand sqlCommand = new SqlCommand("\r\n            DELETE FROM\r\n                Locks\r\n            WHERE\r\n                LockId = @LockId\r\n            "))
				{
					sqlCommand.Parameters.AddWithValue("@LockId", lockid);
					sqlsession.ExecuteNonQuery(sqlCommand);
					ULS.SendTraceTag(895579490u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully released a server lock id = [{0}]", lockid.ToString());
					return;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(895579491u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Exception occured releasing a server lock by Id {0}. {1}", lockid, ex);
			throw;
		}
	}

	internal static void Release(SqlSession sqlsession, SPLockType type)
	{
		try
		{
			ULS.SendTraceTag(895579492u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Releasing server locks by type");
			if (sqlsession != null)
			{
				using (SqlCommand sqlCommand = new SqlCommand("\r\n            DELETE FROM\r\n                Locks\r\n            WHERE\r\n                Type = @LockType\r\n            "))
				{
					sqlCommand.Parameters.AddWithValue("@LockType", type);
					sqlsession.ExecuteNonQuery(sqlCommand);
					ULS.SendTraceTag(895579493u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully released all server locks with type [{0}]", type.ToString());
					return;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(895579494u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Exception occured releasing a server lock by type {0}, {1}.", type.ToString(), ex);
			throw;
		}
	}

	internal static void Release(SqlSession sqlsession, SPLockType type, string server, string name)
	{
		try
		{
			ULS.SendTraceTag(895579495u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Releasing a server lock by name");
			if (sqlsession != null)
			{
				using (SqlCommand sqlCommand = new SqlCommand("            \r\n            DELETE FROM\r\n                Locks\r\n            WHERE\r\n                Type = @LockType AND\r\n                Server = @Server AND\r\n                Object = @Object                        \r\n            "))
				{
					sqlCommand.Parameters.AddWithValue("@LockType", type);
					sqlCommand.Parameters.AddWithValue("@Server", server);
					sqlCommand.Parameters.AddWithValue("@Object", name);
					sqlsession.ExecuteNonQuery(sqlCommand);
					ULS.SendTraceTag(895579496u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully released a server lock. type = [{0}], server=[{1}], object=[{2}]", type.ToString(), server, name);
					return;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(895579497u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Exception occured releasing a server lock by name. {0}", ex);
			throw;
		}
	}

	internal static Guid AcquireObjectLock(SPPersistedObject obj, bool bForce, int cRetry)
	{
		Guid lockid = Guid.Empty;
		string machineName = Environment.MachineName;
		string commandline = string.Empty;
		int num = cRetry;
		SqlSession sqlSession = SPConfigurationDatabase.Local.SqlSession;
		ULS.SendTraceTag(963013429u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Acquiring a server lock for object [{0}] with {1} retries. Force = {2}.", obj.Id.ToString(), cRetry, bForce);
		while (--num >= 0)
		{
			CleanupStaleSession();
			machineName = Environment.MachineName;
			if (Acquire(sqlSession, SPLockType.Object, obj.Id.ToString(), ref lockid, ref machineName, ref commandline, bForce))
			{
				EnsureSessionMaintenanceThread();
				return lockid;
			}
			ULS.SendTraceTag(963013430u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Failed to acquire the server lock to this object [{0}]. Sleep one second before retrying. Try No. {1}", obj.Id.ToString(), cRetry - num);
			Thread.Sleep(1000);
		}
		string strMessage = string.Format(CultureInfo.InvariantCulture, "Failed to acquire the lock to object [{0}] after {1} retries.", new object[2] { obj, cRetry });
		throw new SPException(strMessage);
	}

	internal static void ReleaseObjectLock(Guid lockId)
	{
		if (lockId != Guid.Empty)
		{
			SqlSession sqlSession = SPConfigurationDatabase.Local.SqlSession;
			Release(sqlSession, SPLockType.Object, lockId);
		}
	}

	internal static void ChangeLockProcessId(SqlSession sqlsession, Guid lockId, int processId, int threadId)
	{
		try
		{
			if (sqlsession != null)
			{
				ULS.SendTraceTag(1633772600u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Changing server locks pid/tid.");
				using SqlCommand sqlCommand = new SqlCommand("\r\n            UPDATE\r\n                Locks\r\n            SET\r\n                Updated = GETUTCDATE(),\r\n                ProcessId = @ProcessId,\r\n                ThreadId = @ThreadId\r\n            WHERE\r\n                LockId = @LockId\r\n            ");
				sqlCommand.Parameters.AddWithValue("@LockId", lockId);
				sqlCommand.Parameters.AddWithValue("@ProcessId", processId);
				sqlCommand.Parameters.AddWithValue("@ThreadId", threadId);
				sqlsession.ExecuteNonQuery(sqlCommand);
				ULS.SendTraceTag(1633772601u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully changed server lock pid. id = [{0}], pid=[{1}]", lockId, processId);
				return;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1633772848u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Exception occured changing server lock pid. {0}", ex);
			throw;
		}
	}

	internal static void UpdateLock(SqlSession sqlsession, int processId)
	{
		try
		{
			if (sqlsession == null)
			{
				return;
			}
			ULS.SendTraceTag(1633772849u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Updating server locks.");
			using SqlCommand sqlCommand = new SqlCommand("\r\n            IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[Locks]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                UPDATE\r\n                    Locks\r\n                SET\r\n                    Updated = GETUTCDATE()\r\n                WHERE\r\n                    Server = @Server AND\r\n                    ProcessId = @ProcessId\r\n\r\n                SELECT @@ROWCOUNT\r\n            END\r\n            ");
			sqlCommand.Parameters.AddWithValue("@Server", Environment.MachineName);
			sqlCommand.Parameters.AddWithValue("@ProcessId", processId);
			using SqlDataReader sqlDataReader = sqlsession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				if (!sqlDataReader.IsDBNull(0))
				{
					int @int = sqlDataReader.GetInt32(0);
					ULS.SendTraceTag(1633772850u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully updated [{0}] server locks. pid=[{1}]", @int, processId);
				}
			}
			else
			{
				ULS.SendTraceTag(1651388535u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Error occured updating server locks");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1633772851u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Exception occured updating server locks. {0}", ex);
			throw;
		}
	}

	internal static void ReleaseStaleLock(SqlSession sqlsession, int timeoutInSeconds)
	{
		try
		{
			if (sqlsession == null)
			{
				return;
			}
			ULS.SendTraceTag(1633772852u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Releasing stale server locks.");
			DateTime now = DateTime.Now;
			TimeSpan value = new TimeSpan(0, 0, 0, timeoutInSeconds, 0);
			DateTime dateTime = now.Subtract(value).ToUniversalTime();
			using SqlCommand sqlCommand = new SqlCommand("            \r\n            IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[Locks]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                DELETE FROM\r\n                    Locks\r\n                WHERE\r\n                    Updated < @StaleTime\r\n                    \r\n                SELECT @@ROWCOUNT\r\n            END\r\n            ");
			sqlCommand.Parameters.AddWithValue("@StaleTime", dateTime);
			using SqlDataReader sqlDataReader = sqlsession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				if (!sqlDataReader.IsDBNull(0))
				{
					int @int = sqlDataReader.GetInt32(0);
					ULS.SendTraceTag(1633772853u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully released [{0}] stale server locks. timeout seconds=[{1}]", @int, timeoutInSeconds);
				}
			}
			else
			{
				ULS.SendTraceTag(1651388536u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Error occured releasing stale locks");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1633772854u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Exception occured releasing stale server locks. {0}", ex);
			throw;
		}
	}

	internal static bool IsStale(SqlSession sqlsession, Guid lockId, int timeoutInSeconds)
	{
		try
		{
			if (sqlsession != null)
			{
				ULS.SendTraceTag(1633772855u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Querying stale server locks.");
				DateTime now = DateTime.Now;
				TimeSpan value = new TimeSpan(0, 0, 0, timeoutInSeconds, 0);
				DateTime dateTime = now.Subtract(value).ToUniversalTime();
				using SqlCommand sqlCommand = new SqlCommand("            \r\n            SELECT \r\n                Updated\r\n            FROM\r\n                Locks\r\n            WHERE\r\n                LockId = @LockId\r\n            ");
				sqlCommand.Parameters.AddWithValue("@LockId", lockId);
				sqlCommand.Parameters.AddWithValue("@StaleTime", dateTime);
				using SqlDataReader sqlDataReader = sqlsession.ExecuteReader(sqlCommand);
				if (!sqlDataReader.Read())
				{
					return true;
				}
				if (!sqlDataReader.IsDBNull(0))
				{
					DateTime dateTime2 = sqlDataReader.GetDateTime(0);
					ULS.SendTraceTag(1633772856u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully queried stale server locks. id = [{0}], lastupdated=[{1}], currenttime=[{2}], timeout seconds=[{3}], isStale=[{4}]", lockId, dateTime2, now, timeoutInSeconds, dateTime2 < dateTime);
					return dateTime2 < dateTime;
				}
			}
			throw new ArgumentException();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1633772857u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Exception occured querying stale server locks. {0}", ex);
			throw;
		}
	}

	internal static void CleanupStaleSession()
	{
		SPFarm local = SPFarm.Local;
		SqlSession sqlsession = ((!(local != null)) ? SPManager.GetUpgradeLockSqlSession() : local.ConfigurationDatabase.SqlSession);
		if (local != null)
		{
			SPUpgradeSessionCollection sPUpgradeSessionCollection = new SPUpgradeSessionCollection(local);
			foreach (SPUpgradeSession item in sPUpgradeSessionCollection)
			{
				if (item.Status != SPObjectStatus.Online)
				{
					continue;
				}
				if (!item.NoAcquiredLock)
				{
					if (!IsStale(sqlsession, item.Id, 300))
					{
						continue;
					}
					ULS.SendTraceTag(1681339751u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Stopping a stale upgrade session with real lock, Id = [{0}]", item.Id);
					Release(sqlsession, SPLockType.Upgrade, item.Id);
					try
					{
						item.Status = SPObjectStatus.Offline;
						item.AutoStopped = true;
						item.Log.ErrorTag(2467085u, item, SPResource.GetString("UpgradeAutoStopped"));
						if (item.RootObjectId != Guid.Empty)
						{
							local.ConfigurationDatabase.InvalidateCache(item.RootObjectId);
							SPContentDatabase sPContentDatabase = local.GetObject(item.RootObjectId) as SPContentDatabase;
							if (sPContentDatabase != null && sPContentDatabase.Status == SPObjectStatus.Upgrading)
							{
								sPContentDatabase.Status = SPObjectStatus.Online;
								sPContentDatabase.Update();
							}
						}
					}
					catch (SPUpdatedConcurrencyException)
					{
					}
					continue;
				}
				Process process;
				try
				{
					process = Process.GetProcessById(item.ProcessId);
				}
				catch (ArgumentException)
				{
					process = null;
				}
				if (process == null)
				{
					ULS.SendTraceTag(1714842678u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Stopping a stale upgrade session with no real lock, Id = [{0}]", item.Id);
					try
					{
						item.Status = SPObjectStatus.Offline;
						item.AutoStopped = true;
						item.Log.ErrorTag(2467086u, item, SPResource.GetString("UpgradeAutoStopped"));
					}
					catch (SPUpdatedConcurrencyException)
					{
					}
				}
			}
		}
		ReleaseStaleLock(sqlsession, 300);
	}

	internal static void TrackSiteSession(Guid siteId, Guid sessionId)
	{
		SPSiteUpgradeSessionRecord sPSiteUpgradeSessionRecord = new SPSiteUpgradeSessionRecord();
		sPSiteUpgradeSessionRecord.SiteId = siteId;
		sPSiteUpgradeSessionRecord.SessionId = sessionId;
		TrackSiteSession(sPSiteUpgradeSessionRecord);
	}

	internal static void TrackSiteSession(SPSiteUpgradeSessionRecord record)
	{
		EnsureSessionMaintenanceThread();
		if (s_SiteSessionLocks.ContainsKey(record.SiteId))
		{
			return;
		}
		lock (s_SiteSessionLocks)
		{
			if (!s_SiteSessionLocks.ContainsKey(record.SiteId))
			{
				s_SiteSessionLocks[record.SiteId] = record;
			}
		}
	}

	internal static bool ClearSiteSession(Guid siteId)
	{
		lock (s_SiteSessionLocks)
		{
			return s_SiteSessionLocks.Invalidate(siteId);
		}
	}

	internal static bool ClearSiteSessionById(Guid siteId, Guid sessionId)
	{
		SPSiteUpgradeSessionRecord retval = null;
		bool result = false;
		if (s_SiteSessionLocks.TryGetValue(siteId, out retval) && retval.SessionId == sessionId)
		{
			lock (s_SiteSessionLocks)
			{
				if (s_SiteSessionLocks.TryGetValue(siteId, out retval) && retval.SessionId == sessionId)
				{
					result = s_SiteSessionLocks.Invalidate(siteId);
				}
			}
		}
		return result;
	}

	internal static void EnsureSessionMaintenanceThread()
	{
		if (s_SessionMaintenanceThread != null)
		{
			return;
		}
		ULS.SendTraceTag(1731492408u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Creating SessionMaintenanceThread");
		lock (s_SessionMaintenanceLock)
		{
			s_EventStopThread.Reset();
			s_EventThreadStopped.Reset();
			if (s_SessionMaintenanceThread == null)
			{
				s_SessionMaintenanceThread = new Thread(SessionMaintenanceThreadProc);
				s_SessionMaintenanceThread.IsBackground = true;
				s_SessionMaintenanceThread.Start();
			}
		}
	}

	internal static void StopSessionMaintenanceThread(bool force)
	{
		int num = s_SiteSessionLocks.Keys.Length;
		if (!force && num > 0)
		{
			ULS.SendTraceTag(1148557u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Verbose, "Not stopping SessionMaintenanceThread due to {0} active site session(s).", num);
			return;
		}
		ULS.SendTraceTag(1731492409u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Stop SessionMaintenanceThread by signaling s_EventStopThread");
		if (s_SessionMaintenanceThread != null)
		{
			s_EventStopThread.Set();
			if (s_EventThreadStopped.WaitOne(300000, exitContext: true))
			{
				ULS.SendTraceTag(1731803508u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Stopped SessionMaintenanceThread");
			}
			else
			{
				ULS.SendTraceTag(1731803509u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "No stop signal from SessionMaintenanceThread. Quit main thread anyways after wait is timed out.");
			}
		}
	}

	private static void SessionMaintenanceThreadProc()
	{
		while (!s_EventStopThread.WaitOne(0, exitContext: true))
		{
			try
			{
				SPUpgradeLogFileManager instance = SPUpgradeLogFileManager.Instance;
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				for (int i = 0; i < 15; i++)
				{
					instance.Flush(force: false);
					if (stopwatch.ElapsedMilliseconds > 15000 || s_EventStopThread.WaitOne(1000, exitContext: true))
					{
						break;
					}
				}
				int currentProcessId = SPKernel32.GetCurrentProcessId();
				SPFarm local = SPFarm.Local;
				SqlSession sqlsession = ((!(local != null)) ? SPManager.GetUpgradeLockSqlSession() : local.ConfigurationDatabase.SqlSession);
				UpdateLock(sqlsession, currentProcessId);
				SPSiteUpgradeSessionRecord[] values = s_SiteSessionLocks.Values;
				SPSiteUpgradeSessionRecord[] array = values;
				foreach (SPSiteUpgradeSessionRecord record in array)
				{
					try
					{
						SPUpgradeSiteSession.RefreshSiteUpgradeLock(record);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1053066u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "Exception caught while refreshing site upgrade session lock: {0}", ex);
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1681339752u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Exception caught from upgrade session maintenance thread: {0}", ex2);
			}
		}
		ULS.SendTraceTag(1731492449u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "SessionMaintenanceThread is stopping. Signaling s_EventThreadStopped");
		lock (s_SessionMaintenanceLock)
		{
			SPUpgradeLogFileManager instance2 = SPUpgradeLogFileManager.Instance;
			instance2.Clear();
			s_EventThreadStopped.Set();
			s_SessionMaintenanceThread = null;
		}
	}
}
