using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;
using Microsoft.Office.Server.ApplicationRegistry.SystemSpecific.WebService;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Administration;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class TypeDescriptor : AccessControlledMetadataObject
{
	internal const string SpGetTypeDescriptorById = "proc_ar_GetTypeDescriptorById";

	internal const string SpCreateTypeDescriptor = "proc_ar_CreateTypeDescriptor";

	internal const string SpUpdateTypeDescriptorById = "proc_ar_UpdateTypeDescriptorById";

	internal const string SpDeleteTypeDescriptorById = "proc_ar_DeleteTypeDescriptorById";

	internal const string SpSetDefaultValuesForTypeDescriptor = "proc_ar_SetDefaultValuesForTypeDescriptor";

	internal const string SpGetDefaultValuesForTypeDescriptor = "proc_ar_GetDefaultValuesForTypeDescriptor";

	internal const string SpDeleteDefaultValue = "proc_ar_DeleteDefaultValue";

	internal const string ColNameParameterId = "ParameterId";

	internal const string ColNameParentTypeDescriptorId = "ParentTypeDescriptorId";

	internal const string ColNameTypeName = "TypeName";

	internal const string ColNameContainsIdentifier = "ContainsIdentifier";

	internal const string ColNameIdentifierId = "IdentifierId";

	internal const string ColNameContainsFilterDescriptor = "ContainsFilterDescriptor";

	internal const string ColNameFilterDescriptorId = "FilterDescriptorId";

	internal const string ColNameIsCollection = "IsCollection";

	internal const string ColNameMethodInstanceId = "MethodInstanceId";

	internal const string ColNameMethodInstanceName = "MethodInstanceName";

	internal const string ColNameValue = "Value";

	internal const string ParamNameParameterId = "@ParameterId";

	internal const string ParamNameParentTypeDescriptorId = "@ParentTypeDescriptorId";

	internal const string ParamNameTypeName = "@TypeName";

	internal const string ParamNameContainsIdentifier = "@ContainsIdentifier";

	internal const string ParamNameIdentifierId = "@IdentifierId";

	internal const string ParamNameContainsFilterDescriptor = "@ContainsFilterDescriptor";

	internal const string ParamNameFilterDescriptorId = "@FilterDescriptorId";

	internal const string ParamNameIsCollection = "@IsCollection";

	internal const string ParamNameMethodInstanceId = "@MethodInstanceId";

	internal const string ParamNameTypeDescriptorId = "@TypeDescriptorId";

	internal const string ParamNameValue = "@Value";

	internal const int TypeDescriptorNestDepthExceeded = -300;

	internal const int MultipleRoots = -302;

	internal const int MismatchedFilterDescriptor = -303;

	internal const int MismatchedParentTypeDescriptor = -304;

	internal const int ParentChildBothIsCollection = -305;

	internal const int IsCollectionTDHasMoreThanOneChild = -306;

	internal const int InvalidDefaultValue = -600;

	internal const string PrivateSerializationTagPrefix = "__pvtSerial";

	private const int MaxDefaultValueCount = 15;

	private const int MaxTypeDescriptorsPerTypeDescriptor = 300;

	private const int MaxTypeDescriptorsPerFilterDescriptor = 10;

	private uint MaxTypeDescriptorNestingLevel = 10u;

	private static FileIOPermission filePermission = new FileIOPermission(PermissionState.Unrestricted);

	private uint parameterId;

	private uint parentTypeDescriptorId;

	private string typeName;

	private bool containsIdentifier;

	private uint identifierId;

	private bool containsFilterDescriptor;

	private uint filterDescriptorId;

	private bool isCollection;

	private ITypeReflector parameterTypeReflector;

	private TypeDescriptorCollection typeDescriptorCollection;

	internal ITypeReflector ParameterTypeReflector
	{
		get
		{
			if (parameterTypeReflector == null)
			{
				parameterTypeReflector = (ITypeReflector)Activator.CreateInstance(Parameter.TypeReflectorType, nonPublic: true);
			}
			return parameterTypeReflector;
		}
	}

	public Parameter Parameter => Parameter.GetById(parameterId);

	public TypeDescriptor ParentTypeDescriptor
	{
		get
		{
			if (parentTypeDescriptorId != 0)
			{
				return GetById(parentTypeDescriptorId);
			}
			return null;
		}
		set
		{
			if (value != null)
			{
				parentTypeDescriptorId = value.Id;
			}
			else
			{
				parentTypeDescriptorId = 0u;
			}
			Update();
		}
	}

	public string TypeName
	{
		get
		{
			return typeName;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8746), "value");
			}
			if (value.Length > 255)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8747), "value");
			}
			try
			{
				ParameterTypeReflector.ResolveDotNetType(value);
			}
			catch (TypeLoadException innerException)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8748), "value", innerException);
			}
			catch (FileNotFoundException innerException2)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8749), "value", innerException2);
			}
			catch (FileLoadException innerException3)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8750), "value", innerException3);
			}
			typeName = value;
		}
	}

	public bool ContainsIdentifier => containsIdentifier;

	public Identifier Identifier
	{
		get
		{
			if (identifierId != 0)
			{
				return Identifier.GetById(identifierId);
			}
			return null;
		}
		set
		{
			FormDigestWrapper.ValidateFormDigest();
			uint num = value?.Id ?? 0;
			if (num != identifierId)
			{
				identifierId = num;
				Update();
			}
		}
	}

	public bool ContainsFilterDescriptor => containsFilterDescriptor;

	internal bool IsIdentifierSet => identifierId != 0;

	public FilterDescriptor FilterDescriptor
	{
		get
		{
			if (filterDescriptorId != 0)
			{
				return FilterDescriptor.GetById(filterDescriptorId);
			}
			return null;
		}
		set
		{
			FormDigestWrapper.ValidateFormDigest();
			if (value != null && value.Method.Id != Parameter.Method.Id)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8751), new object[2] { value.Name, value.Id }), "value");
			}
			uint num = value?.Id ?? 0;
			if (num != filterDescriptorId)
			{
				filterDescriptorId = num;
				Update();
			}
		}
	}

	public bool IsCollection
	{
		get
		{
			return isCollection;
		}
		set
		{
			isCollection = value;
		}
	}

	public TypeDescriptorCollection ChildTypeDescriptors => typeDescriptorCollection;

	internal TypeDescriptor(uint id, string name, bool isCached, int version, uint parameterId, uint parentTypeDescriptorId, string typeName, bool containsIdentifier, uint identifierId, bool containsFilterDescriptor, uint filterDescriptorId, bool isCollection)
		: base(id, name, isCached, version)
	{
		this.parameterId = parameterId;
		if (this.parameterId == 0)
		{
			throw new ArgumentOutOfRangeException("parameterId");
		}
		this.parentTypeDescriptorId = parentTypeDescriptorId;
		this.identifierId = identifierId;
		this.filterDescriptorId = filterDescriptorId;
		IsCollection = isCollection;
		this.containsFilterDescriptor = containsFilterDescriptor;
		this.containsIdentifier = containsIdentifier;
		try
		{
			TypeName = typeName;
		}
		catch (ArgumentException)
		{
			throw new InvalidMetadataObjectException(id, name, "TypeName", typeof(TypeDescriptor));
		}
		typeDescriptorCollection = new TypeDescriptorCollection(this);
	}

	public uint GetLevel()
	{
		uint num = 0u;
		for (TypeDescriptor parentTypeDescriptor = ParentTypeDescriptor; parentTypeDescriptor != null; parentTypeDescriptor = parentTypeDescriptor.ParentTypeDescriptor)
		{
			num = checked(num + 1);
		}
		return num;
	}

	public object GetDefaultValue(uint methodInstanceId)
	{
		MethodInstance.GetById(methodInstanceId);
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetDefaultValuesForTypeDescriptor");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@TypeDescriptorId", base.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = "@ErrorCode";
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlParameter.Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				if (Convert.ToUInt32((int)sqlDataReader["MethodInstanceId"]) == methodInstanceId)
				{
					try
					{
						return SqlVariantFormatter.FromSqlVariant(sqlDataReader["Value"]);
					}
					catch (SerializationException)
					{
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8752), new object[2] { base.Name, base.Id }), base.Id, base.Name, "DefaultValue", GetType());
					}
				}
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		return num switch
		{
			-2 => throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8754), new object[2] { base.Name, base.Id }), GetType(), "Id=" + base.Id), 
			0 => null, 
			_ => throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), GetType()), 
		};
	}

	internal IDictionary<string, object> GetDefaultValues()
	{
		IDictionary<string, object> dictionary = new Dictionary<string, object>();
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetDefaultValuesForTypeDescriptor");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@TypeDescriptorId", base.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = "@ErrorCode";
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlParameter.Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				string key = (string)sqlDataReader["MethodInstanceName"];
				try
				{
					dictionary[key] = SqlVariantFormatter.FromSqlVariant(sqlDataReader["Value"]);
				}
				catch (SerializationException)
				{
					throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8752), new object[2] { base.Name, base.Id }), base.Id, base.Name, "DefaultValue", GetType());
				}
				if (dictionary[key] is string text && text.StartsWith("__pvtSerial", StringComparison.Ordinal))
				{
					string[] array = text.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
					LobSystem lobSystem = Parameter.Method.Entity.LobSystem;
					ITypeReflector typeReflector = (ITypeReflector)Activator.CreateInstance(Parameter.TypeReflectorType);
					Type enumType = typeReflector.ResolveDotNetType(array[2] + "," + lobSystem.Name);
					dictionary[key] = Enum.ToObject(enumType, Convert.ToInt64(array[1], CultureInfo.CurrentCulture));
				}
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		return num switch
		{
			-2 => throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8754), new object[2] { base.Name, base.Id }), GetType(), "Id=" + base.Id), 
			0 => dictionary, 
			_ => throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), GetType()), 
		};
	}

	public void SetDefaultValue(uint methodInstanceId, object defaultValue)
	{
		FormDigestWrapper.ValidateFormDigest();
		if (!GetAccessControlList().AccessCheck(BdcRights.Edit))
		{
			throw new AccessDeniedException(GetAccessControlList(), GetType(), base.Name);
		}
		if (defaultValue == null)
		{
			throw new ArgumentNullException("defaultValue");
		}
		if (defaultValue is string && ((string)defaultValue).Length > 8000)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8755), "defaultValue");
		}
		if (defaultValue is Enum)
		{
			Type type = defaultValue.GetType();
			LobSystem lobSystem = Parameter.Method.Entity.LobSystem;
			string value = null;
			filePermission.Assert();
			try
			{
				value = type.Assembly.Location;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			if (string.IsNullOrEmpty(value) && !type.Assembly.GlobalAssemblyCache && lobSystem.SystemUtilityTypeName.StartsWith(typeof(WebServiceSystemUtility).FullName, StringComparison.Ordinal))
			{
				defaultValue = "__pvtSerial," + Convert.ToInt64(defaultValue, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture) + "," + type.FullName;
			}
		}
		defaultValue = SqlVariantFormatter.ToSqlVariant(defaultValue);
		SqlCommand sqlCommand = new SqlCommand("proc_ar_SetDefaultValuesForTypeDescriptor");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@TypeDescriptorId", base.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@MethodInstanceId", methodInstanceId);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@Value", (defaultValue != null) ? defaultValue : DBNull.Value);
		sqlParameter.SqlDbType = SqlDbType.Variant;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = "@ErrorCode";
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlParameter.Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		switch (num)
		{
		case 0:
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925986412u, ULSCat.msoulscat_SPS_BusinessData, "Created default value '" + defaultValue.ToString() + "'");
			}
			break;
		case -600:
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8756), base.Name, base.Id, MethodInstance.GetById(methodInstanceId).Name, MethodInstance.GetById(methodInstanceId).Id));
		case -3:
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8589), new object[3] { 15, "DefaultValue", "TypeDescriptor" }), typeof(TypeDescriptor), 15);
		case -2:
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8753), base.Name, base.Id, MethodInstance.GetById(methodInstanceId).Name, methodInstanceId), GetType(), "Id=" + base.Id);
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), GetType());
		}
	}

	public void DeleteDefaultValue(uint methodInstanceId)
	{
		FormDigestWrapper.ValidateFormDigest();
		if (!GetAccessControlList().AccessCheck(BdcRights.Edit))
		{
			throw new AccessDeniedException(GetAccessControlList(), GetType(), base.Name);
		}
		SqlCommand sqlCommand = new SqlCommand("proc_ar_DeleteDefaultValue");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = new SqlParameter("@TypeDescriptorId", base.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@MethodInstanceId", methodInstanceId);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = "@ErrorCode";
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlParameter.Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		switch (num)
		{
		case 0:
			if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(930114677u, ULSCat.msoulscat_SPS_BusinessData, "Deleted default value for TypeDescriptor '" + base.Name + "' and MethodInstance '" + MethodInstance.GetById(methodInstanceId).Name + "'");
			}
			break;
		case -2:
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8753), base.Name, base.Id, MethodInstance.GetById(methodInstanceId).Name, methodInstanceId), GetType(), "Id=" + base.Id);
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), GetType());
		}
	}

	public static TypeDescriptor GetById(uint id)
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetTypeDescriptorById");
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
				object obj = sqlDataReader["ParentTypeDescriptorId"];
				object obj2 = sqlDataReader["IdentifierId"];
				object obj3 = sqlDataReader["FilterDescriptorId"];
				return new TypeDescriptor(id, (string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], Convert.ToUInt32((int)sqlDataReader["ParameterId"]), (obj != DBNull.Value) ? Convert.ToUInt32((int)obj) : 0u, (string)sqlDataReader["TypeName"], (bool)sqlDataReader["ContainsIdentifier"], (obj2 != DBNull.Value) ? Convert.ToUInt32((int)obj2) : 0u, (bool)sqlDataReader["ContainsFilterDescriptor"], (obj3 != DBNull.Value) ? Convert.ToUInt32((int)obj3) : 0u, (bool)sqlDataReader["IsCollection"]);
			}
			throw new MetadataObjectNotFoundException(typeof(TypeDescriptor), string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8584), new object[1] { id.ToString(CultureInfo.CurrentCulture) }));
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}

	internal static TypeDescriptor Create(string name, bool isCached, string typeName, Identifier identifier, FilterDescriptor filterDescriptor, bool isCollection, Parameter parameter, TypeDescriptor parent)
	{
		if (parameter == null)
		{
			throw new ArgumentNullException("parameter");
		}
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8586), new object[1] { "TypeDescriptor" }), "name");
		}
		if (name.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8587), new object[1] { "TypeDescriptor" }), "name");
		}
		if (string.IsNullOrEmpty(typeName))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8746), "typeName");
		}
		if (typeName.Length > 255)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8747), "typeName");
		}
		if (parent != null && parent.Parameter.Id != parameter.Id)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8757), parent.Name, parent.Id, name, StringResourceManager.GetString((LocStringId)8719)), "parent");
		}
		if (!parameter.GetAccessControlList().AccessCheck(BdcRights.Edit))
		{
			throw new AccessDeniedException(parameter.GetAccessControlList(), parameter.GetType(), parameter.Name);
		}
		ITypeReflector typeReflector = (ITypeReflector)Activator.CreateInstance(parameter.TypeReflectorType, nonPublic: true);
		try
		{
			typeReflector.ResolveDotNetType(typeName);
		}
		catch (TypeLoadException innerException)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8748), "typeName", innerException);
		}
		catch (FileNotFoundException innerException2)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8749), "typeName", innerException2);
		}
		catch (FileLoadException innerException3)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8750), "typeName", innerException3);
		}
		SqlCommand sqlCommand = new SqlCommand("proc_ar_CreateTypeDescriptor");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		MetadataObject.CreateInternal(sqlCommand, name, isCached);
		SqlParameter sqlParameter = new SqlParameter("@TypeName", typeName);
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@IsCollection", isCollection);
		sqlParameter.SqlDbType = SqlDbType.Bit;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@ParameterId", parameter.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = "@IdentifierId";
		if (identifier != null)
		{
			sqlParameter.Value = identifier.Id;
		}
		else
		{
			sqlParameter.Value = DBNull.Value;
		}
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = "@FilterDescriptorId";
		if (filterDescriptor != null)
		{
			sqlParameter.Value = filterDescriptor.Id;
		}
		else
		{
			sqlParameter.Value = DBNull.Value;
		}
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = "@ParentTypeDescriptorId";
		if (parent != null)
		{
			sqlParameter.Value = parent.Id;
		}
		else
		{
			sqlParameter.Value = DBNull.Value;
		}
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		uint num2 = 0u;
		switch (num)
		{
		case 0:
		{
			num2 = Convert.ToUInt32((int)sqlCommand.Parameters["@CreatedId"].Value);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.TypeDescriptor), objectCache: false);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.TypeDescriptor), objectCache: true);
			TypeDescriptor byId = GetById(num2);
			byId.parameterTypeReflector = typeReflector;
			return byId;
		}
		case -1:
			throw new DuplicateMetadataObjectException(name, "name", typeof(TypeDescriptor));
		case -302:
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8758), name, StringResourceManager.GetString((LocStringId)8719), parameter.Name, parameter.Id), "parent");
		case -303:
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8751), new object[2] { filterDescriptor.Name, filterDescriptor.Id }), "filterDescriptor");
		case -305:
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8809), name, StringResourceManager.GetString((LocStringId)8719), parameter.Name, parameter.Id), "isCollection");
		case -306:
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8810), name, StringResourceManager.GetString((LocStringId)8719), parameter.Name, parameter.Id), "isCollection");
		case -3:
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8589), new object[3] { 10, "TypeDescriptor", "FilterDescriptor" }), typeof(TypeDescriptor), 10);
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), typeof(TypeDescriptor));
		}
	}

	public override void Read()
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetTypeDescriptorById");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		ReadInternal(sqlCommand);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		SqlDataReader sqlDataReader = null;
		try
		{
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			if (sqlDataReader.Read())
			{
				object obj = sqlDataReader["ParentTypeDescriptorId"];
				object obj2 = sqlDataReader["IdentifierId"];
				object obj3 = sqlDataReader["FilterDescriptorId"];
				version = (int)sqlDataReader["Version"];
				base.Name = (string)sqlDataReader["Name"];
				base.IsCached = (bool)sqlDataReader["IsCached"];
				IsCollection = (bool)sqlDataReader["IsCollection"];
				TypeName = (string)sqlDataReader["TypeName"];
				filterDescriptorId = ((obj3 != DBNull.Value) ? Convert.ToUInt32((int)obj3) : 0u);
				identifierId = ((obj2 != DBNull.Value) ? Convert.ToUInt32((int)obj2) : 0u);
				parentTypeDescriptorId = ((obj != DBNull.Value) ? Convert.ToUInt32((int)obj) : 0u);
				containsFilterDescriptor = (bool)sqlDataReader["ContainsFilterDescriptor"];
				containsIdentifier = (bool)sqlDataReader["ContainsIdentifier"];
				if (parameterId != Convert.ToUInt32((int)sqlDataReader["ParameterId"]))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8592), new object[2] { "Parameter", "TypeDescriptor" }));
				}
				return;
			}
			throw new MetadataObjectNotFoundException(typeof(TypeDescriptor), string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8584), new object[1] { base.Id.ToString(CultureInfo.CurrentCulture) }));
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
		SqlCommand sqlCommand = new SqlCommand("proc_ar_UpdateTypeDescriptorById");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		UpdateInternal(sqlCommand);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		switch (num)
		{
		case 0:
			version = (int)sqlCommand.Parameters["@Version"].Value;
			containsFilterDescriptor = (bool)sqlCommand.Parameters["@ContainsFilterDescriptor"].Value;
			containsIdentifier = (bool)sqlCommand.Parameters["@ContainsIdentifier"].Value;
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.TypeDescriptor), objectCache: true);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.TypeDescriptor), objectCache: false);
			break;
		case -1:
			throw new DuplicateMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8791), new object[1] { base.Name }));
		case -2:
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8590), new object[3] { "TypeDescriptor", base.Name, base.Id }), GetType(), "Id=" + base.Id);
		case -4:
			throw new InvalidMetadataObjectException(base.Id, base.Name, StringResourceManager.GetString((LocStringId)8719), GetType());
		case -6:
			throw new ConcurrentModificationException(base.Id, GetType());
		case -302:
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8758), base.Name, base.Id, Parameter.Name, Parameter.Id), base.Id, base.Name, "IsCollection", GetType());
		case -305:
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8809), base.Name, base.Id, Parameter.Name, Parameter.Id), base.Id, base.Name, "IsCollection", GetType());
		case -306:
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8810), base.Name, base.Id, Parameter.Name, Parameter.Id), base.Id, base.Name, "IsCollection", GetType());
		case -303:
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8751), new object[2]
			{
				FilterDescriptor.GetById(filterDescriptorId).Name,
				FilterDescriptor.GetById(filterDescriptorId).Id
			}), base.Id, base.Name, "FilterDescriptor", GetType());
		case -304:
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8757), ParentTypeDescriptor.Name, ParentTypeDescriptor.Id, base.Name, base.Id), base.Id, base.Name, "Parent", GetType());
		case -300:
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8759), base.Name, base.Id, Parameter.Name, Parameter.Id), base.Id, base.Name, "Parent", GetType());
		case -3:
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8589), new object[3] { 10, "TypeDescriptor", "FilterDescriptor" }), typeof(TypeDescriptor), 10);
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), GetType());
		}
	}

	protected override void UpdateInternal(SqlCommand sqlCmd)
	{
		base.UpdateInternal(sqlCmd);
		SqlParameter sqlParameter = new SqlParameter("@TypeName", TypeName);
		sqlParameter.SqlDbType = SqlDbType.NVarChar;
		sqlCmd.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@IsCollection", isCollection);
		sqlParameter.SqlDbType = SqlDbType.Bit;
		sqlCmd.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = "@ContainsFilterDescriptor";
		sqlParameter.SqlDbType = SqlDbType.Bit;
		sqlParameter.Direction = ParameterDirection.Output;
		sqlCmd.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = "@ContainsIdentifier";
		sqlParameter.SqlDbType = SqlDbType.Bit;
		sqlParameter.Direction = ParameterDirection.Output;
		sqlCmd.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = "@IdentifierId";
		if (identifierId != 0)
		{
			sqlParameter.Value = identifierId;
		}
		else
		{
			sqlParameter.Value = DBNull.Value;
		}
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCmd.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = "@FilterDescriptorId";
		if (filterDescriptorId != 0)
		{
			sqlParameter.Value = filterDescriptorId;
		}
		else
		{
			sqlParameter.Value = DBNull.Value;
		}
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCmd.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter();
		sqlParameter.ParameterName = "@ParentTypeDescriptorId";
		if (parentTypeDescriptorId != 0)
		{
			sqlParameter.Value = parentTypeDescriptorId;
		}
		else
		{
			sqlParameter.Value = DBNull.Value;
		}
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCmd.Parameters.Add(sqlParameter);
	}

	public override void Delete()
	{
		FormDigestWrapper.ValidateFormDigest();
		base.Delete();
		SqlCommand sqlCommand = new SqlCommand("proc_ar_DeleteTypeDescriptorById");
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
				"TypeDescriptor",
				base.Name,
				base.Id.ToString(CultureInfo.CurrentCulture)
			}), GetType(), "Id=" + base.Id.ToString(CultureInfo.CurrentCulture));
		case -5:
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8593), new object[3] { "TypeDescriptor", base.Name, base.Id }));
		case -6:
			throw new ConcurrentModificationException(base.Id, GetType());
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), GetType());
		case 0:
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.TypeDescriptor), objectCache: true);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.TypeDescriptor), objectCache: false);
			break;
		}
	}

	public static TypeDescriptor MergeXml(XmlReader xmlReader, ParseContext context, Parameter parameter, TypeDescriptor parent, PackageContents packageContents)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (parameter == null)
		{
			throw new ArgumentNullException("parameter");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8717), "packageContents");
		}
		if (xmlReader.Name != null && !xmlReader.Name.Equals("TypeDescriptor") && (xmlReader.NamespaceURI == null || !xmlReader.NamespaceURI.Equals("http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog")))
		{
			throw new PackageFormatException(StringResourceManager.GetString((LocStringId)8760));
		}
		string text = MetadataObject.ReadXmlName(xmlReader, context);
		TypeDescriptor typeDescriptor = null;
		if (parent == null)
		{
			typeDescriptor = parameter.RootTypeDescriptor;
		}
		else
		{
			foreach (TypeDescriptor childTypeDescriptor in parent.ChildTypeDescriptors)
			{
				if (childTypeDescriptor.Name.Equals(text))
				{
					typeDescriptor = childTypeDescriptor;
					break;
				}
			}
		}
		if (typeDescriptor == null)
		{
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8726), new object[2]
			{
				typeof(TypeDescriptor).Name,
				text
			}));
		}
		xmlReader.Read();
		ReadChildren(xmlReader, parameter, typeDescriptor, context, packageContents);
		return typeDescriptor;
	}

	public static TypeDescriptor ReadXml(XmlReader xmlReader, ParseContext context, Parameter parameter, TypeDescriptor parent, PackageContents packageContents)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (parameter == null)
		{
			throw new ArgumentNullException("parameter");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8737), "packageContents");
		}
		if (xmlReader.Name != null && !xmlReader.Name.Equals("TypeDescriptor") && (xmlReader.NamespaceURI == null || !xmlReader.NamespaceURI.Equals("http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog")))
		{
			throw new PackageFormatException(StringResourceManager.GetString((LocStringId)8760));
		}
		TypeDescriptor typeDescriptor = null;
		string text = MetadataObject.ReadXmlName(xmlReader, context);
		string text2 = MetadataObject.ReadXmlDisplayName(xmlReader, context);
		bool flag = MetadataObject.ReadXmlIsCached(xmlReader, context);
		string attribute = xmlReader.GetAttribute("TypeName");
		if (attribute == null)
		{
			MetadataObject.ResolveMissingAttribute("TypeName", xmlReader, context);
		}
		string text3 = xmlReader.GetAttribute("IsCollection");
		if (text3 == null)
		{
			MetadataObject.ResolveMissingAttribute("IsCollection", xmlReader, context);
			text3 = "false";
		}
		string attribute2 = xmlReader.GetAttribute("IdentifierEntityName");
		string attribute3 = xmlReader.GetAttribute("IdentifierName");
		Identifier identifier = null;
		if (attribute3 != null)
		{
			Entity entity = null;
			if (attribute2 != null)
			{
				IList<Entity> list = new List<Entity>(parameter.Method.Entity.LobSystem.GetEntitiesLikeName(EscapeEntityName(attribute2)));
				if (list.Count != 1)
				{
					throw new MetadataObjectNotFoundException(typeof(Entity), string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8585), new object[1] { attribute2 }));
				}
				entity = list[0];
			}
			else
			{
				entity = parameter.Method.Entity;
			}
			if (entity == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8761), text, parameter.Name, parameter.Method.Name, parameter.Method.Entity.Name));
			}
			foreach (Identifier identifier2 in entity.Identifiers)
			{
				if (identifier2.Name.Equals(attribute3))
				{
					identifier = identifier2;
					break;
				}
			}
			if (identifier == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8761), text, parameter.Name, parameter.Method.Name, parameter.Method.Entity.Name));
			}
		}
		string attribute4 = xmlReader.GetAttribute("AssociatedFilter");
		FilterDescriptor filterDescriptor = null;
		if (attribute4 != null)
		{
			foreach (FilterDescriptor filterDescriptor2 in parameter.Method.FilterDescriptors)
			{
				if (filterDescriptor2.Name.Equals(attribute4))
				{
					filterDescriptor = filterDescriptor2;
					break;
				}
			}
			if (filterDescriptor == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8763), text, parameter.Name, parameter.Method.Name, parameter.Method.Entity.Name));
			}
		}
		typeDescriptor = ((parent != null) ? parent.ChildTypeDescriptors.Create(text, flag, attribute, identifier, filterDescriptor, XmlConvert.ToBoolean(text3)) : parameter.CreateRootTypeDescriptor(text, flag, attribute, identifier, filterDescriptor, XmlConvert.ToBoolean(text3)));
		typeDescriptor.DefaultDisplayName = ((text2 != null) ? text2 : text);
		xmlReader.Read();
		ReadChildren(xmlReader, parameter, typeDescriptor, context, packageContents);
		return typeDescriptor;
	}

	private static void ReadChildren(XmlReader xmlReader, Parameter parameter, TypeDescriptor typeDescriptor, ParseContext context, PackageContents packageContents)
	{
		if ((xmlReader.Name != null && xmlReader.Name.Equals("Parameter")) || (xmlReader.Name != null && xmlReader.Name.Equals("TypeDescriptors") && xmlReader.NodeType == XmlNodeType.EndElement))
		{
			return;
		}
		if (xmlReader.NodeType == XmlNodeType.Element)
		{
			typeDescriptor.ReadXmlLocalizedNames(xmlReader, context, (packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames);
			typeDescriptor.ReadXmlProperties(xmlReader, context, (packageContents & PackageContents.Properties) == PackageContents.Properties);
			typeDescriptor.ReadXmlDefaultValues(xmlReader, context);
		}
		if ("TypeDescriptor".Equals(xmlReader.Name) && xmlReader.NodeType == XmlNodeType.EndElement)
		{
			xmlReader.Read();
		}
		else
		{
			if (!xmlReader.Name.Equals("TypeDescriptors") || xmlReader.NodeType != XmlNodeType.Element)
			{
				return;
			}
			xmlReader.Read();
			do
			{
				if ((packageContents & PackageContents.Model) == PackageContents.Model)
				{
					ReadXml(xmlReader, context, parameter, typeDescriptor, packageContents);
				}
				else
				{
					MergeXml(xmlReader, context, parameter, typeDescriptor, packageContents);
				}
			}
			while (xmlReader.Name.Equals("TypeDescriptor") && xmlReader.NodeType == XmlNodeType.Element);
			if ("TypeDescriptors".Equals(xmlReader.Name) && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
				if ("TypeDescriptor".Equals(xmlReader.Name) && xmlReader.NodeType == XmlNodeType.EndElement)
				{
					xmlReader.Read();
				}
			}
			else
			{
				while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
				{
					xmlReader.Read();
					xmlReader.MoveToContent();
				}
			}
		}
	}

	internal virtual void ReadXmlDefaultValues(XmlReader xmlReader, ParseContext parseContext)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (xmlReader.Name == null || !xmlReader.Name.Equals("DefaultValues") || xmlReader.NamespaceURI == null || !xmlReader.NamespaceURI.Equals("http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog"))
		{
			return;
		}
		if (xmlReader.ReadToDescendant("DefaultValue"))
		{
			do
			{
				string attribute = xmlReader.GetAttribute("MethodInstanceName");
				if (attribute == null)
				{
					MetadataObject.ResolveMissingAttribute("MethodInstanceName", xmlReader, parseContext);
				}
				string attribute2 = xmlReader.GetAttribute("Type");
				if (attribute2 == null)
				{
					MetadataObject.ResolveMissingAttribute("Type", xmlReader, parseContext);
				}
				Type type = null;
				try
				{
					type = Type.GetType(attribute2, throwOnError: false);
					if (type == null && Parameter.Method.Entity.LobSystem.SystemUtilityTypeName.StartsWith(typeof(WebServiceSystemUtility).FullName, StringComparison.Ordinal))
					{
						ITypeReflector typeReflector = (ITypeReflector)Activator.CreateInstance(Parameter.TypeReflectorType);
						type = typeReflector.ResolveDotNetType(attribute2);
					}
					else
					{
						type = Type.GetType(attribute2, throwOnError: true);
					}
				}
				catch (TypeLoadException)
				{
					throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8807), new object[2] { attribute2, base.Name }));
				}
				if (xmlReader.IsEmptyElement && typeof(ValueType).IsAssignableFrom(type))
				{
					throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8806), new object[2] { attribute2, base.Name }));
				}
				object obj = null;
				if (type.Equals(typeof(DateTime)))
				{
					try
					{
						obj = XmlConvert.ToDateTime(xmlReader.ReadElementContentAsString(), "u");
					}
					catch (FormatException inner)
					{
						throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8806), new object[2] { attribute2, base.Name }), inner, parseContext);
					}
				}
				else if (type.Equals(typeof(bool)))
				{
					try
					{
						obj = XmlConvert.ToBoolean(xmlReader.ReadElementContentAsString());
					}
					catch (FormatException inner2)
					{
						throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8806), new object[2] { attribute2, base.Name }), inner2, parseContext);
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
						throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8806), new object[2] { attribute2, base.Name }), inner3, parseContext);
					}
				}
				else if (typeof(Enum).IsAssignableFrom(type))
				{
					string value = xmlReader.ReadElementString();
					if (!Enum.IsDefined(type, value))
					{
						throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8806), new object[2] { attribute2, base.Name }));
					}
					obj = Enum.Parse(type, value);
				}
				else if (!type.Equals(typeof(long)) && !type.Equals(typeof(int)) && !type.Equals(typeof(short)) && !type.Equals(typeof(byte)) && !type.Equals(typeof(bool)) && !type.Equals(typeof(double)) && !type.Equals(typeof(DateTime)) && !type.Equals(typeof(decimal)) && !type.Equals(typeof(float)) && !type.Equals(typeof(string)) && !type.Equals(typeof(Guid)))
				{
					if (!type.Equals(typeof(ushort)) && !type.Equals(typeof(uint)) && !type.Equals(typeof(ulong)))
					{
						ULS.SendTraceTag(40977436u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "The deserialization of complex types is not supported anymore. Please update your business data catalog models if you rely on that functionality.");
						throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8752), new object[2] { base.Name, base.Id }), base.Id, base.Name, "DefaultValue", GetType());
					}
					try
					{
						obj = xmlReader.ReadElementContentAs(type, null);
					}
					catch (XmlException inner4)
					{
						throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8806), new object[2] { attribute2, base.Name }), inner4, parseContext);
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
						throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8806), new object[2] { attribute2, base.Name }), inner5, parseContext);
					}
				}
				parseContext.AddDefaultValue(attribute, this, obj);
				if (Parameter.Direction == DirectionType.Return || Parameter.Direction == DirectionType.Out)
				{
					parseContext.AddError(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8808), new object[3] { base.Name, obj, attribute }));
				}
			}
			while (xmlReader.Name.Equals("DefaultValue"));
		}
		xmlReader.Read();
	}

	internal override void ReadXmlProperties(XmlReader xmlReader, ParseContext context, bool commit)
	{
		base.ReadXmlProperties(xmlReader, context, commit);
		if (Identifier == null)
		{
			return;
		}
		TypeDescriptor typeDescriptor = this;
		while (typeDescriptor != null && !typeDescriptor.IsCollection)
		{
			PropertyCollection properties = typeDescriptor.Properties;
			foreach (Property item in properties)
			{
				if (item.Name.Equals("FormatString", StringComparison.Ordinal) || item.Name.Equals("RendererDefinition", StringComparison.Ordinal))
				{
					context.AddError(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8764), base.Name, Parameter.Name, Parameter.Method.Name, Parameter.Method.Entity.Name));
				}
			}
			typeDescriptor = typeDescriptor.ParentTypeDescriptor;
		}
	}

	public override void WriteXml(XmlWriter xmlWriter, PackageContents packageContents)
	{
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		xmlWriter.WriteStartElement("TypeDescriptor");
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			xmlWriter.WriteAttributeString("TypeName", TypeName);
			if (IsCollection)
			{
				xmlWriter.WriteAttributeString("IsCollection", IsCollection.ToString().ToLowerInvariant());
			}
			if (identifierId != 0)
			{
				Identifier identifier = Identifier;
				if (Identifier.Entity.Id != Parameter.Method.Entity.Id)
				{
					xmlWriter.WriteAttributeString("IdentifierEntityName", identifier.Entity.Name);
				}
				xmlWriter.WriteAttributeString("IdentifierName", identifier.Name);
			}
			if (filterDescriptorId != 0)
			{
				FilterDescriptor filterDescriptor = FilterDescriptor;
				xmlWriter.WriteAttributeString("AssociatedFilter", filterDescriptor.Name);
			}
		}
		base.WriteXml(xmlWriter, packageContents);
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			WriteXmlDefaultValues(xmlWriter);
		}
		IList<TypeDescriptor> list = new List<TypeDescriptor>(ChildTypeDescriptors);
		if (list.Count > 0)
		{
			xmlWriter.WriteStartElement("TypeDescriptors");
			foreach (TypeDescriptor item in list)
			{
				item.WriteXml(xmlWriter, packageContents);
			}
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
	}

	public virtual void WriteXmlDefaultValues(XmlWriter xmlWriter)
	{
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		IDictionary<string, object> defaultValues = GetDefaultValues();
		if (defaultValues.Count <= 0)
		{
			return;
		}
		xmlWriter.WriteStartElement("DefaultValues");
		foreach (KeyValuePair<string, object> item in defaultValues)
		{
			xmlWriter.WriteStartElement("DefaultValue");
			xmlWriter.WriteAttributeString("MethodInstanceName", item.Key);
			object value = item.Value;
			if (value is long || value is int || value is short || value is byte || value is bool || value is double || value is DateTime || value is decimal || value is float || value is string || value is ushort || value is uint || value is ulong || value is Guid || value is Enum)
			{
				if (value is Enum)
				{
					if (value.GetType().Assembly.FullName.Equals(Assembly.GetExecutingAssembly().FullName))
					{
						xmlWriter.WriteAttributeString("Type", item.Value.GetType().FullName);
					}
					else if (string.IsNullOrEmpty(value.GetType().Assembly.Location))
					{
						xmlWriter.WriteAttributeString("Type", string.Format(CultureInfo.InvariantCulture, "{0}, {1}", new object[2]
						{
							item.Value.GetType().FullName,
							Parameter.Method.Entity.LobSystem.Name
						}));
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
			else if (!(value is long) && !(value is int) && !(value is short) && !(value is byte) && !(value is bool) && !(value is double) && !(value is DateTime) && !(value is decimal) && !(value is float) && !(value is string) && !(value is Enum) && !(value is Guid) && value.GetType().IsSerializable)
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

	protected override IndividuallySecurableMetadataObject GetNearestIndividuallySecurableMetadataObjectAncestor()
	{
		return Parameter.Method;
	}

	internal IList<TypeDescriptor> GetTypeDescriptorsWithIdentifiers()
	{
		IList<TypeDescriptor> list = new List<TypeDescriptor>();
		if (ContainsIdentifier)
		{
			GetTypeDescriptorsWithIdentifiers(this, list, 0u);
		}
		return list;
	}

	protected void GetTypeDescriptorsWithIdentifiers(TypeDescriptor root, IList<TypeDescriptor> collector, uint recursionLevel)
	{
		if (recursionLevel > MaxTypeDescriptorNestingLevel)
		{
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8816), new object[2] { root.Id, MaxTypeDescriptorNestingLevel }));
		}
		if (!root.ContainsIdentifier)
		{
			return;
		}
		if (root.IsIdentifierSet)
		{
			collector.Add(root);
		}
		foreach (TypeDescriptor childTypeDescriptor in root.ChildTypeDescriptors)
		{
			if (childTypeDescriptor.ContainsIdentifier)
			{
				GetTypeDescriptorsWithIdentifiers(childTypeDescriptor, collector, checked(recursionLevel + 1));
			}
		}
	}

	private static string EscapeEntityName(string str)
	{
		if (str == null)
		{
			throw new ArgumentNullException("str");
		}
		checked
		{
			StringBuilder stringBuilder = new StringBuilder(str.Length + unchecked(str.Length / 32));
			foreach (char c in str)
			{
				if (c == '[' || c == '%')
				{
					stringBuilder.AppendFormat("[{0}]", c);
				}
				stringBuilder.Append(c);
			}
			return stringBuilder.ToString();
		}
	}
}
