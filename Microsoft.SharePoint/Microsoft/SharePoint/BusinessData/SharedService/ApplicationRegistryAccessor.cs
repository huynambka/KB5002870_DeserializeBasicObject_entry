using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003867 RID: 14439
	internal class ApplicationRegistryAccessor : IndividuallySecurableMetadataObjectAccessor
	{
		// Token: 0x06021513 RID: 136467 RVA: 0x00B9128E File Offset: 0x00B8F48E
		protected ApplicationRegistryAccessor()
		{
		}

		// Token: 0x1700A85E RID: 43102
		// (get) Token: 0x06021514 RID: 136468 RVA: 0x00B912E8 File Offset: 0x00B8F4E8
		public static ApplicationRegistryAccessor Value
		{
			get
			{
				if (ApplicationRegistryAccessor.value == null)
				{
					lock (ApplicationRegistryAccessor.syncRoot)
					{
						if (ApplicationRegistryAccessor.value == null)
						{
							ApplicationRegistryAccessor.value = new ApplicationRegistryAccessor();
							ApplicationRegistryAccessor.metadataPackageSchemaSet = new XmlSchemaSet();
							ApplicationRegistryAccessor.metadataResourcePackageSchemaSet = new XmlSchemaSet();
							SPSecurity.RunWithElevatedPrivileges(delegate
							{
								string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("Template\\xml", 15);
								ApplicationRegistryAccessor.metadataPackageSchemaSet.Add("http://schemas.microsoft.com/windows/2007/BusinessDataCatalog", Path.Combine(versionedGenericSetupPath, "BDCMetadata.xsd"));
								ApplicationRegistryAccessor.metadataResourcePackageSchemaSet.Add("http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Resources", Path.Combine(versionedGenericSetupPath, "BDCMetadataResource.xsd"));
							});
						}
					}
				}
				return ApplicationRegistryAccessor.value;
			}
		}

		// Token: 0x06021515 RID: 136469 RVA: 0x00B91374 File Offset: 0x00B8F574
		public CacheInvalidationRecordStruct[] GetCacheInvalidationRecordsSince(DateTime dateTime, DbSessionWrapper dbSessionWrapper)
		{
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetCacheInvalidationCountersWithCount", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@LastModified", DbType.Int64, dateTime.Ticks, dbCommand);
			CacheInvalidationRecordStruct[] array2;
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand))
			{
				dataReader.Read();
				int num = (int)dataReader[0];
				dataReader.NextResult();
				CacheInvalidationRecordStruct[] array = new CacheInvalidationRecordStruct[num];
				int num2 = 0;
				while (dataReader.Read())
				{
					array[num2++] = new CacheInvalidationRecordStruct((long)dataReader["CacheLine"], (int)dataReader["Counter"], new DateTime((long)dataReader["LastModified"]), (Guid)dataReader["PartitionId"]);
				}
				array2 = array;
			}
			return array2;
		}

		// Token: 0x06021516 RID: 136470 RVA: 0x00B9145C File Offset: 0x00B8F65C
		public ModelStruct ImportPackage(string xml, out string[] errors, PackageContents packageContents, AdministrationMetadataCatalogStruct applicationRegistryStruct, string settingId, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced, bool updateModel, Guid jobId)
		{
			if (xml == null)
			{
				throw new ArgumentNullException("xml");
			}
			if (bdcServiceApplication == null)
			{
				throw new ArgumentNullException("bdcServiceApplication");
			}
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Document;
			xmlReaderSettings.ValidationType = ValidationType.Schema;
			xmlReaderSettings.IgnoreComments = true;
			xmlReaderSettings.IgnoreWhitespace = true;
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				xmlReaderSettings.Schemas = ApplicationRegistryAccessor.metadataPackageSchemaSet;
			}
			else
			{
				xmlReaderSettings.Schemas = ApplicationRegistryAccessor.metadataResourcePackageSchemaSet;
			}
			StringReader stringReader = new StringReader(xml);
			XmlReader xmlReader = XmlReader.Create(stringReader, xmlReaderSettings);
			IXmlLineInfo xmlLineInfo = xmlReader as IXmlLineInfo;
			ParseContext parseContext = new ParseContext();
			parseContext.JobId = jobId;
			parseContext.JobSize = ApplicationRegistryAccessor.CountLines(xml);
			ModelStruct modelStruct = null;
			ModelStruct modelStruct2;
			try
			{
				ULS.SendTraceTag(962999095U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Starting Import of package.");
				if ((packageContents & PackageContents.Model) == PackageContents.Model)
				{
					modelStruct = (ModelStruct)this.ReadXml(xmlReader, parseContext, packageContents, applicationRegistryStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced, updateModel);
					this.ActivateParsedEntities(parseContext, updateModel ? modelStruct : null, dbSessionWrapper);
					try
					{
						ULS.SendTraceTag(2109594U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Logging SQM Data");
						XmlDocument xmlDocument = new XmlDocument();
						XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
						xmlDocument.Load(XmlReader.Create(new StringReader(xml)));
						xmlNamespaceManager.AddNamespace("ns", "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog");
						BdcModelFileUtil.LogImportedBdcModelSqmData(xmlDocument, xmlNamespaceManager, null);
						SQM.DpIncrementOne(SQMDP.DATAID_BDCMODELIMPORT);
						goto IL_0196;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(2109595U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception occured while logging Sqm data. Exception message: {0}", new object[] { ex.Message });
						goto IL_0196;
					}
				}
				modelStruct = (ModelStruct)this.MergeXml(xmlReader, parseContext, packageContents, applicationRegistryStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper);
				IL_0196:
				ULS.SendTraceTag(962999096U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Completed Import of package {0}. ", new object[] { modelStruct.Name });
				errors = parseContext.Errors;
				modelStruct2 = modelStruct;
			}
			catch (SqlException ex2)
			{
				ULS.SendTraceTag(1418524U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception occured during BDC model import." + ex2.ToString());
				string text = string.Empty;
				SqlErrorCollection errors2 = ex2.Errors;
				if (errors2.Count > 0)
				{
					text = errors2[0].Number.ToString(CultureInfo.CurrentCulture);
				}
				string text2 = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_SqlException"), new object[] { text });
				throw new PackageFormatException(text2, ex2, parseContext);
			}
			catch (Exception ex3)
			{
				string text3 = ApplicationRegistryAccessor.GenerateErrorAndCleanup(parseContext, packageContents, xmlLineInfo, ex3, dbSessionWrapper);
				throw new PackageFormatException(text3, (ex3 is PackageFormatException) ? ex3.InnerException : ex3, parseContext);
			}
			finally
			{
				xmlReader.Close();
				stringReader.Close();
			}
			return modelStruct2;
		}

		// Token: 0x06021517 RID: 136471 RVA: 0x00B91770 File Offset: 0x00B8F970
		private static int CountLines(string s)
		{
			int num = 0;
			using (StringReader stringReader = new StringReader(s))
			{
				while (stringReader.ReadLine() != null)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06021518 RID: 136472 RVA: 0x00B917B4 File Offset: 0x00B8F9B4
		public string ExportPackage(ModelStruct modelStruct, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			if (modelStruct == null)
			{
				throw new ArgumentNullException("modelStruct");
			}
			if ((packageContents & PackageContents.InlineProxies) == PackageContents.InlineProxies && (packageContents & PackageContents.Model) != PackageContents.Model)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_NoInlineProxiesWithoutModel"), "packageContents");
			}
			AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = modelStruct.Accessor as AccessControlledMetadataObjectAccessor;
			if (!accessControlledMetadataObjectAccessor.GetAccessControlList(modelStruct, dbSessionWrapper).AccessCheck(BdcRights.Edit))
			{
				ULS.SendTraceTag(1731226229U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlledMetadataObjectAccessor.GetAccessControlList(modelStruct, dbSessionWrapper), ModelAccessor.Value.MetadataObjectType, modelStruct.Name));
				throw new AccessDeniedException(ModelAccessor.Value.MetadataObjectType, modelStruct.Name, ExceptionHelper.Instance);
			}
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.Encoding = Encoding.Unicode;
			xmlWriterSettings.Indent = true;
			StringBuilder stringBuilder = new StringBuilder();
			StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
			XmlWriter xmlWriter = XmlWriter.Create(stringWriter, xmlWriterSettings);
			xmlWriter.WriteStartDocument(true);
			try
			{
				ULS.SendTraceTag(962999097U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Starting Export of package {0}. ", new object[] { modelStruct.Name });
				ModelAccessor.Value.WriteXml(modelStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
				ULS.SendTraceTag(962999137U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Completed Export of package {0}. ", new object[] { modelStruct.Name });
			}
			finally
			{
				xmlWriter.Close();
				stringWriter.Close();
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06021519 RID: 136473 RVA: 0x00B9192C File Offset: 0x00B8FB2C
		internal double GetImportProgress(Guid jobId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_RetrieveProgress", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@JobKey", DbType.Guid, jobId, dbCommand);
			double num;
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand))
			{
				bool flag = dataReader.Read();
				if (flag)
				{
					num = (double)((float)dataReader["Progress"]);
				}
				else
				{
					num = 0.0;
				}
			}
			return num;
		}

		// Token: 0x0602151A RID: 136474 RVA: 0x00B919CC File Offset: 0x00B8FBCC
		private static string GenerateErrorAndCleanup(ParseContext context, PackageContents packageContents, IXmlLineInfo xmlLineInfo, Exception importException, DbSessionWrapper dbSessionWrapper)
		{
			string text = null;
			XmlException ex = importException as XmlException;
			XmlSchemaValidationException ex2 = importException as XmlSchemaValidationException;
			PackageFormatException ex3 = importException as PackageFormatException;
			if (ex != null)
			{
				text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ApplicationRegistry_PackageFormatException"), new object[] { ex.Message, ex.LineNumber, ex.LinePosition });
			}
			else if (ex2 != null)
			{
				text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ApplicationRegistry_PackageFormatException"), new object[] { ex2.Message, ex2.LineNumber, ex2.LinePosition });
			}
			else if (ex3 != null && xmlLineInfo != null)
			{
				text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ApplicationRegistry_PackageFormatException"), new object[] { ex3.Message, xmlLineInfo.LineNumber, xmlLineInfo.LinePosition });
			}
			else if (xmlLineInfo != null)
			{
				text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ApplicationRegistry_PackageFormatException"), new object[] { importException.Message, xmlLineInfo.LineNumber, xmlLineInfo.LinePosition });
			}
			else
			{
				text = importException.Message;
			}
			if (context.ImportedModel != null && (packageContents & PackageContents.Model) == PackageContents.Model)
			{
				ModelAccessor.Value.DeleteInternal(context.ImportedModel as ModelStruct, false, dbSessionWrapper);
				foreach (EntityStruct entityStruct in context.GetParsedEntityStructs())
				{
					ApplicationRegistryAccessor.CleanupEntity(entityStruct, dbSessionWrapper);
				}
				foreach (LobSystemStruct lobSystemStruct in context.CreatedLobSystems)
				{
					try
					{
						LobSystemAccessor.Value.DeleteInternal(lobSystemStruct, dbSessionWrapper);
					}
					catch (Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException)
					{
					}
				}
			}
			return text;
		}

		// Token: 0x0602151B RID: 136475 RVA: 0x00B91C14 File Offset: 0x00B8FE14
		private static void CleanupEntity(EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
		{
			MethodStruct[] methodsForDataClass = MethodAccessor.Value.GetMethodsForDataClass(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper);
			MethodInstanceStruct[] methodInstancesForDataClass = MethodInstanceAccessor.Value.GetMethodInstancesForDataClass(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper);
			foreach (MethodInstanceStruct methodInstanceStruct in methodInstancesForDataClass)
			{
				MethodInstanceAccessor.Value.DeleteInternal(methodInstanceStruct, dbSessionWrapper);
			}
			foreach (MethodStruct methodStruct in methodsForDataClass)
			{
				MethodAccessor.Value.DeleteInternal(methodStruct, dbSessionWrapper);
			}
			EntityAccessor.Value.DeleteInternal(entityStruct, dbSessionWrapper);
		}

		// Token: 0x0602151C RID: 136476 RVA: 0x00B91CB0 File Offset: 0x00B8FEB0
		public MetadataObjectStruct GetApplicationRegistryByPartitionId(Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetAdministrationMetadataCatalogByPartitionId", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
			MetadataObjectStruct[] array = this.CreateTStructs<MetadataObjectStruct>(dbSessionWrapper, dbCommand, false, partitionId);
			if (array.Length == 1)
			{
				return array[0];
			}
			throw new Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException(this.MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_MetadataObjectNotFoundById"), new object[] { partitionId.ToString() }));
		}

		// Token: 0x0602151D RID: 136477 RVA: 0x00B91D38 File Offset: 0x00B8FF38
		public override MetadataObjectStruct GetMetadataObjectById(uint administrationMetadataCatalogStructId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
		{
			return base.GetMetadataObjectById<AdministrationMetadataCatalogStruct>(administrationMetadataCatalogStructId, performErrorCheck, partitionId, "proc_ar_GetAdministrationMetadataCatalogById", dbSessionWrapper);
		}

		// Token: 0x0602151E RID: 136478 RVA: 0x00B91D4C File Offset: 0x00B8FF4C
		public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct parentStruct, DbSessionWrapper dbSessionWrapper)
		{
			MetadataObjectStruct metadataObjectStruct;
			try
			{
				metadataObjectStruct = this.GetApplicationRegistryByPartitionId(rawValues.PartitionId, dbSessionWrapper);
			}
			catch (Microsoft.SharePoint.BusinessData.Administration.MetadataObjectNotFoundException)
			{
				metadataObjectStruct = this.ProvisionPartition(rawValues, dbSessionWrapper);
			}
			return metadataObjectStruct;
		}

		// Token: 0x0602151F RID: 136479 RVA: 0x00B91D88 File Offset: 0x00B8FF88
		public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (metadataObjectStruct == null)
			{
				throw new ArgumentNullException("metadataObjectStruct");
			}
			AdministrationMetadataCatalogStruct administrationMetadataCatalogStruct = metadataObjectStruct as AdministrationMetadataCatalogStruct;
			base.Delete(administrationMetadataCatalogStruct, dbSessionWrapper);
			this.DeleteInternal(administrationMetadataCatalogStruct, dbSessionWrapper);
			base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.LobSystemObjectCache | MetadataObjectConstants.CacheLineSelector.LobSystemInstanceObjectCache | MetadataObjectConstants.CacheLineSelector.DataClassObjectCache | MetadataObjectConstants.CacheLineSelector.EntityObjectCache | MetadataObjectConstants.CacheLineSelector.IdentifierObjectCache | MetadataObjectConstants.CacheLineSelector.MethodObjectCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceObjectCache | MetadataObjectConstants.CacheLineSelector.FilterDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.ParameterObjectCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorObjectCache | MetadataObjectConstants.CacheLineSelector.ActionObjectCache | MetadataObjectConstants.CacheLineSelector.ActionParameterObjectCache | MetadataObjectConstants.CacheLineSelector.AssociationObjectCache | MetadataObjectConstants.CacheLineSelector.AssociationGroupObjectCache | MetadataObjectConstants.CacheLineSelector.DatabaseBackedMetadataCatalogCache | MetadataObjectConstants.CacheLineSelector.LobSystemRelationshipCache | MetadataObjectConstants.CacheLineSelector.LobSystemInstanceRelationshipCache | MetadataObjectConstants.CacheLineSelector.DataClassRelationshipCache | MetadataObjectConstants.CacheLineSelector.EntityRelationshipCache | MetadataObjectConstants.CacheLineSelector.IdentifierRelationshipCache | MetadataObjectConstants.CacheLineSelector.MethodRelationshipCache | MetadataObjectConstants.CacheLineSelector.MethodInstanceRelationshipCache | MetadataObjectConstants.CacheLineSelector.FilterDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.ParameterRelationshipCache | MetadataObjectConstants.CacheLineSelector.TypeDescriptorRelationshipCache | MetadataObjectConstants.CacheLineSelector.ActionRelationshipCache | MetadataObjectConstants.CacheLineSelector.ActionParameterRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationRelationshipCache | MetadataObjectConstants.CacheLineSelector.AssociationGroupRelationshipCache | MetadataObjectConstants.CacheLineSelector.MetadataObjectRelationshipCache | MetadataObjectConstants.CacheLineSelector.AccessControlledMetadataObjectRelationshipCache, administrationMetadataCatalogStruct.PartitionId, dbSessionWrapper);
		}

		// Token: 0x06021520 RID: 136480 RVA: 0x00B91DD0 File Offset: 0x00B8FFD0
		internal void DeleteInternal(AdministrationMetadataCatalogStruct administrationMetadataCatalogStruct, DbSessionWrapper dbSessionWrapper)
		{
			if (administrationMetadataCatalogStruct == null)
			{
				throw new ArgumentNullException("administrationMetadataCatalogStruct");
			}
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_DeleteAdministrationMetadataCatalog", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, administrationMetadataCatalogStruct.PartitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			this.PostDelete(dbCommand, administrationMetadataCatalogStruct, dbSessionWrapper);
		}

		// Token: 0x06021521 RID: 136481 RVA: 0x00B91E43 File Offset: 0x00B90043
		public override MetadataObjectStruct Update(MetadataObjectStruct metadataObject, DbSessionWrapper dbSessionWrapper)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06021522 RID: 136482 RVA: 0x00B91E4C File Offset: 0x00B9004C
		public override MetadataObjectStruct MergeXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct parentStruct, string settingId, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper)
		{
			return ModelAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, parentStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper);
		}

		// Token: 0x06021523 RID: 136483 RVA: 0x00B91E70 File Offset: 0x00B90070
		public override MetadataObjectStruct ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct parentStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			return this.ReadXml(xmlReader, parseContext, packageContents, parentStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced, false);
		}

		// Token: 0x06021524 RID: 136484 RVA: 0x00B91E94 File Offset: 0x00B90094
		internal MetadataObjectStruct ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct parentStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced, bool updateModel)
		{
			return ModelAccessor.Value.ReadXml(xmlReader, parseContext, packageContents, parentStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced, updateModel);
		}

		// Token: 0x06021525 RID: 136485 RVA: 0x00B91EBA File Offset: 0x00B900BA
		internal override MetadataObjectStruct ReadXmlInternal(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct parentStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			throw new InvalidProgramException();
		}

		// Token: 0x06021526 RID: 136486 RVA: 0x00B91EC1 File Offset: 0x00B900C1
		public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
		{
			ModelAccessor.Value.WriteXml(metadataObjectStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
		}

		// Token: 0x06021527 RID: 136487 RVA: 0x00B91ED8 File Offset: 0x00B900D8
		protected override MetadataObjectStruct[] GetIndividuallySecurableMetadataObjectChildrenForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
		{
			IList<MetadataObjectStruct> list = new List<MetadataObjectStruct>(5);
			foreach (ModelStruct modelStruct in ModelAccessor.Value.GetModelsByName("*", MetadataObjectConstants.MetadataObjectNameCultureInfo.LCID, metadataObjectStruct.PartitionId, dbSessionWrapper))
			{
				list.Add(modelStruct);
			}
			foreach (LobSystemStruct lobSystemStruct in LobSystemAccessor.Value.GetLobSystemsLikeName("*", MetadataObjectConstants.MetadataObjectNameCultureInfo.LCID, metadataObjectStruct.PartitionId, dbSessionWrapper))
			{
				list.Add(lobSystemStruct);
			}
			MetadataObjectStruct[] array = new MetadataObjectStruct[list.Count];
			list.CopyTo(array, 0);
			return array;
		}

		// Token: 0x1700A85F RID: 43103
		// (get) Token: 0x06021528 RID: 136488 RVA: 0x00B91F85 File Offset: 0x00B90185
		protected internal override Type MetadataObjectType
		{
			get
			{
				return typeof(IMetadataCatalog);
			}
		}

		// Token: 0x06021529 RID: 136489 RVA: 0x00B91F91 File Offset: 0x00B90191
		protected internal override MetadataObjectStruct CreateStruct()
		{
			return new AdministrationMetadataCatalogStruct();
		}

		// Token: 0x0602152A RID: 136490 RVA: 0x00B91F98 File Offset: 0x00B90198
		private void ActivateParsedEntities(ParseContext context, ModelStruct modelStruct, DbSessionWrapper dbSessionWrapper)
		{
			IList<EntityStruct> parsedEntityStructs = context.GetParsedEntityStructs();
			if (parsedEntityStructs.Count > 0)
			{
				EntityStruct[] array = new EntityStruct[parsedEntityStructs.Count];
				parsedEntityStructs.CopyTo(array, 0);
				ActivationErrorRecordStruct[] array2 = EntityAccessor.Value.BulkSwitchActiveOrValidateInternal(ref array, false, modelStruct, dbSessionWrapper);
				foreach (ActivationErrorRecordStruct activationErrorRecordStruct in array2)
				{
					context.AddError(ActivationError.CreateFrom(activationErrorRecordStruct).ToString());
				}
				if (array2.Length > 0)
				{
					context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_NotActivatedDuringPackageImport"), new object[0]));
				}
				if (array.Length > 0)
				{
					base.InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.AllCaches, array[0].PartitionId, dbSessionWrapper);
				}
			}
		}

		// Token: 0x0602152B RID: 136491 RVA: 0x00B92054 File Offset: 0x00B90254
		private MetadataObjectStruct ProvisionPartition(MetadataObjectStruct rawValues, DbSessionWrapper dbSessionWrapper)
		{
			IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateAdministrationMetadataCatalog", dbSessionWrapper);
			DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, rawValues.PartitionId, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@CreatedId", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
			dbSessionWrapper.ExecuteNonQuery(dbCommand);
			int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
			if (num == 0)
			{
				uint num2 = Convert.ToUInt32((int)((IDbDataParameter)dbCommand.Parameters["@CreatedId"]).Value);
				return (AdministrationMetadataCatalogStruct)base.GetMetadataObjectById(num2, rawValues.PartitionId, dbSessionWrapper);
			}
			if (num == -1)
			{
				throw new Microsoft.SharePoint.BusinessData.Administration.DuplicateMetadataObjectException(rawValues.Name, "name", this.MetadataObjectType);
			}
			throw new Microsoft.SharePoint.BusinessData.Administration.MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[] { num }), this.MetadataObjectType);
		}

		// Token: 0x0401AFBD RID: 110525
		private const string BdcMetadataSchemaFile = "BDCMetadata.xsd";

		// Token: 0x0401AFBE RID: 110526
		private const string BdcMetadataResourceSchemaFile = "BDCMetadataResource.xsd";

		// Token: 0x0401AFBF RID: 110527
		private const string PartitionOptionsKey = "Microsoft.SharePoint.Utilities.SPPartitionOptions";

		// Token: 0x0401AFC0 RID: 110528
		private static ApplicationRegistryAccessor value;

		// Token: 0x0401AFC1 RID: 110529
		private static object syncRoot = new object();

		// Token: 0x0401AFC2 RID: 110530
		private static XmlSchemaSet metadataPackageSchemaSet;

		// Token: 0x0401AFC3 RID: 110531
		private static XmlSchemaSet metadataResourcePackageSchemaSet;
	}
}
