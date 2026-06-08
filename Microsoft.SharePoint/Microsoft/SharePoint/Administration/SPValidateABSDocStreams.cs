using System;
using System.Runtime.InteropServices;
using AbsBlobStore;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000706 RID: 1798
	[Guid("e1e911f9-60e0-4d0c-be5c-2d4e3f80c770")]
	internal class SPValidateABSDocStreams : SPContentDatabaseJobDefinition
	{
		// Token: 0x06004609 RID: 17929 RVA: 0x0022B4B2 File Offset: 0x002296B2
		public SPValidateABSDocStreams()
		{
		}

		// Token: 0x0600460A RID: 17930 RVA: 0x0022B4BA File Offset: 0x002296BA
		public SPValidateABSDocStreams(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x17001329 RID: 4905
		// (get) Token: 0x0600460B RID: 17931 RVA: 0x0022B4C4 File Offset: 0x002296C4
		public override string DisplayName
		{
			get
			{
				return "Validate ABS Locations";
			}
		}

		// Token: 0x1700132A RID: 4906
		// (get) Token: 0x0600460C RID: 17932 RVA: 0x0022B4CB File Offset: 0x002296CB
		public override string Description
		{
			get
			{
				return "job to validate the abs drained files.";
			}
		}

		// Token: 0x0600460D RID: 17933 RVA: 0x0022B4D2 File Offset: 0x002296D2
		public override void Execute(SPJobState jobState)
		{
			if (!SPRemoteBlobStorageSettings.AbsEnabled)
			{
				ULS.SendTraceTag(19714702U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "ABS Validation job enabled, but we are unable to get an AbsBlobStore.");
				return;
			}
			base.Execute(jobState);
		}

		// Token: 0x0600460E RID: 17934 RVA: 0x0022B4FC File Offset: 0x002296FC
		public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
		{
			if (jobState.ShouldStop)
			{
				return;
			}
			ValidateBlobsFixMode absValidateBlobsFixMode = contentDatabase.RemoteBlobStorageSettings.GetAbsValidateBlobsFixMode(contentDatabase);
			ULS.SendTraceTag(24700386U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Using [ValidateBlobsFixMode={0}] in [Database={1}]", new object[] { absValidateBlobsFixMode, contentDatabase.Name });
			if (absValidateBlobsFixMode == ValidateBlobsFixMode.None)
			{
				return;
			}
			int num = ((base.FetchLimit > 2147483647L) ? int.MaxValue : ((int)base.FetchLimit));
			contentDatabase.ValidateABSLocationOnBlobs(num, jobState);
		}

		// Token: 0x04002C70 RID: 11376
		internal const string DefaultName = "job-validate-docstreams-abs";
	}
}
