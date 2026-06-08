using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Administration;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class Association : MethodInstance
{
	internal const string SpGetAssociationById = "proc_ar_GetAssociationById";

	internal const string SpGetAssociationByName = "proc_ar_GetAssociationByName";

	internal const string SpGetEntitiesForAssociationAndRoleWithCount = "proc_ar_GetEntitiesForAssociationAndRoleWithCount";

	internal const string SpCreateAssociation = "proc_ar_CreateAssociation";

	internal const string SpUpdateAssociationById = "proc_ar_UpdateAssociationById";

	internal const string SpDeleteAssociationById = "proc_ar_DeleteAssociationById";

	internal const string ColNameEntityId = "EntityId";

	internal const string ParamNameAssociationId = "@AssociationId";

	internal const string ParamNameEntityRole = "@EntityRole";

	internal const string ParamNameSourceEntityIds = "@SourceEntityIds";

	internal const string ParamNameDestinationEntityId = "@DestinationEntityId";

	private const int MaxAssociationCount = 1000;

	public static byte EntityRoleDestination = Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Association.EntityRoleDestination;

	public static byte EntityRoleSource = Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Association.EntityRoleSource;

	private EntityCollection sourceEntityCollection;

	private uint destinationEntityId;

	public override TypeDescriptor ReturnTypeDescriptor
	{
		get
		{
			return base.ReturnTypeDescriptor;
		}
		set
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8601));
		}
	}

	public EntityCollection SourceEntities => sourceEntityCollection;

	public Entity DestinationEntity
	{
		get
		{
			if (destinationEntityId == 0)
			{
				SqlCommand sqlCommand = new SqlCommand("proc_ar_GetEntitiesForAssociationAndRoleWithCount");
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = new SqlParameter("@AssociationId", base.Id);
				sqlParameter.SqlDbType = SqlDbType.Int;
				sqlCommand.Parameters.Add(sqlParameter);
				sqlParameter = new SqlParameter("@EntityRole", EntityRoleDestination);
				sqlParameter.SqlDbType = SqlDbType.Int;
				sqlCommand.Parameters.Add(sqlParameter);
				SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
				SqlDataReader sqlDataReader = null;
				try
				{
					sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
					sqlDataReader.Read();
					if ((int)sqlDataReader[0] != 1)
					{
						throw new InvalidMetadataObjectException(StringResourceManager.GetString((LocStringId)8602), base.Id, base.Name, "DestinationEntity", GetType());
					}
					sqlDataReader.NextResult();
					sqlDataReader.Read();
					destinationEntityId = Convert.ToUInt32((int)sqlDataReader["Id"]);
				}
				finally
				{
					sqlDataReader?.Close();
				}
			}
			return Entity.GetById(destinationEntityId);
		}
	}

	internal Association(uint id, string name, bool isCached, int version, uint methodId, uint returnParameterId)
		: base(id, name, isCached, version, methodId, MethodInstanceType.GenericInvoker, returnParameterId)
	{
		destinationEntityId = 0u;
		sourceEntityCollection = new EntityCollection(this);
	}

	public new static Association GetById(uint id)
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetAssociationById");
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
				if ((MethodInstanceType)Enum.ToObject(typeof(MethodInstanceType), (byte)sqlDataReader["Type"]) != MethodInstanceType.GenericInvoker)
				{
					throw new InvalidMetadataObjectException(id, StringResourceManager.GetString((LocStringId)8719), "MethodInstanceType", typeof(Association));
				}
				return new Association(id, (string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], Convert.ToUInt32((int)sqlDataReader["MethodId"]), Convert.ToUInt32((int)sqlDataReader["ReturnTypeDescriptorId"]));
			}
			throw new MetadataObjectNotFoundException(typeof(Association), string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8584), new object[1] { id.ToString(CultureInfo.CurrentCulture) }));
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}

	public static Association GetByName(string name, LobSystem lobSystem)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (lobSystem == null)
		{
			throw new ArgumentNullException("lobSystem");
		}
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetAssociationByName");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@associationName", name);
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@systemId", lobSystem.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				if ((MethodInstanceType)Enum.ToObject(typeof(MethodInstanceType), (byte)sqlDataReader["Type"]) != MethodInstanceType.GenericInvoker)
				{
					throw new InvalidMetadataObjectException(Convert.ToUInt32((int)sqlDataReader["Id"]), StringResourceManager.GetString((LocStringId)8719), "MethodInstanceType", typeof(Association));
				}
				return new Association(Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], Convert.ToUInt32((int)sqlDataReader["MethodId"]), Convert.ToUInt32((int)sqlDataReader["ReturnTypeDescriptorId"]));
			}
			throw new MetadataObjectNotFoundException(typeof(Association), string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8624), new object[1] { name }));
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}

	public static Association Create(string name, bool isCached, TypeDescriptor returnTypeDescriptor, Entity destinationEntity, Entity[] sourceEntities)
	{
		FormDigestWrapper.ValidateFormDigest();
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8586), new object[1] { "Association" }), "name");
		}
		if (name.Length > 255)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8587), "name");
		}
		if (returnTypeDescriptor == null)
		{
			throw new ArgumentNullException("returnTypeDescriptor");
		}
		if (destinationEntity == null)
		{
			throw new ArgumentNullException("destinationEntity");
		}
		if (sourceEntities == null)
		{
			throw new ArgumentNullException("sourceEntities");
		}
		if (sourceEntities.Length == 0)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8603), "sourceEntities");
		}
		Method method = returnTypeDescriptor.Parameter.Method;
		LobSystem lobSystem = destinationEntity.LobSystem;
		if (lobSystem != null && lobSystem.Id != method.Entity.LobSystem.Id)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8604), new object[2] { destinationEntity.Name, destinationEntity.Id }), "destinationEntity");
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Entity entity in sourceEntities)
		{
			if (entity.LobSystem.Id != method.Entity.LobSystem.Id)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8604), new object[2] { entity.Name, entity.Id }), "sourceEntities");
			}
			stringBuilder.Append(entity.Id.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(",");
		}
		if (!method.Entity.GetAccessControlList().AccessCheck(BdcRights.Edit))
		{
			throw new AccessDeniedException(method.Entity.GetAccessControlList(), method.Entity.GetType(), method.Entity.Name);
		}
		SqlCommand sqlCommand = new SqlCommand("proc_ar_CreateAssociation");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		MetadataObject.CreateInternal(sqlCommand, name, isCached);
		SqlParameter sqlParameter = new SqlParameter("ReturnTypeDescriptorId", returnTypeDescriptor.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@SourceEntityIds", stringBuilder.ToString());
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@DestinationEntityId", destinationEntity.Id);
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
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Association), objectCache: false);
			return GetById(num2);
		case -1:
			throw new DuplicateMetadataObjectException(name, "Name", typeof(Association));
		case -3:
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8605), new object[1] { 1000 }), typeof(Association), 1000);
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), typeof(Association));
		}
	}

	public override void Read()
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetAssociationById");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		ReadInternal(sqlCommand);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				version = (int)sqlDataReader["Version"];
				base.Name = (string)sqlDataReader["Name"];
				base.IsCached = (bool)sqlDataReader["IsCached"];
				if (ReturnTypeDescriptor.Id != Convert.ToUInt32((int)sqlDataReader["ReturnTypeDescriptorId"]))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8592), new object[2] { "ReturnTypeDescriptor", "Association" }));
				}
				if (base.MethodId != Convert.ToUInt32((int)sqlDataReader["MethodId"]))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8592), new object[2] { "Method", "Association" }));
				}
				return;
			}
			throw new MetadataObjectNotFoundException(typeof(Association), string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8584), new object[1] { base.Id.ToString(CultureInfo.CurrentCulture) }));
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
		SqlCommand sqlCommand = new SqlCommand("proc_ar_UpdateAssociationById");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		UpdateInternal(sqlCommand);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		switch (num)
		{
		case 0:
			version = (int)sqlCommand.Parameters["@Version"].Value;
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Association), objectCache: true);
			break;
		case -1:
			throw new DuplicateMetadataObjectException(base.Name, "Name", GetType());
		case -2:
			throw new MetadataObjectNotFoundException(GetType(), "Id=" + base.Id);
		case -6:
			throw new ConcurrentModificationException(base.Id, GetType());
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), GetType());
		}
	}

	public override void Delete()
	{
		FormDigestWrapper.ValidateFormDigest();
		if (!GetAccessControlList().AccessCheck(BdcRights.Edit))
		{
			throw new AccessDeniedException(GetAccessControlList(), GetType(), base.Name);
		}
		SqlCommand sqlCommand = new SqlCommand("proc_ar_DeleteAssociationById");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		DeleteInternal(sqlCommand);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		switch (num)
		{
		case -2:
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8584), new object[3]
			{
				"Association",
				base.Name,
				base.Id.ToString(CultureInfo.CurrentCulture)
			}), GetType(), "Id=" + base.Id.ToString(CultureInfo.CurrentCulture));
		case -6:
			throw new ConcurrentModificationException(base.Id, GetType());
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), GetType());
		case 0:
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Association), objectCache: true);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Association), objectCache: false);
			break;
		}
	}

	public static Association MergeXml(XmlReader xmlReader, ParseContext context, LobSystem lobSystem, PackageContents packageContents)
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
		Association association = null;
		if (xmlReader.Name != null && xmlReader.Name.Equals("Association") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals("http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog"))
		{
			string text = MetadataObject.ReadXmlName(xmlReader, context);
			try
			{
				association = GetByName(text, lobSystem);
			}
			catch (MetadataObjectNotFoundException inner)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8726), new object[2]
				{
					typeof(Association).Name,
					text
				}), inner);
			}
			xmlReader.Read();
			association.ReadXmlLocalizedNames(xmlReader, context, (packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames);
			association.ReadXmlProperties(xmlReader, context, (packageContents & PackageContents.Properties) == PackageContents.Properties);
			association.ReadXmlSecurity(xmlReader, context, (packageContents & PackageContents.Permissions) == PackageContents.Permissions);
			if (xmlReader.Name.Equals("Association") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
		}
		else
		{
			MetadataObject.ResolveMissingElement("Association", xmlReader, context);
		}
		return association;
	}

	public static Association ReadXml(XmlReader xmlReader, ParseContext context, LobSystem lobSystem, PackageContents packageContents)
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
		Association association = null;
		if (xmlReader.Name != null && xmlReader.Name.Equals("Association") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals("http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog"))
		{
			string text = MetadataObject.ReadXmlName(xmlReader, context);
			string text2 = MetadataObject.ReadXmlDisplayName(xmlReader, context);
			bool flag = MetadataObject.ReadXmlIsCached(xmlReader, context);
			string attribute = xmlReader.GetAttribute("AssociationMethodEntityName");
			if (attribute == null)
			{
				MetadataObject.ResolveMissingAttribute("AssociationMethodEntityName", xmlReader, context);
			}
			string attribute2 = xmlReader.GetAttribute("AssociationMethodName");
			if (attribute2 == null)
			{
				MetadataObject.ResolveMissingAttribute("AssociationMethodName", xmlReader, context);
			}
			string attribute3 = xmlReader.GetAttribute("AssociationMethodReturnParameterName");
			if (attribute3 == null)
			{
				MetadataObject.ResolveMissingAttribute("AssociationMethodReturnParameterName", xmlReader, context);
			}
			string attribute4 = xmlReader.GetAttribute("AssociationMethodReturnTypeDescriptorName");
			string attribute5 = xmlReader.GetAttribute("AssociationMethodReturnTypeDescriptorLevel");
			int level = ((attribute5 == null) ? (-1) : int.Parse(attribute5, CultureInfo.InvariantCulture));
			xmlReader.Read();
			IList<KeyValuePair<uint, string>> readLocalizedNames = ReadXmlLocalizedNamesLocal(xmlReader, context);
			IList<KeyValuePair<string, object>> readProperties = ReadXmlPropertiesLocal(xmlReader, context);
			IAccessControlList acl = ReadXmlSecurityLocal(xmlReader, context);
			if ((packageContents & PackageContents.Permissions) != PackageContents.Permissions)
			{
				acl = null;
			}
			IList<Entity> list = new List<Entity>();
			while (xmlReader.Name.Equals("SourceEntity"))
			{
				string attribute6 = xmlReader.GetAttribute("Name");
				if (attribute6 == null)
				{
					MetadataObject.ResolveMissingAttribute("Name", xmlReader, context);
				}
				IList<Entity> list2 = new List<Entity>(lobSystem.GetEntitiesLikeName(attribute6));
				if (list2.Count == 1)
				{
					list.Add(list2[0]);
					xmlReader.Read();
					if (xmlReader.Name.Equals("SourceEntity") && xmlReader.NodeType == XmlNodeType.EndElement)
					{
						xmlReader.Read();
					}
					continue;
				}
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8606), new object[2] { attribute6, text }));
			}
			Entity entity = null;
			if (xmlReader.Name.Equals("DestinationEntity"))
			{
				string attribute7 = xmlReader.GetAttribute("Name");
				if (attribute7 == null)
				{
					MetadataObject.ResolveMissingAttribute("Name", xmlReader, context);
				}
				IList<Entity> list3 = new List<Entity>(lobSystem.GetEntitiesLikeName(attribute7));
				if (list3.Count != 1)
				{
					throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8606), new object[2] { attribute7, text }));
				}
				entity = list3[0];
				xmlReader.Read();
				if (xmlReader.Name.Equals("DestinationEntity") && xmlReader.NodeType == XmlNodeType.EndElement)
				{
					xmlReader.Read();
				}
			}
			Entity entity2 = null;
			if (entity.Name.Equals(attribute))
			{
				entity2 = entity;
			}
			else
			{
				foreach (Entity item in list)
				{
					if (item.Name.Equals(attribute))
					{
						entity2 = item;
						break;
					}
				}
			}
			if (entity2 == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8607), new object[2] { attribute, text }));
			}
			Method method = null;
			foreach (Method method2 in entity2.Methods)
			{
				if (method2.Name.Equals(attribute2))
				{
					method = method2;
					break;
				}
			}
			if (method == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8608), new object[2] { entity2.Name, attribute2 }));
			}
			Parameter parameter = null;
			foreach (Parameter parameter2 in method.Parameters)
			{
				if (parameter2.Name.Equals(attribute3))
				{
					parameter = parameter2;
					break;
				}
			}
			if (parameter == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8609), new object[3] { entity2.Name, attribute2, attribute3 }));
			}
			TypeDescriptor typeDescriptor = null;
			typeDescriptor = ((!string.IsNullOrEmpty(attribute4)) ? parameter.GetTypeDescriptorByNameAndLevel(attribute4, level) : parameter.RootTypeDescriptor);
			Entity[] array = new Entity[list.Count];
			list.CopyTo(array, 0);
			association = Create(text, flag, typeDescriptor, entity, array);
			association.DefaultDisplayName = ((text2 != null) ? text2 : text);
			AppendLocalizedDisplayNamesPropertiesAndSecurity(association, readLocalizedNames, readProperties, acl, context);
			xmlReader.Read();
		}
		else
		{
			MetadataObject.ResolveMissingElement("Association", xmlReader, context);
		}
		if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
		{
			xmlReader.Read();
		}
		return association;
	}

	private static IAccessControlList ReadXmlSecurityLocal(XmlReader xmlReader, ParseContext context)
	{
		IAccessControlList accessControlList = null;
		if (xmlReader.IsEmptyElement && xmlReader.Name.Equals("AccessControlList"))
		{
			xmlReader.Read();
			return accessControlList;
		}
		if (xmlReader.Name.Equals("AccessControlList"))
		{
			accessControlList = new BdcAccessControlList();
			if (xmlReader.ReadToDescendant("AccessControlEntry"))
			{
				do
				{
					string attribute = xmlReader.GetAttribute("Principal");
					BdcRights bdcRights = BdcRights.None;
					if (xmlReader.Name.Equals("AccessControlEntry"))
					{
						xmlReader.ReadToDescendant("Right");
						do
						{
							string attribute2 = xmlReader.GetAttribute("BdcRight");
							BdcRights bdcRights2 = (BdcRights)Enum.Parse(typeof(BdcRights), attribute2);
							bdcRights |= bdcRights2;
							xmlReader.Read();
							if (xmlReader.Name.Equals("Right") && xmlReader.NodeType == XmlNodeType.EndElement)
							{
								xmlReader.Read();
							}
						}
						while (xmlReader.Name.Equals("Right") && xmlReader.NodeType == XmlNodeType.Element);
						if (xmlReader.Name.Equals("AccessControlEntry") && xmlReader.NodeType == XmlNodeType.EndElement)
						{
							xmlReader.Read();
						}
					}
					IAccessControlEntry ace = new IndividualAccessControlEntry(attribute, bdcRights);
					accessControlList.Add(ace);
				}
				while (xmlReader.Name.Equals("AccessControlEntry") && xmlReader.NodeType == XmlNodeType.Element);
			}
			xmlReader.Read();
		}
		return accessControlList;
	}

	private static IList<KeyValuePair<string, object>> ReadXmlPropertiesLocal(XmlReader xmlReader, ParseContext context)
	{
		IList<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
		if (xmlReader.Name.Equals("Properties"))
		{
			if (xmlReader.ReadToDescendant("Property"))
			{
				do
				{
					string attribute = xmlReader.GetAttribute("Name");
					if (attribute == null)
					{
						MetadataObject.ResolveMissingAttribute("Name", xmlReader, context);
					}
					string attribute2 = xmlReader.GetAttribute("Type");
					if (attribute2 == null)
					{
						MetadataObject.ResolveMissingAttribute("Type", xmlReader, context);
					}
					Type returnType = null;
					try
					{
						returnType = Type.GetType(attribute2, throwOnError: true);
					}
					catch (TypeLoadException)
					{
						MetadataObject.ResolveInvalidAttribute("Type", attribute2, xmlReader, context);
					}
					if (xmlReader.IsEmptyElement)
					{
						MetadataObject.ResolveInvalidElement("Property", "The Element is empty", xmlReader, context);
					}
					object value = xmlReader.ReadElementContentAs(returnType, null);
					list.Add(new KeyValuePair<string, object>(attribute, value));
				}
				while (xmlReader.Name.Equals("Property"));
			}
			xmlReader.Read();
		}
		return list;
	}

	private static IList<KeyValuePair<uint, string>> ReadXmlLocalizedNamesLocal(XmlReader xmlReader, ParseContext context)
	{
		IList<KeyValuePair<uint, string>> list = new List<KeyValuePair<uint, string>>();
		if (xmlReader.Name.Equals("LocalizedDisplayNames"))
		{
			if (xmlReader.ReadToDescendant("LocalizedDisplayName"))
			{
				do
				{
					string attribute = xmlReader.GetAttribute("LCID");
					if (attribute == null)
					{
						MetadataObject.ResolveMissingAttribute("LCID", xmlReader, context);
					}
					uint key = 0u;
					try
					{
						key = Convert.ToUInt32(attribute, NumberFormatInfo.InvariantInfo);
					}
					catch (FormatException)
					{
						MetadataObject.ResolveInvalidAttribute("LCID", attribute, xmlReader, context);
					}
					if (xmlReader.IsEmptyElement)
					{
						MetadataObject.ResolveInvalidElement("LocalizedDisplayName", "The Element is empty", xmlReader, context);
					}
					string value = xmlReader.ReadElementContentAsString();
					list.Add(new KeyValuePair<uint, string>(key, value));
				}
				while (xmlReader.Name.Equals("LocalizedDisplayName"));
			}
			xmlReader.Read();
		}
		return list;
	}

	public override void WriteXml(XmlWriter xmlWriter, PackageContents packageContents)
	{
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		xmlWriter.WriteStartElement("Association");
		xmlWriter.WriteAttributeString("Name", base.Name);
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			xmlWriter.WriteAttributeString("AssociationMethodEntityName", base.Method.Entity.Name);
			xmlWriter.WriteAttributeString("AssociationMethodName", base.Method.Name);
			xmlWriter.WriteAttributeString("AssociationMethodReturnParameterName", ReturnTypeDescriptor.Parameter.Name);
			xmlWriter.WriteAttributeString("AssociationMethodReturnTypeDescriptorName", ReturnTypeDescriptor.Name);
			xmlWriter.WriteAttributeString("AssociationMethodReturnTypeDescriptorLevel", ReturnTypeDescriptor.GetLevel().ToString(CultureInfo.CurrentCulture));
			if (!base.DefaultDisplayName.Equals(base.Name))
			{
				xmlWriter.WriteAttributeString("DefaultDisplayName", base.DefaultDisplayName);
			}
			xmlWriter.WriteAttributeString("IsCached", base.IsCached.ToString().ToLowerInvariant());
		}
		if ((packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames)
		{
			base.WriteXmlLocalizedNames(xmlWriter);
		}
		if ((packageContents & PackageContents.Properties) == PackageContents.Properties)
		{
			base.WriteXmlProperties(xmlWriter);
		}
		if ((packageContents & PackageContents.Permissions) == PackageContents.Permissions)
		{
			base.WriteXmlSecurity(xmlWriter);
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			foreach (Entity sourceEntity in SourceEntities)
			{
				xmlWriter.WriteStartElement("SourceEntity");
				xmlWriter.WriteAttributeString("Name", sourceEntity.Name);
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteStartElement("DestinationEntity");
			xmlWriter.WriteAttributeString("Name", DestinationEntity.Name);
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
	}

	private static void AppendLocalizedDisplayNamesPropertiesAndSecurity(Association association, IList<KeyValuePair<uint, string>> readLocalizedNames, IList<KeyValuePair<string, object>> readProperties, IAccessControlList acl, ParseContext context)
	{
		LocalizedNameCollection localizedDisplayNames = association.LocalizedDisplayNames;
		IDictionary<uint, string> dictionary = new Dictionary<uint, string>();
		foreach (LocalizedName item in localizedDisplayNames)
		{
			dictionary[item.Lcid] = item.Value;
		}
		PropertyCollection properties = association.Properties;
		IDictionary<string, object> dictionary2 = new Dictionary<string, object>();
		foreach (Property item2 in properties)
		{
			dictionary2[item2.Name] = item2.Value;
		}
		foreach (KeyValuePair<string, object> readProperty in readProperties)
		{
			if (dictionary2.ContainsKey(readProperty.Key))
			{
				context.AddError(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8736), new object[3]
				{
					readProperty.Key,
					(readProperty.Value != null) ? readProperty.Value.ToString() : "null",
					association.Name
				}));
			}
			properties.Add(readProperty.Key, readProperty.Value);
		}
		foreach (KeyValuePair<uint, string> readLocalizedName in readLocalizedNames)
		{
			if (dictionary.ContainsKey(readLocalizedName.Key))
			{
				context.AddError(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8716), new object[2] { readLocalizedName.Key, readLocalizedName.Value }));
			}
			localizedDisplayNames.Add(readLocalizedName.Key, readLocalizedName.Value);
		}
		if (acl != null)
		{
			try
			{
				association.SetAccessControlList(acl);
			}
			catch (AccessDeniedException ex)
			{
				context.AddError(ex.Message);
			}
		}
	}
}
