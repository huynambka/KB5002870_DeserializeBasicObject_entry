using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Administration;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class Identifier : AccessControlledMetadataObject
{
	internal const string SpGetIdentifierById = "proc_ar_GetIdentifierById";

	internal const string SpCreateIdentifier = "proc_ar_CreateIdentifier";

	internal const string SpUpdateIdentifierById = "proc_ar_UpdateIdentifierById";

	internal const string SpDeleteIdentifierById = "proc_ar_DeleteIdentifierById";

	internal const string ColNameTypeName = "TypeName";

	internal const string ColNameEntityId = "EntityId";

	internal const string ColNameOrdinalNumber = "OrdinalNumber";

	internal const string ParamNameTypeName = "@TypeName";

	internal const string ParamNameEntityId = "@EntityId";

	internal const string ParamNameOrdinalNumber = "@OrdinalNumber";

	private const int MaxIdentifiersPerEntity = 20;

	private Type type;

	private byte ordinalNumber;

	private uint entityId;

	public Type Type
	{
		get
		{
			return type;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value == typeof(short)) && !(value == typeof(int)) && !(value == typeof(long)) && !(value == typeof(ushort)) && !(value == typeof(uint)) && !(value == typeof(ulong)) && !(value == typeof(string)) && !(value == typeof(DateTime)) && !(value == typeof(float)) && !(value == typeof(double)) && !(value == typeof(decimal)) && !(value == typeof(char)) && !(value == typeof(byte)) && !(value == typeof(sbyte)) && !(value == typeof(Guid)))
			{
				throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8688), new object[1] { value.FullName }), base.Id, base.Name, "IdentifierType", GetType());
			}
			type = value;
		}
	}

	public byte OrdinalNumber => ordinalNumber;

	public Entity Entity => Entity.GetById(entityId);

	internal Identifier(uint id, string name, bool isCached, int version, Type type, uint entityId, byte ordinalNumber)
		: base(id, name, isCached, version)
	{
		Type = type;
		this.entityId = entityId;
		if (this.entityId == 0)
		{
			throw new ArgumentOutOfRangeException("entityId");
		}
		this.ordinalNumber = ordinalNumber;
	}

	public static Identifier GetById(uint id)
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetIdentifierById");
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
				try
				{
					return new Identifier(Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], Type.GetType((string)sqlDataReader["TypeName"], throwOnError: true), Convert.ToUInt32((int)sqlDataReader["EntityId"]), (byte)sqlDataReader["OrdinalNumber"]);
				}
				catch (TypeLoadException inner)
				{
					throw new InvalidMetadataObjectException(null, inner, Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "TypeName", typeof(Identifier));
				}
				catch (FileNotFoundException inner2)
				{
					throw new InvalidMetadataObjectException(null, inner2, Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "TypeName", typeof(Identifier));
				}
				catch (FileLoadException inner3)
				{
					throw new InvalidMetadataObjectException(null, inner3, Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "TypeName", typeof(Identifier));
				}
				catch (ArgumentException inner4)
				{
					throw new InvalidMetadataObjectException(null, inner4, Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "TypeName", typeof(Identifier));
				}
			}
			throw new MetadataObjectNotFoundException(typeof(Identifier), string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8584), new object[1] { id.ToString(CultureInfo.CurrentCulture) }));
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}

	internal static Identifier Create(string name, bool isCached, Entity entity, string typeName)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8586), new object[1] { "Identifier" }), "name");
		}
		if (name.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8587), new object[1] { "Identifier" }), "name");
		}
		if (string.IsNullOrEmpty(typeName))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8683), "typeName");
		}
		if (typeName.Length > 255)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8684), "typeName");
		}
		if (!entity.GetAccessControlList().AccessCheck(BdcRights.Edit))
		{
			throw new AccessDeniedException(entity.GetAccessControlList(), entity.GetType(), entity.Name);
		}
		try
		{
			Type type = Type.GetType(typeName, throwOnError: false);
			if (!(type == typeof(short)) && !(type == typeof(int)) && !(type == typeof(long)) && !(type == typeof(ushort)) && !(type == typeof(uint)) && !(type == typeof(ulong)) && !(type == typeof(string)) && !(type == typeof(DateTime)) && !(type == typeof(float)) && !(type == typeof(double)) && !(type == typeof(decimal)) && !(type == typeof(char)) && !(type == typeof(byte)) && !(type == typeof(sbyte)) && !(type == typeof(Guid)))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8688), new object[1] { typeName }), "typeName");
			}
		}
		catch (TypeLoadException innerException)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8685), "typeName", innerException);
		}
		catch (FileNotFoundException innerException2)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8686), "typeName", innerException2);
		}
		catch (FileLoadException innerException3)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8687), "typeName", innerException3);
		}
		SqlCommand sqlCommand = new SqlCommand("proc_ar_CreateIdentifier");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		MetadataObject.CreateInternal(sqlCommand, name, isCached);
		SqlParameter sqlParameter = new SqlParameter("@TypeName", typeName);
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@EntityId", entity.Id);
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
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Identifier), objectCache: false);
			return GetById(num2);
		case -1:
			throw new DuplicateMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8801), new object[1] { name }), name, "name", typeof(Identifier));
		case -3:
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8802), new object[1] { 20 }), typeof(Identifier), 20);
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), typeof(FilterDescriptor));
		}
	}

	public override void Read()
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetIdentifierById");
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
				ordinalNumber = (byte)sqlDataReader["OrdinalNumber"];
				if (entityId != Convert.ToUInt32((int)sqlDataReader["EntityId"]))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8592), new object[2] { "Entity", "Identifier" }));
				}
				try
				{
					Type = Type.GetType((string)sqlDataReader["TypeName"], throwOnError: true);
					return;
				}
				catch (TypeLoadException inner)
				{
					throw new InvalidMetadataObjectException(null, inner, Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "TypeName", GetType());
				}
				catch (FileNotFoundException inner2)
				{
					throw new InvalidMetadataObjectException(null, inner2, Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "TypeName", GetType());
				}
				catch (FileLoadException inner3)
				{
					throw new InvalidMetadataObjectException(null, inner3, Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "TypeName", GetType());
				}
				catch (ArgumentException inner4)
				{
					throw new InvalidMetadataObjectException(null, inner4, Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "TypeName", GetType());
				}
			}
			throw new MetadataObjectNotFoundException(typeof(Identifier), string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8584), new object[1] { base.Id.ToString(CultureInfo.CurrentCulture) }));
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
		SqlCommand sqlCommand = new SqlCommand("proc_ar_UpdateIdentifierById");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		UpdateInternal(sqlCommand);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		switch (num)
		{
		case 0:
			version = (int)sqlCommand.Parameters["@Version"].Value;
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Identifier), objectCache: true);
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
		SqlParameter sqlParameter = new SqlParameter("@TypeName", Type.FullName);
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlCmd.Parameters.Add(sqlParameter);
	}

	public override void Delete()
	{
		FormDigestWrapper.ValidateFormDigest();
		base.Delete();
		SqlCommand sqlCommand = new SqlCommand("proc_ar_DeleteIdentifierById");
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
				"Identifier",
				base.Name,
				base.Id.ToString(CultureInfo.CurrentCulture)
			}), GetType(), "Id=" + base.Id.ToString(CultureInfo.CurrentCulture));
		case -5:
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8593), new object[3] { "Identifier", base.Name, base.Id }));
		case -6:
			throw new ConcurrentModificationException(base.Id, GetType());
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), GetType());
		case 0:
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Identifier), objectCache: true);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Identifier), objectCache: false);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.TypeDescriptor), objectCache: true);
			break;
		}
	}

	public static Identifier MergeXml(XmlReader xmlReader, ParseContext context, Entity entity, PackageContents packageContents)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8717), "packageContents");
		}
		Identifier identifier = null;
		if (xmlReader.Name != null && xmlReader.Name.Equals("Identifier") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals("http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog"))
		{
			string text = MetadataObject.ReadXmlName(xmlReader, context);
			foreach (Identifier identifier2 in entity.Identifiers)
			{
				if (identifier2.Name.Equals(text))
				{
					identifier = identifier2;
					break;
				}
			}
			if (identifier == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8726), new object[2]
				{
					typeof(Identifier).Name,
					text
				}));
			}
			xmlReader.Read();
			identifier.ReadXmlLocalizedNames(xmlReader, context, (packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames);
			identifier.ReadXmlProperties(xmlReader, context, (packageContents & PackageContents.Properties) == PackageContents.Properties);
			if (xmlReader.Name.Equals("Identifier") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
		}
		else
		{
			MetadataObject.ResolveMissingElement("Identifier", xmlReader, context);
		}
		if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
		{
			xmlReader.Read();
		}
		return identifier;
	}

	public static Identifier ReadXml(XmlReader xmlReader, ParseContext context, Entity entity, PackageContents packageContents)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8737), "packageContents");
		}
		Identifier identifier = null;
		if (xmlReader.Name != null && xmlReader.Name.Equals("Identifier") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals("http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog"))
		{
			string text = MetadataObject.ReadXmlName(xmlReader, context);
			string text2 = MetadataObject.ReadXmlDisplayName(xmlReader, context);
			bool flag = MetadataObject.ReadXmlIsCached(xmlReader, context);
			string attribute = xmlReader.GetAttribute("TypeName");
			if (attribute == null)
			{
				MetadataObject.ResolveMissingAttribute("TypeName", xmlReader, context);
			}
			IdentifierCollection identifiers = entity.Identifiers;
			identifier = identifiers.Create(text, flag, attribute);
			identifier.DefaultDisplayName = ((text2 != null) ? text2 : text);
			xmlReader.Read();
			identifier.ReadXmlLocalizedNames(xmlReader, context, (packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames);
			identifier.ReadXmlProperties(xmlReader, context, (packageContents & PackageContents.Properties) == PackageContents.Properties);
			if (xmlReader.Name.Equals("Identifier") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
		}
		else
		{
			MetadataObject.ResolveMissingElement("Identifier", xmlReader, context);
		}
		if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
		{
			xmlReader.Read();
		}
		return identifier;
	}

	public override void WriteXml(XmlWriter xmlWriter, PackageContents packageContents)
	{
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		xmlWriter.WriteStartElement("Identifier");
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			xmlWriter.WriteAttributeString("TypeName", IsPrimitive(Type) ? Type.FullName : Type.AssemblyQualifiedName);
		}
		base.WriteXml(xmlWriter, packageContents);
		xmlWriter.WriteEndElement();
	}

	protected override IndividuallySecurableMetadataObject GetNearestIndividuallySecurableMetadataObjectAncestor()
	{
		return Entity;
	}
}
