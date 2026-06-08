using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200079F RID: 1951
	[Guid("7006C843-6931-4BF2-BFD8-8B62341D6C1B")]
	internal class SPComplianceResetTagJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x06004BD4 RID: 19412 RVA: 0x0024D4D6 File Offset: 0x0024B6D6
		public SPComplianceResetTagJobDefinition()
		{
		}

		// Token: 0x06004BD5 RID: 19413 RVA: 0x0024D4DE File Offset: 0x0024B6DE
		public SPComplianceResetTagJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x170014D6 RID: 5334
		// (get) Token: 0x06004BD6 RID: 19414 RVA: 0x0024D4E8 File Offset: 0x0024B6E8
		public override string DisplayName
		{
			get
			{
				return "UnTagDocumentswithDeletedComplianceTags";
			}
		}

		// Token: 0x170014D7 RID: 5335
		// (get) Token: 0x06004BD7 RID: 19415 RVA: 0x0024D4EF File Offset: 0x0024B6EF
		public override string Description
		{
			get
			{
				return "job to untag the documents with  compliance tags marked for deletion";
			}
		}

		// Token: 0x06004BD8 RID: 19416 RVA: 0x0024D4F6 File Offset: 0x0024B6F6
		public override void Execute(SPJobState jobState)
		{
			this.ExpectedEndTime = DateTime.Now + new TimeSpan(0, base.JobRunTime, 0);
			base.Execute(jobState);
		}

		// Token: 0x06004BD9 RID: 19417 RVA: 0x0024D51C File Offset: 0x0024B71C
		public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
		{
			if (jobState.ShouldStop)
			{
				return;
			}
			if (DateTime.Now > this.ExpectedEndTime)
			{
				ULS.SendTraceTag(18482393U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Untag the documents timer job time out before running on db  {0} ", new object[] { contentDatabase.Name });
				if (jobState != null)
				{
					jobState.Pause();
				}
				return;
			}
			contentDatabase.RemoveComplianceTagsMarkForDeletion();
			contentDatabase.UpdateComplianceTagsMarkForUpdate();
		}

		// Token: 0x04002EDE RID: 11998
		internal const string DefaultName = "job-untag-deletedcompliancetags";

		// Token: 0x04002EDF RID: 11999
		private DateTime ExpectedEndTime;
	}
}
