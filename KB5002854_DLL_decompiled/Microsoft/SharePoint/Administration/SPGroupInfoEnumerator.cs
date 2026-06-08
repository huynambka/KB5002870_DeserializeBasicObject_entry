using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPGroupInfoEnumerator : IEnumerator<SPGroupInfo>, IDisposable, IEnumerator
{
	private enum GroupInfoFields
	{
		Min = 0,
		Id = 0,
		Title = 1,
		Description = 2,
		Owner = 3,
		OwnerIsUser = 4,
		Max = 5
	}

	private SPGroupQuery m_query;

	private List<SPGroupInfo> m_rggi;

	private int m_igi;

	private int CountLimit = 5000;

	public virtual SPGroupInfo Current
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_rggi[m_igi];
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

	internal SPGroupInfoEnumerator(SPGroupQuery query)
	{
		m_query = query;
		m_rggi = new List<SPGroupInfo>();
		ResetPosition();
	}

	private bool NeedMore()
	{
		return m_igi >= m_rggi.Count;
	}

	private void FillBuffer()
	{
		int groupIdStart;
		if (m_rggi.Count == 0)
		{
			groupIdStart = m_query.GroupIdStart;
		}
		else
		{
			if (m_rggi.Count != CountLimit)
			{
				return;
			}
			SPGroupInfo sPGroupInfo = m_rggi[m_rggi.Count - 1];
			groupIdStart = sPGroupInfo.Id;
		}
		ClearBuffer();
		QueryContentDatabase(m_query.Site, groupIdStart);
	}

	private void QueryContentDatabase(SPSite site, int groupIdStart)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SecGetGroupInfo(site.ID, groupIdStart, CountLimit);
		using SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(sPSqlCommand);
		while (sqlDataReader.Read())
		{
			SPGroupInfo sPGroupInfo = new SPGroupInfo();
			sPGroupInfo.Id = sqlDataReader.GetInt32(0);
			sPGroupInfo.Name = sqlDataReader.GetString(1);
			sPGroupInfo.Description = (sqlDataReader.IsDBNull(2) ? string.Empty : sqlDataReader.GetString(2));
			sPGroupInfo.OwnerId = sqlDataReader.GetInt32(3);
			sPGroupInfo.OwnerIsUser = sqlDataReader.GetBoolean(4);
			m_rggi.Add(sPGroupInfo);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void Reset()
	{
		ResetPosition();
	}

	private void ClearBuffer()
	{
		m_rggi.Clear();
		m_igi = 0;
	}

	private void ResetPosition()
	{
		ClearBuffer();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual bool MoveNext()
	{
		m_igi++;
		if (NeedMore())
		{
			FillBuffer();
		}
		return !NeedMore();
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	void IDisposable.Dispose()
	{
	}
}
