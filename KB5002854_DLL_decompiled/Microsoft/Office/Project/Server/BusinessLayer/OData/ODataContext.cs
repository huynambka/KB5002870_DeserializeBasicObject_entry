using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Project.Reporting.ReportingSystemMetadata;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class ODataContext : IODataContext
{
	private ICustomFieldDataFactory cfDataFactory;

	private ODataBO oDataBO;

	public SPSite Site { get; private set; }

	public Guid CorrelationId { get; private set; }

	public IPSError Error { get; private set; }

	public Guid TrackingId { get; private set; }

	public ICustomFieldDataFactory CustomFieldDataFactory => cfDataFactory;

	public CultureInfo LanguageCulture { get; private set; }

	public List<int> PSLanguages { get; private set; }

	public string Version { get; private set; }

	public IProjectServerSqlSessionProvider SessionProvider { get; private set; }

	public string ReportingSchema { get; private set; }

	public DAL DalContext { get; private set; }

	protected ODataContext(IPlatformContext platformContext, string version, string uiLanguage)
	{
		Site = platformContext.Site;
		CorrelationId = platformContext.CorrelationId;
		Error = platformContext.Error;
		TrackingId = platformContext.TrackingId;
		LanguageCulture = CultureInfo.GetCultureInfo(uiLanguage);
		Version = version;
		SessionProvider = platformContext.Dal;
		SetPSLanguages(platformContext);
		oDataBO = new ODataBO(platformContext);
		DalContext = platformContext.Dal;
		cfDataFactory = InitializeCustomFieldDataFactory();
		ReportingSchema = DataStoreEnum.ReportingStore.GetSchemaName(platformContext.Dal);
	}

	public static IODataContext GetInstance(IPlatformContext platformContext, string version, string uiLanguage)
	{
		platformContext.Error.SendTraceTag(82574u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Instantiating ODATA context");
		ODataContext result = new ODataContext(platformContext, version, uiLanguage);
		platformContext.Error.SendTraceTag(82575u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Successfully instantiated ODATA context");
		return result;
	}

	public IProjectServerDataReader GetCollectionData(OdataSqlCommand commandInfo)
	{
		Error.SendTraceTag(307780u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Medium, "Executing SQL statement: {0}", commandInfo.CommandTextString);
		return oDataBO.GetODataCollectionData(commandInfo);
	}

	public List<CustomField> GetAllCustomFieldsInfo()
	{
		return oDataBO.GetAllCustomFieldsInfo();
	}

	protected virtual ICustomFieldDataFactory InitializeCustomFieldDataFactory()
	{
		return Microsoft.Office.Project.Server.BusinessLayer.OData.CustomFieldDataFactory.GetInstance(this);
	}

	private void SetPSLanguages(IPlatformContext platformContext)
	{
		ProjectInstance projectInstance = platformContext.GetProjectInstance();
		try
		{
			PSLanguages = projectInstance.GetInstalledLanguages();
		}
		catch (SqlException ex)
		{
			ULS.SendExceptionTag(1111061u, ULSCat.msoulscat_PS_OData, ex, "SQL Exception in getting the installed languages");
		}
		if (PSLanguages == null)
		{
			ULS.SendTraceTag(856711u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.High, "GetInstalledLanguages is null");
		}
	}
}
