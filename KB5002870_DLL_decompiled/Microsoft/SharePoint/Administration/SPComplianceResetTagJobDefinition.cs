using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[Guid("7006C843-6931-4BF2-BFD8-8B62341D6C1B")]
internal class SPComplianceResetTagJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string DefaultName = "job-untag-deletedcompliancetags";

	private DateTime ExpectedEndTime;

	public override string DisplayName => "UnTagDocumentswithDeletedComplianceTags";

	public override string Description => "job to untag the documents with  compliance tags marked for deletion";

	public SPComplianceResetTagJobDefinition()
	{
	}

	public SPComplianceResetTagJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPJobState jobState)
	{
		ExpectedEndTime = DateTime.Now + new TimeSpan(0, base.JobRunTime, 0);
		base.Execute(jobState);
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		if (!jobState.ShouldStop)
		{
			if (DateTime.Now > ExpectedEndTime)
			{
				ULS.SendTraceTag(18482393u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Untag the documents timer job time out before running on db  {0} ", contentDatabase.Name);
				jobState?.Pause();
			}
			else
			{
				contentDatabase.RemoveComplianceTagsMarkForDeletion();
				contentDatabase.UpdateComplianceTagsMarkForUpdate();
			}
		}
	}
}
