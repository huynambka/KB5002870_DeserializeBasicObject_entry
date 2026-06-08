using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003888 RID: 14472
	internal class LobSystemInstanceAccessor : AccessControlledMetadataObjectAccessor
	{
		// Token: 0x060217A6 RID: 137126 RVA: 0x00BA8DA8 File Offset: 0x00BA6FA8
		protected LobSystemInstanceAccessor()
		{
		}

		// Token: 0x1700A892 RID: 43154
		// (get) Token: 0x060217A7 RID: 137127 RVA: 0x00BA8DB0 File Offset: 0x00BA6FB0
		public static LobSystemInstanceAccessor Value
		{
			get
			{
				if (LobSystemInstanceAccessor.value == null)
				{
					lock (LobSystemInstanceAccessor.syncRoot)
					{
						if (LobSystemInstanceAccessor.value == null)
						{
							LobSystemInstanceAccessor.value = new LobSystemInstanceAccessor();
						}
					}
				}
				return LobSystemInstanceAccessor.value;
			}
		}

		// Token: 0x060217A8 RID: 137128 RVA: 0x00BA8E08 File Offset: 0x00BA7008
		public LobSystemInstanceStruct[] GetLobSystemInstancesForLobSystem(uint lobSystemId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			ULS.SendTraceTag(962999670U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetLobSystemInstancesForLobSystem for System with Id {0}", new object[] { lobSystemId });
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetSystemInstancesForSystemWithCount", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@SystemId", DbType.Int32, lobSystemId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			LobSystemInstanceStruct[] array = this.CreateTStructs<LobSystemInstanceStruct>(dbSessionWrapper, dbCommand, true, partitionId);
			if (BdcAccessControlList.CameThroughRemoteAdminService)
			{
				List<LobSystemInstanceStruct> list = new List<LobSystemInstanceStruct>();
				foreach (LobSystemInstanceStruct lobSystemInstanceStruct in array)
				{
					if (LobSystemInstanceAccessor.Value.GetAccessControlList(lobSystemInstanceStruct, dbSessionWrapper).AccessCheck(BdcRights.Edit))
					{
						list.Add(lobSystemInstanceStruct);
					}
				}
				return list.ToArray();
			}
			return array;
		}

		// Token: 0x060217A9 RID: 137129 RVA: 0x00BA8EDA File Offset: 0x00BA70DA
		public override MetadataObjectStruct GetMetadataObjectById(uint lobSystemInstanceId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			return base.GetMetadataObjectById<LobSystemInstanceStruct>(lobSystemInstanceId, performErrorCheck, partitionId, "proc_ar_GetSystemInstanceById", dbSessionWrapper);
		}

		// Token: 0x060217AA RID: 137130 RVA: 0x00BA8EEC File Offset: 0x00BA70EC
		public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct lobSystemStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (lobSystemStruct == null)
			{
				throw new ArgumentNullException("lobSystemStruct");
			}
			base.CheckCreateAccess(lobSystemStruct, dbSessionWrapper);
			MetadataObjectStruct metadataObjectStruct = this.CreateInternal(rawValues as LobSystemInstanceStruct, lobSystemStruct as LobSystemStruct, dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.LobSystemInstanceRelationshipCache, rawValues.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x060217AB RID: 137131 RVA: 0x00BA8F38 File Offset: 0x00BA7138
		private LobSystemInstanceStruct CreateInternal(LobSystemInstanceStruct rawValues, LobSystemStruct lobSystemStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (lobSystemStruct == null)
			{
				throw new ArgumentNullException("lobSystemStruct");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateSystemInstance", dbSessionWrapper);
			this.CreateCommon(dbCommand, rawValues);
			DbObjectFactory.Value.CreateProviderDataParameter("@SystemId", DbType.Int32, lobSystemStruct.Id, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			return (LobSystemInstanceStruct)this.PostCreate(dbCommand, 300, rawValues, lobSystemStruct, dbSessionWrapper);
		}

		// Token: 0x060217AC RID: 137132 RVA: 0x00BA8FA8 File Offset: 0x00BA71A8
		public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			LobSystemInstanceStruct lobSystemInstanceStruct = metadataObjectStruct as LobSystemInstanceStruct;
			base.Update(lobSystemInstanceStruct, dbSessionWrapper);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateSystemInstanceById", dbSessionWrapper);
			this.UpdateCommon(dbCommand, lobSystemInstanceStruct);
			DbObjectFactory.Value.CreateProviderDataParameter("@SystemId", DbType.Int32, lobSystemInstanceStruct.LobSystemId, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			this.PostUpdate(dbCommand, 300, lobSystemInstanceStruct, "LobSystem", dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.LobSystemInstanceObjectCache, lobSystemInstanceStruct.PartitionId, dbSessionWrapper);
			return lobSystemInstanceStruct;
		}

		// Token: 0x060217AD RID: 137133 RVA: 0x00BA9034 File Offset: 0x00BA7234
		public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			LobSystemInstanceStruct lobSystemInstanceStruct = metadataObjectStruct as LobSystemInstanceStruct;
			base.Delete(lobSystemInstanceStruct, dbSessionWrapper);
			this.DeleteInternal(lobSystemInstanceStruct, dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.LobSystemInstanceObjectCache | MetadataObjectConstants.CacheLineSelector.LobSystemInstanceRelationshipCache, lobSystemInstanceStruct.PartitionId, dbSessionWrapper);
		}

		// Token: 0x060217AE RID: 137134 RVA: 0x00BA907C File Offset: 0x00BA727C
		internal void DeleteInternal(LobSystemInstanceStruct lobSystemInstanceStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (lobSystemInstanceStruct == null)
			{
				throw new ArgumentNullException("lobSystemInstanceStruct");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteSystemInstanceById", dbSessionWrapper);
			this.DeleteCommon(dbCommand, lobSystemInstanceStruct);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			this.PostDelete(dbCommand, lobSystemInstanceStruct, dbSessionWrapper);
		}

		// Token: 0x060217AF RID: 137135 RVA: 0x00BA9154 File Offset: 0x00BA7354
		public override MetadataObjectStruct MergeXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct lobSystemStruct, string settingId, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (lobSystemStruct == null)
			{
				throw new ArgumentNullException("lobSystemStruct");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
			}
			MetadataObjectStruct metadataObjectStruct = LobSystemInstanceParser.MergeXml<LobSystemInstanceStruct>(xmlReader, parseContext, packageContents, delegate(string name)
			{
				foreach (LobSystemInstanceStruct lobSystemInstanceStruct2 in this.GetLobSystemInstancesForLobSystem(lobSystemStruct.Id, lobSystemStruct.PartitionId, dbSessionWrapper))
				{
					if (lobSystemInstanceStruct2.Name.Equals(name))
					{
						return lobSystemInstanceStruct2;
					}
				}
				return null;
			}, delegate(LobSystemInstanceStruct lobSystemInstanceStruct)
			{
				this.ReadResources(lobSystemInstanceStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, false);
			});
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x060217B0 RID: 137136 RVA: 0x00BA9248 File Offset: 0x00BA7448
		public override MetadataObjectStruct ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct lobSystemStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (lobSystemStruct == null)
			{
				throw new ArgumentNullException("lobSystemStruct");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			base.CheckCreateAccess(lobSystemStruct, dbSessionWrapper);
			MetadataObjectStruct metadataObjectStruct = this.ReadXmlInternal(xmlReader, parseContext, packageContents, lobSystemStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.LobSystemInstanceRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x060217B1 RID: 137137 RVA: 0x00BA9370 File Offset: 0x00BA7570
		internal override MetadataObjectStruct ReadXmlInternal(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct lobSystemStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (lobSystemStruct == null)
			{
				throw new ArgumentNullException("lobSystemStruct");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			return LobSystemInstanceParser.ReadXml<LobSystemInstanceStruct>(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached)
			{
				LobSystemInstanceStruct lobSystemInstanceStruct2 = this.CreateInternal(new LobSystemInstanceStruct(0U, name, isCached, 0, lobSystemStruct.Id, lobSystemStruct.PartitionId), lobSystemStruct as LobSystemStruct, dbSessionWrapper);
				this.SaveLocalizedNameInternal(lobSystemInstanceStruct2, 0U, (displayName != null) ? displayName : name, null, dbSessionWrapper);
				return lobSystemInstanceStruct2;
			}, delegate(LobSystemInstanceStruct lobSystemInstanceStruct)
			{
				this.ReadResources(lobSystemInstanceStruct, xmlReader, parseContext, packageContents, null, dbSessionWrapper, sliced);
			});
		}

		// Token: 0x060217B2 RID: 137138 RVA: 0x00BA9444 File Offset: 0x00BA7644
		public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			if (xmlWriter == null)
			{
				throw new ArgumentNullException("xmlWriter");
			}
			if ((packageContents & PackageContents.InlineProxies) == PackageContents.InlineProxies && (packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_NoInlineProxiesWithoutModel"), "packageContents");
			}
			xmlWriter.WriteStartElement("LobSystemInstance", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
			base.WriteXml(metadataObjectStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			xmlWriter.WriteEndElement();
		}

		// Token: 0x060217B3 RID: 137139 RVA: 0x00BA94BD File Offset: 0x00BA76BD
		protected internal override MetadataObjectStruct CreateStruct()
		{
			return new LobSystemInstanceStruct();
		}

		// Token: 0x060217B4 RID: 137140 RVA: 0x00BA94C4 File Offset: 0x00BA76C4
		protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
		{
			LobSystemInstanceStruct lobSystemInstanceStruct = metadataObjectStruct as LobSystemInstanceStruct;
			base.FillStruct(metadataObjectStruct, reader);
			lobSystemInstanceStruct.LobSystemId = Convert.ToUInt32((int)reader["SystemId"], CultureInfo.InvariantCulture);
		}

		// Token: 0x060217B5 RID: 137141 RVA: 0x00BA9508 File Offset: 0x00BA7708
		protected override MetadataObjectStruct GetNearestIndividuallySecurableMetadataObjectAncestorForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (BdcAccessControlList.CameThroughRemoteAdminService)
			{
				metadataObjectStruct.ResolveParent(dbSessionWrapper);
			}
			LobSystemInstanceStruct lobSystemInstanceStruct = metadataObjectStruct as LobSystemInstanceStruct;
			return LobSystemAccessor.Value.GetMetadataObjectById(lobSystemInstanceStruct.LobSystemId, lobSystemInstanceStruct.PartitionId, dbSessionWrapper);
		}

		// Token: 0x1700A893 RID: 43155
		// (get) Token: 0x060217B6 RID: 137142 RVA: 0x00BA9541 File Offset: 0x00BA7741
		protected internal override Type MetadataObjectType
		{
			get
			{
				return typeof(ILobSystemInstance);
			}
		}

		// Token: 0x0401B038 RID: 110648
		private static LobSystemInstanceAccessor value;

		// Token: 0x0401B039 RID: 110649
		private static object syncRoot = new object();
	}
}
