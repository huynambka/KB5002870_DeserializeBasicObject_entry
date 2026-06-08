using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.Administration;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Infrastructure;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class BdcAccessControlList : IAccessControlList, IEnumerable<IAccessControlEntry>, IEnumerable
{
	private const string SpGetAccessControlEntriesForMetadataObject = "proc_ar_GetAccessControlEntriesForMetadataObject";

	private const string SpSetAccessControlEntryForMetadataObject = "proc_ar_SetAccessControlEntryForMetadataObject";

	private const string SpClearAccessControlEntriesForMetadataObject = "proc_ar_ClearAccessControlEntriesForMetadataObject";

	private const string ColNameUserOrGroup = "IdentityName";

	private const string ColNameDisplayName = "DisplayName";

	private const string ColNameRights = "Rights";

	private const string ColNameRawSid = "RawSid";

	private const int ObjectNotFound = -2;

	private static SecurityPermission securityPermission;

	private static EnvironmentPermission envPermission;

	private static PermissionSet accessCheckCasPerms;

	private IList<IAccessControlEntry> aces;

	private SPAcl<BdcRights> wssAcl;

	private object syncRoot = new object();

	internal BdcRights AnonymousRights
	{
		get
		{
			return wssAcl.AnonymousPermissionMask;
		}
		set
		{
			wssAcl.AnonymousPermissionMask = value;
		}
	}

	static BdcAccessControlList()
	{
		securityPermission = new SecurityPermission(SecurityPermissionFlag.ControlPrincipal);
		envPermission = new EnvironmentPermission(PermissionState.Unrestricted);
		accessCheckCasPerms = new PermissionSet(PermissionState.None);
		accessCheckCasPerms.AddPermission(envPermission);
		accessCheckCasPerms.AddPermission(securityPermission);
	}

	public BdcAccessControlList()
	{
		wssAcl = new SPAcl<BdcRights>();
	}

	internal BdcAccessControlList(uint metadataObjectId, SqlSession sqlSession)
	{
		if (metadataObjectId == 0)
		{
			throw new ArgumentOutOfRangeException("metadataObjectId");
		}
		if (sqlSession == null)
		{
			throw new ArgumentNullException("sqlSession");
		}
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetAccessControlEntriesForMetadataObject")
		{
			CommandType = CommandType.StoredProcedure
		};
		SqlParameter value = new SqlParameter("@MetadataObjectId", metadataObjectId)
		{
			SqlDbType = SqlDbType.Int
		};
		sqlCommand.Parameters.Add(value);
		value = new SqlParameter
		{
			ParameterName = "@ErrorCode",
			SqlDbType = SqlDbType.Int,
			Direction = ParameterDirection.Output
		};
		sqlCommand.Parameters.Add(value);
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925986422u, ULSCat.msoulscat_SPS_BusinessData, "Constructing WSS ACL");
			}
			wssAcl = new SPAcl<BdcRights>();
			while (sqlDataReader.Read())
			{
				if ((long)sqlDataReader["Rights"] < 0)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8613)));
				}
				string text = (string)sqlDataReader["IdentityName"];
				string text2 = (string)sqlDataReader["DisplayName"];
				byte[] array = ((sqlDataReader["RawSid"] != DBNull.Value) ? ((byte[])sqlDataReader["RawSid"]) : null);
				ulong num = Convert.ToUInt64((long)sqlDataReader["Rights"]);
				if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925986423u, ULSCat.msoulscat_SPS_BusinessData, "Constructing WSS ACE with Identity '" + (string)sqlDataReader["IdentityName"] + "' and Rights '" + ((BdcRights)num).ToString() + "'");
				}
				wssAcl.Add(text, text2, array, (BdcRights)num, BdcRights.None);
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
		int num2 = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		if (num2 == -2)
		{
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8994), new object[1] { metadataObjectId }), null, "Id=" + metadataObjectId);
		}
	}

	internal void SaveAs(uint metadataObjectId, SqlSession sqlSession)
	{
		if (metadataObjectId == 0)
		{
			throw new ArgumentOutOfRangeException("metadataObjectId");
		}
		if (sqlSession == null)
		{
			throw new ArgumentNullException("sqlSession");
		}
		bool flag = false;
		foreach (SPAce<BdcRights> item in wssAcl)
		{
			if ((item.GrantRightsMask & BdcRights.SetPermissions) == BdcRights.SetPermissions)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8612)));
		}
		SqlCommand sqlCommand = new SqlCommand("proc_ar_ClearAccessControlEntriesForMetadataObject");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@MetadataObjectId", metadataObjectId);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlSession.ExecuteNonQuery(sqlCommand);
		sqlCommand = new SqlCommand("proc_ar_SetAccessControlEntryForMetadataObject");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlParameter = new SqlParameter("@MetadataObjectId", metadataObjectId);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter();
		sqlParameter2.ParameterName = "@IdentityName";
		sqlParameter2.SqlDbType = SqlDbType.NVarChar;
		sqlCommand.Parameters.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter();
		sqlParameter3.ParameterName = "@DisplayName";
		sqlParameter3.SqlDbType = SqlDbType.NVarChar;
		sqlCommand.Parameters.Add(sqlParameter3);
		SqlParameter sqlParameter4 = new SqlParameter();
		sqlParameter4.ParameterName = "@RawSid";
		sqlParameter4.SqlDbType = SqlDbType.VarBinary;
		sqlCommand.Parameters.Add(sqlParameter4);
		SqlParameter sqlParameter5 = new SqlParameter();
		sqlParameter5.ParameterName = "@Rights";
		sqlParameter5.SqlDbType = SqlDbType.BigInt;
		sqlCommand.Parameters.Add(sqlParameter5);
		foreach (SPAce<BdcRights> item2 in wssAcl)
		{
			sqlParameter2.Value = item2.PrincipalName;
			sqlParameter3.Value = item2.DisplayName;
			if (item2.RawSid != null)
			{
				sqlParameter4.Value = item2.RawSid;
			}
			else
			{
				sqlParameter4.Value = DBNull.Value;
			}
			sqlParameter5.Value = checked((long)item2.GrantRightsMask);
			sqlSession.ExecuteNonQuery(sqlCommand);
		}
	}

	public void Add(IAccessControlEntry ace)
	{
		if (ace == null)
		{
			throw new ArgumentNullException("ace");
		}
		if (ace is IndividualAccessControlEntry)
		{
			if (PortalLog.ShouldLog(PortalLogLevel.Verbose, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925986424u, ULSCat.msoulscat_SPS_BusinessData, "Adding WSS ACE with Identity '" + ace.IdentityName + "' and Rights '" + ace.Rights.ToString() + "'");
			}
			wssAcl.Add(ace.IdentityName, ace.Rights, BdcRights.None);
			aces = null;
			return;
		}
		throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8611)), "ace");
	}

	public void Clear()
	{
		wssAcl.Clear();
		aces = null;
	}

	public IAccessControlList Clone()
	{
		BdcAccessControlList bdcAccessControlList = new BdcAccessControlList();
		SPAcl<BdcRights> val = new SPAcl<BdcRights>();
		foreach (SPAce<BdcRights> item in wssAcl)
		{
			val.Add(item.PrincipalName, item.GrantRightsMask, item.DenyRightsMask);
		}
		bdcAccessControlList.wssAcl = val;
		return bdcAccessControlList;
	}

	public IEnumerator<IAccessControlEntry> GetEnumerator()
	{
		if (aces == null)
		{
			lock (syncRoot)
			{
				if (aces == null)
				{
					aces = new List<IAccessControlEntry>();
					foreach (SPAce<BdcRights> item in wssAcl)
					{
						if (item.IsWindowsAuthenticationMode)
						{
							aces.Add(new WindowsAccessControlEntry(item.PrincipalName, item.DisplayName, item.GrantRightsMask));
						}
						else
						{
							aces.Add(new IndividualAccessControlEntry(item.PrincipalName, item.DisplayName, item.GrantRightsMask));
						}
					}
				}
			}
		}
		return aces.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<IAccessControlEntry>)this).GetEnumerator();
	}

	public bool AccessCheck(BdcRights rights)
	{
		bool flag = false;
		accessCheckCasPerms.Assert();
		try
		{
			return wssAcl.DoesUserHavePermissions(rights);
		}
		finally
		{
			CodeAccessPermission.RevertAssert();
		}
	}
}
