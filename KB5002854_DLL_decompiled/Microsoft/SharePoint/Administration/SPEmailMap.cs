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

namespace Microsoft.SharePoint.Administration;

internal class SPEmailMap
{
	private struct DeletedAlias
	{
		public string alias;

		public bool isDistributionGroup;
	}

	private enum PendingDLCommand
	{
		Put,
		Drop
	}

	internal const int MaxAliasLength = 128;

	private static readonly Regex InvalidAliasCharsRegex = new Regex("[^A-Za-z0-9\\-_.]|^\\.");

	private SqlSession m_ConfigSession;

	private Dictionary<string, EmailAliasRecord> m_RecordCache = new Dictionary<string, EmailAliasRecord>();

	private SqlSession ConfigSession
	{
		get
		{
			if (m_ConfigSession == null)
			{
				m_ConfigSession = SPConfigurationDatabase.Local.SqlSession;
			}
			return m_ConfigSession;
		}
	}

	protected SPIncomingEmailService EmailService => SPFarm.Local.Services.GetValue<SPIncomingEmailService>(SPConstants.DefaultLocalObjectName);

	protected SPDirectoryManagementProxy DirectoryManagementService => EmailService.DirectoryManagementService;

	public EmailAliasRecord GetEmailAliasRecord(string alias)
	{
		if (m_RecordCache.TryGetValue(alias, out var value))
		{
			return value;
		}
		value = GetEmailAliasRecordFromDatabase(alias);
		m_RecordCache.Add(alias, value);
		return value;
	}

	public static void ValidateAlias(string alias)
	{
		ValidateEmailAliasCore(alias);
		SPIncomingEmailService value = SPFarm.Local.Services.GetValue<SPIncomingEmailService>(string.Empty);
		string aliasPrefix = value.AliasPrefix;
		if (!string.IsNullOrEmpty(aliasPrefix) && !alias.StartsWith(aliasPrefix, StringComparison.Ordinal))
		{
			throw new SPException(SPResource.GetString("AliasHasInvalidPrefix", alias, aliasPrefix));
		}
	}

	internal static void ValidateEmailAliasCore(string alias)
	{
		if (alias.Length > 128)
		{
			throw new SPException(SPResource.GetString("AliasTooLong", alias, 128));
		}
		if (InvalidAliasCharsRegex.IsMatch(alias))
		{
			throw new SPException(SPResource.GetString("AliasInvalid", alias));
		}
		if (alias.EndsWith(".", StringComparison.OrdinalIgnoreCase))
		{
			throw new SPException(SPResource.GetString("AliasEndsWithPeriod", alias));
		}
	}

	public void AssignAlias(string alias, SPList list)
	{
		ValidateAlias(alias);
		SPWeb parentWeb = list.ParentWeb;
		SPSite site = parentWeb.Site;
		if (1 == AssignAliasCore(alias, site.ID, parentWeb.ID, list.ID) && (CanGetListFromDatabase(alias, site) || 1 == AssignAliasCore(alias, site.ID, parentWeb.ID, list.ID)))
		{
			throw new SPException(SPResource.GetString("EmailAliasInUse"));
		}
	}

	public void DeleteAliasForList(Guid siteId, Guid webId, Guid listId)
	{
		if (EmailService.UseDirectoryManagementService)
		{
			using (SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_markForDeletionEmailEnabledList(siteId, webId, listId))
			{
				ConfigSession.ExecuteNonQuery(sPSqlCommand);
				return;
			}
		}
		using SPSqlCommand sPSqlCommand2 = SPStoredProceduresConfig.proc_dropEmailEnabledList(siteId, webId, listId);
		ConfigSession.ExecuteNonQuery(sPSqlCommand2);
	}

	public void DeleteAliasForList(SPList list)
	{
		SPWeb parentWeb = list.ParentWeb;
		SPSite site = parentWeb.Site;
		DeleteAliasForList(site.ID, parentWeb.ID, list.ID);
	}

	public void DeleteAllAliasesForWeb(Guid siteId, Guid webId)
	{
		if (EmailService.UseDirectoryManagementService)
		{
			using (SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_markForDeletionEmailEnabledListsByWeb(siteId, webId))
			{
				ConfigSession.ExecuteNonQuery(sPSqlCommand);
				return;
			}
		}
		using SPSqlCommand sPSqlCommand2 = SPStoredProceduresConfig.proc_dropEmailEnabledListsByWeb(siteId, webId);
		ConfigSession.ExecuteNonQuery(sPSqlCommand2);
	}

	public void CheckStatusOfPendingDistributionGroupRequests()
	{
		if (!EmailService.UseDirectoryManagementService)
		{
			return;
		}
		foreach (PendingDLRecord pendingDistributionGroup in GetPendingDistributionGroups())
		{
			try
			{
				using SPSite sPSite = new SPSite(pendingDistributionGroup.SiteId);
				using SPWeb sPWeb = sPSite.OpenWeb(pendingDistributionGroup.WebId);
				SPGroup sPGroup = sPWeb.SiteGroups[pendingDistributionGroup.GroupName];
				sPGroup.UpdateDistributionGroupStatus();
				if (!sPGroup.DistributionGroupHasJobPending)
				{
					EmailService.FlushPendingDLCache();
				}
			}
			catch
			{
				PutOrDropPendingDistributionGroup(pendingDistributionGroup.SiteId, pendingDistributionGroup.WebId, pendingDistributionGroup.GroupName, null, PendingDLCommand.Drop);
				EmailService.FlushPendingDLCache();
			}
		}
	}

	public void CleanUpListsMarkedForDeletion()
	{
		if (!EmailService.UseDirectoryManagementService)
		{
			return;
		}
		foreach (DeletedAlias deletedEmailAlias in GetDeletedEmailAliases())
		{
			try
			{
				bool flag = false;
				if (deletedEmailAlias.isDistributionGroup)
				{
					SPGroup.SPDirectoryResult sPDirectoryResult = SPGroup.DeleteDMS(deletedEmailAlias.alias, string.Empty);
					if (sPDirectoryResult.ReturnCode == SPGroup.SPDirectoryReturnCode.Okay)
					{
						flag = true;
					}
				}
				else
				{
					RequestStatus requestStatus = DirectoryManagementService.DeleteContact(deletedEmailAlias.alias, SPFarm.Local.TimerService.ProcessIdentity.Username);
					if (requestStatus == RequestStatus.Success || requestStatus == RequestStatus.ObjectNotFound)
					{
						flag = true;
					}
				}
				if (flag)
				{
					DropEmailEnabledListByAlias(deletedEmailAlias.alias);
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private void PutOrDropPendingDistributionGroup(Guid siteId, Guid webId, string groupName, string loginName, PendingDLCommand which)
	{
		switch (which)
		{
		case PendingDLCommand.Put:
		{
			using SPSqlCommand sPSqlCommand2 = SPStoredProceduresConfig.proc_putPendingDistributionList(siteId, webId, groupName, loginName);
			ConfigSession.ExecuteNonQuery(sPSqlCommand2);
			break;
		}
		case PendingDLCommand.Drop:
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_dropPendingDistributionList(siteId, webId, groupName);
			ConfigSession.ExecuteNonQuery(sPSqlCommand);
			break;
		}
		default:
			throw new SPException(SPResource.GetString("InvalidArgumentShowValidArguments", which.ToString(), "PendingDLCommand.Put, PendingDLCommand.Drop"));
		}
	}

	public void PutPendingDistributionGroup(SPGroup group)
	{
		PutOrDropPendingDistributionGroup(group.ParentWeb.Site.ID, group.ParentWeb.ID, group.Name, group.ParentWeb.CurrentUser.LoginName, PendingDLCommand.Put);
	}

	public void DropPendingDistributionGroup(SPGroup group)
	{
		PutOrDropPendingDistributionGroup(group.ParentWeb.Site.ID, group.ParentWeb.ID, group.Name, null, PendingDLCommand.Drop);
	}

	private ICollection<PendingDLRecord> GetPendingDistributionGroups()
	{
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getPendingDistributionListsSinceVersion(EmailService.PendingDLCacheVersion))
		{
			using SqlDataReader sqlDataReader = ConfigSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
			while (sqlDataReader.Read())
			{
				Guid guid = sqlDataReader.GetGuid(0);
				Guid guid2 = sqlDataReader.GetGuid(1);
				string groupName = sqlDataReader.GetString(2);
				object value = sqlDataReader.GetValue(3);
				EmailService.PendingDLCache[new PendingDLRecord(guid, guid2, groupName)] = true;
				if ((long)value > EmailService.PendingDLCacheVersion)
				{
					EmailService.PendingDLCacheVersion = (long)value;
				}
			}
		}
		return EmailService.PendingDLCache.Keys;
	}

	public void PutDistributionGroupToDelete(string alias)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_putDistributionListToDelete(alias);
		ConfigSession.ExecuteNonQuery(sPSqlCommand);
	}

	internal void RefreshEmailEnabledLists(SPContentDatabase database, Guid? siteId)
	{
		try
		{
			List<EmailAliasRecord> list = new List<EmailAliasRecord>();
			SPSqlCommand sPSqlCommand = (siteId.HasValue ? SPStoredProceduresContent.proc_EnumEmailAliasesBySite(siteId) : SPStoredProceduresContent.proc_EnumEmailAliases());
			using (sPSqlCommand)
			{
				using SqlDataReader sqlDataReader = database.SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
				EmailAliasRecord item = default(EmailAliasRecord);
				while (sqlDataReader.Read())
				{
					item.alias = sqlDataReader.GetString(0);
					item.siteId = sqlDataReader.GetGuid(1);
					item.webId = sqlDataReader.GetGuid(2);
					item.listId = sqlDataReader.GetGuid(3);
					list.Add(item);
				}
			}
			if (list.Count < 1)
			{
				return;
			}
			Dictionary<string, EmailAliasRecord> dictionary = new Dictionary<string, EmailAliasRecord>();
			IEnumerator<EmailAliasRecord> enumerator = list.GetEnumerator();
			bool flag = true;
			EmailAliasRecord value = default(EmailAliasRecord);
			while (flag)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("SELECT Alias, SiteId, WebId, ListId FROM EmailEnabledLists WHERE Deleted = 0 AND Alias IN (");
				bool flag2 = true;
				for (int i = 0; i < 100; i++)
				{
					if (!(flag = enumerator.MoveNext()))
					{
						break;
					}
					EmailAliasRecord current = enumerator.Current;
					if (!flag2)
					{
						stringBuilder.Append(", ");
					}
					flag2 = false;
					stringBuilder.Append("'");
					stringBuilder.Append(current.alias.Replace("'", "''"));
					stringBuilder.Append("'");
				}
				stringBuilder.Append(")");
				SqlCommand sqlCommand = new SqlCommand(stringBuilder.ToString());
				sqlCommand.CommandType = CommandType.Text;
				using SqlDataReader sqlDataReader2 = ConfigSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
				while (sqlDataReader2.Read())
				{
					value.alias = sqlDataReader2.GetString(0);
					value.siteId = sqlDataReader2.GetGuid(1);
					value.webId = sqlDataReader2.GetGuid(2);
					value.listId = sqlDataReader2.GetGuid(3);
					dictionary.Add(value.alias, value);
				}
			}
			foreach (EmailAliasRecord item2 in list)
			{
				EmailAliasRecord emailAliasRecord = default(EmailAliasRecord);
				bool flag3 = false;
				if (dictionary.ContainsKey(item2.alias))
				{
					flag3 = true;
					emailAliasRecord = dictionary[item2.alias];
				}
				if (flag3 && !(item2.siteId != emailAliasRecord.siteId) && !(item2.webId != emailAliasRecord.webId) && !(item2.listId != emailAliasRecord.listId))
				{
					continue;
				}
				using SPSite sPSite = new SPSite(item2.siteId);
				using SPWeb sPWeb = sPSite.OpenWeb(item2.webId);
				SPList sPList = sPWeb.Lists[item2.listId];
				sPList.SilentlyIgnoreUnavailableEmailAliases = true;
				sPList.EmailAlias = sPList.EmailAlias;
				sPList.Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946433637u, ULSCat.msoulscat_WSS_Email, ULSTraceLevel.Verbose, "The following error occurred while attempting to refresh the table of e-mail aliases: {0}", ex.Message);
		}
	}

	public void RefreshEmailEnabledListsForSite(SPSite site)
	{
		RefreshEmailEnabledLists(site.ContentDatabase, site.ID);
	}

	public void RefreshEmailEnabledListsForDatabase(SPContentDatabase database)
	{
		RefreshEmailEnabledLists(database, null);
	}

	private List<DeletedAlias> GetDeletedEmailAliases()
	{
		List<DeletedAlias> list = new List<DeletedAlias>();
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getDeletedEmailAliases();
		using SqlDataReader sqlDataReader = ConfigSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
		DeletedAlias item = default(DeletedAlias);
		while (sqlDataReader.Read())
		{
			item.alias = sqlDataReader.GetString(0);
			Guid guid = sqlDataReader.GetGuid(1);
			item.isDistributionGroup = guid == Guid.Empty;
			list.Add(item);
		}
		return list;
	}

	private void DropEmailEnabledListByAlias(string alias)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_dropEmailEnabledListByAlias(alias);
		ConfigSession.ExecuteNonQuery(sPSqlCommand);
	}

	private EmailAliasRecord GetEmailAliasRecordFromDatabase(string alias)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_getEmailEnabledListByAlias(alias);
		EmailAliasRecord result = new EmailAliasRecord
		{
			alias = alias
		};
		using (SqlDataReader sqlDataReader = ConfigSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
		{
			if (!sqlDataReader.HasRows || !sqlDataReader.Read())
			{
				return result;
			}
			result.siteId = sqlDataReader.GetGuid(0);
			result.webId = sqlDataReader.GetGuid(1);
			result.listId = sqlDataReader.GetGuid(2);
		}
		return result;
	}

	private bool CanGetListFromDatabase(string alias, SPSite siteSource)
	{
		EmailAliasRecord emailAliasRecordFromDatabase = GetEmailAliasRecordFromDatabase(alias);
		Guid siteId = emailAliasRecordFromDatabase.siteId;
		Guid webId = emailAliasRecordFromDatabase.webId;
		Guid listId = emailAliasRecordFromDatabase.listId;
		SPSite sPSite = null;
		SPWeb sPWeb = null;
		try
		{
			try
			{
				sPSite = new SPSite(siteId);
				if (!SPSiteSubscription.AreSubscriptionsCompatible(siteSource, sPSite, bThrowIfNotCompatible: false))
				{
					return false;
				}
				sPWeb = sPSite.OpenWeb(webId);
			}
			catch (FileNotFoundException)
			{
				DeleteAllAliasesForWeb(siteId, webId);
				return false;
			}
			catch
			{
				return false;
			}
			SPList sPList = null;
			try
			{
				sPList = sPWeb.Lists[listId];
			}
			catch (SPException)
			{
				DeleteAliasForList(siteId, webId, listId);
				return false;
			}
			if (string.Compare(sPList.EmailAlias, alias, StringComparison.InvariantCultureIgnoreCase) == 0)
			{
				return sPList != null;
			}
			sPList.EmailAlias = null;
			sPList.Update();
			return false;
		}
		finally
		{
			sPWeb?.Close();
			sPSite?.Close();
		}
	}

	private int AssignAliasCore(string alias, Guid siteId, Guid webId, Guid listId)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresConfig.proc_putEmailEnabledList(alias, siteId, webId, listId);
		ConfigSession.ExecuteNonQuery(sPSqlCommand);
		return sPSqlCommand.ReturnValue;
	}
}
