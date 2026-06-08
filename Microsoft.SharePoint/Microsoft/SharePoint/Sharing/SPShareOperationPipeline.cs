using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001EAD RID: 7853
	internal class SPShareOperationPipeline
	{
		// Token: 0x17005E6B RID: 24171
		// (get) Token: 0x06013718 RID: 79640 RVA: 0x0077C8CA File Offset: 0x0077AACA
		// (set) Token: 0x06013719 RID: 79641 RVA: 0x0077C8D2 File Offset: 0x0077AAD2
		private ExceptionDispatchInfo PipelineException { get; set; }

		// Token: 0x17005E6C RID: 24172
		// (get) Token: 0x0601371A RID: 79642 RVA: 0x0077C8DB File Offset: 0x0077AADB
		// (set) Token: 0x0601371B RID: 79643 RVA: 0x0077C8E3 File Offset: 0x0077AAE3
		public List<ISPShareOperationsModule> Modules { get; private set; }

		// Token: 0x17005E6D RID: 24173
		// (get) Token: 0x0601371C RID: 79644 RVA: 0x0077C8EC File Offset: 0x0077AAEC
		// (set) Token: 0x0601371D RID: 79645 RVA: 0x0077C8F4 File Offset: 0x0077AAF4
		public SPSharePipelineWorkingObject Workspace { get; private set; }

		// Token: 0x0601371E RID: 79646 RVA: 0x0077C8FD File Offset: 0x0077AAFD
		public SPShareOperationPipeline()
		{
			this.Modules = new List<ISPShareOperationsModule>();
			this.Workspace = new SPSharePipelineWorkingObject();
		}

		// Token: 0x0601371F RID: 79647 RVA: 0x0077C948 File Offset: 0x0077AB48
		public bool Process()
		{
			bool result = false;
			if (this.Workspace.SharingManager != null && this.Workspace.SharingManager.SystemWeb != null && !SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive())
			{
				SPWeb systemWeb2 = this.Workspace.SharingManager.SystemWeb;
				bool allowUnsafeUpdates = systemWeb2.AllowUnsafeUpdates;
				try
				{
					systemWeb2.AllowUnsafeUpdates = true;
					this.Workspace.SystemWeb = systemWeb2;
					result = this.ProcessInternal();
					goto IL_0122;
				}
				finally
				{
					this.Workspace.SystemWeb = null;
					systemWeb2.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
			}
			SPWeb spweb = ((this.Workspace.SharedObject != null) ? this.Workspace.SharedObject.Web : ((this.Workspace.Share != null) ? this.Workspace.Share.Web : null));
			if (spweb == null)
			{
				result = this.ProcessInternal();
			}
			else
			{
				bool allowUnsafeUpdates2 = spweb.AllowUnsafeUpdates;
				try
				{
					spweb.AllowUnsafeUpdates = true;
					SPSecurity.RunWithSystemSiteAndWeb(spweb, delegate(SPSite systemSite, SPWeb systemWeb)
					{
						this.Workspace.SystemWeb = systemWeb;
						result = this.ProcessInternal();
					});
				}
				finally
				{
					this.Workspace.SystemWeb = null;
					spweb.AllowUnsafeUpdates = allowUnsafeUpdates2;
				}
			}
			IL_0122:
			return result;
		}

		// Token: 0x06013720 RID: 79648 RVA: 0x0077CA9C File Offset: 0x0077AC9C
		public bool ProcessInternal()
		{
			ULS.SendTraceTag(19736287U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareOperationPipeline - Pipeline operations started.");
			bool flag = true;
			int i;
			for (i = 0; i < this.Modules.Count; i++)
			{
				ISPShareOperationsModule ispshareOperationsModule = this.Modules[i];
				try
				{
					ULS.SendTraceTag(20714823U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareOperationPipeline::Process - Processing {0} module.", new object[] { ispshareOperationsModule.Name });
					if (!ispshareOperationsModule.Process(this.Workspace))
					{
						ULS.SendTraceTag(19522976U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareOperationPipeline::Process - Failed during pipeline processing of {0} module.", new object[] { ispshareOperationsModule.Name });
						flag = false;
						break;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(19522977U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareOperationPipeline::Process - Failed during pipeline processing of {0} module. Exception: {1}", new object[] { ispshareOperationsModule.Name, ex });
					flag = false;
					this.PipelineException = ExceptionDispatchInfo.Capture(ex);
					break;
				}
			}
			if (!flag)
			{
				int num = 0;
				for (int j = i; j >= 0; j--)
				{
					ISPShareOperationsModule ispshareOperationsModule2 = this.Modules[j];
					try
					{
						ULS.SendTraceTag(20714824U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareOperationPipeline::Rollback - Rolling back {0} module.", new object[] { ispshareOperationsModule2.Name });
						if (!ispshareOperationsModule2.RollBack(this.Workspace))
						{
							ULS.SendTraceTag(19522978U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareOperationPipeline::Rollback - Failed during pipeline rollback of {0} module.", new object[] { ispshareOperationsModule2.Name });
							num++;
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(19522979U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareOperationPipeline::Rollback - Failed during pipeline rollback of {0} module. Exception: {1}", new object[] { ispshareOperationsModule2.Name, ex2 });
						num++;
					}
				}
				if (num == 0)
				{
					ULS.SendTraceTag(19736288U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareOperationPipeline - Pipeline successfully completed rollback of all {0} module(s) processed.", new object[] { i + 1 });
				}
				else
				{
					ULS.SendTraceTag(19736289U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareOperationPipeline - Pipeline completed rollback of {0} of the {1} module(s) processed.", new object[]
					{
						i + 1 - num,
						i + 1
					});
				}
			}
			else
			{
				ULS.SendTraceTag(19736290U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareOperationPipeline - Pipeline successfully completed operations on all {0} module(s).", new object[] { i });
			}
			if (this.PipelineException != null)
			{
				this.PipelineException.Throw();
			}
			return flag;
		}
	}
}
