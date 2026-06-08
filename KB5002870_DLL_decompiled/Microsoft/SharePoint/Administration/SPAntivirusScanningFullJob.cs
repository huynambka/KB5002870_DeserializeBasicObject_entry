using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("a44107c9-08d2-4751-92b2-667923b7fc04")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class SPAntivirusScanningFullJob : SPDocumentFullProcessingJob
{
	internal const string DefaultName = "job-antivirus-scanfull";

	public override string DisplayName => SPResource.GetString("SPAntivirusScanningFullJobTitle");

	protected override bool GuaranteeReadOnly => true;

	public SPAntivirusScanningFullJob()
	{
	}

	internal SPAntivirusScanningFullJob(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	protected override void OnPreCreate()
	{
		base.OnPreCreate();
		SPFarmInitializationSettings initializationSettings = base.Farm.InitializationSettings;
		if (initializationSettings.ContainsKey("AntivirusSettings_SPAntivirusScanningFullJob_IsDisabled"))
		{
			base.IsDisabled = initializationSettings.GetValue<bool>("AntivirusSettings_SPAntivirusScanningFullJob_IsDisabled");
			base.Schedule = SPSchedule.FromString(string.Format(CultureInfo.InvariantCulture, "every {0} minutes", new object[1] { initializationSettings.GetValue<int>("AntivirusSettings_SPAntivirusScanningFullJob_JobSchedule") }));
			base.JobRunTime = initializationSettings.GetValue<int>("AntivirusSettings_SPAntivirusScanningFullJob_JobRunTime");
		}
	}

	protected override SPSqlCommand CreateFilterQuery(SPContentDatabase database, string tableName, IList<object> nextValues)
	{
		StringComparer invariantCultureIgnoreCase = StringComparer.InvariantCultureIgnoreCase;
		bool flag = nextValues != null && nextValues.Count != 0;
		SPAntivirusSettings antivirusSettings = database.WebApplication.WebService.AntivirusSettings;
		SPSqlCommand sPSqlCommand = null;
		if (invariantCultureIgnoreCase.Equals(tableName, "AllDocVersions"))
		{
			sPSqlCommand = SPStoredProceduresContent.proc_GetAllDocVersionsForVirusScan(flag ? ((Guid)nextValues[0]) : Guid.Empty, flag ? ((Guid)nextValues[1]) : Guid.Empty, flag ? ((int)nextValues[2]) : 0, base.FetchLimit, antivirusSettings.VendorId, antivirusSettings.MaxScanFileSize);
			SqlParameterCollection parameters = sPSqlCommand.Parameters;
			if (!database.SupportsAVMaxFileSize)
			{
				parameters.RemoveAt("@MaxFileSize");
			}
		}
		else
		{
			sPSqlCommand = SPStoredProceduresContent.proc_GetAllDocsForVirusScan(flag ? ((Guid)nextValues[0]) : Guid.Empty, flag ? ((byte[])nextValues[1]) : new byte[0], flag ? ((Guid)nextValues[2]) : Guid.Empty, flag ? ((Guid)nextValues[3]) : Guid.Empty, (byte)(flag ? ((byte)nextValues[4]) : 0), base.FetchLimit, antivirusSettings.VendorId, antivirusSettings.MaxScanFileSize);
			SqlParameterCollection parameters2 = sPSqlCommand.Parameters;
			if (!database.SupportsAVMaxFileSize)
			{
				parameters2.RemoveAt("@MaxFileSize");
			}
		}
		return sPSqlCommand;
	}

	protected override void Process(SPFileSlim doc, SPContentDatabase database)
	{
		SPAntiVirusScanningJobAuditScope.ApplyAuditScopes(doc, delegate
		{
			using Stream stream = doc.OpenBinaryStream((OpenBinaryFlags)1155);
			if (stream != null)
			{
				SPAntivirusScanningChangeJob.CheckForZeroes("SPAntivirusScanningFullJob", doc, stream);
			}
		});
	}

	internal override void OnError(SPContentDatabase database, Guid siteId, Guid docId, int histVersion, Exception ex)
	{
		if (SPAntivirusScanningChangeJob.IsFileNotFoundException(ex) || ex is DirectoryNotFoundException)
		{
			ULS.SendTraceTag(7971479u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "File has been deleted before processing - [Database={0}][SiteId={1}][DocId={2}][HistVer={3}]", database.Name, siteId, docId, histVersion);
		}
		else
		{
			ULSEvent.eventWSS_ScanFailureOnFile.Send(GetType().FullName, string.Format(CultureInfo.InvariantCulture, "[Database={0}][SiteId={1}][DocId={2}][HistVer={3}]", database.Name, siteId, docId, histVersion), ex.ToString());
		}
	}

	internal override void OnError(SPContentDatabase database, Guid siteId, Guid docId, SPFileLevel level, Exception ex)
	{
		if (!SPAntivirusScanningChangeJob.IsFileNotFoundException(ex))
		{
			ULSEvent.eventWSS_ScanFailureOnFile.Send(GetType().FullName, string.Format(CultureInfo.InvariantCulture, "[Database={0}][SiteId={1}][DocId={2}][Level={3}]", database.Name, siteId, docId, level), ex.ToString());
		}
	}
}
