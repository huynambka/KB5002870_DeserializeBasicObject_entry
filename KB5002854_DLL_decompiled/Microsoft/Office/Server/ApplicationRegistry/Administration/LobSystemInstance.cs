using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;
using Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.WebService;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Administration;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class LobSystemInstance : AccessControlledMetadataObject
{
	private const string SpGetSystemInstanceById = "proc_ar_GetSystemInstanceById";

	private const string SpCreateSystemInstance = "proc_ar_CreateSystemInstance";

	private const string SpUpdateSystemInstanceById = "proc_ar_UpdateSystemInstanceById";

	private const string SpDeleteSystemInstanceById = "proc_ar_DeleteSystemInstanceById";

	internal const string ColNameSystemId = "SystemId";

	internal const string ParamNameSystemId = "@SystemId";

	internal const string NumberOfConnectionsPropertyName = "NumberOfConnections";

	private const int MaxLobSystemInstancesPerLobSystem = 300;

	private uint lobSystemId;

	public string AuthenticationType
	{
		get
		{
			LobSystem lobSystem = LobSystem;
			Property property = GetProperty(lobSystem.GetAuthenticationPropertyName());
			if (property == null)
			{
				return null;
			}
			if (property.Value is int)
			{
				return lobSystem.GetAuthenticationDisplayName((int)property.Value);
			}
			throw new InvalidMetadataPropertyException(property.Name, base.Name, GetType());
		}
	}

	public bool IsThrottlingEnabled => MaximumConnections != -1;

	public int MaximumConnections
	{
		get
		{
			Property property = GetProperty("NumberOfConnections");
			if (property == null)
			{
				return -1;
			}
			if (property.Value is int)
			{
				return (int)property.Value;
			}
			throw new InvalidMetadataPropertyException(property.Name, base.Name, GetType());
		}
	}

	public LobSystem LobSystem
	{
		get
		{
			return LobSystem.GetById(lobSystemId);
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			lobSystemId = value.Id;
		}
	}

	internal LobSystemInstance(uint id, string name, bool isCached, int version, uint lobSystemId)
		: base(id, name, isCached, version)
	{
		this.lobSystemId = lobSystemId;
		if (this.lobSystemId == 0)
		{
			throw new ArgumentOutOfRangeException("id");
		}
	}

	public static LobSystemInstance GetById(uint id)
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetSystemInstanceById");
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
				LobSystemInstance lobSystemInstance = new LobSystemInstance(id, (string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], Convert.ToUInt32((int)sqlDataReader["SystemId"]));
				_ = lobSystemInstance.LobSystem;
				return lobSystemInstance;
			}
			throw new MetadataObjectNotFoundException(typeof(LobSystemInstance), string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8584), new object[1] { id.ToString(CultureInfo.CurrentCulture) }));
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}

	internal static LobSystemInstance Create(string name, bool isCached, LobSystem lobSystem)
	{
		if (lobSystem == null)
		{
			throw new ArgumentNullException("lobSystem");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8586), new object[1] { "Entity" }), "name");
		}
		if (name.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8587), new object[1] { "Entity" }), "name");
		}
		if (!lobSystem.GetAccessControlList().AccessCheck(BdcRights.Edit))
		{
			throw new AccessDeniedException(lobSystem.GetAccessControlList(), lobSystem.GetType(), lobSystem.Name);
		}
		SqlCommand sqlCommand = new SqlCommand("proc_ar_CreateSystemInstance");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		MetadataObject.CreateInternal(sqlCommand, name, isCached);
		SqlParameter sqlParameter = new SqlParameter("@SystemId", lobSystem.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		uint num2 = 0u;
		switch (num)
		{
		case 0:
			num2 = Convert.ToUInt32((int)sqlCommand.Parameters["@CreatedId"].Value);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.LobSystemInstance), objectCache: false);
			return GetById(num2);
		case -1:
			throw new DuplicateMetadataObjectException(name, "name", typeof(LobSystemInstance));
		case -3:
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8589), new object[3] { 300, "LobSystemInstance", "LobSystem" }), typeof(LobSystemInstance), 300);
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), typeof(LobSystemInstance));
		}
	}

	public override void Read()
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetSystemInstanceById");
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
				LobSystem byId = LobSystem.GetById(Convert.ToUInt32((int)sqlDataReader["SystemId"]));
				LobSystem = byId;
				return;
			}
			throw new MetadataObjectNotFoundException(typeof(LobSystemInstance), string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8584), new object[1] { base.Id.ToString(CultureInfo.CurrentCulture) }));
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
		SqlCommand sqlCommand = new SqlCommand("proc_ar_UpdateSystemInstanceById");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		UpdateInternal(sqlCommand);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		switch (num)
		{
		case 0:
			version = (int)sqlCommand.Parameters["@Version"].Value;
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.LobSystemInstance), objectCache: true);
			break;
		case -1:
			throw new DuplicateMetadataObjectException(base.Name, "Name", GetType());
		case -2:
			throw new MetadataObjectNotFoundException(GetType(), "Id=" + base.Id);
		case -4:
			throw new InvalidMetadataObjectException(base.Id, base.Name, StringResourceManager.GetString((LocStringId)8719), GetType());
		case -6:
			throw new ConcurrentModificationException(base.Id, GetType());
		case -3:
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8589), new object[3] { 300, "LobSystemInstance", "LobSystem" }), typeof(LobSystemInstance), 300);
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), GetType());
		}
	}

	protected override void UpdateInternal(SqlCommand sqlCmd)
	{
		base.UpdateInternal(sqlCmd);
		SqlParameter sqlParameter = new SqlParameter("@SystemId", lobSystemId);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCmd.Parameters.Add(sqlParameter);
	}

	public override void Delete()
	{
		FormDigestWrapper.ValidateFormDigest();
		base.Delete();
		SqlCommand sqlCommand = new SqlCommand("proc_ar_DeleteSystemInstanceById");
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
				"LobSystemInstance",
				base.Name,
				base.Id.ToString(CultureInfo.CurrentCulture)
			}), GetType(), "Id=" + base.Id.ToString(CultureInfo.CurrentCulture));
		case -5:
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8593), new object[3] { "LobSystemInstance", base.Name, base.Id }));
		case -6:
			throw new ConcurrentModificationException(base.Id, GetType());
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), GetType());
		case 0:
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.LobSystemInstance), objectCache: true);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.LobSystemInstance), objectCache: false);
			break;
		}
	}

	public static LobSystemInstance MergeXml(XmlReader xmlReader, ParseContext context, LobSystem lobSystem, PackageContents packageContents)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (lobSystem == null)
		{
			throw new ArgumentNullException("lobSystem");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8717), "packageContents");
		}
		LobSystemInstance lobSystemInstance = null;
		if (xmlReader.Name != null && xmlReader.Name.Equals("LobSystemInstance") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals("http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog"))
		{
			string text = MetadataObject.ReadXmlName(xmlReader, context);
			foreach (LobSystemInstance lobSystemInstance2 in lobSystem.LobSystemInstances)
			{
				if (lobSystemInstance2.Name.Equals(text))
				{
					lobSystemInstance = lobSystemInstance2;
					break;
				}
			}
			if (lobSystemInstance == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8726), new object[2]
				{
					typeof(LobSystemInstance).Name,
					text
				}));
			}
			xmlReader.Read();
			lobSystemInstance.ReadXmlLocalizedNames(xmlReader, context, (packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames);
			lobSystemInstance.ReadXmlProperties(xmlReader, context, (packageContents & PackageContents.Properties) == PackageContents.Properties);
			if (lobSystemInstance.LobSystem.SystemUtilityTypeName.Contains(typeof(WebServiceSystemUtility).FullName))
			{
				PropertyCollection properties = lobSystemInstance.Properties;
				bool flag = false;
				foreach (Property item in properties)
				{
					if (item.Name.Equals("LobSystemName"))
					{
						flag = true;
						if (!item.Value.Equals(lobSystemInstance.LobSystem.Name))
						{
							throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8708), new object[1] { lobSystemInstance.Name }));
						}
					}
				}
				if (!flag)
				{
					properties.Add("LobSystemName", lobSystemInstance.LobSystem.Name);
				}
			}
			if (xmlReader.Name.Equals("LobSystemInstance") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
		}
		else
		{
			MetadataObject.ResolveMissingElement("LobSystemInstance", xmlReader, context);
		}
		if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
		{
			xmlReader.Read();
		}
		return lobSystemInstance;
	}

	public static LobSystemInstance ReadXml(XmlReader xmlReader, ParseContext context, LobSystem lobSystem, PackageContents packageContents)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (lobSystem == null)
		{
			throw new ArgumentNullException("lobSystem");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8737), "packageContents");
		}
		LobSystemInstance lobSystemInstance = null;
		if (xmlReader.Name != null && xmlReader.Name.Equals("LobSystemInstance") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals("http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog"))
		{
			string text = MetadataObject.ReadXmlName(xmlReader, context);
			string text2 = MetadataObject.ReadXmlDisplayName(xmlReader, context);
			bool flag = MetadataObject.ReadXmlIsCached(xmlReader, context);
			LobSystemInstanceCollection lobSystemInstances = lobSystem.LobSystemInstances;
			if (lobSystemInstances != null)
			{
				lobSystemInstance = lobSystemInstances.Create(text, flag);
				lobSystemInstance.DefaultDisplayName = ((text2 != null) ? text2 : text);
				xmlReader.Read();
				lobSystemInstance.ReadXmlLocalizedNames(xmlReader, context, (packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames);
				lobSystemInstance.ReadXmlProperties(xmlReader, context, (packageContents & PackageContents.Properties) == PackageContents.Properties);
				if (lobSystemInstance.LobSystem.SystemUtilityTypeName.Contains(typeof(WebServiceSystemUtility).FullName))
				{
					PropertyCollection properties = lobSystemInstance.Properties;
					bool flag2 = false;
					foreach (Property item in properties)
					{
						if (item.Name.Equals("LobSystemName"))
						{
							flag2 = true;
							if (!item.Value.Equals(lobSystemInstance.LobSystem.Name))
							{
								throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8708), new object[1] { lobSystemInstance.Name }));
							}
						}
					}
					if (!flag2)
					{
						properties.Add("LobSystemName", lobSystemInstance.LobSystem.Name);
					}
				}
			}
			if (xmlReader.Name.Equals("LobSystemInstance") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
		}
		else
		{
			MetadataObject.ResolveMissingElement("LobSystemInstance", xmlReader, context);
		}
		if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
		{
			xmlReader.Read();
		}
		return lobSystemInstance;
	}

	public override void WriteXml(XmlWriter xmlWriter, PackageContents packageContents)
	{
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		xmlWriter.WriteStartElement("LobSystemInstance");
		base.WriteXml(xmlWriter, packageContents);
		xmlWriter.WriteEndElement();
	}

	protected override IndividuallySecurableMetadataObject GetNearestIndividuallySecurableMetadataObjectAncestor()
	{
		return LobSystem;
	}

	private Property GetProperty(string propertyName)
	{
		foreach (Property property in base.Properties)
		{
			if (property.Name.Equals(propertyName, StringComparison.Ordinal))
			{
				return property;
			}
		}
		return null;
	}
}
