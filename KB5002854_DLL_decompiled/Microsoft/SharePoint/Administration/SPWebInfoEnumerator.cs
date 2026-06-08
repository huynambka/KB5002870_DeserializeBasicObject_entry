using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPWebInfoEnumerator : IEnumerator<SPWebInfo>, IDisposable, IEnumerator
{
	private enum WebInfoFields
	{
		Min = 0,
		Id = 0,
		SiteId = 1,
		FullUrl = 2,
		Title = 3,
		Description = 4,
		Language = 5,
		ParentWebId = 6,
		TimeCreated = 7,
		DayLastAccessed = 8,
		WebTemplate = 9,
		MasterUrl = 10,
		CustomMasterUrl = 11,
		ProvisionConfig = 12,
		UIVersion = 13,
		Flags = 14,
		AppInstanceId = 15,
		AllowMUI = 16,
		AlternateMUICultures = 17,
		OverwriteMUICultures = 18,
		ThemeDefinition = 19,
		AlternateCssUrl = 20,
		CustomizedCss = 21,
		CustomJavaScriptFileUrl = 22,
		AlternateHeaderUrl = 23,
		SiteLogoUrl = 24,
		Max = 25
	}

	private const int CountLimit = 5000;

	private SPWebQuery m_query;

	private List<SPWebInfo> m_rgwi;

	private int m_iwi;

	public virtual SPWebInfo Current
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_rgwi[m_iwi];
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

	internal SPWebInfoEnumerator(SPWebQuery query)
	{
		m_query = query;
		m_rgwi = new List<SPWebInfo>();
		ResetPosition();
	}

	private bool NeedMore()
	{
		return m_iwi >= m_rgwi.Count;
	}

	private void FillBuffer()
	{
		Guid siteIdStart;
		Guid webIdStart;
		if (m_rgwi.Count == 0)
		{
			siteIdStart = m_query.SiteIdStart;
			webIdStart = m_query.WebIdStart;
		}
		else
		{
			SPWebInfo sPWebInfo = m_rgwi[m_rgwi.Count - 1];
			siteIdStart = sPWebInfo.SiteId;
			webIdStart = sPWebInfo.Id;
		}
		ClearBuffer();
		QueryContentDatabase(m_query.ContentDatabase, siteIdStart, webIdStart);
	}

	private void QueryContentDatabase(SPContentDatabase db, Guid siteIdStart, Guid webIdStart)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetWebInfo(siteIdStart, webIdStart, 5000);
		using SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sPSqlCommand);
		bool supportsMUIDataInSPWebInfo = db.SupportsMUIDataInSPWebInfo;
		while (sqlDataReader.Read())
		{
			Guid guid = sqlDataReader.GetGuid(0);
			Guid guid2 = sqlDataReader.GetGuid(1);
			string url = sqlDataReader.GetString(2);
			string title = (sqlDataReader.IsDBNull(3) ? string.Empty : sqlDataReader.GetString(3));
			string description = (sqlDataReader.IsDBNull(4) ? string.Empty : sqlDataReader.GetString(4));
			uint @int = (uint)sqlDataReader.GetInt32(5);
			Guid parentWebId = (sqlDataReader.IsDBNull(6) ? Guid.Empty : sqlDataReader.GetGuid(6));
			DateTime dateTime = sqlDataReader.GetDateTime(7);
			short int2 = sqlDataReader.GetInt16(8);
			int int3 = sqlDataReader.GetInt32(9);
			string masterUrl = (sqlDataReader.IsDBNull(10) ? string.Empty : sqlDataReader.GetString(10));
			string customMasterUrl = (sqlDataReader.IsDBNull(11) ? string.Empty : sqlDataReader.GetString(11));
			short int4 = sqlDataReader.GetInt16(12);
			byte uiVersion = sqlDataReader.GetByte(13);
			int int5 = sqlDataReader.GetInt32(14);
			Guid appInstanceId = (sqlDataReader.IsDBNull(15) ? Guid.Empty : sqlDataReader.GetGuid(15));
			bool allowMUI;
			string alternateMUICultures;
			bool overwriteMUICultures;
			if (supportsMUIDataInSPWebInfo)
			{
				allowMUI = sqlDataReader.GetBoolean(16);
				alternateMUICultures = (sqlDataReader.IsDBNull(17) ? string.Empty : sqlDataReader.GetString(17));
				overwriteMUICultures = sqlDataReader.GetBoolean(18);
			}
			else
			{
				allowMUI = false;
				alternateMUICultures = "0000";
				overwriteMUICultures = false;
			}
			string themeDefinition = string.Empty;
			string alternateCssUrl = string.Empty;
			string customizedCss = string.Empty;
			string customJavaScriptFileUrl = string.Empty;
			string alternateHeaderUrl = string.Empty;
			string siteLogoUrl = string.Empty;
			if (db.SupportsThemingInSPWebInfo)
			{
				themeDefinition = (sqlDataReader.IsDBNull(19) ? string.Empty : sqlDataReader.GetString(19));
				alternateCssUrl = (sqlDataReader.IsDBNull(20) ? string.Empty : sqlDataReader.GetString(20));
				customizedCss = (sqlDataReader.IsDBNull(21) ? string.Empty : sqlDataReader.GetString(21));
				customJavaScriptFileUrl = (sqlDataReader.IsDBNull(22) ? string.Empty : sqlDataReader.GetString(22));
				alternateHeaderUrl = (sqlDataReader.IsDBNull(23) ? string.Empty : sqlDataReader.GetString(23));
				siteLogoUrl = (sqlDataReader.IsDBNull(24) ? string.Empty : sqlDataReader.GetString(24));
			}
			SPWebInfo item = new SPWebInfo(title, url, guid, @int, description, int3, int4, "", uiVersion, int5, masterUrl, customMasterUrl, appInstanceId, guid2, parentWebId, dateTime, int2, allowMUI, alternateMUICultures, overwriteMUICultures, themeDefinition, alternateCssUrl, customizedCss, customJavaScriptFileUrl, alternateHeaderUrl, siteLogoUrl);
			m_rgwi.Add(item);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void Reset()
	{
		ResetPosition();
	}

	private void ClearBuffer()
	{
		m_rgwi.Clear();
		m_iwi = 0;
	}

	private void ResetPosition()
	{
		ClearBuffer();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual bool MoveNext()
	{
		m_iwi++;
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
