using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPFileVersionEventDataAccessor
{
	private enum AllDocVersionEventsTableColumn
	{
		SiteId,
		DocId,
		UIVersion,
		Id,
		Type,
		Time,
		UserId
	}

	private SPFile m_file;

	private List<SPFileVersionEvent> m_eventCache;

	private Guid SiteId => m_file.Web.Site.ID;

	private Guid DocId => m_file.UniqueId;

	private SqlSession SqlSession => m_file.Web.Site.SqlSession;

	internal SPFileVersionEventDataAccessor(SPFile file)
	{
		m_file = file;
	}

	internal List<SPFileVersionEvent> GetVersionEvents()
	{
		if (m_eventCache == null)
		{
			m_eventCache = new List<SPFileVersionEvent>();
			RunWithVersionCheck(delegate
			{
				try
				{
					using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPFileVersionEvent_GetVersionEvents", TaggingUtilities.ReserveTag(19686924u), TaggingUtilities.ReserveTag(19686925u), TaggingUtilities.ReserveTag(19686926u));
					int num = 0;
					int num2 = 0;
					int num3 = 0;
					do
					{
						num = 0;
						using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetDocVersionEvents(SiteId, DocId, num2, num3, 1000);
						using SqlDataReader sqlDataReader = SqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.SequentialAccess);
						while (sqlDataReader.Read())
						{
							num++;
							int @int = sqlDataReader.GetInt32(2);
							int int2 = sqlDataReader.GetInt32(3);
							short int3 = sqlDataReader.GetInt16(4);
							num2 = Math.Max(num2, @int);
							num3 = Math.Max(num3, int2);
							SPFileVersionEventType sPFileVersionEventType = (SPFileVersionEventType)int3;
							switch (sPFileVersionEventType)
							{
							case SPFileVersionEventType.Share:
							case SPFileVersionEventType.Rename:
							case SPFileVersionEventType.Restore:
							case SPFileVersionEventType.FromClient:
							{
								DateTime time = new DateTime(sqlDataReader.GetDateTime(5).Ticks, DateTimeKind.Utc);
								int int4 = sqlDataReader.GetInt32(6);
								m_eventCache.Add(new SPFileVersionEvent(int2, m_file, @int, sPFileVersionEventType, int4, time));
								break;
							}
							default:
								ULS.SendTraceTag(5904477u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unrecognized version event type value {0} for file {1}.", int3, m_file);
								break;
							}
						}
					}
					while (num == 1000);
					sPReliabilityMonitor.Success(new Dictionary<string, object> { { "count", m_eventCache.Count } });
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(5904478u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Failed to get version events of file {0} in {1}. Error: {2}", DocId, m_file.Web, ex.ToString());
				}
				m_eventCache.Sort(delegate(SPFileVersionEvent evt1, SPFileVersionEvent evt2)
				{
					if (evt1.ID < evt2.ID)
					{
						return -1;
					}
					return (evt1.ID > evt2.ID) ? 1 : 0;
				});
			});
		}
		return m_eventCache;
	}

	internal void AddVersionEvent(SPFileVersionEvent versionEvent)
	{
		if (versionEvent == null)
		{
			throw new ArgumentNullException("versionEvent");
		}
		RunWithVersionCheck(delegate
		{
			Guid guid = Guid.Empty;
			Guid guid2 = Guid.Empty;
			try
			{
				guid = SiteId;
				guid2 = DocId;
				using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_AddDocVersionEvent(SiteId, DocId, (int)versionEvent.Type, versionEvent.UserId, versionEvent.Time, versionEvent.VersionId))
				{
					SqlSession.ExecuteNonQuery(sPSqlCommand);
					if (sPSqlCommand.ReturnValue != 0)
					{
						throw SPException.FromWin32(sPSqlCommand.ReturnValue);
					}
				}
				InvalidateCache();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5904479u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Failed to add {0} for file {1} in {2}. Error: {3}", versionEvent.ToString(), guid2, guid, ex.ToString());
			}
		});
	}

	private void RunWithVersionCheck(Action action)
	{
		if (!m_file.Web.Site.ContentDatabase.SupportsDocVersionEvents)
		{
			string output = "Current content database has not been upgraded to required version to support file version events.";
			ULS.SendTraceTag(5904480u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, output);
		}
		else
		{
			action();
		}
	}

	private void InvalidateCache()
	{
		m_eventCache = null;
	}
}
