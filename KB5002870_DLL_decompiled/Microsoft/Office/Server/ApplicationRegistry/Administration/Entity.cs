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
public class Entity : IndividuallySecurableMetadataObject
{
	internal const string SpGetEntityById = "proc_ar_GetEntityById";

	internal const string SpGetEntityLikeName = "proc_ar_GetEntityLikeName";

	internal const string SpCreateEntity = "proc_ar_CreateEntity";

	internal const string SpUpdateEntityById = "proc_ar_UpdateEntityById";

	internal const string SpDeleteEntityById = "proc_ar_DeleteEntityById";

	internal const string SpSetDefaultAction = "proc_ar_SetDefaultAction";

	internal const string ColNameSystemId = "SystemId";

	internal const string ColNameEstimatedInstanceCount = "EstimatedInstanceCount";

	internal const string ParamNameSystemId = "@SystemId";

	internal const string ParamNameEstimatedInstanceCount = "@EstimatedInstanceCount";

	private const int MaxEntitiesPerLobSystem = 200;

	private string description;

	private uint estimatedInstanceCount;

	private uint lobSystemId;

	private ActionCollection actionCollection;

	private MethodInstanceCollection methodInstanceCollection;

	private MethodCollection methodCollection;

	private IdentifierCollection identifierCollection;

	private AssociationCollection sourceAssociationCollection;

	private AssociationCollection destinationAssociationCollection;

	public ActionCollection Actions => actionCollection;

	public MethodInstanceCollection MethodInstances => methodInstanceCollection;

	public MethodCollection Methods => methodCollection;

	public IdentifierCollection Identifiers => identifierCollection;

	public AssociationCollection AssociationsWithEntityAsSource => sourceAssociationCollection;

	public AssociationCollection AssociationsWithEntityAsDestination => destinationAssociationCollection;

	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value.Length > 255)
			{
				throw new ArgumentException(StringResourceManager.GetString((LocStringId)8671), "value");
			}
			description = value;
		}
	}

	public uint EstimatedInstanceCount
	{
		get
		{
			return estimatedInstanceCount;
		}
		set
		{
			estimatedInstanceCount = value;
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
			if (lobSystemId == value.Id)
			{
				return;
			}
			if (!value.GetAccessControlList().AccessCheck(BdcRights.Edit))
			{
				throw new AccessDeniedException(value.GetAccessControlList(), value.GetType(), value.Name);
			}
			using (IEnumerator<Association> enumerator = AssociationsWithEntityAsDestination.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					Association current = enumerator.Current;
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8670), base.Name, base.Id, current.Name, current.Id));
				}
			}
			using (IEnumerator<Association> enumerator2 = AssociationsWithEntityAsSource.GetEnumerator())
			{
				if (enumerator2.MoveNext())
				{
					Association current2 = enumerator2.Current;
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8670), base.Name, base.Id, current2.Name, current2.Id));
				}
			}
			lobSystemId = value.Id;
		}
	}

	public Action DefaultAction
	{
		get
		{
			foreach (Property property in base.Properties)
			{
				if (!property.Name.Equals("DefaultAction"))
				{
					continue;
				}
				string text = property.Value as string;
				if (text == null)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8669), new object[3] { base.Name, base.Id, text }), property.Name, base.Name, GetType());
				}
				foreach (Action action in Actions)
				{
					if (action.Name.Equals(text))
					{
						return action;
					}
				}
				throw new MetadataObjectNotFoundException(GetType(), "Name=" + text);
			}
			return null;
		}
		set
		{
			FormDigestWrapper.ValidateFormDigest();
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!GetAccessControlList().AccessCheck(BdcRights.Edit))
			{
				throw new AccessDeniedException();
			}
			SqlCommand sqlCommand = new SqlCommand("proc_ar_SetDefaultAction");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = new SqlParameter("@EntityId ", base.Id);
			sqlParameter.SqlDbType = SqlDbType.Int;
			sqlCommand.Parameters.Add(sqlParameter);
			SqlParameter sqlParameter2 = new SqlParameter("@ActionName ", value.Name);
			sqlParameter2.SqlDbType = SqlDbType.NVarChar;
			sqlCommand.Parameters.Add(sqlParameter2);
			SqlParameter sqlParameter3 = new SqlParameter("@ErrorCode", SqlDbType.Int);
			sqlParameter3.Direction = ParameterDirection.Output;
			sqlCommand.Parameters.Add(sqlParameter3);
			SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
			sqlSession.ExecuteNonQuery(sqlCommand);
			int num = (int)sqlParameter3.Value;
			if (num == -2)
			{
				throw new MetadataObjectNotFoundException(typeof(Action), string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8584), new object[1] { base.Id.ToString(CultureInfo.CurrentCulture) }));
			}
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Entity), objectCache: true);
		}
	}

	internal Entity(uint id, string name, bool isCached, int version, string description, uint estimatedInstanceCount, uint lobSystemId)
		: base(id, name, isCached, version)
	{
		this.estimatedInstanceCount = estimatedInstanceCount;
		Description = description;
		this.lobSystemId = lobSystemId;
		if (this.lobSystemId == 0)
		{
			throw new ArgumentOutOfRangeException("lobSystemId");
		}
		actionCollection = new ActionCollection(this);
		methodInstanceCollection = new MethodInstanceCollection(this);
		methodCollection = new MethodCollection(this);
		identifierCollection = new IdentifierCollection(this);
		sourceAssociationCollection = new AssociationCollection(this, Association.EntityRoleSource);
		destinationAssociationCollection = new AssociationCollection(this, Association.EntityRoleDestination);
	}

	public bool HasFinder()
	{
		foreach (MethodInstance methodInstance in MethodInstances)
		{
			if (methodInstance.MethodInstanceType == MethodInstanceType.Finder)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasSpecificFinder()
	{
		foreach (MethodInstance methodInstance in MethodInstances)
		{
			if (methodInstance.MethodInstanceType == MethodInstanceType.SpecificFinder)
			{
				return true;
			}
		}
		return false;
	}

	public View GetFinderView()
	{
		MethodInstance methodInstance = null;
		foreach (MethodInstance methodInstance2 in MethodInstances)
		{
			if (methodInstance2.MethodInstanceType == MethodInstanceType.Finder)
			{
				methodInstance = methodInstance2;
			}
		}
		if (methodInstance == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8664), new object[2] { base.Name, base.Id }));
		}
		TypeDescriptor returnTypeDescriptor = methodInstance.ReturnTypeDescriptor;
		return new View(returnTypeDescriptor);
	}

	public View GetSpecificFinderView()
	{
		MethodInstance methodInstance = null;
		foreach (MethodInstance methodInstance2 in MethodInstances)
		{
			if (methodInstance2.MethodInstanceType == MethodInstanceType.SpecificFinder)
			{
				methodInstance = methodInstance2;
			}
		}
		if (methodInstance == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8665), new object[2] { base.Name, base.Id }));
		}
		TypeDescriptor returnTypeDescriptor = methodInstance.ReturnTypeDescriptor;
		return new View(returnTypeDescriptor);
	}

	public View GetAssociationView(Association association)
	{
		if (association == null)
		{
			throw new ArgumentNullException("association");
		}
		if (association.DestinationEntity == null || association.DestinationEntity.Id != base.Id)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8666), base.Name, base.Id, association.Name, association.Id), "association");
		}
		if (association.ReturnTypeDescriptor.IsCollection)
		{
			TypeDescriptor returnTypeDescriptor = association.ReturnTypeDescriptor;
			return new View(returnTypeDescriptor);
		}
		return association.DestinationEntity.GetSpecificFinderView();
	}

	public View GetViewDefinition(string viewAccessorName)
	{
		if (string.IsNullOrEmpty(viewAccessorName))
		{
			if (viewAccessorName == null)
			{
				throw new ArgumentNullException("viewAccessorName");
			}
			throw new ArgumentOutOfRangeException("viewAccessorName", "View Accessor Name must be the name of a valid view accessor for this Entity");
		}
		MethodInstance methodInstance = null;
		foreach (MethodInstance methodInstance2 in MethodInstances)
		{
			if (methodInstance2.MethodInstanceType == MethodInstanceType.ViewAccessor && methodInstance2.Name.Equals(viewAccessorName))
			{
				methodInstance = methodInstance2;
			}
		}
		if (methodInstance == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)9009), new object[2] { viewAccessorName, base.Name }), "viewAccessorName");
		}
		TypeDescriptor returnTypeDescriptor = methodInstance.ReturnTypeDescriptor;
		return new View(returnTypeDescriptor);
	}

	public static Entity GetById(uint id)
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetEntityById");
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
				return new Entity(Convert.ToUInt32((int)sqlDataReader["Id"]), (string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], string.Empty, Convert.ToUInt32((int)sqlDataReader["EstimatedInstanceCount"]), Convert.ToUInt32((int)sqlDataReader["SystemId"]));
			}
			throw new MetadataObjectNotFoundException(typeof(Entity), string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8584), new object[1] { id.ToString(CultureInfo.CurrentCulture) }));
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}

	public bool ContainsDefaultAction()
	{
		foreach (Property property in base.Properties)
		{
			if (property.Name.Equals("DefaultAction", StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	internal static Entity Create(string name, bool isCached, uint estimatedInstanceCount, LobSystem lobSystem)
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
		SqlCommand sqlCommand = new SqlCommand("proc_ar_CreateEntity");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		MetadataObject.CreateInternal(sqlCommand, name, isCached);
		SqlParameter sqlParameter = new SqlParameter("@SystemId", lobSystem.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		sqlParameter = new SqlParameter("@EstimatedInstanceCount", estimatedInstanceCount);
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
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Entity), objectCache: false);
			return GetById(num2);
		case -1:
			throw new DuplicateMetadataObjectException(name, "name", typeof(Entity));
		case -3:
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8589), new object[3] { 200, "Entity", "LobSystem" }), typeof(Entity), 200);
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), typeof(Entity));
		}
	}

	public override void Read()
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetEntityById");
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
				Description = "";
				EstimatedInstanceCount = Convert.ToUInt32((int)sqlDataReader["EstimatedInstanceCount"]);
				return;
			}
			throw new MetadataObjectNotFoundException(typeof(Entity), string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8584), new object[1] { base.Id.ToString(CultureInfo.CurrentCulture) }));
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
		SqlCommand sqlCommand = new SqlCommand("proc_ar_UpdateEntityById");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		UpdateInternal(sqlCommand);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		switch (num)
		{
		case 0:
			version = (int)sqlCommand.Parameters["@Version"].Value;
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Entity), objectCache: true);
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
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8589), new object[3] { 200, "Entity", "LobSystem" }), typeof(Entity), 200);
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
		sqlParameter = new SqlParameter("@EstimatedInstanceCount", EstimatedInstanceCount);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCmd.Parameters.Add(sqlParameter);
	}

	public override void Delete()
	{
		FormDigestWrapper.ValidateFormDigest();
		base.Delete();
		foreach (Action action in Actions)
		{
			action.Delete();
		}
		foreach (Method method in Methods)
		{
			method.Delete();
		}
		foreach (Identifier identifier in Identifiers)
		{
			identifier.Delete();
		}
		foreach (Association item in AssociationsWithEntityAsSource)
		{
			item.Delete();
		}
		foreach (Association item2 in AssociationsWithEntityAsDestination)
		{
			item2.Delete();
		}
		SqlCommand sqlCommand = new SqlCommand("proc_ar_DeleteEntityById");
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
				"Entity",
				base.Name,
				base.Id.ToString(CultureInfo.CurrentCulture)
			}), GetType(), "Id=" + base.Id.ToString(CultureInfo.CurrentCulture));
		case -5:
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8593), new object[3] { "Entity", base.Name, base.Id }));
		case -6:
			throw new ConcurrentModificationException(base.Id, GetType());
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), GetType());
		case 0:
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Entity), objectCache: true);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Entity), objectCache: false);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Action), objectCache: true);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Action), objectCache: false);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Identifier), objectCache: true);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Identifier), objectCache: false);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Method), objectCache: true);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Method), objectCache: false);
			break;
		}
	}

	public static Entity MergeXml(XmlReader xmlReader, ParseContext context, LobSystem lobSystem, PackageContents packageContents)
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
		Entity entity = null;
		if (xmlReader.Name != null && xmlReader.Name.Equals("Entity") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals("http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog"))
		{
			string text = MetadataObject.ReadXmlName(xmlReader, context);
			foreach (Entity entity2 in lobSystem.Entities)
			{
				if (entity2.Name.Equals(text))
				{
					entity = entity2;
					break;
				}
			}
			if (entity == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8726), new object[2]
				{
					typeof(Entity).Name,
					text
				}));
			}
			xmlReader.Read();
			ReadChildren(xmlReader, context, entity, packageContents);
		}
		else
		{
			MetadataObject.ResolveMissingElement("Entity", xmlReader, context);
		}
		if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
		{
			xmlReader.Read();
		}
		return entity;
	}

	public static Entity ReadXml(XmlReader xmlReader, ParseContext context, LobSystem lobSystem, PackageContents packageContents)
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
		Entity entity = null;
		if (xmlReader.Name != null && xmlReader.Name.Equals("Entity") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals("http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog"))
		{
			string text = MetadataObject.ReadXmlName(xmlReader, context);
			string text2 = MetadataObject.ReadXmlDisplayName(xmlReader, context);
			bool flag = MetadataObject.ReadXmlIsCached(xmlReader, context);
			string attribute = xmlReader.GetAttribute("EstimatedInstanceCount");
			EntityCollection entities = lobSystem.Entities;
			entity = ((attribute != null) ? entities.Create(text, flag, uint.Parse(attribute, NumberFormatInfo.InvariantInfo)) : entities.Create(text, flag));
			entity.DefaultDisplayName = ((text2 != null) ? text2 : text);
			xmlReader.Read();
			ReadChildren(xmlReader, context, entity, packageContents);
		}
		else
		{
			MetadataObject.ResolveMissingElement("Entity", xmlReader, context);
		}
		if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.NodeType != XmlNodeType.EndElement)
		{
			xmlReader.Read();
		}
		return entity;
	}

	private static void ReadChildren(XmlReader xmlReader, ParseContext context, Entity entity, PackageContents packageContents)
	{
		entity.ReadXmlLocalizedNames(xmlReader, context, (packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames);
		entity.ReadXmlProperties(xmlReader, context, (packageContents & PackageContents.Properties) == PackageContents.Properties);
		entity.ReadXmlSecurity(xmlReader, context, (packageContents & PackageContents.Permissions) == PackageContents.Permissions);
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name.Equals("Identifiers"))
		{
			xmlReader.Read();
			do
			{
				if ((packageContents & PackageContents.Model) == PackageContents.Model)
				{
					Identifier.ReadXml(xmlReader, context, entity, packageContents);
				}
				else
				{
					Identifier.MergeXml(xmlReader, context, entity, packageContents);
				}
			}
			while (xmlReader.Name.Equals("Identifier") && xmlReader.NodeType == XmlNodeType.Element);
			if (xmlReader.Name.Equals("Identifiers") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
		}
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (xmlReader.Name.Equals("Methods"))
		{
			xmlReader.Read();
			do
			{
				if ((packageContents & PackageContents.Model) == PackageContents.Model)
				{
					Method.ReadXml(xmlReader, context, entity, packageContents);
				}
				else
				{
					Method.MergeXml(xmlReader, context, entity, packageContents);
				}
			}
			while (xmlReader.Name.Equals("Method") && xmlReader.NodeType == XmlNodeType.Element);
			if (xmlReader.Name.Equals("Methods") && xmlReader.NodeType == XmlNodeType.EndElement)
			{
				xmlReader.Read();
			}
		}
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (!xmlReader.Name.Equals("Actions"))
		{
			return;
		}
		xmlReader.Read();
		do
		{
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				Action.ReadXml(xmlReader, context, entity, packageContents);
			}
			else
			{
				Action.MergeXml(xmlReader, context, entity, packageContents);
			}
		}
		while (xmlReader.Name.Equals("Action") && xmlReader.NodeType == XmlNodeType.Element);
		if (xmlReader.Name.Equals("Actions") && xmlReader.NodeType == XmlNodeType.EndElement)
		{
			xmlReader.Read();
			xmlReader.Read();
		}
	}

	public override void WriteXml(XmlWriter xmlWriter, PackageContents packageContents)
	{
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		xmlWriter.WriteStartElement("Entity");
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			xmlWriter.WriteAttributeString("EstimatedInstanceCount", EstimatedInstanceCount.ToString(NumberFormatInfo.InvariantInfo));
		}
		base.WriteXml(xmlWriter, packageContents);
		IList<Identifier> list = new List<Identifier>(Identifiers);
		if (list.Count > 0)
		{
			xmlWriter.WriteStartElement("Identifiers");
			foreach (Identifier item in list)
			{
				item.WriteXml(xmlWriter, packageContents);
			}
			xmlWriter.WriteEndElement();
		}
		IList<Method> list2 = new List<Method>(Methods);
		if (list2.Count > 0)
		{
			xmlWriter.WriteStartElement("Methods");
			foreach (Method item2 in list2)
			{
				item2.WriteXml(xmlWriter, packageContents);
			}
			xmlWriter.WriteEndElement();
		}
		IList<Action> list3 = new List<Action>(Actions);
		if (list3.Count > 0)
		{
			xmlWriter.WriteStartElement("Actions");
			foreach (Action item3 in list3)
			{
				item3.WriteXml(xmlWriter, packageContents);
			}
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
	}

	protected override IList<IndividuallySecurableMetadataObject> GetIndividuallySecurableMetadataObjectChildren()
	{
		IList<IndividuallySecurableMetadataObject> list = new List<IndividuallySecurableMetadataObject>();
		foreach (Method method in Methods)
		{
			list.Add(method);
		}
		foreach (MethodInstance methodInstance in MethodInstances)
		{
			list.Add(methodInstance);
		}
		return list;
	}
}
