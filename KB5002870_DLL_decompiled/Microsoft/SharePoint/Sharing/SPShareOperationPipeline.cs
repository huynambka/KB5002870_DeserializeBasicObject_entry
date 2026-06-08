using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing;

internal class SPShareOperationPipeline
{
	private ExceptionDispatchInfo PipelineException { get; set; }

	public List<ISPShareOperationsModule> Modules { get; private set; }

	public SPSharePipelineWorkingObject Workspace { get; private set; }

	public SPShareOperationPipeline()
	{
		Modules = new List<ISPShareOperationsModule>();
		Workspace = new SPSharePipelineWorkingObject();
	}

	public bool Process()
	{
		bool result = false;
		if (Workspace.SharingManager != null && Workspace.SharingManager.SystemWeb != null && !SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive())
		{
			SPWeb systemWeb = Workspace.SharingManager.SystemWeb;
			bool allowUnsafeUpdates = systemWeb.AllowUnsafeUpdates;
			try
			{
				systemWeb.AllowUnsafeUpdates = true;
				Workspace.SystemWeb = systemWeb;
				result = ProcessInternal();
			}
			finally
			{
				Workspace.SystemWeb = null;
				systemWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}
		else
		{
			SPWeb sPWeb = ((Workspace.SharedObject != null) ? Workspace.SharedObject.Web : ((Workspace.Share != null) ? Workspace.Share.Web : null));
			if (sPWeb == null)
			{
				result = ProcessInternal();
			}
			else
			{
				bool allowUnsafeUpdates2 = sPWeb.AllowUnsafeUpdates;
				try
				{
					sPWeb.AllowUnsafeUpdates = true;
					SPSecurity.RunWithSystemSiteAndWeb(sPWeb, delegate(SPSite systemSite, SPWeb systemWeb2)
					{
						Workspace.SystemWeb = systemWeb2;
						result = ProcessInternal();
					});
				}
				finally
				{
					Workspace.SystemWeb = null;
					sPWeb.AllowUnsafeUpdates = allowUnsafeUpdates2;
				}
			}
		}
		return result;
	}

	public bool ProcessInternal()
	{
		ULS.SendTraceTag(19736287u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareOperationPipeline - Pipeline operations started.");
		bool flag = true;
		int i;
		for (i = 0; i < Modules.Count; i++)
		{
			ISPShareOperationsModule iSPShareOperationsModule = Modules[i];
			try
			{
				ULS.SendTraceTag(20714823u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareOperationPipeline::Process - Processing {0} module.", iSPShareOperationsModule.Name);
				if (!iSPShareOperationsModule.Process(Workspace))
				{
					ULS.SendTraceTag(19522976u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareOperationPipeline::Process - Failed during pipeline processing of {0} module.", iSPShareOperationsModule.Name);
					flag = false;
					break;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19522977u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareOperationPipeline::Process - Failed during pipeline processing of {0} module. Exception: {1}", iSPShareOperationsModule.Name, ex);
				flag = false;
				PipelineException = ExceptionDispatchInfo.Capture(ex);
				break;
			}
		}
		if (!flag)
		{
			int num = 0;
			for (int num2 = i; num2 >= 0; num2--)
			{
				ISPShareOperationsModule iSPShareOperationsModule2 = Modules[num2];
				try
				{
					ULS.SendTraceTag(20714824u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareOperationPipeline::Rollback - Rolling back {0} module.", iSPShareOperationsModule2.Name);
					if (!iSPShareOperationsModule2.RollBack(Workspace))
					{
						ULS.SendTraceTag(19522978u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareOperationPipeline::Rollback - Failed during pipeline rollback of {0} module.", iSPShareOperationsModule2.Name);
						num++;
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(19522979u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareOperationPipeline::Rollback - Failed during pipeline rollback of {0} module. Exception: {1}", iSPShareOperationsModule2.Name, ex2);
					num++;
				}
			}
			if (num == 0)
			{
				ULS.SendTraceTag(19736288u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareOperationPipeline - Pipeline successfully completed rollback of all {0} module(s) processed.", i + 1);
			}
			else
			{
				ULS.SendTraceTag(19736289u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareOperationPipeline - Pipeline completed rollback of {0} of the {1} module(s) processed.", i + 1 - num, i + 1);
			}
		}
		else
		{
			ULS.SendTraceTag(19736290u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareOperationPipeline - Pipeline successfully completed operations on all {0} module(s).", i);
		}
		if (PipelineException != null)
		{
			PipelineException.Throw();
		}
		return flag;
	}
}
