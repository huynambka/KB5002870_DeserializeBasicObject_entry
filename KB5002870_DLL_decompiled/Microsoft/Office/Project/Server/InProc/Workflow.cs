using System;
using System.Globalization;
using System.Security.Principal;
using System.Threading;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.InProc;

public class Workflow : BusinessObjectWrapperBase, IDisposable
{
	public Workflow(string siteUrl)
		: base(siteUrl)
	{
	}

	public Workflow(string siteUrl, IIdentity explicitIdentity)
		: base(siteUrl, explicitIdentity)
	{
	}

	public Workflow(IPSContextInfoInternal contextInfo)
		: base(contextInfo)
	{
	}

	public void Dispose()
	{
		Dispose(bDisposing: true);
		GC.SuppressFinalize(this);
	}

	public virtual WorkflowDataSet ReadWorkflowPhaseList()
	{
		WorkflowDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadWorkflowPhaseList", false, true, PSSecurityGlobalPermission.ManageWorkflow))
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				result = workflow.ReadWorkflowPhaseList();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.ReadWorkflowPhaseList");
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
		return result;
	}

	public virtual WorkflowDataSet ElevatedReadWorkflowPhaseList()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		WorkflowDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadWorkflowPhaseList();
		});
		return retval;
	}

	public virtual WorkflowDataSet ReadWorkflowPhase(Guid workflowPhaseUid)
	{
		WorkflowDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadWorkflowPhase", false, true, PSSecurityGlobalPermission.ManageWorkflow))
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				result = workflow.ReadWorkflowPhase(workflowPhaseUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.ReadWorkflowPhase");
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
		return result;
	}

	public virtual WorkflowDataSet ElevatedReadWorkflowPhase(Guid workflowPhaseUid)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		WorkflowDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadWorkflowPhase(workflowPhaseUid);
		});
		return retval;
	}

	public virtual void CreateWorkflowPhase(WorkflowDataSet workflowDS)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "CreateWorkflowPhase", false, true, PSSecurityGlobalPermission.ManageWorkflow))
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				workflow.CreateWorkflowPhase(workflowDS);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.CreateWorkflowPhase");
				return;
			}
			throw;
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
	}

	public virtual void ElevatedCreateWorkflowPhase(WorkflowDataSet workflowDS)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			CreateWorkflowPhase(workflowDS);
		});
	}

	public virtual WorkflowDataSet UpdateWorkflowPhase(WorkflowDataSet workflowDS)
	{
		WorkflowDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "UpdateWorkflowPhase", false, true, PSSecurityGlobalPermission.ManageWorkflow))
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				result = workflow.UpdateWorkflowPhase(workflowDS);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.UpdateWorkflowPhase");
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
		return result;
	}

	public virtual WorkflowDataSet ElevatedUpdateWorkflowPhase(WorkflowDataSet workflowDS)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		WorkflowDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = UpdateWorkflowPhase(workflowDS);
		});
		return retval;
	}

	public virtual void DeleteWorkflowPhases(Guid[] workflowPhaseUid)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "DeleteWorkflowPhases", false, true, PSSecurityGlobalPermission.ManageWorkflow))
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				workflow.DeleteWorkflowPhases(workflowPhaseUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.DeleteWorkflowPhases");
				return;
			}
			throw;
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
	}

	public virtual void ElevatedDeleteWorkflowPhases(Guid[] workflowPhaseUid)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			DeleteWorkflowPhases(workflowPhaseUid);
		});
	}

	public virtual WorkflowDataSet ReadWorkflowStageList()
	{
		WorkflowDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadWorkflowStageList", false, true, PSSecurityGlobalPermission.ManageWorkflow))
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				result = workflow.ReadWorkflowStageList();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.ReadWorkflowStageList");
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
		return result;
	}

	public virtual WorkflowDataSet ElevatedReadWorkflowStageList()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		WorkflowDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadWorkflowStageList();
		});
		return retval;
	}

	public virtual WorkflowDataSet ReadWorkflowStage(Guid workflowStageUid)
	{
		WorkflowDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadWorkflowStage", false, true, PSSecurityGlobalPermission.ManageWorkflow))
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				result = workflow.ReadWorkflowStage(workflowStageUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.ReadWorkflowStage");
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
		return result;
	}

	public virtual WorkflowDataSet ElevatedReadWorkflowStage(Guid workflowStageUid)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		WorkflowDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadWorkflowStage(workflowStageUid);
		});
		return retval;
	}

	public virtual void CreateWorkflowStage(WorkflowDataSet workflowDS)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "CreateWorkflowStage", false, true, PSSecurityGlobalPermission.ManageWorkflow))
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				workflow.CreateWorkflowStage(workflowDS);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.CreateWorkflowStage");
				return;
			}
			throw;
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
	}

	public virtual void ElevatedCreateWorkflowStage(WorkflowDataSet workflowDS)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			CreateWorkflowStage(workflowDS);
		});
	}

	public virtual WorkflowDataSet UpdateWorkflowStage(WorkflowDataSet workflowDS)
	{
		WorkflowDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "UpdateWorkflowStage", false, true, PSSecurityGlobalPermission.ManageWorkflow))
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				result = workflow.UpdateWorkflowStage(workflowDS);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.UpdateWorkflowStage");
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
		return result;
	}

	public virtual WorkflowDataSet ElevatedUpdateWorkflowStage(WorkflowDataSet workflowDS)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		WorkflowDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = UpdateWorkflowStage(workflowDS);
		});
		return retval;
	}

	public virtual void DeleteWorkflowStages(Guid[] workflowStageUid)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "DeleteWorkflowStages", false, true, PSSecurityGlobalPermission.ManageWorkflow))
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				workflow.DeleteWorkflowStages(workflowStageUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.DeleteWorkflowStages");
				return;
			}
			throw;
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
	}

	public virtual void ElevatedDeleteWorkflowStages(Guid[] workflowStageUid)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			DeleteWorkflowStages(workflowStageUid);
		});
	}

	public virtual void RunProjectWorkflow(Guid projectUid)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null)
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				workflow.RunProjectWorkflow(projectUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.RunProjectWorkflow");
				return;
			}
			throw;
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
	}

	public virtual void ElevatedRunProjectWorkflow(Guid projectUid)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			RunProjectWorkflow(projectUid);
		});
	}

	public virtual WorkflowDataSet ReadWorkflows()
	{
		WorkflowDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadWorkflows", false, true, PSSecurityGlobalPermission.LogOn))
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				result = workflow.ReadWorkflows();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.ReadWorkflows");
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
		return result;
	}

	public virtual WorkflowDataSet ElevatedReadWorkflows()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		WorkflowDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadWorkflows();
		});
		return retval;
	}

	public virtual WorkflowDataSet ReadWorkflowStatus(Guid projUid, bool readAllStagesAndPhases)
	{
		WorkflowDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null)
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				result = workflow.ReadWorkflowStatus(projUid, readAllStagesAndPhases);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.ReadWorkflowStatus");
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
		return result;
	}

	public virtual WorkflowDataSet ElevatedReadWorkflowStatus(Guid projUid, bool readAllStagesAndPhases)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		WorkflowDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadWorkflowStatus(projUid, readAllStagesAndPhases);
		});
		return retval;
	}

	public virtual ResourceDataSet ReadWorkflowProxyUser()
	{
		ResourceDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadWorkflowProxyUser", true, true))
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				result = workflow.ReadWorkflowProxyUser();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.ReadWorkflowProxyUser");
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
		return result;
	}

	public virtual ResourceDataSet ElevatedReadWorkflowProxyUser()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		ResourceDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadWorkflowProxyUser();
		});
		return retval;
	}

	public virtual void UpdateWorkflowProxyUser(Guid resUid)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "UpdateWorkflowProxyUser", true, true))
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				workflow.UpdateWorkflowProxyUser(resUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.UpdateWorkflowProxyUser");
				return;
			}
			throw;
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
	}

	public virtual void ElevatedUpdateWorkflowProxyUser(Guid resUid)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			UpdateWorkflowProxyUser(resUid);
		});
	}

	public virtual WorkflowDataSet ReadEnterpriseProjectTypeList()
	{
		WorkflowDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadEnterpriseProjectTypeList", false, false, PSSecurityGlobalPermission.ManageWorkflow, PSSecurityGlobalPermission.ChangeWorkflow))
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				result = workflow.ReadEnterpriseProjectTypeList();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.ReadEnterpriseProjectTypeList");
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
		return result;
	}

	public virtual WorkflowDataSet ElevatedReadEnterpriseProjectTypeList()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		WorkflowDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadEnterpriseProjectTypeList();
		});
		return retval;
	}

	public virtual WorkflowDataSet ReadEnterpriseProjectTypeListByDepartment(Guid? departmentUid)
	{
		WorkflowDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadEnterpriseProjectTypeListByDepartment", false, false, PSSecurityGlobalPermission.ManageWorkflow, PSSecurityGlobalPermission.ChangeWorkflow))
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				result = workflow.ReadEnterpriseProjectTypeListByDepartment(departmentUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.ReadEnterpriseProjectTypeListByDepartment");
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
		return result;
	}

	public virtual WorkflowDataSet ElevatedReadEnterpriseProjectTypeListByDepartment(Guid? departmentUid)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		WorkflowDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadEnterpriseProjectTypeListByDepartment(departmentUid);
		});
		return retval;
	}

	public virtual WorkflowDataSet ReadEnterpriseProjectType(Guid enterpriseProjectTypeUid)
	{
		WorkflowDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadEnterpriseProjectType", false, false, PSSecurityGlobalPermission.ManageWorkflow, PSSecurityGlobalPermission.NewProject))
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				result = workflow.ReadEnterpriseProjectType(enterpriseProjectTypeUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.ReadEnterpriseProjectType");
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
		return result;
	}

	public virtual WorkflowDataSet ElevatedReadEnterpriseProjectType(Guid enterpriseProjectTypeUid)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		WorkflowDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadEnterpriseProjectType(enterpriseProjectTypeUid);
		});
		return retval;
	}

	public virtual void CreateEnterpriseProjectType(WorkflowDataSet workflowDS)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "CreateEnterpriseProjectType", false, true, PSSecurityGlobalPermission.ManageWorkflow))
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				workflow.CreateEnterpriseProjectType(workflowDS);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.CreateEnterpriseProjectType");
				return;
			}
			throw;
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
	}

	public virtual void ElevatedCreateEnterpriseProjectType(WorkflowDataSet workflowDS)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			CreateEnterpriseProjectType(workflowDS);
		});
	}

	public virtual WorkflowDataSet UpdateEnterpriseProjectType(WorkflowDataSet workflowDS)
	{
		WorkflowDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "UpdateEnterpriseProjectType", false, true, PSSecurityGlobalPermission.ManageWorkflow))
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				result = workflow.UpdateEnterpriseProjectType(workflowDS);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.UpdateEnterpriseProjectType");
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
		return result;
	}

	public virtual WorkflowDataSet ElevatedUpdateEnterpriseProjectType(WorkflowDataSet workflowDS)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		WorkflowDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = UpdateEnterpriseProjectType(workflowDS);
		});
		return retval;
	}

	public virtual void DeleteEnterpriseProjectTypes(Guid[] enterpriseProjectTypeUid)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "DeleteEnterpriseProjectTypes", false, true, PSSecurityGlobalPermission.ManageWorkflow))
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				workflow.DeleteEnterpriseProjectTypes(enterpriseProjectTypeUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.DeleteEnterpriseProjectTypes");
				return;
			}
			throw;
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
	}

	public virtual void ElevatedDeleteEnterpriseProjectTypes(Guid[] enterpriseProjectTypeUid)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			DeleteEnterpriseProjectTypes(enterpriseProjectTypeUid);
		});
	}

	public virtual void SetWorkflowStageStatusInformation(Guid projUid, Guid workflowStageUid, string statusInformation, int stageStatusValue, bool append)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null)
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				workflow.SetWorkflowStageStatusInformation(projUid, workflowStageUid, statusInformation, stageStatusValue, append);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.SetWorkflowStageStatusInformation");
				return;
			}
			throw;
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
	}

	public virtual void ElevatedSetWorkflowStageStatusInformation(Guid projUid, Guid workflowStageUid, string statusInformation, int stageStatusValue, bool append)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			SetWorkflowStageStatusInformation(projUid, workflowStageUid, statusInformation, stageStatusValue, append);
		});
	}

	public virtual void UpdateProjectWorkflow(Guid projectUid, Guid enterpriseProjectTypeUid)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null)
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				workflow.UpdateProjectWorkflow(projectUid, enterpriseProjectTypeUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.UpdateProjectWorkflow");
				return;
			}
			throw;
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
	}

	public virtual void ElevatedUpdateProjectWorkflow(Guid projectUid, Guid enterpriseProjectTypeUid)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			UpdateProjectWorkflow(projectUid, enterpriseProjectTypeUid);
		});
	}

	public virtual int ReadStrategicImpactBehaviorForCurrentWorkflowStage(Guid projectUid)
	{
		int result = 0;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null)
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				result = workflow.ReadStrategicImpactBehaviorForCurrentWorkflowStage(projectUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.ReadStrategicImpactBehaviorForCurrentWorkflowStage");
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
		return result;
	}

	public virtual int ElevatedReadStrategicImpactBehaviorForCurrentWorkflowStage(Guid projectUid)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		int retval = 0;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadStrategicImpactBehaviorForCurrentWorkflowStage(projectUid);
		});
		return retval;
	}

	public virtual void QueueUpdateProjectWorkflows(WorkflowDataSet dsWorkflow)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null)
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				workflow.QueueUpdateProjectWorkflows(dsWorkflow);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.QueueUpdateProjectWorkflows");
				return;
			}
			throw;
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
	}

	public virtual void ElevatedQueueUpdateProjectWorkflows(WorkflowDataSet dsWorkflow)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			QueueUpdateProjectWorkflows(dsWorkflow);
		});
	}

	public virtual WorkflowDataSet ReadAvailableEnterpriseProjectTypes()
	{
		WorkflowDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = null;
		CultureInfo cultureInfo = null;
		CultureInfo cultureInfo2 = null;
		try
		{
			platformContext = base.Context;
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				cultureInfo = Thread.CurrentThread.CurrentCulture;
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			if (platformContext != null)
			{
				CultureInfo cultureInfo3 = new CultureInfo(platformContext.LCID);
				if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo3))
				{
					cultureInfo2 = Thread.CurrentThread.CurrentUICulture;
					Thread.CurrentThread.CurrentUICulture = cultureInfo3;
				}
			}
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadAvailableEnterpriseProjectTypes", false, false, PSSecurityGlobalPermission.ManageWorkflow, PSSecurityGlobalPermission.ChangeWorkflow, PSSecurityGlobalPermission.NewProject))
			{
				workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(platformContext);
				result = workflow.ReadAvailableEnterpriseProjectTypes();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Workflow.ReadAvailableEnterpriseProjectTypes");
		}
		finally
		{
			if (cultureInfo != null)
			{
				Thread.CurrentThread.CurrentCulture = cultureInfo;
			}
			if (cultureInfo2 != null)
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo2;
			}
			if (platformContext != null && platformContext.Error.HasErrors)
			{
				Exception ex = BusinessObjectWrapperBase.CreateInProcException(platformContext);
				throw ex;
			}
		}
		return result;
	}

	public virtual WorkflowDataSet ElevatedReadAvailableEnterpriseProjectTypes()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		WorkflowDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadAvailableEnterpriseProjectTypes();
		});
		return retval;
	}
}
