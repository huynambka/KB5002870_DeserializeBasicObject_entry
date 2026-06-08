using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Xml.Serialization;
using Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db;
using Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.WebService;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.ApplicationRegistry.Upgrade;

internal static class BdcO12ToO14MetadataMigrate
{
	private class ActionParameterInfo
	{
		public int ActionParameterId;

		public int ActionId;

		public string Url;

		public string IdentifierName;

		public byte IdentifierOrdinal;

		public string TypeDescriptorName;
	}

	internal const string O12SsoProvider = "Microsoft.SharePoint.Portal.SingleSignon.SpsSsoProvider, Microsoft.SharePoint.Portal.SingleSignon, Version=12.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	internal const string O14SsoProvider = "Microsoft.Office.SecureStoreService.Server.SecureStoreProvider, Microsoft.Office.SecureStoreService, Version=14.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	internal const string O14ProfileProvider = "Microsoft.Office.SharePoint.ClientExtensions.UserProfileProvider, Microsoft.Office.SharePoint.ClientExtensions, Version=14.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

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

	internal static void UpgradeAll()
	{
		CreateIdMappingTable();
		CleanApplicationRegistry();
		UpgradeMetadataObject();
		UpgradeMetadataObjectSecurity();
		UpgradeApplicationRegistry();
		UpgradeProperty();
		UpgradeSystem();
		UpgradeClass();
		UpgradeSystemInstance();
		UpgradeSystemData();
		UpgradeEntity();
		UpgradeMethod();
		UpgradeFilterDescriptor();
		UpgradeIdentifier();
		UpgradeParameter();
		UpgradeTypeDescriptor();
		UpgradeMethodInstance();
		UpgradeAssociation();
		UpgradeAssociationMember();
		UpgradeLocalizedName();
		UpgradeDefaultValue();
		UpgradeAction();
		UpgradeActionParameter();
		FixModels();
		FixModelClass();
		FixSpecificFinderPointingToCollection();
		FixSelfAssociations();
		FixMbsAssociations();
		FixTypeDescriptorAssociations();
		FixAnonymousAccess();
		FixActionUrls();
		FixPermissions();
		DeleteIdMappingTable();
	}

	private static void CreateProperty(int metadataObjectId, string name, object value)
	{
		object obj = null;
		bool flag = false;
		using (SqlCommand sqlCommand = new SqlCommand("SELECT [Value] FROM AR_Property WHERE [Name] = @Name AND [MetadataObjectId] = @Id AND SettingId IS NULL"))
		{
			SqlParameter sqlParameter = new SqlParameter("@Name", SqlDbType.NVarChar);
			sqlParameter.Direction = ParameterDirection.Input;
			sqlParameter.Value = name;
			sqlCommand.Parameters.Add(sqlParameter);
			SqlParameter sqlParameter2 = new SqlParameter("@Id", SqlDbType.Int);
			sqlParameter2.Direction = ParameterDirection.Input;
			sqlParameter2.Value = metadataObjectId;
			sqlCommand.Parameters.Add(sqlParameter2);
			using IDataReader dataReader = o14Session.ExecuteReader(sqlCommand);
			if (dataReader.Read())
			{
				flag = true;
				obj = dataReader["Value"];
			}
		}
		if (!flag)
		{
			using (SqlCommand sqlCommand2 = new SqlCommand("INSERT INTO AR_Property([Name], [Value], [MetadataObjectId], [SettingId]) VALUES (@Name, @Value, @Id, NULL)"))
			{
				SqlParameter sqlParameter3 = new SqlParameter("@Name", SqlDbType.NVarChar);
				sqlParameter3.Direction = ParameterDirection.Input;
				sqlParameter3.Value = name;
				sqlCommand2.Parameters.Add(sqlParameter3);
				SqlParameter sqlParameter4 = new SqlParameter("@Value", SqlDbType.Variant);
				sqlParameter4.Direction = ParameterDirection.Input;
				sqlParameter4.Value = value;
				sqlCommand2.Parameters.Add(sqlParameter4);
				SqlParameter sqlParameter5 = new SqlParameter("@Id", SqlDbType.Int);
				sqlParameter5.Direction = ParameterDirection.Input;
				sqlParameter5.Value = metadataObjectId;
				sqlCommand2.Parameters.Add(sqlParameter5);
				o14Session.ExecuteNonQuery(sqlCommand2);
				return;
			}
		}
		bool flag2 = true;
		if (value != null && obj != null && value.GetType() == typeof(byte[]) && obj.GetType() == typeof(byte[]))
		{
			byte[] array = value as byte[];
			byte[] array2 = obj as byte[];
			if (array.Length == array2.Length)
			{
				for (int i = 0; i < array.Length; i = checked(i + 1))
				{
					if (array[i] != array2[i])
					{
						flag2 = false;
						break;
					}
				}
			}
			else
			{
				flag2 = false;
			}
		}
		if (flag2 && ((value == null && obj == null) || (value != null && value.Equals(obj))))
		{
			return;
		}
		string text = string.Format(CultureInfo.InvariantCulture, "Old:{0}", new object[1] { name });
		if (text.Length < 256)
		{
			CreateProperty(metadataObjectId, text, obj);
		}
		else
		{
			Log.WarningTag(2467735u, "Cannot save the old value ({2}) of property {0} on MetadataObject {1}, because the Property name is too long.", new object[3] { name, metadataObjectId, obj });
		}
		using SqlCommand sqlCommand3 = new SqlCommand("UPDATE AR_Property SET [Value]=@Value Where [MetadataObjectId]=@Id AND  [SettingId] IS NULL AND [Name]=@Name");
		SqlParameter sqlParameter6 = new SqlParameter("@Name", SqlDbType.NVarChar);
		sqlParameter6.Direction = ParameterDirection.Input;
		sqlParameter6.Value = name;
		sqlCommand3.Parameters.Add(sqlParameter6);
		SqlParameter sqlParameter7 = new SqlParameter("@Value", SqlDbType.Variant);
		sqlParameter7.Direction = ParameterDirection.Input;
		sqlParameter7.Value = value;
		sqlCommand3.Parameters.Add(sqlParameter7);
		SqlParameter sqlParameter8 = new SqlParameter("@Id", SqlDbType.Int);
		sqlParameter8.Direction = ParameterDirection.Input;
		sqlParameter8.Value = metadataObjectId;
		sqlCommand3.Parameters.Add(sqlParameter8);
		o14Session.ExecuteNonQuery(sqlCommand3);
	}

	private static int MapId(int oldId)
	{
		using SqlCommand sqlCommand = new SqlCommand("SELECT @NewId = [NewId] FROM [AR_Upgrade_IdMapping] WHERE [OldId] = @OldId");
		SqlParameter sqlParameter = new SqlParameter("@OldId", oldId);
		sqlParameter.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@NewId", SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add(sqlParameter2);
		o14Session.ExecuteNonQuery(sqlCommand);
		return (int)sqlParameter2.Value;
	}

	private static void SetMappedId(int oldId, int newId)
	{
		using SqlCommand sqlCommand = new SqlCommand("INSERT INTO [AR_Upgrade_IdMapping] ([OldId], [NewId]) Values (@OldId, @NewId)");
		SqlParameter sqlParameter = new SqlParameter("@OldId", oldId);
		sqlParameter.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@NewId", newId);
		sqlParameter2.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter2);
		o14Session.ExecuteNonQuery(sqlCommand);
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
				Log.DebugTag(2467736u, "Upgrading a type: Web service Authentication Mode");
				value = value.ToString();
			}
			else if (type.FullName == "Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db.DbAuthenticationMode")
			{
				Log.DebugTag(2467737u, "Upgrading a type: Database Authentication Mode");
				value = value.ToString();
			}
			if (type.FullName == "Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db.DbAccessProvider")
			{
				Log.DebugTag(2467738u, "Upgrading a type: Database Access Provider");
				value = value.ToString();
			}
			XmlSerializer xmlSerializer = new XmlSerializer(value.GetType());
			StringBuilder stringBuilder = new StringBuilder(10);
			string text = null;
			using StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
			xmlSerializer.Serialize(stringWriter, value);
			stringWriter.Flush();
			text = stringBuilder.ToString();
			stringBuilder = new StringBuilder();
			stringBuilder.Append("__pvtSerialS");
			stringBuilder.Append('\t');
			stringBuilder.Append(value.GetType().AssemblyQualifiedName.Replace(" ", ""));
			stringBuilder.Append('\t');
			stringBuilder.Append(value.GetType().FullName.Replace(" ", ""));
			stringBuilder.Append('\t');
			stringBuilder.Append(text);
			text = stringBuilder.ToString();
			value = text;
		}
		if (value is string && "Microsoft.SharePoint.Portal.SingleSignon.SpsSsoProvider, Microsoft.SharePoint.Portal.SingleSignon, Version=12.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c".Equals(value))
		{
			value = "Microsoft.Office.SecureStoreService.Server.SecureStoreProvider, Microsoft.Office.SecureStoreService, Version=14.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
		}
		return value;
	}

	internal static void CreateIdMappingTable()
	{
		using SqlCommand command = new SqlCommand("CREATE TABLE [AR_Upgrade_IdMapping](\t[OldId] [int] NOT NULL PRIMARY KEY CLUSTERED, [NewId] [int] NOT NULL UNIQUE)");
		o14Session.ExecuteNonQuery(command);
	}

	internal static void DeleteIdMappingTable()
	{
		using SqlCommand command = new SqlCommand("DROP TABLE [AR_Upgrade_IdMapping]");
		o14Session.ExecuteNonQuery(command);
	}

	internal static void UpgradeMetadataObject()
	{
		using SqlCommand command = new SqlCommand("SELECT [Id], [Name], [IsCached] FROM AR_MetadataObject");
		using SqlCommand sqlCommand = new SqlCommand("INSERT INTO AR_MetadataObject([Name], [IsCached]) VALUES (@Name, @IsCached); SELECT @Id = @@IDENTITY");
		SqlParameter sqlParameter = new SqlParameter("@Name", SqlDbType.NVarChar);
		sqlParameter.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@IsCached", SqlDbType.Bit);
		sqlParameter2.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@Id", SqlDbType.Int);
		sqlParameter3.Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add(sqlParameter3);
		using SqlDataReader sqlDataReader = o12Session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			sqlParameter.Value = sqlDataReader["Name"];
			sqlParameter2.Value = sqlDataReader["IsCached"];
			o14Session.ExecuteNonQuery(sqlCommand);
			SetMappedId((int)sqlDataReader["Id"], (int)sqlParameter3.Value);
		}
	}

	internal static void UpgradeMetadataObjectSecurity()
	{
		using SqlCommand command = new SqlCommand("SELECT [MetadataObjectId], [IdentityName], [DisplayName], [RawSid], [Rights] FROM AR_MetadataObjectSecurity");
		using SqlCommand sqlCommand = new SqlCommand("INSERT INTO AR_MetadataObjectSecurity([MetadataObjectId], [IdentityName], [DisplayName], [RawSid], [Rights]) VALUES (@MetadataObjectId, @IdentityName, @DisplayName, @RawSid, @Rights)");
		SqlParameter sqlParameter = new SqlParameter("@MetadataObjectId", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@IdentityName", SqlDbType.NVarChar);
		sqlParameter2.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@DisplayName", SqlDbType.NVarChar);
		sqlParameter3.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter3);
		SqlParameter sqlParameter4 = new SqlParameter("@RawSid", SqlDbType.VarBinary);
		sqlParameter4.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter4);
		SqlParameter sqlParameter5 = new SqlParameter("@Rights", SqlDbType.BigInt);
		sqlParameter5.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter5);
		using SqlDataReader sqlDataReader = o12Session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			string text = (string)sqlDataReader["IdentityName"];
			int num = MapId((int)sqlDataReader["MetadataObjectId"]);
			object obj = sqlDataReader["Rights"];
			string text2 = null;
			try
			{
				text2 = BdcAccessControlList.TranslateFriendlyStringToEncodedClaim(text);
			}
			catch (Exception ex)
			{
				Log.WarningTag(2467739u, "An error occurred when upgrading an ACE, upgrade skipped this ACE. User '{0}' cannot be given rights '{1}' on MetadataObject with Id '{2}'.", ex, new object[3] { text, obj, num });
				continue;
			}
			sqlParameter.Value = num;
			sqlParameter2.Value = text2;
			sqlParameter3.Value = text2;
			sqlParameter4.Value = DBNull.Value;
			sqlParameter5.Value = obj;
			o14Session.ExecuteNonQuery(sqlCommand);
		}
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

	internal static void UpgradeApplicationRegistry()
	{
		using SqlCommand command = new SqlCommand("SELECT Id FROM AR_ApplicationRegistry");
		using SqlCommand sqlCommand = new SqlCommand("INSERT INTO AR_ApplicationRegistry([Id]) VALUES (@Id)");
		SqlParameter sqlParameter = new SqlParameter("@Id", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter);
		using SqlDataReader sqlDataReader = o12Session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			sqlParameter.Value = MapId((int)sqlDataReader["Id"]);
			o14Session.ExecuteNonQuery(sqlCommand);
			CreateProperty((int)sqlParameter.Value, "Upgraded", true);
		}
	}

	internal static void UpgradeProperty()
	{
		using SqlCommand command = new SqlCommand("SELECT [Name], [Value], [MetadataObjectId] FROM AR_Property ORDER BY [MetadataObjectId]");
		using SqlDataReader sqlDataReader = o12Session.ExecuteReader(command);
		bool flag = false;
		bool flag2 = false;
		int num = -1;
		while (sqlDataReader.Read())
		{
			int num2 = MapId((int)sqlDataReader["MetadataObjectId"]);
			object obj = sqlDataReader["Value"];
			string text = (string)sqlDataReader["Name"];
			try
			{
				obj = FixPropertyValue(obj);
			}
			catch (SerializationException ex)
			{
				Log.WarningTag(2467740u, "Upgrading value of property with name '{1}' of Metadata Object '{2}' has failed. Error: {0}", new object[3] { ex.Message, text, num2 });
			}
			if (num != num2)
			{
				if (flag && !flag2)
				{
					CreateProperty(num, "SsoProviderImplementation", "Microsoft.Office.SecureStoreService.Server.SecureStoreProvider, Microsoft.Office.SecureStoreService, Version=14.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");
				}
				num = num2;
				flag = false;
				flag2 = false;
			}
			if (text == "SsoProviderImplementation")
			{
				if ("Microsoft.Office.SecureStoreService.Server.SecureStoreProvider, Microsoft.Office.SecureStoreService, Version=14.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c".Equals(obj))
				{
					Log.WarningTag(2467741u, "MetadataObject '{0}' refers to a custom SsoProviderImplementation '{1}'. Please ensure the referenced class implements 'Microsoft.BusinessData.Infrastructure.SecureStore.ISecureStoreProvider' interface.", new object[2] { num2, obj });
				}
				flag2 = true;
			}
			switch (text)
			{
			case "SsoApplicationId":
			case "SecondarySsoApplicationId":
			case "WebServiceSsoApplicationId":
				flag = true;
				break;
			}
			CreateProperty(num2, text, obj);
		}
	}

	internal static void UpgradeSystem()
	{
		using SqlCommand command = new SqlCommand("SELECT [Id], [ConnectionFactoryTypeName], [SystemUtilityTypeName], [SystemEntityTypeName] FROM AR_System");
		using SqlCommand sqlCommand = new SqlCommand("INSERT INTO AR_System([Id], [systemType]) VALUES (@Id, @Type)");
		SqlParameter sqlParameter = new SqlParameter("@Type", SqlDbType.TinyInt);
		sqlParameter.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@Id", SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter2);
		using SqlDataReader sqlDataReader = o12Session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			sqlParameter2.Value = MapId((int)sqlDataReader["Id"]);
			string text = (string)sqlDataReader["ConnectionFactoryTypeName"];
			string text2 = (string)sqlDataReader["SystemUtilityTypeName"];
			string text3 = (string)sqlDataReader["SystemEntityTypeName"];
			if (text2.StartsWith("Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.WebService.WebServiceSystemUtility", StringComparison.Ordinal) && text.StartsWith("Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.WebService.WebServiceConnectionManager", StringComparison.Ordinal) && text3.StartsWith("Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.WebService.WebServiceEntityInstance", StringComparison.Ordinal))
			{
				sqlParameter.Value = (byte)2;
			}
			else if (text2.StartsWith("Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db.DbSystemUtility", StringComparison.Ordinal) && text.StartsWith("Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db.DbConnectionManager", StringComparison.Ordinal) && text3.StartsWith("Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db.DbEntityInstance", StringComparison.Ordinal))
			{
				sqlParameter.Value = (byte)1;
			}
			else
			{
				sqlParameter.Value = (byte)6;
				int metadataObjectId = MapId((int)sqlDataReader["Id"]);
				CreateProperty(metadataObjectId, "SystemUtilityTypeName", text2);
				CreateProperty(metadataObjectId, "Deprecated Attribute: ConnectionManagerTypeName", text);
				CreateProperty(metadataObjectId, "Deprecated Attribute: EntityTypeName", text3);
			}
			o14Session.ExecuteNonQuery(sqlCommand);
		}
	}

	internal static void UpgradeClass()
	{
		using SqlCommand command = new SqlCommand("SELECT [AR_Class].[Id], [SystemId], [AR_MetadataObject].[Name], [Value] as [Version]  FROM AR_Class JOIN AR_MetadataObject ON AR_MetadataObject.[Id] = AR_Class.[SystemId] JOIN AR_Property ON AR_Property.[MetadataObjectId] = AR_MetadataObject.[Id] AND AR_Property.[Name] = 'Version'");
		using SqlCommand sqlCommand = new SqlCommand("INSERT INTO AR_Class([Id], [SystemId], [Namespace], [MajorVersion], [MinorVersion], [BuildVersion], [RevisionVersion], [Active]) VALUES (@Id, @SystemId, @Name, @MajorVersion, @MinorVersion, @BuildVersion, @RevisionVersion, 1)");
		SqlParameter sqlParameter = new SqlParameter("@SystemId", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@Id", SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@Name", SqlDbType.NVarChar);
		sqlParameter3.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter3);
		SqlParameter sqlParameter4 = new SqlParameter("@MajorVersion", SqlDbType.Int);
		sqlParameter4.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter4);
		SqlParameter sqlParameter5 = new SqlParameter("@MinorVersion", SqlDbType.Int);
		sqlParameter5.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter5);
		SqlParameter sqlParameter6 = new SqlParameter("@BuildVersion", SqlDbType.Int);
		sqlParameter6.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter6);
		SqlParameter sqlParameter7 = new SqlParameter("@RevisionVersion", SqlDbType.Int);
		sqlParameter7.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter7);
		using SqlDataReader sqlDataReader = o12Session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			sqlParameter2.Value = MapId((int)sqlDataReader["Id"]);
			sqlParameter.Value = MapId((int)sqlDataReader["SystemId"]);
			sqlParameter3.Value = sqlDataReader["Name"];
			Version version = new Version((string)sqlDataReader["Version"]);
			sqlParameter4.Value = version.Major;
			sqlParameter5.Value = version.Minor;
			sqlParameter6.Value = version.Build;
			sqlParameter7.Value = version.Revision;
			o14Session.ExecuteNonQuery(sqlCommand);
		}
	}

	internal static void UpgradeSystemInstance()
	{
		using SqlCommand command = new SqlCommand("SELECT [Id], [SystemId] FROM AR_SystemInstance");
		using SqlCommand sqlCommand = new SqlCommand("INSERT INTO AR_SystemInstance([Id], [SystemId]) VALUES (@Id, @SystemId)");
		SqlParameter sqlParameter = new SqlParameter("@SystemId", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@Id", SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter2);
		using SqlDataReader sqlDataReader = o12Session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			int num = MapId((int)sqlDataReader["Id"]);
			sqlParameter2.Value = num;
			sqlParameter.Value = MapId((int)sqlDataReader["SystemId"]);
			o14Session.ExecuteNonQuery(sqlCommand);
			CreateProperty(num, "__Upgraded", true);
			CreateProperty(num, "ShowInSearchUI", true);
		}
	}

	internal static void UpgradeSystemData()
	{
	}

	internal static void UpgradeEntity()
	{
		using SqlCommand command = new SqlCommand("SELECT [Id], [EstimatedInstanceCount] FROM AR_Entity");
		using SqlCommand sqlCommand = new SqlCommand("INSERT INTO AR_Entity([Id], [EstimatedInstanceCount], [CacheUsage]) VALUES (@Id, @EstimatedInstanceCount, 1)");
		SqlParameter sqlParameter = new SqlParameter("@EstimatedInstanceCount", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@Id", SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter2);
		using SqlDataReader sqlDataReader = o12Session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			int num = MapId((int)sqlDataReader["Id"]);
			sqlParameter2.Value = num;
			sqlParameter.Value = sqlDataReader["EstimatedInstanceCount"];
			o14Session.ExecuteNonQuery(sqlCommand);
			CreateProperty(num, "ExcludeFromOfflineClient", true);
		}
	}

	internal static void UpgradeMethod()
	{
		using SqlCommand command = new SqlCommand("SELECT [AR_Method].[Id], [ClassId], [IsStatic], [Name] FROM AR_Method JOIN AR_MetadataObject ON AR_MetadataObject.[Id] = AR_Method.[Id]");
		using SqlCommand sqlCommand = new SqlCommand("INSERT INTO AR_Method([Id], [ClassId], [LobName], [IsStatic]) VALUES (@Id, @ClassId, @Name, @IsStatic)");
		SqlParameter sqlParameter = new SqlParameter("@ClassId", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@Id", SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@IsStatic", SqlDbType.Int);
		sqlParameter3.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter3);
		SqlParameter sqlParameter4 = new SqlParameter("@Name", SqlDbType.NVarChar);
		sqlParameter4.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter4);
		using SqlDataReader sqlDataReader = o12Session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			sqlParameter2.Value = MapId((int)sqlDataReader["Id"]);
			sqlParameter.Value = MapId((int)sqlDataReader["ClassId"]);
			sqlParameter3.Value = sqlDataReader["IsStatic"];
			sqlParameter4.Value = sqlDataReader["Name"];
			o14Session.ExecuteNonQuery(sqlCommand);
		}
	}

	internal static void UpgradeFilterDescriptor()
	{
		using SqlCommand command = new SqlCommand("SELECT [Id], [TypeName], [MethodId] FROM AR_FilterDescriptor");
		using SqlCommand sqlCommand = new SqlCommand("INSERT INTO AR_FilterDescriptor([Id], [FilterType], [MethodId], [FilterField]) VALUES (@Id, @FilterType, @MethodId, NULL)");
		SqlParameter sqlParameter = new SqlParameter("@MethodId", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@Id", SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@FilterType", SqlDbType.Int);
		sqlParameter3.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter3);
		using SqlDataReader sqlDataReader = o12Session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			sqlParameter2.Value = MapId((int)sqlDataReader["Id"]);
			sqlParameter.Value = MapId((int)sqlDataReader["MethodId"]);
			string text = (string)sqlDataReader["TypeName"];
			switch (text)
			{
			case "Microsoft.Office.Server.ApplicationRegistry.Runtime.ComparisonFilter":
				sqlParameter3.Value = 1;
				break;
			case "Microsoft.Office.Server.ApplicationRegistry.Runtime.EqualsFilter":
				sqlParameter3.Value = 1;
				break;
			case "Microsoft.Office.Server.ApplicationRegistry.Runtime.LastIdFilter":
				sqlParameter3.Value = 3;
				break;
			case "Microsoft.Office.Server.ApplicationRegistry.Runtime.LimitFilter":
				sqlParameter3.Value = 4;
				break;
			case "Microsoft.Office.Server.ApplicationRegistry.Runtime.PassWordFilter":
				sqlParameter3.Value = 6;
				break;
			case "Microsoft.Office.Server.ApplicationRegistry.Runtime.SsoTicketFilter":
				sqlParameter3.Value = 8;
				break;
			case "Microsoft.Office.Server.ApplicationRegistry.Runtime.UserContextFilter":
				sqlParameter3.Value = 10;
				break;
			case "Microsoft.Office.Server.ApplicationRegistry.Runtime.UsernameCredentialFilter":
				sqlParameter3.Value = 11;
				break;
			case "Microsoft.Office.Server.ApplicationRegistry.Runtime.UserProfileFilter":
				sqlParameter3.Value = 12;
				CreateProperty(MapId((int)sqlDataReader["Id"]), "UserProfileProvider", "Microsoft.Office.SharePoint.ClientExtensions.UserProfileProvider, Microsoft.Office.SharePoint.ClientExtensions, Version=14.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c");
				break;
			case "Microsoft.Office.Server.ApplicationRegistry.Runtime.WildcardFilter":
				sqlParameter3.Value = 13;
				break;
			default:
				sqlParameter3.Value = 14;
				Log.WarningTag(2467742u, "Unknown Filter Type '{0}' has been converted to Generic Input Filter");
				CreateProperty(MapId((int)sqlDataReader["Id"]), "Deprecated Attribute (TypeName)", text);
				break;
			case "Microsoft.Office.Server.ApplicationRegistry.Runtime.RangeFilter":
				break;
			}
			o14Session.ExecuteNonQuery(sqlCommand);
		}
	}

	internal static void UpgradeIdentifier()
	{
		using SqlCommand command = new SqlCommand("SELECT [Id], [TypeName], [EntityId], [OrdinalNumber] FROM AR_Identifier");
		using SqlCommand sqlCommand = new SqlCommand("INSERT INTO AR_Identifier([Id], [TypeName], [EntityId], [OrdinalNumber]) VALUES (@Id, @TypeName, @EntityId, @OrdinalNumber)");
		SqlParameter sqlParameter = new SqlParameter("@TypeName", SqlDbType.NVarChar);
		sqlParameter.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@Id", SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@EntityId", SqlDbType.Int);
		sqlParameter3.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter3);
		SqlParameter sqlParameter4 = new SqlParameter("@OrdinalNumber", SqlDbType.TinyInt);
		sqlParameter4.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter4);
		using SqlDataReader sqlDataReader = o12Session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			sqlParameter2.Value = MapId((int)sqlDataReader["Id"]);
			sqlParameter3.Value = MapId((int)sqlDataReader["EntityId"]);
			sqlParameter.Value = sqlDataReader["TypeName"];
			sqlParameter4.Value = sqlDataReader["OrdinalNumber"];
			o14Session.ExecuteNonQuery(sqlCommand);
		}
	}

	internal static void UpgradeMethodInstance()
	{
		using SqlCommand command = new SqlCommand("SELECT [Id], [MethodId], [ReturnTypeDescriptorId], [Type] FROM AR_MethodInstance");
		using SqlCommand sqlCommand = new SqlCommand("INSERT INTO AR_MethodInstance([Id], [MethodId], [ReturnTypeDescriptorId], [Type], [IsDefault]) VALUES (@Id, @MethodId, @ReturnTypeDescriptorId, @Type, @IsDefault)");
		SqlParameter sqlParameter = new SqlParameter("@ReturnTypeDescriptorId", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@Id", SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@MethodId", SqlDbType.Int);
		sqlParameter3.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter3);
		SqlParameter sqlParameter4 = new SqlParameter("@Type", SqlDbType.TinyInt);
		sqlParameter4.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter4);
		SqlParameter sqlParameter5 = new SqlParameter("@IsDefault", SqlDbType.Bit);
		sqlParameter5.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter5);
		using SqlDataReader sqlDataReader = o12Session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			sqlParameter2.Value = MapId((int)sqlDataReader["Id"]);
			sqlParameter3.Value = MapId((int)sqlDataReader["MethodId"]);
			sqlParameter.Value = MapId((int)sqlDataReader["ReturnTypeDescriptorId"]);
			int num = (byte)sqlDataReader["Type"];
			switch (num)
			{
			case 1:
				sqlParameter4.Value = 1;
				sqlParameter5.Value = true;
				break;
			case 2:
				sqlParameter4.Value = 2;
				sqlParameter5.Value = true;
				break;
			case 3:
				sqlParameter4.Value = 2;
				sqlParameter5.Value = false;
				break;
			default:
				sqlParameter4.Value = num;
				sqlParameter5.Value = false;
				break;
			}
			o14Session.ExecuteNonQuery(sqlCommand);
		}
	}

	internal static void UpgradeParameter()
	{
		using SqlCommand command = new SqlCommand("SELECT [Id], [MethodId], [OrdinalNumber], [Direction], [TypeReflectorTypeName] FROM AR_Parameter");
		using SqlCommand sqlCommand = new SqlCommand("INSERT INTO AR_Parameter([Id], [MethodId], [OrdinalNumber], [Direction]) VALUES (@Id, @MethodId, @OrdinalNumber, @Direction)");
		SqlParameter sqlParameter = new SqlParameter("@Direction", SqlDbType.TinyInt);
		sqlParameter.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@Id", SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@MethodId", SqlDbType.Int);
		sqlParameter3.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter3);
		SqlParameter sqlParameter4 = new SqlParameter("@OrdinalNumber", SqlDbType.TinyInt);
		sqlParameter4.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter4);
		using SqlDataReader sqlDataReader = o12Session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			sqlParameter2.Value = MapId((int)sqlDataReader["Id"]);
			sqlParameter3.Value = MapId((int)sqlDataReader["MethodId"]);
			sqlParameter.Value = sqlDataReader["Direction"];
			sqlParameter4.Value = sqlDataReader["OrdinalNumber"];
			string text = (string)sqlDataReader["TypeReflectorTypeName"];
			switch (text)
			{
			default:
				Log.WarningTag(2467743u, "Unknown Type Reflector of type '{0}' found in the Metadata. Manual action is necessary to ensure this type implements 'Micorosft.BusinessData.Infrastructure.ITypeReflector'.", new object[1] { text });
				CreateProperty(MapId((int)sqlDataReader["Id"]), "TypeReflectorType", text);
				break;
			case "Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db.DbTypeReflector":
			case "Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.WebService.WebServiceTypeReflector":
			case "Microsoft.Office.Server.ApplicationRegistry.Infrastructure.DotNetTypeReflector":
				break;
			}
			o14Session.ExecuteNonQuery(sqlCommand);
		}
	}

	internal static void UpgradeAssociation()
	{
		using SqlCommand command = new SqlCommand("SELECT [Id] FROM AR_Association");
		using SqlCommand sqlCommand = new SqlCommand("INSERT INTO AR_Association([Id]) VALUES (@Id); UPDATE AR_MethodInstance SET [Type] = 13 WHERE [Id] = @Id");
		SqlParameter sqlParameter = new SqlParameter("@Id", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter);
		using SqlDataReader sqlDataReader = o12Session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			sqlParameter.Value = MapId((int)sqlDataReader["Id"]);
			o14Session.ExecuteNonQuery(sqlCommand);
		}
	}

	internal static void UpgradeAssociationMember()
	{
		using SqlCommand command = new SqlCommand("SELECT [AssociationId], [EntityId], [EntityRole] FROM AR_AssociationMember");
		using SqlCommand sqlCommand = new SqlCommand("INSERT INTO AR_AssociationMember([AssociationId], [EntityId], [EntityRole]) VALUES (@AssociationId, @EntityId, @EntityRole)");
		SqlParameter sqlParameter = new SqlParameter("@AssociationId", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@EntityId", SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@EntityRole", SqlDbType.Bit);
		sqlParameter3.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter3);
		using SqlDataReader sqlDataReader = o12Session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			sqlParameter.Value = MapId((int)sqlDataReader["AssociationId"]);
			sqlParameter2.Value = MapId((int)sqlDataReader["EntityId"]);
			sqlParameter3.Value = sqlDataReader["EntityRole"];
			o14Session.ExecuteNonQuery(sqlCommand);
		}
	}

	internal static void UpgradeLocalizedName()
	{
		using SqlCommand command = new SqlCommand("SELECT [MetadataObjectId], [LCID], [LocalizedName] FROM AR_LocalizedName");
		using SqlCommand sqlCommand = new SqlCommand("INSERT INTO AR_LocalizedName([MetadataObjectId], [LCID], [LocalizedName]) VALUES (@MetadataObjectId, @LCID, @LocalizedName)");
		SqlParameter sqlParameter = new SqlParameter("@MetadataObjectId", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@LCID", SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@LocalizedName", SqlDbType.NVarChar);
		sqlParameter3.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter3);
		using SqlDataReader sqlDataReader = o12Session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			sqlParameter.Value = MapId((int)sqlDataReader["MetadataObjectId"]);
			sqlParameter2.Value = sqlDataReader["LCID"];
			sqlParameter3.Value = sqlDataReader["LocalizedName"];
			o14Session.ExecuteNonQuery(sqlCommand);
		}
	}

	internal static void UpgradeTypeDescriptor()
	{
		checked
		{
			using SqlCommand command = new SqlCommand("SELECT [AR_TypeDescriptor].[Id], [ParentTypeDescriptorId], [ParameterId], [TypeName], [InterpretedTypeName], [ContainsIdentifier], [IdentifierId], [ContainsFilterDescriptor], [FilterDescriptorId], [IsCollection], [Name], [Direction] FROM AR_TypeDescriptor JOIN AR_MetadataObject ON AR_TypeDescriptor.[Id] = AR_MetadataObject.[Id] JOIN AR_Parameter ON AR_TypeDescriptor.[ParameterId] = AR_Parameter.[Id]");
			using SqlCommand sqlCommand = new SqlCommand("INSERT INTO AR_TypeDescriptor([Id], [ParentTypeDescriptorId], [ParameterId], [TypeName], [Rules], [ChildrenContainRules], [ContainsIdentifier], [IdentifierId], [ContainsFilterDescriptor], [FilterDescriptorId], [ContainsReadOnly], [LobName], [Flags], [AssociationId]) VALUES (@Id, @ParentTypeDescriptorId, @ParameterId, @TypeName, '', 0, @ContainsIdentifier, @IdentifierId, @ContainsFilterDescriptor, @FilterDescriptorId, 1, @LobName, @Flags, NULL)");
			SqlParameter sqlParameter = new SqlParameter("@Id", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.Input;
			sqlCommand.Parameters.Add(sqlParameter);
			SqlParameter sqlParameter2 = new SqlParameter("@ParentTypeDescriptorId", SqlDbType.Int);
			sqlParameter2.Direction = ParameterDirection.Input;
			sqlCommand.Parameters.Add(sqlParameter2);
			SqlParameter sqlParameter3 = new SqlParameter("@ParameterId", SqlDbType.Int);
			sqlParameter3.Direction = ParameterDirection.Input;
			sqlCommand.Parameters.Add(sqlParameter3);
			SqlParameter sqlParameter4 = new SqlParameter("@TypeName", SqlDbType.NVarChar);
			sqlParameter4.Direction = ParameterDirection.Input;
			sqlCommand.Parameters.Add(sqlParameter4);
			SqlParameter sqlParameter5 = new SqlParameter("@ContainsIdentifier", SqlDbType.Bit);
			sqlParameter5.Direction = ParameterDirection.Input;
			sqlCommand.Parameters.Add(sqlParameter5);
			SqlParameter sqlParameter6 = new SqlParameter("@IdentifierId", SqlDbType.Int);
			sqlParameter6.Direction = ParameterDirection.Input;
			sqlCommand.Parameters.Add(sqlParameter6);
			SqlParameter sqlParameter7 = new SqlParameter("@ContainsFilterDescriptor", SqlDbType.Bit);
			sqlParameter7.Direction = ParameterDirection.Input;
			sqlCommand.Parameters.Add(sqlParameter7);
			SqlParameter sqlParameter8 = new SqlParameter("@FilterDescriptorId", SqlDbType.Int);
			sqlParameter8.Direction = ParameterDirection.Input;
			sqlCommand.Parameters.Add(sqlParameter8);
			SqlParameter sqlParameter9 = new SqlParameter("@LobName", SqlDbType.NVarChar);
			sqlParameter9.Direction = ParameterDirection.Input;
			sqlCommand.Parameters.Add(sqlParameter9);
			SqlParameter sqlParameter10 = new SqlParameter("@Flags", SqlDbType.SmallInt);
			sqlParameter10.Direction = ParameterDirection.Input;
			sqlCommand.Parameters.Add(sqlParameter10);
			using SqlDataReader sqlDataReader = o12Session.ExecuteReader(command);
			while (sqlDataReader.Read())
			{
				object obj = sqlDataReader["ParentTypeDescriptorId"];
				if (obj != DBNull.Value)
				{
					obj = MapId((int)obj);
				}
				object obj2 = sqlDataReader["IdentifierId"];
				if (obj2 != DBNull.Value)
				{
					obj2 = MapId((int)obj2);
				}
				object obj3 = sqlDataReader["FilterDescriptorId"];
				if (obj3 != DBNull.Value)
				{
					obj3 = MapId((int)obj3);
				}
				sqlParameter.Value = MapId((int)sqlDataReader["Id"]);
				sqlParameter2.Value = obj;
				sqlParameter3.Value = MapId((int)sqlDataReader["ParameterId"]);
				sqlParameter4.Value = sqlDataReader["TypeName"];
				sqlParameter5.Value = sqlDataReader["ContainsIdentifier"];
				sqlParameter6.Value = obj2;
				sqlParameter7.Value = sqlDataReader["ContainsFilterDescriptor"];
				sqlParameter8.Value = obj3;
				sqlParameter9.Value = sqlDataReader["Name"];
				short num = 32;
				if ((byte)sqlDataReader["Direction"] != 1)
				{
					num += 16;
				}
				if ((bool)sqlDataReader["IsCollection"])
				{
					num += 8;
				}
				sqlParameter10.Value = num;
				o14Session.ExecuteNonQuery(sqlCommand);
			}
		}
	}

	internal static void UpgradeDefaultValue()
	{
		using SqlCommand command = new SqlCommand("SELECT [Value], [MethodInstanceId], [TypeDescriptorId] FROM AR_DefaultValue");
		using SqlCommand sqlCommand = new SqlCommand("INSERT INTO AR_DefaultValue([Value], [MethodInstanceId], [TypeDescriptorId]) VALUES (@Value, @MethodInstanceId, @TypeDescriptorId)");
		SqlParameter sqlParameter = new SqlParameter("@MethodInstanceId", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@TypeDescriptorId", SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@Value", SqlDbType.Variant);
		sqlParameter3.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter3);
		using SqlDataReader sqlDataReader = o12Session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			sqlParameter.Value = MapId((int)sqlDataReader["MethodInstanceId"]);
			sqlParameter2.Value = MapId((int)sqlDataReader["TypeDescriptorId"]);
			sqlParameter3.Value = sqlDataReader["Value"];
			o14Session.ExecuteNonQuery(sqlCommand);
		}
	}

	internal static void UpgradeAction()
	{
		using SqlCommand command = new SqlCommand("SELECT [Id], [EntityId], [Position], [IsDisplayed], [IsOpenedInNewWindow], [Icon], [Url] FROM AR_Action");
		using SqlCommand sqlCommand = new SqlCommand("INSERT INTO AR_Action([Id], [EntityId], [Position], [IsDisplayed], [IsOpenedInNewWindow], [Icon], [Url]) VALUES (@Id, @EntityId, @Position, @IsDisplayed, @IsOpenedInNewWindow, @Icon, @Url)");
		SqlParameter sqlParameter = new SqlParameter("@Id", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@EntityId", SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@Position", SqlDbType.TinyInt);
		sqlParameter3.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter3);
		SqlParameter sqlParameter4 = new SqlParameter("@IsDisplayed", SqlDbType.Bit);
		sqlParameter4.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter4);
		SqlParameter sqlParameter5 = new SqlParameter("@IsOpenedInNewWindow", SqlDbType.Bit);
		sqlParameter5.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter5);
		SqlParameter sqlParameter6 = new SqlParameter("@Icon", SqlDbType.NVarChar);
		sqlParameter6.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter6);
		SqlParameter sqlParameter7 = new SqlParameter("@Url", SqlDbType.NVarChar);
		sqlParameter7.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter7);
		using SqlDataReader sqlDataReader = o12Session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			sqlParameter.Value = MapId((int)sqlDataReader["Id"]);
			sqlParameter2.Value = MapId((int)sqlDataReader["EntityId"]);
			sqlParameter3.Value = sqlDataReader["Position"];
			sqlParameter4.Value = sqlDataReader["IsDisplayed"];
			sqlParameter5.Value = sqlDataReader["IsOpenedInNewWindow"];
			sqlParameter6.Value = sqlDataReader["Icon"];
			sqlParameter7.Value = sqlDataReader["Url"];
			o14Session.ExecuteNonQuery(sqlCommand);
		}
	}

	internal static void UpgradeActionParameter()
	{
		using SqlCommand command = new SqlCommand("SELECT [Id], [ActionId], [Index] FROM AR_ActionParameter");
		using SqlCommand sqlCommand = new SqlCommand("INSERT INTO AR_ActionParameter([Id], [ActionId], [Index]) VALUES (@Id, @ActionId, @Index)");
		SqlParameter sqlParameter = new SqlParameter("@Id", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@ActionId", SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@Index", SqlDbType.TinyInt);
		sqlParameter3.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter3);
		using SqlDataReader sqlDataReader = o12Session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			sqlParameter.Value = MapId((int)sqlDataReader["Id"]);
			sqlParameter2.Value = MapId((int)sqlDataReader["ActionId"]);
			sqlParameter3.Value = sqlDataReader["Index"];
			o14Session.ExecuteNonQuery(sqlCommand);
		}
	}

	internal static void FixModels()
	{
		using SqlCommand command = new SqlCommand("SELECT [Name], [PartitionId], AR_System.Id as [SystemId] FROM AR_System JOIN AR_MetadataObject ON AR_System.[Id] = AR_MetadataObject.[Id]");
		using SqlCommand sqlCommand = new SqlCommand("proc_ar_CreateModel");
		using SqlCommand sqlCommand2 = new SqlCommand("proc_ar_CopyAccessControlEntriesForMetadataObjectId");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@Name", SqlDbType.NVarChar);
		sqlParameter.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@IsCached", true);
		sqlParameter2.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier);
		sqlParameter3.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter3);
		SqlParameter sqlParameter4 = new SqlParameter("@CreatedId", SqlDbType.Int);
		sqlParameter4.Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add(sqlParameter4);
		SqlParameter sqlParameter5 = new SqlParameter("@ErrorCode", SqlDbType.Int);
		sqlParameter5.Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add(sqlParameter5);
		sqlCommand2.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter6 = new SqlParameter("@SourceMetadataObjectId", SqlDbType.Int);
		sqlParameter6.Direction = ParameterDirection.Input;
		sqlCommand2.Parameters.Add(sqlParameter6);
		SqlParameter sqlParameter7 = new SqlParameter("@DestinationMetadataObjectId", SqlDbType.Int);
		sqlParameter7.Direction = ParameterDirection.Input;
		sqlCommand2.Parameters.Add(sqlParameter7);
		SqlParameter sqlParameter8 = new SqlParameter("@PartitionId", SqlDbType.UniqueIdentifier);
		sqlParameter8.Direction = ParameterDirection.Input;
		sqlCommand2.Parameters.Add(sqlParameter8);
		SqlParameter sqlParameter9 = new SqlParameter("@ErrorCode", SqlDbType.Int);
		sqlParameter9.Direction = ParameterDirection.Output;
		sqlCommand2.Parameters.Add(sqlParameter9);
		IList<KeyValuePair<string, KeyValuePair<int, Guid>>> list = new List<KeyValuePair<string, KeyValuePair<int, Guid>>>();
		using (SqlDataReader sqlDataReader = o14Session.ExecuteReader(command))
		{
			while (sqlDataReader.Read())
			{
				list.Add(new KeyValuePair<string, KeyValuePair<int, Guid>>((string)sqlDataReader["Name"], new KeyValuePair<int, Guid>((int)sqlDataReader["SystemId"], (Guid)sqlDataReader["PartitionId"])));
			}
		}
		foreach (KeyValuePair<string, KeyValuePair<int, Guid>> item in list)
		{
			sqlParameter.Value = item.Key;
			sqlParameter3.Value = item.Value.Value;
			o14Session.ExecuteNonQuery(sqlCommand);
			if ((int)sqlParameter5.Value != 0)
			{
				Log.ErrorTag(2467744u, "Creation of model {0} has failed with error code {1}.", new object[2] { item.Key, sqlParameter5.Value });
				continue;
			}
			sqlParameter6.Value = item.Value.Key;
			sqlParameter7.Value = sqlParameter4.Value;
			sqlParameter8.Value = item.Value.Value;
			o14Session.ExecuteNonQuery(sqlCommand2);
			if ((int)sqlParameter9.Value != 0)
			{
				Log.ErrorTag(2467745u, "Setting permissions for model {0} has failed with error code {1}.", new object[2] { item.Key, sqlParameter9.Value });
			}
		}
	}

	internal static void FixModelClass()
	{
		using SqlCommand command = new SqlCommand("INSERT INTO AR_Model_Class(ModelId, ClassId)\r\nSELECT AR_Model.[Id], AR_Class.[Id]\r\nFROM AR_Model INNER JOIN \r\nAR_MetadataObject m ON AR_Model.[Id] = m.[Id] \r\nCROSS JOIN AR_Class \r\nINNER JOIN AR_System ON AR_Class.[SystemId] = AR_System.[Id] \r\nINNER JOIN AR_MetadataObject n ON AR_System.[Id] = n.[Id] AND m.[Name] = n.[Name]");
		o14Session.ExecuteNonQuery(command);
	}

	internal static void FixSpecificFinderPointingToCollection()
	{
		using SqlCommand command = new SqlCommand("WITH TempTable(MiId,TdId) AS\r\n(\r\nSELECT [AR_MethodInstance].[Id], tdc.[Id]\r\nFROM [AR_MethodInstance] INNER JOIN [AR_TypeDescriptor] tdp ON tdp.[Id] = [AR_MethodInstance].[ReturnTypeDescriptorId]\r\nINNER JOIN [AR_TypeDescriptor] tdc ON tdc.[ParentTypeDescriptorId] = tdp.[Id]\r\nWHERE [AR_MethodInstance].[Type] = 2 AND tdp.Flags & 0x08 = 0x08\r\n)\r\nUPDATE [AR_MethodInstance] SET [ReturnTypeDescriptorId] = TempTable.[TdId] \r\nFROM [AR_MethodInstance] INNER JOIN TempTable ON [AR_MethodInstance].[Id] = TempTable.[MiId]");
		o14Session.ExecuteNonQuery(command);
	}

	internal static void FixAnonymousAccess()
	{
		using SqlCommand sqlCommand = new SqlCommand("DELETE FROM [AR_MetadataObjectSecurity] WHERE IdentityName = @IdentityName;\r\nINSERT INTO [AR_MetadataObjectSecurity] (MetadataObjectId, IdentityName, DisplayName, RawSid, Rights, SettingId)\r\nSELECT [AR_MethodInstance].[Id], @IdentityName, @DisplayName, NULL, 1, NULL\r\nFROM [AR_MethodInstance] INNER JOIN [AR_Property] ON [AR_Property].[MetadataObjectId] = [AR_MethodInstance].[Id]\r\nWHERE [AR_Property].[Name] = 'AllowAnonymousExecute' AND [AR_Property].[Value] = @Value;\r\nDELETE FROM [AR_Property] WHERE [AR_Property].[Name] = 'AllowAnonymousExecute' AND [AR_Property].[Value] = @Value AND [AR_Property].MetadataObjectId IN (SELECT [AR_MethodInstance].[Id] FROM [AR_MethodInstance])");
		SqlParameter sqlParameter = new SqlParameter("@IdentityName", BdcAccessControlList.EncodedAnonymousUsers);
		sqlParameter.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@DisplayName", BdcAccessControlList.LocalizedAnonymousUsers);
		sqlParameter2.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@Value", SqlDbType.Variant);
		sqlParameter3.Direction = ParameterDirection.Input;
		sqlParameter3.Value = true;
		sqlCommand.Parameters.Add(sqlParameter3);
		o14Session.ExecuteNonQuery(sqlCommand);
	}

	internal static void FixTypeDescriptorAssociations()
	{
		checked
		{
			using SqlCommand command = new SqlCommand("SELECT [AR_TypeDescriptor].[Id] AS TDID, [AR_Method].[Id] AS MID, [AR_Entity].[Id] AS EID, [AR_Identifier].[EntityId] As IEID\r\n  FROM [AR_TypeDescriptor]\r\n\tINNER JOIN [AR_Identifier] ON [AR_TypeDescriptor].[IdentifierId] = [AR_Identifier].[Id]\r\n\tINNER JOIN [AR_Parameter] ON [AR_TypeDescriptor].[ParameterId] = [AR_Parameter].[Id]\r\n\tINNER JOIN [AR_Method] ON [AR_Parameter].[MethodId] = [AR_Method].[Id]\r\n\tINNER JOIN [AR_Entity] ON [AR_Method].[ClassId] = [AR_Entity].[Id] AND [AR_Identifier].[EntityId] <> [AR_Entity].[Id] \r\nWHERE [AR_TypeDescriptor].[AssociationId] IS NULL");
			string format = "SELECT TOP(1) @AssocId = a.[AssociationId]\r\n  FROM [AR_AssociationMember] a\r\n\tINNER JOIN [AR_AssociationMember] b ON a.[AssociationId] = b.[AssociationId]\r\nWHERE a.[EntityId] IN ({0}) AND a.[EntityRole] = 0 AND b.[EntityRole] = 1 AND b.[EntityId] = @Eid\r\n--                    List of IEID                                                             EID\r\nGROUP BY a.[AssociationId]\r\nHAVING COUNT (a.[EntityId]) = @EntityCount";
			using SqlCommand sqlCommand = new SqlCommand("UPDATE [AR_TypeDescriptor] SET [AssociationId] = @AssociationId WHERE [Id] = @Id");
			SqlParameter sqlParameter = new SqlParameter("@Id", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.Input;
			sqlCommand.Parameters.Add(sqlParameter);
			SqlParameter sqlParameter2 = new SqlParameter("@AssociationId", SqlDbType.Int);
			sqlParameter2.Direction = ParameterDirection.Input;
			sqlCommand.Parameters.Add(sqlParameter2);
			Dictionary<long, KeyValuePair<IList<int>, IList<int>>> dictionary = new Dictionary<long, KeyValuePair<IList<int>, IList<int>>>();
			using (SqlDataReader sqlDataReader = o14Session.ExecuteReader(command))
			{
				while (sqlDataReader.Read())
				{
					long key = (unchecked((long)(int)sqlDataReader["MID"]) << 32) + (int)sqlDataReader["EID"];
					int num = (int)sqlDataReader["TDID"];
					int num2 = (int)sqlDataReader["IEID"];
					Log.DebugTag(2467746u, "Found Type Descriptor: {0} , on Entity {1}, refering to Entity {2}", new object[3]
					{
						num,
						sqlDataReader["EID"],
						num2
					});
					if (!dictionary.TryGetValue(key, out var value))
					{
						value = new KeyValuePair<IList<int>, IList<int>>(new List<int>(), new List<int>());
						dictionary.Add(key, value);
					}
					value.Key.Add(num);
					if (!value.Value.Contains(num2))
					{
						value.Value.Add(num2);
					}
				}
			}
			foreach (KeyValuePair<long, KeyValuePair<IList<int>, IList<int>>> item in dictionary)
			{
				StringBuilder stringBuilder = new StringBuilder();
				bool flag = true;
				foreach (int item2 in item.Value.Value)
				{
					if (!flag)
					{
						stringBuilder.Append(", ");
					}
					stringBuilder.Append(item2);
					flag = false;
				}
				using SqlCommand sqlCommand2 = new SqlCommand(string.Format(CultureInfo.InvariantCulture, format, new object[1] { stringBuilder.ToString() }));
				SqlParameter sqlParameter3 = new SqlParameter("@Eid", (int)(item.Key & 0xFFFFFFFFu));
				sqlParameter3.Direction = ParameterDirection.Input;
				sqlCommand2.Parameters.Add(sqlParameter3);
				SqlParameter sqlParameter4 = new SqlParameter("@AssocId", SqlDbType.Int);
				sqlParameter4.Direction = ParameterDirection.Output;
				sqlCommand2.Parameters.Add(sqlParameter4);
				SqlParameter sqlParameter5 = new SqlParameter("@EntityCount", item.Value.Value.Count);
				sqlParameter5.Direction = ParameterDirection.Input;
				sqlCommand2.Parameters.Add(sqlParameter5);
				Log.DebugTag(2467747u, "Looking for association with source entities: {0} And destination entity: {1}", new object[2]
				{
					stringBuilder.ToString(),
					sqlParameter3.Value
				});
				o14Session.ExecuteNonQuery(sqlCommand2);
				foreach (int item3 in item.Value.Key)
				{
					if (sqlParameter2.Value == DBNull.Value)
					{
						Log.WarningTag(2467776u, "Cannot find suitable Association Type Descriptor ID: {0}. Manual update is necessary to ensure correct behavior.", new object[1] { item3 });
						continue;
					}
					Log.InfoTag(2467777u, "Found Association for Type Descriptor: {0} , association {1}", new object[2] { item3, sqlParameter4.Value });
					sqlParameter.Value = item3;
					sqlParameter2.Value = sqlParameter4.Value;
					o14Session.ExecuteNonQuery(sqlCommand);
				}
			}
		}
	}

	internal static void FixSelfAssociations()
	{
		using SqlCommand command = new SqlCommand("SELECT [AR_TypeDescriptor].[Id] AS [TdId],\r\n      [AR_MethodInstance].[Id] AS [AssocId]\r\n  FROM [AR_TypeDescriptor] \r\nINNER JOIN [AR_Parameter] ON [AR_TypeDescriptor].[ParameterId] = [AR_Parameter].[Id]\r\nINNER JOIN [AR_Method] ON [AR_Method].[Id] = [AR_Parameter].[MethodId]\r\nINNER JOIN [AR_Identifier] ON [AR_Identifier].[EntityId] = [AR_Method].[ClassId]\r\nINNER JOIN [AR_MethodInstance] ON [AR_MethodInstance].[MethodId] = [AR_Method].[Id]\r\nWHERE [AssociationId] IS NULL AND [AR_TypeDescriptor].[IdentifierId]=[AR_Identifier].[Id] AND\r\n[AR_Parameter].[Direction] = 1\r\nAND\r\n[AR_MethodInstance].[Id] IN\r\n(SELECT [AR_AssociationMember].[AssociationId]\r\n  FROM [AR_AssociationMember]\r\nGROUP BY [AR_AssociationMember].[AssociationId] \r\nHAVING COUNT(*) = 2 AND MIN([EntityId]) = MAX([EntityId]))");
		using SqlCommand sqlCommand = new SqlCommand("UPDATE [AR_TypeDescriptor] SET [AssociationId] = @AssociationId WHERE [Id] = @Id");
		SqlParameter sqlParameter = new SqlParameter("@Id", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@AssociationId", SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter2);
		IList<KeyValuePair<int, int>> list = new List<KeyValuePair<int, int>>();
		using (SqlDataReader sqlDataReader = o14Session.ExecuteReader(command))
		{
			while (sqlDataReader.Read())
			{
				list.Add(new KeyValuePair<int, int>((int)sqlDataReader["TdId"], (int)sqlDataReader["AssocId"]));
			}
		}
		foreach (KeyValuePair<int, int> item in list)
		{
			sqlParameter.Value = item.Key;
			sqlParameter2.Value = item.Value;
			o14Session.ExecuteNonQuery(sqlCommand);
		}
	}

	internal static void FixMbsAssociations()
	{
		using SqlCommand command = new SqlCommand("SELECT [AR_TypeDescriptor].[Id] AS TDID, [AR_MethodInstance].[Id] AS ASSOCID\r\n  FROM [AR_TypeDescriptor]\r\n\tINNER JOIN [AR_Identifier] ON [AR_TypeDescriptor].[IdentifierId] = [AR_Identifier].[Id]\r\n\tINNER JOIN [AR_Parameter] ON [AR_TypeDescriptor].[ParameterId] = [AR_Parameter].[Id]\r\n\tINNER JOIN [AR_Method] ON [AR_Parameter].[MethodId] = [AR_Method].[Id]\r\n\tINNER JOIN [AR_MethodInstance] ON [AR_MethodInstance].[MethodId] = [AR_Method].[Id]\r\n\tINNER JOIN [AR_Entity] ON [AR_Method].[ClassId] = [AR_Entity].[Id] \r\nWHERE [AR_TypeDescriptor].[AssociationId] IS NULL AND [AR_Parameter].[Direction] = 1 AND [AR_MethodInstance].[Type] = 13");
		using SqlCommand sqlCommand = new SqlCommand("UPDATE [AR_TypeDescriptor] SET [AssociationId] = @AssociationId WHERE [Id] = @Id");
		SqlParameter sqlParameter = new SqlParameter("@Id", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@AssociationId", SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.Input;
		sqlCommand.Parameters.Add(sqlParameter2);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		using (SqlDataReader sqlDataReader = o14Session.ExecuteReader(command))
		{
			while (sqlDataReader.Read())
			{
				int num = (int)sqlDataReader["TDID"];
				int num2 = (int)sqlDataReader["ASSOCID"];
				Log.DebugTag(2467778u, "Found Type Descriptor: {0} , on Association {1}", new object[2] { num, num2 });
				if (!dictionary.TryGetValue(num, out var _))
				{
					dictionary.Add(num, num2);
				}
				else
				{
					dictionary[num] = -1;
				}
			}
		}
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			if (item.Value == -1)
			{
				Log.WarningTag(2467779u, "Cannot find suitable Association for TypeDescriptor with ID {0}, as there are multiple AssociationNavigators in the same Method. Manual update is necessary to ensure correct behavior.", new object[1] { item.Key });
			}
			else
			{
				sqlParameter.Value = item.Key;
				sqlParameter2.Value = item.Value;
				o14Session.ExecuteNonQuery(sqlCommand);
			}
		}
	}

	internal static void FixActionUrls()
	{
		checked
		{
			using SqlCommand command = new SqlCommand("\r\nSELECT DISTINCT AR_ActionParameter.Id, AR_Action.Id as 'ActionId', AR_Action.Url, AR_Identifier.OrdinalNumber, identifierObject.Name, AR_MetadataObject.Name as 'TypeDescriptorName'\r\nFROM AR_TypeDescriptor inner join \r\n-- Get type descriptors, and their metadata objects\r\nAR_MetadataObject on AR_TypeDescriptor.Id = AR_MetadataObject.Id inner join\r\n-- Get Paramters of those type descriptors\r\nAR_Parameter on AR_Parameter.Id = AR_TypeDescriptor.ParameterId inner join\r\n-- Get identifiers that the type descriptors point to\r\nAR_Identifier on AR_TypeDescriptor.IdentifierId = AR_Identifier.Id inner join\r\n-- Get methods that contain the parameters (which in turn contain the type descriptors) where their entity is the entity of the identifier\r\nAR_Method on AR_Method.Id = AR_Parameter.MethodId AND AR_Identifier.EntityId = AR_Method.ClassId inner join\r\n-- Get method instance of that methods which are specific finders \r\nAR_MethodInstance on AR_MethodInstance.MethodId = AR_Method.Id AND AR_MethodInstance.Type = 2 inner join\r\n-- Make sure the paramters picked are those who correspond to the return type descriptor of the method instance\r\nAR_TypeDescriptor as returnTD on AR_MethodInstance.ReturnTypeDescriptorId = returnTD.ID AND AR_Parameter.Id = returnTd.ParameterId inner join\r\n-- Pick actions for that entity\r\nAR_Action on AR_Action.EntityId = AR_Method.ClassId inner join\r\n-- Get action paramters of those actions.\r\nAR_ActionParameter on AR_Action.Id = AR_ActionParameter.ActionId inner join \r\n-- Make sure the action paramter's name matches the type descriptors name\r\nAR_MetadataObject as actionParameterObject on AR_ActionParameter.Id = actionParameterObject.Id AND actionParameterObject.Name = AR_MetadataObject.Name inner join\r\n-- Get the name of that identifier\r\nAR_MetadataObject as identifierObject on AR_Identifier.Id = identifierObject.Id\r\nWHERE AR_ActionParameter.Id NOT IN\r\n(\r\nSELECT AR_ActionParameter.Id \r\nFROM AR_ActionParameter inner join\r\nAR_Property on AR_ActionParameter.Id = AR_Property.MetadataObjectId\r\nWHERE AR_Property.Name = 'IdOrdinal'\r\n)\r\nORDER BY AR_Action.Id, AR_ActionParameter.Id");
			IList<ActionParameterInfo> list = new List<ActionParameterInfo>();
			int num = 0;
			byte b = 0;
			using (SqlDataReader sqlDataReader = o14Session.ExecuteReader(command))
			{
				while (sqlDataReader.Read())
				{
					ActionParameterInfo actionParameterInfo = new ActionParameterInfo();
					actionParameterInfo.ActionParameterId = (int)sqlDataReader["Id"];
					actionParameterInfo.ActionId = (int)sqlDataReader["ActionId"];
					actionParameterInfo.Url = (string)sqlDataReader["Url"];
					actionParameterInfo.IdentifierName = (string)sqlDataReader["Name"];
					actionParameterInfo.IdentifierOrdinal = (byte)sqlDataReader["OrdinalNumber"];
					actionParameterInfo.TypeDescriptorName = (string)sqlDataReader["TypeDescriptorName"];
					ActionParameterInfo actionParameterInfo2 = actionParameterInfo;
					if (actionParameterInfo2.ActionParameterId == num)
					{
						Log.ErrorTag(2467780u, "Error in ActionParameter with ID '{0}'. This Parameter points to two different Identifiers in different SpecificFinders. Using Identifier with ordinal '{1}' and ignoring identifier with ordinal '{2}'.", new object[3] { actionParameterInfo2.ActionParameterId, b, actionParameterInfo2.IdentifierOrdinal });
					}
					else
					{
						list.Add(actionParameterInfo2);
						num = actionParameterInfo2.ActionParameterId;
						b = actionParameterInfo2.IdentifierOrdinal;
					}
				}
			}
			IDictionary<int, IList<string>> dictionary = new Dictionary<int, IList<string>>();
			IDictionary<int, string> dictionary2 = new Dictionary<int, string>();
			IDictionary<int, bool> dictionary3 = new Dictionary<int, bool>();
			foreach (ActionParameterInfo item in list)
			{
				CreateProperty(item.ActionParameterId, "IdOrdinal", item.IdentifierOrdinal);
				if (!(item.IdentifierName != item.TypeDescriptorName) || (dictionary3.ContainsKey(item.ActionId) && dictionary3[item.ActionId]))
				{
					continue;
				}
				if (!dictionary.TryGetValue(item.ActionId, out var value))
				{
					dictionary3[item.ActionId] = false;
					string url = item.Url;
					dictionary2.Add(item.ActionId, url);
					int num2 = url.IndexOf('?');
					if (num2 <= 0)
					{
						dictionary3[item.ActionId] = true;
						continue;
					}
					value = new List<string>();
					value.Add(url.Substring(0, num2 + 1));
					if (url.Length > num2 + 2)
					{
						string text = url.Substring(num2 + 1);
						string[] array = text.Split('&');
						string[] array2 = array;
						foreach (string text2 in array2)
						{
							value.Add(string.Format(CultureInfo.InvariantCulture, "\0{0}", new object[1] { text2 }));
							value.Add("&");
						}
						value.RemoveAt(value.Count - 1);
					}
					else
					{
						dictionary3[item.ActionId] = true;
					}
					dictionary.Add(item.ActionId, value);
				}
				string text3 = string.Format(CultureInfo.InvariantCulture, "\0{0}=", new object[1] { item.TypeDescriptorName });
				bool flag = true;
				for (int j = 1; j < value.Count; j++)
				{
					if (value[j].StartsWith(text3, StringComparison.Ordinal))
					{
						value[j] = value[j].Replace(text3, string.Format(CultureInfo.InvariantCulture, "{0}=", new object[1] { item.IdentifierName }));
						flag = false;
					}
				}
				if (flag)
				{
					dictionary3[item.ActionId] = true;
				}
			}
			using SqlCommand sqlCommand = new SqlCommand("UPDATE AR_Action SET Url = @Url WHERE Id = @Id");
			SqlParameter sqlParameter = new SqlParameter("@Id", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.Input;
			sqlCommand.Parameters.Add(sqlParameter);
			SqlParameter sqlParameter2 = new SqlParameter("@Url", SqlDbType.NVarChar);
			sqlParameter2.Direction = ParameterDirection.Input;
			sqlCommand.Parameters.Add(sqlParameter2);
			foreach (int key in dictionary2.Keys)
			{
				if (dictionary3[key])
				{
					Log.WarningTag(2467781u, "Unable to upgrade URL of Action with id '{0}' because the URL could not be parsed. Manual update is necessary to ensure correct function.", new object[1] { key });
					continue;
				}
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string item2 in dictionary[key])
				{
					if (item2.Length > 0 && item2[0] == '\0')
					{
						stringBuilder.Append(item2.Substring(1));
					}
					else
					{
						stringBuilder.Append(item2);
					}
				}
				string text4 = stringBuilder.ToString();
				if (text4.Length > 2080)
				{
					Log.ErrorTag(2467782u, "Unable to upgrade URL of Action with id '{0}' because the length of the upgraded URL exceeds the limit. Manual update is necessary to ensure correct function. For your reference, the upgraded URL is: {1}", new object[2] { key, text4 });
					continue;
				}
				Log.InfoTag(2467783u, "Upgraded Url of Action with id '{0}' from '{1}' to '{2}'", new object[3]
				{
					key,
					dictionary2[key],
					text4
				});
				sqlParameter.Value = key;
				sqlParameter2.Value = text4;
				o14Session.ExecuteNonQuery(sqlCommand);
			}
		}
	}

	internal static void FixPermissions()
	{
	}
}
