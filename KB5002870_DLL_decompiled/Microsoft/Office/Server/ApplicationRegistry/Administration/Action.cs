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
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Action : AccessControlledMetadataObject
{
	private const string SpGetActionById = "proc_ar_GetActionById";

	private const string SpUpdateActionById = "proc_ar_UpdateActionById";

	private const string SpCreateAction = "proc_ar_CreateAction";

	private const string SpDeleteActionById = "proc_ar_DeleteActionById";

	private const string SpGetActionParametersForActionId = "proc_ar_GetActionParametersForActionWithCount";

	internal const string ColNamePosition = "Position";

	internal const string ColNameIsDisplayed = "IsDisplayed";

	internal const string ColNameIsOpenedInNewWindow = "IsOpenedInNewWindow";

	internal const string ColNameUrl = "Url";

	internal const string ColNameImageUrl = "Icon";

	internal const string ColNameEntityId = "EntityId";

	internal const string ColNameActionId = "ActionId";

	private ActionParameterCollection actionParameterCollection;

	private byte position;

	private bool isOpenedInNewWindow;

	private string url;

	private string imageUrl;

	private uint entityId;

	public ActionParameterCollection ActionParameters => actionParameterCollection;

	public new string Name
	{
		get
		{
			return base.Name;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8570)), "value");
			}
			if (value.Length > 50)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8571)), "value");
			}
			base.Name = value;
		}
	}

	public byte Position
	{
		get
		{
			return position;
		}
		set
		{
			if (value == 0)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8572)), "value");
			}
			position = value;
		}
	}

	public bool IsOpenedInNewWindow
	{
		get
		{
			return isOpenedInNewWindow;
		}
		set
		{
			isOpenedInNewWindow = value;
		}
	}

	public string Url
	{
		get
		{
			return url;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8573)), "value");
			}
			if (value.Length > 2080)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8574)), "value");
			}
			url = value;
		}
	}

	public string ImageUrl
	{
		get
		{
			return imageUrl;
		}
		set
		{
			if (value != null && value.Length > 2080)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8569)), "value");
			}
			imageUrl = value;
		}
	}

	public Entity Entity => Entity.GetById(entityId);

	internal Action(string name, bool isCached, int version, byte position, bool isOpenedInNewWindow, string url, string imageUrl, uint entityId, uint id)
		: base(id, name, isCached, version)
	{
		try
		{
			Position = position;
		}
		catch (ArgumentException)
		{
			throw new InvalidMetadataObjectException(id, name, "Position", GetType());
		}
		IsOpenedInNewWindow = isOpenedInNewWindow;
		try
		{
			Url = url;
		}
		catch (ArgumentException)
		{
			throw new InvalidMetadataObjectException(id, name, "Url", GetType());
		}
		try
		{
			ImageUrl = imageUrl;
		}
		catch (ArgumentException)
		{
			throw new InvalidMetadataObjectException(id, name, "ImageUrl", GetType());
		}
		this.entityId = entityId;
		actionParameterCollection = new ActionParameterCollection(this);
	}

	public static Action GetById(uint id)
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetActionById");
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
				return new Action((string)sqlDataReader["Name"], (bool)sqlDataReader["IsCached"], (int)sqlDataReader["Version"], (byte)sqlDataReader["Position"], (bool)sqlDataReader["IsOpenedInNewWindow"], (string)sqlDataReader["Url"], (sqlDataReader["Icon"] == null || sqlDataReader["Icon"] == DBNull.Value) ? null : ((string)sqlDataReader["Icon"]), Convert.ToUInt32((int)sqlDataReader["EntityId"]), id);
			}
			throw new MetadataObjectNotFoundException(typeof(Action), string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8584), new object[1] { id.ToString(CultureInfo.CurrentCulture) }));
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}

	internal static Action Create(string name, bool isCached, byte position, bool isOpenedInNewWindow, string url, string imageUrl, Entity entity)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8570), "name");
		}
		if (name.Length > 50)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8571), "name");
		}
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8573), "url");
		}
		if (url.Length > 2080)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8574), "url");
		}
		if (imageUrl != null && imageUrl.Length > 2080)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8569), "imageUrl");
		}
		if (position == 0)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8572), "position");
		}
		if (!entity.GetAccessControlList().AccessCheck(BdcRights.Edit))
		{
			throw new AccessDeniedException(entity.GetAccessControlList(), entity.GetType(), entity.Name);
		}
		SqlCommand sqlCommand = new SqlCommand("proc_ar_CreateAction");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		MetadataObject.CreateInternal(sqlCommand, name, isCached);
		SqlParameter sqlParameter = new SqlParameter("@EntityId", entity.Id);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCommand.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@Position", position);
		sqlParameter2.SqlDbType = SqlDbType.TinyInt;
		sqlCommand.Parameters.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@IsDisplayed", 1);
		sqlParameter3.SqlDbType = SqlDbType.Bit;
		sqlCommand.Parameters.Add(sqlParameter3);
		SqlParameter sqlParameter4 = new SqlParameter("@IsOpenedInNewWindow", isOpenedInNewWindow ? 1 : 0);
		sqlParameter4.SqlDbType = SqlDbType.Bit;
		sqlCommand.Parameters.Add(sqlParameter4);
		SqlParameter sqlParameter5 = new SqlParameter("@Icon", (imageUrl != null) ? ((IConvertible)imageUrl) : ((IConvertible)DBNull.Value));
		sqlParameter5.SqlDbType = SqlDbType.NVarChar;
		sqlCommand.Parameters.Add(sqlParameter5);
		SqlParameter sqlParameter6 = new SqlParameter("@Url", url);
		sqlParameter6.SqlDbType = SqlDbType.NVarChar;
		sqlCommand.Parameters.Add(sqlParameter6);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		uint num2 = 0u;
		switch (num)
		{
		case 0:
			num2 = Convert.ToUInt32((int)sqlCommand.Parameters["@CreatedId"].Value);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Action), objectCache: false);
			return GetById(num2);
		case -1:
			throw new DuplicateMetadataObjectException(name, "Name", typeof(Action));
		case -3:
			throw new ExceededMetadataObjectLimitException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8589), new object[3] { 20, "Action", "Entity" }));
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), typeof(Action));
		}
	}

	public override void Read()
	{
		SqlCommand sqlCommand = new SqlCommand("proc_ar_GetActionById");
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
				Name = (string)sqlDataReader["Name"];
				base.IsCached = (bool)sqlDataReader["IsCached"];
				Position = (byte)sqlDataReader["Position"];
				IsOpenedInNewWindow = (bool)sqlDataReader["IsOpenedInNewWindow"];
				Url = (string)sqlDataReader["Url"];
				ImageUrl = ((sqlDataReader["Icon"] != DBNull.Value) ? ((string)sqlDataReader["Icon"]) : null);
				if (entityId != Convert.ToUInt32((int)sqlDataReader["EntityId"]))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8592), new object[2] { "Entity", "Action" }));
				}
				return;
			}
			throw new MetadataObjectNotFoundException(typeof(Action), string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8584), new object[1] { base.Id.ToString(CultureInfo.CurrentCulture) }));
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
		SqlCommand sqlCommand = new SqlCommand("proc_ar_UpdateActionById");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		UpdateInternal(sqlCommand);
		SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ErrorCode"].Value;
		switch (num)
		{
		case 0:
			version = (int)sqlCommand.Parameters["@Version"].Value;
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Action), objectCache: true);
			break;
		case -1:
			throw new DuplicateMetadataObjectException(Name, "Name", GetType());
		case -2:
			throw new MetadataObjectNotFoundException(GetType(), "Id=" + base.Id);
		case -6:
			throw new ConcurrentModificationException(base.Id, GetType());
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), GetType());
		}
	}

	protected override void UpdateInternal(SqlCommand sqlCmd)
	{
		base.UpdateInternal(sqlCmd);
		SqlParameter sqlParameter = new SqlParameter("@Position", Position);
		sqlParameter.SqlDbType = SqlDbType.Int;
		sqlCmd.Parameters.Add(sqlParameter);
		SqlParameter sqlParameter2 = new SqlParameter("@IsDisplayed", 1);
		sqlParameter2.SqlDbType = SqlDbType.Bit;
		sqlCmd.Parameters.Add(sqlParameter2);
		SqlParameter sqlParameter3 = new SqlParameter("@IsOpenedInNewWindow", IsOpenedInNewWindow ? 1 : 0);
		sqlParameter3.SqlDbType = SqlDbType.Bit;
		sqlCmd.Parameters.Add(sqlParameter3);
		SqlParameter sqlParameter4 = new SqlParameter("@Icon", (ImageUrl != null) ? ((IConvertible)ImageUrl) : ((IConvertible)DBNull.Value));
		sqlParameter4.SqlDbType = SqlDbType.NVarChar;
		sqlParameter4.IsNullable = true;
		sqlCmd.Parameters.Add(sqlParameter4);
		SqlParameter sqlParameter5 = new SqlParameter("@Url", Url);
		sqlParameter5.SqlDbType = SqlDbType.NVarChar;
		sqlCmd.Parameters.Add(sqlParameter5);
	}

	public override void Delete()
	{
		FormDigestWrapper.ValidateFormDigest();
		base.Delete();
		string b = null;
		foreach (Property property in Entity.Properties)
		{
			if (property.Name.Equals("DefaultAction", StringComparison.OrdinalIgnoreCase))
			{
				b = property.Value as string;
				break;
			}
		}
		if (string.Equals(Name, b, StringComparison.CurrentCulture))
		{
			Entity.Properties.Remove("DefaultAction");
		}
		SqlCommand sqlCommand = new SqlCommand("proc_ar_DeleteActionById");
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
				"Action",
				Name,
				base.Id.ToString(CultureInfo.CurrentCulture)
			}), GetType(), "Id=" + base.Id.ToString(CultureInfo.CurrentCulture));
		case -6:
			throw new ConcurrentModificationException(base.Id, GetType());
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8591), new object[1] { num }), typeof(Action));
		case 0:
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Action), objectCache: false);
			AbstractMaterializer.DistributedCacheInvalidate(typeof(Microsoft.Office.Server.ApplicationRegistry.MetadataModel.Action), objectCache: true);
			break;
		}
	}

	public static Action MergeXml(XmlReader xmlReader, ParseContext context, Entity entity, PackageContents packageContents)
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
		Action action = null;
		if (xmlReader.Name != null && xmlReader.Name.Equals("Action") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals("http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog"))
		{
			string text = MetadataObject.ReadXmlName(xmlReader, context);
			foreach (Action action2 in entity.Actions)
			{
				if (action2.Name.Equals(text))
				{
					action = action2;
					break;
				}
			}
			if (action == null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8726), new object[2]
				{
					typeof(Action).Name,
					text
				}));
			}
			xmlReader.Read();
			ReadChildren(xmlReader, context, action, packageContents);
		}
		else
		{
			MetadataObject.ResolveMissingElement("Action", xmlReader, context);
		}
		return action;
	}

	public static Action ReadXml(XmlReader xmlReader, ParseContext context, Entity entity, PackageContents packageContents)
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
		Action action = null;
		if (xmlReader.Name != null && xmlReader.Name.Equals("Action") && xmlReader.NamespaceURI != null && xmlReader.NamespaceURI.Equals("http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog"))
		{
			string text = MetadataObject.ReadXmlName(xmlReader, context);
			string text2 = MetadataObject.ReadXmlDisplayName(xmlReader, context);
			bool flag = MetadataObject.ReadXmlIsCached(xmlReader, context);
			string attribute = xmlReader.GetAttribute("Position");
			if (attribute == null)
			{
				MetadataObject.ResolveMissingAttribute("Position", xmlReader, context);
			}
			string attribute2 = xmlReader.GetAttribute("IsOpenedInNewWindow");
			string attribute3 = xmlReader.GetAttribute("Url");
			string attribute4 = xmlReader.GetAttribute("ImageUrl");
			ActionCollection actions = entity.Actions;
			action = actions.Create(text, flag, byte.Parse(attribute, NumberFormatInfo.InvariantInfo), XmlConvert.ToBoolean(attribute2), attribute3, attribute4);
			action.DefaultDisplayName = ((text2 != null) ? text2 : text);
			xmlReader.Read();
			ReadChildren(xmlReader, context, action, packageContents);
		}
		else
		{
			MetadataObject.ResolveMissingElement("Action", xmlReader, context);
		}
		return action;
	}

	private static void ReadChildren(XmlReader xmlReader, ParseContext context, Action action, PackageContents packageContents)
	{
		action.ReadXmlLocalizedNames(xmlReader, context, (packageContents & PackageContents.LocalizedNames) == PackageContents.LocalizedNames);
		action.ReadXmlProperties(xmlReader, context, (packageContents & PackageContents.Properties) == PackageContents.Properties);
		while (xmlReader.NodeType != XmlNodeType.Element && !xmlReader.EOF)
		{
			xmlReader.Read();
			xmlReader.MoveToContent();
		}
		if (!xmlReader.Name.Equals("ActionParameters"))
		{
			return;
		}
		xmlReader.Read();
		do
		{
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				ActionParameter.ReadXml(xmlReader, context, action, packageContents);
			}
			else
			{
				ActionParameter.MergeXml(xmlReader, context, action, packageContents);
			}
		}
		while (xmlReader.Name.Equals("ActionParameter") && xmlReader.NodeType == XmlNodeType.Element);
		if (xmlReader.Name.Equals("ActionParameters") && xmlReader.NodeType == XmlNodeType.EndElement)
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
		xmlWriter.WriteStartElement("Action");
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			xmlWriter.WriteAttributeString("Position", Position.ToString(NumberFormatInfo.InvariantInfo));
			xmlWriter.WriteAttributeString("IsOpenedInNewWindow", IsOpenedInNewWindow.ToString().ToLowerInvariant());
			xmlWriter.WriteAttributeString("Url", Url);
			xmlWriter.WriteAttributeString("ImageUrl", ImageUrl);
		}
		base.WriteXml(xmlWriter, packageContents);
		IList<ActionParameter> list = new List<ActionParameter>(ActionParameters);
		if (list.Count > 0)
		{
			xmlWriter.WriteStartElement("ActionParameters");
			foreach (ActionParameter item in list)
			{
				item.WriteXml(xmlWriter, packageContents);
			}
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
	}

	protected override IndividuallySecurableMetadataObject GetNearestIndividuallySecurableMetadataObjectAncestor()
	{
		return Entity;
	}
}
