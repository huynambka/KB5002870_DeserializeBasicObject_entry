using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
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
public class MethodInstance : IndividuallySecurableMetadataObject
{
	internal const string SpGetMethodInstanceById = "proc_ar_GetMethodInstanceById";

	internal const string SpCreateMethodInstance = "proc_ar_CreateMethodInstance";

	internal const string SpUpdateMethodInstanceById = "proc_ar_UpdateMethodInstanceById";

	internal const string SpDeleteMethodInstanceById = "proc_ar_DeleteMethodInstanceById";

	internal const string ColNameMethodId = "MethodId";

	internal const string ColNameMethodInstanceType = "Type";

	internal const string ColNameReturnTypeDescriptorId = "ReturnTypeDescriptorId";

	internal const string ParamNameMethodId = "MethodId";

	internal const string ParamNameMethodInstanceType = "Type";

	internal const string ParamNameReturnTypeDescriptorId = "ReturnTypeDescriptorId";

	internal const int MultipleFinders = -200;

	internal const int MultipleSpecificFinders = -201;

	internal const int MultipleIdEnumerators = -202;

	internal const int MultipleAccessCheckers = -205;

	internal const int ReturnTypeDescriptorFromWrongMethod = -203;

	internal const int ReturnTypeDescriptorParameterDirectionIsIn = -204;

	private const int MaxMethodInstancesPerMethod = 15;

	private uint methodId;

	private uint returnTypeDescriptorId;

	private MethodInstanceType methodInstanceType;

	public uint MethodId => methodId;

	public Method Method => Method.GetById(methodId);

	public MethodInstanceType MethodInstanceType
	{
		get
		{
			return methodInstanceType;
		}
		set
		{
			methodInstanceType = value;
		}
	}

	public virtual TypeDescriptor ReturnTypeDescriptor
	{
		get
		{
			return TypeDescriptor.GetById(returnTypeDescriptorId);
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value.Parameter.Method != null && value.Parameter.Method.Id != methodId)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8728), new object[2] { base.Name, base.Id }));
			}
			returnTypeDescriptorId = value.Id;
		}
	}

	internal MethodInstance(uint id, string name, bool isCached, int version, uint methodId, MethodInstanceType methodInstanceType, uint returnTypeDescriptorId)
		: base(id, name, isCached, version)
	{
		this.methodId = methodId;
		if (this.methodId == 0)
		{
			throw new ArgumentOutOfRangeException("methodId");
		}
		MethodInstanceType = methodInstanceType;
		this.returnTypeDescriptorId = returnTypeDescriptorId;
		if (this.returnTypeDescriptorId == 0)
		{
			throw new ArgumentOutOfRangeException("returnTypeDescriptorId");
		}
	}

	public static MethodInstance GetById(uint id)
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetMethodInstanceById");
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
				byte b = (byte)sqlDataReader["Type"];
				if (!Enum.IsDefined(typeof(MethodInstanceType), (int)b))
				{
					throw new InvalidMetadataObjectException(id, StringResourceManager.GetString((LocStringId)8719), "MethodInstanceType", typeof(MethodInstance));
				}
				return new MethodInstance(id, (string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], Convert.ToUInt32((int)sqlDataReader["MethodId"]), (MethodInstanceType)Enum.ToObject(typeof(MethodInstanceType), (byte)sqlDataReader["Type"]), Convert.ToUInt32((int)sqlDataReader["ReturnTypeDescriptorId"]));
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
		try
		{
			return Association.GetById(id);
		}
		catch (MetadataObjectNotFoundException)
		{
			throw new MetadataObjectNotFoundException(typeof(MethodInstance), string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8584), new object[1] { id.ToString(CultureInfo.CurrentCulture) }));
		}
	}

	internal static MethodInstance Create(string name, bool isCached, TypeDescriptor returnTypeDescriptor, MethodInstanceType type, Method method)
	{
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8586), new object[1] { "MethodInstance" }), "name");
		}
		if (name.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8587), new object[1] { "MethodInstance" }), "name");
		}
		if (returnTypeDescriptor == null)
		{
			throw new ArgumentNullException("returnTypeDescriptor");
		}
		if (returnTypeDescriptor.Parameter.Direction == DirectionType.In)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8729), "returnTypeDescriptor");
		}
		if (!method.Entity.GetAccessControlList().AccessCheck(BdcRights.Edit))
		{
			throw new AccessDeniedException(method.GetAccessControlList(), method.GetType(), method.Name);
		}
		SqlCommand sqlCommand = new SqlCommand("proc_ar_CreateMethodInstance");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		MetadataObject.CreateInternal(sqlCommand, name, isCached);
		SqlParameter sqlParameter = new SqlParameter("MethodId", method.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("ReturnTypeDescriptorId", returnTypeDescriptor.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("Type", type);
		sqlParameter.SqlDbType = SqlDbType.TinyInt;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		uint num2 = 0u;
		switch (num)
		{
		case 0:
			num2 = Convert.ToUInt32((int)sqlCommand.Parameters["@CreatedId"].Value);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.MethodInstance), objectCache: false);
			return GetById(num2);
		case -1:
			throw new DuplicateMetadataObjectException(name, "name", typeof(MethodInstance));
		case -205:
		case -202:
		case -201:
		case -200:
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8730), new object[3]
			{
				type.ToString(),
				method.Entity.Name,
				method.Entity.Id
			}), "type");
		case -203:
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8728), new object[2]
			{
				name,
				StringResourceManager.GetString((LocStringId)8719)
			}), "returnTypeDescriptor");
		case -204:
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8729), "returnTypeDescriptor");
		case -3:
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8589), new object[3] { 15, "MethodInstances", "Method" }), typeof(MethodInstance), 15);
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), typeof(MethodInstance));
		}
	}

	public override void Read()
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetMethodInstanceById");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		ReadInternal(sqlCommand);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				byte b = (byte)sqlDataReader["Type"];
				if (!Enum.IsDefined(typeof(MethodInstanceType), (int)b))
				{
					throw new InvalidMetadataObjectException(base.Id, StringResourceManager.GetString((LocStringId)8719), "MethodInstanceType", typeof(MethodInstance));
				}
				MethodInstanceType = (MethodInstanceType)Enum.ToObject(typeof(MethodInstanceType), (byte)sqlDataReader["Type"]);
				version = (int)sqlDataReader["Version"];
				base.Name = (string)sqlDataReader["Name"];
				base.IsCached = (bool)sqlDataReader["IsCached"];
				ReturnTypeDescriptor = TypeDescriptor.GetById(Convert.ToUInt32((int)sqlDataReader["ReturnTypeDescriptorId"]));
				if (methodId != Convert.ToUInt32((int)sqlDataReader["MethodId"]))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8592), new object[2] { "Method", "MethodInstance" }));
				}
				return;
			}
			throw new MetadataObjectNotFoundException(typeof(MethodInstance), string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8584), new object[1] { base.Id.ToString(CultureInfo.CurrentCulture) }));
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
		SqlCommand sqlCommand = new SqlCommand("proc_ar_UpdateMethodInstanceById");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		UpdateInternal(sqlCommand);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		switch (num)
		{
		case 0:
			version = (int)sqlCommand.Parameters["@Version"].Value;
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.MethodInstance), objectCache: true);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.MethodInstance), objectCache: false);
			break;
		case -1:
			throw new DuplicateMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8791), new object[1] { base.Name }));
		case -2:
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8590), new object[3] { "MethodInstance", base.Name, base.Id }), GetType(), "Id=" + base.Id);
		case -4:
			throw new InvalidMetadataObjectException(base.Id, base.Name, StringResourceManager.GetString((LocStringId)8719), GetType());
		case -6:
			throw new ConcurrentModificationException(base.Id, GetType());
		case -205:
		case -202:
		case -201:
		case -200:
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8730), new object[3]
			{
				MethodInstanceType.ToString(),
				Method.Entity.Name,
				Method.Entity.Id
			}), base.Id, base.Name, "MethodInstanceType", GetType());
		case -203:
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8728), new object[2] { base.Name, base.Id }), base.Id, base.Name, "ReturnTypeDescriptor", GetType());
		case -204:
			throw new InvalidMetadataObjectException(StringResourceManager.GetString((LocStringId)8729), base.Id, base.Name, "ReturnTypeDescriptor", GetType());
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), GetType());
		}
	}

	protected override void UpdateInternal(SqlCommand sqlCmd)
	{
		base.UpdateInternal(sqlCmd);
		SqlParameter sqlParameter = new SqlParameter("ReturnTypeDescriptorId", returnTypeDescriptorId);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCmd.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("Type", MethodInstanceType);
		sqlParameter.SqlDbType = SqlDbType.TinyInt;
		sqlCmd.Parameters.Add(sqlParameter);
	}

	public override void Delete()
	{
		FormDigestWrapper.ValidateFormDigest();
		base.Delete();
		SqlCommand sqlCommand = new SqlCommand("proc_ar_DeleteMethodInstanceById");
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
				"MethodInstance",
				base.Name,
				base.Id.ToString(CultureInfo.CurrentCulture)
			}), GetType(), "Id=" + base.Id.ToString(CultureInfo.CurrentCulture));
		case -6:
			throw new ConcurrentModificationException(base.Id, GetType());
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), GetType());
		case 0:
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.MethodInstance), objectCache: true);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.MethodInstance), objectCache: false);
			break;
		}
	}

	public static MethodInstance MergeXml(XmlReader xmlReader, ParseContext context, Method method, PackageContents packageContents)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8717), "packageContents");
		}
		MethodInstance methodInstance = null;
		if (xmlReader.Name != null && xmlReader.Name.Equals("MethodInstance") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals("http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog"))
		{
			string text = MetadataObject.ReadXmlName(xmlReader, context);
			foreach (MethodInstance methodInstance2 in method.MethodInstances)
			{
				if (methodInstance2.Name.Equals(text))
				{
					methodInstance = methodInstance2;
					break;
				}
			}
			if (methodInstance == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8726), new object[2]
				{
					typeof(MethodInstance).Name,
					text
				}));
			}
			xmlReader.Read();
			methodInstance.ReadXmlLocalizedNames(xmlReader, context, (packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames);
			methodInstance.ReadXmlProperties(xmlReader, context, (packageContents & PackageContents.Properties) == PackageContents.Properties);
			methodInstance.ReadXmlSecurity(xmlReader, context, (packageContents & PackageContents.Permissions) == PackageContents.Permissions);
			if (xmlReader.Name.Equals("MethodInstance") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
		}
		else
		{
			MetadataObject.ResolveMissingElement("MethodInstance", xmlReader, context);
		}
		if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
		{
			xmlReader.Read();
		}
		return methodInstance;
	}

	public static MethodInstance ReadXml(XmlReader xmlReader, ParseContext context, Method method, PackageContents packageContents)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8737), "packageContents");
		}
		MethodInstance methodInstance = null;
		if (xmlReader.Name != null && xmlReader.Name.Equals("MethodInstance") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals("http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog"))
		{
			string text = MetadataObject.ReadXmlName(xmlReader, context);
			string text2 = MetadataObject.ReadXmlDisplayName(xmlReader, context);
			bool flag = MetadataObject.ReadXmlIsCached(xmlReader, context);
			string attribute = xmlReader.GetAttribute("Type");
			if (attribute == null)
			{
				MetadataObject.ResolveMissingAttribute("Type", xmlReader, context);
			}
			MethodInstanceType type = (MethodInstanceType)Enum.Parse(typeof(MethodInstanceType), attribute);
			string attribute2 = xmlReader.GetAttribute("ReturnParameterName");
			if (attribute2 == null)
			{
				MetadataObject.ResolveMissingAttribute("ReturnParameterName", xmlReader, context);
			}
			Parameter parameter = null;
			foreach (Parameter parameter2 in method.Parameters)
			{
				if (parameter2.Name.Equals(attribute2))
				{
					parameter = parameter2;
					break;
				}
			}
			if (parameter == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)9012), new object[1] { text }));
			}
			string attribute3 = xmlReader.GetAttribute("ReturnTypeDescriptorName");
			string attribute4 = xmlReader.GetAttribute("ReturnTypeDescriptorLevel");
			int level = ((attribute4 == null) ? (-1) : int.Parse(attribute4, CultureInfo.InvariantCulture));
			TypeDescriptor typeDescriptor = null;
			typeDescriptor = ((!string.IsNullOrEmpty(attribute3)) ? parameter.GetTypeDescriptorByNameAndLevel(attribute3, level) : parameter.RootTypeDescriptor);
			MethodInstanceCollection methodInstances = method.MethodInstances;
			methodInstance = methodInstances.Create(text, flag, typeDescriptor, type);
			methodInstance.DefaultDisplayName = ((text2 != null) ? text2 : text);
			xmlReader.Read();
			methodInstance.ReadXmlLocalizedNames(xmlReader, context, (packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames);
			methodInstance.ReadXmlProperties(xmlReader, context, (packageContents & PackageContents.Properties) == PackageContents.Properties);
			methodInstance.ReadXmlSecurity(xmlReader, context, (packageContents & PackageContents.Permissions) == PackageContents.Permissions);
			if (xmlReader.Name.Equals("MethodInstance") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
		}
		else
		{
			MetadataObject.ResolveMissingElement("MethodInstance", xmlReader, context);
		}
		if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
		{
			xmlReader.Read();
		}
		return methodInstance;
	}

	public override void WriteXml(XmlWriter xmlWriter, PackageContents packageContents)
	{
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		xmlWriter.WriteStartElement("MethodInstance");
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			xmlWriter.WriteAttributeString("Type", MethodInstanceType.ToString());
			xmlWriter.WriteAttributeString("ReturnParameterName", ReturnTypeDescriptor.Parameter.Name);
			xmlWriter.WriteAttributeString("ReturnTypeDescriptorName", ReturnTypeDescriptor.Name);
			xmlWriter.WriteAttributeString("ReturnTypeDescriptorLevel", ReturnTypeDescriptor.GetLevel().ToString(CultureInfo.CurrentCulture));
		}
		base.WriteXml(xmlWriter, packageContents);
		xmlWriter.WriteEndElement();
	}

	protected override IList<IndividuallySecurableMetadataObject> GetIndividuallySecurableMetadataObjectChildren()
	{
		return new List<IndividuallySecurableMetadataObject>(0);
	}
}
