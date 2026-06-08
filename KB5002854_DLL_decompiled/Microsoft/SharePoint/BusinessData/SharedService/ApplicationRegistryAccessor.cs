using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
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

namespace Microsoft.SharePoint.BusinessData.SharedService;

internal class ApplicationRegistryAccessor : IndividuallySecurableMetadataObjectAccessor
{
	private const string BdcMetadataSchemaFile = "BDCMetadata.xsd";

	private const string BdcMetadataResourceSchemaFile = "BDCMetadataResource.xsd";

	private const string PartitionOptionsKey = "Microsoft.SharePoint.Utilities.SPPartitionOptions";

	private static ApplicationRegistryAccessor value;

	private static object syncRoot = new object();

	private static XmlSchemaSet metadataPackageSchemaSet;

	private static XmlSchemaSet metadataResourcePackageSchemaSet;

	public static ApplicationRegistryAccessor Value
	{
		get
		{
			if (value == null)
			{
				lock (syncRoot)
				{
					if (value == null)
					{
						value = new ApplicationRegistryAccessor();
						metadataPackageSchemaSet = new XmlSchemaSet();
						metadataResourcePackageSchemaSet = new XmlSchemaSet();
						SPSecurity.RunWithElevatedPrivileges(delegate
						{
							string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("Template\\xml", 15);
							metadataPackageSchemaSet.Add("http://schemas.microsoft.com/windows/2007/BusinessDataCatalog", Path.Combine(versionedGenericSetupPath, "BDCMetadata.xsd"));
							metadataResourcePackageSchemaSet.Add("http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Resources", Path.Combine(versionedGenericSetupPath, "BDCMetadataResource.xsd"));
						});
					}
				}
			}
			return value;
		}
	}

	protected internal override Type MetadataObjectType => typeof(IMetadataCatalog);

	protected ApplicationRegistryAccessor()
	{
	}

	public CacheInvalidationRecordStruct[] GetCacheInvalidationRecordsSince(DateTime dateTime, DbSessionWrapper dbSessionWrapper)
	{
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetCacheInvalidationCountersWithCount", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@LastModified", DbType.Int64, dateTime.Ticks, dbCommand);
		using IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand);
		dataReader.Read();
		int num = (int)dataReader[0];
		dataReader.NextResult();
		CacheInvalidationRecordStruct[] array = new CacheInvalidationRecordStruct[num];
		int num2 = 0;
		while (dataReader.Read())
		{
			array[num2++] = new CacheInvalidationRecordStruct((long)dataReader["CacheLine"], (int)dataReader["Counter"], new DateTime((long)dataReader["LastModified"]), (Guid)dataReader["PartitionId"]);
		}
		return array;
	}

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
			xmlReaderSettings.Schemas = metadataPackageSchemaSet;
		}
		else
		{
			xmlReaderSettings.Schemas = metadataResourcePackageSchemaSet;
		}
		StringReader stringReader = new StringReader(xml);
		XmlReader xmlReader = XmlReader.Create(stringReader, xmlReaderSettings);
		IXmlLineInfo xmlLineInfo = xmlReader as IXmlLineInfo;
		ParseContext parseContext = new ParseContext();
		parseContext.JobId = jobId;
		parseContext.JobSize = CountLines(xml);
		ModelStruct modelStruct = null;
		try
		{
			ULS.SendTraceTag(962999095u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Starting Import of package.");
			if ((packageContents & PackageContents.Model) == PackageContents.Model)
			{
				modelStruct = (ModelStruct)ReadXml(xmlReader, parseContext, packageContents, applicationRegistryStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced, updateModel);
				ActivateParsedEntities(parseContext, updateModel ? modelStruct : null, dbSessionWrapper);
				try
				{
					ULS.SendTraceTag(2109594u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Logging SQM Data");
					XmlDocument xmlDocument = new XmlDocument();
					XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
					xmlDocument.Load(XmlReader.Create(new StringReader(xml)));
					xmlNamespaceManager.AddNamespace("ns", "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog");
					BdcModelFileUtil.LogImportedBdcModelSqmData(xmlDocument, xmlNamespaceManager, null);
					SQM.DpIncrementOne(SQMDP.DATAID_BDCMODELIMPORT);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2109595u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception occured while logging Sqm data. Exception message: {0}", ex.Message);
				}
			}
			else
			{
				modelStruct = (ModelStruct)MergeXml(xmlReader, parseContext, packageContents, applicationRegistryStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper);
			}
			ULS.SendTraceTag(962999096u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Completed Import of package {0}. ", modelStruct.Name);
			errors = parseContext.Errors;
			return modelStruct;
		}
		catch (SqlException ex2)
		{
			ULS.SendTraceTag(1418524u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception occured during BDC model import." + ex2.ToString());
			string text = string.Empty;
			SqlErrorCollection errors2 = ex2.Errors;
			if (errors2.Count > 0)
			{
				text = errors2[0].Number.ToString(CultureInfo.CurrentCulture);
			}
			string message = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceApplication_SqlException"), new object[1] { text });
			throw new PackageFormatException(message, ex2, parseContext);
		}
		catch (Exception ex3)
		{
			string message2 = GenerateErrorAndCleanup(parseContext, packageContents, xmlLineInfo, ex3, dbSessionWrapper);
			throw new PackageFormatException(message2, (ex3 is PackageFormatException) ? ex3.InnerException : ex3, parseContext);
		}
		finally
		{
			xmlReader.Close();
			stringReader.Close();
		}
	}

	private static int CountLines(string s)
	{
		int num = 0;
		using StringReader stringReader = new StringReader(s);
		while (stringReader.ReadLine() != null)
		{
			num++;
		}
		return num;
	}

	public string ExportPackage(ModelStruct modelStruct, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		if (modelStruct == null)
		{
			throw new ArgumentNullException("modelStruct");
		}
		if ((packageContents & PackageContents.InlineProxies) == PackageContents.InlineProxies && (packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_NoInlineProxiesWithoutModel"), "packageContents");
		}
		AccessControlledMetadataObjectAccessor accessControlledMetadataObjectAccessor = modelStruct.Accessor as AccessControlledMetadataObjectAccessor;
		if (!accessControlledMetadataObjectAccessor.GetAccessControlList(modelStruct, dbSessionWrapper).AccessCheck((BdcRights)2))
		{
			ULS.SendTraceTag(1731226229u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, AccessDeniedException.FormatError(accessControlledMetadataObjectAccessor.GetAccessControlList(modelStruct, dbSessionWrapper), (MemberInfo)ModelAccessor.Value.MetadataObjectType, modelStruct.Name));
			throw new AccessDeniedException(ModelAccessor.Value.MetadataObjectType, modelStruct.Name, ExceptionHelper.Instance);
		}
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Encoding = Encoding.Unicode;
		xmlWriterSettings.Indent = true;
		StringBuilder stringBuilder = new StringBuilder();
		StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
		XmlWriter xmlWriter = XmlWriter.Create(stringWriter, xmlWriterSettings);
		xmlWriter.WriteStartDocument(standalone: true);
		try
		{
			ULS.SendTraceTag(962999097u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Starting Export of package {0}. ", modelStruct.Name);
			ModelAccessor.Value.WriteXml(modelStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
			ULS.SendTraceTag(962999137u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Completed Export of package {0}. ", modelStruct.Name);
		}
		finally
		{
			xmlWriter.Close();
			stringWriter.Close();
		}
		return stringBuilder.ToString();
	}

	internal double GetImportProgress(Guid jobId, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_RetrieveProgress", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@JobKey", DbType.Guid, jobId, dbCommand);
		using IDataReader dataReader = dbSessionWrapper.ExecuteReader(dbCommand);
		if (dataReader.Read())
		{
			return (float)dataReader["Progress"];
		}
		return 0.0;
	}

	private static string GenerateErrorAndCleanup(ParseContext context, PackageContents packageContents, IXmlLineInfo xmlLineInfo, Exception importException, DbSessionWrapper dbSessionWrapper)
	{
		string text = null;
		XmlException ex = importException as XmlException;
		XmlSchemaValidationException ex2 = importException as XmlSchemaValidationException;
		PackageFormatException ex3 = importException as PackageFormatException;
		text = ((ex != null) ? string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ApplicationRegistry_PackageFormatException"), new object[3] { ex.Message, ex.LineNumber, ex.LinePosition }) : ((ex2 != null) ? string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ApplicationRegistry_PackageFormatException"), new object[3] { ex2.Message, ex2.LineNumber, ex2.LinePosition }) : ((ex3 != null && xmlLineInfo != null) ? string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ApplicationRegistry_PackageFormatException"), new object[3] { ex3.Message, xmlLineInfo.LineNumber, xmlLineInfo.LinePosition }) : ((xmlLineInfo == null) ? importException.Message : string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ApplicationRegistry_PackageFormatException"), new object[3] { importException.Message, xmlLineInfo.LineNumber, xmlLineInfo.LinePosition })))));
		if (context.ImportedModel != null && (packageContents & PackageContents.Model) == PackageContents.Model)
		{
			ModelAccessor.Value.DeleteInternal(context.ImportedModel as ModelStruct, cascadeDelete: false, dbSessionWrapper);
			foreach (EntityStruct parsedEntityStruct in context.GetParsedEntityStructs())
			{
				CleanupEntity(parsedEntityStruct, dbSessionWrapper);
			}
			foreach (LobSystemStruct createdLobSystem in context.CreatedLobSystems)
			{
				try
				{
					LobSystemAccessor.Value.DeleteInternal(createdLobSystem, dbSessionWrapper);
				}
				catch (MetadataObjectNotFoundException)
				{
				}
			}
		}
		return text;
	}

	private static void CleanupEntity(EntityStruct entityStruct, DbSessionWrapper dbSessionWrapper)
	{
		MethodStruct[] methodsForDataClass = MethodAccessor.Value.GetMethodsForDataClass(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper);
		MethodInstanceStruct[] methodInstancesForDataClass = MethodInstanceAccessor.Value.GetMethodInstancesForDataClass(entityStruct.Id, entityStruct.PartitionId, dbSessionWrapper);
		MethodInstanceStruct[] array = methodInstancesForDataClass;
		foreach (MethodInstanceStruct methodInstanceStruct in array)
		{
			MethodInstanceAccessor.Value.DeleteInternal(methodInstanceStruct, dbSessionWrapper);
		}
		MethodStruct[] array2 = methodsForDataClass;
		foreach (MethodStruct methodStruct in array2)
		{
			MethodAccessor.Value.DeleteInternal(methodStruct, dbSessionWrapper);
		}
		EntityAccessor.Value.DeleteInternal(entityStruct, dbSessionWrapper);
	}

	public MetadataObjectStruct GetApplicationRegistryByPartitionId(Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		IDbCommand cmd = DbObjectFactory.Value.CreateProviderCommand("proc_ar_GetAdministrationMetadataCatalogByPartitionId", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, partitionId, cmd);
		MetadataObjectStruct[] array = CreateTStructs<MetadataObjectStruct>(dbSessionWrapper, cmd, withCount: false, partitionId);
		if (array.Length == 1)
		{
			return array[0];
		}
		throw new MetadataObjectNotFoundException(MetadataObjectType, string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_MetadataObjectNotFoundById"), new object[1] { partitionId.ToString() }));
	}

	public override MetadataObjectStruct GetMetadataObjectById(uint administrationMetadataCatalogStructId, bool performErrorCheck, Guid partitionId, DbSessionWrapper dbSessionWrapper)
	{
		return GetMetadataObjectById<AdministrationMetadataCatalogStruct>(administrationMetadataCatalogStructId, performErrorCheck, partitionId, "proc_ar_GetAdministrationMetadataCatalogById", dbSessionWrapper);
	}

	public override MetadataObjectStruct Create(MetadataObjectStruct rawValues, MetadataObjectStruct parentStruct, DbSessionWrapper dbSessionWrapper)
	{
		try
		{
			return GetApplicationRegistryByPartitionId(rawValues.PartitionId, dbSessionWrapper);
		}
		catch (MetadataObjectNotFoundException)
		{
			return ProvisionPartition(rawValues, dbSessionWrapper);
		}
	}

	public override void Delete(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		AdministrationMetadataCatalogStruct administrationMetadataCatalogStruct = metadataObjectStruct as AdministrationMetadataCatalogStruct;
		base.Delete((MetadataObjectStruct)administrationMetadataCatalogStruct, dbSessionWrapper);
		DeleteInternal(administrationMetadataCatalogStruct, dbSessionWrapper);
		InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.AllCaches | MetadataObjectConstants.CacheLineSelector.DatabaseBackedMetadataCatalogCache, administrationMetadataCatalogStruct.PartitionId, dbSessionWrapper);
	}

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
		PostDelete(dbCommand, administrationMetadataCatalogStruct, dbSessionWrapper);
	}

	public override MetadataObjectStruct Update(MetadataObjectStruct metadataObject, DbSessionWrapper dbSessionWrapper)
	{
		throw new NotSupportedException();
	}

	public override MetadataObjectStruct MergeXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct parentStruct, string settingId, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper)
	{
		return ModelAccessor.Value.MergeXml(xmlReader, parseContext, packageContents, parentStruct, settingId, bdcServiceApplication, callerCultureLcid, dbSessionWrapper);
	}

	public override MetadataObjectStruct ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct parentStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		return ReadXml(xmlReader, parseContext, packageContents, parentStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced, updateModel: false);
	}

	internal MetadataObjectStruct ReadXml(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct parentStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced, bool updateModel)
	{
		return ModelAccessor.Value.ReadXml(xmlReader, parseContext, packageContents, parentStruct, bdcServiceApplication, callerCultureLcid, dbSessionWrapper, sliced, updateModel);
	}

	internal override MetadataObjectStruct ReadXmlInternal(XmlReader xmlReader, ParseContext parseContext, PackageContents packageContents, MetadataObjectStruct parentStruct, BdcServiceApplication bdcServiceApplication, int callerCultureLcid, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		throw new InvalidProgramException();
	}

	public override void WriteXml(MetadataObjectStruct metadataObjectStruct, XmlWriter xmlWriter, PackageContents packageContents, string settingId, BdcServiceApplication bdcServiceApplication, DbSessionWrapper dbSessionWrapper, bool sliced)
	{
		ModelAccessor.Value.WriteXml(metadataObjectStruct, xmlWriter, packageContents, settingId, bdcServiceApplication, dbSessionWrapper, sliced);
	}

	protected override MetadataObjectStruct[] GetIndividuallySecurableMetadataObjectChildrenForMetadataObject(MetadataObjectStruct metadataObjectStruct, DbSessionWrapper dbSessionWrapper)
	{
		IList<MetadataObjectStruct> list = new List<MetadataObjectStruct>(5);
		ModelStruct[] modelsByName = ModelAccessor.Value.GetModelsByName("*", MetadataObjectConstants.MetadataObjectNameCultureInfo.LCID, metadataObjectStruct.PartitionId, dbSessionWrapper);
		foreach (ModelStruct item in modelsByName)
		{
			list.Add(item);
		}
		LobSystemStruct[] lobSystemsLikeName = LobSystemAccessor.Value.GetLobSystemsLikeName("*", MetadataObjectConstants.MetadataObjectNameCultureInfo.LCID, metadataObjectStruct.PartitionId, dbSessionWrapper);
		foreach (LobSystemStruct item2 in lobSystemsLikeName)
		{
			list.Add(item2);
		}
		MetadataObjectStruct[] array = new MetadataObjectStruct[list.Count];
		list.CopyTo(array, 0);
		return array;
	}

	protected internal override MetadataObjectStruct CreateStruct()
	{
		return new AdministrationMetadataCatalogStruct();
	}

	private void ActivateParsedEntities(ParseContext context, ModelStruct modelStruct, DbSessionWrapper dbSessionWrapper)
	{
		IList<EntityStruct> parsedEntityStructs = context.GetParsedEntityStructs();
		if (parsedEntityStructs.Count > 0)
		{
			EntityStruct[] entityStructs = new EntityStruct[parsedEntityStructs.Count];
			parsedEntityStructs.CopyTo(entityStructs, 0);
			ActivationErrorRecordStruct[] array = EntityAccessor.Value.BulkSwitchActiveOrValidateInternal(ref entityStructs, validate: false, modelStruct, dbSessionWrapper);
			ActivationErrorRecordStruct[] array2 = array;
			foreach (ActivationErrorRecordStruct activationErrorRecordStruct in array2)
			{
				context.AddError(ActivationError.CreateFrom(activationErrorRecordStruct).ToString());
			}
			if (array.Length > 0)
			{
				context.AddError(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_NotActivatedDuringPackageImport")));
			}
			if (entityStructs.Length > 0)
			{
				InvalidateDistributedCache(MetadataObjectConstants.CacheLineSelector.AllCaches, entityStructs[0].PartitionId, dbSessionWrapper);
			}
		}
	}

	private MetadataObjectStruct ProvisionPartition(MetadataObjectStruct rawValues, DbSessionWrapper dbSessionWrapper)
	{
		IDbCommand dbCommand = DbObjectFactory.Value.CreateProviderCommand("proc_ar_CreateAdministrationMetadataCatalog", dbSessionWrapper);
		DbObjectFactory.Value.CreateProviderDataParameter("@PartitionId", DbType.Guid, rawValues.PartitionId, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@CreatedId", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		DbObjectFactory.Value.CreateProviderDataParameter("@ErrorCode", DbType.Int32, DBNull.Value, ParameterDirection.Output, dbCommand);
		dbSessionWrapper.ExecuteNonQuery(dbCommand);
		int num = (int)((IDbDataParameter)dbCommand.Parameters["@ErrorCode"]).Value;
		uint num2 = 0u;
		switch (num)
		{
		case 0:
			num2 = Convert.ToUInt32((int)((IDbDataParameter)dbCommand.Parameters["@CreatedId"]).Value);
			return (AdministrationMetadataCatalogStruct)GetMetadataObjectById(num2, rawValues.PartitionId, dbSessionWrapper);
		case -1:
			throw new DuplicateMetadataObjectException(rawValues.Name, "name", MetadataObjectType);
		default:
			throw new MetadataException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_GenericSqlError"), new object[1] { num }), MetadataObjectType);
		}
	}
}
