using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Threading;
using System.Xml;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.Db;
using Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.WebService;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Administration;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class MetadataObject
{
	internal const bool ObjectCache = true;

	internal const bool RelationshipCache = false;

	internal const string ColNameId = "Id";

	internal const string ColNameName = "Name";

	internal const string ColNameIsCached = "IsCached";

	internal const string ColNameVersion = "Version";

	internal const string ParamNameId = "@Id";

	internal const string ParamNameName = "@Name";

	internal const string ParamNameIsCached = "@IsCached";

	internal const string ParamNameVersion = "@Version";

	internal const string ParamNameErrorCode = "@ErrorCode";

	internal const string ParamNameCreatedId = "@CreatedId";

	internal const int AllIsWell = 0;

	internal const int DuplicateDataFound = -1;

	internal const int ObjectNotFound = -2;

	internal const int LimitedExceeded = -3;

	internal const int InvalidField = -4;

	internal const int UndeletedChildFound = -5;

	internal const int ConcurrencyViolation = -6;

	internal static CultureInfo MetadataObjectNameCultureInfo = new CultureInfo("en");

	private PropertyCollection propertyCollection;

	private LocalizedNameCollection localizedNameCollection;

	private uint id;

	private string name;

	private bool isCached;

	protected int version;

	public uint Id => id;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value.Length == 0)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8586), new object[1] { "MetadataObject" }), "value");
			}
			if (value.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8587), new object[1] { "MetadataObject" }), "value");
			}
			name = value;
		}
	}

	public string DefaultDisplayName
	{
		get
		{
			foreach (LocalizedName item in localizedNameCollection)
			{
				if (item.Lcid == 0)
				{
					return item.Value;
				}
			}
			return Name;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value.Length == 0)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8586), new object[1] { "MetadataObject" }), "value");
			}
			if (value.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8587), new object[1] { "MetadataObject" }), "value");
			}
			localizedNameCollection.Add(0u, value);
		}
	}

	public string LocalizedDisplayName
	{
		get
		{
			if (Thread.CurrentThread.CurrentUICulture == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8721)));
			}
			uint num = Convert.ToUInt32(Thread.CurrentThread.CurrentUICulture.LCID);
			foreach (LocalizedName item in localizedNameCollection)
			{
				if (item.Lcid == num)
				{
					return item.Value;
				}
			}
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8722), new object[3] { num, Name, Id }));
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value.Length == 0)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8586), new object[1] { "MetadataObject" }), "value");
			}
			if (value.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8587), new object[1] { "MetadataObject" }), "value");
			}
			if (Thread.CurrentThread.CurrentUICulture == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8721)));
			}
			uint lcid = Convert.ToUInt32(Thread.CurrentThread.CurrentUICulture.LCID);
			localizedNameCollection.Add(lcid, value);
		}
	}

	public LocalizedNameCollection LocalizedDisplayNames => localizedNameCollection;

	public bool IsCached
	{
		get
		{
			return isCached;
		}
		set
		{
			isCached = value;
		}
	}

	public PropertyCollection Properties => propertyCollection;

	protected MetadataObject(uint id, string name, bool isCached, int version)
	{
		this.id = id;
		if (this.id == 0)
		{
			throw new ArgumentOutOfRangeException("id");
		}
		this.version = version;
		Name = name;
		IsCached = isCached;
		propertyCollection = new PropertyCollection(this);
		localizedNameCollection = new LocalizedNameCollection(this);
	}

	public bool ContainsLocalizedDisplayName()
	{
		uint num = Convert.ToUInt32(Thread.CurrentThread.CurrentUICulture.LCID);
		foreach (LocalizedName item in localizedNameCollection)
		{
			if (item.Lcid == num)
			{
				return true;
			}
		}
		return false;
	}

	public virtual void Read()
	{
	}

	public virtual void Update()
	{
	}

	public virtual void Delete()
	{
	}

	protected virtual void ReadInternal(SqlCommand sqlCmd)
	{
		SqlParameter sqlParameter = new SqlParameter("@MetadataObjectId", Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCmd.Parameters.Add(sqlParameter);
		ULS.SendTraceTag(41009352u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Setting up refresh of {0} with name {1}: ", GetType().Name, Name);
	}

	protected virtual void UpdateInternal(SqlCommand sqlCmd)
	{
		SqlParameter sqlParameter = new SqlParameter("@Id", Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCmd.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@Name", Name);
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlCmd.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@IsCached", IsCached);
		sqlParameter.SqlDbType = SqlDbType.Bit;
		sqlCmd.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@Version", version);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlParameter.Direction = ParameterDirection.InputOutput;
		sqlCmd.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = "@ErrorCode";
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlParameter.Direction = ParameterDirection.Output;
		sqlCmd.Parameters.Add(sqlParameter);
		ULS.SendTraceTag(41009353u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Setting up update of {0} with name {1}: ", GetType().Name, Name);
	}

	protected virtual void DeleteInternal(SqlCommand sqlCmd)
	{
		SqlParameter sqlParameter = new SqlParameter("@Id", Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCmd.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@Version", version);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCmd.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = "@ErrorCode";
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlParameter.Direction = ParameterDirection.Output;
		sqlCmd.Parameters.Add(sqlParameter);
		ULS.SendTraceTag(41009354u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Setting up deletion of {0} with name {1}: ", GetType().Name, Name);
	}

	internal static void CreateInternal(SqlCommand sqlCmd, string name, bool isCached)
	{
		SqlParameter sqlParameter = new SqlParameter("@Name", name);
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlCmd.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@IsCached", isCached);
		sqlParameter.SqlDbType = SqlDbType.Bit;
		sqlCmd.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = "@ErrorCode";
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlParameter.Direction = ParameterDirection.Output;
		sqlCmd.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = "@CreatedId";
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlParameter.Direction = ParameterDirection.Output;
		sqlCmd.Parameters.Add(sqlParameter);
		ULS.SendTraceTag(41009355u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Setting up creation of {0}: ", name);
	}

	protected static void ResolveMissingElement(string elementName, XmlReader xmlReader, ParseContext context)
	{
		string error = "Expecting Element '" + elementName + "'; found Element '" + xmlReader.Name + "'";
		context.AddError(error);
	}

	protected static void ResolveMissingAttribute(string attributeName, XmlReader xmlReader, ParseContext context)
	{
		string error = "Expecting Attribute '" + attributeName + "' in Element '" + xmlReader.Name + "'";
		context.AddError(error);
	}

	protected static void ResolveInvalidElement(string elementName, string error, XmlReader xmlReader, ParseContext context)
	{
		string error2 = "Expected Element '" + elementName + "' has invalid format: " + error;
		context.AddError(error2);
	}

	protected static void ResolveInvalidAttribute(string attributeName, string attributeValue, XmlReader xmlReader, ParseContext context)
	{
		string error = "Expected Attribute '" + attributeName + "' with value '" + attributeValue + "' in Element '" + xmlReader.Name + "' has an invalid format";
		context.AddError(error);
	}

	internal static string ReadXmlName(XmlReader xmlReader, ParseContext context)
	{
		string attribute = xmlReader.GetAttribute("Name");
		if (attribute == null)
		{
			ResolveMissingAttribute("Name", xmlReader, context);
		}
		return attribute;
	}

	internal static string ReadXmlDisplayName(XmlReader xmlReader, ParseContext context)
	{
		return xmlReader.GetAttribute("DefaultDisplayName");
	}

	internal static bool ReadXmlIsCached(XmlReader xmlReader, ParseContext context)
	{
		string attribute = xmlReader.GetAttribute("IsCached");
		if (attribute == null)
		{
			return true;
		}
		return XmlConvert.ToBoolean(attribute);
	}

	internal virtual void ReadXmlProperties(XmlReader xmlReader, ParseContext context, bool commit)
	{
		while (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.IsEmptyElement && xmlReader.Name.Equals("Properties"))
		{
			xmlReader.Read();
		}
		else
		{
			if (!xmlReader.Name.Equals("Properties"))
			{
				return;
			}
			PropertyCollection properties = Properties;
			IDictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (Property item in properties)
			{
				dictionary[item.Name] = item.Value;
			}
			if (xmlReader.ReadToDescendant("Property"))
			{
				do
				{
					string attribute = xmlReader.GetAttribute("Name");
					if (attribute == null)
					{
						ResolveMissingAttribute("Name", xmlReader, context);
					}
					string attribute2 = xmlReader.GetAttribute("Type");
					if (attribute2 == null)
					{
						ResolveMissingAttribute("Type", xmlReader, context);
					}
					Type type = null;
					try
					{
						type = Type.GetType(attribute2, throwOnError: false);
						if (type == null && attribute2.StartsWith("System.Data.", StringComparison.OrdinalIgnoreCase))
						{
							type = typeof(CommandType).Assembly.GetType(attribute2, throwOnError: true);
						}
						else if (type == null)
						{
							type = Type.GetType(attribute2, throwOnError: true);
						}
					}
					catch (Exception)
					{
						throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8724), new object[3] { attribute2, attribute, Name }));
					}
					if (xmlReader.IsEmptyElement && !type.Equals(typeof(string)))
					{
						throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8723), new object[3] { attribute, attribute2, Name }));
					}
					object obj = null;
					if (attribute.Equals("Version") && GetType() == typeof(LobSystem))
					{
						throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8725), new object[1] { "Version" }));
					}
					if (attribute.Equals("DatabaseAccessProvider") && GetType() == typeof(LobSystemInstance))
					{
						obj = xmlReader.ReadElementString();
						if (obj == null || !Enum.IsDefined(typeof(DbAccessProvider), obj))
						{
							throw new InvalidMetadataPropertyException(attribute, Name, GetType());
						}
						obj = Enum.Parse(typeof(DbAccessProvider), (string)obj);
					}
					else if (attribute.Equals("AuthenticationMode") && GetType() == typeof(LobSystemInstance))
					{
						obj = xmlReader.ReadElementString();
						if (obj == null || !Enum.IsDefined(typeof(DbAuthenticationMode), obj))
						{
							throw new InvalidMetadataPropertyException(attribute, Name, GetType());
						}
						obj = Enum.Parse(typeof(DbAuthenticationMode), (string)obj);
					}
					else if ((attribute.Equals("WebServiceAuthenticationMode") && GetType() == typeof(LobSystemInstance)) || (attribute.Equals("WsdlFetchAuthenticationMode") && GetType() == typeof(LobSystem)))
					{
						obj = xmlReader.ReadElementString();
						if (obj == null || !Enum.IsDefined(typeof(HttpAuthenticationMode), obj))
						{
							throw new InvalidMetadataPropertyException(attribute, Name, GetType());
						}
						obj = Enum.Parse(typeof(HttpAuthenticationMode), (string)obj);
					}
					else if (attribute.Equals("RdbCommandType") && GetType() == typeof(Method))
					{
						obj = xmlReader.ReadElementString();
						if (obj == null || !Enum.IsDefined(typeof(CommandType), obj))
						{
							throw new InvalidMetadataPropertyException(attribute, Name, GetType());
						}
						obj = Enum.Parse(typeof(CommandType), (string)obj);
					}
					else if (type.Equals(typeof(DateTime)))
					{
						try
						{
							obj = XmlConvert.ToDateTime(xmlReader.ReadElementContentAsString(), "u");
						}
						catch (FormatException inner)
						{
							throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8723), new object[3] { attribute, attribute2, Name }), inner, context);
						}
						obj = ((DateTime)obj).ToLocalTime();
					}
					else if (type.Equals(typeof(bool)))
					{
						try
						{
							obj = XmlConvert.ToBoolean(xmlReader.ReadElementContentAsString());
						}
						catch (FormatException inner2)
						{
							throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8723), new object[3] { attribute, attribute2, Name }), inner2, context);
						}
					}
					else if (type.Equals(typeof(Guid)))
					{
						try
						{
							obj = XmlConvert.ToGuid(xmlReader.ReadElementContentAsString());
						}
						catch (FormatException inner3)
						{
							throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8723), new object[3] { attribute, attribute2, Name }), inner3, context);
						}
					}
					else if (typeof(Enum).IsAssignableFrom(type))
					{
						string value = xmlReader.ReadElementString();
						if (!Enum.IsDefined(type, value))
						{
							throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8723), new object[3] { attribute, attribute2, Name }), context);
						}
						obj = Enum.Parse(type, value);
					}
					else if (!type.Equals(typeof(long)) && !type.Equals(typeof(int)) && !type.Equals(typeof(short)) && !type.Equals(typeof(byte)) && !type.Equals(typeof(bool)) && !type.Equals(typeof(double)) && !type.Equals(typeof(DateTime)) && !type.Equals(typeof(decimal)) && !type.Equals(typeof(float)) && !type.Equals(typeof(string)) && !type.Equals(typeof(Guid)))
					{
						if (!type.Equals(typeof(ulong)) && !type.Equals(typeof(uint)) && !type.Equals(typeof(ushort)))
						{
							ULS.SendTraceTag(41009356u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "The deserialization of complex types is not supported anymore. Please update your business data catalog models if you rely on that functionality.");
							throw new InvalidMetadataPropertyException("Unsupported type", attribute, Name, GetType());
						}
						try
						{
							obj = xmlReader.ReadElementContentAs(type, null);
						}
						catch (XmlException inner4)
						{
							throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8723), new object[3] { attribute, attribute2, Name }), inner4, context);
						}
					}
					else
					{
						try
						{
							if (!xmlReader.IsEmptyElement)
							{
								obj = xmlReader.ReadElementContentAs(type, null);
							}
							else
							{
								obj = "";
								xmlReader.ReadElementString();
							}
						}
						catch (XmlException inner5)
						{
							throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8723), new object[3] { attribute, attribute2, Name }), inner5, context);
						}
					}
					if (dictionary.ContainsKey(attribute) && !attribute.Equals("LobSystemName"))
					{
						context.AddError(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8736), new object[3]
						{
							attribute,
							(obj != null) ? obj.ToString() : "null",
							Name
						}));
					}
					dictionary[attribute] = obj;
					if (!commit)
					{
						continue;
					}
					properties.Clear();
					foreach (KeyValuePair<string, object> item2 in dictionary)
					{
						properties.Add(item2.Key, item2.Value);
					}
				}
				while (xmlReader.Name.Equals("Property"));
			}
			xmlReader.Read();
		}
	}

	internal virtual void ReadXmlLocalizedNames(XmlReader xmlReader, ParseContext context, bool commit)
	{
		while (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.IsEmptyElement && xmlReader.Name.Equals("LocalizedDisplayNames"))
		{
			xmlReader.Read();
		}
		else
		{
			if (!xmlReader.Name.Equals("LocalizedDisplayNames"))
			{
				return;
			}
			LocalizedNameCollection localizedDisplayNames = LocalizedDisplayNames;
			IDictionary<uint, string> dictionary = new Dictionary<uint, string>();
			foreach (LocalizedName item in localizedDisplayNames)
			{
				dictionary[item.Lcid] = item.Value;
			}
			if (xmlReader.ReadToDescendant("LocalizedDisplayName"))
			{
				do
				{
					string attribute = xmlReader.GetAttribute("LCID");
					if (attribute == null)
					{
						ResolveMissingAttribute("LCID", xmlReader, context);
					}
					uint num = 0u;
					try
					{
						num = Convert.ToUInt32(attribute, NumberFormatInfo.InvariantInfo);
					}
					catch (FormatException)
					{
						ResolveInvalidAttribute("LCID", attribute, xmlReader, context);
					}
					if (xmlReader.IsEmptyElement)
					{
						ResolveInvalidElement("LocalizedDisplayName", "The Element is empty", xmlReader, context);
					}
					string text = xmlReader.ReadElementContentAsString();
					if (dictionary.ContainsKey(num))
					{
						context.AddError(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8716), new object[2] { text, num }));
					}
					dictionary[num] = text;
					if (!commit)
					{
						continue;
					}
					localizedDisplayNames.Clear();
					foreach (KeyValuePair<uint, string> item2 in dictionary)
					{
						localizedDisplayNames.Add(item2.Key, item2.Value);
					}
				}
				while (xmlReader.Name.Equals("LocalizedDisplayName"));
			}
			xmlReader.Read();
		}
	}

	public virtual void WriteXml(XmlWriter xmlWriter, PackageContents packageContents)
	{
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		xmlWriter.WriteAttributeString("Name", Name);
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			if (!DefaultDisplayName.Equals(Name))
			{
				xmlWriter.WriteAttributeString("DefaultDisplayName", DefaultDisplayName);
			}
			if (!IsCached)
			{
				xmlWriter.WriteAttributeString("IsCached", IsCached.ToString().ToLowerInvariant());
			}
		}
		if ((packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames)
		{
			WriteXmlLocalizedNames(xmlWriter);
		}
		if ((packageContents & PackageContents.Properties) == PackageContents.Properties)
		{
			WriteXmlProperties(xmlWriter);
		}
	}

	public virtual void WriteXmlProperties(XmlWriter xmlWriter)
	{
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		IDictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (Property property in Properties)
		{
			dictionary[property.Name] = property.Value;
		}
		if (this is LobSystem && dictionary.ContainsKey("Version"))
		{
			dictionary.Remove("Version");
		}
		if (dictionary.Count <= 0)
		{
			return;
		}
		xmlWriter.WriteStartElement("Properties");
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			xmlWriter.WriteStartElement("Property");
			xmlWriter.WriteAttributeString("Name", item.Key);
			object value = item.Value;
			if (value is long || value is int || value is short || value is byte || value is bool || value is double || value is DateTime || value is decimal || value is float || value is string || value is ushort || value is uint || value is ulong || value is Guid || value is Enum)
			{
				if (value is Enum)
				{
					if (value.GetType().Assembly.FullName.Equals(Assembly.GetExecutingAssembly().FullName))
					{
						xmlWriter.WriteAttributeString("Type", item.Value.GetType().FullName);
					}
					else
					{
						xmlWriter.WriteAttributeString("Type", item.Value.GetType().AssemblyQualifiedName);
					}
				}
				else
				{
					xmlWriter.WriteAttributeString("Type", item.Value.GetType().FullName);
				}
			}
			else
			{
				xmlWriter.WriteAttributeString("Type", "System.Object");
			}
			if (value is DateTime)
			{
				xmlWriter.WriteString(((DateTime)value).ToUniversalTime().ToString("u", DateTimeFormatInfo.InvariantInfo));
			}
			else if (value is bool)
			{
				xmlWriter.WriteString(value.ToString().ToLowerInvariant());
			}
			else if (!(value is long) && !(value is int) && !(value is short) && !(value is byte) && !(value is bool) && !(value is double) && !(value is DateTime) && !(value is decimal) && !(value is float) && !(value is string) && !(value is Enum) && !(value is Guid))
			{
				if (value is ushort || value is uint || value is ulong)
				{
					xmlWriter.WriteString(value.ToString());
				}
				else
				{
					value = SqlVariantFormatter.ToSqlVariant(value);
					string text = Convert.ToBase64String((byte[])value);
					xmlWriter.WriteString(text);
				}
			}
			else
			{
				xmlWriter.WriteString(value.ToString());
			}
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
	}

	public virtual void WriteXmlLocalizedNames(XmlWriter xmlWriter)
	{
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		IList<LocalizedName> list = new List<LocalizedName>(LocalizedDisplayNames);
		if (list.Count <= 1)
		{
			return;
		}
		xmlWriter.WriteStartElement("LocalizedDisplayNames");
		foreach (LocalizedName item in list)
		{
			if (item.Lcid != 0)
			{
				xmlWriter.WriteStartElement("LocalizedDisplayName");
				xmlWriter.WriteAttributeString("LCID", item.Lcid.ToString(NumberFormatInfo.InvariantInfo));
				xmlWriter.WriteString(item.Value);
				xmlWriter.WriteEndElement();
			}
		}
		xmlWriter.WriteEndElement();
	}

	protected bool IsPrimitive(Type type)
	{
		return type.FullName.StartsWith("System.");
	}
}
