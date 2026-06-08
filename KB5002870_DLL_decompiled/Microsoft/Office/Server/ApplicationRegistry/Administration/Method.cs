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
public class Method : IndividuallySecurableMetadataObject
{
	internal const string SpGetMethodById = "proc_ar_GetMethodById";

	internal const string SpCreateMethod = "proc_ar_CreateMethod";

	internal const string SpUpdateMethodById = "proc_ar_UpdateMethodById";

	internal const string SpDeleteMethodById = "proc_ar_DeleteMethodById";

	internal const string ColNameClassId = "ClassId";

	internal const string ColNameIsStatic = "IsStatic";

	internal const string ParamNameClassId = "@ClassId";

	internal const string ParamNameIsStatic = "@IsStatic";

	private const int MaxMethodsPerDataClass = 50;

	private uint entityId;

	private bool isStatic;

	private FilterDescriptorCollection filterDescriptorCollection;

	private ParameterCollection parameterCollection;

	private MethodInstanceCollection methodInstanceCollection;

	public Entity Entity => Entity.GetById(entityId);

	public FilterDescriptorCollection FilterDescriptors => filterDescriptorCollection;

	public ParameterCollection Parameters => parameterCollection;

	public MethodInstanceCollection MethodInstances => methodInstanceCollection;

	public bool IsStatic
	{
		get
		{
			return isStatic;
		}
		set
		{
			isStatic = value;
		}
	}

	internal Method(uint id, string name, bool isCached, int version, uint entityId, bool isStatic)
		: base(id, name, isCached, version)
	{
		this.entityId = entityId;
		if (this.entityId == 0)
		{
			throw new ArgumentOutOfRangeException("entityId");
		}
		IsStatic = isStatic;
		filterDescriptorCollection = new FilterDescriptorCollection(this);
		parameterCollection = new ParameterCollection(this);
		methodInstanceCollection = new MethodInstanceCollection(this);
	}

	public static Method GetById(uint id)
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetMethodById");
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
				return new Method(id, (string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], Convert.ToUInt32((int)sqlDataReader["ClassId"]), (bool)sqlDataReader["IsStatic"]);
			}
			throw new MetadataObjectNotFoundException(typeof(Method), string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8584), new object[1] { id.ToString(CultureInfo.CurrentCulture) }));
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}

	public bool IsInstantiated()
	{
		SqlCommand sqlCommand = new SqlCommand("SELECT TOP 1 Id FROM AR_MethodInstance WHERE MethodId = @methodId");
		sqlCommand.CommandType = CommandType.Text;
		SqlParameter sqlParameter = new SqlParameter("@methodId", base.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			return sqlDataReader.Read();
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}

	internal static Method Create(string name, bool isCached, bool isStatic, Entity entity)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8586), new object[1] { "Entity" }), "name");
		}
		if (name.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8587), new object[1] { "Entity" }), "name");
		}
		if (!entity.GetAccessControlList().AccessCheck(BdcRights.Edit))
		{
			throw new AccessDeniedException(entity.GetAccessControlList(), entity.GetType(), entity.Name);
		}
		SqlCommand sqlCommand = new SqlCommand("proc_ar_CreateMethod");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		MetadataObject.CreateInternal(sqlCommand, name, isCached);
		SqlParameter sqlParameter = new SqlParameter("@IsStatic", isStatic);
		sqlParameter.SqlDbType = SqlDbType.Bit;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@ClassId", entity.Id);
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
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Method), objectCache: false);
			return GetById(num2);
		case -1:
			throw new DuplicateMetadataObjectException(name, "name", typeof(Method));
		case -3:
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8589), new object[3] { 50, "Method", "DataClass" }), typeof(Method), 50);
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), typeof(Method));
		}
	}

	public override void Read()
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetMethodById");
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
				IsStatic = (bool)sqlDataReader["IsStatic"];
				if (entityId != Convert.ToUInt32((int)sqlDataReader["ClassId"]))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8592), new object[2] { "Entity", "Method" }));
				}
				return;
			}
			throw new MetadataObjectNotFoundException(typeof(Method), string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8584), new object[1] { base.Id.ToString(CultureInfo.CurrentCulture) }));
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
		SqlCommand sqlCommand = new SqlCommand("proc_ar_UpdateMethodById");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		UpdateInternal(sqlCommand);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		switch (num)
		{
		case 0:
			version = (int)sqlCommand.Parameters["@Version"].Value;
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Method), objectCache: true);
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
		SqlParameter sqlParameter = new SqlParameter("@IsStatic", IsStatic);
		sqlParameter.SqlDbType = SqlDbType.Bit;
		sqlCmd.Parameters.Add(sqlParameter);
	}

	public override void Delete()
	{
		FormDigestWrapper.ValidateFormDigest();
		base.Delete();
		foreach (MethodInstance methodInstance in MethodInstances)
		{
			methodInstance.Delete();
		}
		foreach (FilterDescriptor filterDescriptor in FilterDescriptors)
		{
			filterDescriptor.Delete();
		}
		foreach (Parameter parameter in Parameters)
		{
			parameter.Delete();
		}
		SqlCommand sqlCommand = new SqlCommand("proc_ar_DeleteMethodById");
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
				"Method",
				base.Name,
				base.Id.ToString(CultureInfo.CurrentCulture)
			}), GetType(), "Id=" + base.Id.ToString(CultureInfo.CurrentCulture));
		case -5:
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8593), new object[3] { "Method", base.Name, base.Id }));
		case -6:
			throw new ConcurrentModificationException(base.Id, GetType());
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), GetType());
		case 0:
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Method), objectCache: true);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Method), objectCache: false);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.FilterDescriptor), objectCache: true);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.FilterDescriptor), objectCache: false);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.MethodInstance), objectCache: true);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.MethodInstance), objectCache: false);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Parameter), objectCache: true);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Parameter), objectCache: false);
			break;
		}
	}

	public static Method MergeXml(XmlReader xmlReader, ParseContext context, Entity entity, PackageContents packageContents)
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
		Method method = null;
		if (xmlReader.Name != null && xmlReader.Name.Equals("Method") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals("http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog"))
		{
			string text = MetadataObject.ReadXmlName(xmlReader, context);
			foreach (Method method2 in entity.Methods)
			{
				if (method2.Name.Equals(text))
				{
					method = method2;
					break;
				}
			}
			if (method == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8726), new object[2]
				{
					typeof(Method).Name,
					text
				}));
			}
			xmlReader.Read();
			ReadChildren(xmlReader, method, context, packageContents);
		}
		else
		{
			MetadataObject.ResolveMissingElement("Method", xmlReader, context);
		}
		if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
		{
			xmlReader.Read();
		}
		return method;
	}

	public static Method ReadXml(XmlReader xmlReader, ParseContext context, Entity entity, PackageContents packageContents)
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
		Method method = null;
		if (xmlReader.Name != null && xmlReader.Name.Equals("Method") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals("http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog"))
		{
			string text = MetadataObject.ReadXmlName(xmlReader, context);
			context.ReadMethod(text);
			string text2 = MetadataObject.ReadXmlDisplayName(xmlReader, context);
			bool flag = MetadataObject.ReadXmlIsCached(xmlReader, context);
			string text3 = xmlReader.GetAttribute("IsStatic");
			if (text3 == null)
			{
				MetadataObject.ResolveMissingAttribute("IsStatic", xmlReader, context);
				text3 = "true";
			}
			MethodCollection methods = entity.Methods;
			method = methods.Create(text, flag, XmlConvert.ToBoolean(text3));
			method.DefaultDisplayName = ((text2 != null) ? text2 : text);
			xmlReader.Read();
			ReadChildren(xmlReader, method, context, packageContents);
			context.ShiftRemainingDefaultValuesToGlobalScope();
		}
		else
		{
			MetadataObject.ResolveMissingElement("Method", xmlReader, context);
		}
		if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
		{
			xmlReader.Read();
		}
		return method;
	}

	private static void ReadChildren(XmlReader xmlReader, Method method, ParseContext context, PackageContents packageContents)
	{
		method.ReadXmlLocalizedNames(xmlReader, context, (packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames);
		method.ReadXmlProperties(xmlReader, context, (packageContents & PackageContents.Properties) == PackageContents.Properties);
		method.ReadXmlSecurity(xmlReader, context, (packageContents & PackageContents.Permissions) == PackageContents.Permissions);
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name.Equals("FilterDescriptors"))
		{
			xmlReader.Read();
			do
			{
				if ((packageContents & PackageContents.Model) == PackageContents.Model)
				{
					FilterDescriptor.ReadXml(xmlReader, context, method, packageContents);
				}
				else
				{
					FilterDescriptor.MergeXml(xmlReader, context, method, packageContents);
				}
			}
			while (xmlReader.Name.Equals("FilterDescriptor") && xmlReader.NodeType == XmlNodeType.Element);
			if (xmlReader.Name.Equals("FilterDescriptors") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
		}
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name.Equals("Parameters"))
		{
			xmlReader.Read();
			do
			{
				if ((packageContents & PackageContents.Model) == PackageContents.Model)
				{
					Parameter.ReadXml(xmlReader, context, method, packageContents);
				}
				else
				{
					Parameter.MergeXml(xmlReader, context, method, packageContents);
				}
			}
			while (xmlReader.Name.Equals("Parameter") && xmlReader.NodeType == XmlNodeType.Element);
			if (xmlReader.Name.Equals("Parameters") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
		}
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name.Equals("MethodInstances"))
		{
			xmlReader.Read();
			do
			{
				MethodInstance methodInstance = null;
				methodInstance = (((packageContents & PackageContents.Model) != PackageContents.Model) ? MethodInstance.MergeXml(xmlReader, context, method, packageContents) : MethodInstance.ReadXml(xmlReader, context, method, packageContents));
				context.WriteMethodInstanceDefaultValues(methodInstance);
			}
			while (xmlReader.Name.Equals("MethodInstance") && xmlReader.NodeType == XmlNodeType.Element);
			if (xmlReader.Name.Equals("MethodInstances") && xmlReader.NodeType == XmlNodeType.EndElement)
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
		xmlWriter.WriteStartElement("Method");
		if ((packageContents & PackageContents.Model) == PackageContents.Model && !IsStatic)
		{
			xmlWriter.WriteAttributeString("IsStatic", isStatic.ToString().ToLowerInvariant());
		}
		base.WriteXml(xmlWriter, packageContents);
		IList<FilterDescriptor> list = new List<FilterDescriptor>(FilterDescriptors);
		if (list.Count > 0)
		{
			xmlWriter.WriteStartElement("FilterDescriptors");
			foreach (FilterDescriptor item in list)
			{
				item.WriteXml(xmlWriter, packageContents);
			}
			xmlWriter.WriteEndElement();
		}
		IList<Parameter> list2 = new List<Parameter>(Parameters);
		if (list2.Count > 0)
		{
			xmlWriter.WriteStartElement("Parameters");
			foreach (Parameter item2 in list2)
			{
				item2.WriteXml(xmlWriter, packageContents);
			}
			xmlWriter.WriteEndElement();
		}
		IList<MethodInstance> list3 = new List<MethodInstance>(MethodInstances);
		IList<MethodInstance> list4 = new List<MethodInstance>();
		foreach (MethodInstance item3 in list3)
		{
			if (!(item3 is Association))
			{
				list4.Add(item3);
			}
		}
		if (list4.Count > 0)
		{
			xmlWriter.WriteStartElement("MethodInstances");
			foreach (MethodInstance item4 in list4)
			{
				item4.WriteXml(xmlWriter, packageContents);
			}
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
	}

	protected override IList<IndividuallySecurableMetadataObject> GetIndividuallySecurableMetadataObjectChildren()
	{
		return new List<IndividuallySecurableMetadataObject>(0);
	}
}
