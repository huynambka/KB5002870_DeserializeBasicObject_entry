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

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003864 RID: 14436
	internal class ActionAccessor : AccessControlledMetadataObjectAccessor
	{
		// Token: 0x060214DB RID: 136411 RVA: 0x00B8ECAC File Offset: 0x00B8CEAC
		protected ActionAccessor()
		{
		}

		// Token: 0x1700A85A RID: 43098
		// (get) Token: 0x060214DC RID: 136412 RVA: 0x00B8ECB4 File Offset: 0x00B8CEB4
		public static ActionAccessor Value
		{
			get
			{
				if (ActionAccessor.value == null)
				{
					lock (ActionAccessor.syncRoot)
					{
						if (ActionAccessor.value == null)
						{
							ActionAccessor.value = new ActionAccessor();
						}
					}
				}
				return ActionAccessor.value;
			}
		}

		// Token: 0x060214DD RID: 136413 RVA: 0x00B8ED0C File Offset: 0x00B8CF0C
		public ActionStruct[] GetActionsForEntity(uint entityId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			if (entityId == 0U)
			{
				throw new ArgumentOutOfRangeException("entityId");
			}
			ULS.SendTraceTag(962999093U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetActionsForEntity for Entity with Id {0}", new object[] { entityId });
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetActionsForEntityWithCount", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@EntityId", DbType.Int32, entityId, dbCommand);
			return this.CreateTStructs<ActionStruct>(dbSessionWrapper, dbCommand, true, partitionId);
		}

		// Token: 0x060214DE RID: 136414 RVA: 0x00B8ED9B File Offset: 0x00B8CF9B
		public override MetadataObjectStruct GetMetadataObjectById(uint actionId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			return base.GetMetadataObjectById<ActionStruct>(actionId, performErrorCheck, partitionId, "proc_ar_GetActionById", dbSessionWrapper);
		}

		// Token: 0x060214DF RID: 136415 RVA: 0x00B8EDB0 File Offset: 0x00B8CFB0
		public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct entityStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (entityStruct == null)
			{
				throw new ArgumentNullException("entityStruct");
			}
			base.CheckCreateAccess(entityStruct, dbSessionWrapper);
			MetadataObjectStruct metadataObjectStruct = this.CreateInternal(rawValues as ActionStruct, entityStruct as EntityStruct, dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.ActionRelationshipCache, rawValues.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x060214E0 RID: 136416 RVA: 0x00B8EDFC File Offset: 0x00B8CFFC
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
			this.CreateCommon(dbCommand, rawValues);
			DbObjectFactory.Value.CreateProviderDataParameter("@EntityId", DbType.Int32, entityStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Position", DbType.Byte, rawValues.Position, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@IsDisplayed", DbType.Boolean, 1, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@IsOpenedInNewWindow", DbType.Boolean, rawValues.IsOpenedInNewWindow ? 1 : 0, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Url", DbType.String, rawValues.Url, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Icon", DbType.String, (rawValues.ImageUrl != null) ? rawValues.ImageUrl : DBNull.Value, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			return (ActionStruct)this.PostCreate(dbCommand, 20, rawValues, entityStruct, dbSessionWrapper);
		}

		// Token: 0x060214E1 RID: 136417 RVA: 0x00B8EFA8 File Offset: 0x00B8D1A8
		public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			ActionStruct actionStruct = metadataObjectStruct as ActionStruct;
			base.Update(actionStruct, dbSessionWrapper);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateActionById", dbSessionWrapper);
			this.UpdateCommon(dbCommand, actionStruct);
			DbObjectFactory.Value.CreateProviderDataParameter("@Position", DbType.Byte, actionStruct.Position, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@IsDisplayed", DbType.Boolean, 1, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@IsOpenedInNewWindow", DbType.Boolean, actionStruct.IsOpenedInNewWindow ? 1 : 0, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Url", DbType.String, actionStruct.Url, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Icon", DbType.String, (actionStruct.ImageUrl != null) ? actionStruct.ImageUrl : DBNull.Value, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			this.PostUpdate(dbCommand, 20, actionStruct, "Entity", dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.ActionObjectCache, actionStruct.PartitionId, dbSessionWrapper);
			return actionStruct;
		}

		// Token: 0x060214E2 RID: 136418 RVA: 0x00B8F0B0 File Offset: 0x00B8D2B0
		public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			ActionStruct actionStruct = metadataObjectStruct as ActionStruct;
			base.Delete(actionStruct, dbSessionWrapper);
			this.DeleteInternal(actionStruct, dbSessionWrapper);
			base.InvalidateDistributedCache((MetadataObjectConstants.CacheLineSelector)((ulong)(-1073738752)), actionStruct.PartitionId, dbSessionWrapper);
		}

		// Token: 0x060214E3 RID: 136419 RVA: 0x00B8F0F8 File Offset: 0x00B8D2F8
		internal void DeleteInternal(ActionStruct actionStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (actionStruct == null)
			{
				throw new ArgumentNullException("actionStruct");
			}
			string text = null;
			PropertyStruct[] allProperties = base.GetAllProperties(actionStruct, null, false, dbSessionWrapper);
			int i = 0;
			while (i < allProperties.Length)
			{
				PropertyStruct propertyStruct = allProperties[i];
				if (propertyStruct.Name.Equals("DefaultAction", StringComparison.OrdinalIgnoreCase))
				{
					text = propertyStruct.GetValue() as string;
					if (!string.IsNullOrEmpty(text))
					{
						text = text.Trim();
						break;
					}
					break;
				}
				else
				{
					i++;
				}
			}
			if (string.Equals(actionStruct.Name, text, StringComparison.CurrentCulture))
			{
				base.RemoveProperty(EntityAccessor.Value.GetMetadataObjectById(actionStruct.EntityId, actionStruct.PartitionId, dbSessionWrapper), "DefaultAction", null, dbSessionWrapper);
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteActionById", dbSessionWrapper);
			this.DeleteCommon(dbCommand, actionStruct);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			this.PostDelete(dbCommand, actionStruct, dbSessionWrapper);
		}

		// Token: 0x060214E4 RID: 136420 RVA: 0x00B8F2A0 File Offset: 0x00B8D4A0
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
			MetadataObjectStruct metadataObjectStruct = ActionParser.MergeXml<ActionStruct, ActionParameterStruct>(xmlReader, parseContext, packageContents, delegate(string name)
			{
				foreach (ActionStruct actionStruct2 in this.GetActionsForEntity(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper))
				{
					if (actionStruct2.Name.Equals(name))
					{
						return actionStruct2;
					}
				}
				return null;
			}, delegate(ActionStruct actionStruct)
			{
				this.ReadResources(actionStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, false);
			}, (ActionStruct actionStruct) => (ActionParameterStruct)ActionParameterAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, actionStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper));
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x060214E5 RID: 136421 RVA: 0x00B8F3B0 File Offset: 0x00B8D5B0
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
			base.CheckCreateAccess(entityStruct, dbSessionWrapper);
			MetadataObjectStruct metadataObjectStruct = this.ReadXmlInternal(xmlReader, parseContext, packageContents, entityStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced);
			base.InvalidateDistributedCache((MetadataObjectConstants.CacheLineSelector)((ulong)(-1073741824)), metadataObjectStruct.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x060214E6 RID: 136422 RVA: 0x00B8F52C File Offset: 0x00B8D72C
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
			return ActionParser.ReadXml<ActionStruct, ActionParameterStruct>(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached, byte position, bool isOpenedInNewWindow, string url, string imageUrl)
			{
				ActionStruct actionStruct2 = this.CreateInternal(new ActionStruct(0U, name, isCached, 0, entityStruct.PartitionId, position, isOpenedInNewWindow, imageUrl, url, entityStruct.Id), entityStruct as EntityStruct, dbSessionWrapper);
				this.SaveLocalizedNameInternal(actionStruct2, 0U, (displayName != null) ? displayName : name, null, dbSessionWrapper);
				return actionStruct2;
			}, delegate(ActionStruct actionStruct)
			{
				this.ReadResources(actionStruct, xmlReader, parseContext, packageContents, null, dbSessionWrapper, sliced);
			}, (ActionStruct actionStruct) => (ActionParameterStruct)ActionParameterAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, actionStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced));
		}

		// Token: 0x060214E7 RID: 136423 RVA: 0x00B8F61C File Offset: 0x00B8D81C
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
				foreach (ActionParameterStruct actionParameterStruct in actionParametersForAction)
				{
					ActionParameterAccessor.Value.WriteXml(actionParameterStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
				}
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
		}

		// Token: 0x060214E8 RID: 136424 RVA: 0x00B8F76F File Offset: 0x00B8D96F
		protected internal override MetadataObjectStruct CreateStruct()
		{
			return new ActionStruct();
		}

		// Token: 0x060214E9 RID: 136425 RVA: 0x00B8F778 File Offset: 0x00B8D978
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

		// Token: 0x060214EA RID: 136426 RVA: 0x00B8F82C File Offset: 0x00B8DA2C
		protected override MetadataObjectStruct GetNearestIndividuallySecurableMetadataObjectAncestorForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (BdcAccessControlList.CameThroughRemoteAdminService)
			{
				metadataObjectStruct.ResolveParent(dbSessionWrapper);
			}
			ActionStruct actionStruct = metadataObjectStruct as ActionStruct;
			return EntityAccessor.Value.GetMetadataObjectById(actionStruct.EntityId, actionStruct.PartitionId, dbSessionWrapper);
		}

		// Token: 0x1700A85B RID: 43099
		// (get) Token: 0x060214EB RID: 136427 RVA: 0x00B8F865 File Offset: 0x00B8DA65
		protected internal override Type MetadataObjectType
		{
			get
			{
				return typeof(IAction);
			}
		}

		// Token: 0x0401AFB7 RID: 110519
		private static ActionAccessor value;

		// Token: 0x0401AFB8 RID: 110520
		private static object syncRoot = new object();
	}
}
