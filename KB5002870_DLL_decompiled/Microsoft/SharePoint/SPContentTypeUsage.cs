using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPContentTypeUsage
{
	private string m_strUrl;

	private bool m_bIsUrlToList;

	private SPContentTypeId m_ctid;

	public SPContentTypeId Id => m_ctid;

	public string Url => m_strUrl;

	public bool IsUrlToList => m_bIsUrlToList;

	private SPContentTypeUsage()
	{
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InterfaceType)]
	[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	public static IList<SPContentTypeUsage> GetUsages(SPContentType contentType)
	{
		SPWeb web = contentType.Web;
		List<SPContentTypeUsage> list = new List<SPContentTypeUsage>();
		SPSite site = web.Site;
		SPContentTypeId id = contentType.Id;
		if (contentType.List != null)
		{
			SPContentTypeUsage sPContentTypeUsage = new SPContentTypeUsage();
			sPContentTypeUsage.m_ctid = contentType.Id;
			sPContentTypeUsage.m_bIsUrlToList = true;
			sPContentTypeUsage.m_strUrl = contentType.List.RootFolder.ServerRelativeUrl;
			list.Add(sPContentTypeUsage);
		}
		else
		{
			using SPSqlCommand sPSqlCommand = new SPSqlCommand();
			sPSqlCommand.SetStoredProcedure("proc_ListContentTypeInUse");
			sPSqlCommand.Parameters.AddWithValue("@SiteId", site.ID);
			sPSqlCommand.Parameters.AddWithValue("@ContentTypeId", id.ToByteArray());
			using SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(sPSqlCommand);
			while (sqlDataReader.Read())
			{
				SPContentTypeUsage sPContentTypeUsage2 = new SPContentTypeUsage();
				sPContentTypeUsage2.m_ctid = new SPContentTypeId(sqlDataReader[0] as byte[]);
				sPContentTypeUsage2.m_bIsUrlToList = false;
				sPContentTypeUsage2.m_strUrl = "/" + (sqlDataReader[1] as string);
				list.Add(sPContentTypeUsage2);
			}
			if (sqlDataReader.NextResult())
			{
				while (sqlDataReader.Read())
				{
					SPContentTypeUsage sPContentTypeUsage3 = new SPContentTypeUsage();
					sPContentTypeUsage3.m_ctid = new SPContentTypeId(sqlDataReader[0] as byte[]);
					sPContentTypeUsage3.m_bIsUrlToList = true;
					sPContentTypeUsage3.m_strUrl = "/" + (sqlDataReader[1] as string);
					list.Add(sPContentTypeUsage3);
				}
			}
		}
		return list;
	}
}
