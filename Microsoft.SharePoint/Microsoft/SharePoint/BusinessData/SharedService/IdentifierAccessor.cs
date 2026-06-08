using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003885 RID: 14469
	internal class IdentifierAccessor : AccessControlledMetadataObjectAccessor
	{
		// Token: 0x06021771 RID: 137073 RVA: 0x00BA6589 File Offset: 0x00BA4789
		protected IdentifierAccessor()
		{
		}

		// Token: 0x1700A88E RID: 43150
		// (get) Token: 0x06021772 RID: 137074 RVA: 0x00BA6594 File Offset: 0x00BA4794
		public static IdentifierAccessor Value
		{
			get
			{
				if (IdentifierAccessor.value == null)
				{
					lock (IdentifierAccessor.syncRoot)
					{
						if (IdentifierAccessor.value == null)
						{
							IdentifierAccessor.value = new IdentifierAccessor();
						}
					}
				}
				return IdentifierAccessor.value;
			}
		}

		// Token: 0x06021773 RID: 137075 RVA: 0x00BA65EC File Offset: 0x00BA47EC
		public IdentifierStruct[] GetIdentifiersForEntity(uint entityId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			ULS.SendTraceTag(962999656U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetIdentifiersForEntity for Entity with Id " + entityId);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetIdentifiersForEntityWithCount", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@EntityId", DbType.Int32, entityId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			return this.CreateTStructs<IdentifierStruct>(dbSessionWrapper, dbCommand, true, partitionId);
		}

		// Token: 0x06021774 RID: 137076 RVA: 0x00BA6667 File Offset: 0x00BA4867
		public override MetadataObjectStruct GetMetadataObjectById(uint identifierId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			return base.GetMetadataObjectById<IdentifierStruct>(identifierId, performErrorCheck, partitionId, "proc_ar_GetIdentifierById", dbSessionWrapper);
		}

		// Token: 0x06021775 RID: 137077 RVA: 0x00BA667C File Offset: 0x00BA487C
		public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct entityStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (entityStruct == null)
			{
				throw new ArgumentNullException("entityStruct");
			}
			base.CheckCreateAccess(entityStruct, dbSessionWrapper);
			MetadataObjectStruct metadataObjectStruct = this.CreateInternal(rawValues as IdentifierStruct, entityStruct as EntityStruct, dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.IdentifierRelationshipCache, rawValues.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x06021776 RID: 137078 RVA: 0x00BA66C8 File Offset: 0x00BA48C8
		private IdentifierStruct CreateInternal(IdentifierStruct rawValues, EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (entityStruct == null)
			{
				throw new ArgumentNullException("entityStruct");
			}
			if (string.IsNullOrEmpty(rawValues.TypeName))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_BadTypeName"), "rawValues.TypeName");
			}
			if (rawValues.TypeName.Length > 255)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_TypeNameTooLong"), "rawValues.TypeName");
			}
			try
			{
				Type type = Type.GetType(rawValues.TypeName, false);
				if (!(type == typeof(short)) && !(type == typeof(int)) && !(type == typeof(long)) && !(type == typeof(ushort)) && !(type == typeof(uint)) && !(type == typeof(ulong)) && !(type == typeof(string)) && !(type == typeof(bool)) && !(type == typeof(DateTime)) && !(type == typeof(float)) && !(type == typeof(double)) && !(type == typeof(decimal)) && !(type == typeof(char)) && !(type == typeof(byte)) && !(type == typeof(sbyte)) && !(type == typeof(Guid)) && !(type == typeof(TimeSpan)))
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_PrimitivesOnly"), new object[] { rawValues.TypeName }), "rawValues.TypeName");
				}
				rawValues.TypeName = type.FullName;
			}
			catch (TypeLoadException ex)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_TypeLoad"), "rawValues.TypeName", ex);
			}
			catch (FileNotFoundException ex2)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_TypeFileNotFound"), "rawValues.TypeName", ex2);
			}
			catch (FileLoadException ex3)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_TypeFileLoad"), "rawValues.TypeName", ex3);
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateIdentifier", dbSessionWrapper);
			this.CreateCommon(dbCommand, rawValues);
			DbObjectFactory.Value.CreateProviderDataParameter("@EntityId", DbType.Int32, entityStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@TypeName", DbType.String, rawValues.TypeName, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			return (IdentifierStruct)this.PostCreate(dbCommand, 20, rawValues, entityStruct, dbSessionWrapper);
		}

		// Token: 0x06021777 RID: 137079 RVA: 0x00BA69F0 File Offset: 0x00BA4BF0
		public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			IdentifierStruct identifierStruct = metadataObjectStruct as IdentifierStruct;
			base.Update(identifierStruct, dbSessionWrapper);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateIdentifierById", dbSessionWrapper);
			this.UpdateCommon(dbCommand, identifierStruct);
			DbObjectFactory.Value.CreateProviderDataParameter("@TypeName", DbType.String, identifierStruct.TypeName, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			this.PostUpdate(dbCommand, 20, identifierStruct, "Entity", dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.IdentifierObjectCache, identifierStruct.PartitionId, dbSessionWrapper);
			return identifierStruct;
		}

		// Token: 0x06021778 RID: 137080 RVA: 0x00BA6A78 File Offset: 0x00BA4C78
		public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			IdentifierStruct identifierStruct = metadataObjectStruct as IdentifierStruct;
			base.Delete(identifierStruct, dbSessionWrapper);
			this.DeleteInternal(identifierStruct, false, dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.IdentifierObjectCache | MetadataObjectConstants.CacheLineSelector.IdentifierRelationshipCache, identifierStruct.PartitionId, dbSessionWrapper);
		}

		// Token: 0x06021779 RID: 137081 RVA: 0x00BA6AC0 File Offset: 0x00BA4CC0
		internal void DeleteInternal(IdentifierStruct identifierStruct, bool allowDeleteOnActiveEntity, DbSessionWrapper dbSessionWrapper)
		{
			if (identifierStruct == null)
			{
				throw new ArgumentNullException("identifierStruct");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteIdentifierById", dbSessionWrapper);
			this.DeleteCommon(dbCommand, identifierStruct);
			DbObjectFactory.Value.CreateProviderDataParameter("@DeleteActiveReferences", DbType.Boolean, allowDeleteOnActiveEntity, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			this.PostDelete(dbCommand, identifierStruct, dbSessionWrapper);
		}

		// Token: 0x0602177A RID: 137082 RVA: 0x00BA6BB0 File Offset: 0x00BA4DB0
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
			MetadataObjectStruct metadataObjectStruct = IdentifierParser.MergeXml<IdentifierStruct>(xmlReader, parseContext, packageContents, delegate(string name)
			{
				foreach (IdentifierStruct identifierStruct2 in this.GetIdentifiersForEntity(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper))
				{
					if (identifierStruct2.Name.Equals(name))
					{
						return identifierStruct2;
					}
				}
				return null;
			}, delegate(IdentifierStruct identifierStruct)
			{
				this.ReadResources(identifierStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, false);
			});
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x0602177B RID: 137083 RVA: 0x00BA6CA4 File Offset: 0x00BA4EA4
		public override MetadataObjectStruct ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct entityStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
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
			base.CheckCreateAccess(entityStruct, dbSessionWrapper);
			MetadataObjectStruct metadataObjectStruct = this.ReadXmlInternal(xmlReader, parseContext, packageContents, entityStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.IdentifierRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x0602177C RID: 137084 RVA: 0x00BA6DD0 File Offset: 0x00BA4FD0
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
			return IdentifierParser.ReadXml<IdentifierStruct>(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached, string typeName)
			{
				IdentifierStruct identifierStruct2 = this.CreateInternal(new IdentifierStruct(0U, name, isCached, 0, typeName, 0, entityStruct.Id, entityStruct.PartitionId), entityStruct as EntityStruct, dbSessionWrapper);
				this.SaveLocalizedNameInternal(identifierStruct2, 0U, (displayName != null) ? displayName : name, null, dbSessionWrapper);
				return identifierStruct2;
			}, delegate(IdentifierStruct identifierStruct)
			{
				this.ReadResources(identifierStruct, xmlReader, parseContext, packageContents, null, dbSessionWrapper, sliced);
			});
		}

		// Token: 0x0602177D RID: 137085 RVA: 0x00BA6EA4 File Offset: 0x00BA50A4
		public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			IdentifierStruct identifierStruct = metadataObjectStruct as IdentifierStruct;
			if (xmlWriter == null)
			{
				throw new ArgumentNullException("xmlWriter");
			}
			if ((packageContents & PackageContents.InlineProxies) == PackageContents.InlineProxies && (packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_NoInlineProxiesWithoutModel"), "packageContents");
			}
			xmlWriter.WriteStartElement("Identifier", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				Type type = Type.GetType(identifierStruct.TypeName, true);
				xmlWriter.WriteAttributeString("TypeName", Util.IsPrimitive(type) ? type.FullName : type.AssemblyQualifiedName);
			}
			base.WriteXml(metadataObjectStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			xmlWriter.WriteEndElement();
		}

		// Token: 0x0602177E RID: 137086 RVA: 0x00BA6F58 File Offset: 0x00BA5158
		protected internal override MetadataObjectStruct CreateStruct()
		{
			return new IdentifierStruct();
		}

		// Token: 0x0602177F RID: 137087 RVA: 0x00BA6F60 File Offset: 0x00BA5160
		protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
		{
			base.FillStruct(metadataObjectStruct, reader);
			IdentifierStruct identifierStruct = metadataObjectStruct as IdentifierStruct;
			identifierStruct.TypeName = (string)reader["TypeName"];
			identifierStruct.EntityId = Convert.ToUInt32((int)reader["EntityId"]);
			identifierStruct.OrdinalNumber = (byte)reader["OrdinalNumber"];
		}

		// Token: 0x06021780 RID: 137088 RVA: 0x00BA6FC4 File Offset: 0x00BA51C4
		protected override MetadataObjectStruct GetNearestIndividuallySecurableMetadataObjectAncestorForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (BdcAccessControlList.CameThroughRemoteAdminService)
			{
				metadataObjectStruct.ResolveParent(dbSessionWrapper);
			}
			IdentifierStruct identifierStruct = metadataObjectStruct as IdentifierStruct;
			return EntityAccessor.Value.GetMetadataObjectById(identifierStruct.EntityId, identifierStruct.PartitionId, dbSessionWrapper);
		}

		// Token: 0x1700A88F RID: 43151
		// (get) Token: 0x06021781 RID: 137089 RVA: 0x00BA6FFD File Offset: 0x00BA51FD
		protected internal override Type MetadataObjectType
		{
			get
			{
				return typeof(IIdentifier);
			}
		}

		// Token: 0x0401B032 RID: 110642
		private static IdentifierAccessor value;

		// Token: 0x0401B033 RID: 110643
		private static object syncRoot = new object();
	}
}
