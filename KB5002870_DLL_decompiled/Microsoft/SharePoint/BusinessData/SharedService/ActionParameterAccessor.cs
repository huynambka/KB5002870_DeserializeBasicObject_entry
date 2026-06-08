using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class ActionParameterAccessor : AccessControlledMetadataObjectAccessor
{
	private static ActionParameterAccessor value;

	private static object syncRoot = new object();

	public static ActionParameterAccessor Value
	{
		get
		{
			if (value == null)
			{
				lock (syncRoot)
				{
					if (value == null)
					{
						value = new ActionParameterAccessor();
					}
				}
			}
			return value;
		}
	}

	protected internal override Type MetadataObjectType => typeof(IActionParameter);

	protected ActionParameterAccessor()
	{
	}

	public ActionParameterStruct[] GetActionParametersForAction(uint actionId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		ULS.SendTraceTag(962999094u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetActionParametersForAction for Action with Id {0}", actionId);
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetActionParametersForActionWithCount", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@ActionId", DbType.Int32, actionId, cmd);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		return CreateTStructs<ActionParameterStruct>(dbSessionWrapper, cmd, withCount: true, partitionId);
	}

	public override MetadataObjectStruct GetMetadataObjectById(uint actionParameterId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		return GetMetadataObjectById<ActionParameterStruct>(actionParameterId, performErrorCheck, partitionId, "proc_ar_GetActionParameterById", dbSessionWrapper);
	}

	public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct actionStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (actionStruct == null)
		{
			throw new ArgumentNullException("actionStruct");
		}
		CheckCreateAccess(actionStruct, dbSessionWrapper);
		MetadataObjectStruct result = CreateInternal(rawValues as ActionParameterStruct, actionStruct as ActionStruct, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.ActionParameterRelationshipCache, rawValues.PartitionId, dbSessionWrapper);
		return result;
	}

	private ActionParameterStruct CreateInternal(ActionParameterStruct rawValues, ActionStruct actionStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (actionStruct == null)
		{
			throw new ArgumentNullException("actionStruct");
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateActionParameter", dbSessionWrapper);
		CreateCommon(dbCommand, rawValues);
		DbObjectFactory.Value.CreateProviderDataParameter("@ActionId", DbType.Int32, actionStruct.Id, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@Index", DbType.Int32, rawValues.Index, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		return (ActionParameterStruct)PostCreate(dbCommand, 20, rawValues, actionStruct, dbSessionWrapper);
	}

	public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		ActionParameterStruct actionParameterStruct = metadataObjectStruct as ActionParameterStruct;
		base.Update((MetadataObjectStruct)actionParameterStruct, dbSessionWrapper);
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateActionParameterById", dbSessionWrapper);
		UpdateCommon(dbCommand, actionParameterStruct);
		DbObjectFactory.Value.CreateProviderDataParameter("@Index", DbType.Byte, actionParameterStruct.Index, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		PostUpdate(dbCommand, 20, actionParameterStruct, "Action", dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.ActionParameterObjectCache, actionParameterStruct.PartitionId, dbSessionWrapper);
		return actionParameterStruct;
	}

	public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		ActionParameterStruct actionParameterStruct = metadataObjectStruct as ActionParameterStruct;
		base.Delete((MetadataObjectStruct)actionParameterStruct, dbSessionWrapper);
		DeleteInternal(actionParameterStruct, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.ActionParameterObjectCache | MetadataObjectConstants.CacheLineSelector.ActionParameterRelationshipCache, actionParameterStruct.PartitionId, dbSessionWrapper);
	}

	internal void DeleteInternal(ActionParameterStruct actionParameterStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (actionParameterStruct == null)
		{
			throw new ArgumentNullException("actionParameterStruct");
		}
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteActionParameterById", dbSessionWrapper);
		DeleteCommon(dbCommand, actionParameterStruct);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		PostDelete(dbCommand, actionParameterStruct, dbSessionWrapper);
	}

	public override MetadataObjectStruct MergeXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct actionStruct, string settingId, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (actionStruct == null)
		{
			throw new ArgumentNullException("actionStruct");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
		}
		MetadataObjectStruct metadataObjectStruct = ActionParameterParser.MergeXml(xmlReader, parseContext, packageContents, delegate(string name)
		{
			ActionParameterStruct[] actionParametersForAction = GetActionParametersForAction(actionStruct.Id, actionStruct.PartitionId, dbSessionWrapper);
			foreach (ActionParameterStruct actionParameterStruct in actionParametersForAction)
			{
				if (actionParameterStruct.Name.Equals(name))
				{
					return actionParameterStruct;
				}
			}
			return (ActionParameterStruct)null;
		}, delegate(ActionParameterStruct actionParameterStruct)
		{
			ReadResources(actionParameterStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, sliced: false);
		});
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
		return metadataObjectStruct;
	}

	public override MetadataObjectStruct ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct actionStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (actionStruct == null)
		{
			throw new ArgumentNullException("actionStruct");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
		}
		CheckCreateAccess(actionStruct, dbSessionWrapper);
		MetadataObjectStruct metadataObjectStruct = ReadXmlInternal(xmlReader, parseContext, packageContents, actionStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.ActionParameterRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
		return metadataObjectStruct;
	}

	internal override MetadataObjectStruct ReadXmlInternal(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct actionStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (actionStruct == null)
		{
			throw new ArgumentNullException("actionStruct");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
		}
		return ActionParameterParser.ReadXml(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached, byte index)
		{
			ActionParameterStruct actionParameterStruct = CreateInternal(new ActionParameterStruct(0u, name, isCached, 0, actionStruct.PartitionId, index, actionStruct.Id), actionStruct as ActionStruct, dbSessionWrapper);
			SaveLocalizedNameInternal(actionParameterStruct, 0u, (displayName != null) ? displayName : name, null, dbSessionWrapper);
			return actionParameterStruct;
		}, delegate(ActionParameterStruct actionParameterStruct)
		{
			ReadResources(actionParameterStruct, xmlReader, parseContext, packageContents, null, dbSessionWrapper, sliced);
		}, (ActionParameterStruct actionParameterStruct) => actionParameterStruct);
	}

	public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		ActionParameterStruct actionParameterStruct = metadataObjectStruct as ActionParameterStruct;
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		if ((packageContents & PackageContents.InlineProxies) == PackageContents.InlineProxies && (packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_NoInlineProxiesWithoutModel"), "packageContents");
		}
		xmlWriter.WriteStartElement("ActionParameter", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			xmlWriter.WriteAttributeString("Index", actionParameterStruct.Index.ToString(NumberFormatInfo.InvariantInfo));
		}
		base.WriteXml(metadataObjectStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
		xmlWriter.WriteEndElement();
	}

	protected internal override MetadataObjectStruct CreateStruct()
	{
		return new ActionParameterStruct();
	}

	protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
	{
		base.FillStruct(metadataObjectStruct, reader);
		ActionParameterStruct actionParameterStruct = metadataObjectStruct as ActionParameterStruct;
		actionParameterStruct.Index = (byte)reader["Index"];
		actionParameterStruct.ActionId = Convert.ToUInt32((int)reader["ActionId"]);
	}

	protected override MetadataObjectStruct GetNearestIndividuallySecurableMetadataObjectAncestorForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (BdcAccessControlList.CameThroughRemoteAdminService)
		{
			metadataObjectStruct.ResolveParent(dbSessionWrapper);
		}
		ActionParameterStruct actionParameterStruct = metadataObjectStruct as ActionParameterStruct;
		ActionStruct actionStruct = (ActionStruct)ActionAccessor.Value.GetMetadataObjectById(actionParameterStruct.ActionId, actionParameterStruct.PartitionId, dbSessionWrapper);
		return EntityAccessor.Value.GetMetadataObjectById(actionStruct.EntityId, actionStruct.PartitionId, dbSessionWrapper);
	}
}
