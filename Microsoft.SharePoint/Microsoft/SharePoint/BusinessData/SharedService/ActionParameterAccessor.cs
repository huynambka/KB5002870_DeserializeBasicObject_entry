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

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003865 RID: 14437
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class ActionParameterAccessor : AccessControlledMetadataObjectAccessor
	{
		// Token: 0x060214ED RID: 136429 RVA: 0x00B8F87D File Offset: 0x00B8DA7D
		protected ActionParameterAccessor()
		{
		}

		// Token: 0x1700A85C RID: 43100
		// (get) Token: 0x060214EE RID: 136430 RVA: 0x00B8F888 File Offset: 0x00B8DA88
		public static ActionParameterAccessor Value
		{
			get
			{
				if (ActionParameterAccessor.value == null)
				{
					lock (ActionParameterAccessor.syncRoot)
					{
						if (ActionParameterAccessor.value == null)
						{
							ActionParameterAccessor.value = new ActionParameterAccessor();
						}
					}
				}
				return ActionParameterAccessor.value;
			}
		}

		// Token: 0x060214EF RID: 136431 RVA: 0x00B8F8E0 File Offset: 0x00B8DAE0
		public ActionParameterStruct[] GetActionParametersForAction(uint actionId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			ULS.SendTraceTag(962999094U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetActionParametersForAction for Action with Id {0}", new object[] { actionId });
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetActionParametersForActionWithCount", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@ActionId", DbType.Int32, actionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			return this.CreateTStructs<ActionParameterStruct>(dbSessionWrapper, dbCommand, true, partitionId);
		}

		// Token: 0x060214F0 RID: 136432 RVA: 0x00B8F961 File Offset: 0x00B8DB61
		public override MetadataObjectStruct GetMetadataObjectById(uint actionParameterId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			return base.GetMetadataObjectById<ActionParameterStruct>(actionParameterId, performErrorCheck, partitionId, "proc_ar_GetActionParameterById", dbSessionWrapper);
		}

		// Token: 0x060214F1 RID: 136433 RVA: 0x00B8F974 File Offset: 0x00B8DB74
		public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct actionStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (actionStruct == null)
			{
				throw new ArgumentNullException("actionStruct");
			}
			base.CheckCreateAccess(actionStruct, dbSessionWrapper);
			MetadataObjectStruct metadataObjectStruct = this.CreateInternal(rawValues as ActionParameterStruct, actionStruct as ActionStruct, dbSessionWrapper);
			base.InvalidateDistributedCache((MetadataObjectConstants.CacheLineSelector)((ulong)int.MinValue), rawValues.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x060214F2 RID: 136434 RVA: 0x00B8F9C0 File Offset: 0x00B8DBC0
		private ActionParameterStruct CreateInternal(ActionParameterStruct rawValues, ActionStruct actionStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (actionStruct == null)
			{
				throw new ArgumentNullException("actionStruct");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateActionParameter", dbSessionWrapper);
			this.CreateCommon(dbCommand, rawValues);
			DbObjectFactory.Value.CreateProviderDataParameter("@ActionId", DbType.Int32, actionStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Index", DbType.Int32, rawValues.Index, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			return (ActionParameterStruct)this.PostCreate(dbCommand, 20, rawValues, actionStruct, dbSessionWrapper);
		}

		// Token: 0x060214F3 RID: 136435 RVA: 0x00B8FA48 File Offset: 0x00B8DC48
		public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			ActionParameterStruct actionParameterStruct = metadataObjectStruct as ActionParameterStruct;
			base.Update(actionParameterStruct, dbSessionWrapper);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateActionParameterById", dbSessionWrapper);
			this.UpdateCommon(dbCommand, actionParameterStruct);
			DbObjectFactory.Value.CreateProviderDataParameter("@Index", DbType.Byte, actionParameterStruct.Index, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			this.PostUpdate(dbCommand, 20, actionParameterStruct, "Action", dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.ActionParameterObjectCache, actionParameterStruct.PartitionId, dbSessionWrapper);
			return actionParameterStruct;
		}

		// Token: 0x060214F4 RID: 136436 RVA: 0x00B8FAD4 File Offset: 0x00B8DCD4
		public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			ActionParameterStruct actionParameterStruct = metadataObjectStruct as ActionParameterStruct;
			base.Delete(actionParameterStruct, dbSessionWrapper);
			this.DeleteInternal(actionParameterStruct, dbSessionWrapper);
			base.InvalidateDistributedCache((MetadataObjectConstants.CacheLineSelector)((ulong)(-2147481600)), actionParameterStruct.PartitionId, dbSessionWrapper);
		}

		// Token: 0x060214F5 RID: 136437 RVA: 0x00B8FB1C File Offset: 0x00B8DD1C
		internal void DeleteInternal(ActionParameterStruct actionParameterStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (actionParameterStruct == null)
			{
				throw new ArgumentNullException("actionParameterStruct");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteActionParameterById", dbSessionWrapper);
			this.DeleteCommon(dbCommand, actionParameterStruct);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			this.PostDelete(dbCommand, actionParameterStruct, dbSessionWrapper);
		}

		// Token: 0x060214F6 RID: 136438 RVA: 0x00B8FBF4 File Offset: 0x00B8DDF4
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
			MetadataObjectStruct metadataObjectStruct = ActionParameterParser.MergeXml<ActionParameterStruct>(xmlReader, parseContext, packageContents, delegate(string name)
			{
				foreach (ActionParameterStruct actionParameterStruct2 in this.GetActionParametersForAction(actionStruct.Id, actionStruct.PartitionId, dbSessionWrapper))
				{
					if (actionParameterStruct2.Name.Equals(name))
					{
						return actionParameterStruct2;
					}
				}
				return null;
			}, delegate(ActionParameterStruct actionParameterStruct)
			{
				this.ReadResources(actionParameterStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, false);
			});
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x060214F7 RID: 136439 RVA: 0x00B8FCE8 File Offset: 0x00B8DEE8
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
			base.CheckCreateAccess(actionStruct, dbSessionWrapper);
			MetadataObjectStruct metadataObjectStruct = this.ReadXmlInternal(xmlReader, parseContext, packageContents, actionStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced);
			base.InvalidateDistributedCache((MetadataObjectConstants.CacheLineSelector)((ulong)int.MinValue), metadataObjectStruct.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x060214F8 RID: 136440 RVA: 0x00B8FE14 File Offset: 0x00B8E014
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
			return ActionParameterParser.ReadXml<ActionParameterStruct>(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached, byte index)
			{
				ActionParameterStruct actionParameterStruct2 = this.CreateInternal(new ActionParameterStruct(0U, name, isCached, 0, actionStruct.PartitionId, index, actionStruct.Id), actionStruct as ActionStruct, dbSessionWrapper);
				this.SaveLocalizedNameInternal(actionParameterStruct2, 0U, (displayName != null) ? displayName : name, null, dbSessionWrapper);
				return actionParameterStruct2;
			}, delegate(ActionParameterStruct actionParameterStruct)
			{
				this.ReadResources(actionParameterStruct, xmlReader, parseContext, packageContents, null, dbSessionWrapper, sliced);
			}, (ActionParameterStruct actionParameterStruct) => actionParameterStruct);
		}

		// Token: 0x060214F9 RID: 136441 RVA: 0x00B8FF08 File Offset: 0x00B8E108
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

		// Token: 0x060214FA RID: 136442 RVA: 0x00B8FFAC File Offset: 0x00B8E1AC
		protected internal override MetadataObjectStruct CreateStruct()
		{
			return new ActionParameterStruct();
		}

		// Token: 0x060214FB RID: 136443 RVA: 0x00B8FFB4 File Offset: 0x00B8E1B4
		protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
		{
			base.FillStruct(metadataObjectStruct, reader);
			ActionParameterStruct actionParameterStruct = metadataObjectStruct as ActionParameterStruct;
			actionParameterStruct.Index = (byte)reader["Index"];
			actionParameterStruct.ActionId = Convert.ToUInt32((int)reader["ActionId"]);
		}

		// Token: 0x060214FC RID: 136444 RVA: 0x00B90004 File Offset: 0x00B8E204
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

		// Token: 0x1700A85D RID: 43101
		// (get) Token: 0x060214FD RID: 136445 RVA: 0x00B9005A File Offset: 0x00B8E25A
		protected internal override Type MetadataObjectType
		{
			get
			{
				return typeof(IActionParameter);
			}
		}

		// Token: 0x0401AFB9 RID: 110521
		private static ActionParameterAccessor value;

		// Token: 0x0401AFBA RID: 110522
		private static object syncRoot = new object();
	}
}
