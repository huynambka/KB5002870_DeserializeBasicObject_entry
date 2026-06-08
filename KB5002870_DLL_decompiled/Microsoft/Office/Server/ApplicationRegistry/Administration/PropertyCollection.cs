using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.Serialization;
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
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PropertyCollection : IEnumerable<Property>, IEnumerable
{
	internal const string SpGetPropertiesByMetadataObjectId = "proc_ar_GetPropertiesForMetadataObject";

	internal const string SpDeletePropertiesById = "proc_ar_DeletePropertiesById";

	internal const string SpAddOrInsertPropertyForMetadataObjectId = "proc_ar_AddOrInsertPropertyForMetadataObjectId";

	internal const string SpDeletePropertyForMetadataObjectId = "proc_ar_DeletePropertyForMetadataObjectId";

	private const string ColNameName = "Name";

	private const string ColNameValue = "Value";

	private MetadataObject metadataObject;

	private IList<Property> properties;

	internal PropertyCollection(MetadataObject metadataObject)
	{
		if (metadataObject == null)
		{
			throw new ArgumentNullException("metadataObject");
		}
		this.metadataObject = metadataObject;
		properties = new List<Property>();
	}

	public IEnumerator<Property> GetEnumerator()
	{
		EnsureProperties();
		return properties.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<Property>)this).GetEnumerator();
	}

	public void Clear()
	{
		FormDigestWrapper.ValidateFormDigest();
		if (metadataObject is AccessControlledMetadataObject accessControlledMetadataObject && !accessControlledMetadataObject.GetAccessControlList().AccessCheck(BdcRights.Edit))
		{
			throw new AccessDeniedException(accessControlledMetadataObject.GetAccessControlList(), accessControlledMetadataObject.GetType(), accessControlledMetadataObject.Name);
		}
		SqlCommand sqlCommand = new SqlCommand("proc_ar_DeletePropertiesById");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@MetadataObjectId ", metadataObject.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = "@ErrorCode";
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlParameter.Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		switch (num)
		{
		case -2:
			throw new MetadataObjectNotFoundException(metadataObject.GetType(), "Id=" + metadataObject.Id);
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), metadataObject.GetType());
		case 0:
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.MetadataObject), objectCache: true);
			break;
		}
	}

	public void Remove(string name)
	{
		FormDigestWrapper.ValidateFormDigest();
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8586), new object[1] { "Property" }), "name");
		}
		if (metadataObject is AccessControlledMetadataObject accessControlledMetadataObject && !accessControlledMetadataObject.GetAccessControlList().AccessCheck(BdcRights.Edit))
		{
			throw new AccessDeniedException(accessControlledMetadataObject.GetAccessControlList(), accessControlledMetadataObject.GetType(), accessControlledMetadataObject.Name);
		}
		SqlCommand sqlCommand = new SqlCommand("proc_ar_DeletePropertyForMetadataObjectId");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@MetadataObjectId ", metadataObject.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@Name", name);
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = "@ErrorCode";
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlParameter.Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		switch (num)
		{
		case -2:
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8735), new object[3] { name, metadataObject.Name, metadataObject.Id }));
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), metadataObject.GetType());
		case 0:
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.MetadataObject), objectCache: true);
			break;
		}
	}

	public void Add(string name, object value)
	{
		FormDigestWrapper.ValidateFormDigest();
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8586), new object[1] { "Property" }), "name");
		}
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		value = SqlVariantFormatter.ToSqlVariant(value);
		if (metadataObject is AccessControlledMetadataObject accessControlledMetadataObject && !accessControlledMetadataObject.GetAccessControlList().AccessCheck(BdcRights.Edit))
		{
			throw new AccessDeniedException(accessControlledMetadataObject.GetAccessControlList(), accessControlledMetadataObject.GetType(), accessControlledMetadataObject.Name);
		}
		SqlCommand sqlCommand = new SqlCommand("proc_ar_AddOrInsertPropertyForMetadataObjectId");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@Name", name);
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
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		switch (num)
		{
		case 0:
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925986411u, ULSCat.msoulscat_SPS_BusinessData, "Created property " + name + "=" + value);
			}
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.MetadataObject), objectCache: true);
			break;
		case -3:
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8589), new object[3] { 50, "Property", "MetadataObject" }), typeof(Property), 50);
		case -2:
			throw new MetadataObjectNotFoundException(metadataObject.GetType(), "Id=" + metadataObject.Id);
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), metadataObject.GetType());
		}
	}

	protected virtual void EnsureProperties()
	{
		properties.Clear();
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetPropertiesForMetadataObject");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@metadataObjectId", metadataObject.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@ErrorCode", SqlDbType.BigInt);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlParameter.Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				string text = (string)sqlDataReader["Name"];
				object sqlVariantParameterValue = sqlDataReader["Value"];
				try
				{
					sqlVariantParameterValue = SqlVariantFormatter.FromSqlVariant(sqlVariantParameterValue);
				}
				catch (SerializationException)
				{
					throw new InvalidMetadataPropertyException(text, metadataObject.Name, metadataObject.GetType());
				}
				properties.Add(new Property(text, sqlVariantParameterValue, metadataObject));
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		switch (num)
		{
		case 0:
			return;
		case -2:
			throw new MetadataObjectNotFoundException(metadataObject.GetType(), "Id=" + metadataObject.Id);
		}
		throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), metadataObject.GetType());
	}
}
