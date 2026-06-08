using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Reporting.ReportingSystemMetadata;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal interface IODataContext
{
	SPSite Site { get; }

	Guid CorrelationId { get; }

	IPSError Error { get; }

	Guid TrackingId { get; }

	ICustomFieldDataFactory CustomFieldDataFactory { get; }

	CultureInfo LanguageCulture { get; }

	List<int> PSLanguages { get; }

	string Version { get; }

	IProjectServerSqlSessionProvider SessionProvider { get; }

	string ReportingSchema { get; }

	DAL DalContext { get; }

	IProjectServerDataReader GetCollectionData(OdataSqlCommand commandInfo);

	List<CustomField> GetAllCustomFieldsInfo();
}
