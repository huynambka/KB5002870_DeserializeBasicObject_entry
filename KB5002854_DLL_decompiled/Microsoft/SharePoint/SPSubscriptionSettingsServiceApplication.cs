using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Principal;
using System.ServiceModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[Guid("8FA9848B-0D86-4346-B2B5-2E11521FAF61")]
[IisWebServiceApplicationBackupBehavior]
internal sealed class SPSubscriptionSettingsServiceApplication : SPIisWebServiceApplication, ISubscriptionSettingsServiceApplication
{
	[Persisted]
	private SPSubscriptionSettingsDatabase m_database;

	public override string TypeName => SPResource.GetString("SubscriptionSettingsServiceApplicationTypeName");

	public override Guid ApplicationClassId => new Guid("34E1ED51-EE5B-4d0c-ADAC-7391B7D82C43");

	public override Version ApplicationVersion => new Version("1.0.0.0");

	protected override string DefaultEndpointName => "http";

	protected override string InstallPath => SPUtility.GetCurrentGenericSetupPath("WebServices\\SubscriptionSettings");

	protected override string VirtualPath => "SubscriptionSettings.svc";

	internal SPSubscriptionSettingsDatabase Database
	{
		get
		{
			return m_database;
		}
		set
		{
			m_database = value;
		}
	}

	public SPSubscriptionSettingsServiceApplication()
	{
	}

	private SPSubscriptionSettingsServiceApplication(string name, SPSubscriptionSettingsService service, SPSubscriptionSettingsDatabase database, SPIisWebServiceApplicationPool applicationPool)
		: base(name, service, applicationPool)
	{
		if (null == database)
		{
			throw new ArgumentNullException("database");
		}
		m_database = database;
		Status = SPObjectStatus.Offline;
	}

	public override void Provision()
	{
		Status = SPObjectStatus.Provisioning;
		Update();
		m_database.Provision();
		m_database.GrantOwnerAccessToDatabaseAccount();
		base.Provision();
		Status = SPObjectStatus.Online;
		Update();
	}

	public override void Unprovision(bool deleteData)
	{
		Status = SPObjectStatus.Unprovisioning;
		Update();
		base.Unprovision(deleteData);
		if (deleteData)
		{
			m_database.Unprovision();
		}
		Status = SPObjectStatus.Disabled;
		Update();
	}

	public override void Delete()
	{
		base.Delete();
		m_database.Delete();
	}

	protected override void OnProcessIdentityChanged(SecurityIdentifier processSecurityIdentifier)
	{
		m_database.EnsureApplicationPoolAccess(processSecurityIdentifier);
		base.OnProcessIdentityChanged(processSecurityIdentifier);
	}

	private static void ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType faultType)
	{
		ThrowDeclaredFault(faultType, string.Empty);
	}

	internal static void ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType faultType, string message)
	{
		SPSubscriptionSettingsActionFault detail = new SPSubscriptionSettingsActionFault(faultType, message);
		throw new FaultException<SPSubscriptionSettingsActionFault>(detail);
	}

	public SPSubscriptionSettingsPropertySetResult GetPropertySet(Guid propertySetId, Guid typeId)
	{
		SPSubscriptionSettingsPropertySetResult result = null;
		if (Guid.Empty == propertySetId)
		{
			ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentOutOfRangeException, "propertySetId");
		}
		if (Guid.Empty == typeId)
		{
			ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentOutOfRangeException, "typeId");
		}
		using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.GetPropertySet"))
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetPropertySet");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.ReturnValue;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@PropertySetId", SqlDbType.UniqueIdentifier);
			sqlParameter2.Value = propertySetId;
			SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@TypeId", SqlDbType.UniqueIdentifier);
			sqlParameter3.Value = typeId;
			SqlParameter sqlParameter4 = sqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier);
			sqlParameter4.Value = ULS.CorrelationGet();
			using SqlDataReader sqlDataReader = m_database.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
			result = ((!sqlDataReader.Read()) ? new SPSubscriptionSettingsPropertySetResult() : new SPSubscriptionSettingsPropertySetResult(exists: true, propertySetId, sqlDataReader.GetInt64(0), sqlDataReader.GetString(1)));
		}
		return result;
	}

	public SPSubscriptionSettingsPropertySetInfo SetPropertySet(SPSubscriptionSettingsPropertySet propertySet)
	{
		SPSubscriptionSettingsPropertySetInfo sPSubscriptionSettingsPropertySetInfo = null;
		if (propertySet == null)
		{
			ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentNullException, "propertySet");
		}
		Guid guid = propertySet.PropertySetId;
		if (Guid.Empty == guid)
		{
			guid = Guid.NewGuid();
		}
		using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.SetPropertySet"))
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_PutPropertySet");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.ReturnValue;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@PropertySetId", SqlDbType.UniqueIdentifier);
			sqlParameter2.Value = guid;
			SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@TypeId", SqlDbType.UniqueIdentifier);
			sqlParameter3.Value = propertySet.TypeId;
			SqlParameter sqlParameter4 = sqlCommand.Parameters.Add("@Version", SqlDbType.BigInt);
			if (0 == propertySet.Version)
			{
				sqlParameter4.Value = DBNull.Value;
			}
			else
			{
				sqlParameter4.Value = propertySet.Version;
			}
			SqlParameter sqlParameter5 = sqlCommand.Parameters.Add("@Xml", SqlDbType.Xml);
			sqlParameter5.Value = propertySet.Xml;
			SqlParameter sqlParameter6 = sqlCommand.Parameters.Add("@NewVersion", SqlDbType.BigInt);
			sqlParameter6.Direction = ParameterDirection.Output;
			SqlParameter sqlParameter7 = sqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier);
			sqlParameter7.Value = ULS.CorrelationGet();
			m_database.SqlSession.ExecuteNonQuery(sqlCommand);
			switch ((int)sqlParameter.Value)
			{
			case 1:
				ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPDeletedConcurrencyException);
				break;
			case 3:
				ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPUpdatedConcurrencyException);
				break;
			default:
				ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPDatabaseException, SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_PutPropertySet", (int)sqlParameter.Value));
				break;
			case 0:
				break;
			}
			return new SPSubscriptionSettingsPropertySetInfo(guid, (long)sqlParameter6.Value);
		}
	}

	public void DeletePropertySet(Guid propertySetId, Guid typeId, long version)
	{
		if (Guid.Empty == propertySetId)
		{
			ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentOutOfRangeException, "propertySetId");
		}
		if (Guid.Empty == typeId)
		{
			ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentOutOfRangeException, "typeId");
		}
		using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.DeletePropertySet"))
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_DropPropertySet");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.ReturnValue;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@PropertySetId", SqlDbType.UniqueIdentifier);
			sqlParameter2.Value = propertySetId;
			SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@TypeId", SqlDbType.UniqueIdentifier);
			sqlParameter3.Value = typeId;
			SqlParameter sqlParameter4 = sqlCommand.Parameters.Add("@Version", SqlDbType.BigInt);
			sqlParameter4.Value = version;
			SqlParameter sqlParameter5 = sqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier);
			sqlParameter5.Value = ULS.CorrelationGet();
			m_database.SqlSession.ExecuteNonQuery(sqlCommand);
			switch ((int)sqlParameter.Value)
			{
			case 2:
				ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPUpdatedConcurrencyException);
				return;
			case 3:
				ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPDeletedConcurrencyException);
				return;
			case 0:
				return;
			}
			ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPDatabaseException, SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_DropPropertySet", (int)sqlParameter.Value));
		}
	}

	public List<Guid> GetPropertySetIds(Guid typeId)
	{
		if (Guid.Empty == typeId)
		{
			ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentOutOfRangeException, "typeId");
		}
		List<Guid> list = new List<Guid>();
		using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.GetPropertySetIds"))
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetPropertySetIdsByType");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.ReturnValue;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@TypeId", SqlDbType.UniqueIdentifier);
			sqlParameter2.Value = typeId;
			SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier);
			sqlParameter3.Value = ULS.CorrelationGet();
			using (SqlDataReader sqlDataReader = m_database.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
			{
				while (sqlDataReader.Read())
				{
					list.Add(sqlDataReader.GetGuid(0));
				}
			}
			if ((int)sqlParameter.Value != 0)
			{
				ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPDatabaseException, SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_GetPropertySetsByType", (int)sqlParameter.Value));
			}
		}
		return list;
	}

	public Guid GetMapping(Guid subscriptionId, Guid typeId)
	{
		Guid result = Guid.Empty;
		if (Guid.Empty == subscriptionId)
		{
			throw new ArgumentOutOfRangeException("subscriptionId");
		}
		if (Guid.Empty == typeId)
		{
			throw new ArgumentOutOfRangeException("typeId");
		}
		using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.GetMapping"))
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetSubscriptionPropertySetId");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.ReturnValue;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier);
			sqlParameter2.Value = subscriptionId;
			SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@TypeId", SqlDbType.UniqueIdentifier);
			sqlParameter3.Value = typeId;
			SqlParameter sqlParameter4 = sqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier);
			sqlParameter4.Value = ULS.CorrelationGet();
			using SqlDataReader sqlDataReader = m_database.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
			if (sqlDataReader.Read())
			{
				result = sqlDataReader.GetGuid(0);
			}
		}
		return result;
	}

	public void SetMapping(Guid subscriptionId, Guid typeId, Guid propertySetId)
	{
		if (Guid.Empty == subscriptionId)
		{
			ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentOutOfRangeException, "subscriptionId");
		}
		if (Guid.Empty == typeId)
		{
			ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentOutOfRangeException, "typeId");
		}
		if (Guid.Empty == propertySetId)
		{
			ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentOutOfRangeException, "propertySetId");
		}
		using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.SetMapping"))
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_SetSubscriptionMapping");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.ReturnValue;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier);
			sqlParameter2.Value = subscriptionId;
			SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@TypeId", SqlDbType.UniqueIdentifier);
			sqlParameter3.Value = typeId;
			SqlParameter sqlParameter4 = sqlCommand.Parameters.Add("@PropertySetId", SqlDbType.UniqueIdentifier);
			sqlParameter4.Value = propertySetId;
			SqlParameter sqlParameter5 = sqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier);
			sqlParameter5.Value = ULS.CorrelationGet();
			m_database.SqlSession.ExecuteNonQuery(sqlCommand);
			if ((int)sqlParameter.Value != 0)
			{
				ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPDatabaseException, SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_SetSubscriptionMapping", (int)sqlParameter.Value));
			}
		}
	}

	public void DeleteMapping(Guid subscriptionId, Guid typeId)
	{
		if (Guid.Empty == subscriptionId)
		{
			ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentOutOfRangeException, "subscriptionId");
		}
		if (Guid.Empty == typeId)
		{
			ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentOutOfRangeException, "typeId");
		}
		using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.DeleteMapping"))
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_DropSubscriptionMapping");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.ReturnValue;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier);
			sqlParameter2.Value = subscriptionId;
			SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@TypeId", SqlDbType.UniqueIdentifier);
			sqlParameter3.Value = typeId;
			SqlParameter sqlParameter4 = sqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier);
			sqlParameter4.Value = ULS.CorrelationGet();
			m_database.SqlSession.ExecuteNonQuery(sqlCommand);
			if ((int)sqlParameter.Value != 0)
			{
				ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPDatabaseException, SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_DropSubscriptionMapping", (int)sqlParameter.Value));
			}
		}
	}

	public List<Guid> GetStoredSiteSubscriptions()
	{
		List<Guid> list = new List<Guid>();
		using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.GetStoredSiteSubscriptions"))
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetSiteSubscriptions");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.ReturnValue;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier);
			sqlParameter2.Value = ULS.CorrelationGet();
			using (SqlDataReader sqlDataReader = m_database.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
			{
				while (sqlDataReader.Read())
				{
					list.Add((Guid)sqlDataReader["SubscriptionId"]);
				}
			}
			if ((int)sqlParameter.Value != 0)
			{
				ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPDatabaseException, SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_GetSiteSubscriptions", (int)sqlParameter.Value));
			}
		}
		return list;
	}

	public SPSubscriptionSettingsPropertySetResult GetSubscriptionPropertySet(Guid subscriptionId, Guid typeId)
	{
		SPSubscriptionSettingsPropertySetResult result = null;
		using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.GetSubscriptionPropertySet"))
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetSubscriptionPropertySet");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.ReturnValue;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier);
			sqlParameter2.Value = subscriptionId;
			SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@TypeId", SqlDbType.UniqueIdentifier);
			sqlParameter3.Value = typeId;
			SqlParameter sqlParameter4 = sqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier);
			sqlParameter4.Value = ULS.CorrelationGet();
			using SqlDataReader sqlDataReader = m_database.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection);
			result = ((!sqlDataReader.Read()) ? new SPSubscriptionSettingsPropertySetResult() : new SPSubscriptionSettingsPropertySetResult(exists: true, sqlDataReader.GetGuid(2), sqlDataReader.GetInt64(0), sqlDataReader.GetString(1)));
		}
		return result;
	}

	public SPSubscriptionSettingsPropertySetInfo SetSubscriptionPropertySet(Guid subscriptionId, SPSubscriptionSettingsPropertySet propertySet)
	{
		if (Guid.Empty == subscriptionId)
		{
			ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentOutOfRangeException, "subscriptionId");
		}
		if (propertySet == null)
		{
			ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentNullException, "propertySet");
		}
		SPSubscriptionSettingsPropertySetInfo sPSubscriptionSettingsPropertySetInfo = null;
		Guid guid = Guid.NewGuid();
		using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.SetSubscriptionPropertySet"))
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_SetSubscriptionPropertySet");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.ReturnValue;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier);
			sqlParameter2.Value = subscriptionId;
			SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@TypeId", SqlDbType.UniqueIdentifier);
			sqlParameter3.Value = propertySet.TypeId;
			SqlParameter sqlParameter4 = sqlCommand.Parameters.Add("@PropertySetId", SqlDbType.UniqueIdentifier);
			sqlParameter4.Value = guid;
			SqlParameter sqlParameter5 = sqlCommand.Parameters.Add("@Xml", SqlDbType.Xml);
			sqlParameter5.Value = propertySet.Xml;
			SqlParameter sqlParameter6 = sqlCommand.Parameters.Add("@NewVersion", SqlDbType.BigInt);
			sqlParameter6.Direction = ParameterDirection.Output;
			SqlParameter sqlParameter7 = sqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier);
			sqlParameter7.Value = ULS.CorrelationGet();
			m_database.SqlSession.ExecuteNonQuery(sqlCommand);
			if ((int)sqlParameter.Value != 0)
			{
				ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPDatabaseException, SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_SetSubscriptionPropertySet", (int)sqlParameter.Value));
			}
			return new SPSubscriptionSettingsPropertySetInfo(guid, (long)sqlParameter6.Value);
		}
	}

	public SPSubscriptionMetadata GetSubscriptionMetadata(Guid subscriptionId)
	{
		string name = null;
		SPSubscriptionMetadata result = null;
		bool flag = false;
		using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.GetSubscriptionMetadata"))
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetSubscriptionMetadata");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.ReturnValue;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier);
			sqlParameter2.Value = subscriptionId;
			using (SqlDataReader sqlDataReader = m_database.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
			{
				if (sqlDataReader.Read())
				{
					name = sqlDataReader.GetString(0);
				}
			}
			switch ((int)sqlParameter.Value)
			{
			case 0:
				flag = true;
				break;
			case 2:
				flag = false;
				break;
			default:
				ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPDatabaseException, SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_GetSubscriptionMetadata", (int)sqlParameter.Value));
				break;
			}
			if (flag)
			{
				result = new SPSubscriptionMetadata(name, subscriptionId);
			}
		}
		return result;
	}

	public void PutSubscriptionMetadata(SPSubscriptionMetadata metadata)
	{
		if (string.IsNullOrEmpty(metadata.Name))
		{
			ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPException, SPResource.GetString("SPSiteSubscriptionNameInvalid", 48.ToString(CultureInfo.InvariantCulture)));
		}
		using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.PutSubscriptionMetadata"))
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_PutSubscriptionMetadata");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.ReturnValue;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier);
			sqlParameter2.Value = metadata.SubscriptionId;
			SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar);
			sqlParameter3.Value = metadata.Name;
			m_database.SqlSession.ExecuteNonQuery(sqlCommand);
			switch ((int)sqlParameter.Value)
			{
			case 80:
				ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPException, SPResource.GetString("SPSiteSubscriptionMetadataAlreadyExists", metadata.SubscriptionId.ToString(), metadata.Name));
				break;
			default:
				ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPDatabaseException, SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_PutSubscriptionMetadata", (int)sqlParameter.Value));
				break;
			case 0:
				break;
			}
		}
	}

	public string GetSubscriptionNextAppSiteDomainId(Guid subscriptionId, uint numberOfAppSiteDomainIds)
	{
		string text = null;
		int num = 0;
		RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
		while (num < numberOfAppSiteDomainIds)
		{
			byte[] array = new byte[3];
			rNGCryptoServiceProvider.GetBytes(array);
			string text2 = BitConverter.ToString(array, 0, 3);
			text2 = text2.Replace("-", string.Empty);
			ULS.SendTraceTag(2487067u, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Medium, "Generated next app site domain id {0} for site subscription id {1}.", text2, subscriptionId);
			if (text == null)
			{
				text = text2;
			}
			else
			{
				if (-1 != text.IndexOf(text2, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(2487069u, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Medium, "The generated next app site domain id {0} for site subscription id {1} has been duplicated so will try to generate another random one.", text2, subscriptionId);
					continue;
				}
				text = text + "," + text2;
				ULS.SendTraceTag(2487068u, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Medium, "Concatenated generated next app site domain id {0} for site subscription id {1}.", text2, subscriptionId);
			}
			num++;
		}
		ULS.SendTraceTag(2487070u, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Medium, "The generated next app site domain id(s) for site subscription Id {0} are {1}.", subscriptionId, text);
		return text;
	}

	public void DeleteSubscriptionMetadata(Guid subscriptionId)
	{
		using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.DeleteSubscriptionMetadata"))
		{
			using SqlCommand sqlCommand = new SqlCommand("dbo.proc_DeleteSubscriptionMetadata");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.ReturnValue;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier);
			sqlParameter2.Value = subscriptionId;
			m_database.SqlSession.ExecuteNonQuery(sqlCommand);
			switch ((int)sqlParameter.Value)
			{
			case 2:
				ULS.SendTraceTag(1413964u, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Medium, "Site subscription Id {0} could not be found and thus was not deleted. This will not be treated as an error.", subscriptionId);
				break;
			default:
				ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPDatabaseException, SPResource.GetString("InvalidStoredProcedureReturnValue", "proc_DeleteSubscriptionMetadata", (int)sqlParameter.Value));
				break;
			case 0:
				break;
			}
		}
	}

	internal static SPSubscriptionSettingsServiceApplication Create(string name, SPSubscriptionSettingsService service, SPSubscriptionSettingsDatabase database, SPIisWebServiceApplicationPool applicationPool)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (null == service)
		{
			throw new ArgumentNullException("service");
		}
		if (null == database)
		{
			throw new ArgumentNullException("database");
		}
		if (null == applicationPool)
		{
			throw new ArgumentNullException("applicationPool");
		}
		SPSubscriptionSettingsServiceApplication sPSubscriptionSettingsServiceApplication = new SPSubscriptionSettingsServiceApplication(name, service, database, applicationPool);
		sPSubscriptionSettingsServiceApplication.Update();
		sPSubscriptionSettingsServiceApplication.AddServiceEndpoint("http", SPIisWebServiceBindingType.Http, "optimized");
		sPSubscriptionSettingsServiceApplication.AddServiceEndpoint("https", SPIisWebServiceBindingType.Https, "secure");
		return sPSubscriptionSettingsServiceApplication;
	}
}
