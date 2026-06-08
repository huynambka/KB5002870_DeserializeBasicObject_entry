using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Administration;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class LocalizedName
{
	private KeyValuePair<uint, string> localizedName;

	private MetadataObject metadataObject;

	public string Value
	{
		get
		{
			return localizedName.Value;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8586), new object[1] { "LocalizedName" }), "value");
			}
			if (value.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8587), new object[1] { "LocalizedName" }), "value");
			}
			SaveLocalizedName(Lcid, value);
			localizedName = new KeyValuePair<uint, string>(Lcid, value);
		}
	}

	public uint Lcid
	{
		get
		{
			return localizedName.Key;
		}
		set
		{
			SaveLocalizedName(value, Value);
			localizedName = new KeyValuePair<uint, string>(value, Value);
		}
	}

	public MetadataObject MetadataObject => metadataObject;

	internal LocalizedName(uint lcid, string localizedName, MetadataObject metadataObject)
	{
		this.localizedName = new KeyValuePair<uint, string>(lcid, localizedName);
		if (metadataObject == null)
		{
			throw new ArgumentNullException("metadataObject");
		}
		this.metadataObject = metadataObject;
	}

	private void SaveLocalizedName(uint lcid, string localizedName)
	{
		FormDigestWrapper.ValidateFormDigest();
		if (metadataObject is AccessControlledMetadataObject accessControlledMetadataObject && !accessControlledMetadataObject.GetAccessControlList().AccessCheck(BdcRights.Edit))
		{
			throw new AccessDeniedException(accessControlledMetadataObject.GetAccessControlList(), accessControlledMetadataObject.GetType(), accessControlledMetadataObject.Name);
		}
		SqlCommand sqlCommand = new SqlCommand("proc_ar_DeleteLocalizedNameForMetadataObjectByLCID");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@MetadataObjectId ", metadataObject.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@LCID", Lcid);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = "@ErrorCode";
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlParameter.Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		sqlCommand = new SqlCommand("proc_ar_AddOrInsertLocalizedNameForMetadataObjectId");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlParameter = new SqlParameter("@LocalizedName", localizedName);
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@LCID", lcid);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@MetadataObjectId ", metadataObject.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = "@ErrorCode";
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlParameter.Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		if (num != 0)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8775), num, localizedName, lcid, metadataObject.Id));
		}
	}
}
