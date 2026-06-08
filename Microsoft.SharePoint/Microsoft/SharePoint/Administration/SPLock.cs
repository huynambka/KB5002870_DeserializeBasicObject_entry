using System;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007AA RID: 1962
	internal class SPLock
	{
		// Token: 0x06004C1F RID: 19487 RVA: 0x0024E5A0 File Offset: 0x0024C7A0
		internal static bool Acquire(SqlSession sqlsession, SPLockType type, string objectname, ref Guid lockid, ref string server, ref string commandline, bool force)
		{
			try
			{
				ULS.SendTraceTag(895579444U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Acquiring a server lock. Type = {0}, Server = {1}, name = {2}", new object[]
				{
					type.ToString(),
					server,
					objectname
				});
				if (sqlsession != null)
				{
					using (SqlCommand sqlCommand = new SqlCommand("                \r\n            IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[Locks]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                CREATE TABLE [dbo].[Locks] (\r\n                    [LockId] uniqueidentifier NOT NULL,\r\n                    [Type] int NOT NULL,\r\n                    [Server] nvarchar(1024) NOT NULL,\r\n                    [Object] nvarchar(1024) NOT NULL,\r\n                    [ProcessId] int NOT NULL,\r\n                    [ThreadId] int NOT NULL,\r\n                    [Created] datetime NOT NULL,\r\n                    [Updated] datetime NOT NULL,\r\n                    [Flags] int,\r\n                    [CommandLine] nvarchar(1024),\r\n                    [Resource] varbinary(max) NULL,\r\n\r\n                    CONSTRAINT Locks_PK PRIMARY KEY CLUSTERED (LockId, Type)\r\n                )\r\n            END\r\n            "))
					{
						sqlsession.ExecuteNonQuery(sqlCommand);
					}
					using (SqlCommand sqlCommand2 = new SqlCommand("            \r\n            DECLARE @ServerLock nvarchar(1024)                \r\n            DECLARE @ProcessIdLock int\r\n            DECLARE @ThreadIdLock int\r\n            DECLARE @LockId uniqueidentifier\r\n            DECLARE @bLockIsOpen bit\r\n            DECLARE @bLockAlreadyAcquired bit\r\n            DECLARE @Status int\r\n            DECLARE @CommandLineLock nvarchar(1024)\r\n\r\n            BEGIN TRANSACTION\r\n            \r\n                /* Remove all existing locks if force is true */\r\n                IF (@bForce = 1)\r\n                BEGIN\r\n                    DELETE FROM\r\n                        Locks\r\n                    WHERE\r\n                        Type = @LockType\r\n\r\n                    IF (@@ERROR <> 0)\r\n                    BEGIN\r\n                        IF(@@TRANCOUNT > 0) ROLLBACK TRANSACTION\r\n                        RETURN\r\n                    END\r\n                END\r\n                       \r\n\r\n                IF (@Object = '')\r\n                BEGIN\r\n                    /* If acquiring a global lock, there should not be any existing object locks */\r\n                    SELECT\r\n                        @LockId = LockId, \r\n                        @ServerLock = Server,\r\n                        @CommandLineLock = CommandLine,\r\n                        @ProcessIdLock = ProcessId,\r\n                        @ThreadIdLock = ThreadId\r\n                    FROM\r\n                        Locks WITH (TABLOCKX)\r\n                    WHERE\r\n                        Type = @LockType AND\r\n                        @Object <> ''                        \r\n                END\r\n                ELSE\r\n                BEGIN\r\n                    /* If acquiring a object lock, there should not be any existing global locks */\r\n                    SELECT\r\n                        @LockId = LockId, \r\n                        @ServerLock = Server,\r\n                        @CommandLineLock = CommandLine,\r\n                        @ProcessIdLock = ProcessId,\r\n                        @ThreadIdLock = ThreadId\r\n                    FROM\r\n                        Locks WITH (TABLOCKX)\r\n                    WHERE\r\n                        Type = @LockType AND\r\n                        @Object = ''                        \r\n                END\r\n                \r\n                IF (@LockId IS NOT NULL)\r\n                BEGIN\r\n                    SET @Status = 0 /*SPLockStatus.Locked*/\r\n                END\r\n                ELSE                    \r\n                BEGIN\r\n                    SELECT \r\n                        @LockId = LockId, \r\n                        @ServerLock = Server,\r\n                        @CommandLineLock = CommandLine,\r\n                        @ProcessIdLock = ProcessId,\r\n                        @ThreadIdLock = ThreadId\r\n                    FROM \r\n                        Locks \r\n                    WHERE \r\n                        Type = @LockType AND\r\n                        Object = @Object\r\n                    \r\n                    IF (@ServerLock IS NULL)\r\n                        SET @bLockIsOpen = 1\r\n                    ELSE IF (@ServerLock = @Server AND @ProcessIdLock = @ProcessId AND @ThreadIdLock = @ThreadId)\r\n                        SET @bLockAlreadyAcquired = 1\r\n                    IF (@bLockIsOpen = 1)\r\n                    BEGIN\r\n                        /* we don't have a lock right now. we will create a new row for that */\r\n                        SET @LockId = NEWID()                        \r\n                        INSERT INTO \r\n                            Locks (\r\n                                LockId,\r\n                                Type, \r\n                                Server,\r\n                                ProcessId,\r\n                                ThreadId,\r\n                                Object,\r\n                                Created,\r\n                                Updated,\r\n                                Flags,\r\n                                CommandLine,\r\n                                Resource\r\n                                )\r\n                        VALUES (\r\n                            @LockId,\r\n                            @LockType,\r\n                            @Server,\r\n                            @ProcessId,\r\n                            @ThreadId,\r\n                            @Object,\r\n                            GETUTCDATE(),\r\n                            GETUTCDATE(),\r\n                            @Flags,\r\n                            @CommandLine,\r\n                            NULL)\r\n\r\n                        IF (@@ERROR <> 0)\r\n                        BEGIN\r\n                            IF(@@TRANCOUNT > 0) ROLLBACK TRANSACTION\r\n                            RETURN\r\n                        END\r\n\r\n                        SET @Status = 1 /* SPLockStatus.Open */ \r\n                        SET @ServerLock = @Server\r\n                        SET @CommandLineLock = @CommandLine\r\n                    END\r\n                    ELSE IF (@bLockAlreadyAcquired = 1)\r\n                    BEGIN\r\n                        SET @Status = 2 /* SPLockStatus.Aquired */\r\n                    END\r\n                    ELSE\r\n                    BEGIN\r\n                        SET @Status = 0 /* SPLockStatus.Locked */\r\n                    END\r\n                END\r\n\r\n            COMMIT TRANSACTION\r\n\r\n            SELECT @Status, @LockId, @ServerLock, @CommandLineLock\r\n            "))
					{
						sqlCommand2.Parameters.AddWithValue("@LockType", type);
						sqlCommand2.Parameters.AddWithValue("@Server", server);
						sqlCommand2.Parameters.AddWithValue("@bForce", force ? 1 : 0);
						sqlCommand2.Parameters.AddWithValue("@ProcessId", SPKernel32.GetCurrentProcessId());
						sqlCommand2.Parameters.AddWithValue("@ThreadId", SPKernel32.GetCurrentThreadId());
						sqlCommand2.Parameters.AddWithValue("@Object", objectname);
						sqlCommand2.Parameters.AddWithValue("@Flags", 0);
						string text = Environment.CommandLine;
						if (text.Length > 1024)
						{
							text = text.Substring(0, 1024);
						}
						sqlCommand2.Parameters.AddWithValue("@CommandLine", text);
						using (SqlDataReader sqlDataReader = sqlsession.ExecuteReader(sqlCommand2))
						{
							sqlDataReader.Read();
							int @int = sqlDataReader.GetInt32(0);
							lockid = sqlDataReader.GetGuid(1);
							server = sqlDataReader.GetString(2);
							commandline = sqlDataReader.GetString(3);
							if (@int == 2 || @int == 1)
							{
								ULS.SendTraceTag(895579445U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully acquired a server lock. status = {0}, type = {1}, server = {2}, name = {3}.", new object[]
								{
									@int.ToString(CultureInfo.InvariantCulture),
									type.ToString(),
									server,
									objectname
								});
								return true;
							}
							ULS.SendTraceTag(895579446U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Failed to acquire a server lock. status = {0}, type = {1}, name = {2}, server returned = {3}, command line returned = {4}", new object[]
							{
								@int.ToString(CultureInfo.InvariantCulture),
								type.ToString(),
								objectname,
								server,
								commandline
							});
						}
						goto IL_026E;
					}
				}
				ULS.SendTraceTag(895579447U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { "Failed to acquire a server lock. Invalid SqlSession." });
				IL_026E:;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(895579448U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Exception occured during acquiring a server lock. {0}", new object[] { ex });
				throw;
			}
			return false;
		}

		// Token: 0x06004C20 RID: 19488 RVA: 0x0024E8B0 File Offset: 0x0024CAB0
		internal static void Release(SqlSession sqlsession, SPLockType type, Guid lockid)
		{
			try
			{
				ULS.SendTraceTag(895579489U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Releasing a server lock");
				if (sqlsession != null)
				{
					using (SqlCommand sqlCommand = new SqlCommand("\r\n            DELETE FROM\r\n                Locks\r\n            WHERE\r\n                LockId = @LockId\r\n            "))
					{
						sqlCommand.Parameters.AddWithValue("@LockId", lockid);
						sqlsession.ExecuteNonQuery(sqlCommand);
						ULS.SendTraceTag(895579490U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully released a server lock id = [{0}]", new object[] { lockid.ToString() });
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(895579491U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Exception occured releasing a server lock by Id {0}. {1}", new object[] { lockid, ex });
				throw;
			}
		}

		// Token: 0x06004C21 RID: 19489 RVA: 0x0024E988 File Offset: 0x0024CB88
		internal static void Release(SqlSession sqlsession, SPLockType type)
		{
			try
			{
				ULS.SendTraceTag(895579492U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Releasing server locks by type");
				if (sqlsession != null)
				{
					using (SqlCommand sqlCommand = new SqlCommand("\r\n            DELETE FROM\r\n                Locks\r\n            WHERE\r\n                Type = @LockType\r\n            "))
					{
						sqlCommand.Parameters.AddWithValue("@LockType", type);
						sqlsession.ExecuteNonQuery(sqlCommand);
						ULS.SendTraceTag(895579493U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully released all server locks with type [{0}]", new object[] { type.ToString() });
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(895579494U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Exception occured releasing a server lock by type {0}, {1}.", new object[]
				{
					type.ToString(),
					ex
				});
				throw;
			}
		}

		// Token: 0x06004C22 RID: 19490 RVA: 0x0024EA64 File Offset: 0x0024CC64
		internal static void Release(SqlSession sqlsession, SPLockType type, string server, string name)
		{
			try
			{
				ULS.SendTraceTag(895579495U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Releasing a server lock by name");
				if (sqlsession != null)
				{
					using (SqlCommand sqlCommand = new SqlCommand("            \r\n            DELETE FROM\r\n                Locks\r\n            WHERE\r\n                Type = @LockType AND\r\n                Server = @Server AND\r\n                Object = @Object                        \r\n            "))
					{
						sqlCommand.Parameters.AddWithValue("@LockType", type);
						sqlCommand.Parameters.AddWithValue("@Server", server);
						sqlCommand.Parameters.AddWithValue("@Object", name);
						sqlsession.ExecuteNonQuery(sqlCommand);
						ULS.SendTraceTag(895579496U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully released a server lock. type = [{0}], server=[{1}], object=[{2}]", new object[]
						{
							type.ToString(),
							server,
							name
						});
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(895579497U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Exception occured releasing a server lock by name. {0}", new object[] { ex });
				throw;
			}
		}

		// Token: 0x06004C23 RID: 19491 RVA: 0x0024EB60 File Offset: 0x0024CD60
		internal static Guid AcquireObjectLock(SPPersistedObject obj, bool bForce, int cRetry)
		{
			Guid empty = Guid.Empty;
			string text = Environment.MachineName;
			string empty2 = string.Empty;
			int num = cRetry;
			SqlSession sqlSession = SPConfigurationDatabase.Local.SqlSession;
			ULS.SendTraceTag(963013429U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Acquiring a server lock for object [{0}] with {1} retries. Force = {2}.", new object[]
			{
				obj.Id.ToString(),
				cRetry,
				bForce
			});
			while (--num >= 0)
			{
				SPLock.CleanupStaleSession();
				text = Environment.MachineName;
				if (SPLock.Acquire(sqlSession, SPLockType.Object, obj.Id.ToString(), ref empty, ref text, ref empty2, bForce))
				{
					SPLock.EnsureSessionMaintenanceThread();
					return empty;
				}
				ULS.SendTraceTag(963013430U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Failed to acquire the server lock to this object [{0}]. Sleep one second before retrying. Try No. {1}", new object[]
				{
					obj.Id.ToString(),
					cRetry - num
				});
				Thread.Sleep(1000);
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, "Failed to acquire the lock to object [{0}] after {1} retries.", new object[] { obj, cRetry });
			throw new SPException(text2);
		}

		// Token: 0x06004C24 RID: 19492 RVA: 0x0024ECA4 File Offset: 0x0024CEA4
		internal static void ReleaseObjectLock(Guid lockId)
		{
			if (lockId != Guid.Empty)
			{
				SqlSession sqlSession = SPConfigurationDatabase.Local.SqlSession;
				SPLock.Release(sqlSession, SPLockType.Object, lockId);
			}
		}

		// Token: 0x06004C25 RID: 19493 RVA: 0x0024ECD4 File Offset: 0x0024CED4
		internal static void ChangeLockProcessId(SqlSession sqlsession, Guid lockId, int processId, int threadId)
		{
			try
			{
				if (sqlsession != null)
				{
					ULS.SendTraceTag(1633772600U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Changing server locks pid/tid.");
					using (SqlCommand sqlCommand = new SqlCommand("\r\n            UPDATE\r\n                Locks\r\n            SET\r\n                Updated = GETUTCDATE(),\r\n                ProcessId = @ProcessId,\r\n                ThreadId = @ThreadId\r\n            WHERE\r\n                LockId = @LockId\r\n            "))
					{
						sqlCommand.Parameters.AddWithValue("@LockId", lockId);
						sqlCommand.Parameters.AddWithValue("@ProcessId", processId);
						sqlCommand.Parameters.AddWithValue("@ThreadId", threadId);
						sqlsession.ExecuteNonQuery(sqlCommand);
						ULS.SendTraceTag(1633772601U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully changed server lock pid. id = [{0}], pid=[{1}]", new object[] { lockId, processId });
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1633772848U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Exception occured changing server lock pid. {0}", new object[] { ex });
				throw;
			}
		}

		// Token: 0x06004C26 RID: 19494 RVA: 0x0024EDD4 File Offset: 0x0024CFD4
		internal static void UpdateLock(SqlSession sqlsession, int processId)
		{
			try
			{
				if (sqlsession != null)
				{
					ULS.SendTraceTag(1633772849U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Updating server locks.");
					using (SqlCommand sqlCommand = new SqlCommand("\r\n            IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[Locks]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                UPDATE\r\n                    Locks\r\n                SET\r\n                    Updated = GETUTCDATE()\r\n                WHERE\r\n                    Server = @Server AND\r\n                    ProcessId = @ProcessId\r\n\r\n                SELECT @@ROWCOUNT\r\n            END\r\n            "))
					{
						sqlCommand.Parameters.AddWithValue("@Server", Environment.MachineName);
						sqlCommand.Parameters.AddWithValue("@ProcessId", processId);
						using (SqlDataReader sqlDataReader = sqlsession.ExecuteReader(sqlCommand))
						{
							if (sqlDataReader.Read())
							{
								if (!sqlDataReader.IsDBNull(0))
								{
									int @int = sqlDataReader.GetInt32(0);
									ULS.SendTraceTag(1633772850U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully updated [{0}] server locks. pid=[{1}]", new object[] { @int, processId });
								}
							}
							else
							{
								ULS.SendTraceTag(1651388535U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Error occured updating server locks");
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1633772851U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Exception occured updating server locks. {0}", new object[] { ex });
				throw;
			}
		}

		// Token: 0x06004C27 RID: 19495 RVA: 0x0024EF0C File Offset: 0x0024D10C
		internal static void ReleaseStaleLock(SqlSession sqlsession, int timeoutInSeconds)
		{
			try
			{
				if (sqlsession != null)
				{
					ULS.SendTraceTag(1633772852U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Releasing stale server locks.");
					DateTime now = DateTime.Now;
					TimeSpan timeSpan = new TimeSpan(0, 0, 0, timeoutInSeconds, 0);
					DateTime dateTime = now.Subtract(timeSpan).ToUniversalTime();
					using (SqlCommand sqlCommand = new SqlCommand("            \r\n            IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[Locks]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)\r\n            BEGIN\r\n                DELETE FROM\r\n                    Locks\r\n                WHERE\r\n                    Updated < @StaleTime\r\n                    \r\n                SELECT @@ROWCOUNT\r\n            END\r\n            "))
					{
						sqlCommand.Parameters.AddWithValue("@StaleTime", dateTime);
						using (SqlDataReader sqlDataReader = sqlsession.ExecuteReader(sqlCommand))
						{
							if (sqlDataReader.Read())
							{
								if (!sqlDataReader.IsDBNull(0))
								{
									int @int = sqlDataReader.GetInt32(0);
									ULS.SendTraceTag(1633772853U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully released [{0}] stale server locks. timeout seconds=[{1}]", new object[] { @int, timeoutInSeconds });
								}
							}
							else
							{
								ULS.SendTraceTag(1651388536U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Error occured releasing stale locks");
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1633772854U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Exception occured releasing stale server locks. {0}", new object[] { ex });
				throw;
			}
		}

		// Token: 0x06004C28 RID: 19496 RVA: 0x0024F05C File Offset: 0x0024D25C
		internal static bool IsStale(SqlSession sqlsession, Guid lockId, int timeoutInSeconds)
		{
			try
			{
				if (sqlsession != null)
				{
					ULS.SendTraceTag(1633772855U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Querying stale server locks.");
					DateTime now = DateTime.Now;
					TimeSpan timeSpan = new TimeSpan(0, 0, 0, timeoutInSeconds, 0);
					DateTime dateTime = now.Subtract(timeSpan).ToUniversalTime();
					using (SqlCommand sqlCommand = new SqlCommand("            \r\n            SELECT \r\n                Updated\r\n            FROM\r\n                Locks\r\n            WHERE\r\n                LockId = @LockId\r\n            "))
					{
						sqlCommand.Parameters.AddWithValue("@LockId", lockId);
						sqlCommand.Parameters.AddWithValue("@StaleTime", dateTime);
						using (SqlDataReader sqlDataReader = sqlsession.ExecuteReader(sqlCommand))
						{
							if (!sqlDataReader.Read())
							{
								return true;
							}
							if (!sqlDataReader.IsDBNull(0))
							{
								DateTime dateTime2 = sqlDataReader.GetDateTime(0);
								ULS.SendTraceTag(1633772856U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully queried stale server locks. id = [{0}], lastupdated=[{1}], currenttime=[{2}], timeout seconds=[{3}], isStale=[{4}]", new object[]
								{
									lockId,
									dateTime2,
									now,
									timeoutInSeconds,
									dateTime2 < dateTime
								});
								return dateTime2 < dateTime;
							}
						}
					}
				}
				throw new ArgumentException();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1633772857U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Exception occured querying stale server locks. {0}", new object[] { ex });
				throw;
			}
			bool flag;
			return flag;
		}

		// Token: 0x06004C29 RID: 19497 RVA: 0x0024F20C File Offset: 0x0024D40C
		internal static void CleanupStaleSession()
		{
			SPFarm local = SPFarm.Local;
			SqlSession sqlSession;
			if (local != null)
			{
				sqlSession = local.ConfigurationDatabase.SqlSession;
			}
			else
			{
				sqlSession = SPManager.GetUpgradeLockSqlSession();
			}
			if (local != null)
			{
				SPUpgradeSessionCollection spupgradeSessionCollection = new SPUpgradeSessionCollection(local);
				foreach (SPUpgradeSession spupgradeSession in spupgradeSessionCollection)
				{
					if (spupgradeSession.Status == SPObjectStatus.Online)
					{
						if (!spupgradeSession.NoAcquiredLock)
						{
							if (!SPLock.IsStale(sqlSession, spupgradeSession.Id, 300))
							{
								continue;
							}
							ULS.SendTraceTag(1681339751U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Stopping a stale upgrade session with real lock, Id = [{0}]", new object[] { spupgradeSession.Id });
							SPLock.Release(sqlSession, SPLockType.Upgrade, spupgradeSession.Id);
							try
							{
								spupgradeSession.Status = SPObjectStatus.Offline;
								spupgradeSession.AutoStopped = true;
								spupgradeSession.Log.ErrorTag(2467085U, spupgradeSession, SPResource.GetString("UpgradeAutoStopped", new object[0]));
								if (spupgradeSession.RootObjectId != Guid.Empty)
								{
									local.ConfigurationDatabase.InvalidateCache(spupgradeSession.RootObjectId);
									SPContentDatabase spcontentDatabase = local.GetObject(spupgradeSession.RootObjectId) as SPContentDatabase;
									if (spcontentDatabase != null && spcontentDatabase.Status == SPObjectStatus.Upgrading)
									{
										spcontentDatabase.Status = SPObjectStatus.Online;
										spcontentDatabase.Update();
									}
								}
								continue;
							}
							catch (SPUpdatedConcurrencyException)
							{
								continue;
							}
						}
						Process process;
						try
						{
							process = Process.GetProcessById(spupgradeSession.ProcessId);
						}
						catch (ArgumentException)
						{
							process = null;
						}
						if (process == null)
						{
							ULS.SendTraceTag(1714842678U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Stopping a stale upgrade session with no real lock, Id = [{0}]", new object[] { spupgradeSession.Id });
							try
							{
								spupgradeSession.Status = SPObjectStatus.Offline;
								spupgradeSession.AutoStopped = true;
								spupgradeSession.Log.ErrorTag(2467086U, spupgradeSession, SPResource.GetString("UpgradeAutoStopped", new object[0]));
							}
							catch (SPUpdatedConcurrencyException)
							{
							}
						}
					}
				}
			}
			SPLock.ReleaseStaleLock(sqlSession, 300);
		}

		// Token: 0x06004C2A RID: 19498 RVA: 0x0024F460 File Offset: 0x0024D660
		internal static void TrackSiteSession(Guid siteId, Guid sessionId)
		{
			SPLock.TrackSiteSession(new SPSiteUpgradeSessionRecord
			{
				SiteId = siteId,
				SessionId = sessionId
			});
		}

		// Token: 0x06004C2B RID: 19499 RVA: 0x0024F488 File Offset: 0x0024D688
		internal static void TrackSiteSession(SPSiteUpgradeSessionRecord record)
		{
			SPLock.EnsureSessionMaintenanceThread();
			if (!SPLock.s_SiteSessionLocks.ContainsKey(record.SiteId))
			{
				lock (SPLock.s_SiteSessionLocks)
				{
					if (!SPLock.s_SiteSessionLocks.ContainsKey(record.SiteId))
					{
						SPLock.s_SiteSessionLocks[record.SiteId] = record;
					}
				}
			}
		}

		// Token: 0x06004C2C RID: 19500 RVA: 0x0024F4FC File Offset: 0x0024D6FC
		internal static bool ClearSiteSession(Guid siteId)
		{
			bool flag2;
			lock (SPLock.s_SiteSessionLocks)
			{
				flag2 = SPLock.s_SiteSessionLocks.Invalidate(siteId);
			}
			return flag2;
		}

		// Token: 0x06004C2D RID: 19501 RVA: 0x0024F544 File Offset: 0x0024D744
		internal static bool ClearSiteSessionById(Guid siteId, Guid sessionId)
		{
			SPSiteUpgradeSessionRecord spsiteUpgradeSessionRecord = null;
			bool flag = false;
			if (SPLock.s_SiteSessionLocks.TryGetValue(siteId, out spsiteUpgradeSessionRecord) && spsiteUpgradeSessionRecord.SessionId == sessionId)
			{
				lock (SPLock.s_SiteSessionLocks)
				{
					if (SPLock.s_SiteSessionLocks.TryGetValue(siteId, out spsiteUpgradeSessionRecord) && spsiteUpgradeSessionRecord.SessionId == sessionId)
					{
						flag = SPLock.s_SiteSessionLocks.Invalidate(siteId);
					}
				}
			}
			return flag;
		}

		// Token: 0x06004C2E RID: 19502 RVA: 0x0024F5C8 File Offset: 0x0024D7C8
		internal static void EnsureSessionMaintenanceThread()
		{
			if (SPLock.s_SessionMaintenanceThread == null)
			{
				ULS.SendTraceTag(1731492408U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Creating SessionMaintenanceThread");
				lock (SPLock.s_SessionMaintenanceLock)
				{
					SPLock.s_EventStopThread.Reset();
					SPLock.s_EventThreadStopped.Reset();
					if (SPLock.s_SessionMaintenanceThread == null)
					{
						SPLock.s_SessionMaintenanceThread = new Thread(new ThreadStart(SPLock.SessionMaintenanceThreadProc));
						SPLock.s_SessionMaintenanceThread.IsBackground = true;
						SPLock.s_SessionMaintenanceThread.Start();
					}
				}
			}
		}

		// Token: 0x06004C2F RID: 19503 RVA: 0x0024F668 File Offset: 0x0024D868
		internal static void StopSessionMaintenanceThread(bool force)
		{
			int num = SPLock.s_SiteSessionLocks.Keys.Length;
			if (!force && num > 0)
			{
				ULS.SendTraceTag(1148557U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Verbose, "Not stopping SessionMaintenanceThread due to {0} active site session(s).", new object[] { num });
				return;
			}
			ULS.SendTraceTag(1731492409U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Stop SessionMaintenanceThread by signaling s_EventStopThread");
			if (SPLock.s_SessionMaintenanceThread != null)
			{
				SPLock.s_EventStopThread.Set();
				if (SPLock.s_EventThreadStopped.WaitOne(300000, true))
				{
					ULS.SendTraceTag(1731803508U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Stopped SessionMaintenanceThread");
					return;
				}
				ULS.SendTraceTag(1731803509U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "No stop signal from SessionMaintenanceThread. Quit main thread anyways after wait is timed out.");
			}
		}

		// Token: 0x06004C30 RID: 19504 RVA: 0x0024F718 File Offset: 0x0024D918
		private static void SessionMaintenanceThreadProc()
		{
			while (!SPLock.s_EventStopThread.WaitOne(0, true))
			{
				try
				{
					SPUpgradeLogFileManager instance = SPUpgradeLogFileManager.Instance;
					Stopwatch stopwatch = new Stopwatch();
					stopwatch.Start();
					for (int i = 0; i < 15; i++)
					{
						instance.Flush(false);
						if (stopwatch.ElapsedMilliseconds > 15000L || SPLock.s_EventStopThread.WaitOne(1000, true))
						{
							break;
						}
					}
					int currentProcessId = SPKernel32.GetCurrentProcessId();
					SPFarm local = SPFarm.Local;
					SqlSession sqlSession;
					if (local != null)
					{
						sqlSession = local.ConfigurationDatabase.SqlSession;
					}
					else
					{
						sqlSession = SPManager.GetUpgradeLockSqlSession();
					}
					SPLock.UpdateLock(sqlSession, currentProcessId);
					SPSiteUpgradeSessionRecord[] values = SPLock.s_SiteSessionLocks.Values;
					foreach (SPSiteUpgradeSessionRecord spsiteUpgradeSessionRecord in values)
					{
						try
						{
							SPUpgradeSiteSession.RefreshSiteUpgradeLock(spsiteUpgradeSessionRecord);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1053066U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "Exception caught while refreshing site upgrade session lock: {0}", new object[] { ex });
						}
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1681339752U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Exception caught from upgrade session maintenance thread: {0}", new object[] { ex2 });
				}
			}
			ULS.SendTraceTag(1731492449U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "SessionMaintenanceThread is stopping. Signaling s_EventThreadStopped");
			lock (SPLock.s_SessionMaintenanceLock)
			{
				SPUpgradeLogFileManager instance2 = SPUpgradeLogFileManager.Instance;
				instance2.Clear();
				SPLock.s_EventThreadStopped.Set();
				SPLock.s_SessionMaintenanceThread = null;
			}
		}

		// Token: 0x04002F06 RID: 12038
		internal const int HeartBeatRate = 15;

		// Token: 0x04002F07 RID: 12039
		private static object s_SessionMaintenanceLock = new object();

		// Token: 0x04002F08 RID: 12040
		private static SPVolatileCache<Guid, SPSiteUpgradeSessionRecord> s_SiteSessionLocks = new SPVolatileCache<Guid, SPSiteUpgradeSessionRecord>("Site Upgrade Session Locks");

		// Token: 0x04002F09 RID: 12041
		private static Thread s_SessionMaintenanceThread = null;

		// Token: 0x04002F0A RID: 12042
		private static ManualResetEvent s_EventStopThread = new ManualResetEvent(false);

		// Token: 0x04002F0B RID: 12043
		private static ManualResetEvent s_EventThreadStopped = new ManualResetEvent(false);
	}
}
