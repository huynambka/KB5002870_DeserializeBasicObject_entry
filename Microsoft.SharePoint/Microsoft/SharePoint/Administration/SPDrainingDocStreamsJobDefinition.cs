using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020006FB RID: 1787
	[Guid("1F115982-742A-468B-9ACE-046C5E9B3656")]
	internal class SPDrainingDocStreamsJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x060045AA RID: 17834 RVA: 0x00229FEB File Offset: 0x002281EB
		public SPDrainingDocStreamsJobDefinition()
		{
		}

		// Token: 0x060045AB RID: 17835 RVA: 0x00229FF3 File Offset: 0x002281F3
		public SPDrainingDocStreamsJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x17001305 RID: 4869
		// (get) Token: 0x060045AC RID: 17836 RVA: 0x00229FFD File Offset: 0x002281FD
		public override string DisplayName
		{
			get
			{
				return "DrainInlineStreams";
			}
		}

		// Token: 0x17001306 RID: 4870
		// (get) Token: 0x060045AD RID: 17837 RVA: 0x0022A004 File Offset: 0x00228204
		public override string Description
		{
			get
			{
				return "job to move the inline streams to abs";
			}
		}

		// Token: 0x060045AE RID: 17838 RVA: 0x0022A00C File Offset: 0x0022820C
		public override void Execute(SPJobState jobState)
		{
			if (!SPRemoteBlobStorageSettings.AbsEnabled)
			{
				ULS.SendTraceTag(5894922U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "ABS Draining job enabled, but we are unable to get an AbsBlobStore.");
				return;
			}
			if (SPFarm.Local.ServerDebugFlags.Contains(6015))
			{
				ULS.SendTraceTag(19994439U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Someone enabled the leave content in during drain debug flag!");
				throw new SPException("Someone enabled the leave content in during drain debug flag!");
			}
			using (this.AbsHashChecker = new SPABSHashChecker())
			{
				this.ExpectedEndTime = DateTime.Now + new TimeSpan(0, base.JobRunTime, 0);
				base.Execute(jobState);
			}
			this.AbsHashChecker = null;
		}

		// Token: 0x060045AF RID: 17839 RVA: 0x0022A0C4 File Offset: 0x002282C4
		public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
		{
			if (jobState.ShouldStop)
			{
				return;
			}
			if (DateTime.Now > this.ExpectedEndTime)
			{
				if (jobState != null)
				{
					jobState.Pause();
				}
				return;
			}
			contentDatabase.DrainStreamsToABSStore(this.AbsHashChecker, base.FetchLimit, jobState);
		}

		// Token: 0x04002C3B RID: 11323
		internal const string DefaultName = "job-drain-docstreams-abs";

		// Token: 0x04002C3C RID: 11324
		private DateTime ExpectedEndTime;

		// Token: 0x04002C3D RID: 11325
		private SPABSHashChecker AbsHashChecker;
	}
}
