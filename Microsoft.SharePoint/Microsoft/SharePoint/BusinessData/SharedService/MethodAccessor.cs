using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003889 RID: 14473
	internal class MethodAccessor : IndividuallySecurableMetadataObjectAccessor
	{
		// Token: 0x060217B8 RID: 137144 RVA: 0x00BA9559 File Offset: 0x00BA7759
		protected MethodAccessor()
		{
		}

		// Token: 0x1700A894 RID: 43156
		// (get) Token: 0x060217B9 RID: 137145 RVA: 0x00BA9564 File Offset: 0x00BA7764
		public static MethodAccessor Value
		{
			get
			{
				if (MethodAccessor.value == null)
				{
					lock (MethodAccessor.syncRoot)
					{
						if (MethodAccessor.value == null)
						{
							MethodAccessor.value = new MethodAccessor();
						}
					}
				}
				return MethodAccessor.value;
			}
		}

		// Token: 0x060217BA RID: 137146 RVA: 0x00BA95BC File Offset: 0x00BA77BC
		public MethodStruct[] GetMethodsForDataClass(uint dataClassId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			ULS.SendTraceTag(962999856U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Calling GetMethodsForDataClass for DataClass with Id " + dataClassId);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetMethodsForDataClassWithCount", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@ClassId", DbType.Int32, dataClassId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			return this.CreateTStructs<MethodStruct>(dbSessionWrapper, dbCommand, true, partitionId);
		}

		// Token: 0x060217BB RID: 137147 RVA: 0x00BA9638 File Offset: 0x00BA7838
		public bool IsInstantiated(uint methodId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_IsMethodInstantiated", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@MetadataObjectId", DbType.Int32, methodId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			bool flag;
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand))
			{
				flag = dataReader.Read();
			}
			return flag;
		}

		// Token: 0x060217BC RID: 137148 RVA: 0x00BA96B4 File Offset: 0x00BA78B4
		public override MetadataObjectStruct GetMetadataObjectById(uint methodId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			return base.GetMetadataObjectById<MethodStruct>(methodId, performErrorCheck, partitionId, "proc_ar_GetMethodById", dbSessionWrapper);
		}

		// Token: 0x060217BD RID: 137149 RVA: 0x00BA96C8 File Offset: 0x00BA78C8
		public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct entityStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (entityStruct == null)
			{
				throw new ArgumentNullException("entityStruct");
			}
			MethodStruct methodStruct = rawValues as MethodStruct;
			if (methodStruct.LobName != null && methodStruct.LobName.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "Method" }), "rawValues.LobName");
			}
			if (string.IsNullOrEmpty(methodStruct.LobName))
			{
				methodStruct.LobName = rawValues.Name;
			}
			base.CheckCreateAccess(entityStruct, dbSessionWrapper);
			MetadataObjectStruct metadataObjectStruct = this.CreateInternal(methodStruct, entityStruct as EntityStruct, dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MethodRelationshipCache, rawValues.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x060217BE RID: 137150 RVA: 0x00BA977C File Offset: 0x00BA797C
		private MethodStruct CreateInternal(MethodStruct rawValues, EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (entityStruct == null)
			{
				throw new ArgumentNullException("entityStruct");
			}
			if (rawValues.LobName != null && rawValues.LobName.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[] { "Method" }), "rawValues.LobName");
			}
			if (string.IsNullOrEmpty(rawValues.LobName))
			{
				rawValues.LobName = rawValues.Name;
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateMethod", dbSessionWrapper);
			this.CreateCommon(dbCommand, rawValues);
			DbObjectFactory.Value.CreateProviderDataParameter("@IsStatic", DbType.Boolean, rawValues.IsStatic, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@LobName", DbType.String, rawValues.LobName, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ClassId", DbType.Int32, entityStruct.Id, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			return (MethodStruct)this.PostCreate(dbCommand, 50, rawValues, entityStruct, dbSessionWrapper);
		}

		// Token: 0x060217BF RID: 137151 RVA: 0x00BA9884 File Offset: 0x00BA7A84
		public override MetadataObjectStruct Update(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			MethodStruct methodStruct = metadataObjectStruct as MethodStruct;
			base.Update(methodStruct, dbSessionWrapper);
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateMethodById", dbSessionWrapper);
			this.UpdateCommon(dbCommand, methodStruct);
			DbObjectFactory.Value.CreateProviderDataParameter("@IsStatic", DbType.Boolean, methodStruct.IsStatic, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@LobName", DbType.String, methodStruct.LobName, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			this.PostUpdate(dbCommand, 50, methodStruct, "Entity", dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MethodObjectCache, methodStruct.PartitionId, dbSessionWrapper);
			return methodStruct;
		}

		// Token: 0x060217C0 RID: 137152 RVA: 0x00BA9928 File Offset: 0x00BA7B28
		public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			MethodStruct methodStruct = metadataObjectStruct as MethodStruct;
			base.Delete(methodStruct, dbSessionWrapper);
			this.DeleteInternal(methodStruct, dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MethodObjectCache | MetadataObjectConstants.CacheLineSelector.FilterDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.ParameterObjectCache | MetadataObjectConstants.CacheLineSelector.MethodRelationshipCache | MetadataObjectConstants.CacheLineSelector.FilterDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.ParameterRelationshipCache, methodStruct.PartitionId, dbSessionWrapper);
		}

		// Token: 0x060217C1 RID: 137153 RVA: 0x00BA9970 File Offset: 0x00BA7B70
		internal void DeleteInternal(MethodStruct methodStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (methodStruct == null)
			{
				throw new ArgumentNullException("methodStruct");
			}
			foreach (MethodInstanceStruct methodInstanceStruct in MethodInstanceAccessor.Value.GetMethodInstancesForMethod(methodStruct.Id, methodStruct.PartitionId, dbSessionWrapper))
			{
				methodInstanceStruct.Accessor.Delete(methodInstanceStruct, dbSessionWrapper);
			}
			foreach (FilterDescriptorStruct filterDescriptorStruct in FilterDescriptorAccessor.Value.GetFilterDescriptorsForMethod(methodStruct.Id, methodStruct.PartitionId, dbSessionWrapper))
			{
				FilterDescriptorAccessor.Value.DeleteInternal(filterDescriptorStruct, dbSessionWrapper);
			}
			foreach (ParameterStruct parameterStruct in ParameterAccessor.Value.GetParametersForMethod(methodStruct.Id, methodStruct.PartitionId, dbSessionWrapper))
			{
				ParameterAccessor.Value.DeleteInternal((ParameterStruct)ParameterAccessor.Value.GetMetadataObjectById(parameterStruct.Id, parameterStruct.PartitionId, dbSessionWrapper), dbSessionWrapper);
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteMethodById", dbSessionWrapper);
			this.DeleteCommon(dbCommand, methodStruct);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			this.PostDelete(dbCommand, methodStruct, dbSessionWrapper);
		}

		// Token: 0x060217C2 RID: 137154 RVA: 0x00BA9C40 File Offset: 0x00BA7E40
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
			MetadataObjectStruct metadataObjectStruct = MethodParser.MergeXml<MethodStruct, FilterDescriptorStruct, ParameterStruct, MethodInstanceStruct, AssociationStruct>(xmlReader, parseContext, packageContents, delegate(string name)
			{
				foreach (MethodStruct methodStruct2 in this.GetMethodsForDataClass(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper))
				{
					if (methodStruct2.Name.Equals(name))
					{
						return methodStruct2;
					}
				}
				return null;
			}, delegate(MethodStruct methodStruct)
			{
				this.ReadResources(methodStruct, xmlReader, parseContext, packageContents, settingId, dbSessionWrapper, false);
			}, (MethodStruct methodStruct) => (FilterDescriptorStruct)FilterDescriptorAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, methodStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper), (MethodStruct methodStruct) => (ParameterStruct)ParameterAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, methodStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper), (MethodStruct methodStruct) => (MethodInstanceStruct)MethodInstanceAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, methodStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper), (MethodStruct methodStruct) => (AssociationStruct)AssociationAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, methodStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper));
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x060217C3 RID: 137155 RVA: 0x00BA9D74 File Offset: 0x00BA7F74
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
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.MethodRelationshipCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache | MetadataObjectConstants.CacheLineSelector.FilterDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.ParameterRelationshipCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationRelationshipCache, metadataObjectStruct.PartitionId, dbSessionWrapper);
			return metadataObjectStruct;
		}

		// Token: 0x060217C4 RID: 137156 RVA: 0x00BA9E04 File Offset: 0x00BA8004
		private static void NoteImportProgress(XmlReader xmlReader, int jobSize, Guid jobId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			IXmlLineInfo xmlLineInfo = xmlReader as IXmlLineInfo;
			double num = (double)xmlLineInfo.LineNumber / (double)jobSize;
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_UpdateProgress", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@JobKey", DbType.Guid, jobId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@Progress", DbType.Double, num, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
		}

		// Token: 0x060217C5 RID: 137157 RVA: 0x00BAA0C0 File Offset: 0x00BA82C0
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
			if (parseContext.JobSize != 0)
			{
				MethodAccessor.NoteImportProgress(xmlReader, parseContext.JobSize, parseContext.JobId, entityStruct.PartitionId, dbSessionWrapper);
			}
			return MethodParser.ReadXml<MethodStruct, FilterDescriptorStruct, ParameterStruct, MethodInstanceStruct, AssociationStruct>(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached, string lobName, bool isStatic)
			{
				MethodStruct methodStruct2 = this.CreateInternal(new MethodStruct(0U, name, isCached, 0, isStatic, lobName, entityStruct.Id, entityStruct.PartitionId), entityStruct as EntityStruct, dbSessionWrapper);
				this.SaveLocalizedNameInternal(methodStruct2, 0U, (displayName != null) ? displayName : name, null, dbSessionWrapper);
				return methodStruct2;
			}, delegate(MethodStruct methodStruct)
			{
				this.ReadResources(methodStruct, xmlReader, parseContext, packageContents, null, dbSessionWrapper, sliced);
			}, (MethodStruct methodStruct) => (FilterDescriptorStruct)FilterDescriptorAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, methodStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced), (MethodStruct methodStruct) => (ParameterStruct)ParameterAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, methodStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced), (MethodStruct methodStruct) => (MethodInstanceStruct)MethodInstanceAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, methodStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced), (MethodStruct methodStruct) => (AssociationStruct)AssociationAccessor.Value.ReadXmlInternal(xmlReader, parseContext, packageContents, methodStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced), delegate(MethodInstanceStruct methodInstanceStruct, IList<KeyValuePair<IParseContextTypeDescriptor, object>> defaultValueMap)
			{
				foreach (KeyValuePair<IParseContextTypeDescriptor, object> keyValuePair in defaultValueMap)
				{
					TypeDescriptorAccessor.Value.SetDefaultValuesForTypeDescriptorInternal(new DefaultValueStruct(keyValuePair.Key.InternalId, methodInstanceStruct.Id, keyValuePair.Value), methodInstanceStruct.PartitionId, dbSessionWrapper);
				}
			});
		}

		// Token: 0x060217C6 RID: 137158 RVA: 0x00BAA220 File Offset: 0x00BA8420
		public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			MethodStruct methodStruct = metadataObjectStruct as MethodStruct;
			if (xmlWriter == null)
			{
				throw new ArgumentNullException("xmlWriter");
			}
			if ((packageContents & PackageContents.InlineProxies) == PackageContents.InlineProxies && (packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_NoInlineProxiesWithoutModel"), "packageContents");
			}
			xmlWriter.WriteStartElement("Method", MetadataCatalogConstants.GetElementNamespaceForPackageContents(packageContents));
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				if (!methodStruct.IsStatic)
				{
					xmlWriter.WriteAttributeString("IsStatic", XmlConvert.ToString(methodStruct.IsStatic));
				}
				if (!metadataObjectStruct.Name.Equals(methodStruct.LobName))
				{
					xmlWriter.WriteAttributeString("LobName", methodStruct.LobName);
				}
			}
			base.WriteXml(metadataObjectStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			FilterDescriptorStruct[] filterDescriptorsForMethod = FilterDescriptorAccessor.Value.GetFilterDescriptorsForMethod(metadataObjectStruct.Id, metadataObjectStruct.PartitionId, dbSessionWrapper);
			if (filterDescriptorsForMethod.Length > 0)
			{
				xmlWriter.WriteStartElement("FilterDescriptors");
				foreach (FilterDescriptorStruct filterDescriptorStruct in filterDescriptorsForMethod)
				{
					FilterDescriptorAccessor.Value.WriteXml(filterDescriptorStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
				}
				xmlWriter.WriteEndElement();
			}
			ParameterStruct[] parametersForMethod = ParameterAccessor.Value.GetParametersForMethod(metadataObjectStruct.Id, metadataObjectStruct.PartitionId, dbSessionWrapper);
			if (parametersForMethod.Length > 0)
			{
				xmlWriter.WriteStartElement("Parameters");
				foreach (ParameterStruct parameterStruct in parametersForMethod)
				{
					ParameterAccessor.Value.WriteXml(parameterStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
				}
				xmlWriter.WriteEndElement();
			}
			MethodInstanceStruct[] methodInstancesForMethod = MethodInstanceAccessor.Value.GetMethodInstancesForMethod(metadataObjectStruct.Id, metadataObjectStruct.PartitionId, dbSessionWrapper);
			if (methodInstancesForMethod.Length > 0)
			{
				xmlWriter.WriteStartElement("MethodInstances");
				foreach (MethodInstanceStruct methodInstanceStruct in methodInstancesForMethod)
				{
					methodInstanceStruct.Accessor.WriteXml(methodInstanceStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
				}
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
		}

		// Token: 0x060217C7 RID: 137159 RVA: 0x00BAA414 File Offset: 0x00BA8614
		protected internal override MetadataObjectStruct CreateStruct()
		{
			return new MethodStruct();
		}

		// Token: 0x060217C8 RID: 137160 RVA: 0x00BAA41C File Offset: 0x00BA861C
		protected internal override void FillStruct(MetadataObjectStruct metadataObjectStruct, IDataReader reader)
		{
			base.FillStruct(metadataObjectStruct, reader);
			MethodStruct methodStruct = metadataObjectStruct as MethodStruct;
			methodStruct.EntityId = Convert.ToUInt32((int)reader["ClassId"], CultureInfo.InvariantCulture);
			methodStruct.IsStatic = (bool)reader["IsStatic"];
			methodStruct.LobName = (string)reader["LobName"];
		}

		// Token: 0x060217C9 RID: 137161 RVA: 0x00BAA489 File Offset: 0x00BA8689
		protected override MetadataObjectStruct[] GetIndividuallySecurableMetadataObjectChildrenForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			return new MethodInstanceStruct[0];
		}

		// Token: 0x1700A895 RID: 43157
		// (get) Token: 0x060217CA RID: 137162 RVA: 0x00BAA491 File Offset: 0x00BA8691
		protected internal override Type MetadataObjectType
		{
			get
			{
				return typeof(IMethod);
			}
		}

		// Token: 0x0401B03A RID: 110650
		private static MethodAccessor value;

		// Token: 0x0401B03B RID: 110651
		private static object syncRoot = new object();
	}
}
