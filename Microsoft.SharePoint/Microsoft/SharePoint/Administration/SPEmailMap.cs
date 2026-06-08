using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DirectorySoap;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000886 RID: 2182
	internal class SPEmailMap
	{
		// Token: 0x17001905 RID: 6405
		// (get) Token: 0x06005983 RID: 22915 RVA: 0x002B0F03 File Offset: 0x002AF103
		private SqlSession ConfigSession
		{
			get
			{
				if (this.m_ConfigSession == null)
				{
					this.m_ConfigSession = SPConfigurationDatabase.Local.SqlSession;
				}
				return this.m_ConfigSession;
			}
		}

		// Token: 0x17001906 RID: 6406
		// (get) Token: 0x06005984 RID: 22916 RVA: 0x002B0F23 File Offset: 0x002AF123
		protected SPIncomingEmailService EmailService
		{
			get
			{
				return SPFarm.Local.Services.GetValue<SPIncomingEmailService>(SPConstants.DefaultLocalObjectName);
			}
		}

		// Token: 0x17001907 RID: 6407
		// (get) Token: 0x06005985 RID: 22917 RVA: 0x002B0F39 File Offset: 0x002AF139
		protected SPDirectoryManagementProxy DirectoryManagementService
		{
			get
			{
				return this.EmailService.DirectoryManagementService;
			}
		}

		// Token: 0x06005986 RID: 22918 RVA: 0x002B0F48 File Offset: 0x002AF148
		public EmailAliasRecord GetEmailAliasRecord(string alias)
		{
			EmailAliasRecord emailAliasRecordFromDatabase;
			if (this.m_RecordCache.TryGetValue(alias, out emailAliasRecordFromDatabase))
			{
				return emailAliasRecordFromDatabase;
			}
			emailAliasRecordFromDatabase = this.GetEmailAliasRecordFromDatabase(alias);
			this.m_RecordCache.Add(alias, emailAliasRecordFromDatabase);
			return emailAliasRecordFromDatabase;
		}

		// Token: 0x06005987 RID: 22919 RVA: 0x002B0F80 File Offset: 0x002AF180
		public static void ValidateAlias(string alias)
		{
			SPEmailMap.ValidateEmailAliasCore(alias);
			SPIncomingEmailService value = SPFarm.Local.Services.GetValue<SPIncomingEmailService>(string.Empty);
			string aliasPrefix = value.AliasPrefix;
			if (!string.IsNullOrEmpty(aliasPrefix) && !alias.StartsWith(aliasPrefix, StringComparison.Ordinal))
			{
				throw new SPException(SPResource.GetString("AliasHasInvalidPrefix", new object[] { alias, aliasPrefix }));
			}
		}

		// Token: 0x06005988 RID: 22920 RVA: 0x002B0FE4 File Offset: 0x002AF1E4
		internal static void ValidateEmailAliasCore(string alias)
		{
			if (alias.Length > 128)
			{
				throw new SPException(SPResource.GetString("AliasTooLong", new object[] { alias, 128 }));
			}
			if (SPEmailMap.InvalidAliasCharsRegex.IsMatch(alias))
			{
				throw new SPException(SPResource.GetString("AliasInvalid", new object[] { alias }));
			}
			if (alias.EndsWith(".", StringComparison.OrdinalIgnoreCase))
			{
				throw new SPException(SPResource.GetString("AliasEndsWithPeriod", new object[] { alias }));
			}
		}

		// Token: 0x06005989 RID: 22921 RVA: 0x002B107C File Offset: 0x002AF27C
		public void AssignAlias(string alias, SPList list)
		{
			SPEmailMap.ValidateAlias(alias);
			SPWeb parentWeb = list.ParentWeb;
			SPSite site = parentWeb.Site;
			if (1 == this.AssignAliasCore(alias, site.ID, parentWeb.ID, list.ID) && (this.CanGetListFromDatabase(alias, site) || 1 == this.AssignAliasCore(alias, site.ID, parentWeb.ID, list.ID)))
			{
				throw new SPException(SPResource.GetString("EmailAliasInUse", new object[0]));
			}
		}

		// Token: 0x0600598A RID: 22922 RVA: 0x002B10F8 File Offset: 0x002AF2F8
		public void DeleteAliasForList(Guid siteId, Guid webId, Guid listId)
		{
			if (this.EmailService.UseDirectoryManagementService)
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_markForDeletionEmailEnabledList(new Guid?(siteId), new Guid?(webId), new Guid?(listId)))
				{
					this.ConfigSession.ExecuteNonQuery(spsqlCommand);
					return;
				}
			}
			using (SPSqlCommand spsqlCommand2 = SPStoredProceduresConfig.proc_dropEmailEnabledList(new Guid?(siteId), new Guid?(webId), new Guid?(listId)))
			{
				this.ConfigSession.ExecuteNonQuery(spsqlCommand2);
			}
		}

		// Token: 0x0600598B RID: 22923 RVA: 0x002B119C File Offset: 0x002AF39C
		public void DeleteAliasForList(SPList list)
		{
			SPWeb parentWeb = list.ParentWeb;
			SPSite site = parentWeb.Site;
			this.DeleteAliasForList(site.ID, parentWeb.ID, list.ID);
		}

		// Token: 0x0600598C RID: 22924 RVA: 0x002B11D0 File Offset: 0x002AF3D0
		public void DeleteAllAliasesForWeb(Guid siteId, Guid webId)
		{
			if (this.EmailService.UseDirectoryManagementService)
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_markForDeletionEmailEnabledListsByWeb(new Guid?(siteId), new Guid?(webId)))
				{
					this.ConfigSession.ExecuteNonQuery(spsqlCommand);
					return;
				}
			}
			using (SPSqlCommand spsqlCommand2 = SPStoredProceduresConfig.proc_dropEmailEnabledListsByWeb(new Guid?(siteId), new Guid?(webId)))
			{
				this.ConfigSession.ExecuteNonQuery(spsqlCommand2);
			}
		}

		// Token: 0x0600598D RID: 22925 RVA: 0x002B1268 File Offset: 0x002AF468
		public void CheckStatusOfPendingDistributionGroupRequests()
		{
			if (this.EmailService.UseDirectoryManagementService)
			{
				foreach (PendingDLRecord pendingDLRecord in this.GetPendingDistributionGroups())
				{
					try
					{
						using (SPSite spsite = new SPSite(pendingDLRecord.SiteId))
						{
							using (SPWeb spweb = spsite.OpenWeb(pendingDLRecord.WebId))
							{
								SPGroup spgroup = spweb.SiteGroups[pendingDLRecord.GroupName];
								spgroup.UpdateDistributionGroupStatus();
								if (!spgroup.DistributionGroupHasJobPending)
								{
									this.EmailService.FlushPendingDLCache();
								}
							}
						}
					}
					catch
					{
						this.PutOrDropPendingDistributionGroup(pendingDLRecord.SiteId, pendingDLRecord.WebId, pendingDLRecord.GroupName, null, SPEmailMap.PendingDLCommand.Drop);
						this.EmailService.FlushPendingDLCache();
					}
				}
			}
		}

		// Token: 0x0600598E RID: 22926 RVA: 0x002B137C File Offset: 0x002AF57C
		public void CleanUpListsMarkedForDeletion()
		{
			if (this.EmailService.UseDirectoryManagementService)
			{
				foreach (SPEmailMap.DeletedAlias deletedAlias in this.GetDeletedEmailAliases())
				{
					try
					{
						bool flag = false;
						if (deletedAlias.isDistributionGroup)
						{
							SPGroup.SPDirectoryResult spdirectoryResult = SPGroup.DeleteDMS(deletedAlias.alias, string.Empty);
							if (spdirectoryResult.ReturnCode == SPGroup.SPDirectoryReturnCode.Okay)
							{
								flag = true;
							}
						}
						else
						{
							RequestStatus requestStatus = this.DirectoryManagementService.DeleteContact(deletedAlias.alias, SPFarm.Local.TimerService.ProcessIdentity.Username);
							if (requestStatus == RequestStatus.Success || requestStatus == RequestStatus.ObjectNotFound)
							{
								flag = true;
							}
						}
						if (flag)
						{
							this.DropEmailEnabledListByAlias(deletedAlias.alias);
						}
					}
					catch (Exception)
					{
					}
				}
			}
		}

		// Token: 0x0600598F RID: 22927 RVA: 0x002B1454 File Offset: 0x002AF654
		private void PutOrDropPendingDistributionGroup(Guid siteId, Guid webId, string groupName, string loginName, SPEmailMap.PendingDLCommand which)
		{
			switch (which)
			{
			case SPEmailMap.PendingDLCommand.Put:
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_putPendingDistributionList(new Guid?(siteId), new Guid?(webId), groupName, loginName))
				{
					this.ConfigSession.ExecuteNonQuery(spsqlCommand);
					return;
				}
				break;
			}
			case SPEmailMap.PendingDLCommand.Drop:
				break;
			default:
				goto IL_0077;
			}
			using (SPSqlCommand spsqlCommand2 = SPStoredProceduresConfig.proc_dropPendingDistributionList(new Guid?(siteId), new Guid?(webId), groupName))
			{
				this.ConfigSession.ExecuteNonQuery(spsqlCommand2);
				return;
			}
			IL_0077:
			throw new SPException(SPResource.GetString("InvalidArgumentShowValidArguments", new object[]
			{
				which.ToString(),
				"PendingDLCommand.Put, PendingDLCommand.Drop"
			}));
		}

		// Token: 0x06005990 RID: 22928 RVA: 0x002B1524 File Offset: 0x002AF724
		public void PutPendingDistributionGroup(SPGroup group)
		{
			this.PutOrDropPendingDistributionGroup(group.ParentWeb.Site.ID, group.ParentWeb.ID, group.Name, group.ParentWeb.CurrentUser.LoginName, SPEmailMap.PendingDLCommand.Put);
		}

		// Token: 0x06005991 RID: 22929 RVA: 0x002B155E File Offset: 0x002AF75E
		public void DropPendingDistributionGroup(SPGroup group)
		{
			this.PutOrDropPendingDistributionGroup(group.ParentWeb.Site.ID, group.ParentWeb.ID, group.Name, null, SPEmailMap.PendingDLCommand.Drop);
		}

		// Token: 0x06005992 RID: 22930 RVA: 0x002B158C File Offset: 0x002AF78C
		private ICollection<PendingDLRecord> GetPendingDistributionGroups()
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getPendingDistributionListsSinceVersion(new long?(this.EmailService.PendingDLCacheVersion)))
			{
				using (SqlDataReader sqlDataReader = this.ConfigSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						Guid guid = sqlDataReader.GetGuid(0);
						Guid guid2 = sqlDataReader.GetGuid(1);
						string @string = sqlDataReader.GetString(2);
						object value = sqlDataReader.GetValue(3);
						this.EmailService.PendingDLCache[new PendingDLRecord(guid, guid2, @string)] = true;
						if ((long)value > this.EmailService.PendingDLCacheVersion)
						{
							this.EmailService.PendingDLCacheVersion = (long)value;
						}
					}
				}
			}
			return this.EmailService.PendingDLCache.Keys;
		}

		// Token: 0x06005993 RID: 22931 RVA: 0x002B1674 File Offset: 0x002AF874
		public void PutDistributionGroupToDelete(string alias)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_putDistributionListToDelete(alias))
			{
				this.ConfigSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x06005994 RID: 22932 RVA: 0x002B16B8 File Offset: 0x002AF8B8
		internal void RefreshEmailEnabledLists(SPContentDatabase database, Guid? siteId)
		{
			try
			{
				List<EmailAliasRecord> list = new List<EmailAliasRecord>();
				SPSqlCommand spsqlCommand;
				if (siteId == null)
				{
					spsqlCommand = SPStoredProceduresContent.proc_EnumEmailAliases();
				}
				else
				{
					spsqlCommand = SPStoredProceduresContent.proc_EnumEmailAliasesBySite(siteId);
				}
				using (spsqlCommand)
				{
					using (SqlDataReader sqlDataReader = database.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						while (sqlDataReader.Read())
						{
							EmailAliasRecord emailAliasRecord;
							emailAliasRecord.alias = sqlDataReader.GetString(0);
							emailAliasRecord.siteId = sqlDataReader.GetGuid(1);
							emailAliasRecord.webId = sqlDataReader.GetGuid(2);
							emailAliasRecord.listId = sqlDataReader.GetGuid(3);
							list.Add(emailAliasRecord);
						}
					}
				}
				if (list.Count >= 1)
				{
					Dictionary<string, EmailAliasRecord> dictionary = new Dictionary<string, EmailAliasRecord>();
					IEnumerator<EmailAliasRecord> enumerator = list.GetEnumerator();
					bool flag = true;
					while (flag)
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append("SELECT Alias, SiteId, WebId, ListId FROM EmailEnabledLists WHERE Deleted = 0 AND Alias IN (");
						bool flag2 = true;
						int num = 0;
						while (num < 100 && (flag = enumerator.MoveNext()))
						{
							EmailAliasRecord emailAliasRecord2 = enumerator.Current;
							if (!flag2)
							{
								stringBuilder.Append(", ");
							}
							flag2 = false;
							stringBuilder.Append("'");
							stringBuilder.Append(emailAliasRecord2.alias.Replace("'", "''"));
							stringBuilder.Append("'");
							num++;
						}
						stringBuilder.Append(")");
						SqlCommand sqlCommand = new SqlCommand(stringBuilder.ToString());
						sqlCommand.CommandType = CommandType.Text;
						using (SqlDataReader sqlDataReader2 = this.ConfigSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
						{
							while (sqlDataReader2.Read())
							{
								EmailAliasRecord emailAliasRecord3;
								emailAliasRecord3.alias = sqlDataReader2.GetString(0);
								emailAliasRecord3.siteId = sqlDataReader2.GetGuid(1);
								emailAliasRecord3.webId = sqlDataReader2.GetGuid(2);
								emailAliasRecord3.listId = sqlDataReader2.GetGuid(3);
								dictionary.Add(emailAliasRecord3.alias, emailAliasRecord3);
							}
						}
					}
					foreach (EmailAliasRecord emailAliasRecord4 in list)
					{
						EmailAliasRecord emailAliasRecord5 = default(EmailAliasRecord);
						bool flag3 = false;
						if (dictionary.ContainsKey(emailAliasRecord4.alias))
						{
							flag3 = true;
							emailAliasRecord5 = dictionary[emailAliasRecord4.alias];
						}
						if (!flag3 || emailAliasRecord4.siteId != emailAliasRecord5.siteId || emailAliasRecord4.webId != emailAliasRecord5.webId || emailAliasRecord4.listId != emailAliasRecord5.listId)
						{
							using (SPSite spsite = new SPSite(emailAliasRecord4.siteId))
							{
								using (SPWeb spweb = spsite.OpenWeb(emailAliasRecord4.webId))
								{
									SPList splist = spweb.Lists[emailAliasRecord4.listId];
									splist.SilentlyIgnoreUnavailableEmailAliases = true;
									splist.EmailAlias = splist.EmailAlias;
									splist.Update();
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946433637U, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.Verbose, "The following error occurred while attempting to refresh the table of e-mail aliases: {0}", new object[] { ex.Message });
			}
		}

		// Token: 0x06005995 RID: 22933 RVA: 0x002B1A9C File Offset: 0x002AFC9C
		public void RefreshEmailEnabledListsForSite(SPSite site)
		{
			this.RefreshEmailEnabledLists(site.ContentDatabase, new Guid?(site.ID));
		}

		// Token: 0x06005996 RID: 22934 RVA: 0x002B1AB8 File Offset: 0x002AFCB8
		public void RefreshEmailEnabledListsForDatabase(SPContentDatabase database)
		{
			this.RefreshEmailEnabledLists(database, null);
		}

		// Token: 0x06005997 RID: 22935 RVA: 0x002B1AD8 File Offset: 0x002AFCD8
		private List<SPEmailMap.DeletedAlias> GetDeletedEmailAliases()
		{
			List<SPEmailMap.DeletedAlias> list = new List<SPEmailMap.DeletedAlias>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getDeletedEmailAliases())
			{
				using (SqlDataReader sqlDataReader = this.ConfigSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						SPEmailMap.DeletedAlias deletedAlias;
						deletedAlias.alias = sqlDataReader.GetString(0);
						Guid guid = sqlDataReader.GetGuid(1);
						deletedAlias.isDistributionGroup = guid == Guid.Empty;
						list.Add(deletedAlias);
					}
				}
			}
			return list;
		}

		// Token: 0x06005998 RID: 22936 RVA: 0x002B1B78 File Offset: 0x002AFD78
		private void DropEmailEnabledListByAlias(string alias)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_dropEmailEnabledListByAlias(alias))
			{
				this.ConfigSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x06005999 RID: 22937 RVA: 0x002B1BBC File Offset: 0x002AFDBC
		private EmailAliasRecord GetEmailAliasRecordFromDatabase(string alias)
		{
			EmailAliasRecord emailAliasRecord2;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getEmailEnabledListByAlias(alias))
			{
				EmailAliasRecord emailAliasRecord = default(EmailAliasRecord);
				emailAliasRecord.alias = alias;
				using (SqlDataReader sqlDataReader = this.ConfigSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					if (!sqlDataReader.HasRows || !sqlDataReader.Read())
					{
						return emailAliasRecord;
					}
					emailAliasRecord.siteId = sqlDataReader.GetGuid(0);
					emailAliasRecord.webId = sqlDataReader.GetGuid(1);
					emailAliasRecord.listId = sqlDataReader.GetGuid(2);
				}
				emailAliasRecord2 = emailAliasRecord;
			}
			return emailAliasRecord2;
		}

		// Token: 0x0600599A RID: 22938 RVA: 0x002B1C6C File Offset: 0x002AFE6C
		private bool CanGetListFromDatabase(string alias, SPSite siteSource)
		{
			EmailAliasRecord emailAliasRecordFromDatabase = this.GetEmailAliasRecordFromDatabase(alias);
			Guid siteId = emailAliasRecordFromDatabase.siteId;
			Guid webId = emailAliasRecordFromDatabase.webId;
			Guid listId = emailAliasRecordFromDatabase.listId;
			SPSite spsite = null;
			SPWeb spweb = null;
			bool flag;
			try
			{
				try
				{
					spsite = new SPSite(siteId);
					if (!SPSiteSubscription.AreSubscriptionsCompatible(siteSource, spsite, false))
					{
						return false;
					}
					spweb = spsite.OpenWeb(webId);
				}
				catch (FileNotFoundException)
				{
					this.DeleteAllAliasesForWeb(siteId, webId);
					return false;
				}
				catch
				{
					return false;
				}
				SPList splist = null;
				try
				{
					splist = spweb.Lists[listId];
				}
				catch (SPException)
				{
					this.DeleteAliasForList(siteId, webId, listId);
					return false;
				}
				if (string.Compare(splist.EmailAlias, alias, StringComparison.InvariantCultureIgnoreCase) == 0)
				{
					flag = splist != null;
				}
				else
				{
					splist.EmailAlias = null;
					splist.Update();
					flag = false;
				}
			}
			finally
			{
				if (spweb != null)
				{
					spweb.Close();
				}
				if (spsite != null)
				{
					spsite.Close();
				}
			}
			return flag;
		}

		// Token: 0x0600599B RID: 22939 RVA: 0x002B1D7C File Offset: 0x002AFF7C
		private int AssignAliasCore(string alias, Guid siteId, Guid webId, Guid listId)
		{
			int returnValue;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_putEmailEnabledList(alias, new Guid?(siteId), new Guid?(webId), new Guid?(listId)))
			{
				this.ConfigSession.ExecuteNonQuery(spsqlCommand);
				returnValue = spsqlCommand.ReturnValue;
			}
			return returnValue;
		}

		// Token: 0x04003660 RID: 13920
		internal const int MaxAliasLength = 128;

		// Token: 0x04003661 RID: 13921
		private static readonly Regex InvalidAliasCharsRegex = new Regex("[^A-Za-z0-9\\-_.]|^\\.");

		// Token: 0x04003662 RID: 13922
		private SqlSession m_ConfigSession;

		// Token: 0x04003663 RID: 13923
		private Dictionary<string, EmailAliasRecord> m_RecordCache = new Dictionary<string, EmailAliasRecord>();

		// Token: 0x02000887 RID: 2183
		private struct DeletedAlias
		{
			// Token: 0x04003664 RID: 13924
			public string alias;

			// Token: 0x04003665 RID: 13925
			public bool isDistributionGroup;
		}

		// Token: 0x02000888 RID: 2184
		private enum PendingDLCommand
		{
			// Token: 0x04003667 RID: 13927
			Put,
			// Token: 0x04003668 RID: 13928
			Drop
		}
	}
}
