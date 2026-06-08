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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AB0 RID: 2736
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("a44107c9-08d2-4751-92b2-667923b7fc04")]
	internal sealed class SPAntivirusScanningFullJob : SPDocumentFullProcessingJob
	{
		// Token: 0x06007428 RID: 29736 RVA: 0x0035799E File Offset: 0x00355B9E
		public SPAntivirusScanningFullJob()
		{
		}

		// Token: 0x06007429 RID: 29737 RVA: 0x003579A6 File Offset: 0x00355BA6
		internal SPAntivirusScanningFullJob(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x1700219D RID: 8605
		// (get) Token: 0x0600742A RID: 29738 RVA: 0x003579B0 File Offset: 0x00355BB0
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPAntivirusScanningFullJobTitle", new object[0]);
			}
		}

		// Token: 0x1700219E RID: 8606
		// (get) Token: 0x0600742B RID: 29739 RVA: 0x003579C2 File Offset: 0x00355BC2
		protected override bool GuaranteeReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600742C RID: 29740 RVA: 0x003579C8 File Offset: 0x00355BC8
		protected override void OnPreCreate()
		{
			base.OnPreCreate();
			SPFarmInitializationSettings initializationSettings = base.Farm.InitializationSettings;
			if (initializationSettings.ContainsKey("AntivirusSettings_SPAntivirusScanningFullJob_IsDisabled"))
			{
				base.IsDisabled = initializationSettings.GetValue<bool>("AntivirusSettings_SPAntivirusScanningFullJob_IsDisabled");
				base.Schedule = SPSchedule.FromString(string.Format(CultureInfo.InvariantCulture, "every {0} minutes", new object[] { initializationSettings.GetValue<int>("AntivirusSettings_SPAntivirusScanningFullJob_JobSchedule") }));
				base.JobRunTime = initializationSettings.GetValue<int>("AntivirusSettings_SPAntivirusScanningFullJob_JobRunTime");
			}
		}

		// Token: 0x0600742D RID: 29741 RVA: 0x00357A4C File Offset: 0x00355C4C
		protected override SPSqlCommand CreateFilterQuery(SPContentDatabase database, string tableName, IList<object> nextValues)
		{
			StringComparer invariantCultureIgnoreCase = StringComparer.InvariantCultureIgnoreCase;
			bool flag = nextValues != null && nextValues.Count != 0;
			SPAntivirusSettings antivirusSettings = database.WebApplication.WebService.AntivirusSettings;
			SPSqlCommand spsqlCommand;
			if (invariantCultureIgnoreCase.Equals(tableName, "AllDocVersions"))
			{
				spsqlCommand = SPStoredProceduresContent.proc_GetAllDocVersionsForVirusScan(new Guid?(flag ? ((Guid)nextValues[0]) : Guid.Empty), new Guid?(flag ? ((Guid)nextValues[1]) : Guid.Empty), new int?(flag ? ((int)nextValues[2]) : 0), new long?(base.FetchLimit), new int?(antivirusSettings.VendorId), new long?(antivirusSettings.MaxScanFileSize));
				SqlParameterCollection parameters = spsqlCommand.Parameters;
				if (!database.SupportsAVMaxFileSize)
				{
					parameters.RemoveAt("@MaxFileSize");
				}
			}
			else
			{
				spsqlCommand = SPStoredProceduresContent.proc_GetAllDocsForVirusScan(new Guid?(flag ? ((Guid)nextValues[0]) : Guid.Empty), flag ? ((byte[])nextValues[1]) : new byte[0], new Guid?(flag ? ((Guid)nextValues[2]) : Guid.Empty), new Guid?(flag ? ((Guid)nextValues[3]) : Guid.Empty), new byte?(flag ? ((byte)nextValues[4]) : 0), new long?(base.FetchLimit), new int?(antivirusSettings.VendorId), new long?(antivirusSettings.MaxScanFileSize));
				SqlParameterCollection parameters2 = spsqlCommand.Parameters;
				if (!database.SupportsAVMaxFileSize)
				{
					parameters2.RemoveAt("@MaxFileSize");
				}
			}
			return spsqlCommand;
		}

		// Token: 0x0600742E RID: 29742 RVA: 0x00357C4C File Offset: 0x00355E4C
		protected override void Process(SPFileSlim doc, SPContentDatabase database)
		{
			SPAntiVirusScanningJobAuditScope.ApplyAuditScopes(doc, delegate
			{
				using (Stream stream = doc.OpenBinaryStream((OpenBinaryFlags)1155))
				{
					if (stream != null)
					{
						SPAntivirusScanningChangeJob.CheckForZeroes("SPAntivirusScanningFullJob", doc, stream);
					}
				}
			});
		}

		// Token: 0x0600742F RID: 29743 RVA: 0x00357C80 File Offset: 0x00355E80
		internal override void OnError(SPContentDatabase database, Guid siteId, Guid docId, int histVersion, Exception ex)
		{
			if (SPAntivirusScanningChangeJob.IsFileNotFoundException(ex) || ex is DirectoryNotFoundException)
			{
				ULS.SendTraceTag(7971479U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "File has been deleted before processing - [Database={0}][SiteId={1}][DocId={2}][HistVer={3}]", new object[] { database.Name, siteId, docId, histVersion });
				return;
			}
			ULSEvent.eventWSS_ScanFailureOnFile.Send(base.GetType().FullName, string.Format(CultureInfo.InvariantCulture, "[Database={0}][SiteId={1}][DocId={2}][HistVer={3}]", new object[] { database.Name, siteId, docId, histVersion }), ex.ToString());
		}

		// Token: 0x06007430 RID: 29744 RVA: 0x00357D3C File Offset: 0x00355F3C
		internal override void OnError(SPContentDatabase database, Guid siteId, Guid docId, SPFileLevel level, Exception ex)
		{
			if (SPAntivirusScanningChangeJob.IsFileNotFoundException(ex))
			{
				return;
			}
			ULSEvent.eventWSS_ScanFailureOnFile.Send(base.GetType().FullName, string.Format(CultureInfo.InvariantCulture, "[Database={0}][SiteId={1}][DocId={2}][Level={3}]", new object[] { database.Name, siteId, docId, level }), ex.ToString());
		}

		// Token: 0x04004331 RID: 17201
		internal const string DefaultName = "job-antivirus-scanfull";
	}
}
