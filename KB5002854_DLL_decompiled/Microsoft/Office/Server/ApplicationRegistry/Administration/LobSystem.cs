using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db;
using Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.WebService;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Administration;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class LobSystem : IndividuallySecurableMetadataObject
{
	public const string PropertyNameVersion = "Version";

	private const string SpGetSystemById = "proc_ar_GetSystemById";

	private const string SpGetEntitiesForSystemWithCount = "proc_ar_GetEntitiesForSystemWithCount";

	private const string SpCreateSystem = "proc_ar_CreateSystem";

	private const string SpUpdateSystemById = "proc_ar_UpdateSystemById";

	private const string SpDeleteSystemById = "proc_ar_DeleteSystemById";

	private const string SpGetDependentEntitiesForEntity = "proc_ar_GetDependentEntitiesForEntity";

	internal const string ColNameSystemUtilityTypeName = "SystemUtilityTypeName";

	internal const string ColNameConnectionManagerTypeName = "ConnectionFactoryTypeName";

	internal const string ColNameEntityInstanceTypeName = "SystemEntityTypeName";

	internal const string ColNameEntityId = "EntityId";

	internal const string ParamNameSystemUtilityTypeName = "@SystemUtilityTypeName";

	internal const string ParamNameConnectionManagerTypeName = "@ConnectionManagerTypeName";

	internal const string ParamNameEntityInstanceTypeName = "@EntityInstanceTypeName";

	internal const string ParamNameEntityId = "@EntityId";

	private string systemVersion;

	private EntityCollection entityCollection;

	private string systemUtilityTypeName;

	private string connectionManagerTypeName;

	private string entityInstanceTypeName;

	private LobSystemInstanceCollection lobSystemInstanceCollection;

	public string SystemVersion
	{
		get
		{
			return systemVersion;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			Version version = new Version(value);
			systemVersion = version.ToString();
		}
	}

	public string SystemUtilityTypeName
	{
		get
		{
			return systemUtilityTypeName;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value.Length == 0)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8699), "value");
			}
			if (value.Length > 255)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8700), "value");
			}
			Type type = null;
			try
			{
				type = Type.GetType(value, throwOnError: true);
			}
			catch (TypeLoadException innerException)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8701), "value", innerException);
			}
			catch (FileNotFoundException innerException2)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8702), "value", innerException2);
			}
			catch (FileLoadException innerException3)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8703), "value", innerException3);
			}
			if (!typeof(ISystemUtility).IsAssignableFrom(type))
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8696), "value");
			}
			systemUtilityTypeName = value;
		}
	}

	public string ConnectionManagerTypeName
	{
		get
		{
			return connectionManagerTypeName;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value.Length == 0)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8699), "value");
			}
			if (value.Length > 255)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8700), "value");
			}
			Type type = null;
			try
			{
				type = Type.GetType(value, throwOnError: true);
			}
			catch (TypeLoadException innerException)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8701), "value", innerException);
			}
			catch (FileNotFoundException innerException2)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8702), "value", innerException2);
			}
			catch (FileLoadException innerException3)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8703), "value", innerException3);
			}
			if (!typeof(IConnectionManager).IsAssignableFrom(type))
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8697), "value");
			}
			connectionManagerTypeName = value;
		}
	}

	public string EntityInstanceTypeName
	{
		get
		{
			return entityInstanceTypeName;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value.Length == 0)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8699), "value");
			}
			if (value.Length > 255)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8700), "value");
			}
			Type type = null;
			try
			{
				type = Type.GetType(value, throwOnError: true);
			}
			catch (TypeLoadException innerException)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8701), "value", innerException);
			}
			catch (FileNotFoundException innerException2)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8702), "value", innerException2);
			}
			catch (FileLoadException innerException3)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8703), "value", innerException3);
			}
			if (!typeof(IEntityInstance).IsAssignableFrom(type))
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8698), "value");
			}
			entityInstanceTypeName = value;
		}
	}

	public EntityCollection Entities => entityCollection;

	public LobSystemInstanceCollection LobSystemInstances => lobSystemInstanceCollection;

	internal LobSystem(uint id, string name, bool isCached, int version, string systemUtilityTypeName, string connectionManagerTypeName, string entityInstanceTypeName, string systemVersion)
		: base(id, name, isCached, version)
	{
		SystemUtilityTypeName = systemUtilityTypeName;
		ConnectionManagerTypeName = connectionManagerTypeName;
		EntityInstanceTypeName = entityInstanceTypeName;
		SystemVersion = systemVersion;
		entityCollection = new EntityCollection(this);
		lobSystemInstanceCollection = new LobSystemInstanceCollection(this);
	}

	public EntityCollection GetEntitiesLikeName(string nameQuery)
	{
		return new EntityCollection(this, nameQuery);
	}

	internal string GetDisplayTypeName()
	{
		string text = "";
		if (SystemUtilityTypeName.StartsWith("Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Sap.SapNetConnectorSystemUtility", StringComparison.Ordinal))
		{
			return StringResourceManager.GetString((LocStringId)8582);
		}
		if (SystemUtilityTypeName.StartsWith("Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.WebService.WebServiceSystemUtility", StringComparison.Ordinal))
		{
			return StringResourceManager.GetString((LocStringId)8580);
		}
		if (SystemUtilityTypeName.StartsWith("Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db.DbSystemUtility", StringComparison.Ordinal))
		{
			return StringResourceManager.GetString((LocStringId)8583);
		}
		return SystemUtilityTypeName;
	}

	internal string GetAuthenticationPropertyName()
	{
		string result = "";
		string displayTypeName = GetDisplayTypeName();
		if (displayTypeName.Equals(StringResourceManager.GetString((LocStringId)8583), StringComparison.Ordinal))
		{
			result = "DBAuthenticationMode";
		}
		else if (displayTypeName.Equals(StringResourceManager.GetString((LocStringId)8580), StringComparison.Ordinal))
		{
			result = "WebServiceAuthenticationMode";
		}
		return result;
	}

	internal string GetAuthenticationDisplayName(int intVal)
	{
		string result = StringResourceManager.GetString((LocStringId)8581);
		string displayTypeName = GetDisplayTypeName();
		if (displayTypeName.Equals(StringResourceManager.GetString((LocStringId)8583), StringComparison.Ordinal))
		{
			result = ((DbAuthenticationMode)intVal).ToString();
		}
		else if (displayTypeName.Equals(StringResourceManager.GetString((LocStringId)8580), StringComparison.Ordinal))
		{
			result = ((HttpAuthenticationMode)intVal).ToString();
		}
		return result;
	}

	public static LobSystem GetById(uint id)
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetSystemById");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@MetadataObjectId", id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				return new LobSystem(Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], (string)sqlDataReader["SystemUtilityTypeName"], (string)sqlDataReader["ConnectionFactoryTypeName"], (string)sqlDataReader["SystemEntityTypeName"], "1.0");
			}
			throw new MetadataObjectNotFoundException(typeof(LobSystem), string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8584), new object[1] { id.ToString(CultureInfo.CurrentCulture) }));
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}

	internal static LobSystem Create(string name, bool isCached, string systemUtilityTypeName, string connectionManagerTypeName, string entityInstanceTypeName)
	{
		if (!ApplicationRegistry.Instance.GetAccessControlList().AccessCheck(BdcRights.Edit))
		{
			throw new AccessDeniedException(ApplicationRegistry.Instance.GetAccessControlList(), ApplicationRegistry.Instance.GetType(), ApplicationRegistry.Instance.Name);
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8586), new object[1] { "LobSystem" }), "name");
		}
		if (name.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8587), new object[1] { "LobSystem" }), "name");
		}
		if (string.IsNullOrEmpty(systemUtilityTypeName))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8699), "systemUtilityTypeName");
		}
		if (systemUtilityTypeName.Length > 255)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8700), "systemUtilityTypeName");
		}
		if (string.IsNullOrEmpty(connectionManagerTypeName))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8699), "connectionManagerTypeName");
		}
		if (connectionManagerTypeName.Length > 255)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8700), "connectionManagerTypeName");
		}
		if (string.IsNullOrEmpty(entityInstanceTypeName))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8699), "entityInstanceTypeName");
		}
		if (entityInstanceTypeName.Length > 255)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8700), "entityInstanceTypeName");
		}
		Type type = null;
		try
		{
			type = Type.GetType(systemUtilityTypeName, throwOnError: true);
		}
		catch (TypeLoadException innerException)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8701), "systemUtilityTypeName", innerException);
		}
		catch (FileNotFoundException innerException2)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8702), "systemUtilityTypeName", innerException2);
		}
		catch (FileLoadException innerException3)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8703), "systemUtilityTypeName", innerException3);
		}
		if (!typeof(ISystemUtility).IsAssignableFrom(type))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8696), "systemUtilityTypeName");
		}
		Type type2 = null;
		try
		{
			type2 = Type.GetType(connectionManagerTypeName, throwOnError: true);
		}
		catch (TypeLoadException innerException4)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8701), "connectionManagerTypeName", innerException4);
		}
		catch (FileNotFoundException innerException5)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8702), "connectionManagerTypeName", innerException5);
		}
		catch (FileLoadException innerException6)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8703), "connectionManagerTypeName", innerException6);
		}
		if (!typeof(IConnectionManager).IsAssignableFrom(type2))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8697), "connectionManagerTypeName");
		}
		Type type3;
		try
		{
			type3 = Type.GetType(entityInstanceTypeName, throwOnError: true);
		}
		catch (TypeLoadException innerException7)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8701), "entityInstanceTypeName", innerException7);
		}
		catch (FileNotFoundException innerException8)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8702), "entityInstanceTypeName", innerException8);
		}
		catch (FileLoadException innerException9)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8703), "entityInstanceTypeName", innerException9);
		}
		if (!typeof(IEntityInstance).IsAssignableFrom(type3))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8698), "entityInstanceTypeName");
		}
		SqlCommand sqlCommand = new SqlCommand("proc_ar_CreateSystem");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		MetadataObject.CreateInternal(sqlCommand, name, isCached);
		SqlParameter sqlParameter = new SqlParameter("@SystemUtilityTypeName", systemUtilityTypeName);
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@ConnectionManagerTypeName", connectionManagerTypeName);
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@EntityInstanceTypeName", entityInstanceTypeName);
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		uint num2 = 0u;
		switch (num)
		{
		case 0:
			num2 = Convert.ToUInt32((int)sqlCommand.Parameters["@CreatedId"].Value);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.LobSystem), objectCache: false);
			return GetById(num2);
		case -1:
			throw new DuplicateMetadataObjectException(name, "name", typeof(LobSystem));
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), typeof(LobSystem));
		}
	}

	public override void Read()
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetSystemById");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		ReadInternal(sqlCommand);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				base.Name = (string)sqlDataReader["Name"];
				base.IsCached = (bool)sqlDataReader["IsCached"];
				version = (int)sqlDataReader["Version"];
				SystemUtilityTypeName = (string)sqlDataReader["SystemUtilityTypeName"];
				ConnectionManagerTypeName = (string)sqlDataReader["ConnectionFactoryTypeName"];
				EntityInstanceTypeName = (string)sqlDataReader["SystemEntityTypeName"];
				return;
			}
			throw new MetadataObjectNotFoundException(typeof(LobSystem), string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8584), new object[1] { base.Id.ToString(CultureInfo.CurrentCulture) }));
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}

	public override void Update()
	{
		FormDigestWrapper.ValidateFormDigest();
		base.Update();
		SqlCommand sqlCommand = new SqlCommand("proc_ar_UpdateSystemById");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		UpdateInternal(sqlCommand);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		switch (num)
		{
		case 0:
			version = (int)sqlCommand.Parameters["@Version"].Value;
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.LobSystem), objectCache: true);
			break;
		case -1:
			throw new DuplicateMetadataObjectException(base.Name, "Name", GetType());
		case -2:
			throw new MetadataObjectNotFoundException(GetType(), "Id=" + base.Id);
		case -4:
			throw new InvalidMetadataObjectException(base.Id, base.Name, StringResourceManager.GetString((LocStringId)8719), GetType());
		case -6:
			throw new ConcurrentModificationException(base.Id, GetType());
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), GetType());
		}
	}

	protected override void UpdateInternal(SqlCommand sqlCmd)
	{
		base.UpdateInternal(sqlCmd);
		SqlParameter sqlParameter = new SqlParameter("@SystemUtilityTypeName", systemUtilityTypeName);
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlCmd.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@ConnectionManagerTypeName", connectionManagerTypeName);
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlCmd.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@EntityInstanceTypeName", entityInstanceTypeName);
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlCmd.Parameters.Add(sqlParameter);
	}

	public override void Delete()
	{
		FormDigestWrapper.ValidateFormDigest();
		base.Delete();
		foreach (Entity entity in Entities)
		{
			entity.Delete();
		}
		foreach (LobSystemInstance lobSystemInstance in LobSystemInstances)
		{
			lobSystemInstance.Delete();
		}
		SqlCommand sqlCommand = new SqlCommand("proc_ar_DeleteSystemById");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		DeleteInternal(sqlCommand);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		switch (num)
		{
		case -2:
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8590), new object[3]
			{
				"LobSystem",
				base.Name,
				base.Id.ToString(CultureInfo.CurrentCulture)
			}), GetType(), "Id=" + base.Id.ToString(CultureInfo.CurrentCulture));
		case -5:
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8593), new object[3] { "LobSystem", base.Name, base.Id }));
		case -6:
			throw new ConcurrentModificationException(base.Id, GetType());
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), GetType());
		case 0:
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.LobSystem), objectCache: true);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.LobSystem), objectCache: false);
			break;
		}
	}

	public static LobSystem MergeXml(XmlReader xmlReader, ParseContext context, PackageContents packageContents)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8717), "packageContents");
		}
		LobSystem lobSystem = null;
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name != null && xmlReader.Name.Equals("LobSystem") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals("http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog"))
		{
			string text = MetadataObject.ReadXmlName(xmlReader, context);
			LobSystemCollection lobSystemsLikeName = ApplicationRegistry.Instance.GetLobSystemsLikeName(text);
			foreach (LobSystem item in lobSystemsLikeName)
			{
				if (item.Name.Equals(text))
				{
					lobSystem = item;
					break;
				}
			}
			if (lobSystem == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8726), new object[2]
				{
					typeof(LobSystem).Name,
					text
				}));
			}
			context.ImportedLobSystem = lobSystem;
			xmlReader.Read();
			lobSystem.ReadXmlLocalizedNames(xmlReader, context, (packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames);
			lobSystem.ReadXmlProperties(xmlReader, context, (packageContents & PackageContents.Properties) == PackageContents.Properties);
			lobSystem.ReadXmlSecurity(xmlReader, context, (packageContents & PackageContents.Permissions) == PackageContents.Permissions);
			ReadChildren(xmlReader, lobSystem, context, packageContents);
			return lobSystem;
		}
		throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8600), "LobSystem", "http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog", xmlReader.Name, xmlReader.NamespaceURI));
	}

	public static LobSystem ReadXml(XmlReader xmlReader, ParseContext context, PackageContents packageContents)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		LobSystem lobSystem = null;
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name != null && xmlReader.Name.Equals("LobSystem") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals("http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog"))
		{
			string text = MetadataObject.ReadXmlName(xmlReader, context);
			string text2 = MetadataObject.ReadXmlDisplayName(xmlReader, context);
			bool flag = MetadataObject.ReadXmlIsCached(xmlReader, context);
			string text3 = null;
			string text4 = null;
			string text5 = null;
			string attribute = xmlReader.GetAttribute("Type");
			if (attribute != null)
			{
				if (attribute.Equals("database", StringComparison.OrdinalIgnoreCase) || attribute.Equals("db", StringComparison.OrdinalIgnoreCase))
				{
					text3 = typeof(DbSystemUtility).FullName;
					text4 = typeof(DbConnectionManager).FullName;
					text5 = typeof(DbEntityInstance).FullName;
				}
				else if (attribute.Equals("webservice", StringComparison.OrdinalIgnoreCase) || attribute.Equals("ws", StringComparison.OrdinalIgnoreCase))
				{
					text3 = typeof(WebServiceSystemUtility).FullName;
					text4 = typeof(WebServiceConnectionManager).FullName;
					text5 = typeof(WebServiceEntityInstance).FullName;
				}
				else
				{
					MetadataObject.ResolveInvalidAttribute("Type", attribute, xmlReader, context);
				}
			}
			else
			{
				text3 = xmlReader.GetAttribute("SystemUtility");
				if (text3 == null)
				{
					MetadataObject.ResolveMissingAttribute("SystemUtility", xmlReader, context);
				}
				text4 = xmlReader.GetAttribute("ConnectionManager");
				if (text4 == null)
				{
					MetadataObject.ResolveMissingAttribute("ConnectionManager", xmlReader, context);
				}
				text5 = xmlReader.GetAttribute("EntityInstance");
				if (text5 == null)
				{
					MetadataObject.ResolveMissingAttribute("EntityInstance", xmlReader, context);
				}
			}
			string attribute2 = xmlReader.GetAttribute("Version");
			if (attribute2 == null)
			{
				throw new PackageFormatException(StringResourceManager.GetString((LocStringId)8704), context);
			}
			PerformVersionCheck(attribute2, text);
			lobSystem = (context.ImportedLobSystem = ApplicationRegistry.Instance.LobSystems.Create(text, flag, text3, text4, text5));
			xmlReader.Read();
			lobSystem.ReadXmlLocalizedNames(xmlReader, context, (packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames);
			lobSystem.ReadXmlProperties(xmlReader, context, (packageContents & PackageContents.Properties) == PackageContents.Properties);
			lobSystem.ReadXmlSecurity(xmlReader, context, (packageContents & PackageContents.Permissions) == PackageContents.Permissions);
			lobSystem.DefaultDisplayName = ((text2 != null) ? text2 : text);
			lobSystem.Properties.Add("Version", attribute2);
			ReadChildren(xmlReader, lobSystem, context, packageContents);
			context.EnsureAllDefaultValuesWritten();
			return lobSystem;
		}
		throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8600), "LobSystem", "http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog", xmlReader.Name, xmlReader.NamespaceURI));
	}

	private static void ReadChildren(XmlReader xmlReader, LobSystem lobSystem, ParseContext context, PackageContents packageContents)
	{
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name.Equals("LobSystemInstances"))
		{
			xmlReader.Read();
			do
			{
				if ((packageContents & PackageContents.Model) == PackageContents.Model)
				{
					LobSystemInstance.ReadXml(xmlReader, context, lobSystem, packageContents);
				}
				else
				{
					LobSystemInstance.MergeXml(xmlReader, context, lobSystem, packageContents);
				}
			}
			while (xmlReader.Name.Equals("LobSystemInstance") && xmlReader.NodeType == XmlNodeType.Element);
			if (xmlReader.Name.Equals("LobSystemInstances") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
		}
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name.Equals("Entities"))
		{
			xmlReader.Read();
			do
			{
				if ((packageContents & PackageContents.Model) == PackageContents.Model)
				{
					Entity.ReadXml(xmlReader, context, lobSystem, packageContents);
				}
				else
				{
					Entity.MergeXml(xmlReader, context, lobSystem, packageContents);
				}
			}
			while (xmlReader.Name.Equals("Entity") && xmlReader.NodeType == XmlNodeType.Element);
			if (xmlReader.Name.Equals("Entities") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
		}
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name.Equals("Associations"))
		{
			xmlReader.Read();
			do
			{
				Association association = null;
				association = (((packageContents & PackageContents.Model) != PackageContents.Model) ? Association.MergeXml(xmlReader, context, lobSystem, packageContents) : Association.ReadXml(xmlReader, context, lobSystem, packageContents));
				context.WriteAssociationDefaultValues(association);
			}
			while (xmlReader.Name.Equals("Association") && xmlReader.NodeType == XmlNodeType.Element);
			if (xmlReader.Name.Equals("Associations") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
				xmlReader.Read();
			}
		}
	}

	public override void WriteXml(XmlWriter xmlWriter, PackageContents packageContents)
	{
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		xmlWriter.WriteStartElement("LobSystem", "http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog");
		xmlWriter.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			xmlWriter.WriteAttributeString("schemaLocation", "http://www.w3.org/2001/XMLSchema-instance", "http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog BDCMetadata.xsd");
			if (typeof(DbSystemUtility).FullName.Contains(SystemUtilityTypeName))
			{
				xmlWriter.WriteAttributeString("Type", "Database");
			}
			else if (typeof(WebServiceSystemUtility).FullName.Contains(SystemUtilityTypeName))
			{
				xmlWriter.WriteAttributeString("Type", "WebService");
			}
			else
			{
				xmlWriter.WriteAttributeString("SystemUtility", SystemUtilityTypeName);
				xmlWriter.WriteAttributeString("ConnectionManager", ConnectionManagerTypeName);
				xmlWriter.WriteAttributeString("EntityInstance", EntityInstanceTypeName);
			}
			IList<Property> list = new List<Property>(base.Properties);
			bool flag = false;
			foreach (Property item in list)
			{
				if (item.Name.Equals("Version"))
				{
					xmlWriter.WriteAttributeString("Version", item.Value.ToString());
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				xmlWriter.WriteAttributeString("Version", "1.0.0.0");
			}
		}
		else
		{
			xmlWriter.WriteAttributeString("schemaLocation", "http://www.w3.org/2001/XMLSchema-instance", "http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog BDCMetadataResource.xsd");
		}
		base.WriteXml(xmlWriter, packageContents);
		IList<LobSystemInstance> list2 = new List<LobSystemInstance>(LobSystemInstances);
		if (list2.Count > 0)
		{
			xmlWriter.WriteStartElement("LobSystemInstances");
			foreach (LobSystemInstance lobSystemInstance in LobSystemInstances)
			{
				lobSystemInstance.WriteXml(xmlWriter, packageContents);
			}
			xmlWriter.WriteEndElement();
		}
		IDictionary<string, Association> dictionary = new Dictionary<string, Association>();
		IList<Entity> list3 = SortByDependencies(Entities);
		if (list3.Count > 0)
		{
			xmlWriter.WriteStartElement("Entities");
			foreach (Entity item2 in list3)
			{
				item2.WriteXml(xmlWriter, packageContents);
				foreach (Association item3 in item2.AssociationsWithEntityAsDestination)
				{
					dictionary[item3.Name] = item3;
				}
				foreach (Association item4 in item2.AssociationsWithEntityAsSource)
				{
					dictionary[item4.Name] = item4;
				}
			}
			xmlWriter.WriteEndElement();
		}
		if (dictionary.Count > 0)
		{
			xmlWriter.WriteStartElement("Associations");
			foreach (Association value in dictionary.Values)
			{
				value.WriteXml(xmlWriter, packageContents);
			}
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
	}

	private static IList<Entity> SortByDependencies(EntityCollection entities)
	{
		IList<Entity> list = new List<Entity>();
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetDependentEntitiesForEntity");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter();
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlParameter.ParameterName = "@EntityId";
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		IDictionary<uint, int> dictionary = new Dictionary<uint, int>();
		IList<uint> list2 = new List<uint>();
		IList<IList<uint>> list3 = new List<IList<uint>>();
		int num = 0;
		checked
		{
			foreach (Entity entity in entities)
			{
				dictionary[entity.Id] = num++;
				list2.Add(0u);
				list3.Add(new List<uint>(1));
			}
			foreach (KeyValuePair<uint, int> item in dictionary)
			{
				uint key = item.Key;
				SqlDataReader sqlDataReader = null;
				try
				{
					sqlParameter.Value = key;
					sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
					while (sqlDataReader.Read())
					{
						uint key2 = Convert.ToUInt32((int)sqlDataReader["EntityId"]);
						IList<uint> list4 = list3[dictionary[key2]];
						list4.Add(key);
						list2[dictionary[key]]++;
					}
				}
				finally
				{
					sqlDataReader?.Close();
				}
			}
			Queue<uint> queue = new Queue<uint>();
			foreach (KeyValuePair<uint, int> item2 in dictionary)
			{
				uint key3 = item2.Key;
				int value = item2.Value;
				if (list2[value] == 0)
				{
					queue.Enqueue(key3);
				}
			}
			while (queue.Count > 0)
			{
				uint key4 = queue.Dequeue();
				list.Add(Entity.GetById(key4));
				foreach (uint item3 in list3[dictionary[key4]])
				{
					list2[dictionary[item3]]--;
					if (list2[dictionary[item3]] == 0)
					{
						queue.Enqueue(item3);
					}
				}
			}
			bool flag = false;
			string text = "There was a cyclic dependency in the following set of Entities:\n";
			foreach (KeyValuePair<uint, int> item4 in dictionary)
			{
				if (list2[dictionary[item4.Key]] != 0)
				{
					text = text + "  Entity with Name '" + Entity.GetById(item4.Key).Name + "'\n";
					flag = true;
				}
			}
			text += "\n";
			if (flag)
			{
				throw new InvalidMetadataObjectException(text);
			}
			if (list.Count != dictionary.Count)
			{
				throw new InvalidProgramException(StringResourceManager.GetString((LocStringId)9010));
			}
			return list;
		}
	}

	private static void PerformVersionCheck(string versionString, string lobSystemName)
	{
		LobSystem lobSystem = null;
		foreach (LobSystem lobSystem2 in ApplicationRegistry.Instance.LobSystems)
		{
			if (lobSystem2.Name.Equals(lobSystemName))
			{
				lobSystem = lobSystem2;
				break;
			}
		}
		if (lobSystem != null)
		{
			Version version = null;
			try
			{
				version = new Version(versionString);
			}
			catch (FormatException inner)
			{
				throw new PackageFormatException(StringResourceManager.GetString((LocStringId)8705), inner);
			}
			catch (ArgumentException inner2)
			{
				throw new PackageFormatException(StringResourceManager.GetString((LocStringId)8705), inner2);
			}
			string text = null;
			foreach (Property property in lobSystem.Properties)
			{
				if (property.Name.Equals("Version"))
				{
					text = property.Value.ToString();
					break;
				}
			}
			Version version2 = null;
			try
			{
				version2 = new Version(text);
			}
			catch (FormatException innerException)
			{
				throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8705), innerException);
			}
			catch (ArgumentException innerException2)
			{
				throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8705), innerException2);
			}
			if (version2.CompareTo(version) >= 0)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8706), new object[1] { lobSystem.Name }));
			}
			lobSystem.Delete();
		}
		else
		{
			new Version(versionString);
		}
	}

	protected override IList<IndividuallySecurableMetadataObject> GetIndividuallySecurableMetadataObjectChildren()
	{
		IList<IndividuallySecurableMetadataObject> list = new List<IndividuallySecurableMetadataObject>();
		foreach (Entity entity in Entities)
		{
			list.Add(entity);
		}
		return list;
	}
}
