using System;
using System.ServiceModel;
using System.Web.Services;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[ServiceBehavior(Name = "PortfolioAnalyses")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/PortfolioAnalyses/", Name = "PortfolioAnalyses", Description = "Contains the PortfolioAnalyses web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class PortfolioAnalysesImpl : BusinessObjectWrapperBase, IPortfolioAnalyses
{
	internal PortfolioAnalysesImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "PortfolioAnalyses", errorConversionDelegate)
	{
	}

	internal PortfolioAnalysesImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "PortfolioAnalyses", errorConversionDelegate)
	{
	}

	[OperationBehavior]
	[WebMethod]
	public OptimizerSolutionDataSet ReadOptimizerSolutionList(Guid analysisUid)
	{
		OptimizerSolutionDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadOptimizerSolutionList", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.ReadOptimizerSolutionList(analysisUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public OptimizerSolutionDataSet ReadOptimizerSolution(Guid solutionUid)
	{
		OptimizerSolutionDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadOptimizerSolution", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.ReadOptimizerSolution(solutionUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueDeleteOptimizerSolutions(Guid[] solutionUids, Guid[] jobUids)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueDeleteOptimizerSolutions", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				optimizer.QueueDeleteOptimizerSolutions(solutionUids, jobUids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueCreateOptimizerSolution(Guid analysisUid, OptimizerSolutionDataSet solutionDS, Guid jobUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueCreateOptimizerSolution", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				optimizer.QueueCreateOptimizerSolution(analysisUid, solutionDS, jobUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public AnalysisDataSet ReadAnalysis(Guid analysisUid)
	{
		AnalysisDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadAnalysis", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.ReadAnalysis(analysisUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public AnalysisDataSet ReadAnalysisList()
	{
		AnalysisDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadAnalysisList", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.ReadAnalysisList();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public OptimizerDependencyDataSet CreateDependency(OptimizerDependencyDataSet dependencyDataSet)
	{
		OptimizerDependencyDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("CreateDependency", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.CreateDependency(dependencyDataSet);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public OptimizerDependencyDataSet ReadDependency(Guid dependencyUid)
	{
		OptimizerDependencyDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadDependency", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.ReadDependency(dependencyUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteDependencies(Guid[] dependencyUids)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteDependencies", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				optimizer.DeleteDependencies(dependencyUids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public OptimizerDependencyDataSet UpdateDependency(OptimizerDependencyDataSet dependencyDataSet)
	{
		OptimizerDependencyDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("UpdateDependency", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.UpdateDependency(dependencyDataSet);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public OptimizerDependencyDataSet ReadDependencyList()
	{
		OptimizerDependencyDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadDependencyList", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.ReadDependencyList();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public PlannerSolutionDataSet ReadPlannerSolutionList(Guid parentSolutionUid)
	{
		PlannerSolutionDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadPlannerSolutionList", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.ReadPlannerSolutionList(parentSolutionUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public PlannerSolutionDataSet ReadPlannerSolution(Guid solutionUid)
	{
		PlannerSolutionDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadPlannerSolution", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.ReadPlannerSolution(solutionUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueDeletePlannerSolutions(Guid[] solutionUIDs, Guid[] jobUids)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueDeletePlannerSolutions", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				optimizer.QueueDeletePlannerSolutions(solutionUIDs, jobUids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueCreatePlannerSolution(PlannerSolutionDataSet plannerSolutionDataSet, Guid jobUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueCreatePlannerSolution", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				optimizer.QueueCreatePlannerSolution(plannerSolutionDataSet, jobUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueDeleteAnalyses(Guid[] analysesUIDs, Guid[] jobUids)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueDeleteAnalyses", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				optimizer.QueueDeleteAnalyses(analysesUIDs, jobUids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueCreateAnalysis(AnalysisDataSet analysisDataSet, Guid jobUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueCreateAnalysis", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				optimizer.QueueCreateAnalysis(analysisDataSet, jobUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueUpdateAnalysis(AnalysisDataSet analysisDataSet, bool forceRefreshPlannerData, Guid jobUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueUpdateAnalysis", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				optimizer.QueueUpdateAnalysis(analysisDataSet, forceRefreshPlannerData, jobUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CommitOptimizerSolution(Guid solutionUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("CommitOptimizerSolution", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				optimizer.CommitOptimizerSolution(solutionUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CommitPlannerSolution(Guid solutionUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("CommitPlannerSolution", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				optimizer.CommitPlannerSolution(solutionUid);
			}
		});
	}
}
