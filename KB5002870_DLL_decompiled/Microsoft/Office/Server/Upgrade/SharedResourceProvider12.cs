using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Principal;
using System.Xml;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.GlobalEnums;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Upgrade;

[Guid("88274713-F433-4C0D-9814-3A872A251E48")]
[Obsolete("This object will be removed in the next version of the product.", false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SharedResourceProvider12 : SPPersistedUpgradableObject
{
	private sealed class SPPersistedObjectCollection : SPPersistedChildCollection<SPPersistedObject>
	{
		internal SPPersistedObjectCollection(SPPersistedObject obj)
			: base(obj)
		{
		}
	}

	private const string ObjectNode = "object";

	private const string FieldNode = "field";

	private const string ItemNode = "item";

	private const string NullItemNode = "null";

	private const string NameAttribute = "name";

	private const string TypeAttribute = "type";

	private const string ItemTypeAttribute = "itemType";

	private const string NullType = "null";

	private const string IntType = "int";

	private const string FloatType = "float";

	private const string BoolType = "boolean";

	private const string StringType = "string";

	private const string GuidType = "guid";

	private const string ListType = "list";

	[Persisted]
	private bool m_IsDefault;

	[Persisted]
	private string m_ServiceDatabaseConnectionString;

	[Persisted]
	private string m_ApplicationName;

	[Persisted]
	private Guid m_ApplicationId;

	[Persisted]
	private byte[] m_TripleDESKey;

	[Persisted]
	private string m_ProcessAccountSid;

	[Persisted]
	private List<ProjectSite12> m_ProjectSites12;

	[Persisted]
	private Guid m_ApplicationPoolId;

	private bool IsDefault => m_IsDefault;

	internal SqlSession ServiceDatabaseSqlSession => new SqlSession(m_ServiceDatabaseConnectionString, SPFeatureId.SPDatabase_Service);

	public string ServiceDatabaseConnectionString => m_ServiceDatabaseConnectionString;

	public string ApplicationName => m_ApplicationName;

	public Guid ApplicationId => m_ApplicationId;

	public SPProcessAccount ProcessAccount => SPProcessAccount.LookupManagedAccount(new SecurityIdentifier(m_ProcessAccountSid));

	public SPIisWebServiceApplicationPool ApplicationPool => (SPIisWebServiceApplicationPool)((SPPersistedObject)this).Farm.GetObject(m_ApplicationPoolId);

	public byte[] TripleDESKey => m_TripleDESKey;

	public SPServiceApplicationProxyGroup ProxyGroup
	{
		get
		{
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Expected O, but got Unknown
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Expected O, but got Unknown
			SPServiceApplicationProxyGroup val;
			if (IsDefault)
			{
				val = SPServiceApplicationProxyGroup.Default;
			}
			else
			{
				val = (SPServiceApplicationProxyGroup)((SPPersistedObject)this).Farm.GetObject(((SPPersistedObject)this).Name, ((SPPersistedObject)((SPPersistedObject)this).Farm).Id, typeof(SPServiceApplicationProxyGroup));
				if ((SPPersistedObject)null == (SPPersistedObject)(object)val)
				{
					val = new SPServiceApplicationProxyGroup(((SPPersistedObject)this).Name, ((SPPersistedObject)this).Farm);
				}
			}
			return val;
		}
	}

	public IList<ProjectSite12> ProjectSites12 => m_ProjectSites12;

	public SharedResourceProvider12()
	{
	}

	internal SharedResourceProvider12(SPFarm parent, SharedResourceProvider sharedResourceProvider, bool isDefault, SPIisWebServiceApplicationPool applicationPool)
		: base(((SPPersistedObject)sharedResourceProvider).Name, (SPPersistedObject)(object)parent)
	{
		if ((SPPersistedObject)null == (SPPersistedObject)(object)sharedResourceProvider)
		{
			throw new ArgumentNullException("sharedResourceProvider");
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)applicationPool)
		{
			throw new ArgumentNullException("applicationPool");
		}
		SharedDatabase serviceDatabase = sharedResourceProvider.ServiceDatabase;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)serviceDatabase)
		{
			throw new ArgumentException("Invalid service database", "sharedResourceProvider");
		}
		if (string.IsNullOrEmpty(((SPDatabase)serviceDatabase).DatabaseConnectionString))
		{
			throw new ArgumentException("Invalid service database connection string", "sharedResourceProvider");
		}
		m_ServiceDatabaseConnectionString = ((SPDatabase)serviceDatabase).DatabaseConnectionString;
		m_IsDefault = isDefault;
		m_ApplicationId = sharedResourceProvider.ApplicationId;
		m_ApplicationName = sharedResourceProvider.ApplicationName;
		string userName = sharedResourceProvider.UserName;
		m_ProcessAccountSid = ((SecurityIdentifier)new NTAccount(userName).Translate(typeof(SecurityIdentifier))).ToString();
		m_TripleDESKey = sharedResourceProvider.TripleDESKey;
		m_ApplicationPoolId = ((SPPersistedObject)applicationPool).Id;
		SPPersistedObjectCollection srpChildCollection = new SPPersistedObjectCollection((SPPersistedObject)(object)sharedResourceProvider);
		m_ProjectSites12 = MigrateProjectSites12(srpChildCollection);
	}

	public void CloneServiceDatabase(string newDatabaseName)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(ServiceDatabaseConnectionString);
		ULS.SendTraceTag(942762550u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Starting cloning of SharedResourceProvider database '{0}' to new database '{1}'", sqlConnectionStringBuilder.InitialCatalog, newDatabaseName);
		SharedDatabaseCloner sharedDatabaseCloner = new SharedDatabaseCloner(sqlConnectionStringBuilder.InitialCatalog, sqlConnectionStringBuilder.ConnectionString);
		sharedDatabaseCloner.Clone(newDatabaseName);
		ULS.SendTraceTag(942762551u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Finished cloning of SharedResourceProvider database '{0}' to new database '{1}'", sqlConnectionStringBuilder.InitialCatalog, newDatabaseName);
	}

	public IDictionary<string, object> GetSharedObjectProperties(Guid sharedApplicationId)
	{
		Dictionary<string, object> result = null;
		SqlCommand sqlCommand = new SqlCommand("dbo.proc_MIP_GetObject");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.ReturnValue;
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@ObjectId", SqlDbType.UniqueIdentifier);
		sqlParameter2.Value = sharedApplicationId;
		using (SqlDataReader sqlDataReader = ServiceDatabaseSqlSession.ExecuteReader(sqlCommand, CommandBehavior.SequentialAccess | CommandBehavior.CloseConnection))
		{
			if (sqlDataReader.Read())
			{
				string s = sqlDataReader.GetString(2);
				using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				result = GetProperties(xmlTextReader);
			}
		}
		if ((int)sqlParameter.Value != 0)
		{
			throw new DatabaseException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("StoredProcedureException"), new object[2]
			{
				(int)sqlParameter.Value,
				sqlCommand.CommandText
			}));
		}
		return result;
	}

	private static Dictionary<string, object> GetProperties(XmlReader reader)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		string text = null;
		string text2 = null;
		while (reader.Read())
		{
			XmlNodeType nodeType = reader.NodeType;
			if (nodeType != XmlNodeType.Element || string.Compare(reader.Name, "field", StringComparison.Ordinal) != 0)
			{
				continue;
			}
			text = reader.GetAttribute("name");
			text2 = reader.GetAttribute("type");
			if (text != null)
			{
				if (string.Compare(text2, "list", StringComparison.Ordinal) == 0)
				{
					text2 = reader.GetAttribute("itemType");
					dictionary[text] = DeserializeList(reader, text2);
				}
				else
				{
					dictionary[text] = DeserializeField(reader, text2);
				}
			}
		}
		return dictionary;
	}

	private static IList DeserializeList(XmlReader reader, string itemType)
	{
		IList list = itemType switch
		{
			"null" => null, 
			"string" => new List<string>(), 
			"int" => new List<int>(), 
			"float" => new List<float>(), 
			"guid" => new List<Guid>(), 
			_ => throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("UnsupportedListTypeException"), new object[1] { itemType })), 
		};
		if (reader.IsEmptyElement)
		{
			return list;
		}
		while (reader.Read())
		{
			switch (reader.NodeType)
			{
			case XmlNodeType.Element:
				if (string.Compare(reader.Name, "item", StringComparison.Ordinal) == 0)
				{
					list.Add(DeserializeField(reader, itemType));
				}
				else if (string.Compare(reader.Name, "null", StringComparison.Ordinal) == 0)
				{
					list.Add(null);
				}
				break;
			case XmlNodeType.EndElement:
				if (string.Compare(reader.Name, "field", StringComparison.Ordinal) == 0)
				{
					return list;
				}
				break;
			}
		}
		return list;
	}

	private static object DeserializeField(XmlReader reader, string type)
	{
		return type switch
		{
			"null" => null, 
			"string" => reader.ReadString(), 
			"int" => XmlConvert.ToInt32(reader.ReadString()), 
			"float" => XmlConvert.ToSingle(reader.ReadString()), 
			"guid" => XmlConvert.ToGuid(reader.ReadString()), 
			"boolean" => XmlConvert.ToBoolean(reader.ReadString()), 
			_ => throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("UnsupportedDataTypeException"), new object[1] { type })), 
		};
	}

	private static List<ProjectSite12> MigrateProjectSites12(SPPersistedObjectCollection srpChildCollection)
	{
		ProjectSite12Factory projectSite12Factory = new ProjectSite12Factory();
		List<ProjectSite12> list = new List<ProjectSite12>();
		foreach (SPPersistedObject item in (SPPersistedObjectCollection<SPPersistedObject>)(object)srpChildCollection)
		{
			if (projectSite12Factory.CloneProjectSiteState((SPAutoSerializingObject)(object)item, out var target))
			{
				list.Add(target);
			}
		}
		return list;
	}
}
