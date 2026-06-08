using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db;
using Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.WebService;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.ApplicationRegistry.Upgrade;

internal static class BdcO12ToO14MetadataCopy
{
	private static readonly Type[] expectedTypes = new Type[4]
	{
		typeof(HttpAuthenticationMode),
		typeof(DbAuthenticationMode),
		typeof(DbAccessProvider),
		typeof(string)
	};

	private static SqlSession o12Session;

	private static SqlSession o14Session;

	private static SPLog log;

	private static SPLog Log => log;

	internal static void SetupUpgradeLinks(SqlSession o12, SqlSession o14, SPLog splog)
	{
		o12Session = o12;
		o14Session = o14;
		log = splog;
	}

	internal static void TeardownUpgradeLinks()
	{
		if (o12Session is TransactionalSqlSession transactionalSqlSession)
		{
			transactionalSqlSession.Commit();
		}
		if (o14Session is TransactionalSqlSession transactionalSqlSession2)
		{
			transactionalSqlSession2.Commit();
		}
	}

	internal static void CopyAll()
	{
		CleanApplicationRegistry();
		CopyMetadataObject();
		CopyMetadataObjectSecurity();
		CopyApplicationRegistry();
		CopyProperty();
		CopySystem();
		CopyClass();
		CopySystemInstance();
		CopySystemData();
		CopyEntity();
		CopyMethod();
		CopyFilterDescriptor();
		CopyIdentifier();
		CopyParameter();
		CopyTypeDescriptor();
		CopyMethodInstance();
		CopyAssociation();
		CopyAssociationMember();
		CopyLocalizedName();
		CopyDefaultValue();
		CopyAction();
		CopyActionParameter();
		CopyExternalAssociation();
	}

	private static object FixPropertyValue(object value)
	{
		if (value is byte[] buffer)
		{
			using MemoryStream serializationStream = new MemoryStream(buffer);
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Binder = new SafeSerialization.ValidatingBinder(new SafeSerialization.AllowList(expectedTypes), allowAllEnums: false, null);
			value = binaryFormatter.Deserialize(serializationStream);
			Type type = value.GetType();
			if (type.FullName == "Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.WebService.HttpAuthenticationMode")
			{
				Log.DebugTag(2467731u, "Upgrading a type: Web service Authentication Mode");
				value = (HttpAuthenticationMode)(int)value;
			}
			else if (type.FullName == "Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db.DbAuthenticationMode")
			{
				Log.DebugTag(2467732u, "Upgrading a type: Database Authentication Mode");
				value = (DbAuthenticationMode)(int)value;
			}
			if (type.FullName == "Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db.DbAccessProvider")
			{
				Log.DebugTag(2467733u, "Upgrading a type: Database Access Provider");
				value = (DbAccessProvider)(int)value;
			}
			using MemoryStream memoryStream = new MemoryStream();
			binaryFormatter.Serialize(memoryStream, value);
			memoryStream.Close();
			value = memoryStream.GetBuffer();
		}
		if (value is string && "Microsoft.SharePoint.Portal.SingleSignon.SpsSsoProvider, Microsoft.SharePoint.Portal.SingleSignon, Version=12.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c".Equals(value))
		{
			value = "Microsoft.Office.SecureStoreService.Server.SecureStoreProvider, Microsoft.Office.SecureStoreService, Version=14.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
		}
		return value;
	}

	private static void CopyTable(string tableName)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		using (SqlCommand command = new SqlCommand(string.Format(CultureInfo.InvariantCulture, "SELECT * FROM [{0}]", new object[1] { tableName })))
		{
			using SqlDataReader reader = o12Session.ExecuteReader(command);
			dataTable.Load(reader);
		}
		o14Session.ExecuteBulkCopy(dataTable, tableName, null, setIdentityInsertOn: true);
	}

	internal static void CleanApplicationRegistry()
	{
		using (SqlCommand command = new SqlCommand("DELETE FROM AR_ApplicationRegistry"))
		{
			o14Session.ExecuteNonQuery(command);
		}
		using SqlCommand command2 = new SqlCommand("DELETE FROM AR_MetadataObject");
		o14Session.ExecuteNonQuery(command2);
	}

	internal static void CopyMetadataObject()
	{
		CopyTable("AR_MetadataObject");
	}

	internal static void CopyMetadataObjectSecurity()
	{
		CopyTable("AR_MetadataObjectSecurity");
	}

	internal static void CopyApplicationRegistry()
	{
		CopyTable("AR_ApplicationRegistry");
	}

	internal static void CopyProperty()
	{
		CopyTable("AR_Property");
		using SqlCommand command = new SqlCommand("SELECT [Id], [Value] FROM AR_Property WHERE [Name]='WebServiceAuthenticationMode' OR [Name]='AuthenticationMode' OR [Name]='DatabaseAccessProvider'");
		using SqlCommand sqlCommand = new SqlCommand("UPDATE AR_Property SET [Value] = @value WHERE [Id] = @Id");
		SqlParameter sqlParameter = new SqlParameter("@value", SqlDbType.Variant);
		sqlParameter.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@Id", SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter2);
		using SqlDataReader sqlDataReader = o12Session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			object obj = sqlDataReader["Value"];
			object obj2 = obj;
			try
			{
				obj2 = FixPropertyValue(obj);
			}
			catch (SerializationException ex)
			{
				Log.ErrorTag(2467734u, "Upgrade of value in property with Id '{0}' has failed. Error: {1}", new object[2]
				{
					sqlDataReader["Id"],
					ex.Message
				});
			}
			if (obj != obj2)
			{
				sqlParameter2.Value = sqlDataReader["Id"];
				sqlParameter.Value = obj2;
				o14Session.ExecuteNonQuery(sqlCommand);
			}
		}
	}

	internal static void CopySystem()
	{
		CopyTable("AR_System");
	}

	internal static void CopyClass()
	{
		CopyTable("AR_Class");
	}

	internal static void CopySystemInstance()
	{
		CopyTable("AR_SystemInstance");
	}

	internal static void CopySystemData()
	{
		CopyTable("AR_SystemData");
	}

	internal static void CopyEntity()
	{
		CopyTable("AR_Entity");
	}

	internal static void CopyMethod()
	{
		CopyTable("AR_Method");
	}

	internal static void CopyFilterDescriptor()
	{
		CopyTable("AR_FilterDescriptor");
	}

	internal static void CopyIdentifier()
	{
		CopyTable("AR_Identifier");
	}

	internal static void CopyParameter()
	{
		CopyTable("AR_Parameter");
	}

	internal static void CopyTypeDescriptor()
	{
		CopyTable("AR_TypeDescriptor");
	}

	internal static void CopyMethodInstance()
	{
		CopyTable("AR_MethodInstance");
	}

	internal static void CopyAssociation()
	{
		CopyTable("AR_Association");
	}

	internal static void CopyAssociationMember()
	{
		CopyTable("AR_AssociationMember");
	}

	internal static void CopyLocalizedName()
	{
		CopyTable("AR_LocalizedName");
	}

	internal static void CopyDefaultValue()
	{
		CopyTable("AR_DefaultValue");
	}

	internal static void CopyAction()
	{
		CopyTable("AR_Action");
	}

	internal static void CopyActionParameter()
	{
		CopyTable("AR_ActionParameter");
	}

	internal static void CopyExternalAssociation()
	{
		CopyTable("AR_ExternalAssociation");
	}
}
