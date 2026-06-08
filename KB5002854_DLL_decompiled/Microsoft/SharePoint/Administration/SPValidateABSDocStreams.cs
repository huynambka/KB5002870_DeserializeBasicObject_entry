using System.Runtime.InteropServices;
using AbsBlobStore;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[Guid("e1e911f9-60e0-4d0c-be5c-2d4e3f80c770")]
internal class SPValidateABSDocStreams : SPContentDatabaseJobDefinition
{
	internal const string DefaultName = "job-validate-docstreams-abs";

	public override string DisplayName => "Validate ABS Locations";

	public override string Description => "job to validate the abs drained files.";

	public SPValidateABSDocStreams()
	{
	}

	public SPValidateABSDocStreams(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPJobState jobState)
	{
		if (!SPRemoteBlobStorageSettings.AbsEnabled)
		{
			ULS.SendTraceTag(19714702u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "ABS Validation job enabled, but we are unable to get an AbsBlobStore.");
		}
		else
		{
			base.Execute(jobState);
		}
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		if (!jobState.ShouldStop)
		{
			ValidateBlobsFixMode absValidateBlobsFixMode = contentDatabase.RemoteBlobStorageSettings.GetAbsValidateBlobsFixMode(contentDatabase);
			ULS.SendTraceTag(24700386u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Using [ValidateBlobsFixMode={0}] in [Database={1}]", absValidateBlobsFixMode, contentDatabase.Name);
			if (absValidateBlobsFixMode != ValidateBlobsFixMode.None)
			{
				int batchLimit = (int)((base.FetchLimit > int.MaxValue) ? int.MaxValue : base.FetchLimit);
				contentDatabase.ValidateABSLocationOnBlobs(batchLimit, jobState);
			}
		}
	}
}
