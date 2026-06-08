using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPFollowableListEnumerator : IEnumerator<SPFollowableList>, IDisposable, IEnumerator
{
	private enum FlstFields
	{
		Min = 0,
		SiteSubscriptionId = 0,
		HostHeader = 1,
		SiteFlags = 2,
		SiteId = 3,
		WebId = 4,
		ListId = 5,
		LastItemModifiedDate = 6,
		LastItemDeletedDate = 7,
		DirName = 8,
		LeafName = 9,
		Max = 10
	}

	private const int CountLimit = 1000;

	private SPContentDatabase m_db;

	private List<SPFollowableList> m_rgflst;

	private int m_iflst;

	private DateTime m_dtLastItemModifiedDateStart;

	private Guid m_listIdStart;

	public virtual SPFollowableList Current
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_rgflst[m_iflst];
		}
	}

	object IEnumerator.Current
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return Current;
		}
	}

	internal SPFollowableListEnumerator(SPContentDatabase db, DateTime dtLastItemModifiedDateStart, Guid listIdStart)
	{
		m_db = db;
		m_dtLastItemModifiedDateStart = dtLastItemModifiedDateStart;
		m_listIdStart = listIdStart;
		m_rgflst = new List<SPFollowableList>();
		ResetPosition();
	}

	private bool NeedMore()
	{
		return m_iflst >= m_rgflst.Count;
	}

	private void FillBuffer(SqlSession session)
	{
		DateTime dateTime;
		Guid guid;
		if (m_rgflst.Count == 0)
		{
			dateTime = m_dtLastItemModifiedDateStart;
			guid = m_listIdStart;
		}
		else
		{
			SPFollowableList sPFollowableList = m_rgflst[m_rgflst.Count - 1];
			dateTime = sPFollowableList.LastItemModifiedDate;
			guid = sPFollowableList.ListId;
		}
		ClearBuffer();
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetFollowableLists");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.AddWithValue("@LastItemModifiedDate", dateTime);
		sqlCommand.Parameters.AddWithValue("@ListId", guid);
		sqlCommand.Parameters.AddWithValue("@RowLimit", 1000);
		using SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
		while (sqlDataReader.Read())
		{
			int fieldCount = sqlDataReader.FieldCount;
			if (fieldCount != 10)
			{
				break;
			}
			Guid siteSubscriptionId;
			if (sqlDataReader.IsDBNull(0))
			{
				siteSubscriptionId = Guid.Empty;
			}
			else
			{
				byte[] array = new byte[16];
				sqlDataReader.GetBytes(0, 0L, array, 0, 16);
				siteSubscriptionId = new Guid(array);
			}
			string text = SPUtility.StoreUrlComponentsToServerUrl(sqlDataReader.GetString(8), sqlDataReader.GetString(9));
			text = text.TrimEnd('/');
			Uri uriListRootFolderUrl;
			if (!sqlDataReader.IsDBNull(1))
			{
				uint @int = (uint)sqlDataReader.GetInt32(2);
				SPHostHeaderSiteUriScheme inputScheme = SPHostHeaderSiteUri.SchemeFromSiteFlags(@int);
				string schemeString = SPHostHeaderSiteUri.GetSchemeString(inputScheme);
				string uriString = schemeString + Uri.SchemeDelimiter + sqlDataReader.GetString(1) + text;
				uriListRootFolderUrl = new Uri(uriString);
			}
			else
			{
				SPUrlZone zone = ((SPContext.Current != null && SPContext.Current.Site != null) ? SPContext.Current.Site.Zone : SPUrlZone.Default);
				uriListRootFolderUrl = m_db.WebApplication.GetResponseUri(zone, text);
			}
			SPFollowableList item = new SPFollowableList(siteSubscriptionId, sqlDataReader.GetGuid(3), sqlDataReader.GetGuid(4), sqlDataReader.GetGuid(5), sqlDataReader.GetDateTime(6), sqlDataReader.GetDateTime(7), uriListRootFolderUrl);
			m_rgflst.Add(item);
		}
		sqlDataReader.Close();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void Reset()
	{
		ResetPosition();
	}

	private void ClearBuffer()
	{
		m_rgflst.Clear();
		m_iflst = 0;
	}

	private void ResetPosition()
	{
		ClearBuffer();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual bool MoveNext()
	{
		m_iflst++;
		if (NeedMore())
		{
			FillBuffer(m_db.SqlSession);
		}
		return !NeedMore();
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	void IDisposable.Dispose()
	{
	}
}
