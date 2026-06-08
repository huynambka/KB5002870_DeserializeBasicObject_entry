using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003884 RID: 14468
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class FilterDescriptorAccessor : AccessControlledMetadataObjectAccessor
	{
		// Token: 0x0602175F RID: 137055 RVA: 0x00BA5A9C File Offset: 0x00BA3C9C
		protected FilterDescriptorAccessor()
		{
		}

		// Token: 0x1700A88C RID: 43148
		// (get) Token: 0x06021760 RID: 137056 RVA: 0x00BA5AA4 File Offset: 0x00BA3CA4
		public static FilterDescriptorAccessor Value
		{
			get
			{
				if (FilterDescriptorAccessor.value == null)
				{
					lock (FilterDescriptorAccessor.syncRoot)
					{
						if (FilterDescriptorAccessor.value == null)
						{
							FilterDescriptorAccessor.value = new FilterDescriptorAccessor();
						}
					}
				}
				return FilterDescriptorAccessor.value;
			}
		}

		// Token: 0x06021761 RID: 137057 RVA: 0x00BA5AFC File Offset: 0x00BA3CFC
		public FilterDescriptorStruct[] GetFilterDescriptorsForMethod(uint methodId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			ULS.SendTraceTag(962999655U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetFilterDescriptorsForMethod for Method with Id " + methodId);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetFilterDescriptorsForMethodWithCount", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MethodId", DbType.Int32, methodId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			return this.CreateTStructs<FilterDescriptorStruct>(dbSessionWrapper, dbCommand, true, partitionId);
		}

		// Token: 0x06021762 RID: 137058 RVA: 0x00BA5B77 File Offset: 0x00BA3D77
		public override MetadataObjectStruct GetMetadataObjectById(uint filterDescriptorId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			return base.GetMetadataObjectById<FilterDescriptorStruct>(filterDescriptorId, performErrorCheck, partitionId, "proc_ar_GetFilterDescriptorById", dbSessionWrapper);
		}

		// Token: 0x06021763 RID: 137059 RVA: 0x00BA5B8C File Offset: 0x00BA3D8C
		public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct methodStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (methodStruct == null)
			{
				throw new ArgumentNullException("methodStruct");
			}
			base.CheckCreateAccess(methodStruct, dbSessionWrapper);
			MetadataObjectStruct metadataObjectStruct = this.CreateInternal(rawValues as FilterDescriptorStruct, methodStruct as MethodStruct, dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.FilterDescriptorRelationshipCache, rawValues.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x06021764 RID: 137060 RVA: 0x00BA5BD8 File Offset: 0x00BA3DD8
		private FilterDescriptorStruct CreateInternal(FilterDescriptorStruct rawValues, MethodStruct methodStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (methodStruct == null)
			{
				throw new ArgumentNullException("methodStruct");
			}
			if (!Enum.IsDefined(typeof(FilterType), rawValues.FilterType))
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_FilterDescriptor_BadType"), "rawValues.FilterType");
			}
			if (!string.IsNullOrEmpty(rawValues.FilterField) && rawValues.FilterField.Length > 255)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_FilterDescriptor_FilterFieldTooLong"), "rawValues.FilterField");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateFilterDescriptor", dbSessionWrapper);
			this.CreateCommon(dbCommand, rawValues);
			DbObjectFactory.Value.CreateProviderDataParameter("@MethodId", DbType.Int32, methodStruct.Id, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@FilterField", DbType.String, (rawValues.FilterField != null) ? rawValues.FilterField : DBNull.Value, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@FilterType", DbType.Byte, rawValues.FilterType, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == -400)
			{
				MethodStruct methodStruct2 = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(rawValues.MethodId, rawValues.PartitionId, dbSessionWrapper);
				EntityStruct entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct2.EntityId, methodStruct2.PartitionId, dbSessionWrapper);
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FilterDescriptor_TimestampFilter"), new object[] { rawValues.Name, methodStruct2.Name, entityStruct.Name, entityStruct.Namespace }), "rawValues.FilterType");
			}
			return (FilterDescriptorStruct)this.PostCreate(dbCommand, 200, rawValues, methodStruct, dbSessionWrapper);
		}

		// Token: 0x06021765 RID: 137061 RVA: 0x00BA5DB4 File Offset: 0x00BA3FB4
		public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			FilterDescriptorStruct filterDescriptorStruct = metadataObjectStruct as FilterDescriptorStruct;
			base.Update(filterDescriptorStruct, dbSessionWrapper);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateFilterDescriptorById", dbSessionWrapper);
			this.UpdateCommon(dbCommand, filterDescriptorStruct);
			DbObjectFactory.Value.CreateProviderDataParameter("@FilterType", DbType.Byte, filterDescriptorStruct.FilterType, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@FilterField", DbType.String, filterDescriptorStruct.FilterField, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == -400)
			{
				MethodStruct methodStruct = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(filterDescriptorStruct.MethodId, filterDescriptorStruct.PartitionId, dbSessionWrapper);
				EntityStruct entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct.EntityId, methodStruct.PartitionId, dbSessionWrapper);
				throw new Microsoft.SharePoint.BusinessData.Administration.InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FilterDescriptor_TimestampFilter"), new object[] { filterDescriptorStruct.Name, methodStruct.Name, entityStruct.Name, entityStruct.Namespace }), filterDescriptorStruct.Id, filterDescriptorStruct.Name, "FilterType", this.MetadataObjectType);
			}
			this.PostUpdate(dbCommand, 200, filterDescriptorStruct, "Method", dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.FilterDescriptorObjectCache, filterDescriptorStruct.PartitionId, dbSessionWrapper);
			return filterDescriptorStruct;
		}

		// Token: 0x06021766 RID: 137062 RVA: 0x00BA5F2C File Offset: 0x00BA412C
		public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			FilterDescriptorStruct filterDescriptorStruct = metadataObjectStruct as FilterDescriptorStruct;
			base.Delete(filterDescriptorStruct, dbSessionWrapper);
			this.DeleteInternal(filterDescriptorStruct, dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.FilterDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.FilterDescriptorRelationshipCache, filterDescriptorStruct.PartitionId, dbSessionWrapper);
		}

		// Token: 0x06021767 RID: 137063 RVA: 0x00BA5F74 File Offset: 0x00BA4174
		internal void DeleteInternal(FilterDescriptorStruct filterDescriptorStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (filterDescriptorStruct == null)
			{
				throw new ArgumentNullException("filterDescriptorStruct");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteFilterDescriptorById", dbSessionWrapper);
			this.DeleteCommon(dbCommand, filterDescriptorStruct);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == -400)
			{
				MethodStruct methodStruct = (MethodStruct)MethodAccessor.Value.GetMetadataObjectById(filterDescriptorStruct.MethodId, filterDescriptorStruct.PartitionId, dbSessionWrapper);
				EntityStruct entityStruct = (EntityStruct)EntityAccessor.Value.GetMetadataObjectById(methodStruct.EntityId, methodStruct.PartitionId, dbSessionWrapper);
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FilterDescriptor_TimestampFilter"), new object[] { filterDescriptorStruct.Name, methodStruct.Name, entityStruct.Name, entityStruct.Namespace }));
			}
			this.PostDelete(dbCommand, filterDescriptorStruct, dbSessionWrapper);
		}

		// Token: 0x06021768 RID: 137064 RVA: 0x00BA6104 File Offset: 0x00BA4304
		public override MetadataObjectStruct MergeXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct methodStruct, string settingId, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (methodStruct == null)
			{
				throw new ArgumentNullException("methodStruct");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
			}
			MetadataObjectStruct metadataObjectStruct = FilterDescriptorParser.MergeXml<FilterDescriptorStruct>(xmlReader, parseContext, packageContents, delegate(string name)
			{
				foreach (FilterDescriptorStruct filterDescriptorStruct2 in this.GetFilterDescriptorsForMethod(methodStruct.Id, methodStruct.PartitionId, dbSessionWrapper))
				{
					if (filterDescriptorStruct2.Name.Equals(name))
					{
						return filterDescriptorStruct2;
					}
				}
				return null;
			}, delegate(FilterDescriptorStruct filterDescriptorStruct)
			{
				this.ReadResources(filterDescriptorStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, false);
			});
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x06021769 RID: 137065 RVA: 0x00BA61F8 File Offset: 0x00BA43F8
		public override MetadataObjectStruct ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct methodStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (methodStruct == null)
			{
				throw new ArgumentNullException("methodStruct");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			base.CheckCreateAccess(methodStruct, dbSessionWrapper);
			MetadataObjectStruct metadataObjectStruct = this.ReadXmlInternal(xmlReader, parseContext, packageContents, methodStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.FilterDescriptorRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x0602176A RID: 137066 RVA: 0x00BA6324 File Offset: 0x00BA4524
		internal override MetadataObjectStruct ReadXmlInternal(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct methodStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			if (methodStruct == null)
			{
				throw new ArgumentNullException("methodStruct");
			}
			if (parseContext == null)
			{
				throw new ArgumentNullException("parseContext");
			}
			if ((packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
			}
			return FilterDescriptorParser.ReadXml<FilterDescriptorStruct>(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached, FilterType filterType, string filterField)
			{
				FilterDescriptorStruct filterDescriptorStruct2 = this.CreateInternal(new FilterDescriptorStruct(0U, name, isCached, 0, filterField, filterType, methodStruct.Id, methodStruct.PartitionId), methodStruct as MethodStruct, dbSessionWrapper);
				this.SaveLocalizedNameInternal(filterDescriptorStruct2, 0U, (displayName != null) ? displayName : name, null, dbSessionWrapper);
				return filterDescriptorStruct2;
			}, delegate(FilterDescriptorStruct filterDescriptorStruct)
			{
				this.ReadResources(filterDescriptorStruct, xmlReader, parseContext, packageContents, null, dbSessionWrapper, sliced);
			});
		}

		// Token: 0x0602176B RID: 137067 RVA: 0x00BA63F8 File Offset: 0x00BA45F8
		public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			FilterDescriptorStruct filterDescriptorStruct = metadataObjectStruct as FilterDescriptorStruct;
			if (xmlWriter == null)
			{
				throw new ArgumentNullException("xmlWriter");
			}
			if ((packageContents & PackageContents.InlineProxies) == PackageContents.InlineProxies && (packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_NoInlineProxiesWithoutModel"), "packageContents");
			}
			xmlWriter.WriteStartElement("FilterDescriptor", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				xmlWriter.WriteAttributeString("Type", filterDescriptorStruct.FilterType.ToString());
				if (!string.IsNullOrEmpty(filterDescriptorStruct.FilterField))
				{
					xmlWriter.WriteAttributeString("FilterField", filterDescriptorStruct.FilterField);
				}
			}
			base.WriteXml(metadataObjectStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			xmlWriter.WriteEndElement();
		}

		// Token: 0x0602176C RID: 137068 RVA: 0x00BA64B7 File Offset: 0x00BA46B7
		protected internal override MetadataObjectStruct CreateStruct()
		{
			return new FilterDescriptorStruct();
		}

		// Token: 0x0602176D RID: 137069 RVA: 0x00BA64C0 File Offset: 0x00BA46C0
		protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
		{
			base.FillStruct(metadataObjectStruct, reader);
			FilterDescriptorStruct filterDescriptorStruct = metadataObjectStruct as FilterDescriptorStruct;
			filterDescriptorStruct.MethodId = Convert.ToUInt32((int)reader["MethodId"]);
			filterDescriptorStruct.FilterType = (FilterType)((byte)reader["FilterType"]);
			filterDescriptorStruct.FilterField = ((reader["FilterField"] != DBNull.Value) ? ((string)reader["FilterField"]) : null);
		}

		// Token: 0x0602176E RID: 137070 RVA: 0x00BA6538 File Offset: 0x00BA4738
		protected override MetadataObjectStruct GetNearestIndividuallySecurableMetadataObjectAncestorForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (BdcAccessControlList.CameThroughRemoteAdminService)
			{
				metadataObjectStruct.ResolveParent(dbSessionWrapper);
			}
			FilterDescriptorStruct filterDescriptorStruct = metadataObjectStruct as FilterDescriptorStruct;
			return MethodAccessor.Value.GetMetadataObjectById(filterDescriptorStruct.MethodId, filterDescriptorStruct.PartitionId, dbSessionWrapper);
		}

		// Token: 0x1700A88D RID: 43149
		// (get) Token: 0x0602176F RID: 137071 RVA: 0x00BA6571 File Offset: 0x00BA4771
		protected internal override Type MetadataObjectType
		{
			get
			{
				return typeof(IFilterDescriptor);
			}
		}

		// Token: 0x0401B030 RID: 110640
		private static FilterDescriptorAccessor value;

		// Token: 0x0401B031 RID: 110641
		private static object syncRoot = new object();
	}
}
