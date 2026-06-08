using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPGroupMembershipInfoEnumerator : IEnumerator<SPGroupMembershipInfo>, IDisposable, IEnumerator
{
	private enum GroupMembershipInfoFields
	{
		Min = 0,
		GroupId = 0,
		Id = 1,
		SystemId = 2,
		Title = 3,
		Login = 4,
		Email = 5,
		Notes = 6,
		SiteAdmin = 7,
		DomainGroup = 8,
		Flags = 9,
		Max = 10
	}

	private SPGroupMembershipQuery m_query;

	private List<SPGroupMembershipInfo> m_rggmi;

	private int m_igmi;

	private int CountLimit = 5000;

	public virtual SPGroupMembershipInfo Current
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_rggmi[m_igmi];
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

	internal SPGroupMembershipInfoEnumerator(SPGroupMembershipQuery query)
	{
		m_query = query;
		m_rggmi = new List<SPGroupMembershipInfo>();
		ResetPosition();
	}

	private bool NeedMore()
	{
		return m_igmi >= m_rggmi.Count;
	}

	private void FillBuffer()
	{
		int groupIdStart;
		int memberIdStart;
		if (m_rggmi.Count == 0)
		{
			groupIdStart = m_query.GroupIdStart;
			memberIdStart = m_query.MemberIdStart;
		}
		else
		{
			if (m_rggmi.Count != CountLimit)
			{
				return;
			}
			SPGroupMembershipInfo sPGroupMembershipInfo = m_rggmi[m_rggmi.Count - 1];
			groupIdStart = sPGroupMembershipInfo.GroupId;
			memberIdStart = sPGroupMembershipInfo.Id;
		}
		ClearBuffer();
		QueryContentDatabase(m_query.Site, groupIdStart, memberIdStart);
	}

	private void QueryContentDatabase(SPSite site, int groupIdStart, int memberIdStart)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SecGetGroupMembershipInfo(site.ID, groupIdStart, memberIdStart, CountLimit);
		using SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(sPSqlCommand);
		while (sqlDataReader.Read())
		{
			SPGroupMembershipInfo sPGroupMembershipInfo = new SPGroupMembershipInfo();
			sPGroupMembershipInfo.GroupId = sqlDataReader.GetInt32(0);
			sPGroupMembershipInfo.Id = sqlDataReader.GetInt32(1);
			sPGroupMembershipInfo.Sid = (byte[])sqlDataReader[2];
			sPGroupMembershipInfo.Name = sqlDataReader.GetString(3);
			sPGroupMembershipInfo.LoginName = sqlDataReader.GetString(4);
			sPGroupMembershipInfo.Email = sqlDataReader.GetString(5);
			sPGroupMembershipInfo.Notes = sqlDataReader.GetString(6);
			sPGroupMembershipInfo.IsSiteAdmin = sqlDataReader.GetBoolean(7);
			sPGroupMembershipInfo.IsDomainGroup = sqlDataReader.GetBoolean(8);
			sPGroupMembershipInfo.Flags = sqlDataReader.GetInt32(9);
			sPGroupMembershipInfo.StrSid = SPUser.GetStringSidFromRawSid(sPGroupMembershipInfo.LoginName, sPGroupMembershipInfo.Sid);
			m_rggmi.Add(sPGroupMembershipInfo);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void Reset()
	{
		ResetPosition();
	}

	private void ClearBuffer()
	{
		m_rggmi.Clear();
		m_igmi = 0;
	}

	private void ResetPosition()
	{
		ClearBuffer();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual bool MoveNext()
	{
		m_igmi++;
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
