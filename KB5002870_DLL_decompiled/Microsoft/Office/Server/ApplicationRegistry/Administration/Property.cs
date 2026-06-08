using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Administration;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Property
{
	private KeyValuePair<string, object> property;

	private MetadataObject metadataObject;

	public string Name
	{
		get
		{
			return property.Key;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8586), new object[1] { "Property" }), "name");
			}
			if (value.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8587), new object[1] { "Property" }), "name");
			}
			SaveProperty(value, Value);
			property = new KeyValuePair<string, object>(value, Value);
		}
	}

	public object Value
	{
		get
		{
			return property.Value;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value is string && ((string)value).Length > 8000)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)9014), "value");
			}
			SaveProperty(Name, value);
			property = new KeyValuePair<string, object>(Name, value);
		}
	}

	public Type Type
	{
		get
		{
			if (Value != null)
			{
				return Value.GetType();
			}
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8781));
		}
	}

	public MetadataObject MetadataObject => metadataObject;

	internal Property(string name, object value, MetadataObject metadataObject)
	{
		property = new KeyValuePair<string, object>(name, value);
		if (metadataObject == null)
		{
			throw new ArgumentNullException("metadataObject");
		}
		this.metadataObject = metadataObject;
	}

	private void SaveProperty(string name, object value)
	{
		FormDigestWrapper.ValidateFormDigest();
		if (metadataObject is AccessControlledMetadataObject accessControlledMetadataObject && !accessControlledMetadataObject.GetAccessControlList().AccessCheck(BdcRights.Edit))
		{
			throw new AccessDeniedException(accessControlledMetadataObject.GetAccessControlList(), accessControlledMetadataObject.GetType(), accessControlledMetadataObject.Name);
		}
		value = SqlVariantFormatter.ToSqlVariant(value);
		SqlCommand sqlCommand = new SqlCommand("proc_ar_DeletePropertyForMetadataObjectId");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@MetadataObjectId ", metadataObject.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@Name", Name);
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = "@ErrorCode";
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlParameter.Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		sqlCommand = new SqlCommand("proc_ar_AddOrInsertPropertyForMetadataObjectId");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlParameter = new SqlParameter("@Name", name);
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@Value", value);
		sqlParameter.SqlDbType = SqlDbType.Variant;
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
		switch (num)
		{
		case 0:
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925986410u, ULSCat.msoulscat_SPS_BusinessData, "Created property " + name + "=" + value);
			}
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.MetadataObject), objectCache: true);
			break;
		case -3:
			throw new ExceededMetadataObjectLimitException(StringResourceManager.GetString((LocStringId)8778));
		case -2:
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8779), new object[1] { metadataObject.Id }));
		default:
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8780), new object[3] { num, name, value }));
		}
	}
}
