using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;

namespace Microsoft.Office.Access.Services.Design;

[DataContract]
[KnownType(typeof(DataMacro))]
[KnownType(typeof(EmbeddedExpression))]
[KnownType(typeof(Form))]
[KnownType(typeof(LinkedTable))]
[KnownType(typeof(NavBarSettingsObject))]
[KnownType(typeof(Query))]
[KnownType(typeof(Table))]
[KnownType(typeof(UIMacro))]
[XmlInclude(typeof(DataMacro))]
[XmlInclude(typeof(EmbeddedExpression))]
[XmlInclude(typeof(Form))]
[XmlInclude(typeof(LinkedTable))]
[XmlInclude(typeof(NavBarSettingsObject))]
[XmlInclude(typeof(Query))]
[XmlInclude(typeof(Table))]
[XmlInclude(typeof(UIMacro))]
public class AccessObject
{
	protected internal enum InternalType
	{
		SqlObject = 100,
		LinkedTable,
		Form,
		UIMacro,
		Report,
		Image,
		NavigationPane,
		AccessProperties,
		ApplicationVersion,
		ApplicationLogic,
		ApplicationStyle,
		EmbeddedExpression,
		AppForOffice,
		NavBarSettings
	}

	protected internal enum DependencyType
	{
		DataFlow = 1,
		Lookup,
		RelatedItemForm,
		Form,
		Subform
	}

	protected internal enum NameFixupType
	{
		TableRecordSourceRename,
		ParentTableRecordSourceRename,
		QueryRecordSourceRename,
		ParentQueryRecordSourceRename,
		FormRename,
		ParentTableColumnRename
	}

	private ICollection<AccessObject> m_childObjects;

	private AccessObjectType? m_accessObjectType;

	private string m_version;

	private XmlNode m_definitionNode;

	[DataMember]
	[XmlAttribute]
	public int ID { get; set; }

	[DataMember]
	[XmlAttribute]
	public string Name { get; set; }

	[DataMember]
	[XmlAttribute]
	public AccessObjectType ObjectType
	{
		get
		{
			if (!m_accessObjectType.HasValue)
			{
				m_accessObjectType = GetAccessObjectType((int)ObjectTypeNumber, ObjectTypeDescription);
			}
			return m_accessObjectType.Value;
		}
		set
		{
			m_accessObjectType = value;
		}
	}

	[DataMember]
	[XmlAttribute]
	public string Description { get; set; }

	[DataMember]
	[XmlAttribute]
	public string Version
	{
		get
		{
			if (LastModified != DateTime.MinValue)
			{
				m_version = LastModified.ToString("o", CultureInfo.InvariantCulture);
			}
			return m_version;
		}
		set
		{
			m_version = value;
		}
	}

	[DataMember(IsRequired = false)]
	[XmlElement(IsNullable = true)]
	public int? ParentId { get; set; }

	[XmlElement(ElementName = "Definition", IsNullable = true)]
	public XmlNode DefinitionNode
	{
		get
		{
			if (m_definitionNode == null)
			{
				if (string.IsNullOrEmpty(Definition))
				{
					return null;
				}
				XmlDocument xmlDocument = new XmlDocument();
				using (StringReader input = new StringReader(Definition))
				{
					using XmlReader reader = XmlReader.Create(input);
					xmlDocument.Load(reader);
				}
				m_definitionNode = xmlDocument.DocumentElement;
			}
			return m_definitionNode;
		}
		set
		{
			m_definitionNode = value;
		}
	}

	[DataMember(IsRequired = false)]
	private string DefinitionNodeString
	{
		get
		{
			return XmlUtilities.GetStringFromXmlNode(DefinitionNode);
		}
		set
		{
			DefinitionNode = XmlUtilities.GetXmlNodeFromString(value);
		}
	}

	internal virtual string Definition
	{
		get
		{
			return ProcessedDefinition;
		}
		set
		{
			ProcessedDefinition = value;
		}
	}

	internal virtual byte[] Contents
	{
		get
		{
			return ProcessedContents;
		}
		set
		{
			ProcessedContents = value;
		}
	}

	internal DateTime LastModified { get; set; }

	internal DateTime LastModifiedInSQL { get; set; }

	internal string CreatedBy { get; set; }

	internal string ModifiedBy { get; set; }

	internal bool IsEmbedded => ParentId.HasValue;

	protected internal InternalType ObjectTypeNumber { get; private set; }

	internal SqlSourceType ObjectTypeDescription { get; set; }

	internal string Ordering { get; set; }

	internal SqlTransaction NameFixupTransaction { get; set; }

	internal ICollection<AccessObject> ChildObjects
	{
		get
		{
			if (m_childObjects == null)
			{
				m_childObjects = new List<AccessObject>();
			}
			return m_childObjects;
		}
		set
		{
			m_childObjects = value;
		}
	}

	protected virtual IEnumerable<ObjectSourceInfo> SupportingObjects
	{
		get
		{
			yield break;
		}
	}

	protected string ProcessedDefinition { get; set; }

	protected byte[] ProcessedContents { get; set; }

	public AccessObject()
	{
	}

	protected internal AccessObject(InternalType type)
	{
		ObjectTypeNumber = type;
	}

	public static string MakeValidCsdlName(string nameIn)
	{
		string pattern = "^[^\\p{L}\\p{Nl}]";
		string pattern2 = "[^\\p{L}\\p{Nl}\\p{Nd}\\p{Mn}\\p{Mc}\\p{Pc}\\p{Cf}]";
		return Regex.Replace(Regex.Replace(nameIn, pattern, "A"), pattern2, "_").Substring(0, Math.Min(nameIn.Length, 480));
	}

	internal virtual void Create()
	{
		throw new NotSupportedException();
	}

	internal virtual void Update(string newDescription, XmlNode newDefinition)
	{
		throw new NotSupportedException();
	}

	internal virtual void Rename(string newName)
	{
		throw new NotSupportedException();
	}

	internal virtual void Delete()
	{
		throw new NotSupportedException();
	}

	internal virtual void UpdateDependentObjects(ApplicationCommandScope commandScope, SqlTransaction transaction, string oldName, string newName, int ID)
	{
		throw new NotSupportedException();
	}

	internal virtual void NameFixup(ApplicationCommandScope scope, SqlTransaction transaction, NameFixupType type, string oldName, string newName)
	{
		throw new NotSupportedException();
	}

	internal virtual void NameFixup(ApplicationCommandScope scope, SqlTransaction transaction, NameFixupType type, string parentObjectName, IList<KeyValuePair<string, string>> renamedColumnSequence, Dictionary<int, string> dependentQueries)
	{
		throw new NotSupportedException();
	}

	internal virtual void NameFixup(ApplicationCommandScope scope, SqlTransaction transaction, NameFixupType type, string parentObjectName, IList<KeyValuePair<string, string>> renamedColumnSequence)
	{
		Dictionary<int, string> dependentQueries = new Dictionary<int, string>();
		NameFixup(scope, transaction, type, parentObjectName, renamedColumnSequence, dependentQueries);
	}

	internal void InitializePropertiesFromSqlDataRow(DataRow row)
	{
		ID = Convert.ToInt32(row["ID"], CultureInfo.InvariantCulture);
		Name = Convert.ToString(row["ObjectName"], CultureInfo.InvariantCulture);
		Ordering = Convert.ToString(row["OrderBy"], CultureInfo.InvariantCulture);
		LastModified = Convert.ToDateTime(row["LastModified"], CultureInfo.InvariantCulture);
		ObjectTypeDescription = SqlUtil.GetSqlSourceType(row["TypeDescription"].ToString().Trim());
		if (!Convert.IsDBNull(row["Definition"]))
		{
			Definition = row["Definition"].ToString();
		}
		if (!Convert.IsDBNull(row["Contents"]))
		{
			Contents = row["Contents"] as byte[];
		}
		if (!Convert.IsDBNull(row["Description"]))
		{
			Description = row["Description"].ToString();
		}
		if (!Convert.IsDBNull(row["ParentId"]))
		{
			ParentId = Convert.ToInt32(row["ParentId"], CultureInfo.InvariantCulture);
		}
		if (!Convert.IsDBNull(row["LastModifiedInSQL"]))
		{
			LastModifiedInSQL = Convert.ToDateTime(row["LastModifiedInSQL"], CultureInfo.InvariantCulture);
		}
		if (!Convert.IsDBNull(row["CreatedBy"]))
		{
			CreatedBy = row["CreatedBy"].ToString();
		}
		if (!Convert.IsDBNull(row["ModifiedBy"]))
		{
			ModifiedBy = row["ModifiedBy"].ToString();
		}
	}

	internal virtual void DatabaseFixUp(Application app)
	{
	}

	internal void InitializeInsertCommand(SecureSqlCommand command)
	{
		command.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "ObjectsInsert");
		command.CommandType = CommandType.StoredProcedure;
		InitializeObjectInsertParameters(command);
	}

	internal void InitializeUpdateCommand(SecureSqlCommand command)
	{
		command.Parameters.Clear();
		command.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "ObjectsUpdate");
		command.CommandType = CommandType.StoredProcedure;
		InitializeObjectUpdateParameters(command);
	}

	internal void InitializeDeleteCommand(SecureSqlCommand command)
	{
		command.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "ObjectsDelete");
		command.CommandType = CommandType.StoredProcedure;
		command.Parameters.Clear();
		command.Parameters.Add("@id", SqlDbType.Int).Value = ID;
		command.Parameters.Add("@lastModified", SqlDbType.DateTime2, 6).Value = LastModified;
	}

	internal static void InitializeUpdateObjectDependenciesSupportingObjectNameCommand(SecureSqlCommand command, string oldName, string newName, IEnumerable<DependencyType> dependencyTypes)
	{
		command.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "ObjectDependenciesUpdateSupportingObjectName");
		command.CommandType = CommandType.StoredProcedure;
		command.Parameters.Clear();
		command.Parameters.Add("@oldSupportingObjectName", SqlDbType.NVarChar, 128).Value = oldName;
		command.Parameters.Add("@newSupportingObjectName", SqlDbType.NVarChar, 128).Value = newName;
		AddDependencyTypeListParameter(command, "dependencyTypes", dependencyTypes);
	}

	internal DateTime GetUpdatedVersion(SecureSqlConnection connection, SqlTransaction transaction)
	{
		using SecureSqlCommand secureSqlCommand = connection.CreateCommand();
		secureSqlCommand.Transaction = transaction;
		secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "ObjectsVersionSelect");
		secureSqlCommand.CommandType = CommandType.StoredProcedure;
		secureSqlCommand.Parameters.Add("@objectName", SqlDbType.NVarChar, 128);
		secureSqlCommand.Parameters["@objectName"].Direction = ParameterDirection.Input;
		secureSqlCommand.Parameters["@objectName"].Value = Name;
		secureSqlCommand.Parameters.Add("@lastModified", SqlDbType.DateTime2);
		secureSqlCommand.Parameters["@lastModified"].Direction = ParameterDirection.ReturnValue;
		secureSqlCommand.ExecuteNonQueryLogged();
		return (DateTime)secureSqlCommand.Parameters["@lastModified"].Value;
	}

	protected void InitializeObjectInsertParameters(SecureSqlCommand command)
	{
		command.Parameters.Clear();
		command.Parameters.Add("@objectName", SqlDbType.NVarChar, 128).Value = Name;
		command.Parameters.Add("@objectTypeNumber", SqlDbType.Int).Value = ObjectTypeNumber;
		command.Parameters.Add("@createdBy", SqlDbType.NVarChar, 255).Value = ContextScope.Current.User.Name;
		command.Parameters.Add("@description", SqlDbType.NVarChar, 350).Value = SqlUtil.ToNullableSqlValue(Description);
		if (IsEmbedded)
		{
			command.Parameters.Add("@parentId", SqlDbType.Int).Value = ParentId.Value;
		}
		else
		{
			command.Parameters.Add("@parentId", SqlDbType.Int).Value = DBNull.Value;
		}
		if (ObjectType == AccessObjectType.Form)
		{
			command.Parameters.Add("@definition", SqlDbType.NVarChar).Value = DBNull.Value;
		}
		else
		{
			command.Parameters.Add("@definition", SqlDbType.NVarChar).Value = SqlUtil.ToNullableSqlValue(Definition);
		}
		AddObjectNameListParameter(command, "supportingObjects", SupportingObjects);
		command.Parameters.Add("@id", SqlDbType.Int).Direction = ParameterDirection.Output;
	}

	protected void InitializeObjectUpdateParameters(SecureSqlCommand command)
	{
		command.Parameters.Clear();
		command.Parameters.Add("@id", SqlDbType.Int).Value = ID;
		command.Parameters.Add("@objectName", SqlDbType.NVarChar, 128).Value = Name;
		command.Parameters.Add("@lastModified", SqlDbType.DateTime2, 6).Value = LastModified;
		command.Parameters.Add("@modifiedBy", SqlDbType.NVarChar, 255).Value = ContextScope.Current.User.Name;
		command.Parameters.Add("@description", SqlDbType.NVarChar, 350).Value = SqlUtil.ToNullableSqlValue(Description);
		if (ObjectType == AccessObjectType.Form)
		{
			command.Parameters.Add("@definition", SqlDbType.NVarChar).Value = DBNull.Value;
		}
		else
		{
			command.Parameters.Add("@definition", SqlDbType.NVarChar).Value = SqlUtil.ToNullableSqlValue(Definition);
		}
		AddObjectNameListParameter(command, "supportingObjects", SupportingObjects);
	}

	internal static AccessObjectType GetAccessObjectType(int typeNumber, SqlSourceType sourceType)
	{
		switch (typeNumber)
		{
		case 100:
			switch (sourceType)
			{
			case SqlSourceType.Table:
				return AccessObjectType.Table;
			case SqlSourceType.View:
			case SqlSourceType.TVF:
			case SqlSourceType.InlineTVF:
				return AccessObjectType.Query;
			case SqlSourceType.Procedure:
			case SqlSourceType.Trigger:
				return AccessObjectType.DataMacro;
			default:
				return AccessObjectType.Unknown;
			}
		case 101:
			return AccessObjectType.LinkedTable;
		case 102:
			return AccessObjectType.Form;
		case 103:
			return AccessObjectType.UIMacro;
		case 104:
			return AccessObjectType.Report;
		case 105:
			return AccessObjectType.Image;
		case 106:
			return AccessObjectType.NavigationPane;
		case 107:
			return AccessObjectType.AccessProperties;
		case 108:
			return AccessObjectType.ApplicationVersion;
		case 109:
			return AccessObjectType.ApplicationLogic;
		case 110:
			return AccessObjectType.ApplicationStyle;
		case 111:
			return AccessObjectType.EmbeddedExpression;
		case 113:
			return AccessObjectType.NavBarSettings;
		default:
			return AccessObjectType.Unknown;
		}
	}

	internal static Tuple<int, string> GetObjectTypeNumberAndDescription(AccessObjectType objectType)
	{
		return objectType switch
		{
			AccessObjectType.Table => new Tuple<int, string>(100, "U"), 
			AccessObjectType.Query => new Tuple<int, string>(100, "V"), 
			AccessObjectType.DataMacro => new Tuple<int, string>(100, "P"), 
			AccessObjectType.LinkedTable => new Tuple<int, string>(101, null), 
			AccessObjectType.Form => new Tuple<int, string>(102, null), 
			AccessObjectType.UIMacro => new Tuple<int, string>(103, null), 
			AccessObjectType.Report => new Tuple<int, string>(104, null), 
			AccessObjectType.Image => new Tuple<int, string>(105, null), 
			AccessObjectType.NavigationPane => new Tuple<int, string>(106, null), 
			AccessObjectType.AccessProperties => new Tuple<int, string>(107, null), 
			AccessObjectType.ApplicationVersion => new Tuple<int, string>(108, null), 
			AccessObjectType.ApplicationLogic => new Tuple<int, string>(109, null), 
			AccessObjectType.ApplicationStyle => new Tuple<int, string>(110, null), 
			AccessObjectType.EmbeddedExpression => new Tuple<int, string>(111, null), 
			AccessObjectType.NavBarSettings => new Tuple<int, string>(113, null), 
			_ => throw new ArgumentException("Invalid object type.", "objectType"), 
		};
	}

	internal static void UpdateSchemaCaches(ApplicationCommandScope commandScope, SecureSqlCommand command, string objectName)
	{
		command.SetCommandText(SqlString.QualifiedIdentifier("AccessSystem", "UpdateSchemaCaches"), CommandType.StoredProcedure);
		command.Parameters.Add("@objectName", SqlDbType.NVarChar, 128).Value = objectName;
		command.ExecuteNonQueryLogged(commandScope);
	}

	internal static string GetObjectDefinition(string objectName, int objectTypeNumber)
	{
		Application app = ((ContextScope.Current != null) ? ContextScope.Current.Application : null);
		CurrentUser user = ((ContextScope.Current != null) ? ContextScope.Current.User : null);
		return GetObjectDefinition(objectName, objectTypeNumber, app, user);
	}

	internal static string GetObjectDefinition(string objectName, int objectTypeNumber, Application app, CurrentUser user)
	{
		SqlCommandScope commandScope = app.GetCommandScope(user, UserPrivileges.ReadMetadata);
		using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
		secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "ObjectDefinitionSelect");
		secureSqlCommand.CommandType = CommandType.StoredProcedure;
		secureSqlCommand.Parameters.Add("@objectName", SqlDbType.NVarChar).Value = objectName;
		secureSqlCommand.Parameters.Add("@objectTypeNumber", SqlDbType.Int).Value = objectTypeNumber;
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "GetObjectDefinition");
		monitoredScopeToLogResponseData.AppendNote(secureSqlCommand);
		using SqlDataReader sqlDataReader = secureSqlCommand.ExecuteReader();
		if (sqlDataReader.Read())
		{
			return sqlDataReader.GetString(0);
		}
		return string.Empty;
	}

	internal static void AddObjectNameListParameter(SecureSqlCommand command, string parameterName, IEnumerable<ObjectSourceInfo> objectsInfo)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("ObjectName", typeof(string));
		dataTable.Columns.Add("ObjectType", typeof(int));
		if (objectsInfo != null)
		{
			foreach (ObjectSourceInfo item in objectsInfo)
			{
				dataTable.LoadDataRow(new object[2]
				{
					item.Name,
					(int)item.Type
				}, fAcceptChanges: true);
			}
		}
		SqlParameter sqlParameter = command.Parameters.AddWithValue(parameterName, dataTable.CreateDataReader());
		sqlParameter.SqlDbType = SqlDbType.Structured;
		sqlParameter.TypeName = "AccessSystem.ObjectNameList";
	}

	internal static void AddObjectNameListParameter(SecureSqlCommand command, string parameterName, IEnumerable<string> objectNames)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("ObjectName", typeof(string));
		dataTable.Columns.Add("ObjectType", typeof(int));
		foreach (string objectName in objectNames)
		{
			dataTable.LoadDataRow(new object[2] { objectName, 1 }, fAcceptChanges: true);
		}
		SqlParameter sqlParameter = command.Parameters.AddWithValue(parameterName, dataTable.CreateDataReader());
		sqlParameter.SqlDbType = SqlDbType.Structured;
		sqlParameter.TypeName = "AccessSystem.ObjectNameList";
	}

	internal static void GetDependentObjects(SecureSqlCommand command, DataTable result, int objectID)
	{
		command.Parameters.Clear();
		command.CommandType = CommandType.Text;
		command.CommandText = SqlString.Constant("SELECT * FROM [AccessSystem].[GetDependentObjectsByID](@accessObjectId);");
		command.Parameters.Add("@accessObjectId", SqlDbType.Int).Value = objectID;
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "GetDependentObjects");
		monitoredScopeToLogResponseData.AppendNote(command);
		using SqlDataReader reader = command.ExecuteReaderLogged();
		result.Load(reader);
	}

	internal static void AddDependencyTypeListParameter(SecureSqlCommand command, string parameterName, IEnumerable<DependencyType> dependencyTypes)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("DependencyType", typeof(int));
		foreach (DependencyType dependencyType in dependencyTypes)
		{
			dataTable.LoadDataRow(new object[1] { (int)dependencyType }, fAcceptChanges: true);
		}
		SqlParameter sqlParameter = command.Parameters.AddWithValue(parameterName, dataTable.CreateDataReader());
		sqlParameter.SqlDbType = SqlDbType.Structured;
		sqlParameter.TypeName = "AccessSystem.DependencyTypeList";
	}

	internal static bool IsObjectPresent(SecureSqlConnection connection, string objectName, AccessObjectType objectType)
	{
		Tuple<int, string> objectTypeNumberAndDescription = GetObjectTypeNumberAndDescription(objectType);
		SqlString sqlString = (string.IsNullOrEmpty(objectTypeNumberAndDescription.Item2) ? SqlString.Empty : SqlString.Format(" AND [TypeDescription] = {0}", SqlString.Value(objectTypeNumberAndDescription.Item2)));
		using SecureSqlCommand secureSqlCommand = connection.CreateCommand();
		secureSqlCommand.CommandType = CommandType.Text;
		secureSqlCommand.CommandText = SqlString.Format("IF EXISTS (SELECT 1 FROM [AccessSystem].[ObjectSelect] WHERE ObjectName = {0} AND [ObjectTypeNumber] = {1} {2}) SELECT 1 ELSE SELECT 0", SqlString.Value(objectName), SqlString.Value(objectTypeNumberAndDescription.Item1.ToString(CultureInfo.InvariantCulture)), sqlString);
		return 0 != (int)secureSqlCommand.ExecuteScalarLogged();
	}
}
