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

public class PortfolioAnalyses : BusinessObjectWrapperBase, IDisposable
{
	public PortfolioAnalyses(string siteUrl)
		: base(siteUrl)
	{
	}

	public PortfolioAnalyses(string siteUrl, IIdentity explicitIdentity)
		: base(siteUrl, explicitIdentity)
	{
	}

	public PortfolioAnalyses(IPSContextInfoInternal contextInfo)
		: base(contextInfo)
	{
	}

	public void Dispose()
	{
		Dispose(bDisposing: true);
		GC.SuppressFinalize(this);
	}

	public virtual OptimizerSolutionDataSet ReadOptimizerSolutionList(Guid analysisUid)
	{
		OptimizerSolutionDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadOptimizerSolutionList", false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses))
			{
				optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(platformContext);
				result = optimizer.ReadOptimizerSolutionList(analysisUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Optimizer.ReadOptimizerSolutionList");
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

	public virtual OptimizerSolutionDataSet ElevatedReadOptimizerSolutionList(Guid analysisUid)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		OptimizerSolutionDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadOptimizerSolutionList(analysisUid);
		});
		return retval;
	}

	public virtual OptimizerSolutionDataSet ReadOptimizerSolution(Guid solutionUid)
	{
		OptimizerSolutionDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadOptimizerSolution", false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses))
			{
				optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(platformContext);
				result = optimizer.ReadOptimizerSolution(solutionUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Optimizer.ReadOptimizerSolution");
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

	public virtual OptimizerSolutionDataSet ElevatedReadOptimizerSolution(Guid solutionUid)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		OptimizerSolutionDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadOptimizerSolution(solutionUid);
		});
		return retval;
	}

	public virtual void QueueDeleteOptimizerSolutions(Guid[] solutionUids, Guid[] jobUids)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "QueueDeleteOptimizerSolutions", false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses))
			{
				optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(platformContext);
				optimizer.QueueDeleteOptimizerSolutions(solutionUids, jobUids);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Optimizer.QueueDeleteOptimizerSolutions");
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

	public virtual void ElevatedQueueDeleteOptimizerSolutions(Guid[] solutionUids, Guid[] jobUids)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			QueueDeleteOptimizerSolutions(solutionUids, jobUids);
		});
	}

	public virtual void QueueCreateOptimizerSolution(Guid analysisUid, OptimizerSolutionDataSet solutionDS, Guid jobUid)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "QueueCreateOptimizerSolution", false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses))
			{
				optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(platformContext);
				optimizer.QueueCreateOptimizerSolution(analysisUid, solutionDS, jobUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Optimizer.QueueCreateOptimizerSolution");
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

	public virtual void ElevatedQueueCreateOptimizerSolution(Guid analysisUid, OptimizerSolutionDataSet solutionDS, Guid jobUid)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			QueueCreateOptimizerSolution(analysisUid, solutionDS, jobUid);
		});
	}

	public virtual AnalysisDataSet ReadAnalysis(Guid analysisUid)
	{
		AnalysisDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadAnalysis", false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses))
			{
				optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(platformContext);
				result = optimizer.ReadAnalysis(analysisUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Optimizer.ReadAnalysis");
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

	public virtual AnalysisDataSet ElevatedReadAnalysis(Guid analysisUid)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		AnalysisDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadAnalysis(analysisUid);
		});
		return retval;
	}

	public virtual AnalysisDataSet ReadAnalysisList()
	{
		AnalysisDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadAnalysisList", false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses))
			{
				optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(platformContext);
				result = optimizer.ReadAnalysisList();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Optimizer.ReadAnalysisList");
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

	public virtual AnalysisDataSet ElevatedReadAnalysisList()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		AnalysisDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadAnalysisList();
		});
		return retval;
	}

	public virtual OptimizerDependencyDataSet CreateDependency(OptimizerDependencyDataSet dependencyDataSet)
	{
		OptimizerDependencyDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "CreateDependency", false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses))
			{
				optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(platformContext);
				result = optimizer.CreateDependency(dependencyDataSet);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Optimizer.CreateDependency");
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

	public virtual OptimizerDependencyDataSet ElevatedCreateDependency(OptimizerDependencyDataSet dependencyDataSet)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		OptimizerDependencyDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = CreateDependency(dependencyDataSet);
		});
		return retval;
	}

	public virtual OptimizerDependencyDataSet ReadDependency(Guid dependencyUid)
	{
		OptimizerDependencyDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadDependency", false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses))
			{
				optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(platformContext);
				result = optimizer.ReadDependency(dependencyUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Optimizer.ReadDependency");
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

	public virtual OptimizerDependencyDataSet ElevatedReadDependency(Guid dependencyUid)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		OptimizerDependencyDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadDependency(dependencyUid);
		});
		return retval;
	}

	public virtual void DeleteDependencies(Guid[] dependencyUids)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "DeleteDependencies", false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses))
			{
				optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(platformContext);
				optimizer.DeleteDependencies(dependencyUids);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Optimizer.DeleteDependencies");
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

	public virtual void ElevatedDeleteDependencies(Guid[] dependencyUids)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			DeleteDependencies(dependencyUids);
		});
	}

	public virtual OptimizerDependencyDataSet UpdateDependency(OptimizerDependencyDataSet dependencyDataSet)
	{
		OptimizerDependencyDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "UpdateDependency", false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses))
			{
				optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(platformContext);
				result = optimizer.UpdateDependency(dependencyDataSet);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Optimizer.UpdateDependency");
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

	public virtual OptimizerDependencyDataSet ElevatedUpdateDependency(OptimizerDependencyDataSet dependencyDataSet)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		OptimizerDependencyDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = UpdateDependency(dependencyDataSet);
		});
		return retval;
	}

	public virtual OptimizerDependencyDataSet ReadDependencyList()
	{
		OptimizerDependencyDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadDependencyList", false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses))
			{
				optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(platformContext);
				result = optimizer.ReadDependencyList();
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Optimizer.ReadDependencyList");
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

	public virtual OptimizerDependencyDataSet ElevatedReadDependencyList()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		OptimizerDependencyDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadDependencyList();
		});
		return retval;
	}

	public virtual PlannerSolutionDataSet ReadPlannerSolutionList(Guid parentSolutionUid)
	{
		PlannerSolutionDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadPlannerSolutionList", false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses))
			{
				optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(platformContext);
				result = optimizer.ReadPlannerSolutionList(parentSolutionUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Optimizer.ReadPlannerSolutionList");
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

	public virtual PlannerSolutionDataSet ElevatedReadPlannerSolutionList(Guid parentSolutionUid)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		PlannerSolutionDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadPlannerSolutionList(parentSolutionUid);
		});
		return retval;
	}

	public virtual PlannerSolutionDataSet ReadPlannerSolution(Guid solutionUid)
	{
		PlannerSolutionDataSet result = null;
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "ReadPlannerSolution", false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses))
			{
				optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(platformContext);
				result = optimizer.ReadPlannerSolution(solutionUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext == null)
			{
				throw;
			}
			platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Optimizer.ReadPlannerSolution");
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

	public virtual PlannerSolutionDataSet ElevatedReadPlannerSolution(Guid solutionUid)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		PlannerSolutionDataSet retval = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			retval = ReadPlannerSolution(solutionUid);
		});
		return retval;
	}

	public virtual void QueueDeletePlannerSolutions(Guid[] solutionUIDs, Guid[] jobUids)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "QueueDeletePlannerSolutions", false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses))
			{
				optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(platformContext);
				optimizer.QueueDeletePlannerSolutions(solutionUIDs, jobUids);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Optimizer.QueueDeletePlannerSolutions");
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

	public virtual void ElevatedQueueDeletePlannerSolutions(Guid[] solutionUIDs, Guid[] jobUids)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			QueueDeletePlannerSolutions(solutionUIDs, jobUids);
		});
	}

	public virtual void QueueCreatePlannerSolution(PlannerSolutionDataSet plannerSolutionDataSet, Guid jobUid)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "QueueCreatePlannerSolution", false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses))
			{
				optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(platformContext);
				optimizer.QueueCreatePlannerSolution(plannerSolutionDataSet, jobUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Optimizer.QueueCreatePlannerSolution");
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

	public virtual void ElevatedQueueCreatePlannerSolution(PlannerSolutionDataSet plannerSolutionDataSet, Guid jobUid)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			QueueCreatePlannerSolution(plannerSolutionDataSet, jobUid);
		});
	}

	public virtual void QueueDeleteAnalyses(Guid[] analysesUIDs, Guid[] jobUids)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "QueueDeleteAnalyses", false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses))
			{
				optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(platformContext);
				optimizer.QueueDeleteAnalyses(analysesUIDs, jobUids);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Optimizer.QueueDeleteAnalyses");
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

	public virtual void ElevatedQueueDeleteAnalyses(Guid[] analysesUIDs, Guid[] jobUids)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			QueueDeleteAnalyses(analysesUIDs, jobUids);
		});
	}

	public virtual void QueueCreateAnalysis(AnalysisDataSet analysisDataSet, Guid jobUid)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "QueueCreateAnalysis", false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses))
			{
				optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(platformContext);
				optimizer.QueueCreateAnalysis(analysisDataSet, jobUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Optimizer.QueueCreateAnalysis");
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

	public virtual void ElevatedQueueCreateAnalysis(AnalysisDataSet analysisDataSet, Guid jobUid)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			QueueCreateAnalysis(analysisDataSet, jobUid);
		});
	}

	public virtual void QueueUpdateAnalysis(AnalysisDataSet analysisDataSet, bool forceRefreshPlannerData, Guid jobUid)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "QueueUpdateAnalysis", false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses))
			{
				optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(platformContext);
				optimizer.QueueUpdateAnalysis(analysisDataSet, forceRefreshPlannerData, jobUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Optimizer.QueueUpdateAnalysis");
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

	public virtual void ElevatedQueueUpdateAnalysis(AnalysisDataSet analysisDataSet, bool forceRefreshPlannerData, Guid jobUid)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			QueueUpdateAnalysis(analysisDataSet, forceRefreshPlannerData, jobUid);
		});
	}

	public virtual void CommitOptimizerSolution(Guid solutionUid)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "CommitOptimizerSolution", false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses))
			{
				optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(platformContext);
				optimizer.CommitOptimizerSolution(solutionUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Optimizer.CommitOptimizerSolution");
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

	public virtual void ElevatedCommitOptimizerSolution(Guid solutionUid)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			CommitOptimizerSolution(solutionUid);
		});
	}

	public virtual void CommitPlannerSolution(Guid solutionUid)
	{
		IPlatformContext platformContext = null;
		Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = null;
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
			if (platformContext != null && BusinessObjectWrapperBase.CheckPermissions(platformContext, "CommitPlannerSolution", false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses))
			{
				optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(platformContext);
				optimizer.CommitPlannerSolution(solutionUid);
			}
		}
		catch (Exception exception)
		{
			if (platformContext != null)
			{
				platformContext.Error.HandleTopLevelException(ULSCat.msoulscat_PS_ProjectServerGeneral, exception, "Microsoft.Office.Project.Server.BusinessLayer.Optimizer.CommitPlannerSolution");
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

	public virtual void ElevatedCommitPlannerSolution(Guid solutionUid)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			CommitPlannerSolution(solutionUid);
		});
	}
}
