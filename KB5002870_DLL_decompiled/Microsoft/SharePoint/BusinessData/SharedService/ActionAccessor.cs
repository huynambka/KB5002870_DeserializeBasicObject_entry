using System;
using System.Data;
using System.Globalization;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SharedService;

internal class ActionAccessor : AccessControlledMetadataObjectAccessor
{
	private static ActionAccessor value;

	private static object syncRoot = new object();

	public static ActionAccessor Value
	{
		get
		{
			if (value == null)
			{
				lock (syncRoot)
				{
					if (value == null)
					{
						value = new ActionAccessor();
					}
				}
			}
			return value;
		}
	}

	protected internal override Type MetadataObjectType => typeof(IAction);

	protected ActionAccessor()
	{
	}

	public ActionStruct[] GetActionsForEntity(uint entityId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		if (entityId == 0)
		{
			throw new ArgumentOutOfRangeException("entityId");
		}
		ULS.SendTraceTag(962999093u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetActionsForEntity for Entity with Id {0}", entityId);
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetActionsForEntityWithCount", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@EntityId", DbType.Int32, entityId, cmd);
		return CreateTStructs<ActionStruct>(dbSessionWrapper, cmd, withCount: true, partitionId);
	}

	public override MetadataObjectStruct GetMetadataObjectById(uint actionId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		return GetMetadataObjectById<ActionStruct>(actionId, performErrorCheck, partitionId, "proc_ar_GetActionById", dbSessionWrapper);
	}

	public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct entityStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (entityStruct == null)
		{
			throw new ArgumentNullException("entityStruct");
		}
		CheckCreateAccess(entityStruct, dbSessionWrapper);
		MetadataObjectStruct result = CreateInternal(rawValues as ActionStruct, entityStruct as EntityStruct, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.ActionRelationshipCache, rawValues.PartitionId, dbSessionWrapper);
		return result;
	}

	private ActionStruct CreateInternal(ActionStruct rawValues, EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (entityStruct == null)
		{
			throw new ArgumentNullException("entityStruct");
		}
		if (string.IsNullOrEmpty(rawValues.Url))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadUrl"), "url");
		}
		if (rawValues.Url.Length > 2080)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadUrlLength"), "url");
		}
		if (rawValues.ImageUrl != null && rawValues.ImageUrl.Length > 2080)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadImageUrlLength"), "imageUrl");
		}
		if (rawValues.Position == 0)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ActionAdmin_BadPosition"), "position");
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateAction", dbSessionWrapper);
		CreateCommon(dbCommand, rawValues);
		DbObjectFactory.Value.CreateProviderDataParameter("@EntityId", DbType.Int32, entityStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Position", DbType.Byte, rawValues.Position, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@IsDisplayed", DbType.Boolean, 1, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@IsOpenedInNewWindow", DbType.Boolean, rawValues.IsOpenedInNewWindow ? 1 : 0, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Url", DbType.String, rawValues.Url, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Icon", DbType.String, (rawValues.ImageUrl != null) ? ((IConvertible)rawValues.ImageUrl) : ((IConvertible)DBNull.Value), dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		return (ActionStruct)PostCreate(dbCommand, 20, rawValues, entityStruct, dbSessionWrapper);
	}

	public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		ActionStruct actionStruct = metadataObjectStruct as ActionStruct;
		base.Update((MetadataObjectStruct)actionStruct, dbSessionWrapper);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateActionById", dbSessionWrapper);
		UpdateCommon(dbCommand, actionStruct);
		DbObjectFactory.Value.CreateProviderDataParameter("@Position", DbType.Byte, actionStruct.Position, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@IsDisplayed", DbType.Boolean, 1, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@IsOpenedInNewWindow", DbType.Boolean, actionStruct.IsOpenedInNewWindow ? 1 : 0, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Url", DbType.String, actionStruct.Url, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Icon", DbType.String, (actionStruct.ImageUrl != null) ? ((IConvertible)actionStruct.ImageUrl) : ((IConvertible)DBNull.Value), dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		PostUpdate(dbCommand, 20, actionStruct, "Entity", dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.ActionObjectCache, actionStruct.PartitionId, dbSessionWrapper);
		return actionStruct;
	}

	public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		ActionStruct actionStruct = metadataObjectStruct as ActionStruct;
		base.Delete((MetadataObjectStruct)actionStruct, dbSessionWrapper);
		DeleteInternal(actionStruct, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.ActionObjectCache | MetadataObjectConstants.CacheLineSelector.ActionParameterObjectCache | MetadataObjectConstants.CacheLineSelector.ActionRelationshipCache | MetadataObjectConstants.CacheLineSelector.ActionParameterRelationshipCache, actionStruct.PartitionId, dbSessionWrapper);
	}

	internal void DeleteInternal(ActionStruct actionStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (actionStruct == null)
		{
			throw new ArgumentNullException("actionStruct");
		}
		string text = null;
		PropertyStruct[] allProperties = GetAllProperties(actionStruct, null, merged: false, dbSessionWrapper);
		foreach (PropertyStruct propertyStruct in allProperties)
		{
			if (propertyStruct.Name.Equals("DefaultAction", StringComparison.OrdinalIgnoreCase))
			{
				text = propertyStruct.GetValue() as string;
				if (!string.IsNullOrEmpty(text))
				{
					text = text.Trim();
				}
				break;
			}
		}
		if (string.Equals(actionStruct.Name, text, StringComparison.CurrentCulture))
		{
			RemoveProperty(EntityAccessor.Value.GetMetadataObjectById(actionStruct.EntityId, actionStruct.PartitionId, dbSessionWrapper), "DefaultAction", null, dbSessionWrapper);
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteActionById", dbSessionWrapper);
		DeleteCommon(dbCommand, actionStruct);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		PostDelete(dbCommand, actionStruct, dbSessionWrapper);
	}

	public override MetadataObjectStruct MergeXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct entityStruct, string settingId, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (entityStruct == null)
		{
			throw new ArgumentNullException("entityStruct");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
		}
		MetadataObjectStruct metadataObjectStruct = ActionParser.MergeXml(xmlReader, parseContext, packageContents, delegate(string name)
		{
			ActionStruct[] actionsForEntity = GetActionsForEntity(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper);
			foreach (ActionStruct actionStruct in actionsForEntity)
			{
				if (actionStruct.Name.Equals(name))
				{
					return actionStruct;
				}
			}
			return (ActionStruct)null;
		}, delegate(ActionStruct actionStruct)
		{
			ReadResources(actionStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, sliced: false);
		}, (ActionStruct actionStruct) => (ActionParameterStruct)ActionParameterAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, actionStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper));
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
		return metadataObjectStruct;
	}

	public override MetadataObjectStruct ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct entityStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (entityStruct == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
		}
		CheckCreateAccess(entityStruct, dbSessionWrapper);
		MetadataObjectStruct metadataObjectStruct = ReadXmlInternal(xmlReader, parseContext, packageContents, entityStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.ActionRelationshipCache | MetadataObjectConstants.CacheLineSelector.ActionParameterRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
		return metadataObjectStruct;
	}

	internal override MetadataObjectStruct ReadXmlInternal(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct entityStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (entityStruct == null)
		{
			throw new ArgumentNullException("entityStruct");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
		}
		return ActionParser.ReadXml(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached, byte position, bool isOpenedInNewWindow, string url, string imageUrl)
		{
			ActionStruct actionStruct = CreateInternal(new ActionStruct(0u, name, isCached, 0, entityStruct.PartitionId, position, isOpenedInNewWindow, imageUrl, url, entityStruct.Id), entityStruct as EntityStruct, dbSessionWrapper);
			SaveLocalizedNameInternal(actionStruct, 0u, (displayName != null) ? displayName : name, null, dbSessionWrapper);
			return actionStruct;
		}, delegate(ActionStruct actionStruct)
		{
			ReadResources(actionStruct, xmlReader, parseContext, packageContents, null, dbSessionWrapper, sliced);
		}, (ActionStruct actionStruct) => (ActionParameterStruct)ActionParameterAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, actionStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced));
	}

	public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		ActionStruct actionStruct = metadataObjectStruct as ActionStruct;
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		if ((packageContents & PackageContents.InlineProxies) == PackageContents.InlineProxies && (packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_NoInlineProxiesWithoutModel"), "packageContents");
		}
		xmlWriter.WriteStartElement("Action", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			xmlWriter.WriteAttributeString("Position", actionStruct.Position.ToString(NumberFormatInfo.InvariantInfo));
			xmlWriter.WriteAttributeString("IsOpenedInNewWindow", actionStruct.IsOpenedInNewWindow.ToString().ToLowerInvariant());
			xmlWriter.WriteAttributeString("Url", actionStruct.Url);
			if (!string.IsNullOrEmpty(actionStruct.ImageUrl))
			{
				xmlWriter.WriteAttributeString("ImageUrl", actionStruct.ImageUrl);
			}
		}
		base.WriteXml(metadataObjectStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
		ActionParameterStruct[] actionParametersForAction = ActionParameterAccessor.Value.GetActionParametersForAction(actionStruct.Id, actionStruct.PartitionId, dbSessionWrapper);
		if (actionParametersForAction.Length > 0)
		{
			xmlWriter.WriteStartElement("ActionParameters");
			ActionParameterStruct[] array = actionParametersForAction;
			foreach (ActionParameterStruct metadataObjectStruct2 in array)
			{
				ActionParameterAccessor.Value.WriteXml(metadataObjectStruct2, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			}
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
	}

	protected internal override MetadataObjectStruct CreateStruct()
	{
		return new ActionStruct();
	}

	protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
	{
		base.FillStruct(metadataObjectStruct, reader);
		ActionStruct actionStruct = metadataObjectStruct as ActionStruct;
		actionStruct.Position = (byte)reader["Position"];
		actionStruct.IsOpenedInNewWindow = (bool)reader["IsOpenedInNewWindow"];
		actionStruct.Url = (string)reader["Url"];
		actionStruct.ImageUrl = ((reader["Icon"] == null || reader["Icon"] == DBNull.Value) ? null : ((string)reader["Icon"]));
		actionStruct.EntityId = Convert.ToUInt32((int)reader["EntityId"]);
	}

	protected override MetadataObjectStruct GetNearestIndividuallySecurableMetadataObjectAncestorForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (BdcAccessControlList.CameThroughRemoteAdminService)
		{
			metadataObjectStruct.ResolveParent(dbSessionWrapper);
		}
		ActionStruct actionStruct = metadataObjectStruct as ActionStruct;
		return EntityAccessor.Value.GetMetadataObjectById(actionStruct.EntityId, actionStruct.PartitionId, dbSessionWrapper);
	}
}
