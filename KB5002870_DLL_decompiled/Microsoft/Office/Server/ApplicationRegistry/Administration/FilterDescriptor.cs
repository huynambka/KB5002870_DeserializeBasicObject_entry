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
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Administration;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class FilterDescriptor : AccessControlledMetadataObject
{
	internal const string SpGetFilterDescriptorById = "proc_ar_GetFilterDescriptorById";

	internal const string SpCreateFilterDescriptor = "proc_ar_CreateFilterDescriptor";

	internal const string SpUpdateFilterDescriptorById = "proc_ar_UpdateFilterDescriptorById";

	internal const string SpDeleteFilterDescriptorById = "proc_ar_DeleteFilterDescriptorById";

	internal const string ColNameTypeName = "TypeName";

	internal const string ColNameMethodId = "MethodId";

	internal const string ParamNameTypeName = "@TypeName";

	internal const string ParamNameMethodId = "@MethodId";

	private const int MaxFilterDescriptorsPerMethod = 200;

	private Type type;

	private uint methodId;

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
			if (!value.IsSubclassOf(typeof(FilterBase)))
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8676), "value");
			}
			type = value;
		}
	}

	public Method Method => Method.GetById(methodId);

	internal FilterDescriptor(uint id, string name, bool isCached, int version, uint methodId, Type type)
		: base(id, name, isCached, version)
	{
		Type = type;
		this.methodId = methodId;
		if (this.methodId == 0)
		{
			throw new ArgumentOutOfRangeException("methodId");
		}
	}

	public static FilterDescriptor GetById(uint id)
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetFilterDescriptorById");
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
					return new FilterDescriptor(Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], Convert.ToUInt32((int)sqlDataReader["MethodId"]), Type.GetType((string)sqlDataReader["TypeName"], throwOnError: true));
				}
				catch (TypeLoadException inner)
				{
					throw new InvalidMetadataObjectException(null, inner, Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "TypeName", typeof(FilterDescriptor));
				}
				catch (FileNotFoundException inner2)
				{
					throw new InvalidMetadataObjectException(null, inner2, Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "TypeName", typeof(FilterDescriptor));
				}
				catch (FileLoadException inner3)
				{
					throw new InvalidMetadataObjectException(null, inner3, Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "TypeName", typeof(FilterDescriptor));
				}
				catch (ArgumentException inner4)
				{
					throw new InvalidMetadataObjectException(null, inner4, Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "TypeName", typeof(FilterDescriptor));
				}
			}
			throw new MetadataObjectNotFoundException(typeof(FilterDescriptor), string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8584), new object[1] { id.ToString(CultureInfo.CurrentCulture) }));
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}

	internal static FilterDescriptor Create(string name, bool isCached, string typeName, Method method)
	{
		if (method == null)
		{
			throw new ArgumentNullException("method");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8586), new object[1] { "FilterDescriptor" }), "name");
		}
		if (name.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8587), new object[1] { "FilterDescriptor" }), "name");
		}
		if (string.IsNullOrEmpty(typeName))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8677), "typeName");
		}
		if (typeName.Length > 255)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8678), "typeName");
		}
		if (!method.GetAccessControlList().AccessCheck(BdcRights.Edit))
		{
			throw new AccessDeniedException(method.GetAccessControlList(), method.GetType(), method.Name);
		}
		Type type = null;
		try
		{
			type = Type.GetType(typeName, throwOnError: true);
		}
		catch (TypeLoadException innerException)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8679), "typeName", innerException);
		}
		catch (FileNotFoundException innerException2)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8680), "typeName", innerException2);
		}
		catch (FileLoadException innerException3)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8681), "typeName", innerException3);
		}
		if (!type.IsSubclassOf(typeof(FilterBase)))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8676), "typeName");
		}
		SqlCommand sqlCommand = new SqlCommand("proc_ar_CreateFilterDescriptor");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		MetadataObject.CreateInternal(sqlCommand, name, isCached);
		SqlParameter sqlParameter = new SqlParameter("@TypeName", typeName);
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@MethodId", method.Id);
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
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.FilterDescriptor), objectCache: false);
			return GetById(num2);
		case -1:
			throw new DuplicateMetadataObjectException(name, "name", typeof(FilterDescriptor));
		case -3:
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8589), new object[3] { 200, "FilterDescriptor", "Method" }), typeof(FilterDescriptor), 200);
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), typeof(FilterDescriptor));
		}
	}

	public override void Read()
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetFilterDescriptorById");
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
				if (methodId != Convert.ToUInt32((int)sqlDataReader["MethodId"]))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8592), new object[2] { "Method", "FilterDescriptor" }));
				}
				try
				{
					Type = Type.GetType((string)sqlDataReader["TypeName"], throwOnError: true);
					return;
				}
				catch (TypeLoadException inner)
				{
					throw new InvalidMetadataObjectException(null, inner, Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "TypeName", typeof(FilterDescriptor));
				}
				catch (FileNotFoundException inner2)
				{
					throw new InvalidMetadataObjectException(null, inner2, Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "TypeName", typeof(FilterDescriptor));
				}
				catch (FileLoadException inner3)
				{
					throw new InvalidMetadataObjectException(null, inner3, Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "TypeName", typeof(FilterDescriptor));
				}
				catch (ArgumentException inner4)
				{
					throw new InvalidMetadataObjectException(null, inner4, Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], "TypeName", typeof(FilterDescriptor));
				}
			}
			throw new MetadataObjectNotFoundException(typeof(FilterDescriptor), string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8584), new object[1] { base.Id.ToString(CultureInfo.CurrentCulture) }));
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
		SqlCommand sqlCommand = new SqlCommand("proc_ar_UpdateFilterDescriptorById");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		UpdateInternal(sqlCommand);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		switch (num)
		{
		case 0:
			version = (int)sqlCommand.Parameters["@Version"].Value;
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.FilterDescriptor), objectCache: true);
			break;
		case -1:
			throw new DuplicateMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8791), new object[1] { base.Name }));
		case -2:
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8793), new object[1] { base.Id }), GetType(), "Id=" + base.Id);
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
		SqlCommand sqlCommand = new SqlCommand("proc_ar_DeleteFilterDescriptorById");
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
				"FilterDescriptor",
				base.Name,
				base.Id.ToString(CultureInfo.CurrentCulture)
			}), GetType(), "Id=" + base.Id.ToString(CultureInfo.CurrentCulture));
		case -5:
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8593), new object[3] { "FilterDescriptor", base.Name, base.Id }));
		case -6:
			throw new ConcurrentModificationException(base.Id, GetType());
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), GetType());
		case 0:
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.FilterDescriptor), objectCache: true);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.FilterDescriptor), objectCache: false);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.TypeDescriptor), objectCache: true);
			break;
		}
	}

	public static FilterDescriptor MergeXml(XmlReader xmlReader, ParseContext context, Method method, PackageContents packageContents)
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
		FilterDescriptor filterDescriptor = null;
		if (xmlReader.Name != null && xmlReader.Name.Equals("FilterDescriptor") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals("http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog"))
		{
			string text = MetadataObject.ReadXmlName(xmlReader, context);
			foreach (FilterDescriptor filterDescriptor2 in method.FilterDescriptors)
			{
				if (filterDescriptor2.Name.Equals(text))
				{
					filterDescriptor = filterDescriptor2;
					break;
				}
			}
			if (filterDescriptor == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8726), new object[2]
				{
					typeof(FilterDescriptor).Name,
					text
				}));
			}
			xmlReader.Read();
			filterDescriptor.ReadXmlLocalizedNames(xmlReader, context, (packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames);
			filterDescriptor.ReadXmlProperties(xmlReader, context, (packageContents & PackageContents.Properties) == PackageContents.Properties);
			if (xmlReader.Name.Equals("FilterDescriptor") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
		}
		else
		{
			MetadataObject.ResolveMissingElement("FilterDescriptor", xmlReader, context);
		}
		if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
		{
			xmlReader.Read();
		}
		return filterDescriptor;
	}

	public static FilterDescriptor ReadXml(XmlReader xmlReader, ParseContext context, Method method, PackageContents packageContents)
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
		FilterDescriptor filterDescriptor = null;
		if (xmlReader.Name != null && xmlReader.Name.Equals("FilterDescriptor") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals("http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog"))
		{
			string text = MetadataObject.ReadXmlName(xmlReader, context);
			string text2 = MetadataObject.ReadXmlDisplayName(xmlReader, context);
			bool flag = MetadataObject.ReadXmlIsCached(xmlReader, context);
			string attribute = xmlReader.GetAttribute("Type");
			if (attribute == null)
			{
				MetadataObject.ResolveMissingAttribute("Type", xmlReader, context);
			}
			string typeName = null;
			if (attribute.Equals("ExactMatch"))
			{
				typeName = typeof(EqualsFilter).FullName;
			}
			else if (attribute.Equals("Limit"))
			{
				typeName = typeof(LimitFilter).FullName;
			}
			else if (attribute.Equals("Wildcard"))
			{
				typeName = typeof(WildcardFilter).FullName;
			}
			else if (attribute.Equals("Range"))
			{
				typeName = typeof(RangeFilter).FullName;
			}
			else if (attribute.Equals("UserContext"))
			{
				typeName = typeof(UserContextFilter).FullName;
			}
			else if (attribute.Equals("Username"))
			{
				typeName = typeof(UsernameCredentialFilter).FullName;
			}
			else if (attribute.Equals("Password"))
			{
				typeName = typeof(PasswordCredentialFilter).FullName;
			}
			else if (attribute.Equals("LastId"))
			{
				typeName = typeof(LastIdFilter).FullName;
			}
			else if (attribute.Equals("SsoTicket"))
			{
				typeName = typeof(SsoTicketFilter).FullName;
			}
			else if (attribute.Equals("UserProfile"))
			{
				typeName = typeof(UserProfileFilter).FullName;
			}
			else if (attribute.Equals("Comparison"))
			{
				typeName = typeof(ComparisonFilter).FullName;
			}
			FilterDescriptorCollection filterDescriptors = method.FilterDescriptors;
			filterDescriptor = filterDescriptors.Create(text, flag, typeName);
			filterDescriptor.DefaultDisplayName = ((text2 != null) ? text2 : text);
			xmlReader.Read();
			filterDescriptor.ReadXmlLocalizedNames(xmlReader, context, (packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames);
			filterDescriptor.ReadXmlProperties(xmlReader, context, (packageContents & PackageContents.Properties) == PackageContents.Properties);
			if (xmlReader.Name.Equals("FilterDescriptor") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
		}
		else
		{
			MetadataObject.ResolveMissingElement("FilterDescriptor", xmlReader, context);
		}
		if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
		{
			xmlReader.Read();
		}
		return filterDescriptor;
	}

	public override void WriteXml(XmlWriter xmlWriter, PackageContents packageContents)
	{
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		xmlWriter.WriteStartElement("FilterDescriptor");
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			if (Type == typeof(EqualsFilter))
			{
				xmlWriter.WriteAttributeString("Type", "ExactMatch");
			}
			else if (Type == typeof(LimitFilter))
			{
				xmlWriter.WriteAttributeString("Type", "Limit");
			}
			else if (Type == typeof(WildcardFilter))
			{
				xmlWriter.WriteAttributeString("Type", "Wildcard");
			}
			else if (Type == typeof(RangeFilter))
			{
				xmlWriter.WriteAttributeString("Type", "Range");
			}
			else if (Type == typeof(UserContextFilter))
			{
				xmlWriter.WriteAttributeString("Type", "UserContext");
			}
			else if (Type == typeof(UsernameCredentialFilter))
			{
				xmlWriter.WriteAttributeString("Type", "Username");
			}
			else if (Type == typeof(PasswordCredentialFilter))
			{
				xmlWriter.WriteAttributeString("Type", "Password");
			}
			else if (Type == typeof(LastIdFilter))
			{
				xmlWriter.WriteAttributeString("Type", "LastId");
			}
			else if (Type == typeof(SsoTicketFilter))
			{
				xmlWriter.WriteAttributeString("Type", "SsoTicket");
			}
			else if (Type == typeof(UserProfileFilter))
			{
				xmlWriter.WriteAttributeString("Type", "UserProfile");
			}
			else if (Type == typeof(ComparisonFilter))
			{
				xmlWriter.WriteAttributeString("Type", "Comparison");
			}
		}
		base.WriteXml(xmlWriter, packageContents);
		xmlWriter.WriteEndElement();
	}

	protected override IndividuallySecurableMetadataObject GetNearestIndividuallySecurableMetadataObjectAncestor()
	{
		return Method;
	}
}
