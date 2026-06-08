using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.DataEdit.Calendars;
using Microsoft.Office.Project.DataEdit.Dal;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.PortfolioAnalysis;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.BusinessLayer.ResourceAllocator;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Optimizer;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.Office.Project.SvrDataEdit;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class Optimizer : BusinessObject
{
	private class AltProjDates
	{
		public DateTime sd;

		public DateTime ed;
	}

	private class RemCapacityKey : IEquatable<RemCapacityKey>
	{
		public Guid RoleUid;

		public DateTime StartDate;

		public bool Equals(RemCapacityKey other)
		{
			if (other == null)
			{
				return false;
			}
			if (RoleUid.Equals(other.RoleUid))
			{
				return StartDate == other.StartDate;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return RoleUid.GetHashCode() ^ StartDate.GetHashCode();
		}
	}

	private class ProjReqKey : IEquatable<ProjReqKey>
	{
		public Guid RoleUid;

		public Guid ProjUid;

		public DateTime StartDate;

		public bool Equals(ProjReqKey other)
		{
			if (other == null)
			{
				return false;
			}
			if (RoleUid.Equals(other.RoleUid) && ProjUid.Equals(other.ProjUid))
			{
				return StartDate == other.StartDate;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return RoleUid.GetHashCode() ^ ProjUid.GetHashCode() ^ StartDate.GetHashCode();
		}
	}

	private const int DATE_FIRST_SUNDAY = 7;

	private const int WADMIN_WEEK_START_ON_ENUM_SUNDAY = 0;

	internal const string AvailabilityTableName = "AVAILABILITY";

	internal const string RequirementsTableName = "REQUIREMENTS";

	internal const string ResourcesHiredTableName = "RES_HIRED";

	private const string PivotTableDateTimeFormat = "yyyyMMdd";

	private const string sFORCE_STATUS = "FORCE_STATUS";

	private const string sSTATUS = "STATUS";

	private const string sROW_KEY = "ROW_KEY";

	private const string sLT_STRUCT_UID = "LT_STRUCT_UID";

	private const string sFORCE_IN_ALIAS_LT_UID = "FORCE_IN_ALIAS_LT_UID";

	private const string sFORCE_OUT_ALIAS_LT_UID = "FORCE_OUT_ALIAS_LT_UID";

	private const string sFORCE_ALIAS_LT_STRUCT_UID = "FORCE_ALIAS_LT_STRUCT_UID";

	private const int iAvailFixed = 3;

	private const int iReqFixed = 11;

	private DateTime dtStart;

	private DateTime dtEnd;

	private int iTimeScale;

	private static readonly int iDefSurpFixedCols = 3;

	private TimeScaleClass.TimeScale timeScale = TimeScaleClass.TimeScale.Months;

	private Dictionary<string, double> WorkTime;

	internal Dictionary<Guid, Guid> res2Role;

	private Dictionary<Guid, int> res2ResType;

	internal Dictionary<Guid, int> role2ResNumber;

	private ResourceDataSet rds;

	private CalCntr calCntr;

	public Optimizer(IPlatformContext context)
		: base(context)
	{
	}

	public OptimizerSolutionDataSet ReadOptimizerSolutionList(Guid analysisUid)
	{
		_context.Error.SendTraceTag(1885892966u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Entering ReadOptimizerSolutionList for analysisUid = {0}", analysisUid);
		OptimizerSolutionDataSet optimizerSolutionDataSet = _context.Dal.Operational.Optimizer.ReadSolutionList(analysisUid);
		if (optimizerSolutionDataSet == null || optimizerSolutionDataSet.Solution == null)
		{
			_context.Error.AddGeneralErrorTag(1768321128u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solutions", PSErrorID.GeneralItemDoesNotExist);
		}
		_context.Error.SendTraceTag(1987732855u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving ReadOptimizerSolutionList for analysisUid = {0}", new object[1] { analysisUid }));
		return optimizerSolutionDataSet;
	}

	public OptimizerSolutionDataSet ReadOptimizerSolution(Guid solutionUid)
	{
		_context.Error.SendTraceTag(1987732856u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering ReadOptimizerSolution for solutionUid = {0}", new object[1] { solutionUid }));
		OptimizerSolutionDataSet optimizerSolutionDataSet = _context.Dal.Operational.Optimizer.ReadSolutions(Guid.Empty, solutionUid.ToString(string.Empty, CultureInfo.InvariantCulture), withTemp: false, _context.LCID);
		if (optimizerSolutionDataSet == null || optimizerSolutionDataSet.Solution == null || optimizerSolutionDataSet.Solution.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(1987732857u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solutions", PSErrorID.GeneralItemDoesNotExist);
		}
		_context.Error.SendTraceTag(1987732858u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving ReadOptimizerSolution for solutionUid = {0}", new object[1] { solutionUid }));
		return optimizerSolutionDataSet;
	}

	public OptimizerSolutionDataSet ReadEfficientFrontier(Guid analysisUid, Guid selectedSolutionUid)
	{
		_context.Error.SendTraceTag(942959154u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering ReadOptimizerEfficientFrontier for analysisUid = {0}", new object[1] { analysisUid }));
		OptimizerSolutionDataSet optimizerSolutionDataSet = _context.Dal.Operational.Optimizer.ReadEfficientFrontier(analysisUid, selectedSolutionUid);
		if (optimizerSolutionDataSet == null || optimizerSolutionDataSet.Solution == null || optimizerSolutionDataSet.Solution.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(942959155u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solutions", PSErrorID.GeneralItemDoesNotExist);
		}
		_context.Error.SendTraceTag(942959156u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving ReadOptimizerEfficientFrontier for analysisUid = {0}", new object[1] { analysisUid }));
		return optimizerSolutionDataSet;
	}

	public void QueueDeleteOptimizerSolutions(Guid[] solutionUIDs, Guid[] jobUIDs)
	{
		_context.Error.SendTraceTag(1885893227u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering QueueDeleteOptimizerSolutions by resource '{0}'.", new object[1] { _context.ResId }));
		if (solutionUIDs == null)
		{
			_context.Error.AddGeneralErrorTag(896168295u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "solutionUIDs", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		if (jobUIDs == null)
		{
			_context.Error.AddGeneralErrorTag(896168296u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "jobUids", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		if (solutionUIDs.Length != jobUIDs.Length)
		{
			_context.Error.AddGeneralErrorTag(896168297u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "jobUids", PSErrorID.OptimizerSolutionMismatchedJobList);
			return;
		}
		Guid[] array = ValidateSolutionsForDelete(solutionUIDs);
		if (!_context.Error.HasErrors)
		{
			QueueSystem queueSystem = new QueueSystem(_context);
			for (int i = 0; i < solutionUIDs.Length; i++)
			{
				Sender queueSender = queueSystem.GetQueueSender();
				queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.OptimizerSolutionDelete, QueueConstants.QueueMsgPriority.StandardPriority, array[i], jobUIDs[i]);
				queueSender.Send(new OptimizerSolutionDeleteMessage(solutionUIDs[i]));
				queueSender.EndMessageGroup();
			}
			_context.Error.SendTraceTag(1885893475u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving QueueDeleteOptimizerSolutions by resource '{0}'.", new object[1] { _context.ResId }));
		}
	}

	public void QueueCreateOptimizerSolution(Guid analysisUID, OptimizerSolutionDataSet solutionDS, Guid jobUID)
	{
		_context.Error.SendTraceTag(1885893476u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering QueueCreateOptimizerSolution(jobUID='{0}', analysisUID='{1}') by resource '{2}'.", new object[3] { jobUID, analysisUID, _context.ResId }));
		ValidateNoPendingAnalysisUpdates(solutionDS.Solution[0].ANALYSIS_UID);
		if (!_context.Error.HasErrors)
		{
			QueueSystem queueSystem = new QueueSystem(_context);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.OptimizerSolutionCreate, QueueConstants.QueueMsgPriority.StandardPriority, solutionDS.Solution[0].ANALYSIS_UID, jobUID);
			queueSender.Send(new OptimizerSolutionCreateMessage(analysisUID, solutionDS));
			queueSender.EndMessageGroup();
			_context.Error.SendTraceTag(1885893477u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving QueueCreateOptimizerSolution(jobUID='{0}', analysisUID='{1}') by resource '{2}'.", new object[3] { jobUID, analysisUID, _context.ResId }));
		}
	}

	public OptimizerSolutionDataSet ReadOptimizerSolutions(Guid analysisUid, Guid[] solutionUids)
	{
		_context.Error.SendTraceTag(1987733089u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Entering ReadOptimizerSolutions for analysisUid = {0}", analysisUid);
		string text = PSDBUtility.GuidArrayToCommaDelimitedString(solutionUids);
		if (text == null)
		{
			text = string.Empty;
		}
		OptimizerSolutionDataSet optimizerSolutionDataSet = _context.Dal.Operational.Optimizer.ReadSolutions(analysisUid, text, withTemp: false, _context.LCID);
		if (optimizerSolutionDataSet == null || optimizerSolutionDataSet.Solution == null)
		{
			_context.Error.AddGeneralErrorTag(1987733090u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solutions", PSErrorID.GeneralItemDoesNotExist);
		}
		if (solutionUids != null && optimizerSolutionDataSet.Solution.Count < solutionUids.Length)
		{
			foreach (Guid guid in solutionUids)
			{
				if (optimizerSolutionDataSet.Solution.FindBySOLUTION_UID(guid) == null)
				{
					_context.Error.AddArrayItemErrorTag(1987733091u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, guid, "solutionUids", PSErrorID.GeneralItemDoesNotExist);
				}
			}
		}
		_context.Error.SendTraceTag(1987733092u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Leaving ReadOptimizerSolutions for analysisUid = {0}", analysisUid);
		return optimizerSolutionDataSet;
	}

	public string QueueCreateOptimizerSolutionJSON(Guid analysisUid, Guid oldSolutionUid, string solutionName, Guid[] constraintUids, string[] constraintLimits, OptimizerSolutionUpdate[] solutionUpdates, bool useDependencies, bool reloadConstraints, bool isTemporary, bool isBaseline)
	{
		_context.Error.SendTraceTag(1885895289u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering QueueCreateTemporaryOptimizerSolution(analysisUID='{0}') by resource '{1}'.", new object[2] { analysisUid, _context.ResId }));
		IDictionary<string, Guid> dictionary = new Dictionary<string, Guid>(2);
		dictionary.Add("JobUid", Guid.Empty);
		dictionary.Add("SolutionUid", Guid.Empty);
		ValidateNoPendingAnalysisUpdates(analysisUid);
		if (_context.Error.HasErrors)
		{
			return Serializer.Shared.SerializeToJson((object)dictionary);
		}
		Guid guid = PSUtility.NewSequentialUid();
		Guid guid2 = PSUtility.NewSequentialUid();
		OptimizerSolutionDataSet optimizerSolutionDataSet = BuildOptimizerSolutionDataSet(analysisUid, oldSolutionUid, guid2, solutionName, constraintUids, constraintLimits, solutionUpdates, useDependencies, reloadConstraints, isTemporary, isBaseline);
		if (_context.Error.HasErrors)
		{
			return Serializer.Shared.SerializeToJson((object)dictionary);
		}
		QueueSystem queueSystem = new QueueSystem(_context);
		Sender queueSender = queueSystem.GetQueueSender();
		queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.OptimizerSolutionCreate, QueueConstants.QueueMsgPriority.StandardPriority, optimizerSolutionDataSet.Solution[0].ANALYSIS_UID, guid);
		queueSender.Send(new OptimizerSolutionCreateMessage(analysisUid, optimizerSolutionDataSet, isTemporary));
		queueSender.EndMessageGroup();
		_context.Error.SendTraceTag(1885895290u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving QueueCreateTemporaryOptimizerSolution(analysisUID='{0}') by resource '{1}'.", new object[2] { analysisUid, _context.ResId }));
		dictionary["JobUid"] = guid;
		dictionary["SolutionUid"] = guid2;
		return Serializer.Shared.SerializeToJson((object)dictionary);
	}

	private void ValidateNoPendingAnalysisUpdates(Guid analysisUId)
	{
		QueueSystem queueSystem = new QueueSystem(_context);
		QueueConstants.GroupState[] groupStates = new QueueConstants.GroupState[6]
		{
			QueueConstants.GroupState.Unlocked,
			QueueConstants.GroupState.LockedForSending,
			QueueConstants.GroupState.LockedForReceiving,
			QueueConstants.GroupState.OnHold,
			QueueConstants.GroupState.Sleeping,
			QueueConstants.GroupState.ReadyForLaunch
		};
		int jobCount = queueSystem.GetJobCount(new Guid[1] { analysisUId }, groupStates, new QueueConstants.QueueMsgType[1] { QueueConstants.QueueMsgType.AnalysisUpdate });
		if (!_context.Error.HasErrors && jobCount > 0)
		{
			_context.Error.AddGeneralErrorTag(1668953209u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Cannot Create Solution While Analysis Update is Pending", PSErrorID.OptimizerCannotCreateSolutionWhileAnalysisUpdateIsPending);
		}
	}

	public bool UpdateOptimizerSolutionProperties(Guid analysisUid, Guid solutionUid, string solutionName, bool isTemporary)
	{
		_context.Error.SendTraceTag(1885954401u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Entering UpdateOptimizerSolutionProperties for solutionUid = {0}", solutionUid);
		if (!_context.Dal.Operational.Optimizer.CheckDuplicateOptimizerSolutionName(solutionName, solutionUid, analysisUid))
		{
			_context.Error.AddGeneralErrorTag(2036819826u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "SolutionName", PSErrorID.GeneralDuplicatedNames, solutionName);
		}
		if (solutionName.Length == 0)
		{
			_context.Error.AddGeneralErrorTag(2036819827u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "SolutionName", PSErrorID.GeneralNameCannotBeBlank);
		}
		if (solutionName.Length > 255)
		{
			_context.Error.AddGeneralErrorTag(2036819828u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "SolutionName", PSErrorID.GeneralNameTooLong);
		}
		if (_context.Error.HasErrors)
		{
			_context.Error.AddGeneralErrorTag(1885954402u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solution", PSErrorID.OptimizerCannotUpdateSolutionProperties);
			return false;
		}
		try
		{
			_context.Dal.Operational.Optimizer.UpdateOptimizerSolutionProperties(solutionUid, solutionName, isTemporary);
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(2036819829u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solution", PSErrorID.OptimizerCannotUpdateSolutionProperties);
			_context.Error.SendTraceTag(825386362u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "UpdateOptimizerSolutionProperties error: {0}", ex);
			return false;
		}
		_context.Error.SendTraceTag(1885954405u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Leaving UpdateOptimizerSolutionProperties for solutionUid = {0}", solutionUid);
		return true;
	}

	public Guid GetTemporaryOptimizerSolutionUid(Guid analysisUid)
	{
		_context.Error.SendTraceTag(1987733093u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Entering GetTemporaryOptimizerSolutionUid for analysisUid = {0}", analysisUid);
		Guid result = Guid.Empty;
		try
		{
			result = _context.Dal.Operational.Optimizer.GetTemporaryOptimizerSolutionUid(analysisUid, _context.ResId);
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(1987733094u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solution", PSErrorID.OptimizerInvalidSolutionUid);
			_context.Error.SendTraceTag(825386544u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "GetTemporaryOptimizerSolutionUid error: {0}", ex);
		}
		_context.Error.SendTraceTag(1987733095u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Leaving GetTemporaryOptimizerSolutionUid for analysisUid = {0}", analysisUid);
		return result;
	}

	public void CommitOptimizerSolution(Guid optimizerSolutionUid)
	{
		_context.Error.SendTraceTag(1987733096u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Entering CommitOptimizerSolution");
		OptimizerSolutionDataSet optimizerSolutionDataSet = _context.Dal.Operational.Optimizer.ReadSolutions(Guid.Empty, optimizerSolutionUid.ToString(string.Empty, CultureInfo.InvariantCulture), withTemp: false, _context.LCID);
		if (optimizerSolutionDataSet == null || optimizerSolutionDataSet.Solution == null || optimizerSolutionDataSet.Solution.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(946102892u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solutions", PSErrorID.GeneralItemDoesNotExist);
			return;
		}
		_context.Dal.BeginTransaction();
		try
		{
			_context.Dal.Operational.Optimizer.OptimizerCommitSolution(optimizerSolutionUid);
			_context.Dal.CommitTransaction();
			try
			{
				QueueSystem.SendReportingSolutionCommitedDecisionChange(optimizerSolutionUid, _context, Guid.Empty);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1633957222u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to send the CommitedSolutionsDecisionSync message for Optimizer solution '{0}': {1}", new object[2]
				{
					optimizerSolutionUid,
					ex.ToString()
				}));
			}
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
			if (serverEventManager == null)
			{
				ULS.SendTraceTag(880440429u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "ServerEventManager not found");
			}
			else
			{
				serverEventManager.Optimizer.FireOptimizerSolutionCommitted(_context, new OptimizerSolutionCommittedArgs(optimizerSolutionUid));
			}
			IEnumerable<Guid> projList = from row in optimizerSolutionDataSet.SolutionProjects.OfType<OptimizerSolutionDataSet.SolutionProjectsRow>()
				select row.PROJ_UID;
			NotifyWorkflow(projList);
		}
		catch (Exception ex2)
		{
			_context.Dal.RollbackTransaction();
			_context.Error.AddGeneralErrorTag(1987733097u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "CommitOptimizerSolution", PSErrorID.OptimizerCannotCommitSolution, null);
			_context.Error.SendTraceTag(825386545u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "CommitOptimizerSolution error: {0}", ex2);
		}
		_context.Error.SendTraceTag(1987733098u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Leaving CommitOptimizerSolution");
	}

	private void NotifyWorkflow(IEnumerable<Guid> ProjList)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		Workflow wf = new Workflow(_context);
		HttpContext current = HttpContext.Current;
		try
		{
			byte[] oauthToken = Workflow.SaveServiceCredentials();
			HttpContext.Current = null;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				foreach (Guid Proj in ProjList)
				{
					if (wf.CanRaiseEvent(Proj, "OnProjectCommit", Proj, out var _, out var _))
					{
						QueueSystem queueSystem = new QueueSystem(_context);
						try
						{
							Sender queueSender = queueSystem.GetQueueSender();
							queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.WorkflowCommitNotify, QueueConstants.QueueMsgPriority.StandardPriority, Proj, PSUtility.NewSequentialUid());
							queueSender.Send(new ProjectCommitNotifyWorkflowMessage(Proj, oauthToken));
							queueSender.EndMessageGroup();
						}
						catch (Exception ex)
						{
							_context.Error.SendTraceTag(1633957223u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Enqueue of Project Commit Notify Workflow failed for project: {0}", Proj);
							_context.Error.SendTraceTag(1633957224u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "{0}", ex);
						}
					}
					else
					{
						_context.Error.SendTraceTag(1075225u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Cannot send message notify for Project Commit for project: {0}", Proj);
					}
				}
			});
		}
		finally
		{
			HttpContext.Current = current;
		}
	}

	public void QueueDeleteAnalyses(Guid[] analysesUIDs, Guid[] jobUids)
	{
		_context.Error.SendTraceTag(1768321380u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Entering QueueDeleteAnalyses");
		if (analysesUIDs == null)
		{
			_context.Error.AddGeneralErrorTag(1885954406u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "analysesUIDs", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		if (jobUids == null)
		{
			_context.Error.AddGeneralErrorTag(1885954408u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "jobUids", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		if (analysesUIDs.Length != jobUids.Length)
		{
			_context.Error.AddGeneralErrorTag(1885954409u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "jobUids", PSErrorID.AnalysisMismatchedJobList);
			return;
		}
		ValidateAnalysesForDelete(analysesUIDs);
		if (!_context.Error.HasErrors)
		{
			QueueSystem queueSystem = new QueueSystem(_context);
			for (int i = 0; i < analysesUIDs.Length; i++)
			{
				Sender queueSender = queueSystem.GetQueueSender();
				queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.AnalysisDelete, QueueConstants.QueueMsgPriority.StandardPriority, analysesUIDs[i], jobUids[i]);
				queueSender.Send(new AnalysisMessage(analysesUIDs[i]));
				queueSender.EndMessageGroup();
			}
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)211, (ProjectEntity)12, (ProjectAction)9);
			_context.Error.SendTraceTag(1768321382u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Leaving QueueDeleteAnalyses");
		}
	}

	public void QueueCreateAnalysis(AnalysisDataSet analysisDataSet, Guid jobUid)
	{
		_context.Error.SendTraceTag(1885954415u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Entering QueueCreateAnalysis");
		QueueSystem queueSystem = new QueueSystem(_context);
		Sender queueSender = queueSystem.GetQueueSender();
		queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.AnalysisCreate, QueueConstants.QueueMsgPriority.StandardPriority, analysisDataSet.Analysis[0].ANALYSIS_UID, jobUid);
		queueSender.Send(new AnalysisMessage(analysisDataSet, bForceRefreshPlannerData: false));
		queueSender.EndMessageGroup();
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)211, (ProjectEntity)12, (ProjectAction)7);
		_context.Error.SendTraceTag(1885954417u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Leaving QueueCreateAnalysis");
	}

	public string QueueUpdateAnalysisPriorityDataJson(Guid analysisUid, AnalysisPriorityData[] priorityData)
	{
		if (analysisUid == Guid.Empty)
		{
			_context.Error.AddGeneralErrorTag(1714908792u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Invalid Analysis Uid", PSErrorID.OptimizerInvalidAnalysisUid);
		}
		if (_context.Error.HasErrors)
		{
			return null;
		}
		AnalysisDataSet analysisDataSet = ReadAnalysis(analysisUid);
		if (_context.Error.HasErrors)
		{
			return null;
		}
		if (priorityData == null)
		{
			priorityData = new AnalysisPriorityData[0];
		}
		HashSet<Guid> customFieldUids = priorityData.ToSet((AnalysisPriorityData data) => data.CustomFieldUid);
		AnalysisDataSet.AnalysisPriorityDataRow[] enumerable = (from row in analysisDataSet.AnalysisPriorityData.Rows.OfType<AnalysisDataSet.AnalysisPriorityDataRow>()
			where !customFieldUids.Contains(row.MD_PROP_UID)
			select row).ToArray();
		enumerable.Apply(delegate(AnalysisDataSet.AnalysisPriorityDataRow row)
		{
			row.Delete();
		});
		AnalysisPriorityData[] array = priorityData;
		foreach (AnalysisPriorityData analysisPriorityData in array)
		{
			AnalysisDataSet.AnalysisPriorityDataRow analysisPriorityDataRow = analysisDataSet.AnalysisPriorityData.FindByANALYSIS_UIDMD_PROP_UID(analysisUid, analysisPriorityData.CustomFieldUid);
			if (analysisPriorityDataRow != null)
			{
				analysisPriorityDataRow.WEIGHT = analysisPriorityData.Weight;
				analysisPriorityDataRow.MIN_VALUE = analysisPriorityData.MinimumValue;
				analysisPriorityDataRow.MAX_VALUE = analysisPriorityData.MaximumValue;
				continue;
			}
			analysisPriorityDataRow = analysisDataSet.AnalysisPriorityData.NewAnalysisPriorityDataRow();
			analysisPriorityDataRow.ANALYSIS_UID = analysisUid;
			analysisPriorityDataRow.MD_PROP_UID = analysisPriorityData.CustomFieldUid;
			analysisPriorityDataRow.WEIGHT = analysisPriorityData.Weight;
			analysisPriorityDataRow.MIN_VALUE = analysisPriorityData.MinimumValue;
			analysisPriorityDataRow.MAX_VALUE = analysisPriorityData.MaximumValue;
			analysisDataSet.AnalysisPriorityData.AddAnalysisPriorityDataRow(analysisPriorityDataRow);
		}
		Guid guid = PSUtility.NewSequentialUid();
		QueueUpdateAnalysis(analysisDataSet, forceRefreshPlannerData: false, guid);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["JobUid"] = guid;
		return Serializer.Shared.SerializeToJson((object)dictionary);
	}

	public void QueueUpdateAnalysis(AnalysisDataSet analysisDataSet, bool forceRefreshPlannerData, Guid jobUid)
	{
		_context.Error.SendTraceTag(1768321386u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Entering QueueUpdateAnalysis");
		QueueSystem queueSystem = new QueueSystem(_context);
		Sender queueSender = queueSystem.GetQueueSender();
		queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.AnalysisUpdate, QueueConstants.QueueMsgPriority.StandardPriority, analysisDataSet.Analysis[0].ANALYSIS_UID, jobUid);
		queueSender.Send(new AnalysisMessage(analysisDataSet, forceRefreshPlannerData));
		queueSender.EndMessageGroup();
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)211, (ProjectEntity)12, (ProjectAction)12);
		_context.Error.SendTraceTag(1768321388u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Leaving QueueUpdateAnalysis");
	}

	public AnalysisDataSet ReadAnalysisList()
	{
		_context.Error.SendTraceTag(1768321389u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Entering ReadAnalysisList");
		AnalysisDataSet result = _context.Dal.Operational.Optimizer.ReadAnalysisAndSolutionList();
		_context.Error.SendTraceTag(1768321390u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Leaving ReadAnalysisList");
		return result;
	}

	public AnalysisDataSet ReadAnalysis(Guid analysisUid)
	{
		_context.Error.SendTraceTag(1768321383u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering ReadAnalysis for AnalysisUid {0}", new object[1] { analysisUid }));
		AnalysisDataSet analysisDataSet = _context.Dal.Operational.Optimizer.ReadAnalysis(analysisUid);
		if (analysisDataSet == null || analysisDataSet.Analysis == null || analysisDataSet.Analysis.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(1768321384u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "analysis", PSErrorID.GeneralItemDoesNotExist);
		}
		_context.Error.SendTraceTag(1768321385u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving ReadAnalysis for AnalysisUid {0}", new object[1] { analysisUid }));
		return analysisDataSet;
	}

	public OptimizerMetricValue[] ReadMetricsValuesForOptimizerSolutions(Guid analysisUid, Guid[] solutionUIDs)
	{
		_context.Error.SendTraceTag(1987733103u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Entering OptimizerReadMetricsValuesForSolutions");
		string text = PSDBUtility.GuidArrayToCommaDelimitedString(solutionUIDs);
		if (text == null)
		{
			text = string.Empty;
		}
		OptimizerMetricValue[] result = null;
		DataSet dataSet = _context.Dal.Operational.Optimizer.ReadOptimizerMetricTotalsValuesForSolutions(analysisUid, text);
		if (dataSet == null || dataSet.Tables[0] == null || dataSet.Tables[0].Rows.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(1987733104u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Analysis", PSErrorID.OptimizerInvalidAnalysisUid);
		}
		else
		{
			List<OptimizerMetricValue> list = new List<OptimizerMetricValue>();
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				OptimizerMetricValue optimizerMetricValue = new OptimizerMetricValue();
				optimizerMetricValue.MetricUID = new Guid(row["METRIC_UID"].ToString());
				if (optimizerMetricValue.MetricUID != Planner.MetricUidAdditionalResourcesCost && optimizerMetricValue.MetricUID != Planner.MetricUidAdditionalResourcesFTE)
				{
					optimizerMetricValue.SolutionUID = new Guid(row["SOLUTION_UID"].ToString());
					optimizerMetricValue.value = System.Convert.ToDouble(row["NUM_VALUE"]);
					if (optimizerMetricValue.MetricUID == Microsoft.Office.Project.Server.Library.Optimizer.MetricUidProjectsSelected)
					{
						optimizerMetricValue.Name = PSResourceManager.PSI.GetString("OPTIMIZER_METRICS_PROJECTS_SELECTED_NAME", _context.LanguageCulture);
					}
					else if (optimizerMetricValue.MetricUID == Microsoft.Office.Project.Server.Library.Optimizer.MetricUidStrategicValue)
					{
						optimizerMetricValue.Name = PSResourceManager.PSI.GetString("OPTIMIZER_METRICS_STRATEGIC_VALUE_NAME", _context.LanguageCulture);
					}
					else
					{
						optimizerMetricValue.Name = (row.IsNull("METRIC_NAME") ? PSResourceManager.PSI.GetString("OPTIMIZER_TAG_DELETED_FIELD", _context.LanguageCulture) : ((string)row["METRIC_NAME"]));
					}
					list.Add(optimizerMetricValue);
				}
			}
			result = list.ToArray();
		}
		_context.Error.SendTraceTag(1987733105u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Leaving OptimizerReadMetricsValuesForSolutions");
		return result;
	}

	public DataTable ReadOptimizerAnalysisMetrics(Guid analysisUid, int metricType, int metricUsage)
	{
		_context.Error.SendTraceTag(875853878u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Entering ReadOptimizerAnalysisMetrics for analysisUid = {0}", analysisUid);
		DataSet dataSet = _context.Dal.Operational.Optimizer.ReadOptimizerAnalysisMetrics(analysisUid, metricType, metricUsage);
		if (dataSet == null)
		{
			_context.Error.AddGeneralErrorTag(875853879u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "AnalysisMetrics", PSErrorID.GeneralItemDoesNotExist);
			return null;
		}
		DataTable dataTable = dataSet.Tables[0];
		dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns["METRIC_UID"] };
		dataTable.Columns.Add("METRIC_NAME", typeof(string), string.Empty);
		if (metricUsage == 0 && metricType == 0)
		{
			DataRow dataRow = dataTable.Rows.Find(Planner.MetricUidAdditionalResourcesCost);
			if (dataRow != null)
			{
				dataRow["METRIC_NAME"] = PSResourceManager.PSI.GetString("OPTIMIZER_METRICS_ADDTIONAL_RESOURCES_NAME", _context.LanguageCulture);
			}
			else
			{
				dataRow = dataTable.NewRow();
				dataRow["ANALYSIS_UID"] = analysisUid;
				dataRow["METRIC_UID"] = Planner.MetricUidAdditionalResourcesCost;
				dataRow["METRIC_NAME"] = PSResourceManager.PSI.GetString("OPTIMIZER_METRICS_ADDTIONAL_RESOURCES_NAME", _context.LanguageCulture);
				dataRow["METRIC_POS"] = 0;
				dataTable.Rows.Add(dataRow);
			}
			dataRow = dataTable.Rows.Find(Microsoft.Office.Project.Server.Library.Optimizer.MetricUidProjectsSelected);
			if (dataRow != null)
			{
				dataRow["METRIC_NAME"] = PSResourceManager.PSI.GetString("OPTIMIZER_METRICS_PROJECTS_SELECTED_NAME", _context.LanguageCulture);
			}
			else
			{
				dataRow = dataTable.NewRow();
				dataRow["ANALYSIS_UID"] = analysisUid;
				dataRow["METRIC_UID"] = Microsoft.Office.Project.Server.Library.Optimizer.MetricUidProjectsSelected;
				dataRow["METRIC_NAME"] = PSResourceManager.PSI.GetString("OPTIMIZER_METRICS_PROJECTS_SELECTED_NAME", _context.LanguageCulture);
				dataRow["METRIC_POS"] = 1;
				dataTable.Rows.Add(dataRow);
			}
			dataRow = dataTable.Rows.Find(Microsoft.Office.Project.Server.Library.Optimizer.MetricUidStrategicValue);
			if (dataRow != null)
			{
				dataRow["METRIC_NAME"] = PSResourceManager.PSI.GetString("OPTIMIZER_METRICS_STRATEGIC_VALUE_NAME", _context.LanguageCulture);
			}
			else
			{
				dataRow = dataTable.NewRow();
				dataRow["ANALYSIS_UID"] = analysisUid;
				dataRow["METRIC_UID"] = Microsoft.Office.Project.Server.Library.Optimizer.MetricUidStrategicValue;
				dataRow["METRIC_NAME"] = PSResourceManager.PSI.GetString("OPTIMIZER_METRICS_STRATEGIC_VALUE_NAME", _context.LanguageCulture);
				dataRow["METRIC_POS"] = 2;
				dataTable.Rows.Add(dataRow);
			}
		}
		_context.Error.SendTraceTag(875853880u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Leaving ReadOptimizerAnalysisMetrics for analysisUid = {0}", analysisUid);
		return dataTable;
	}

	public bool UpdateOptimizerAnalysisMetrics(Guid analysisUid, Guid[] metricUIDs, int metricType, int metricUsage)
	{
		_context.Error.SendTraceTag(875853881u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Entering UpdateOptimizerAnalysisMetrics for analysisUid = {0}", analysisUid);
		if (metricUIDs.Length == 0)
		{
			_context.Error.AddGeneralErrorTag(875853921u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "array", PSErrorID.GeneralParameterCannotBeNull);
			return false;
		}
		if (analysisUid.Equals(Guid.Empty))
		{
			_context.Error.AddArrayItemErrorTag(875853922u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, analysisUid, "analysisUid", PSErrorID.GeneralSecurityAccessDenied);
			return false;
		}
		for (int i = 0; i < metricUIDs.Length; i++)
		{
			if (metricUIDs[i].Equals(Guid.Empty))
			{
				_context.Error.AddArrayItemErrorTag(875853923u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, metricUIDs[i], "metricUIDs", PSErrorID.GeneralSecurityAccessDenied);
				return false;
			}
		}
		try
		{
			_context.Dal.Operational.Optimizer.UpdateOptimizerAnalysisMetrics(analysisUid, PSDBUtility.GuidArrayToCommaDelimitedString(metricUIDs), metricType, metricUsage);
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(875853924u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "AnalysisMetrics", PSErrorID.OptimizerCannotUpdateAnalysisMetrics);
			_context.Error.SendTraceTag(875853925u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "UpdateOptimizerAnalysisMetrics error: {0}", ex);
			return false;
		}
		_context.Error.SendTraceTag(875853926u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Leaving UpdateOptimizerAnalysisMetrics for analysisUid = {0}", analysisUid);
		return true;
	}

	internal bool HandleDeleteAnalysis(Guid analysisUid)
	{
		_context.Dal.BeginTransaction();
		try
		{
			_context.Dal.Operational.Optimizer.DeleteAnalysis(analysisUid.ToString(string.Empty, CultureInfo.InvariantCulture));
			_context.Dal.CommitTransaction();
		}
		catch
		{
			_context.Dal.RollbackTransaction();
			_context.Error.AddGeneralErrorTag(846620273u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Analysis", PSErrorID.OptimizerCannotDeleteAnalysis, null);
			throw;
		}
		return true;
	}

	internal bool HandleCreateAnalysis(AnalysisDataSet analysisDataSet)
	{
		if (!ValidateAnalysisDataSet(analysisDataSet, forAdd: true, forceRefreshPlannerData: false, out var PrioritizationChanged, out var ProjectListChanged, out var _, out var PrioritiesDataChanged, out var ProjectImpactValuesChanged, out var PlannerDataChanged, out var HardConstraintChanged, out var _, out var PrioritizationTypeChanged, out var dsDriverPrioritizations, out var _, out var _))
		{
			return false;
		}
		if (_context.Error.HasErrors)
		{
			return false;
		}
		AnalysisDataSet ds = analysisDataSet.Copy() as AnalysisDataSet;
		SetupAnalysisDataSet(ds, dsDriverPrioritizations, PrioritizationChanged, PrioritizationTypeChanged, ProjectListChanged, PrioritiesDataChanged, ProjectImpactValuesChanged, PlannerDataChanged, HardConstraintChanged, forceRefreshPlannerData: false);
		if (_context.Error.HasErrors)
		{
			return false;
		}
		try
		{
			_context.Dal.Operational.Optimizer.UpdateOptimizerAnalysisViaADONET(ds);
		}
		catch
		{
			_context.Error.AddGeneralErrorTag(845965672u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Analyses", PSErrorID.OptimizerCannotCreateAnalysis, null);
			throw;
		}
		return true;
	}

	public bool HandleUpdateAnalysis(AnalysisDataSet analysisDataSet, bool forceRefreshPlannerData)
	{
		if (!ValidateAnalysisDataSet(analysisDataSet, forAdd: false, forceRefreshPlannerData, out var PrioritizationChanged, out var ProjectListChanged, out var forcedInOutAliasesChanged, out var PrioritiesDataChanged, out var ProjectImpactValuesChanged, out var PlannerDataChanged, out var HardConstraintChanged, out var ProjectDatesCFChanged, out var PrioritizationTypeChanged, out var dsDriverPrioritizations, out var dtprojects, out var dtProjectCustomFields))
		{
			return false;
		}
		if (_context.Error.HasErrors)
		{
			return false;
		}
		AnalysisDataSet analysisDataSet2 = analysisDataSet.Copy() as AnalysisDataSet;
		AnalysisDataSet dataSet = ReadAnalysis(analysisDataSet.Analysis[0].ANALYSIS_UID);
		analysisDataSet2.Merge(dataSet, preserveChanges: true);
		AnalysisDataSet.AnalysisRow analysisRow = analysisDataSet2.Analysis[0];
		if (analysisRow.ANALYSIS_TYPE != (int)analysisRow["ANALYSIS_TYPE", DataRowVersion.Original] || PrioritizationChanged || PrioritizationTypeChanged || HardConstraintChanged || ProjectListChanged || forcedInOutAliasesChanged || PrioritiesDataChanged || ProjectImpactValuesChanged)
		{
			CustomFieldDataSet.CustomFieldsRow customFieldsRow = dtProjectCustomFields.FindByMD_PROP_UID(analysisRow.HARD_CONSTRAINT_CF_UID);
			if (customFieldsRow == null || (customFieldsRow.MD_PROP_TYPE_ENUM != 15 && customFieldsRow.MD_PROP_TYPE_ENUM != 9) || !customFieldsRow.IsMD_LOOKUP_TABLE_UIDNull())
			{
				_context.Error.AddRowErrorTag(896168244u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, analysisRow, "HARD_CONSTRAINT_CF_UID", PSErrorID.OptimizerInvalidHardConstraintUid, null);
			}
			foreach (AnalysisDataSet.AnalysisProjectsRow row in analysisDataSet2.AnalysisProjects.Rows)
			{
				if (row.RowState != DataRowState.Deleted && dtprojects.FindByPROJ_UID(row.PROJ_UID) == null)
				{
					_context.Error.AddRowErrorTag(896168243u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "PROJ_UID", PSErrorID.OptimizerInvalidProjectUid);
				}
			}
		}
		if (_context.Error.HasErrors)
		{
			return false;
		}
		SetupAnalysisDataSet(analysisDataSet2, dsDriverPrioritizations, PrioritizationChanged, PrioritizationTypeChanged, ProjectListChanged, PrioritiesDataChanged, ProjectImpactValuesChanged, PlannerDataChanged, ProjectDatesCFChanged, forceRefreshPlannerData);
		if (_context.Error.HasErrors)
		{
			return false;
		}
		_context.Dal.BeginTransaction();
		try
		{
			if (PrioritizationChanged || PrioritizationTypeChanged || HardConstraintChanged || ProjectListChanged || PrioritiesDataChanged || ProjectImpactValuesChanged)
			{
				_context.Dal.Operational.Optimizer.DeleteTemporarySolutions(analysisDataSet.Analysis[0].ANALYSIS_UID);
			}
			_context.Dal.Operational.Optimizer.UpdateOptimizerAnalysisViaADONET(analysisDataSet2);
			_context.Dal.CommitTransaction();
		}
		catch
		{
			_context.Dal.RollbackTransaction();
			_context.Error.AddGeneralErrorTag(845965673u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Analyses", PSErrorID.OptimizerCannotUpdateAnalysis, null);
			throw;
		}
		return true;
	}

	public OptimizerDependencyDataSet CreateDependency(OptimizerDependencyDataSet dependencyDataSet)
	{
		_context.Error.SendTraceTag(1768321399u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Entering CreateDependency");
		if (!ValidateDependenciesDataSet(dependencyDataSet, forAdd: true))
		{
			return dependencyDataSet;
		}
		try
		{
			SetupDependenciesDataSet(dependencyDataSet);
			_context.Dal.Operational.Optimizer.UpdateOptimizerDependenciesViaADONET(dependencyDataSet);
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(1768321400u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Dependencies", PSErrorID.OptimizerCannotCreateDependency, null);
			_context.Error.SendTraceTag(846280247u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "CreateDependency error: {0}", ex);
		}
		dependencyDataSet.AcceptChanges();
		_context.Error.SendTraceTag(1768321401u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Leaving CreateDependency");
		return dependencyDataSet;
	}

	public OptimizerDependencyDataSet ReadDependency(Guid dependencyUid)
	{
		_context.Error.SendTraceTag(1768321402u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering ReadDependency for DependencyUid {0}", new object[1] { dependencyUid }));
		OptimizerDependencyDataSet optimizerDependencyDataSet = _context.Dal.Operational.Optimizer.ReadDependency(dependencyUid);
		if (optimizerDependencyDataSet == null || optimizerDependencyDataSet.OptimizerDependencies == null || optimizerDependencyDataSet.OptimizerDependencies.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(1768321633u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "OptimizerDependencies", PSErrorID.GeneralItemDoesNotExist);
		}
		_context.Error.SendTraceTag(1768321634u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving ReadDependency for DependencyUid {0}", new object[1] { dependencyUid }));
		return optimizerDependencyDataSet;
	}

	public void DeleteDependencies(Guid[] dependencyUids)
	{
		_context.Error.SendTraceTag(1768321635u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Entering DeleteDependencies");
		if (dependencyUids.Length == 0)
		{
			return;
		}
		ValidateDependenciesForDelete(dependencyUids);
		if (!_context.Error.HasErrors)
		{
			_context.Dal.BeginTransaction();
			try
			{
				_context.Dal.Operational.Optimizer.DeleteDependencies(PSDBUtility.GuidArrayToCommaDelimitedString(dependencyUids));
				_context.Dal.CommitTransaction();
			}
			catch (Exception ex)
			{
				_context.Dal.RollbackTransaction();
				_context.Error.AddGeneralErrorTag(1768321636u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Dependencies", PSErrorID.OptimizerCannotDeleteDependency, null);
				_context.Error.SendTraceTag(825386548u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "DeleteDependencies error: {0}", ex);
			}
			_context.Error.SendTraceTag(1768321637u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Leaving DeleteDependencies");
		}
	}

	public OptimizerDependencyDataSet UpdateDependency(OptimizerDependencyDataSet dependencyDataSet)
	{
		_context.Error.SendTraceTag(1768321638u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Entering UpdateDependency");
		if (!ValidateDependenciesDataSet(dependencyDataSet, forAdd: false))
		{
			return dependencyDataSet;
		}
		try
		{
			SetupDependenciesDataSet(dependencyDataSet);
			_context.Dal.Operational.Optimizer.UpdateOptimizerDependenciesViaADONET(dependencyDataSet);
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(1768321639u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Dependencies", PSErrorID.OptimizerCannotUpdateDependency, null);
			_context.Error.SendTraceTag(825386549u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "UpdateDependency error: {0}", ex);
		}
		dependencyDataSet.AcceptChanges();
		_context.Error.SendTraceTag(1768321640u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Leaving UpdateDependency");
		return dependencyDataSet;
	}

	public OptimizerDependencyDataSet ReadDependencyList()
	{
		_context.Error.SendTraceTag(1768321641u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Entering ReadDependencyList");
		OptimizerDependencyDataSet result = _context.Dal.Operational.Optimizer.ReadDependenciesList();
		_context.Error.SendTraceTag(1768321642u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Leaving ReadDependencyList");
		return result;
	}

	internal List<double> CalculateOptimizedProjectPriorities(AnalysisDataSet analysisDataSet, out double weightsSum)
	{
		Guid aNALYSIS_UID = analysisDataSet.Analysis[0].ANALYSIS_UID;
		List<double> list = new List<double>();
		DriverPrioritizationDataSet driverPrioritizationDataSet = _context.Dal.Operational.Driver.ReadPrioritizationSession(analysisDataSet.Analysis[0].PRIORITIZATION_UID);
		DataView defaultView = driverPrioritizationDataSet.PrioritizationEntries.DefaultView;
		defaultView.Sort = "DRIVER_UID";
		for (int i = 0; i < defaultView.Count; i++)
		{
			DriverPrioritizationDataSet.PrioritizationEntriesRow prioritizationEntriesRow = defaultView[i].Row as DriverPrioritizationDataSet.PrioritizationEntriesRow;
			list.Add(prioritizationEntriesRow.DRIVER_PRIORITY);
		}
		weightsSum = 0.0;
		try
		{
			List<double> list2 = new List<double>();
			OptimizerMain optimizerMain = new OptimizerMain(_context, aNALYSIS_UID, analysisDataSet, driverPrioritizationDataSet);
			optimizerMain.CalculatePriorities(2, list, out var _, out weightsSum, list2);
			return list2;
		}
		catch (FileNotFoundException ex)
		{
			_context.Error.AddGeneralErrorTag(1768321648u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "OptimizerEngine.CalculateProjectPriorities", PSErrorID.OptimizerCannotLoadOptimizationEngine);
			_context.Error.SendTraceTag(1664186737u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "CalculateOptimizedProjectPriorities: An unexpected error occurred: {0}", ex);
		}
		catch (FileLoadException ex2)
		{
			_context.Error.AddGeneralErrorTag(1768321649u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "OptimizerEngine.CalculateProjectPriorities", PSErrorID.OptimizerCannotLoadOptimizationEngine);
			_context.Error.SendTraceTag(1664186738u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "CalculateOptimizedProjectPriorities: An unexpected error occurred: {0}", ex2);
		}
		return null;
	}

	private bool ValidateAnalysisDataSet(AnalysisDataSet ds, bool forAdd, bool forceRefreshPlannerData, out bool PrioritizationChanged, out bool ProjectListChanged, out bool forcedInOutAliasesChanged, out bool PrioritiesDataChanged, out bool ProjectImpactValuesChanged, out bool PlannerDataChanged, out bool HardConstraintChanged, out bool ProjectDatesCFChanged, out bool PrioritizationTypeChanged, out DriverPrioritizationDataSet dsDriverPrioritizations, out ProjectDataSet.ProjectDataTable dtprojects, out CustomFieldDataSet.CustomFieldsDataTable dtProjectCustomFields)
	{
		PrioritizationChanged = (ProjectListChanged = (forcedInOutAliasesChanged = (PrioritiesDataChanged = (ProjectImpactValuesChanged = (PlannerDataChanged = (HardConstraintChanged = (PrioritizationTypeChanged = (ProjectDatesCFChanged = false))))))));
		dsDriverPrioritizations = new DriverPrioritizationDataSet();
		dtprojects = new ProjectDataSet.ProjectDataTable();
		dtProjectCustomFields = new CustomFieldDataSet.CustomFieldsDataTable();
		if (ds == null)
		{
			_context.Error.AddGeneralErrorTag(1768321892u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "analysis", PSErrorID.GeneralParameterCannotBeNull);
			return false;
		}
		if (ds.Analysis == null || ds.AnalysisProjects == null || ds.AnalysisPriorityData == null || ds.AnalysisProjectImpact == null || ds.AnalysisOptimizerSolutions == null || ds.AnalysisPlannerSolutions == null || ds.AnalysisRoleRates == null || ds.AnalysisProjectRequirementsByRole == null || ds.AnalysisRemainingCapacityByRole == null)
		{
			_context.Error.AddGeneralErrorTag(1768321893u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "analysis", PSErrorID.GeneralDataTableCannotBeNull);
			return false;
		}
		if (ds.Analysis.Rows.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(1768321894u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "analysis", PSErrorID.GeneralItemDoesNotExist);
			return false;
		}
		try
		{
			ds.EnforceConstraints = true;
		}
		catch (ConstraintException ex)
		{
			_context.Error.AddGeneralErrorTag(1768321895u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "AnalysisDataSet", PSErrorID.GeneralDatasetConstraints);
			_context.Error.SendTraceTag(1664186739u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "ValidateAnalysisDataSet: An unexpected error occurred: {0}", ex);
			return false;
		}
		ValidatePlannerReadOnlyAnalysisTables(ds);
		ValidateOptimizerReadOnlyTables(ds);
		if (_context.Error.HasErrors)
		{
			return false;
		}
		if (ds.Analysis[0].PRIORITIZATION_TYPE == 0 && !ds.Analysis[0].IsPRIORITIZATION_UIDNull())
		{
			dsDriverPrioritizations = _context.Dal.Operational.Driver.ReadPrioritizationSession(ds.Analysis[0].PRIORITIZATION_UID);
		}
		dtProjectCustomFields = _context.Dal.CustomField.ReadCustomFieldsByEntityUid(new Guid(EntityCollection.Entities.ProjectEntity.UniqueId)).CustomFields;
		ValidateAnalysis(ds, dsDriverPrioritizations, dtProjectCustomFields, forAdd, out PrioritizationChanged, out HardConstraintChanged, out PrioritizationTypeChanged, out forcedInOutAliasesChanged, out var hasOptimizerSolutions, out var hasPlannerSolutions);
		dtprojects = _context.Dal.Operational.Project.ReadProjectList().Project;
		ProjectListChanged = ValidateAnalysisProjects(ds, forAdd, dtprojects);
		PrioritiesDataChanged = ValidateAnalysisPriorityData(ds, dtProjectCustomFields, forAdd);
		ProjectImpactValuesChanged = ValidateAnalysisProjectImpact(ds, dsDriverPrioritizations, forAdd);
		ValidateAnalysisForPlanner(ds.Analysis[0], dtProjectCustomFields, out PlannerDataChanged, out ProjectDatesCFChanged);
		if ((PrioritizationChanged || ProjectListChanged || PrioritiesDataChanged || ProjectImpactValuesChanged || HardConstraintChanged || PrioritizationTypeChanged) && hasOptimizerSolutions)
		{
			_context.Error.AddGeneralErrorTag(846557562u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Analysis", PSErrorID.OptimizerCannotEditAnalysis, null);
		}
		if (PlannerDataChanged && hasPlannerSolutions)
		{
			_context.Error.AddGeneralErrorTag(846557744u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Analysis", PSErrorID.OptimizerCannotEditAnalysis, null);
		}
		return !_context.Error.HasErrors;
	}

	private void ValidateAnalysis(AnalysisDataSet ds, DriverPrioritizationDataSet dsDriverPriorizations, CustomFieldDataSet.CustomFieldsDataTable dtProjectCustomFields, bool forAdd, out bool PrioritizationChanged, out bool HardConstraintChanged, out bool PrioritizationTypeChanged, out bool forcedInOutAliasesChanged, out bool hasOptimizerSolutions, out bool hasPlannerSolutions)
	{
		PrioritizationChanged = (HardConstraintChanged = (PrioritizationTypeChanged = (forcedInOutAliasesChanged = (hasOptimizerSolutions = (hasPlannerSolutions = false)))));
		if (ds.Analysis.Rows.Count > 1)
		{
			_context.Error.AddGeneralErrorTag(1768321896u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Analysis", forAdd ? PSErrorID.OptimizerCannotCreateMultipleAnalyses : PSErrorID.OptimizerCannotUpdateMultipleAnalyses, null);
			return;
		}
		AnalysisDataSet.AnalysisRow analysisRow = ds.Analysis[0];
		if (!forAdd)
		{
			_context.Dal.Operational.Optimizer.CheckAnalysisSolutions(analysisRow.ANALYSIS_UID, out hasOptimizerSolutions, out hasPlannerSolutions);
		}
		CustomFieldDataSet.CustomFieldsDataTable customFields = _context.Dal.CustomField.ReadCustomFieldsByEntityUid(Microsoft.Office.Project.Server.Library.Optimizer.PROJECT_IMPACT_ENTITY_UID).CustomFields;
		if (analysisRow.RowState == DataRowState.Unchanged)
		{
			return;
		}
		if (analysisRow.RowState == DataRowState.Deleted)
		{
			_context.Error.AddGeneralErrorTag(1768321897u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Analysis", PSErrorID.GeneralOnlyUpdatesAllowed, null);
			return;
		}
		if (forAdd && analysisRow.RowState == DataRowState.Modified)
		{
			_context.Error.AddGeneralErrorTag(1768321898u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Analysis", PSErrorID.GeneralOnlyInsertsAllowed, null);
		}
		if (forAdd || analysisRow.ANALYSIS_TYPE != (int)analysisRow["ANALYSIS_TYPE", DataRowVersion.Original])
		{
			switch (analysisRow.ANALYSIS_TYPE)
			{
			case 0:
				if (!analysisRow.IsHORIZON_START_DATENull() || !analysisRow.IsHORIZON_END_DATENull() || !analysisRow.IsROLE_CUSTOM_FIELD_UIDNull())
				{
					_context.Error.AddRowErrorTag(1885954421u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, analysisRow, "ANALYSIS_TYPE", PSErrorID.OptimizerInvalidPlannerData);
				}
				if (hasOptimizerSolutions)
				{
					_context.Error.AddRowErrorTag(2021290092u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, analysisRow, "ANALYSIS_TYPE", PSErrorID.OptimizerCannotEditAnalysis);
				}
				break;
			default:
				_context.Error.AddRowErrorTag(1885954422u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, analysisRow, "ANALYSIS_TYPE", PSErrorID.OptimizerInvalidAnalysisType);
				break;
			case 2:
				break;
			}
		}
		if (!analysisRow.IsDEPARTMENT_UIDNull())
		{
			DepartmentsDataSet departmentsDataSet = _context.Dal.Operational.Admin.ReadDepartments(_context.LCID);
			if (departmentsDataSet != null && departmentsDataSet.Departments.FindByDEPARTMENT_UID(analysisRow.DEPARTMENT_UID) == null)
			{
				_context.Error.AddRowErrorTag(862155574u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, analysisRow, "DEPARTMENT_UID", PSErrorID.OptimizerInvalidDepartmentUid);
			}
		}
		switch (analysisRow.PRIORITIZATION_TYPE)
		{
		case 1:
			if (!analysisRow.IsPRIORITIZATION_UIDNull())
			{
				_context.Error.AddRowErrorTag(1768321899u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, analysisRow, "PRIORITIZATION_UID", PSErrorID.OptimizerCannotAddPrioritizationToCFAnalysis);
			}
			if (!analysisRow.IsPROJECT_IMPACT_CF_UIDNull())
			{
				_context.Error.AddRowErrorTag(1987733109u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, analysisRow, "PROJECT_IMPACT_CF_UID", PSErrorID.OptimizerCannotAddImpactCFUIDToCFAnalysis);
			}
			break;
		case 0:
			if (analysisRow.IsPRIORITIZATION_UIDNull() || (!analysisRow.IsPRIORITIZATION_UIDNull() && dsDriverPriorizations.Prioritization.FindByPRIORITIZATION_UID(analysisRow.PRIORITIZATION_UID) == null))
			{
				_context.Error.AddRowErrorTag(1768321900u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, analysisRow, "PRIORITIZATION_UID", PSErrorID.OptimizerInvalidPrioritizationUid);
			}
			break;
		default:
			_context.Error.AddRowErrorTag(1768321901u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, analysisRow, "PRIORITIZATION_TYPE", PSErrorID.OptimizerInvalidPrioritizationType);
			break;
		}
		if (ds.Analysis[0].PRIORITIZATION_TYPE == 0 && ((analysisRow.RowState == DataRowState.Added && !analysisRow.IsPRIORITIZATION_UIDNull()) || (analysisRow.RowState == DataRowState.Modified && !analysisRow.IsPRIORITIZATION_UIDNull() && !analysisRow.PRIORITIZATION_UID.Equals(analysisRow[ds.Analysis.PRIORITIZATION_UIDColumn.ColumnName, DataRowVersion.Original]))))
		{
			PrioritizationChanged = true;
			ValidatePrioritizationComplete(dsDriverPriorizations);
		}
		if (analysisRow.PRIORITIZATION_TYPE == 0 && (analysisRow.IsPROJECT_IMPACT_CF_UIDNull() || customFields.FindByMD_PROP_UID(analysisRow.PROJECT_IMPACT_CF_UID) == null))
		{
			_context.Error.AddRowErrorTag(1768321902u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, analysisRow, "MD_PROP_UID", PSErrorID.OptimizerInvalidCustomFieldUid);
		}
		if (analysisRow.RowState == DataRowState.Modified && !analysisRow.PRIORITIZATION_TYPE.Equals(analysisRow[ds.Analysis.PRIORITIZATION_TYPEColumn.ColumnName, DataRowVersion.Original]))
		{
			PrioritizationTypeChanged = true;
		}
		if (analysisRow.RowState == DataRowState.Modified && !analysisRow.HARD_CONSTRAINT_CF_UID.Equals(analysisRow[ds.Analysis.HARD_CONSTRAINT_CF_UIDColumn.ColumnName, DataRowVersion.Original]))
		{
			HardConstraintChanged = true;
		}
		if (analysisRow.RowState == DataRowState.Added || HardConstraintChanged)
		{
			CustomFieldDataSet.CustomFieldsRow customFieldsRow = dtProjectCustomFields.FindByMD_PROP_UID(analysisRow.HARD_CONSTRAINT_CF_UID);
			if (customFieldsRow == null || (customFieldsRow.MD_PROP_TYPE_ENUM != 15 && customFieldsRow.MD_PROP_TYPE_ENUM != 9) || !customFieldsRow.IsMD_LOOKUP_TABLE_UIDNull())
			{
				_context.Error.AddRowErrorTag(1768321903u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, analysisRow, "HARD_CONSTRAINT_CF_UID", PSErrorID.OptimizerInvalidHardConstraintUid, null);
			}
		}
		analysisRow.ANALYSIS_NAME = analysisRow.ANALYSIS_NAME.Trim();
		if (!_context.Dal.Operational.Optimizer.CheckDuplicateAnalysisName(analysisRow.ANALYSIS_NAME, forAdd ? Guid.Empty : analysisRow.ANALYSIS_UID))
		{
			_context.Error.AddRowErrorTag(1768321904u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, analysisRow, "ANALYSIS_NAME", PSErrorID.GeneralDuplicatedNames, analysisRow.ANALYSIS_NAME);
		}
		if (analysisRow.ANALYSIS_NAME.Length == 0)
		{
			_context.Error.AddRowErrorTag(1768321905u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, analysisRow, "ANALYSIS_NAME", PSErrorID.GeneralNameCannotBeBlank);
		}
		if (analysisRow.ANALYSIS_NAME.Length > 255)
		{
			_context.Error.AddRowErrorTag(1768321906u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, analysisRow, "ANALYSIS_NAME", PSErrorID.GeneralNameTooLong);
		}
		if (!analysisRow.IsANALYSIS_DESCRIPTIONNull() && analysisRow.ANALYSIS_DESCRIPTION.Length > 1000)
		{
			_context.Error.AddRowErrorTag(1768321907u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, analysisRow, "ANALYSIS_DESCRIPTION", PSErrorID.GeneralDescTooLong);
		}
		ValidateAnalysisForcedLookupTables(analysisRow, out forcedInOutAliasesChanged);
	}

	private void ValidateOptimizerReadOnlyTables(AnalysisDataSet ds)
	{
		if (ds.AnalysisOptimizerSolutions.GetChanges() != null)
		{
			_context.Error.AddGeneralErrorTag(1885954673u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Analysis", PSErrorID.OptimizerTableIsReadOnly, null);
		}
	}

	private bool ValidateAnalysisProjects(AnalysisDataSet ds, bool forAdd, ProjectDataSet.ProjectDataTable dtprojects)
	{
		bool result = false;
		AnalysisDataSet.AnalysisProjectsDataTable analysisProjectsDataTable = (AnalysisDataSet.AnalysisProjectsDataTable)ds.AnalysisProjects.GetChanges(DataRowState.Unchanged | DataRowState.Added | DataRowState.Modified);
		if (forAdd && (analysisProjectsDataTable == null || analysisProjectsDataTable.Rows.Count == 0))
		{
			_context.Error.AddGeneralErrorTag(2036623987u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "AnalysisProjects", PSErrorID.OptimizerInvalidProjectsNumber, null);
		}
		if (!forAdd && ds.AnalysisProjects.GetChanges() != null && (analysisProjectsDataTable == null || analysisProjectsDataTable.Rows.Count == 0))
		{
			_context.Error.AddGeneralErrorTag(842429538u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "AnalysisProjects", PSErrorID.OptimizerInvalidProjectsNumber, null);
		}
		if (analysisProjectsDataTable != null && analysisProjectsDataTable.Rows.Count > 800)
		{
			_context.Error.AddGeneralErrorTag(1647849585u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "AnalysisProjects", PSErrorID.OptimizerTooManyProjectsInAnalysis);
		}
		if (ds.AnalysisProjects.GetChanges() == null)
		{
			return result;
		}
		foreach (AnalysisDataSet.AnalysisProjectsRow row in ds.AnalysisProjects.Rows)
		{
			if (row.RowState == DataRowState.Unchanged)
			{
				continue;
			}
			if (forAdd && (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Modified))
			{
				_context.Error.AddGeneralErrorTag(1768321908u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "AnalysisProjects", PSErrorID.GeneralOnlyInsertsAllowed, null);
				continue;
			}
			if (row.RowState == DataRowState.Modified)
			{
				_context.Error.AddRowErrorTag(1768321909u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "PROJ_UID", PSErrorID.OptimizerCannotChangeAnalysisProjects);
				continue;
			}
			if (row.RowState == DataRowState.Deleted)
			{
				result = true;
				continue;
			}
			if (dtprojects.FindByPROJ_UID(row.PROJ_UID) == null)
			{
				_context.Error.AddRowErrorTag(1768321910u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "PROJ_UID", PSErrorID.OptimizerInvalidProjectUid);
			}
			else
			{
				result = true;
			}
			if ((row.RowState == DataRowState.Added && !row.IsPRIORITYNull()) || (row.RowState == DataRowState.Modified && !row.IsPRIORITYNull() && row.PRIORITY != (double)row[ds.AnalysisProjects.PRIORITYColumn.ColumnName, DataRowVersion.Original]))
			{
				_context.Error.AddRowErrorTag(1886022006u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "PRIORITY", PSErrorID.GeneralReadOnlyColumn);
			}
			else if ((row.RowState == DataRowState.Added && !row.IsABSOLUTE_PRIORITYNull()) || (row.RowState == DataRowState.Modified && !row.IsABSOLUTE_PRIORITYNull() && row.ABSOLUTE_PRIORITY != (double)row[ds.AnalysisProjects.ABSOLUTE_PRIORITYColumn.ColumnName, DataRowVersion.Original]))
			{
				_context.Error.AddRowErrorTag(1987733110u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "ABSOLUTE_PRIORITY", PSErrorID.GeneralReadOnlyColumn);
			}
			else
			{
				ValidateAnalysisProjectForPlanner(row);
			}
		}
		return result;
	}

	private bool ValidateAnalysisPriorityData(AnalysisDataSet ds, CustomFieldDataSet.CustomFieldsDataTable dtprojectcustomfields, bool forAdd)
	{
		if (ds.AnalysisPriorityData.GetChanges() == null)
		{
			return false;
		}
		if (ds.Analysis[0].PRIORITIZATION_TYPE != 1)
		{
			AnalysisDataSet.AnalysisPriorityDataDataTable analysisPriorityDataDataTable = (AnalysisDataSet.AnalysisPriorityDataDataTable)ds.AnalysisPriorityData.GetChanges(DataRowState.Added | DataRowState.Modified);
			if (analysisPriorityDataDataTable != null && analysisPriorityDataDataTable.Count != 0)
			{
				_context.Error.AddGeneralErrorTag(1768321911u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "AnalysisPriorityData", PSErrorID.OptimizerCannotChangePriorityData, null);
				return false;
			}
		}
		decimal num = 0m;
		foreach (AnalysisDataSet.AnalysisPriorityDataRow row in ds.AnalysisPriorityData.Rows)
		{
			if (forAdd && (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Modified))
			{
				_context.Error.AddGeneralErrorTag(1768321912u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "AnalysisPriorityData", PSErrorID.GeneralOnlyInsertsAllowed, null);
			}
			else
			{
				if (row.RowState == DataRowState.Deleted)
				{
					continue;
				}
				num += (decimal)row.WEIGHT;
				if (row.RowState != DataRowState.Unchanged)
				{
					CustomFieldDataSet.CustomFieldsRow customFieldsRow = dtprojectcustomfields.FindByMD_PROP_UID(row.MD_PROP_UID);
					if (customFieldsRow == null || (customFieldsRow.MD_PROP_TYPE_ENUM != 15 && customFieldsRow.MD_PROP_TYPE_ENUM != 9))
					{
						_context.Error.AddRowErrorTag(1768321913u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "MD_PROP_UID", PSErrorID.OptimizerInvalidCustomFieldUid, null);
					}
					if (row.MIN_VALUE >= row.MAX_VALUE)
					{
						_context.Error.AddRowErrorTag(1768321914u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "MIN_VALUE", PSErrorID.OptimizerInvalidRange, null);
					}
				}
			}
		}
		if (num != 100m)
		{
			_context.Error.AddGeneralErrorTag(1633957225u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "AnalysisPriorityData", PSErrorID.OptimizerNonNormalizedWeights, null);
		}
		return true;
	}

	private bool ValidateAnalysisProjectImpact(AnalysisDataSet ds, DriverPrioritizationDataSet dsDriverPrioritizations, bool forAdd)
	{
		if (ds.AnalysisProjectImpact.GetChanges() == null)
		{
			return false;
		}
		if (ds.Analysis[0].PRIORITIZATION_TYPE != 0)
		{
			AnalysisDataSet.AnalysisProjectImpactDataTable analysisProjectImpactDataTable = (AnalysisDataSet.AnalysisProjectImpactDataTable)ds.AnalysisProjectImpact.GetChanges(DataRowState.Added | DataRowState.Modified);
			if (analysisProjectImpactDataTable != null && analysisProjectImpactDataTable.Count != 0)
			{
				_context.Error.AddGeneralErrorTag(845965674u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "AnalysisPriorityData", PSErrorID.OptimizerCannotChangeImpactData, null);
				return false;
			}
		}
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		foreach (AnalysisDataSet.AnalysisProjectImpactRow row in ds.AnalysisProjectImpact.Rows)
		{
			if (forAdd && (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Modified))
			{
				_context.Error.AddGeneralErrorTag(1768322145u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "AnalysisProjectImpact", PSErrorID.GeneralOnlyInsertsAllowed, null);
			}
			else if (row.RowState == DataRowState.Added || row.RowState == DataRowState.Modified)
			{
				if (!arrayList.Contains(row.DRIVER_UID))
				{
					arrayList.Add(row.DRIVER_UID);
				}
				if (!arrayList2.Contains(row.LT_STRUCT_UID))
				{
					arrayList2.Add(row.LT_STRUCT_UID);
				}
			}
		}
		if (dsDriverPrioritizations == null)
		{
			return false;
		}
		for (int i = 0; i < arrayList.Count; i++)
		{
			if (dsDriverPrioritizations.PrioritizationEntries.FindByPRIORITIZATION_UIDDRIVER_UID(ds.Analysis[0].PRIORITIZATION_UID, (Guid)arrayList[i]) == null)
			{
				_context.Error.AddGeneralErrorTag(1885954674u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "AnalysisProjectImpact", PSErrorID.OptimizerInvalidDriverUid, null);
			}
		}
		LookupTable lookupTable = new LookupTable(_context);
		LookupTableDataSet lookupTableDataSet = lookupTable.ReadLookupTablesByUids(new Guid[1] { LookupTables.PROJECT_IMPACT_LT_UID }, autoCheckOut: false, _context.LCID);
		for (int j = 0; j < arrayList2.Count; j++)
		{
			if (lookupTableDataSet.LookupTableTrees.FindByLT_STRUCT_UID((Guid)arrayList2[j]) == null)
			{
				_context.Error.AddGeneralErrorTag(1885954676u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "LT_STRUCT_UID", PSErrorID.OptimizerInvalidProjectImpactValue, null);
			}
		}
		return true;
	}

	private void ValidatePrioritizationComplete(DriverPrioritizationDataSet dsDriverPrioritizations)
	{
		if (dsDriverPrioritizations.Prioritization.Count != 0)
		{
			int count = dsDriverPrioritizations.PrioritizationEntries.Count;
			if (count < 2)
			{
				_context.Error.AddGeneralErrorTag(1768322148u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "analysis", PSErrorID.OptimizerDriversNotFilled, null);
			}
			if (dsDriverPrioritizations.Prioritization[0].IsPRIORITIZATION_IS_COMPLETENull() || !dsDriverPrioritizations.Prioritization[0].PRIORITIZATION_IS_COMPLETE)
			{
				_context.Error.AddGeneralErrorTag(1768322149u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "analysis", PSErrorID.OptimizerDriverRelationsNotFilled, null);
			}
		}
	}

	private void SetupAnalysisDataSet(AnalysisDataSet ds, DriverPrioritizationDataSet dsDriverPrioritizations, bool prioritizationChanged, bool prioritizationTypeChanged, bool projectListChanged, bool prioritiesDataChanged, bool projectImpactValuesChanged, bool plannerDataChanged, bool ProjectDatesCFChanged, bool forceRefreshPlannerData)
	{
		if (prioritizationTypeChanged)
		{
			HandlePrioritizationTypeChanged(ds);
		}
		if (prioritizationChanged)
		{
			HandlePrioritizationChanged(ds, dsDriverPrioritizations, ref projectImpactValuesChanged);
		}
		if (projectListChanged)
		{
			HandleProjectListChanged(ds);
		}
		if (projectListChanged || prioritizationChanged || prioritizationTypeChanged)
		{
			AddProjectImpactValuesFromPublished(ds, dsDriverPrioritizations, ref projectImpactValuesChanged);
		}
		if (projectListChanged || prioritiesDataChanged || projectImpactValuesChanged)
		{
			CalculateProjectPriorities(ds);
		}
		try
		{
			HandlePlannerDataChanged(ds, projectListChanged, plannerDataChanged, ProjectDatesCFChanged, forceRefreshPlannerData);
		}
		catch (OverflowException ex)
		{
			_context.Error.AddGeneralErrorTag(846619770u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "analysis", PSErrorID.PlannerDecimalOverflowError);
			_context.Error.SendTraceTag(1664186740u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "SetupAnalysisDataSet: An unexpected error occurred: {0}", ex);
		}
		AddResourceInformation(ds);
	}

	private static void HandlePrioritizationTypeChanged(AnalysisDataSet ds)
	{
		if (ds.Analysis[0].PRIORITIZATION_TYPE != 0)
		{
			foreach (AnalysisDataSet.AnalysisProjectImpactRow row in ds.AnalysisProjectImpact.Rows)
			{
				if (row.RowState != DataRowState.Deleted)
				{
					row.Delete();
				}
			}
		}
		if (ds.Analysis[0].PRIORITIZATION_TYPE != 1)
		{
			foreach (AnalysisDataSet.AnalysisPriorityDataRow row2 in ds.AnalysisPriorityData.Rows)
			{
				if (row2.RowState != DataRowState.Deleted)
				{
					row2.Delete();
				}
			}
		}
		foreach (AnalysisDataSet.AnalysisProjectsRow row3 in ds.AnalysisProjects.Rows)
		{
			if (row3.RowState != DataRowState.Deleted)
			{
				double pRIORITY = (row3.ABSOLUTE_PRIORITY = 0.0);
				row3.PRIORITY = pRIORITY;
			}
		}
	}

	private static void HandlePrioritizationChanged(AnalysisDataSet ds, DriverPrioritizationDataSet dsDriverPrioritizations, ref bool projectImpactValuesChanged)
	{
		foreach (AnalysisDataSet.AnalysisProjectImpactRow row in ds.AnalysisProjectImpact.Rows)
		{
			if (row.RowState != DataRowState.Deleted && dsDriverPrioritizations.PrioritizationEntries.FindByPRIORITIZATION_UIDDRIVER_UID(ds.Analysis[0].PRIORITIZATION_UID, row.DRIVER_UID) == null)
			{
				row.Delete();
				projectImpactValuesChanged = true;
			}
		}
	}

	private void CalculateAggregatedProjectPriorities(AnalysisDataSet ds)
	{
		try
		{
			Microsoft.Office.Project.Server.Library.Optimizer.AutoWeights autoWeights = Microsoft.Office.Project.Server.Library.Optimizer.AutoWeights.UseAutoWeights;
			List<Guid> list = new List<Guid>();
			List<Guid> list2 = new List<Guid>();
			foreach (AnalysisDataSet.AnalysisProjectsRow row in ds.AnalysisProjects.Rows)
			{
				if (row.RowState != DataRowState.Deleted)
				{
					list2.Add(row.PROJ_UID);
				}
			}
			foreach (AnalysisDataSet.AnalysisPriorityDataRow row2 in ds.AnalysisPriorityData.Rows)
			{
				if (row2.RowState != DataRowState.Deleted)
				{
					list.Add(row2.MD_PROP_UID);
				}
			}
			ProjectDataSet projectDataSet = _context.Dal.Operational.Optimizer.ReadProjects(PSDBUtility.GuidArrayToCommaDelimitedString(list2.ToArray()), PSDBUtility.GuidArrayToCommaDelimitedString(list.ToArray()), _context.LCID);
			projectDataSet.ProjectCustomFields.PrimaryKey = new DataColumn[2]
			{
				projectDataSet.ProjectCustomFields.MD_PROP_UIDColumn,
				projectDataSet.ProjectCustomFields.PROJ_UIDColumn
			};
			double num = 0.0;
			decimal num2 = decimal.MinValue;
			decimal num3 = decimal.MaxValue;
			decimal num4 = 0m;
			foreach (AnalysisDataSet.AnalysisProjectsRow row3 in ds.AnalysisProjects.Rows)
			{
				if (row3.RowState == DataRowState.Deleted)
				{
					continue;
				}
				double num5 = 0.0;
				foreach (AnalysisDataSet.AnalysisPriorityDataRow row4 in ds.AnalysisPriorityData.Rows)
				{
					if (row4.RowState == DataRowState.Deleted)
					{
						continue;
					}
					decimal num6 = 0m;
					object[] keys = new object[2] { row4.MD_PROP_UID, row3.PROJ_UID };
					if (projectDataSet.ProjectCustomFields.Rows.Find(keys) is ProjectDataSet.ProjectCustomFieldsRow { FIELD_TYPE_ENUM: var fIELD_TYPE_ENUM } projectCustomFieldsRow)
					{
						num6 = fIELD_TYPE_ENUM switch
						{
							15 => projectCustomFieldsRow.IsNUM_VALUENull() ? 0m : projectCustomFieldsRow.NUM_VALUE, 
							9 => projectCustomFieldsRow.IsNUM_VALUENull() ? 0m : (projectCustomFieldsRow.NUM_VALUE / 100m), 
							_ => throw new NotImplementedException(), 
						};
						decimal mIN_VALUE = row4.MIN_VALUE;
						decimal mAX_VALUE = row4.MAX_VALUE;
						num6 = Math.Max(Math.Min(num6, mAX_VALUE), mIN_VALUE);
						num2 = Math.Max(num2, mAX_VALUE);
						num3 = Math.Min(num3, mIN_VALUE);
						if (mAX_VALUE - mIN_VALUE > 0m)
						{
							num5 = ((autoWeights != Microsoft.Office.Project.Server.Library.Optimizer.AutoWeights.UseAutoWeights) ? (num5 + row4.WEIGHT * decimal.ToDouble(num6 - mIN_VALUE)) : (num5 + row4.WEIGHT * decimal.ToDouble((num6 - mIN_VALUE) / (mAX_VALUE - mIN_VALUE))));
						}
					}
				}
				num += num5;
				row3.ABSOLUTE_PRIORITY = num5;
			}
			if (autoWeights == Microsoft.Office.Project.Server.Library.Optimizer.AutoWeights.DoNotUseAutoWeights)
			{
				num = 0.0;
				num4 = num2 - num3;
				foreach (AnalysisDataSet.AnalysisProjectsRow row5 in ds.AnalysisProjects.Rows)
				{
					if (row5.RowState != DataRowState.Deleted)
					{
						row5.ABSOLUTE_PRIORITY = ((num4 == 0m) ? 0.0 : (row5.ABSOLUTE_PRIORITY / decimal.ToDouble(num4)));
						num += row5.ABSOLUTE_PRIORITY;
					}
				}
			}
			foreach (AnalysisDataSet.AnalysisProjectsRow row6 in ds.AnalysisProjects.Rows)
			{
				if (row6.RowState != DataRowState.Deleted)
				{
					row6.PRIORITY = ((num == 0.0) ? 0.0 : (row6.ABSOLUTE_PRIORITY / num));
				}
			}
		}
		catch
		{
			_context.Error.AddGeneralErrorTag(1768322150u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "AnalysisProjects", PSErrorID.OptimizerCouldNotCalculatePrioritiesFromCustomFields);
			throw;
		}
	}

	private void AddProjectImpactValuesFromPublished(AnalysisDataSet ds, DriverPrioritizationDataSet dsDriverPrioritizations, ref bool projectImpactValuesChanged)
	{
		if (ds.Analysis[0].PRIORITIZATION_TYPE != 0)
		{
			return;
		}
		try
		{
			Guid[] array = new Guid[dsDriverPrioritizations.PrioritizationEntries.Count];
			Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
			Dictionary<Guid, bool> dictionary2 = new Dictionary<Guid, bool>();
			DriverPrioritizationDataSet driverPrioritizationDataSet = null;
			if (ds.Analysis[0].RowState == DataRowState.Modified)
			{
				Guid empty = Guid.Empty;
				if (ds.Analysis[0][ds.Analysis.PRIORITIZATION_UIDColumn, DataRowVersion.Original] != DBNull.Value)
				{
					empty = (Guid)ds.Analysis[0][ds.Analysis.PRIORITIZATION_UIDColumn, DataRowVersion.Original];
					if (ds.Analysis[0].PRIORITIZATION_UID != empty)
					{
						driverPrioritizationDataSet = _context.Dal.Operational.Driver.ReadPrioritizationSession(empty);
					}
				}
			}
			foreach (AnalysisDataSet.AnalysisProjectsRow row in ds.AnalysisProjects.Rows)
			{
				if (row.RowState != DataRowState.Deleted)
				{
					dictionary.Add(row.PROJ_UID, row.RowState == DataRowState.Added);
				}
			}
			Guid[] array2 = new Guid[dictionary.Count];
			dictionary.Keys.CopyTo(array2, 0);
			for (int i = 0; i < array.Length; i++)
			{
				ref Guid reference = ref array[i];
				reference = dsDriverPrioritizations.PrioritizationEntries[i].DRIVER_UID;
				bool value = false;
				if (driverPrioritizationDataSet != null)
				{
					DriverPrioritizationDataSet.PrioritizationEntriesRow prioritizationEntriesRow = driverPrioritizationDataSet.PrioritizationEntries.FindByPRIORITIZATION_UIDDRIVER_UID((Guid)ds.Analysis[0][ds.Analysis.PRIORITIZATION_UIDColumn, DataRowVersion.Original], dsDriverPrioritizations.PrioritizationEntries[i].DRIVER_UID);
					value = prioritizationEntriesRow == null;
				}
				dictionary2.Add(dsDriverPrioritizations.PrioritizationEntries[i].DRIVER_UID, value);
			}
			ProjectImpactDataSet projectImpactDataSet = _context.Dal.Operational.Project.ReadStrategicImpactValues(array2.ToSet(), array.ToSet());
			foreach (ProjectImpactDataSet.ProjectImpactValuesRow row2 in projectImpactDataSet.ProjectImpactValues.Rows)
			{
				if (dictionary[row2.PROJ_UID] || dictionary2[row2.DRIVER_UID])
				{
					AnalysisDataSet.AnalysisProjectImpactRow analysisProjectImpactRow = ds.AnalysisProjectImpact.FindByANALYSIS_UIDPROJ_UIDDRIVER_UID(ds.Analysis[0].ANALYSIS_UID, row2.PROJ_UID, row2.DRIVER_UID);
					if (analysisProjectImpactRow == null)
					{
						AnalysisDataSet.AnalysisProjectImpactRow analysisProjectImpactRow2 = ds.AnalysisProjectImpact.NewAnalysisProjectImpactRow();
						analysisProjectImpactRow2.ANALYSIS_UID = ds.Analysis[0].ANALYSIS_UID;
						analysisProjectImpactRow2.DRIVER_UID = row2.DRIVER_UID;
						analysisProjectImpactRow2.LT_STRUCT_UID = row2.LT_STRUCT_UID;
						analysisProjectImpactRow2.PROJ_UID = row2.PROJ_UID;
						ds.AnalysisProjectImpact.AddAnalysisProjectImpactRow(analysisProjectImpactRow2);
						projectImpactValuesChanged = true;
					}
				}
			}
		}
		catch
		{
			_context.Error.AddGeneralErrorTag(1768322151u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "AnalysisProjects", PSErrorID.OptimizerCannotCalculateProjectPriorities);
			throw;
		}
	}

	private void CalculateProjectPriorities(AnalysisDataSet ds)
	{
		if (ds.Analysis[0].PRIORITIZATION_TYPE == 0)
		{
			try
			{
				double weightsSum;
				List<double> list = CalculateOptimizedProjectPriorities(ds, out weightsSum);
				if (list != null)
				{
					AnalysisDataSet.AnalysisProjectsRow[] array = ds.AnalysisProjects.Select(string.Empty, "PROJ_UID") as AnalysisDataSet.AnalysisProjectsRow[];
					for (int i = 0; i < array.Length; i++)
					{
						array[i].PRIORITY = list[i];
						array[i].ABSOLUTE_PRIORITY = list[i] * weightsSum;
					}
				}
				return;
			}
			catch
			{
				_context.Error.AddGeneralErrorTag(942959157u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "AnalysisProjects", PSErrorID.OptimizerCannotCalculateProjectPriorities);
				throw;
			}
		}
		if (ds.Analysis[0].PRIORITIZATION_TYPE == 1)
		{
			CalculateAggregatedProjectPriorities(ds);
		}
	}

	private void HandleProjectListChanged(AnalysisDataSet ds)
	{
		try
		{
			if (ds.AnalysisProjects.GetChanges(DataRowState.Deleted) is AnalysisDataSet.AnalysisProjectsDataTable analysisProjectsDataTable)
			{
				string format = "ANALYSIS_UID = '{0}' AND PROJ_UID = '{1}'";
				foreach (AnalysisDataSet.AnalysisProjectsRow row in analysisProjectsDataTable.Rows)
				{
					AnalysisDataSet.AnalysisProjectImpactRow[] array = ds.AnalysisProjectImpact.Select(string.Format(CultureInfo.InvariantCulture, format, new object[2]
					{
						(Guid)row[ds.AnalysisProjects.ANALYSIS_UIDColumn.ColumnName, DataRowVersion.Original],
						(Guid)row[ds.AnalysisProjects.PROJ_UIDColumn.ColumnName, DataRowVersion.Original]
					})) as AnalysisDataSet.AnalysisProjectImpactRow[];
					AnalysisDataSet.AnalysisProjectImpactRow[] array2 = array;
					foreach (AnalysisDataSet.AnalysisProjectImpactRow analysisProjectImpactRow in array2)
					{
						if (analysisProjectImpactRow.RowState != DataRowState.Deleted)
						{
							analysisProjectImpactRow.Delete();
						}
					}
					AnalysisDataSet.AnalysisProjectRequirementsByRoleRow[] array3 = ds.AnalysisProjectRequirementsByRole.Select(string.Format(CultureInfo.InvariantCulture, format, new object[2]
					{
						(Guid)row[ds.AnalysisProjects.ANALYSIS_UIDColumn.ColumnName, DataRowVersion.Original],
						(Guid)row[ds.AnalysisProjects.PROJ_UIDColumn.ColumnName, DataRowVersion.Original]
					})) as AnalysisDataSet.AnalysisProjectRequirementsByRoleRow[];
					AnalysisDataSet.AnalysisProjectRequirementsByRoleRow[] array4 = array3;
					foreach (AnalysisDataSet.AnalysisProjectRequirementsByRoleRow analysisProjectRequirementsByRoleRow in array4)
					{
						if (analysisProjectRequirementsByRoleRow.RowState != DataRowState.Deleted)
						{
							analysisProjectRequirementsByRoleRow.Delete();
						}
					}
				}
			}
			AnalysisDataSet.AnalysisProjectsDataTable analysisProjectsDataTable2 = ds.AnalysisProjects.GetChanges(DataRowState.Added) as AnalysisDataSet.AnalysisProjectsDataTable;
		}
		catch
		{
			_context.Error.AddGeneralErrorTag(1768322152u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "AnalysisProjectImpact", PSErrorID.OptimizerCannotDeleteAnalysisProjectImpact);
			throw;
		}
	}

	private void AddResourceInformation(AnalysisDataSet ds)
	{
		Guid resId = _context.ResId;
		AnalysisDataSet.AnalysisRow analysisRow = ds.Analysis[0];
		if (analysisRow.RowState != DataRowState.Deleted && analysisRow.RowState != DataRowState.Unchanged)
		{
			if (analysisRow.RowState == DataRowState.Added)
			{
				Guid cREATED_BY_RES_UID = (analysisRow.LAST_UPDATED_BY_RES_UID = resId);
				analysisRow.CREATED_BY_RES_UID = cREATED_BY_RES_UID;
			}
			if (analysisRow.RowState == DataRowState.Modified)
			{
				analysisRow.LAST_UPDATED_BY_RES_UID = resId;
			}
		}
	}

	private void ValidateAnalysesForDelete(Guid[] analysesUIDs)
	{
		using AnalysisDataSet analysisDataSet = _context.Dal.Operational.Optimizer.ReadAnalysisAndSolutionList();
		foreach (Guid aNALYSIS_UID in analysesUIDs)
		{
			if (analysisDataSet.Analysis.FindByANALYSIS_UID(aNALYSIS_UID) == null)
			{
				_context.Error.AddGeneralErrorTag(1768322153u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "analysis", PSErrorID.GeneralItemDoesNotExist);
			}
		}
	}

	internal ReportingResourceCapacityPlanningDataSet GetOptimizerWork(Guid[] resUids, short timescale, DateTime startDate, DateTime endDate, bool includeProposedBookings)
	{
		ISet<Guid> resUids2 = new HashSet<Guid>(resUids);
		OptimizerDal optimizer = _context.Dal.Operational.Optimizer;
		int firstDayOfWeek = GetFirstDayOfWeek();
		if (RemoveGlobalConstraintsFromTempTablesDatabaseUpgrade.IsInstalled(_context.Dal))
		{
			return optimizer.GetOptimizerWorkWithUtil2(resUids2, timescale, startDate, endDate, includeProposedBookings, firstDayOfWeek);
		}
		return optimizer.GetOptimizerWorkWithUtil_Obsolete(resUids2, timescale, startDate, endDate, includeProposedBookings, firstDayOfWeek);
	}

	private int GetFirstDayOfWeek()
	{
		Admin admin = new Admin(_context);
		int firstDayOfWeek = admin.GetFirstDayOfWeek();
		if (firstDayOfWeek == 0)
		{
			return 7;
		}
		return firstDayOfWeek;
	}

	internal bool HandleDeleteOptimizerSolution(Guid solutionUID)
	{
		_context.Dal.BeginTransaction();
		try
		{
			_context.Dal.Operational.Optimizer.DeleteSolution(solutionUID);
			_context.Dal.CommitTransaction();
		}
		catch
		{
			_context.Dal.RollbackTransaction();
			_context.Error.AddGeneralErrorTag(1885954678u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solutions", PSErrorID.OptimizerCannotDeleteSolution, null);
			throw;
		}
		return true;
	}

	internal bool HandleCreateOptimizerSolution(Guid analysisUid, OptimizerSolutionDataSet solutionDS)
	{
		if (solutionDS == null)
		{
			_context.Error.AddGeneralErrorTag(1885954919u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solution", PSErrorID.GeneralParameterCannotBeNull);
			return false;
		}
		if (solutionDS.Solution == null || solutionDS.SolutionConstraintValues == null || solutionDS.SolutionProjects == null || solutionDS.SolutionConstraints == null || solutionDS.SolutionStrategicAlignment == null)
		{
			_context.Error.AddGeneralErrorTag(1885954925u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solution", PSErrorID.GeneralDataTableCannotBeNull);
			return false;
		}
		if (solutionDS.Solution.Rows.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(1885954926u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solution", PSErrorID.GeneralItemDoesNotExist);
			return false;
		}
		try
		{
			solutionDS.EnforceConstraints = true;
		}
		catch (ConstraintException ex)
		{
			_context.Error.AddGeneralErrorTag(1768322156u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "OptimizerSolutionDataSet", PSErrorID.GeneralDatasetConstraints);
			_context.Error.SendTraceTag(1664186928u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "HandleCreateOptimizerSolution: An unexpected error occurred: {0}", ex);
			return false;
		}
		AnalysisDataSet analysisDataSet = _context.Dal.Operational.Optimizer.ReadAnalysis(analysisUid);
		if (analysisDataSet.Analysis == null || analysisDataSet.Analysis.Rows.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(1885954927u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Analysis", PSErrorID.OptimizerInvalidAnalysisUid, null);
			return false;
		}
		ValidateSolutionDataSet(analysisUid, solutionDS, forAdd: true, analysisDataSet);
		if (_context.Error.HasErrors)
		{
			return false;
		}
		OptimizerSolutionDataSet optimizerSolutionDataSet = solutionDS.Copy() as OptimizerSolutionDataSet;
		try
		{
			OptimizerMain optimizerMain = new OptimizerMain(_context, analysisUid, analysisDataSet, optimizerSolutionDataSet);
			optimizerMain.CalculateSolution(out var SolutionStatus);
			switch (SolutionStatus)
			{
			case OptimizerWrapper.OptimizerSolutionStatus.solUnfeasible:
				_context.Error.AddGeneralErrorTag(1885954934u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Calculate Solution", PSErrorID.OptimizerEngineBinaryInfeasibleSolution);
				return false;
			case OptimizerWrapper.OptimizerSolutionStatus.solNumericalErr:
				_context.Error.AddGeneralErrorTag(1885954936u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Calculate Solution", PSErrorID.OptimizerEngineBinaryNumericalError);
				return false;
			case OptimizerWrapper.OptimizerSolutionStatus.solInternalErr:
				_context.Error.AddGeneralErrorTag(1885955181u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Calculate Solution", PSErrorID.OptimizerEngineBinaryInternalError);
				return false;
			case OptimizerWrapper.OptimizerSolutionStatus.solEngineLoadError:
				_context.Error.AddGeneralErrorTag(1885955189u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Calculate Solution", PSErrorID.OptimizerCannotLoadOptimizationEngine);
				return false;
			default:
				ValidateSolutionSelectedProjects(optimizerSolutionDataSet);
				if (_context.Error.HasErrors)
				{
					return false;
				}
				if (ValidateSolutionConstraintValuesForCalculateEfficientFrontier(analysisUid, optimizerSolutionDataSet, analysisDataSet))
				{
					try
					{
						if (!optimizerMain.CalculateEfficientFrontier())
						{
							_context.Error.AddGeneralErrorTag(1885955191u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Calculate Solution Efficient Frontier", PSErrorID.OptimizerCannotCalculateEfficientFrontier);
							return false;
						}
					}
					catch
					{
						_context.Error.AddGeneralErrorTag(1885955192u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Calculate Solution Efficient Frontier", PSErrorID.OptimizerCannotCalculateEfficientFrontier);
						throw;
					}
				}
				if (analysisDataSet.Analysis[0].PRIORITIZATION_TYPE == 0)
				{
					try
					{
						optimizerMain.CalculateSolutionStrategicAlignment();
					}
					catch
					{
						_context.Error.AddGeneralErrorTag(1885955442u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Calculate Solution Strategic Alignment", PSErrorID.OptimizerCannotCalculateSolutionStrategicAlignment);
						throw;
					}
				}
				SetupSolutionDataSet(optimizerSolutionDataSet);
				_context.Dal.Operational.Optimizer.UpdateOptimizerSolutionViaADONET(optimizerSolutionDataSet);
				break;
			}
		}
		catch
		{
			_context.Error.AddGeneralErrorTag(1885956207u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solution", PSErrorID.OptimizerCannotCreateSolution, null);
			throw;
		}
		return true;
	}

	internal bool HandleCreateTemporaryOptimizerSolution(Guid analysisUid, OptimizerSolutionDataSet solutionDS)
	{
		try
		{
			_context.Dal.BeginTransaction();
			if (!HandleCreateOptimizerSolution(analysisUid, solutionDS))
			{
				return false;
			}
			Guid temporaryOptimizerSolutionUid = _context.Dal.Operational.Optimizer.GetTemporaryOptimizerSolutionUid(analysisUid, _context.ResId);
			if (!temporaryOptimizerSolutionUid.Equals(Guid.Empty))
			{
				_context.Dal.Operational.Optimizer.DeleteSolution(temporaryOptimizerSolutionUid);
			}
			_context.Dal.Operational.Optimizer.UpdateOptimizerSolutionProperties(solutionDS.Solution[0].SOLUTION_UID, solutionDS.Solution[0].SOLUTION_NAME, isTemporary: true);
			_context.Dal.CommitTransaction();
		}
		catch
		{
			_context.Dal.RollbackTransaction();
			_context.Error.AddGeneralErrorTag(1885957740u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solution", PSErrorID.OptimizerCannotCreateSolution, null);
			throw;
		}
		return true;
	}

	private Microsoft.Office.Project.Server.Library.Optimizer.ForceStatus GetForcedStatus(Guid ltStructUid, LookupTableMultiLangDataSet ltDs, AnalysisDataSet.AnalysisRow analysisRow, out bool useLT)
	{
		useLT = false;
		if (ltStructUid == Microsoft.Office.Project.Server.Library.Optimizer.ForceInUid)
		{
			return Microsoft.Office.Project.Server.Library.Optimizer.ForceStatus.ForceIn;
		}
		if (ltStructUid == Microsoft.Office.Project.Server.Library.Optimizer.ForceOutUid)
		{
			return Microsoft.Office.Project.Server.Library.Optimizer.ForceStatus.ForceOut;
		}
		if (ltStructUid == Microsoft.Office.Project.Server.Library.Optimizer.AutoUid)
		{
			return Microsoft.Office.Project.Server.Library.Optimizer.ForceStatus.Auto;
		}
		LookupTableMultiLangDataSet.LookupTableValuesRow lookupTableValuesRow = (from row in ltDs.LookupTableValues.OfType<LookupTableMultiLangDataSet.LookupTableValuesRow>()
			where row.LT_STRUCT_UID == ltStructUid
			select row).FirstOrDefault();
		if (lookupTableValuesRow == null)
		{
			return Microsoft.Office.Project.Server.Library.Optimizer.ForceStatus.Auto;
		}
		useLT = true;
		Guid guid = (analysisRow.IsFORCE_IN_ALIAS_LT_UIDNull() ? Guid.Empty : analysisRow.FORCE_IN_ALIAS_LT_UID);
		Guid guid2 = (analysisRow.IsFORCE_OUT_ALIAS_LT_UIDNull() ? Guid.Empty : analysisRow.FORCE_OUT_ALIAS_LT_UID);
		if (lookupTableValuesRow.LT_UID == guid)
		{
			return Microsoft.Office.Project.Server.Library.Optimizer.ForceStatus.ForceIn;
		}
		if (lookupTableValuesRow.LT_UID == guid2)
		{
			return Microsoft.Office.Project.Server.Library.Optimizer.ForceStatus.ForceOut;
		}
		return Microsoft.Office.Project.Server.Library.Optimizer.ForceStatus.Auto;
	}

	private static Guid GetForcedLtStructUid(DataRow sr, LookupTableMultiLangDataSet ltDS, AnalysisDataSet.AnalysisRow arow, ITextConvCultureProvider context)
	{
		if (sr.IsNull("FORCE_ALIAS_LT_VALUE_FULL") || ltDS == null || !MatchForcedStatus((Guid)sr["FORCE_ALIAS_LT_STRUCT_UID"], (byte)sr["FORCE_STATUS"], ltDS, arow, context))
		{
			return (byte)sr["FORCE_STATUS"] switch
			{
				0 => Microsoft.Office.Project.Server.Library.Optimizer.ForceInUid, 
				1 => Microsoft.Office.Project.Server.Library.Optimizer.ForceOutUid, 
				_ => Microsoft.Office.Project.Server.Library.Optimizer.AutoUid, 
			};
		}
		return (Guid)sr["FORCE_ALIAS_LT_STRUCT_UID"];
	}

	private static bool MatchForcedStatus(Guid ltStructUid, byte fStatus, LookupTableMultiLangDataSet ltDS, AnalysisDataSet.AnalysisRow arow, ITextConvCultureProvider context)
	{
		LookupTableMultiLangDataSet.LookupTableValuesRow lookupTableValuesRow = ltDS.LookupTableValues.FindByLT_STRUCT_UIDLCID(ltStructUid, context.LanguageCulture.LCID);
		if (lookupTableValuesRow == null || (fStatus == 0 && arow.IsFORCE_IN_ALIAS_LT_UIDNull()) || (fStatus == 0 && !lookupTableValuesRow.LT_UID.Equals(arow.FORCE_IN_ALIAS_LT_UID)))
		{
			return false;
		}
		if (lookupTableValuesRow == null || (fStatus == 1 && arow.IsFORCE_OUT_ALIAS_LT_UIDNull()) || (fStatus == 1 && !lookupTableValuesRow.LT_UID.Equals(arow.FORCE_OUT_ALIAS_LT_UID)))
		{
			return false;
		}
		if (fStatus == 2)
		{
			return false;
		}
		return true;
	}

	private OptimizerSolutionDataSet BuildOptimizerSolutionDataSet(Guid analysisUid, Guid oldSolutionUid, Guid solutionUid, string solutionName, Guid[] constraintUids, string[] constraintLimits, OptimizerSolutionUpdate[] solutionUpdates, bool useDependencies, bool reloadConstraints, bool isTemporary, bool isBaseline)
	{
		if (!isBaseline && oldSolutionUid == Guid.Empty)
		{
			_context.Error.SendTraceTag(1664318050u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Medium, "Cannot create a new non-baseline optimizer solution because no old solution UID was specified.");
			_context.Error.AddGeneralErrorTag(1664318051u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "CannotCreateOptimizerSolutionWithoutOldSolutionUid", PSErrorID.OptimizerCannotCreateSolution);
		}
		if (_context.Error.HasErrors)
		{
			return null;
		}
		AnalysisDataSet analysisDataSet = _context.Dal.Operational.Optimizer.ReadAnalysis(analysisUid);
		if (analysisDataSet == null || analysisDataSet.Analysis.Count == 0)
		{
			return null;
		}
		LookupTableMultiLangDataSet forcedLookupTableDataset = GetForcedLookupTableDataset(analysisDataSet.Analysis[0]);
		OptimizerSolutionDataSet optimizerSolutionDataSet = new OptimizerSolutionDataSet();
		try
		{
			OptimizerSolutionDataSet.SolutionRow solutionRow = optimizerSolutionDataSet.Solution.NewSolutionRow();
			solutionRow.ANALYSIS_UID = analysisUid;
			solutionRow.SOLUTION_UID = solutionUid;
			solutionRow.SOLUTION_NAME = solutionName;
			solutionRow.OPT_USE_DEPENDENCIES = useDependencies;
			optimizerSolutionDataSet.Solution.AddSolutionRow(solutionRow);
			if (isBaseline)
			{
				foreach (AnalysisDataSet.AnalysisProjectsRow analysisProject in analysisDataSet.AnalysisProjects)
				{
					OptimizerSolutionDataSet.SolutionProjectsRow solutionProjectsRow = optimizerSolutionDataSet.SolutionProjects.NewSolutionProjectsRow();
					solutionProjectsRow.SOLUTION_UID = solutionUid;
					solutionProjectsRow.PROJ_UID = analysisProject.PROJ_UID;
					solutionProjectsRow.FORCE_STATUS = 2;
					optimizerSolutionDataSet.SolutionProjects.AddSolutionProjectsRow(solutionProjectsRow);
				}
				OptimizerSolutionDataSet.SolutionConstraintsRow solutionConstraintsRow = optimizerSolutionDataSet.SolutionConstraints.NewSolutionConstraintsRow();
				solutionConstraintsRow.SOLUTION_UID = solutionUid;
				solutionConstraintsRow.MD_PROP_UID = constraintUids[0];
				solutionConstraintsRow.MD_PROP_POS = 0;
				solutionConstraintsRow.MAX_VALUE = 0m;
				optimizerSolutionDataSet.SolutionConstraints.AddSolutionConstraintsRow(solutionConstraintsRow);
				Guid[] constraintUids2 = new Guid[1] { constraintUids[0] };
				CustomFieldDataSet.CustomFieldsDataTable customFields = _context.Dal.Operational.CustomField.ReadCustomFields(constraintUids).CustomFields;
				IDictionary<Guid, decimal> dictionary = LoadConstraintValues(optimizerSolutionDataSet, analysisUid, solutionUid, constraintUids2, customFields);
				optimizerSolutionDataSet.SolutionConstraints[0].MAX_VALUE = dictionary[constraintUids[0]];
				if (optimizerSolutionDataSet.SolutionConstraints[0].MAX_VALUE > ValidationConst.MaxProjectCost)
				{
					_context.Error.AddGeneralErrorTag(858811237u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solution", PSErrorID.OptimizerInvalidConstraintLimit, null);
					_context.Error.AddGeneralErrorTag(858811247u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solution", PSErrorID.OptimizerCannotCreateSolution, null);
					return optimizerSolutionDataSet;
				}
			}
			else
			{
				CustomFieldDataSet customFieldDataSet = _context.Dal.Operational.CustomField.ReadCustomFields(constraintUids);
				if (customFieldDataSet == null || customFieldDataSet.CustomFields.Count != constraintUids.Length)
				{
					_context.Error.SendTraceTag(1664318052u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Medium, "Cannot create a new non-baseline optimizer solution because at least one of the specified constraint custom fields could not be found.");
					_context.Error.AddGeneralErrorTag(1664318053u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "CustomFieldNotFoundForConstraint", PSErrorID.OptimizerInvalidCustomFieldUid);
					return null;
				}
				CustomFieldDataSet.CustomFieldsDataTable customFields2 = customFieldDataSet.CustomFields;
				OptimizerSolutionDataSet optimizerSolutionDataSet2 = _context.Dal.Operational.Optimizer.ReadSolutions(analysisUid, oldSolutionUid.ToString(string.Empty, CultureInfo.InvariantCulture), withTemp: true, _context.LCID);
				if (optimizerSolutionDataSet2 == null || optimizerSolutionDataSet2.Solution.Count == 0)
				{
					_context.Error.SendTraceTag(1664318054u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Medium, "Cannot create a new non-baseline optimizer solution because the old solution (Uid = {0}) could not be found.", oldSolutionUid);
					_context.Error.AddGeneralErrorTag(1664318055u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "OldSolutionUidNotFound", PSErrorID.GeneralItemDoesNotExist);
					return null;
				}
				foreach (OptimizerSolutionDataSet.SolutionProjectsRow solutionProject in optimizerSolutionDataSet2.SolutionProjects)
				{
					OptimizerSolutionDataSet.SolutionProjectsRow solutionProjectsRow3 = optimizerSolutionDataSet.SolutionProjects.NewSolutionProjectsRow();
					solutionProjectsRow3.SOLUTION_UID = solutionUid;
					solutionProjectsRow3.PROJ_UID = solutionProject.PROJ_UID;
					solutionProjectsRow3.FORCE_STATUS = solutionProject.FORCE_STATUS;
					if (!solutionProject.IsFORCE_ALIAS_LT_STRUCT_UIDNull())
					{
						solutionProjectsRow3.FORCE_ALIAS_LT_STRUCT_UID = GetForcedLtStructUid(solutionProject, forcedLookupTableDataset, analysisDataSet.Analysis[0], _context);
					}
					optimizerSolutionDataSet.SolutionProjects.AddSolutionProjectsRow(solutionProjectsRow3);
				}
				IList<Guid> list = new List<Guid>();
				for (int i = 0; i < constraintUids.Length; i++)
				{
					OptimizerSolutionDataSet.SolutionConstraintsRow solutionConstraintsRow2 = optimizerSolutionDataSet.SolutionConstraints.NewSolutionConstraintsRow();
					solutionConstraintsRow2.SOLUTION_UID = solutionUid;
					solutionConstraintsRow2.MD_PROP_UID = constraintUids[i];
					solutionConstraintsRow2.MD_PROP_POS = i;
					try
					{
						TextConverter textConverter = new TextConverter(_context);
						textConverter.SetCurrency(new Admin(_context).GetServerCurrency());
						textConverter.Cost.MultiplierEnabled = false;
						CustomFieldDataSet.CustomFieldsRow customFieldsRow = customFields2.FindByMD_PROP_UID(constraintUids[i]);
						solutionConstraintsRow2.MAX_VALUE = (decimal)((customFieldsRow != null && customFieldsRow.MD_PROP_TYPE_ENUM.Equals(9)) ? textConverter.Cost.Parse(constraintLimits[i]) : textConverter.Number.Parse(constraintLimits[i]));
						if (solutionConstraintsRow2.MAX_VALUE > ValidationConst.MaxProjectCost)
						{
							throw new OverflowException();
						}
					}
					catch (FormatException ex)
					{
						_context.Error.AddGeneralErrorTag(1633957226u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "CreatePlannerSolutionDataSet", PSErrorID.OptimizerInvalidInputData, null);
						_context.Error.SendTraceTag(1664186931u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "BuildOptimizerSolutionDataSet: An unexpected error occurred: {0}", ex);
						return null;
					}
					catch (OverflowException ex2)
					{
						_context.Error.AddGeneralErrorTag(858811236u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solution", PSErrorID.OptimizerInvalidConstraintLimit, null);
						_context.Error.SendTraceTag(1664186932u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "BuildOptimizerSolutionDataSet: An unexpected error occurred: {0}", ex2);
						return null;
					}
					optimizerSolutionDataSet.SolutionConstraints.AddSolutionConstraintsRow(solutionConstraintsRow2);
					if (!reloadConstraints && optimizerSolutionDataSet2.SolutionConstraints.FindBySOLUTION_UIDMD_PROP_UID(oldSolutionUid, constraintUids[i]) != null)
					{
						foreach (OptimizerSolutionDataSet.SolutionProjectsRow solutionProject2 in optimizerSolutionDataSet.SolutionProjects)
						{
							OptimizerSolutionDataSet.SolutionConstraintValuesRow solutionConstraintValuesRow = optimizerSolutionDataSet.SolutionConstraintValues.NewSolutionConstraintValuesRow();
							solutionConstraintValuesRow.SOLUTION_UID = solutionUid;
							solutionConstraintValuesRow.MD_PROP_UID = constraintUids[i];
							solutionConstraintValuesRow.PROJ_UID = solutionProject2.PROJ_UID;
							OptimizerSolutionDataSet.SolutionConstraintValuesRow solutionConstraintValuesRow2 = optimizerSolutionDataSet2.SolutionConstraintValues.FindBySOLUTION_UIDMD_PROP_UIDPROJ_UID(oldSolutionUid, constraintUids[i], solutionProject2.PROJ_UID);
							solutionConstraintValuesRow.NUM_VALUE = solutionConstraintValuesRow2.NUM_VALUE;
							optimizerSolutionDataSet.SolutionConstraintValues.AddSolutionConstraintValuesRow(solutionConstraintValuesRow);
						}
					}
					else
					{
						list.Add(constraintUids[i]);
					}
				}
				if (list.Count != 0)
				{
					LoadConstraintValues(optimizerSolutionDataSet, analysisUid, solutionUid, list.ToArray(), customFields2);
				}
				foreach (OptimizerSolutionUpdate optimizerSolutionUpdate in solutionUpdates)
				{
					if (optimizerSolutionUpdate.FieldKey.StartsWith(Microsoft.Office.Project.Server.Library.Optimizer.ConstraintPrefix))
					{
						Guid guid = new Guid(optimizerSolutionUpdate.FieldKey.Substring(Microsoft.Office.Project.Server.Library.Optimizer.ConstraintPrefix.Length));
						OptimizerSolutionDataSet.SolutionConstraintValuesRow solutionConstraintValuesRow3 = optimizerSolutionDataSet.SolutionConstraintValues.FindBySOLUTION_UIDMD_PROP_UIDPROJ_UID(solutionUid, guid, optimizerSolutionUpdate.ProjectUid);
						if (solutionConstraintValuesRow3 == null)
						{
							_context.Error.SendTraceTag(1664318056u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Medium, "Cannot create a new non-baseline optimizer solution because one of the updated rows (constraint={0} project={1}) could not be found.", guid, optimizerSolutionUpdate.ProjectUid);
							_context.Error.AddGeneralErrorTag(1664318057u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "UpdatedRowInSolutionNotFound", PSErrorID.GeneralItemDoesNotExist);
							return null;
						}
						try
						{
							decimal d = System.Convert.ToDecimal(optimizerSolutionUpdate.UpdatedValue, CultureInfo.InvariantCulture);
							solutionConstraintValuesRow3.NUM_VALUE = Math.Round(d, 2);
							if (solutionConstraintValuesRow3.NUM_VALUE > ValidationConst.MaxProjectCost)
							{
								throw new OverflowException();
							}
						}
						catch (OverflowException ex3)
						{
							_context.Error.AddGeneralErrorTag(2036820076u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solution", PSErrorID.OptimizerInvalidConstraintValue, null);
							_context.Error.SendTraceTag(1664186933u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "BuildOptimizerSolutionDataSet: An unexpected error occurred: {0}", ex3);
							return null;
						}
					}
					else if (optimizerSolutionUpdate.FieldKey == Microsoft.Office.Project.Server.Library.Optimizer.ForcedStatusColumnName)
					{
						OptimizerSolutionDataSet.SolutionProjectsRow solutionProjectsRow5 = optimizerSolutionDataSet.SolutionProjects.FindBySOLUTION_UIDPROJ_UID(solutionUid, optimizerSolutionUpdate.ProjectUid);
						if (solutionProjectsRow5 == null)
						{
							_context.Error.SendTraceTag(1664318058u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Medium, "Cannot create a new non-baseline optimizer solution because one of the updated force-status rows (project={0}) could not be found.", optimizerSolutionUpdate.ProjectUid);
							_context.Error.AddGeneralErrorTag(1664318059u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "UpdatedRowInSolutionNotFound", PSErrorID.GeneralItemDoesNotExist);
							return null;
						}
						bool useLT = false;
						if (Guid.TryParse(optimizerSolutionUpdate.UpdatedValue, out var result))
						{
							solutionProjectsRow5.FORCE_STATUS = (byte)GetForcedStatus(result, forcedLookupTableDataset, analysisDataSet.Analysis[0], out useLT);
						}
						if (useLT)
						{
							solutionProjectsRow5.FORCE_ALIAS_LT_STRUCT_UID = result;
						}
						else
						{
							solutionProjectsRow5.SetFORCE_ALIAS_LT_STRUCT_UIDNull();
						}
					}
				}
			}
		}
		catch (Exception ex4)
		{
			_context.Error.AddGeneralErrorTag(1987733111u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solution", PSErrorID.OptimizerCannotCreateSolution, null);
			_context.Error.SendTraceTag(1664186934u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "BuildOptimizerSolutionDataSet: An unexpected error ocurred: {0}", ex4);
			return null;
		}
		return optimizerSolutionDataSet;
	}

	private IDictionary<Guid, decimal> LoadConstraintValues(OptimizerSolutionDataSet dsSolution, Guid analysisUid, Guid solutionUid, Guid[] constraintUids, CustomFieldDataSet.CustomFieldsDataTable dtCustomFields)
	{
		IDictionary<Guid, IDictionary<Guid, decimal>> customFieldValuesForAnalysisProjects = GetCustomFieldValuesForAnalysisProjects(_context, analysisUid, constraintUids, dtCustomFields);
		IDictionary<Guid, decimal> dictionary = new Dictionary<Guid, decimal>();
		foreach (Guid guid in constraintUids)
		{
			dictionary[guid] = 0m;
			foreach (OptimizerSolutionDataSet.SolutionProjectsRow solutionProject in dsSolution.SolutionProjects)
			{
				OptimizerSolutionDataSet.SolutionConstraintValuesRow solutionConstraintValuesRow = dsSolution.SolutionConstraintValues.NewSolutionConstraintValuesRow();
				solutionConstraintValuesRow.SOLUTION_UID = solutionUid;
				solutionConstraintValuesRow.PROJ_UID = solutionProject.PROJ_UID;
				solutionConstraintValuesRow.MD_PROP_UID = guid;
				if (customFieldValuesForAnalysisProjects.TryGetValue(solutionProject.PROJ_UID, out var value) && value.TryGetValue(guid, out var value2))
				{
					solutionConstraintValuesRow.NUM_VALUE = Math.Round(value2, 2);
				}
				else
				{
					solutionConstraintValuesRow.NUM_VALUE = 0m;
				}
				dsSolution.SolutionConstraintValues.AddSolutionConstraintValuesRow(solutionConstraintValuesRow);
				dictionary[guid] += solutionConstraintValuesRow.NUM_VALUE;
			}
		}
		return dictionary;
	}

	internal static IDictionary<Guid, IDictionary<Guid, decimal>> GetCustomFieldValuesForAnalysisProjects(IPlatformContext context, Guid analysisUid, Guid[] cfUids, CustomFieldDataSet.CustomFieldsDataTable dtCustomFields)
	{
		IDictionary<Guid, IDictionary<Guid, decimal>> dictionary = new Dictionary<Guid, IDictionary<Guid, decimal>>();
		DataSet dataSet = context.Dal.Operational.Optimizer.ReadCustomFieldValuesForAnalysisProjects(analysisUid, PSDBUtility.GuidArrayToCommaDelimitedString(cfUids), context.LCID);
		if (dataSet == null || dataSet.Tables[0] == null)
		{
			context.Error.AddGeneralErrorTag(1768321133u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Analysis", PSErrorID.OptimizerInvalidAnalysisUid);
		}
		else
		{
			for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
			{
				DataRow dataRow = dataSet.Tables[0].Rows[i];
				Guid key = new Guid(dataRow["PROJ_UID"].ToString());
				if (!dictionary.TryGetValue(key, out var value))
				{
					value = new Dictionary<Guid, decimal>();
					dictionary.Add(key, value);
				}
				Guid guid = new Guid(dataRow["MD_PROP_UID"].ToString());
				if (dataRow["NUM_VALUE"] == DBNull.Value)
				{
					value.Add(guid, 0m);
					continue;
				}
				CustomFieldDataSet.CustomFieldsRow customFieldsRow = dtCustomFields.FindByMD_PROP_UID(guid);
				if (customFieldsRow != null && customFieldsRow.MD_ENT_TYPE_UID == new Guid(EntityCollection.Entities.ProjectEntity.UniqueId))
				{
					switch (customFieldsRow.MD_PROP_TYPE_ENUM)
					{
					case 15:
						value.Add(guid, System.Convert.ToDecimal(dataRow["NUM_VALUE"], CultureInfo.InvariantCulture));
						break;
					case 9:
						value.Add(guid, System.Convert.ToDecimal(dataRow["NUM_VALUE"], CultureInfo.InvariantCulture) / 100m);
						break;
					default:
						context.Error.AddGeneralErrorTag(1768321134u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "MD_PROP_UID", PSErrorID.OptimizerInvalidCustomFieldUid, null);
						break;
					}
				}
				else
				{
					context.Error.AddGeneralErrorTag(1768321135u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "MD_PROP_UID", PSErrorID.OptimizerInvalidCustomFieldUid, null);
				}
			}
		}
		return dictionary;
	}

	private void ValidateSolutionDataSet(Guid analysisUid, OptimizerSolutionDataSet ds, bool forAdd, AnalysisDataSet analysisDS)
	{
		ValidateSolution(analysisUid, ds, forAdd);
		ValidateSolutionProjects(analysisUid, ds, forAdd, analysisDS);
		ValidateSolutionConstraints(analysisUid, ds, forAdd, analysisDS);
		ValidateSolutionConstraintValues(analysisUid, ds, forAdd);
		ValidateSolutionEfficientFrontier(analysisUid, ds, forAdd);
		ValidateSolutionStrategicAlignment(analysisUid, ds, forAdd);
	}

	private void ValidateSolution(Guid analysisUid, OptimizerSolutionDataSet ds, bool forAdd)
	{
		if (ds.Solution.GetChanges() == null)
		{
			return;
		}
		if (ds.Solution.Rows.Count > 1)
		{
			_context.Error.AddGeneralErrorTag(1768322157u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solution", forAdd ? PSErrorID.OptimizerCannotCreateMultipleSolutions : PSErrorID.OptimizerCannotUpdateMultipleSolutions, null);
			return;
		}
		foreach (OptimizerSolutionDataSet.SolutionRow row in ds.Solution.Rows)
		{
			if (row.RowState == DataRowState.Unchanged)
			{
				continue;
			}
			if (row.RowState == DataRowState.Deleted)
			{
				if (forAdd)
				{
					_context.Error.AddGeneralErrorTag(1885957742u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solution", PSErrorID.GeneralOnlyInsertsAllowed, null);
				}
				else
				{
					_context.Error.AddGeneralErrorTag(1885957743u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solution", PSErrorID.GeneralOnlyUpdatesAllowed, null);
				}
				continue;
			}
			if (forAdd && row.RowState == DataRowState.Modified)
			{
				_context.Error.AddGeneralErrorTag(1768322159u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solution", PSErrorID.GeneralOnlyInsertsAllowed, null);
				continue;
			}
			if (!row.ANALYSIS_UID.Equals(analysisUid))
			{
				_context.Error.AddRowErrorTag(1768322160u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "ANALYSIS_UID", PSErrorID.OptimizerInvalidAnalysisUid, null);
			}
			row.SOLUTION_NAME = row.SOLUTION_NAME.Trim();
			if (!_context.Dal.Operational.Optimizer.CheckDuplicateOptimizerSolutionName(row.SOLUTION_NAME, (row.RowState == DataRowState.Added) ? Guid.Empty : row.SOLUTION_UID, row.ANALYSIS_UID))
			{
				_context.Error.AddRowErrorTag(1768322161u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "SOLUTION_NAME", PSErrorID.GeneralDuplicatedNames, row.SOLUTION_NAME);
			}
			if (row.SOLUTION_NAME.Length == 0)
			{
				_context.Error.AddRowErrorTag(1768322162u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "SOLUTION_NAME", PSErrorID.GeneralNameCannotBeBlank);
			}
			if (row.SOLUTION_NAME.Length > 255)
			{
				_context.Error.AddRowErrorTag(1768322163u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "SOLUTION_NAME", PSErrorID.GeneralNameTooLong);
			}
			if (!row.IsSOLUTION_DESCRIPTIONNull() && row.SOLUTION_DESCRIPTION.Length > 1000)
			{
				_context.Error.AddRowErrorTag(1885957744u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "SOLUTION_DESCRIPTION", PSErrorID.GeneralInvalidValue);
			}
			if ((row.RowState == DataRowState.Added && !row.IsFRONTIER_UIDNull()) || (row.RowState == DataRowState.Modified && !row.IsFRONTIER_UIDNull() && !row.FRONTIER_UID.Equals((Guid)row[ds.Solution.FRONTIER_UIDColumn.ColumnName, DataRowVersion.Original])))
			{
				_context.Error.AddRowErrorTag(1885959014u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "FRONTIER_UID", PSErrorID.GeneralReadOnlyColumn);
			}
		}
	}

	private void ValidateSolutionConstraints(Guid analysisUid, OptimizerSolutionDataSet ds, bool forAdd, AnalysisDataSet analysisDS)
	{
		if (ds.SolutionConstraints.Rows.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(1885959015u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "SolutionConstraints", PSErrorID.OptimizerInvalidConstraintSet);
		}
		else
		{
			if (ds.SolutionConstraints.GetChanges() == null)
			{
				return;
			}
			CustomFieldDataSet.CustomFieldsDataTable customFields = _context.Dal.CustomField.ReadCustomFieldsByEntityUid(new Guid(EntityCollection.Entities.ProjectEntity.UniqueId)).CustomFields;
			DataView defaultView = ds.SolutionConstraints.DefaultView;
			defaultView.Sort = ds.SolutionConstraints.MD_PROP_POSColumn.ColumnName;
			for (int i = 0; i < defaultView.Count; i++)
			{
				OptimizerSolutionDataSet.SolutionConstraintsRow solutionConstraintsRow = defaultView[i].Row as OptimizerSolutionDataSet.SolutionConstraintsRow;
				if (solutionConstraintsRow.RowState == DataRowState.Unchanged)
				{
					continue;
				}
				if (solutionConstraintsRow.RowState == DataRowState.Deleted)
				{
					if (forAdd)
					{
						_context.Error.AddGeneralErrorTag(1885959017u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "SolutionConstraints", PSErrorID.GeneralOnlyInsertsAllowed, null);
					}
					continue;
				}
				if (forAdd && solutionConstraintsRow.RowState == DataRowState.Modified)
				{
					_context.Error.AddGeneralErrorTag(1885959018u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "SolutionConstraints", PSErrorID.GeneralOnlyInsertsAllowed, null);
					continue;
				}
				CustomFieldDataSet.CustomFieldsRow customFieldsRow = customFields.FindByMD_PROP_UID(solutionConstraintsRow.MD_PROP_UID);
				if (customFieldsRow == null || (customFieldsRow.MD_PROP_TYPE_ENUM != 15 && customFieldsRow.MD_PROP_TYPE_ENUM != 9) || !customFieldsRow.IsMD_LOOKUP_TABLE_UIDNull())
				{
					_context.Error.AddRowErrorTag(1885959034u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, solutionConstraintsRow, "MD_PROP_UID", PSErrorID.OptimizerInvalidCustomFieldUid, null);
				}
				if (solutionConstraintsRow.MD_PROP_POS != i)
				{
					_context.Error.AddRowErrorTag(1885959266u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, solutionConstraintsRow, "MD_PROP_POS", PSErrorID.OptimizerInvalidConstraintPosition, null);
				}
				if (solutionConstraintsRow.MD_PROP_POS == 0 && !solutionConstraintsRow.MD_PROP_UID.Equals(analysisDS.Analysis[0].HARD_CONSTRAINT_CF_UID))
				{
					_context.Error.AddRowErrorTag(1885959281u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, solutionConstraintsRow, "MD_PROP_UID", PSErrorID.OptimizerInvalidHardConstraintPosition, null);
				}
				if (solutionConstraintsRow.MAX_VALUE < 0m || solutionConstraintsRow.MAX_VALUE > ValidationConst.MaxProjectCost)
				{
					_context.Error.AddRowErrorTag(1886020451u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, solutionConstraintsRow, "MD_PROP_UID", PSErrorID.OptimizerInvalidConstraintLimit, null);
				}
			}
		}
	}

	private void ValidateSolutionConstraintValues(Guid analysisUid, OptimizerSolutionDataSet ds, bool forAdd)
	{
		if (ds.SolutionConstraintValues.GetChanges() == null)
		{
			return;
		}
		foreach (OptimizerSolutionDataSet.SolutionConstraintValuesRow row in ds.SolutionConstraintValues.Rows)
		{
			if (row.RowState == DataRowState.Unchanged)
			{
				continue;
			}
			if (row.RowState == DataRowState.Deleted)
			{
				if (forAdd)
				{
					_context.Error.AddGeneralErrorTag(1886020469u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "SolutionConstraintValues", PSErrorID.GeneralOnlyInsertsAllowed, null);
				}
			}
			else if (forAdd && row.RowState == DataRowState.Modified)
			{
				_context.Error.AddGeneralErrorTag(1886020471u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "SolutionConstraintValues", PSErrorID.GeneralOnlyInsertsAllowed, null);
			}
			else if (row.NUM_VALUE < 0m || row.NUM_VALUE > ValidationConst.MaxProjectCost)
			{
				_context.Error.AddRowErrorTag(1886021741u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "NUM_VALUE", PSErrorID.OptimizerInvalidConstraintValue, null);
			}
		}
	}

	private void ValidateSolutionProjects(Guid analysisUid, OptimizerSolutionDataSet ds, bool forAdd, AnalysisDataSet analysisDS)
	{
		if (ds.SolutionProjects.GetChanges() == null)
		{
			return;
		}
		if (ds.SolutionProjects.Rows.Count != analysisDS.AnalysisProjects.Rows.Count)
		{
			_context.Error.AddGeneralErrorTag(1987733112u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "SolutionProjects", PSErrorID.OptimizerInvalidSolutionProjectsSet, null);
			return;
		}
		LookupTableMultiLangDataSet forcedLookupTableDataset = GetForcedLookupTableDataset(analysisDS.Analysis.FindByANALYSIS_UID(analysisUid));
		foreach (OptimizerSolutionDataSet.SolutionProjectsRow row in ds.SolutionProjects.Rows)
		{
			if (row.RowState == DataRowState.Unchanged)
			{
				continue;
			}
			if (row.RowState == DataRowState.Deleted)
			{
				if (forAdd)
				{
					_context.Error.AddGeneralErrorTag(1886021744u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "SolutionProjects", PSErrorID.GeneralOnlyInsertsAllowed, null);
				}
				continue;
			}
			if (forAdd && row.RowState == DataRowState.Modified)
			{
				_context.Error.AddGeneralErrorTag(1886021745u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "SolutionProjects", PSErrorID.GeneralOnlyInsertsAllowed, null);
				continue;
			}
			if (analysisDS.AnalysisProjects.FindByANALYSIS_UIDPROJ_UID(analysisUid, row.PROJ_UID) == null)
			{
				_context.Error.AddRowErrorTag(1886021746u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "PROJ_UID", PSErrorID.OptimizerInvalidProjectUid, null);
			}
			if (!Enum.IsDefined(typeof(Microsoft.Office.Project.Server.Library.Optimizer.ForceStatus), (int)row.FORCE_STATUS))
			{
				_context.Error.AddRowErrorTag(1886021752u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "FORCE_STATUS", PSErrorID.OptimizerInvalidForcedStatus, null);
			}
			if ((row.RowState == DataRowState.Added && !row.IsSTATUSNull()) || (row.RowState == DataRowState.Modified && !row.IsSTATUSNull() && row.STATUS != (short)row[ds.SolutionProjects.STATUSColumn.ColumnName, DataRowVersion.Original]))
			{
				_context.Error.AddRowErrorTag(1987733113u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "STATUS", PSErrorID.GeneralReadOnlyColumn);
			}
			if (!row.IsFORCE_ALIAS_LT_STRUCT_UIDNull() && !ValidateForceStatusLtValues(row.FORCE_ALIAS_LT_STRUCT_UID, (Microsoft.Office.Project.Server.Library.Optimizer.ForceStatus)row.FORCE_STATUS, analysisDS.Analysis.FindByANALYSIS_UID(analysisUid), forcedLookupTableDataset))
			{
				_context.Error.AddRowErrorTag(1633957227u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "FORCE_ALIAS_LT_STRUCT_UID", PSErrorID.OptimizerInvalidForceLookupTableValue);
			}
		}
	}

	private void ValidateSolutionEfficientFrontier(Guid analysisUid, OptimizerSolutionDataSet ds, bool forAdd)
	{
		if (ds.SolutionEfficientFrontier.GetChanges() != null)
		{
			_context.Error.AddGeneralErrorTag(1886022007u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "SolutionEfficientFrontier", PSErrorID.OptimizerTableIsReadOnly, null);
		}
	}

	private void ValidateSolutionStrategicAlignment(Guid analysisUid, OptimizerSolutionDataSet ds, bool forAdd)
	{
		if (ds.SolutionStrategicAlignment.GetChanges() != null)
		{
			_context.Error.AddGeneralErrorTag(1886022008u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "SolutionStrategicAlignment", PSErrorID.OptimizerTableIsReadOnly, null);
		}
	}

	private Guid[] ValidateSolutionsForDelete(Guid[] solutionUIDs)
	{
		Guid[] array = new Guid[solutionUIDs.Length];
		using AnalysisDataSet analysisDataSet = _context.Dal.Operational.Optimizer.ReadAnalysisAndSolutionList();
		for (int i = 0; i < solutionUIDs.Length; i++)
		{
			Guid sOLUTION_UID = solutionUIDs[i];
			AnalysisDataSet.AnalysisOptimizerSolutionsRow analysisOptimizerSolutionsRow = analysisDataSet.AnalysisOptimizerSolutions.FindBySOLUTION_UID(sOLUTION_UID);
			if (analysisOptimizerSolutionsRow == null)
			{
				_context.Error.AddGeneralErrorTag(1886022009u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solution", PSErrorID.GeneralItemDoesNotExist);
				continue;
			}
			ref Guid reference = ref array[i];
			reference = analysisOptimizerSolutionsRow.ANALYSIS_UID;
		}
		return array;
	}

	private bool ValidateSolutionConstraintValuesForCalculateEfficientFrontier(Guid analysisUid, OptimizerSolutionDataSet solutionDS, AnalysisDataSet analysisDS)
	{
		Guid sOLUTION_UID = solutionDS.Solution[0].SOLUTION_UID;
		Guid hARD_CONSTRAINT_CF_UID = analysisDS.Analysis[0].HARD_CONSTRAINT_CF_UID;
		OptimizerSolutionDataSet optimizerSolutionDataSet = _context.Dal.Operational.Optimizer.ReadSolutions(analysisUid, string.Empty, withTemp: true, _context.LCID);
		List<Guid> list = new List<Guid>(optimizerSolutionDataSet.Solution.Count);
		List<Guid> list2 = new List<Guid>(optimizerSolutionDataSet.Solution.Count);
		foreach (OptimizerSolutionDataSet.SolutionProjectsRow row in solutionDS.SolutionProjects.Rows)
		{
			Guid pROJ_UID = row.PROJ_UID;
			OptimizerSolutionDataSet.SolutionConstraintValuesRow solutionConstraintValuesRow = solutionDS.SolutionConstraintValues.FindBySOLUTION_UIDMD_PROP_UIDPROJ_UID(sOLUTION_UID, hARD_CONSTRAINT_CF_UID, pROJ_UID);
			if (list.Count == 0)
			{
				DataView defaultView = optimizerSolutionDataSet.SolutionConstraintValues.DefaultView;
				DataRowView[] array;
				if (solutionConstraintValuesRow != null && (double)solutionConstraintValuesRow.NUM_VALUE != 0.0)
				{
					object[] key = new object[3]
					{
						hARD_CONSTRAINT_CF_UID,
						pROJ_UID,
						(double)solutionConstraintValuesRow.NUM_VALUE
					};
					defaultView.Sort = "MD_PROP_UID, PROJ_UID, NUM_VALUE";
					array = defaultView.FindRows(key);
					List<Guid> list3 = new List<Guid>(array.Length);
					for (int i = 0; i < array.Length; i++)
					{
						OptimizerSolutionDataSet.SolutionConstraintValuesRow solutionConstraintValuesRow2 = array[i].Row as OptimizerSolutionDataSet.SolutionConstraintValuesRow;
						if (!list2.Contains(solutionConstraintValuesRow2.SOLUTION_UID))
						{
							OptimizerSolutionDataSet.SolutionRow solutionRow = optimizerSolutionDataSet.Solution.FindBySOLUTION_UID(solutionConstraintValuesRow2.SOLUTION_UID);
							if (!list3.Contains(solutionRow.FRONTIER_UID))
							{
								list.Add(solutionConstraintValuesRow2.SOLUTION_UID);
								list3.Add(solutionRow.FRONTIER_UID);
							}
						}
					}
					if (list.Count == 0)
					{
						break;
					}
					continue;
				}
				object[] key2 = new object[2] { hARD_CONSTRAINT_CF_UID, pROJ_UID };
				defaultView.Sort = "MD_PROP_UID, PROJ_UID";
				array = defaultView.FindRows(key2);
				List<Guid> list4 = new List<Guid>(array.Length);
				for (int j = 0; j < array.Length; j++)
				{
					OptimizerSolutionDataSet.SolutionConstraintValuesRow solutionConstraintValuesRow3 = array[j].Row as OptimizerSolutionDataSet.SolutionConstraintValuesRow;
					if ((double)solutionConstraintValuesRow3.NUM_VALUE == 0.0)
					{
						OptimizerSolutionDataSet.SolutionRow solutionRow2 = optimizerSolutionDataSet.Solution.FindBySOLUTION_UID(solutionConstraintValuesRow3.SOLUTION_UID);
						if (!list4.Contains(solutionRow2.FRONTIER_UID))
						{
							list.Add(solutionConstraintValuesRow3.SOLUTION_UID);
							list4.Add(solutionRow2.FRONTIER_UID);
						}
					}
					else
					{
						list2.Add(solutionConstraintValuesRow3.SOLUTION_UID);
					}
				}
				continue;
			}
			for (int num = list.Count - 1; num >= 0; num--)
			{
				OptimizerSolutionDataSet.SolutionConstraintValuesRow solutionConstraintValuesRow4 = optimizerSolutionDataSet.SolutionConstraintValues.FindBySOLUTION_UIDMD_PROP_UIDPROJ_UID(list[num], hARD_CONSTRAINT_CF_UID, pROJ_UID);
				if ((solutionConstraintValuesRow4 != null || (solutionConstraintValuesRow != null && (double)solutionConstraintValuesRow.NUM_VALUE == 0.0)) && (solutionConstraintValuesRow4 == null || solutionConstraintValuesRow == null || (double)solutionConstraintValuesRow4.NUM_VALUE != (double)solutionConstraintValuesRow.NUM_VALUE))
				{
					list.Remove(list[num]);
				}
			}
			if (list.Count != 0)
			{
				continue;
			}
			break;
		}
		if (list.Count == 0)
		{
			return true;
		}
		solutionDS.Solution[0].FRONTIER_UID = optimizerSolutionDataSet.Solution.FindBySOLUTION_UID(list[0]).FRONTIER_UID;
		return false;
	}

	private void SetupSolutionDataSet(OptimizerSolutionDataSet ds)
	{
		Guid resId = _context.ResId;
		foreach (OptimizerSolutionDataSet.SolutionRow row in ds.Solution.Rows)
		{
			if (row.RowState != DataRowState.Deleted && row.RowState != DataRowState.Unchanged)
			{
				if (row.RowState == DataRowState.Added)
				{
					Guid cREATED_BY_RES_UID = (row.LAST_UPDATED_BY_RES_UID = resId);
					row.CREATED_BY_RES_UID = cREATED_BY_RES_UID;
				}
				else if (row.RowState == DataRowState.Modified)
				{
					row.LAST_UPDATED_BY_RES_UID = resId;
				}
			}
		}
	}

	private void ValidateAnalysisForcedLookupTables(AnalysisDataSet.AnalysisRow row, out bool forcedInOutAliasesChanged)
	{
		forcedInOutAliasesChanged = false;
		if (row.RowState == DataRowState.Modified)
		{
			DataColumn column = row.Table.Columns["FORCE_IN_ALIAS_LT_UID"];
			DataColumn column2 = row.Table.Columns["FORCE_OUT_ALIAS_LT_UID"];
			if (row.IsFORCE_IN_ALIAS_LT_UIDNull() != row.IsNull(column, DataRowVersion.Original) || (!row.IsFORCE_IN_ALIAS_LT_UIDNull() && row.FORCE_IN_ALIAS_LT_UID != (Guid)row[column, DataRowVersion.Original]) || row.IsFORCE_OUT_ALIAS_LT_UIDNull() != row.IsNull(column2, DataRowVersion.Original) || (!row.IsFORCE_OUT_ALIAS_LT_UIDNull() && row.FORCE_OUT_ALIAS_LT_UID != (Guid)row[column2, DataRowVersion.Original]))
			{
				forcedInOutAliasesChanged = true;
			}
		}
		LookupTableMultiLangDataSet forcedLookupTableDataset = GetForcedLookupTableDataset(row);
		if (forcedLookupTableDataset != null)
		{
			if (!row.IsFORCE_IN_ALIAS_LT_UIDNull() && (forcedLookupTableDataset.LookupTables.FindByLT_UID(row.FORCE_IN_ALIAS_LT_UID) == null || (forcedLookupTableDataset.LookupTables.FindByLT_UID(row.FORCE_IN_ALIAS_LT_UID) != null && !LookupTables.IsTextMaskSequence((LookupTables.MaskSequence)forcedLookupTableDataset.LookupTableMaskStructures.FindByLT_UIDLT_MASK_STRUCT_LEVEL(row.FORCE_IN_ALIAS_LT_UID, 1).LT_MASK_STRUCT_TYPE_ENUM))))
			{
				_context.Error.AddRowErrorTag(1633957228u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "FORCE_IN_ALIAS_LT_UID", PSErrorID.OptimizerInvalidForceInLookupTableUid);
			}
			if (!row.IsFORCE_OUT_ALIAS_LT_UIDNull() && (forcedLookupTableDataset.LookupTables.FindByLT_UID(row.FORCE_OUT_ALIAS_LT_UID) == null || (forcedLookupTableDataset.LookupTables.FindByLT_UID(row.FORCE_OUT_ALIAS_LT_UID) != null && !LookupTables.IsTextMaskSequence((LookupTables.MaskSequence)forcedLookupTableDataset.LookupTableMaskStructures.FindByLT_UIDLT_MASK_STRUCT_LEVEL(row.FORCE_OUT_ALIAS_LT_UID, 1).LT_MASK_STRUCT_TYPE_ENUM))))
			{
				_context.Error.AddRowErrorTag(1633957229u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "FORCE_OUT_ALIAS_LT_UID", PSErrorID.OptimizerInvalidForceOutLookupTableUid);
			}
			if (!row.IsFORCE_OUT_ALIAS_LT_UIDNull() && !row.IsFORCE_IN_ALIAS_LT_UIDNull() && row.FORCE_IN_ALIAS_LT_UID.Equals(row.FORCE_OUT_ALIAS_LT_UID))
			{
				_context.Error.AddRowErrorTag(1633957230u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "FORCE_OUT_ALIAS_LT_UID", PSErrorID.OptimizerDuplicateForceLookupTableUids);
			}
		}
	}

	private LookupTableMultiLangDataSet GetForcedLookupTableDataset(AnalysisDataSet.AnalysisRow analysisrow)
	{
		string text = string.Empty;
		LookupTableMultiLangDataSet result = null;
		if (!analysisrow.IsFORCE_IN_ALIAS_LT_UIDNull())
		{
			text += analysisrow.FORCE_IN_ALIAS_LT_UID.ToString(string.Empty, CultureInfo.InvariantCulture);
		}
		if (!analysisrow.IsFORCE_OUT_ALIAS_LT_UIDNull())
		{
			text = text + ((text.Length > 0) ? "," : "") + analysisrow.FORCE_OUT_ALIAS_LT_UID.ToString(string.Empty, CultureInfo.InvariantCulture);
		}
		if (text.Length > 0)
		{
			result = _context.Dal.LookupTable.ReadLookupTablesByUID(text, string.Empty);
		}
		return result;
	}

	private bool ValidateForceStatusLtValues(Guid ltStructUid, Microsoft.Office.Project.Server.Library.Optimizer.ForceStatus forcedStatus, AnalysisDataSet.AnalysisRow analysisrow, LookupTableMultiLangDataSet ltDs)
	{
		LookupTableMultiLangDataSet.LookupTableValuesRow lookupTableValuesRow = null;
		if (ltDs != null)
		{
			lookupTableValuesRow = (from row in ltDs.LookupTableValues.OfType<LookupTableMultiLangDataSet.LookupTableValuesRow>()
				where row.LT_STRUCT_UID == ltStructUid
				select row).FirstOrDefault();
		}
		switch (forcedStatus)
		{
		case Microsoft.Office.Project.Server.Library.Optimizer.ForceStatus.Auto:
			return false;
		case Microsoft.Office.Project.Server.Library.Optimizer.ForceStatus.ForceIn:
			if ((lookupTableValuesRow == null && ltStructUid != Microsoft.Office.Project.Server.Library.Optimizer.ForceInUid) || (lookupTableValuesRow != null && lookupTableValuesRow.LT_UID != analysisrow.FORCE_IN_ALIAS_LT_UID && ltStructUid != Microsoft.Office.Project.Server.Library.Optimizer.ForceInUid))
			{
				return false;
			}
			break;
		case Microsoft.Office.Project.Server.Library.Optimizer.ForceStatus.ForceOut:
			if ((lookupTableValuesRow == null && ltStructUid != Microsoft.Office.Project.Server.Library.Optimizer.ForceOutUid) || (lookupTableValuesRow != null && lookupTableValuesRow.LT_UID != analysisrow.FORCE_OUT_ALIAS_LT_UID && ltStructUid != Microsoft.Office.Project.Server.Library.Optimizer.ForceOutUid))
			{
				return false;
			}
			break;
		}
		return true;
	}

	private void ValidateSolutionSelectedProjects(OptimizerSolutionDataSet solutionDataSet)
	{
		ProjectDataSet.ProjectDataTable projectDataTable = new ProjectDataSet.ProjectDataTable();
		projectDataTable = _context.Dal.Operational.Project.ReadProjectList().Project;
		foreach (OptimizerSolutionDataSet.SolutionProjectsRow row in solutionDataSet.SolutionProjects.Rows)
		{
			if ((row.FORCE_STATUS == 0 || (!row.IsSTATUSNull() && row.STATUS == 1)) && projectDataTable.FindByPROJ_UID(row.PROJ_UID) == null)
			{
				_context.Error.AddRowErrorTag(1633957231u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "PROJ_UID", PSErrorID.OptimizerInvalidProjectUid, null);
			}
		}
	}

	private bool ValidateDependenciesDataSet(OptimizerDependencyDataSet ds, bool forAdd)
	{
		if (ds == null)
		{
			_context.Error.AddGeneralErrorTag(1768322408u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "dependencies", PSErrorID.GeneralParameterCannotBeNull);
			return false;
		}
		if (ds.OptimizerDependencies == null || ds.OptimizerDependencyDetails == null)
		{
			_context.Error.AddGeneralErrorTag(1768322409u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "dependencies", PSErrorID.GeneralDataTableCannotBeNull);
			return false;
		}
		try
		{
			ds.EnforceConstraints = true;
		}
		catch (ConstraintException ex)
		{
			_context.Error.AddGeneralErrorTag(1768322410u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "OptimizerDependencyDataSet", PSErrorID.GeneralDatasetConstraints);
			_context.Error.SendTraceTag(1664186935u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Medium, "ValidateDependenciesDataSet: An unexpected error occurred: {0}", ex);
			return false;
		}
		ValidateDependencies(ds, forAdd);
		if (_context.Error.HasErrors)
		{
			return false;
		}
		ValidateDependencyDetails(ds, forAdd);
		return !_context.Error.HasErrors;
	}

	private void ValidateDependencies(OptimizerDependencyDataSet ds, bool forAdd)
	{
		if (ds.OptimizerDependencies.Rows.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(1768322411u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Dependencies", PSErrorID.OptimizerDepInvalidDependency, null);
			return;
		}
		if (ds.OptimizerDependencies.Rows.Count > 1)
		{
			_context.Error.AddGeneralErrorTag(1920493668u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Dependencies", forAdd ? PSErrorID.OptimizerCannotCreateMultipleDependencies : PSErrorID.OptimizerCannotUpdateMultipleDependencies, null);
			return;
		}
		foreach (OptimizerDependencyDataSet.OptimizerDependenciesRow row in ds.OptimizerDependencies.Rows)
		{
			if (row.RowState == DataRowState.Unchanged)
			{
				continue;
			}
			if (row.RowState == DataRowState.Deleted)
			{
				_context.Error.AddGeneralErrorTag(1768322412u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Dependencies", PSErrorID.GeneralOnlyUpdatesAllowed, null);
				continue;
			}
			if (forAdd && row.RowState == DataRowState.Modified)
			{
				_context.Error.AddGeneralErrorTag(1768322413u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Dependencies", PSErrorID.GeneralOnlyInsertsAllowed, null);
				continue;
			}
			if (!Enum.IsDefined(typeof(Microsoft.Office.Project.Server.Library.Optimizer.DependencyTypes), row.DEPENDENCY_TYPE))
			{
				_context.Error.AddRowErrorTag(1768322414u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "DEPENDENCY_TYPE", PSErrorID.OptimizerDepInvalidDepType, null);
			}
			row.DEPENDENCY_NAME = row.DEPENDENCY_NAME.Trim();
			if (!_context.Dal.Operational.Optimizer.CheckDuplicateDependencyName(row.DEPENDENCY_NAME, forAdd ? Guid.Empty : row.DEPENDENCY_UID, Guid.Empty))
			{
				_context.Error.AddRowErrorTag(1768322416u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "DEPENDENCY_NAME", PSErrorID.GeneralDuplicatedNames, row.DEPENDENCY_NAME);
			}
			if (row.DEPENDENCY_NAME.Length == 0)
			{
				_context.Error.AddRowErrorTag(1768322417u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "DEPENDENCY_NAME", PSErrorID.GeneralNameCannotBeBlank);
			}
			if (row.DEPENDENCY_NAME.Length > 255)
			{
				_context.Error.AddRowErrorTag(1768322418u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "DEPENDENCY_NAME", PSErrorID.GeneralNameTooLong);
			}
			if (!row.IsDEPENDENCY_DESCRIPTIONNull() && row.DEPENDENCY_DESCRIPTION.Length > 1000)
			{
				_context.Error.AddRowErrorTag(1768322419u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "DEPENDENCY_DESCRIPTION", PSErrorID.GeneralInvalidValue);
			}
		}
	}

	private void ValidateDependencyDetails(OptimizerDependencyDataSet ds, bool forAdd)
	{
		using (DataView dataView = new DataView(ds.OptimizerDependencyDetails, "", "", DataViewRowState.CurrentRows))
		{
			if (dataView.Count < 2)
			{
				_context.Error.AddGeneralErrorTag(1768322425u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "dependencies", PSErrorID.OptimizerDepInvalidDependency, null);
			}
		}
		if (ds.OptimizerDependencyDetails.GetChanges() == null)
		{
			return;
		}
		ProjectDataSet.ProjectDataTable projectDataTable = null;
		projectDataTable = _context.Dal.Operational.Project.ReadProjectList().Project;
		bool flag = false;
		foreach (OptimizerDependencyDataSet.OptimizerDependencyDetailsRow row in ds.OptimizerDependencyDetails.Rows)
		{
			if (forAdd && (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Modified))
			{
				_context.Error.AddGeneralErrorTag(1768322421u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "DependencyDetails", PSErrorID.GeneralOnlyInsertsAllowed, null);
			}
			else
			{
				if (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Unchanged)
				{
					continue;
				}
				if (!Enum.IsDefined(typeof(Microsoft.Office.Project.Server.Library.Optimizer.DependencyPositions), row.POSITION))
				{
					_context.Error.AddRowErrorTag(1768322422u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "POSITION", PSErrorID.OptimizerDepInvalidPosition, null);
				}
				if (row.POSITION == 0)
				{
					if (flag)
					{
						_context.Error.AddGeneralErrorTag(1768322423u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "DependencyDetails", PSErrorID.OptimizerDepDuplicateDependentProjects, null);
					}
					else
					{
						flag = true;
					}
				}
				if (projectDataTable.FindByPROJ_UID(row.PROJ_UID) == null)
				{
					_context.Error.AddRowErrorTag(1768322424u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, row, "PROJ_UID", PSErrorID.OptimizerInvalidProjectUid, null);
				}
			}
		}
	}

	private void SetupDependenciesDataSet(OptimizerDependencyDataSet ds)
	{
		Guid resId = _context.ResId;
		foreach (OptimizerDependencyDataSet.OptimizerDependenciesRow row in ds.OptimizerDependencies.Rows)
		{
			if (row.RowState != DataRowState.Deleted && row.RowState != DataRowState.Unchanged)
			{
				if (row.RowState == DataRowState.Added)
				{
					Guid cREATED_BY_RES_UID = (row.LAST_UPDATED_BY_RES_UID = resId);
					row.CREATED_BY_RES_UID = cREATED_BY_RES_UID;
				}
				else if (row.RowState == DataRowState.Modified)
				{
					row.LAST_UPDATED_BY_RES_UID = resId;
				}
			}
		}
	}

	private void ValidateDependenciesForDelete(Guid[] dependenciesUIDs)
	{
		using OptimizerDependencyDataSet optimizerDependencyDataSet = _context.Dal.Operational.Optimizer.ReadDependenciesList();
		foreach (Guid dEPENDENCY_UID in dependenciesUIDs)
		{
			if (optimizerDependencyDataSet.OptimizerDependencies.FindByDEPENDENCY_UID(dEPENDENCY_UID) == null)
			{
				_context.Error.AddGeneralErrorTag(1920493674u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "dependency", PSErrorID.GeneralItemDoesNotExist);
			}
		}
	}

	public string GetOptimizerAnalysisSelectedProjectsJSON(Guid[] projectUids, Guid viewUid, string[] sortColumnNames, bool[] sortColumnOrders, long utcOffsetTicks)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		ViewManager viewManager = new ViewManager();
		if (viewUid.Equals(Guid.Empty))
		{
			return string.Empty;
		}
		viewManager.ViewType = ViewConstants.ViewType.ANALYSIS_PROJECT_SELECTION;
		if (!viewManager.InitViewReportInfo(new View(_context).ReadView(viewUid), viewUid, _context.LCID, normalizeCustomFieldNames: true))
		{
			return null;
		}
		Filter filter = viewManager.CreateFilterObject();
		ViewPropertyGroup viewPropertyGroup = new ViewPropertyGroup();
		PropertyManager propertyManager = new PropertyManager();
		propertyManager.Init(viewManager, viewPropertyGroup, new Admin(_context), viewUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		FieldOrderCollection sortOrder = new FieldOrderCollection((IEnumerable<string>)sortColumnNames, (IEnumerable<bool>)sortColumnOrders);
		AnalysisProjectSelectionQueryInfo analysisProjectSelectionQueryInfo = new AnalysisProjectSelectionQueryInfo(_context, projectUids, filter, TimeSpan.FromTicks(utcOffsetTicks));
		GridSerializer val = analysisProjectSelectionQueryInfo.InitializeGridSerializer(sortOrder, viewManager, viewPropertyGroup);
		LoadAnalysisSelectedProjectsProperties(viewPropertyGroup, filter);
		val.AdditionalParams["PropertyManager"] = propertyManager;
		return Serializer.Shared.SerializeToJson((object)val);
	}

	private static void LoadAnalysisSelectedProjectsProperties(ViewPropertyGroup fields, Filter f)
	{
		SerializerHelpers.FilterFieldSetIntersect(fields.Fields, f.Fields);
		fields.FilterXml = string.Format(CultureInfo.InvariantCulture, "<![CDATA[{0}]]>", new object[1] { f.GetXml() });
	}

	public string GetPrioritiesUsingCustomFieldsGridJson(JsGridSerializerArguments gridSerializerArgs, Guid analysisUid, Guid[] addedCustomFieldUids, Guid[] removedCustomFieldUids, string changesJson)
	{
		if (analysisUid == Guid.Empty)
		{
			_context.Error.AddGeneralErrorTag(1714908793u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Invalid Analysis Uid", PSErrorID.OptimizerInvalidAnalysisUid);
			return string.Empty;
		}
		PrioritiesUsingCustomFieldsQueryInfo prioritiesUsingCustomFieldsQueryInfo = new PrioritiesUsingCustomFieldsQueryInfo(_context, analysisUid, addedCustomFieldUids, removedCustomFieldUids);
		GridSerializer val = prioritiesUsingCustomFieldsQueryInfo.InitializeGridSerializer(gridSerializerArgs, changesJson);
		return Serializer.Shared.SerializeToJson((object)val);
	}

	public string GetOptimizerSolutionDashboardJSON(Guid solutionUid, Guid[] constraintUids, bool refreshConstraints, string[] sortColNames, bool[] sortColOrders, Guid[] compareToProjUids, int[] compareToProjStatuses, Guid viewUid, long utcOffsetTicks)
	{
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Expected O, but got Unknown
		if (viewUid == Guid.Empty)
		{
			_context.Error.AddGeneralErrorTag(880372788u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solutions", PSErrorID.OptimizerInvalidViewUid);
			return string.Empty;
		}
		IDictionary<Guid, int> dictionary = null;
		if (compareToProjUids.Length > 0)
		{
			dictionary = new Dictionary<Guid, int>(compareToProjUids.Length);
			for (int i = 0; i < compareToProjUids.Length; i++)
			{
				dictionary.Add(compareToProjUids[i], compareToProjStatuses[i]);
			}
		}
		OptimizerSolutionDataSet optimizerSolutionDataSet = _context.Dal.Operational.Optimizer.ReadSolutions(Guid.Empty, solutionUid.ToString(string.Empty, CultureInfo.InvariantCulture), withTemp: false, _context.LCID);
		if (optimizerSolutionDataSet == null || optimizerSolutionDataSet.Solution == null || optimizerSolutionDataSet.Solution.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(1987733114u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Solutions", PSErrorID.GeneralItemDoesNotExist);
			return string.Empty;
		}
		Guid aNALYSIS_UID = optimizerSolutionDataSet.Solution[0].ANALYSIS_UID;
		AnalysisDataSet analysisDataSet = _context.Dal.Operational.Optimizer.ReadAnalysis(aNALYSIS_UID);
		if (analysisDataSet == null || analysisDataSet.Analysis == null || analysisDataSet.Analysis.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(1633957232u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Analysis", PSErrorID.GeneralItemDoesNotExist);
			return string.Empty;
		}
		IEnumerable<Guid> projectUids = from row in optimizerSolutionDataSet.SolutionProjects.Rows.OfType<OptimizerSolutionDataSet.SolutionProjectsRow>()
			select row.PROJ_UID;
		LookupTableMultiLangDataSet forcedLookupTableDataset = GetForcedLookupTableDataset(analysisDataSet.Analysis[0]);
		ViewManager viewManager = new ViewManager();
		viewManager.ViewType = ViewConstants.ViewType.ANALYSIS;
		if (!viewManager.InitViewReportInfo(new View(_context).ReadView(viewUid), viewUid, _context.LCID, normalizeCustomFieldNames: true))
		{
			_context.Error.AddGeneralErrorTag(1681289057u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Failed to Read View", PSErrorID.GeneralInvalidObject);
			return string.Empty;
		}
		Filter filter = viewManager.CreateFilterObject();
		ViewPropertyGroup viewPropertyGroup = new ViewPropertyGroup();
		PropertyManager propertyManager = new PropertyManager();
		string persistenceKey = string.Format(CultureInfo.InvariantCulture, "{{Optimizer}}{{{0}}}{{{1}}}", new object[2] { aNALYSIS_UID, viewUid });
		propertyManager.Init(viewManager, viewPropertyGroup, new Admin(_context), persistenceKey);
		viewPropertyGroup.ViewOutlineLevel = -1;
		CustomFieldDataSet.CustomFieldsDataTable customFields;
		if (constraintUids != null && constraintUids.Length > 0)
		{
			customFields = _context.Dal.Operational.CustomField.ReadCustomFields(constraintUids).CustomFields;
		}
		else
		{
			Guid[] alPropUIDs = (from dr in optimizerSolutionDataSet.SolutionConstraints.Rows.OfType<OptimizerSolutionDataSet.SolutionConstraintsRow>()
				select dr.MD_PROP_UID).ToArray();
			customFields = _context.Dal.Operational.CustomField.ReadCustomFields(alPropUIDs).CustomFields;
		}
		OptimizerDashboardQueryInfo queryInfo = new OptimizerDashboardQueryInfo(_context, projectUids, filter, analysisDataSet, optimizerSolutionDataSet, constraintUids, refreshConstraints, dictionary, customFields, forcedLookupTableDataset, TimeSpan.FromTicks(utcOffsetTicks));
		FieldOrderCollection sortOrder = new FieldOrderCollection((IEnumerable<string>)sortColNames, (IEnumerable<bool>)sortColOrders);
		GridSerializer value = queryInfo.InitializeGridSerializer(sortOrder, viewManager, viewPropertyGroup);
		IDictionary<Guid, string> value2 = queryInfo.ProjectUids.ToDictionary((Guid projectUid) => projectUid, (Guid projectUid) => queryInfo.GetCurrencyCodeForProject(projectUid));
		IDictionary<string, object> dictionary2 = new Dictionary<string, object>();
		dictionary2.Add("InitialData", value);
		dictionary2.Add("MetricsConstraints", queryInfo.MetricsConstraints);
		dictionary2.Add("UseDependencies", optimizerSolutionDataSet.Solution[0].OPT_USE_DEPENDENCIES);
		dictionary2.Add("CurrencyCodes", value2);
		dictionary2.Add("ViewPropertyManager", propertyManager);
		return Serializer.Shared.SerializeToJson((object)dictionary2);
	}

	public string GetOptimizerSolutionTotalsMetricJSON(Guid analysisUid, Guid solutionUid, bool forOptimizer)
	{
		_context.Error.SendTraceTag(875853927u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Entering GetOptimizerSolutionTotalsMetricJSON");
		Dictionary<Guid, object[]> value = null;
		IDictionary<string, object> dictionary = new Dictionary<string, object>(1);
		dictionary.Add("MetricTotals", value);
		if (analysisUid == Guid.Empty || solutionUid == Guid.Empty)
		{
			_context.Error.AddGeneralErrorTag(875853928u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "AnalysisMetrics", PSErrorID.GeneralItemDoesNotExist);
			return Serializer.Shared.SerializeToJson((object)dictionary);
		}
		OptimizerMetricValue[] array = (forOptimizer ? ReadMetricsValuesForOptimizerSolutions(analysisUid, new Guid[1] { solutionUid }) : ReadMetricsValuesForPlannerSolutions(analysisUid, new Guid[1] { solutionUid }));
		TextConverter textConverter = new TextConverter(_context);
		textConverter.SetCurrency(new Admin(_context).GetServerCurrency());
		textConverter.Cost.MultiplierEnabled = false;
		value = new Dictionary<Guid, object[]>(array.Length);
		List<Guid> list = new List<Guid>();
		OptimizerMetricValue[] array2 = array;
		foreach (OptimizerMetricValue optimizerMetricValue in array2)
		{
			list.Add(optimizerMetricValue.MetricUID);
		}
		CustomFieldDataSet.CustomFieldsDataTable customFields = _context.Dal.Operational.CustomField.ReadCustomFields(list.ToArray()).CustomFields;
		OptimizerMetricValue[] array3 = array;
		foreach (OptimizerMetricValue optimizerMetricValue2 in array3)
		{
			CustomFieldDataSet.CustomFieldsRow customFieldsRow = customFields.FindByMD_PROP_UID(optimizerMetricValue2.MetricUID);
			string text = ((!(optimizerMetricValue2.MetricUID == Microsoft.Office.Project.Server.Library.Optimizer.MetricUidStrategicValue)) ? ((!(optimizerMetricValue2.MetricUID == Planner.MetricUidAdditionalResourcesCost)) ? ((!(optimizerMetricValue2.MetricUID == Planner.MetricUidAdditionalResourcesFTE)) ? ((customFieldsRow == null || !customFieldsRow.MD_PROP_TYPE_ENUM.Equals(9)) ? textConverter.Number.ToString(optimizerMetricValue2.value) : textConverter.Cost.ToString(optimizerMetricValue2.value)) : textConverter.Work.ToString(optimizerMetricValue2.value * 100.0)) : textConverter.Cost.ToString(optimizerMetricValue2.value)) : textConverter.Percent.ToString(System.Convert.ToDouble(optimizerMetricValue2.value) * 100.0));
			value.Add(optimizerMetricValue2.MetricUID, new object[2] { optimizerMetricValue2.Name, text });
		}
		_context.Error.SendTraceTag(875853930u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, ULSTraceLevel.Verbose, "Leaving GetOptimizerSolutionTotalsMetricJSON");
		dictionary["MetricTotals"] = value;
		return Serializer.Shared.SerializeToJson((object)dictionary);
	}

	public PlannerSolutionDataSet ReadPlannerSolutionList(Guid parentSolutionUid)
	{
		_context.Error.SendTraceTag(1836674679u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Verbose, "Entering ReadPlannerSolutionList for parentSolutionUid = {0}", parentSolutionUid);
		PlannerSolutionDataSet plannerSolutionDataSet = _context.Dal.Operational.Optimizer.ReadPlannerSolutionList(parentSolutionUid);
		if (plannerSolutionDataSet == null || plannerSolutionDataSet.Solutions == null)
		{
			_context.Error.AddGeneralErrorTag(1836674680u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Solutions", PSErrorID.GeneralItemDoesNotExist);
		}
		_context.Error.SendTraceTag(1836674681u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Verbose, "Leaving ReadPlannerSolutionList for parentSolutionUid = {0}", parentSolutionUid);
		return plannerSolutionDataSet;
	}

	public PlannerSolutionDataSet ReadPlannerSolution(Guid solutionUid)
	{
		_context.Error.SendTraceTag(1836674682u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Verbose, "Entering ReadPlannerSolution for solutionUid = {0}", solutionUid);
		PlannerSolutionDataSet plannerSolutionDataSet = _context.Dal.Operational.Optimizer.ReadPlannerSolution(solutionUid, _context.LCID);
		if (plannerSolutionDataSet == null || plannerSolutionDataSet.Solutions == null || plannerSolutionDataSet.Solutions.Rows.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(1836674913u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Solutions", PSErrorID.GeneralItemDoesNotExist);
		}
		_context.Error.SendTraceTag(1836674914u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Verbose, "Leaving ReadPlannerSolution for solutionUid = {0}", solutionUid);
		return plannerSolutionDataSet;
	}

	public void QueueDeletePlannerSolutions(Guid[] solutionUIDs, Guid[] jobUids)
	{
		_context.Error.SendTraceTag(1836674915u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Verbose, "Entering QueueDeletePlannerSolutions");
		if (solutionUIDs == null)
		{
			_context.Error.AddGeneralErrorTag(896168298u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "solutionUIDs", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		if (jobUids == null)
		{
			_context.Error.AddGeneralErrorTag(896168299u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "jobUids", PSErrorID.GeneralParameterCannotBeNull);
			return;
		}
		if (solutionUIDs.Length != jobUids.Length)
		{
			_context.Error.AddGeneralErrorTag(896168300u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "jobUids", PSErrorID.PlannerSolutionMismatchedJobList);
		}
		Guid[] array = ValidatePlannerSolutionsForDelete(solutionUIDs);
		if (_context.Error.HasErrors)
		{
			return;
		}
		for (int i = 0; i < solutionUIDs.Length; i++)
		{
			try
			{
				QueueSystem queueSystem = new QueueSystem(_context);
				Sender queueSender = queueSystem.GetQueueSender();
				queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.PlannerSolutionDelete, QueueConstants.QueueMsgPriority.StandardPriority, array[i], jobUids[i]);
				queueSender.Send(new PlannerSolutionMessage(solutionUIDs[i]));
				queueSender.EndMessageGroup();
			}
			catch (CorrelationBlockedException)
			{
			}
		}
		_context.Error.SendTraceTag(1836674917u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Verbose, "Leaving QueueDeleteSolutions");
	}

	public void QueueCreatePlannerSolution(PlannerSolutionDataSet plannerSolutionDataSet, Guid jobUid)
	{
		_context.Error.SendTraceTag(1836674919u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Medium, "Entering QueueCreatePlannerSolution");
		ValidatePlannerSolutionDataSet(plannerSolutionDataSet, forAdd: true);
		if (!_context.Error.HasErrors)
		{
			try
			{
				QueueSystem queueSystem = new QueueSystem(_context);
				Sender queueSender = queueSystem.GetQueueSender();
				queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.PlannerSolutionCreate, QueueConstants.QueueMsgPriority.StandardPriority, plannerSolutionDataSet.Solutions[0].ANALYSIS_UID, jobUid);
				queueSender.Send(new PlannerSolutionMessage(plannerSolutionDataSet, isTemporary: false));
				queueSender.EndMessageGroup();
			}
			catch (CorrelationBlockedException)
			{
				return;
			}
			_context.Error.SendTraceTag(1836674931u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Medium, "Leaving QueueCreatePlannerSolution");
		}
	}

	public string PlannerQueueCreateBaselineOrTemporarySolution(Guid analysisUid, Guid optimizerSolutionUid, Guid oldSolutionUid, string[] solutionOptions, string solutionGridChangesJson, string[] costPerRoleValues)
	{
		_context.Error.SendTraceTag(1836674932u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Verbose, "Entering PlannerQueueCreateTemporarySolution");
		IDictionary<string, Guid> dictionary = new Dictionary<string, Guid>(2);
		dictionary.Add("jobUid", Guid.Empty);
		dictionary.Add("solUid", Guid.Empty);
		ValidateNoPendingAnalysisUpdates(analysisUid);
		if (_context.Error.HasErrors)
		{
			return Serializer.Shared.SerializeToJson((object)dictionary);
		}
		Guid SolutionUid;
		bool CreateBaseline;
		PlannerSolutionDataSet plannerSolutionDataSet = CreatePlannerSolutionDataSet(analysisUid, optimizerSolutionUid, oldSolutionUid, solutionOptions, solutionGridChangesJson, costPerRoleValues, out SolutionUid, out CreateBaseline);
		if (_context.Error.HasErrors)
		{
			return Serializer.Shared.SerializeToJson((object)dictionary);
		}
		Guid jobUID = (dictionary["jobUid"] = PSUtility.NewSequentialUid());
		dictionary["solUid"] = SolutionUid;
		try
		{
			QueueSystem queueSystem = new QueueSystem(_context);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.PlannerSolutionCreate, QueueConstants.QueueMsgPriority.StandardPriority, plannerSolutionDataSet.Solutions[0].ANALYSIS_UID, jobUID);
			queueSender.Send(new PlannerSolutionMessage(plannerSolutionDataSet, !CreateBaseline));
			queueSender.EndMessageGroup();
		}
		catch (CorrelationBlockedException)
		{
			return Serializer.Shared.SerializeToJson((object)dictionary);
		}
		_context.Error.SendTraceTag(1836675170u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Verbose, "Leaving PlannerQueueCreateTemporarySolution");
		return Serializer.Shared.SerializeToJson((object)dictionary);
	}

	public void PlannerUpdateSolutionProperties(Guid solutionUid, string solutionName, bool temporary)
	{
		_context.Error.SendTraceTag(1836675177u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Verbose, "Entering UpdatePlannerSolutionProperties");
		try
		{
			solutionName = solutionName.Trim();
			if (solutionName.Length == 0)
			{
				_context.Error.AddGeneralErrorTag(930363444u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "UpdatePlannerSolutionProperties", PSErrorID.PlannerCannotUpdateSolution, null);
			}
			else if (!_context.Dal.Operational.Optimizer.CheckDuplicatePlannerSolutionName(solutionName, solutionUid))
			{
				_context.Error.AddGeneralErrorTag(2021290100u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "SOLUTION_NAME", PSErrorID.GeneralDuplicatedNames, solutionName);
			}
			else if (_context.Dal.Operational.Optimizer.UpdatePlannerSolutionProperties(solutionUid, solutionName, temporary) == 0)
			{
				_context.Error.AddGeneralErrorTag(1633760306u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Solutions", PSErrorID.GeneralItemDoesNotExist);
			}
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(1836675428u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "UpdatePlannerSolutionProperties", PSErrorID.PlannerCannotUpdateSolution, null);
			_context.Error.SendTraceTag(825386550u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Medium, "UpdatePlannerSolutionProperties error: {0}", ex);
			return;
		}
		_context.Error.SendTraceTag(1836675433u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Verbose, "Leaving UpdatePlannerSolutionProperties");
	}

	public Guid PlannerGetTemporarySolutionUid(Guid optimizerSolutionUid)
	{
		_context.Error.SendTraceTag(1836675438u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Verbose, "Entering GetPlannerTemporarySolutionUid");
		Guid empty = Guid.Empty;
		try
		{
			empty = _context.Dal.Operational.Optimizer.GetTemporaryPlannerSolutionUid(optimizerSolutionUid, _context.ResId);
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(1836675441u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "GetPlannerTemporarySolutionUid", PSErrorID.PlannerInvalidSolutionUid, null);
			_context.Error.SendTraceTag(825386551u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Medium, "GetPlannerTemporarySolutionUid error: {0}", ex);
			return Guid.Empty;
		}
		_context.Error.SendTraceTag(1836675442u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Verbose, "Leaving GetPlannerTemporarySolutionUid");
		return empty;
	}

	public void CommitPlannerSolution(Guid solutionUid)
	{
		_context.Error.SendTraceTag(1919642742u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Verbose, "Entering CommitPlannerSolution");
		PlannerSolutionDataSet plannerSolutionDataSet = _context.Dal.Operational.Optimizer.ReadPlannerSolution(solutionUid, _context.LCID);
		if (plannerSolutionDataSet == null || plannerSolutionDataSet.Solutions == null || plannerSolutionDataSet.Solutions.Rows.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(946103138u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Solutions", PSErrorID.GeneralItemDoesNotExist);
			return;
		}
		_context.Dal.BeginTransaction();
		try
		{
			_context.Dal.Operational.Optimizer.PlannerCommitSolution(solutionUid);
			_context.Dal.CommitTransaction();
			try
			{
				Guid oPTIMIZER_SOLUTION_UID = plannerSolutionDataSet.Solutions[0].OPTIMIZER_SOLUTION_UID;
				QueueSystem.SendReportingSolutionCommitedDecisionChange(oPTIMIZER_SOLUTION_UID, _context, Guid.Empty);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(963473018u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Failed to send the CommitedSolutionsDecisionSync message for Planner solution '{0}': {1}", new object[2] { solutionUid, ex }));
			}
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
			if (serverEventManager == null)
			{
				ULS.SendTraceTag(880440430u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "ServerEventManager not found");
			}
			else
			{
				serverEventManager.Optimizer.FirePlannerSolutionCommitted(_context, new OptimizerSolutionCommittedArgs(solutionUid));
			}
			IEnumerable<Guid> projList = from row in plannerSolutionDataSet.SolutionProjects.OfType<PlannerSolutionDataSet.SolutionProjectsRow>()
				select row.PROJ_UID;
			NotifyWorkflow(projList);
		}
		catch (Exception ex2)
		{
			_context.Dal.RollbackTransaction();
			_context.Error.AddGeneralErrorTag(1919642743u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "CommitPlannerSolution", PSErrorID.PlannerCannotCommitSolution, null);
			_context.Error.SendTraceTag(825386552u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Medium, "CommitPlannerSolution error: {0}", ex2);
			return;
		}
		_context.Error.SendTraceTag(1919642744u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Verbose, "Leaving CommitPlannerSolution");
	}

	public PlannerSolutionDataSet PlannerReadSolutions(Guid optimizerSolutionUid, Guid[] solutionUids)
	{
		_context.Error.SendTraceTag(1919642745u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Verbose, "Entering PlannerReadSolutions for optimizerSolutionUid = {0}", optimizerSolutionUid);
		string text = PSDBUtility.GuidArrayToCommaDelimitedString(solutionUids);
		if (text == null)
		{
			text = string.Empty;
		}
		PlannerSolutionDataSet plannerSolutionDataSet = _context.Dal.Operational.Optimizer.ReadPlannerSolutions(optimizerSolutionUid, text, withTemp: false, _context.LCID);
		if (plannerSolutionDataSet == null || plannerSolutionDataSet.Solutions == null)
		{
			_context.Error.AddGeneralErrorTag(1919642746u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Solutions", PSErrorID.GeneralItemDoesNotExist);
		}
		if (solutionUids != null && plannerSolutionDataSet.Solutions.Count < solutionUids.Length)
		{
			foreach (Guid guid in solutionUids)
			{
				if (plannerSolutionDataSet.Solutions.FindBySOLUTION_UID(guid) == null)
				{
					_context.Error.AddArrayItemErrorTag(1919642977u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, guid, "solutionUids", PSErrorID.GeneralItemDoesNotExist);
				}
			}
		}
		_context.Error.SendTraceTag(1919642978u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Verbose, "Leaving PlannerReadSolutions for optimizerSolutionUid = {0}", optimizerSolutionUid);
		return plannerSolutionDataSet;
	}

	public string QueueRefreshPlannerData(Guid analysisUid)
	{
		Guid guid = PSUtility.NewSequentialUid();
		AnalysisDataSet analysisDataSet = _context.Dal.Operational.Optimizer.ReadAnalysis(analysisUid);
		QueueUpdateAnalysis(analysisDataSet, forceRefreshPlannerData: true, guid);
		IDictionary<string, Guid> dictionary = new Dictionary<string, Guid>(1);
		dictionary.Add("jobUid", guid);
		return Serializer.Shared.SerializeToJson((object)dictionary);
	}

	private void ValidateAnalysisForPlanner(AnalysisDataSet.AnalysisRow analysisrow, CustomFieldDataSet.CustomFieldsDataTable dtProjectCustomFields, out bool plannerDataChanged, out bool projectDatesCFChanged)
	{
		plannerDataChanged = (projectDatesCFChanged = false);
		if (analysisrow.ANALYSIS_TYPE == 0)
		{
			return;
		}
		if ((analysisrow.RowState == DataRowState.Added && !analysisrow.IsHORIZON_START_DATENull()) || (analysisrow.RowState == DataRowState.Modified && !analysisrow.IsHORIZON_START_DATENull() && !analysisrow.HORIZON_START_DATE.Equals(analysisrow["HORIZON_START_DATE", DataRowVersion.Original])))
		{
			plannerDataChanged = true;
		}
		else if (analysisrow.IsHORIZON_START_DATENull() || analysisrow.HORIZON_START_DATE < ValidationConst.MinProjectDate || analysisrow.HORIZON_START_DATE > ValidationConst.MaxProjectDate)
		{
			_context.Error.AddRowErrorTag(1836675683u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, analysisrow, "HORIZON_START_DATE", PSErrorID.PlannerInvalidHorizonStartDate, null);
		}
		if ((analysisrow.RowState == DataRowState.Added && !analysisrow.IsHORIZON_END_DATENull()) || (analysisrow.RowState == DataRowState.Modified && !analysisrow.IsHORIZON_END_DATENull() && !analysisrow.HORIZON_END_DATE.Equals(analysisrow["HORIZON_END_DATE", DataRowVersion.Original])))
		{
			plannerDataChanged = true;
		}
		else if (analysisrow.IsHORIZON_END_DATENull() || analysisrow.HORIZON_END_DATE < ValidationConst.MinProjectDate || analysisrow.HORIZON_END_DATE > ValidationConst.MaxProjectDate)
		{
			_context.Error.AddRowErrorTag(1836675684u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, analysisrow, "HORIZON_END_DATE", PSErrorID.PlannerInvalidHorizonEndDate, null);
		}
		if (analysisrow.RowState == DataRowState.Added || (analysisrow.RowState == DataRowState.Modified && !analysisrow.TIME_SCALE.Equals(analysisrow["TIME_SCALE", DataRowVersion.Original])))
		{
			plannerDataChanged = true;
		}
		if (!Enum.IsDefined(typeof(TimeScaleClass.TimeScale), (short)analysisrow.TIME_SCALE))
		{
			_context.Error.AddRowErrorTag(1836675685u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, analysisrow, "TIME_SCALE", PSErrorID.PlannerInvalidHorizonTimeScale, null);
		}
		if (analysisrow.RowState == DataRowState.Added || (analysisrow.RowState == DataRowState.Modified && (!analysisrow.BOOKING_TYPE.Equals(analysisrow["BOOKING_TYPE", DataRowVersion.Original]) || (!analysisrow.IsFILTER_RESOURCES_BY_DEPNull() && !analysisrow.FILTER_RESOURCES_BY_DEP.Equals(analysisrow["FILTER_RESOURCES_BY_DEP", DataRowVersion.Original])) || (analysisrow.IsFILTER_RESOURCES_BY_DEPNull() && !(analysisrow["FILTER_RESOURCES_BY_DEP", DataRowVersion.Original] is DBNull)) || (!analysisrow.IsFILTER_RESOURCES_BY_RBSNull() && (!analysisrow.FILTER_RESOURCES_BY_RBS.Equals(analysisrow["FILTER_RESOURCES_BY_RBS", DataRowVersion.Original]) || (analysisrow.FILTER_RESOURCES_BY_RBS && ((!analysisrow.IsFILTER_RESOURCES_RBS_VALNull() && !analysisrow.FILTER_RESOURCES_RBS_VAL.Equals(analysisrow["FILTER_RESOURCES_BY_RBS_VAL", DataRowVersion.Original])) || (analysisrow.IsFILTER_RESOURCES_RBS_VALNull() && !(analysisrow["FILTER_RESOURCES_BY_RBS_VAL", DataRowVersion.Original] is DBNull)))))) || (analysisrow.IsFILTER_RESOURCES_BY_RBSNull() && !(analysisrow["FILTER_RESOURCES_BY_RBS", DataRowVersion.Original] is DBNull)))))
		{
			plannerDataChanged = true;
		}
		projectDatesCFChanged = analysisrow.RowState == DataRowState.Added || (analysisrow.RowState == DataRowState.Modified && !analysisrow.IsUSE_ALT_PROJ_DATES_FOR_RES_PLANNull() && (!analysisrow.USE_ALT_PROJ_DATES_FOR_RES_PLAN.Equals(analysisrow["USE_ALT_PROJ_DATES_FOR_RES_PLAN", DataRowVersion.Original]) || (analysisrow.USE_ALT_PROJ_DATES_FOR_RES_PLAN && ((!analysisrow.IsALT_PROJ_START_DATE_CF_UIDNull() && !analysisrow.ALT_PROJ_START_DATE_CF_UID.Equals(analysisrow["ALT_PROJ_START_DATE_CF_UID", DataRowVersion.Original])) || (analysisrow.IsALT_PROJ_START_DATE_CF_UIDNull() && !(analysisrow["ALT_PROJ_START_DATE_CF_UID", DataRowVersion.Original] is DBNull)) || (!analysisrow.IsALT_PROJ_END_DATE_CF_UIDNull() && !analysisrow.ALT_PROJ_END_DATE_CF_UID.Equals(analysisrow["ALT_PROJ_END_DATE_CF_UID", DataRowVersion.Original])) || (analysisrow.IsALT_PROJ_END_DATE_CF_UIDNull() && !(analysisrow["ALT_PROJ_END_DATE_CF_UID", DataRowVersion.Original] is DBNull)))))) || (analysisrow.IsUSE_ALT_PROJ_DATES_FOR_RES_PLANNull() && !(analysisrow["USE_ALT_PROJ_DATES_FOR_RES_PLAN", DataRowVersion.Original] is DBNull));
		if (analysisrow.IsROLE_CUSTOM_FIELD_UIDNull())
		{
			_context.Error.AddRowErrorTag(1836675686u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, analysisrow, "ROLE_CUSTOM_FIELD_UID", PSErrorID.PlannerInvalidCustomFieldUid, null);
		}
		else
		{
			ValidateRoleGuid(analysisrow.ROLE_CUSTOM_FIELD_UID);
			plannerDataChanged = plannerDataChanged || (analysisrow.RowState == DataRowState.Added && !analysisrow.IsROLE_CUSTOM_FIELD_UIDNull()) || (analysisrow.RowState == DataRowState.Modified && !analysisrow.IsROLE_CUSTOM_FIELD_UIDNull() && !analysisrow.ROLE_CUSTOM_FIELD_UID.Equals(analysisrow["ROLE_CUSTOM_FIELD_UID", DataRowVersion.Original]));
		}
		if ((analysisrow.RowState == DataRowState.Added && !analysisrow.IsFILTER_RESOURCES_RBS_VALNull()) || (analysisrow.RowState == DataRowState.Modified && !analysisrow.IsFILTER_RESOURCES_BY_RBSNull() && analysisrow.FILTER_RESOURCES_BY_RBS && !analysisrow.IsFILTER_RESOURCES_RBS_VALNull() && !analysisrow.FILTER_RESOURCES_RBS_VAL.Equals(analysisrow["FILTER_RESOURCES_RBS_VAL", DataRowVersion.Original])))
		{
			plannerDataChanged = true;
			ValidateRBSValue(analysisrow.FILTER_RESOURCES_RBS_VAL);
		}
		if (!analysisrow.IsUSE_ALT_PROJ_DATES_FOR_RES_PLANNull() && analysisrow.USE_ALT_PROJ_DATES_FOR_RES_PLAN && !analysisrow.IsALT_PROJ_START_DATE_CF_UIDNull() && !analysisrow.IsALT_PROJ_END_DATE_CF_UIDNull())
		{
			ValidateProjDateUIDs(dtProjectCustomFields, analysisrow.ALT_PROJ_START_DATE_CF_UID, analysisrow.ALT_PROJ_END_DATE_CF_UID);
		}
		if (_context.Error.HasErrors)
		{
			return;
		}
		DateTime hORIZON_START_DATE = analysisrow.HORIZON_START_DATE;
		DateTime hORIZON_END_DATE = analysisrow.HORIZON_END_DATE;
		switch ((TimeScaleClass.TimeScale)analysisrow.TIME_SCALE)
		{
		case TimeScaleClass.TimeScale.Months:
			if (hORIZON_START_DATE.Day != 1)
			{
				_context.Error.AddRowErrorTag(1836675687u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, analysisrow, "HORIZON_START_DATE", PSErrorID.PlannerHorizonStartDateDoesNotMatchTimeScale, null);
			}
			if (hORIZON_END_DATE.AddDays(1.0).Day != 1)
			{
				_context.Error.AddRowErrorTag(1836675688u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, analysisrow, "HORIZON_END_DATE", PSErrorID.PlannerHorizonEndDateDoesNotMatchTimeScale, null);
			}
			if (hORIZON_START_DATE >= hORIZON_END_DATE)
			{
				_context.Error.AddRowErrorTag(1836675689u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, analysisrow, "HORIZON_END_DATE", PSErrorID.PlannerHorizonInvalid, null);
			}
			if (12 * (hORIZON_END_DATE.Year - hORIZON_START_DATE.Year) + (1 - hORIZON_START_DATE.Month) + hORIZON_END_DATE.Month > 48)
			{
				_context.Error.AddRowErrorTag(1836675690u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, analysisrow, "HORIZON_END_DATE", PSErrorID.PlannerHorizonTooBig, null);
			}
			break;
		case TimeScaleClass.TimeScale.Quarters:
			if (hORIZON_START_DATE.Day != 1 || (hORIZON_START_DATE.Month - 1) % 3 != 0)
			{
				_context.Error.AddRowErrorTag(1836675691u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, analysisrow, "HORIZON_START_DATE", PSErrorID.PlannerHorizonStartDateDoesNotMatchTimeScale, null);
			}
			if (hORIZON_END_DATE.AddDays(1.0).Day != 1 || hORIZON_END_DATE.Month % 3 != 0)
			{
				_context.Error.AddRowErrorTag(1836675692u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, analysisrow, "HORIZON_END_DATE", PSErrorID.PlannerHorizonEndDateDoesNotMatchTimeScale, null);
			}
			if ((12 * (hORIZON_END_DATE.Year - hORIZON_START_DATE.Year) + (1 - hORIZON_START_DATE.Month) + hORIZON_END_DATE.Month) / 3 > 48)
			{
				_context.Error.AddRowErrorTag(1836675701u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, analysisrow, "HORIZON_END_DATE", PSErrorID.PlannerHorizonTooBig, null);
			}
			break;
		default:
			_context.Error.AddRowErrorTag(1919642979u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, analysisrow, "TIME_SCALE", PSErrorID.PlannerInvalidHorizonTimeScale, null);
			break;
		}
	}

	private void ValidateAnalysisProjectForPlanner(AnalysisDataSet.AnalysisProjectsRow anprojrow)
	{
		if (!anprojrow.IsORIGINAL_START_DATENull() || !anprojrow.IsORIGINAL_END_DATENull() || !anprojrow.IsSTART_DATENull() || !anprojrow.IsSNETNull() || !anprojrow.IsFNLTNull() || anprojrow.DURATION != 0 || anprojrow.LOCKED != 0)
		{
			_context.Error.AddRowErrorTag(1836675702u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, anprojrow, "", PSErrorID.PlannerFieldIsReadOnly);
		}
	}

	private void ValidateRoleGuid(Guid roleCfGuid)
	{
		CustomFieldDataSet customFieldDataSet = _context.Dal.CustomField.ReadCustomFieldsByEntityUid(new Guid(EntityCollection.Entities.ResourceEntity.UniqueId));
		CustomFieldDataSet.CustomFieldsRow customFieldsRow = customFieldDataSet.CustomFields.FindByMD_PROP_UID(roleCfGuid);
		if (customFieldsRow == null || customFieldsRow.IsMD_LOOKUP_TABLE_UIDNull() || customFieldsRow.IsMD_PROP_MAX_VALUESNull() || customFieldsRow.MD_PROP_MAX_VALUES != 1 || customFieldsRow.MD_PROP_TYPE_ENUM != 21)
		{
			_context.Error.AddGeneralErrorTag(1836675703u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "ROLE_CUSTOM_FIELD_UID", PSErrorID.PlannerInvalidCustomFieldUid, null);
		}
	}

	private void ValidateRBSValue(Guid rbsVal)
	{
		LookupTableDataSet lookupTableDataSet = _context.Dal.LookupTable.ReadLookupTablesSimpleByUids(_context.LCID, LookupTables.RBS_LT_UID);
		if (lookupTableDataSet.LookupTableTrees.FindByLT_STRUCT_UID(rbsVal) == null)
		{
			_context.Error.AddGeneralErrorTag(880227684u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "FILTER_RESOURCES_RBS_VAL", PSErrorID.PlannerInvalidRBSValueUid, null);
		}
	}

	private void ValidateProjDateUIDs(CustomFieldDataSet.CustomFieldsDataTable dtProjectCustomFields, Guid StartDateCFUid, Guid EndDateCFUid)
	{
		CustomFieldDataSet.CustomFieldsRow customFieldsRow = dtProjectCustomFields.FindByMD_PROP_UID(StartDateCFUid);
		if (customFieldsRow == null || customFieldsRow.MD_PROP_TYPE_ENUM != 4)
		{
			_context.Error.AddGeneralErrorTag(895902841u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "ALT_PROJ_START_DATE_CF_UID", PSErrorID.PlannerInvalidCustomFieldUid, null);
		}
		customFieldsRow = dtProjectCustomFields.FindByMD_PROP_UID(EndDateCFUid);
		if (customFieldsRow == null || customFieldsRow.MD_PROP_TYPE_ENUM != 4)
		{
			_context.Error.AddGeneralErrorTag(895902842u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "ALT_PROJ_END_DATE_CF_UID", PSErrorID.PlannerInvalidCustomFieldUid, null);
		}
	}

	private bool ValidatePlannerSolutionDataSet(PlannerSolutionDataSet ds, bool forAdd)
	{
		if (ds == null)
		{
			_context.Error.AddGeneralErrorTag(1836675704u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "solution", PSErrorID.GeneralParameterCannotBeNull);
			return false;
		}
		if (ds.Solutions == null || ds.SolutionResHired == null || ds.SolutionProjects == null || ds.SolutionProjectRequirementsByRole == null)
		{
			_context.Error.AddGeneralErrorTag(1836675705u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "solution", PSErrorID.GeneralDataTableCannotBeNull);
			return false;
		}
		try
		{
			ds.EnforceConstraints = true;
		}
		catch (ConstraintException)
		{
			_context.Error.AddGeneralErrorTag(1836675706u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "PlannerSolutionDataSet", PSErrorID.GeneralDatasetConstraints);
			return false;
		}
		ValidatePlannerSolution(ds, forAdd);
		ValidatePlannerReadOnlySolutionTables(ds);
		ValidatePlannerSolutionProjects(ds);
		return !_context.Error.HasErrors;
	}

	private void ValidatePlannerSolution(PlannerSolutionDataSet ds, bool forAdd)
	{
		if (ds.Solutions.GetChanges() == null)
		{
			return;
		}
		if (ds.Solutions.Rows.Count > 1)
		{
			_context.Error.AddGeneralErrorTag(1836675937u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Solution", forAdd ? PSErrorID.PlannerCannotCreateMultipleSolutions : PSErrorID.PlannerCannotUpdateMultipleSolutions, null);
			return;
		}
		if (ds.Solutions.Rows.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(1836675938u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Solution", PSErrorID.PlannerInvalidSolutionUid, null);
			return;
		}
		PlannerSolutionDataSet.SolutionsRow solutionsRow = ds.Solutions[0];
		AnalysisDataSet analysisDataSet = _context.Dal.Operational.Optimizer.ReadAnalysisAndSolutionList();
		AnalysisDataSet.AnalysisRow analysisRow = analysisDataSet.Analysis.FindByANALYSIS_UID(solutionsRow.ANALYSIS_UID);
		if (analysisRow == null)
		{
			_context.Error.AddGeneralErrorTag(1836675939u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Solution", PSErrorID.PlannerInvalidAnalysisUid, null);
			return;
		}
		if (analysisRow.ANALYSIS_TYPE == 0)
		{
			_context.Error.AddGeneralErrorTag(1836676197u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Solution", PSErrorID.PlannerInvalidAnalysisType, null);
		}
		if (_context.Error.HasErrors || solutionsRow.RowState == DataRowState.Unchanged)
		{
			return;
		}
		if (solutionsRow.RowState == DataRowState.Deleted)
		{
			_context.Error.AddGeneralErrorTag(1836676198u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Solution", PSErrorID.GeneralOnlyUpdatesAllowed, null);
			return;
		}
		if (forAdd && solutionsRow.RowState == DataRowState.Modified)
		{
			_context.Error.AddGeneralErrorTag(1836676199u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Solution", PSErrorID.GeneralOnlyInsertsAllowed, null);
			return;
		}
		AnalysisDataSet.AnalysisOptimizerSolutionsRow analysisOptimizerSolutionsRow = analysisDataSet.AnalysisOptimizerSolutions.FindBySOLUTION_UID(solutionsRow.OPTIMIZER_SOLUTION_UID);
		if (analysisOptimizerSolutionsRow == null)
		{
			_context.Error.AddGeneralErrorTag(1836676200u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Solution", PSErrorID.PlannerInvalidOptimizerSolutionUid, null);
			return;
		}
		solutionsRow.SOLUTION_NAME = solutionsRow.SOLUTION_NAME.Trim();
		if (!_context.Dal.Operational.Optimizer.CheckDuplicatePlannerSolutionName(solutionsRow.SOLUTION_NAME, solutionsRow.SOLUTION_UID))
		{
			_context.Error.AddRowErrorTag(1836676204u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, solutionsRow, "SOLUTION_NAME", PSErrorID.GeneralDuplicatedNames, solutionsRow.SOLUTION_NAME);
		}
		if (solutionsRow.SOLUTION_NAME.Length == 0)
		{
			_context.Error.AddRowErrorTag(1836676205u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, solutionsRow, "SOLUTION_NAME", PSErrorID.GeneralNameCannotBeBlank);
		}
		if (solutionsRow.SOLUTION_NAME.Length > 255)
		{
			_context.Error.AddRowErrorTag(1836676206u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, solutionsRow, "SOLUTION_NAME", PSErrorID.GeneralNameTooLong);
		}
		if (!Enum.IsDefined(typeof(Planner.ConstraintType), (int)solutionsRow.CONSTRAINT_TYPE))
		{
			_context.Error.AddRowErrorTag(1836676207u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, solutionsRow, "CONSTRAINT_TYPE", PSErrorID.PlannerInvalidConstraintType);
		}
		if (!Enum.IsDefined(typeof(Planner.PlannerHiringType), (int)solutionsRow.HIRING_TYPE))
		{
			_context.Error.AddRowErrorTag(1836676208u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, solutionsRow, "HIRING_TYPE", PSErrorID.PlannerInvalidHiringType);
		}
		if (solutionsRow.RATE_TABLE < Assignment.MIN_COST_RATETABLE || solutionsRow.RATE_TABLE > Assignment.MAX_COST_RATETABLE)
		{
			_context.Error.AddRowErrorTag(1836676209u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, solutionsRow, "RATE_TABLE", PSErrorID.PlannerInvalidRateTable);
		}
		if (solutionsRow.ALLOCATION_THRESHOLD < 0.0 || solutionsRow.ALLOCATION_THRESHOLD > 1.0)
		{
			_context.Error.AddRowErrorTag(1836676210u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, solutionsRow, "ALLOCATION_THRESHOLD", PSErrorID.PlannerInvalidAllocationThreshold);
		}
		if (solutionsRow.CONSTRAINT_VALUE < 0m || solutionsRow.CONSTRAINT_VALUE > ValidationConst.MaxProjectCost)
		{
			_context.Error.AddRowErrorTag(846619952u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, solutionsRow, "CONSTRAINT_VALUE", PSErrorID.PlannerInvalidConstraintValue);
		}
	}

	private Guid[] ValidatePlannerSolutionsForDelete(Guid[] solutionUIDs)
	{
		Guid[] array = new Guid[solutionUIDs.Length];
		using AnalysisDataSet analysisDataSet = _context.Dal.Operational.Optimizer.ReadAnalysisAndSolutionList();
		for (int i = 0; i < solutionUIDs.Length; i++)
		{
			if (analysisDataSet.AnalysisPlannerSolutions.FindBySOLUTION_UID(solutionUIDs[i]) == null)
			{
				_context.Error.AddGeneralErrorTag(1836676211u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Solution", PSErrorID.GeneralItemDoesNotExist);
				continue;
			}
			ref Guid reference = ref array[i];
			reference = analysisDataSet.AnalysisPlannerSolutions.FindBySOLUTION_UID(solutionUIDs[i]).ANALYSIS_UID;
		}
		return array;
	}

	private void ValidatePlannerReadOnlySolutionTables(PlannerSolutionDataSet ds)
	{
		if (ds.SolutionResHired.GetChanges() != null || ds.SolutionProjectRequirementsByRole.GetChanges() != null)
		{
			_context.Error.AddGeneralErrorTag(1836676212u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "solution", PSErrorID.PlannerTableIsReadOnly);
		}
	}

	private void ValidatePlannerSolutionProjects(PlannerSolutionDataSet solutionds)
	{
		Guid aNALYSIS_UID = solutionds.Solutions[0].ANALYSIS_UID;
		Guid oPTIMIZER_SOLUTION_UID = solutionds.Solutions[0].OPTIMIZER_SOLUTION_UID;
		bool oPT_ENF_SCHEDULING_CONS = solutionds.Solutions[0].OPT_ENF_SCHEDULING_CONS;
		OptimizerSolutionDataSet optimizerSolutionDataSet = _context.Dal.Operational.Optimizer.ReadSolutions(aNALYSIS_UID, oPTIMIZER_SOLUTION_UID.ToString(string.Empty, CultureInfo.InvariantCulture), withTemp: false, _context.LCID);
		AnalysisDataSet analysisDataSet = _context.Dal.Operational.Optimizer.ReadAnalysis(aNALYSIS_UID);
		DateTime hORIZON_START_DATE = analysisDataSet.Analysis[0].HORIZON_START_DATE;
		DateTime hORIZON_END_DATE = analysisDataSet.Analysis[0].HORIZON_END_DATE;
		short tIME_SCALE = analysisDataSet.Analysis[0].TIME_SCALE;
		DataRow[] array = optimizerSolutionDataSet.SolutionProjects.Select(string.Format(CultureInfo.InvariantCulture, "STATUS = {0}", new object[1] { 1 }));
		if (array.Length == 0 || array.Length != solutionds.SolutionProjects.Count)
		{
			_context.Error.AddGeneralErrorTag(1969973621u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "SolutionProjects", PSErrorID.PlannerInvalidProjectsSet, null);
		}
		if (oPT_ENF_SCHEDULING_CONS)
		{
			ValidatePlannerSolutionProjectsSchedulingDependencies(analysisDataSet, solutionds);
		}
		LookupTableMultiLangDataSet forcedLookupTableDataset = GetForcedLookupTableDataset(analysisDataSet.Analysis.FindByANALYSIS_UID(aNALYSIS_UID));
		ProjectDataSet.ProjectDataTable project = _context.Dal.Operational.Project.ReadProjectList().Project;
		foreach (PlannerSolutionDataSet.SolutionProjectsRow solutionProject in solutionds.SolutionProjects)
		{
			if (project.FindByPROJ_UID(solutionProject.PROJ_UID) == null && solutionProject.FORCE_STATUS != 1)
			{
				_context.Error.AddRowErrorTag(1681155126u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, solutionProject, "PROJ_UID", PSErrorID.OptimizerInvalidProjectUid);
			}
			if (solutionProject.RowState == DataRowState.Unchanged)
			{
				continue;
			}
			if (solutionProject.RowState == DataRowState.Modified || solutionProject.RowState == DataRowState.Deleted)
			{
				_context.Error.AddRowErrorTag(1836676213u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, solutionProject, "", PSErrorID.GeneralOnlyInsertsAllowed);
			}
			if (!solutionProject.IsSTATUSNull())
			{
				_context.Error.AddRowErrorTag(1836676214u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, solutionProject, "STATUS", PSErrorID.PlannerFieldIsReadOnly);
			}
			if (!solutionProject.IsRESOURCE_COSTNull())
			{
				_context.Error.AddRowErrorTag(1836676215u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, solutionProject, "RESOURCE_COST", PSErrorID.PlannerFieldIsReadOnly);
			}
			if (!solutionProject.IsRESOURCE_WORKNull())
			{
				_context.Error.AddRowErrorTag(1836676216u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, solutionProject, "RESOURCE_WORK", PSErrorID.PlannerFieldIsReadOnly);
			}
			OptimizerSolutionDataSet.SolutionProjectsRow solutionProjectsRow2 = optimizerSolutionDataSet.SolutionProjects.FindBySOLUTION_UIDPROJ_UID(oPTIMIZER_SOLUTION_UID, solutionProject.PROJ_UID);
			if (solutionProjectsRow2 == null)
			{
				_context.Error.AddRowErrorTag(1836676217u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, solutionProject, "PROJ_UID", PSErrorID.PlannerProjectNotInParentSolution);
			}
			else if (solutionProjectsRow2.STATUS == 0)
			{
				_context.Error.AddRowErrorTag(1836676218u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, solutionProject, "PROJ_UID", PSErrorID.PlannerProjectNotSelectedInParentSolution);
			}
			AnalysisDataSet.AnalysisProjectsRow analysisProjectsRow = analysisDataSet.AnalysisProjects.FindByANALYSIS_UIDPROJ_UID(aNALYSIS_UID, solutionProject.PROJ_UID);
			if (analysisProjectsRow == null)
			{
				_context.Error.AddRowErrorTag(1919642980u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, solutionProject, "PROJ_UID", PSErrorID.PlannerProjectNotInParentAnalysis);
				continue;
			}
			if (analysisProjectsRow.LOCKED == 0)
			{
				DateTime nEW_START_DATE = solutionProject.NEW_START_DATE;
				int dURATION = analysisProjectsRow.DURATION;
				if (nEW_START_DATE < hORIZON_START_DATE || !CheckProjectEndDateInsideHorizon(nEW_START_DATE, dURATION, tIME_SCALE, hORIZON_END_DATE))
				{
					_context.Error.AddRowErrorTag(1919642981u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, solutionProject, "NEW_START_DATE", PSErrorID.PlannerProjectBeyondHorizon);
				}
				if (nEW_START_DATE < ValidationConst.MinProjectDate || nEW_START_DATE > ValidationConst.MaxProjectDate)
				{
					_context.Error.AddRowErrorTag(846619953u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, solutionProject, "NEW_START_DATE", PSErrorID.PlannerInvalidProjectStartDate);
				}
			}
			if (!solutionProject.IsFNLTNull() && (solutionProject.FNLT < ValidationConst.MinProjectDate || solutionProject.FNLT > ValidationConst.MaxProjectDate))
			{
				_context.Error.AddRowErrorTag(846619954u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, solutionProject, "FNLT", PSErrorID.PlannerInvalidProjectFNLTDate);
			}
			if (!solutionProject.IsSNETNull() && (solutionProject.SNET < ValidationConst.MinProjectDate || solutionProject.SNET > ValidationConst.MaxProjectDate))
			{
				_context.Error.AddRowErrorTag(846619955u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, solutionProject, "SNET", PSErrorID.PlannerInvalidProjectSNETDate);
			}
			if (!solutionProject.IsFORCE_ALIAS_LT_STRUCT_UIDNull() && !ValidateForceStatusLtValues(solutionProject.FORCE_ALIAS_LT_STRUCT_UID, (Microsoft.Office.Project.Server.Library.Optimizer.ForceStatus)solutionProject.FORCE_STATUS, analysisDataSet.Analysis.FindByANALYSIS_UID(aNALYSIS_UID), forcedLookupTableDataset))
			{
				_context.Error.AddRowErrorTag(962950256u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, solutionProject, "FORCE_ALIAS_LT_STRUCT_UID", PSErrorID.PlannerInvalidForceLookupTableValue);
			}
		}
	}

	private void ValidatePlannerReadOnlyAnalysisTables(AnalysisDataSet ds)
	{
		if (ds.AnalysisPlannerSolutions.GetChanges() != null || ds.AnalysisRoleRates.GetChanges() != null || ds.AnalysisProjectRequirementsByRole.GetChanges(DataRowState.Added | DataRowState.Modified) != null || ds.AnalysisRemainingCapacityByRole.GetChanges() != null)
		{
			_context.Error.AddGeneralErrorTag(1836676449u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Analysis", PSErrorID.PlannerTableIsReadOnly, null);
		}
	}

	private void ValidatePlannerSolutionProjectsSchedulingDependencies(AnalysisDataSet analysisds, PlannerSolutionDataSet solutionds)
	{
		OptimizerDependencyDataSet optimizerDependencyDataSet = new OptimizerDependencyDataSet();
		Guid aNALYSIS_UID = analysisds.Analysis[0].ANALYSIS_UID;
		Guid sOLUTION_UID = solutionds.Solutions[0].SOLUTION_UID;
		short tIME_SCALE = analysisds.Analysis[0].TIME_SCALE;
		Filter filter = new Filter();
		filter.FilterTableName = optimizerDependencyDataSet.OptimizerDependencies.TableName;
		filter.Fields.Add(new Filter.Field(optimizerDependencyDataSet.OptimizerDependencies.TableName, "DEPENDENCY_UID"));
		filter.Fields.Add(new Filter.Field(optimizerDependencyDataSet.OptimizerDependencyDetails.TableName, "DEPENDENCY_UID"));
		filter.Fields.Add(new Filter.Field(optimizerDependencyDataSet.OptimizerDependencyDetails.TableName, "PROJ_UID"));
		filter.Fields.Add(new Filter.Field(optimizerDependencyDataSet.OptimizerDependencyDetails.TableName, optimizerDependencyDataSet.OptimizerDependencyDetails.POSITIONColumn.ColumnName));
		filter.Criteria = new Filter.LogicalOperator(Filter.LogicalOperationType.And, new Filter.FieldOperator(Filter.FieldOperationType.Equal, "DEPENDENCY_TYPE", Microsoft.Office.Project.Server.Library.Optimizer.DependencyTypes.FinishToStart));
		Dictionary<string, string> dictionary = new Dictionary<string, string>(2);
		dictionary.Add(optimizerDependencyDataSet.OptimizerDependencies.TableName, "MSP_OPTIMIZER_DEPENDENCIES_VIEW");
		dictionary.Add(optimizerDependencyDataSet.OptimizerDependencyDetails.TableName, "MSP_OPTIMIZER_DEPENDENCY_DETAILS_VIEW");
		DataStoreEnum store = DataStoreEnum.PublishedStore;
		FilterDal.JoinClause joinClause = new FilterDal.JoinClause(FilterDal.JoinType.Inner, FilterDal.SqlObjectReference.GetInstance(store, optimizerDependencyDataSet.OptimizerDependencyDetails.TableName, _context.Dal), "DEPENDENCY_UID", FilterDal.SqlObjectReference.GetInstance(store, optimizerDependencyDataSet.OptimizerDependencies.TableName, _context.Dal));
		_context.Error.SendTraceTag(947350646u, ULSCat.msoulscat_PS_ProjectCalendars, ULSTraceLevel.Verbose, "Start FilterDal.FillDataSet for ValidatePlannerSolutionProjectsSchedulingDependencies");
		using (FilterDal.QueryState queryState = new FilterDal.QueryState(store, optimizerDependencyDataSet, filter, null, dictionary, new FilterDal.JoinClause[1] { joinClause }, _context.EncodedClaims, _context.ResId, _context.Dal))
		{
			FilterDal filterDal = new FilterDal(_context.Dal, store);
			filterDal.FillDataSet(queryState);
		}
		foreach (OptimizerDependencyDataSet.OptimizerDependenciesRow optimizerDependency in optimizerDependencyDataSet.OptimizerDependencies)
		{
			DataRow[] array = optimizerDependencyDataSet.OptimizerDependencyDetails.Select(string.Format(CultureInfo.InvariantCulture, "DEPENDENCY_UID = '{0}' AND POSITION = {1}", new object[2] { optimizerDependency.DEPENDENCY_UID, 0 }));
			if (array == null || array.Length == 0)
			{
				continue;
			}
			OptimizerDependencyDataSet.OptimizerDependencyDetailsRow optimizerDependencyDetailsRow = array[0] as OptimizerDependencyDataSet.OptimizerDependencyDetailsRow;
			DateTime nEW_START_DATE = solutionds.SolutionProjects.FindBySOLUTION_UIDPROJ_UID(sOLUTION_UID, optimizerDependencyDetailsRow.PROJ_UID).NEW_START_DATE;
			int dURATION = analysisds.AnalysisProjects.FindByANALYSIS_UIDPROJ_UID(aNALYSIS_UID, optimizerDependencyDetailsRow.PROJ_UID).DURATION;
			DateTime endDateForTimeScale = GetEndDateForTimeScale(nEW_START_DATE, dURATION, (TimeScaleClass.TimeScale)tIME_SCALE);
			DataRow[] array2 = optimizerDependencyDataSet.OptimizerDependencyDetails.Select(string.Format(CultureInfo.InvariantCulture, "DEPENDENCY_UID = '{0}' AND POSITION = {1}", new object[2] { optimizerDependency.DEPENDENCY_UID, 1 })) as OptimizerDependencyDataSet.OptimizerDependencyDetailsRow[];
			if (array2 == null || array2.Length == 0)
			{
				continue;
			}
			DataRow[] array3 = array2;
			for (int i = 0; i < array3.Length; i++)
			{
				OptimizerDependencyDataSet.OptimizerDependencyDetailsRow optimizerDependencyDetailsRow2 = (OptimizerDependencyDataSet.OptimizerDependencyDetailsRow)array3[i];
				PlannerSolutionDataSet.SolutionProjectsRow solutionProjectsRow = solutionds.SolutionProjects.FindBySOLUTION_UIDPROJ_UID(sOLUTION_UID, optimizerDependencyDetailsRow2.PROJ_UID);
				DateTime nEW_START_DATE2 = solutionProjectsRow.NEW_START_DATE;
				if (nEW_START_DATE2 < endDateForTimeScale)
				{
					_context.Error.AddRowErrorTag(1969973867u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, solutionProjectsRow, "NEW_START_DATE", PSErrorID.PlannerProjectEndDateViolatesDependency, null);
				}
			}
		}
	}

	internal bool HandleDeletePlannerSolution(Guid solutionUid)
	{
		_context.Dal.BeginTransaction();
		try
		{
			_context.Dal.Operational.Optimizer.DeletePlannerSolution(solutionUid);
			_context.Dal.CommitTransaction();
		}
		catch
		{
			_context.Dal.RollbackTransaction();
			_context.Error.AddGeneralErrorTag(825386553u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Solutions", PSErrorID.PlannerCannotDeleteSolution, null);
			throw;
		}
		return true;
	}

	private void SetupSolutionDataSet(PlannerSolutionDataSet ds)
	{
		Guid resId = _context.ResId;
		foreach (PlannerSolutionDataSet.SolutionsRow row in ds.Solutions.Rows)
		{
			if (row.RowState != DataRowState.Deleted && row.RowState != DataRowState.Unchanged)
			{
				if (row.RowState == DataRowState.Added)
				{
					Guid cREATED_BY_RES_UID = (row.LAST_UPDATED_BY_RES_UID = resId);
					row.CREATED_BY_RES_UID = cREATED_BY_RES_UID;
				}
				else if (row.RowState == DataRowState.Modified)
				{
					row.LAST_UPDATED_BY_RES_UID = resId;
				}
			}
		}
	}

	internal int DateToIdx(DateTime date)
	{
		if (date < dtStart || iTimeScale == 0)
		{
			return 0;
		}
		if (date > dtEnd)
		{
			return ((dtEnd.Year - dtStart.Year) * 12 + dtEnd.Month - dtStart.Month) / iTimeScale;
		}
		return ((date.Year - dtStart.Year) * 12 + date.Month - dtStart.Month) / iTimeScale;
	}

	internal DateTime IdxToDate(int iDate)
	{
		DateTime dateTime = dtStart.AddMonths(iDate * iTimeScale);
		if (dateTime > dtEnd)
		{
			return dtEnd;
		}
		return dateTime;
	}

	internal bool HandleCreatePlannerSolution(PlannerSolutionDataSet plannerSolutionDS, out Guid newSolutionUid, out bool bErrorIsFinal)
	{
		_context.Error.SendTraceTag(17884314u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Verbose, "Entering HandleCreatePlannerSolution");
		newSolutionUid = Guid.Empty;
		bErrorIsFinal = false;
		try
		{
			ValidatePlannerSolutionDataSet(plannerSolutionDS, forAdd: true);
			if (_context.Error.HasErrors)
			{
				bErrorIsFinal = true;
				return false;
			}
			PlannerSolutionDataSet plannerSolutionDataSet = plannerSolutionDS.Copy() as PlannerSolutionDataSet;
			SetupSolutionDataSet(plannerSolutionDataSet);
			Guid aNALYSIS_UID = plannerSolutionDataSet.Solutions[0].ANALYSIS_UID;
			Guid sOLUTION_UID = plannerSolutionDataSet.Solutions[0].SOLUTION_UID;
			int rATE_TABLE = plannerSolutionDataSet.Solutions[0].RATE_TABLE;
			AnalysisDataSet analysisDataSet = _context.Dal.Operational.Optimizer.ReadAnalysis(aNALYSIS_UID);
			dtStart = analysisDataSet.Analysis[0].HORIZON_START_DATE;
			dtEnd = analysisDataSet.Analysis[0].HORIZON_END_DATE;
			Guid rOLE_CUSTOM_FIELD_UID = analysisDataSet.Analysis[0].ROLE_CUSTOM_FIELD_UID;
			TimeScaleClass.TimeScale tIME_SCALE = (TimeScaleClass.TimeScale)analysisDataSet.Analysis[0].TIME_SCALE;
			if (tIME_SCALE == TimeScaleClass.TimeScale.Months)
			{
				iTimeScale = 1;
			}
			else
			{
				iTimeScale = 3;
			}
			GreedyResourceAllocator greedyResourceAllocator = new GreedyResourceAllocator();
			greedyResourceAllocator.UseDependencies = plannerSolutionDataSet.Solutions[0].OPT_ENF_PROJ_DEP;
			greedyResourceAllocator.AllocThreshold = plannerSolutionDataSet.Solutions[0].ALLOCATION_THRESHOLD;
			_context.Error.SendTraceTag(17884315u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Medium, "Use Dependencies: {0}", greedyResourceAllocator.UseDependencies);
			Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>(analysisDataSet.AnalysisProjects.Count);
			foreach (AnalysisDataSet.AnalysisProjectsRow analysisProject in analysisDataSet.AnalysisProjects)
			{
				PlannerSolutionDataSet.SolutionProjectsRow solutionProjectsRow = plannerSolutionDataSet.SolutionProjects.FindBySOLUTION_UIDPROJ_UID(sOLUTION_UID, analysisProject.PROJ_UID);
				if (solutionProjectsRow != null)
				{
					greedyResourceAllocator.Projects.Add(new ProjectData(analysisProject.PROJ_UID, DateToIdx(solutionProjectsRow.NEW_START_DATE), analysisProject.DURATION, analysisProject.PRIORITY, (ProjectData.ForceStatus)solutionProjectsRow.FORCE_STATUS));
					solutionProjectsRow.RESOURCE_WORK = 0.0m;
					solutionProjectsRow.RESOURCE_COST = 0.0m;
					solutionProjectsRow.STATUS = 0;
					dictionary.Add(analysisProject.PROJ_UID, DateToIdx(solutionProjectsRow.NEW_START_DATE) - DateToIdx(analysisProject.START_DATE));
				}
			}
			OptimizerDependencyDataSet optimizerDependencyDataSet = _context.Dal.Operational.Optimizer.ReadDependenciesList();
			foreach (OptimizerDependencyDataSet.OptimizerDependenciesRow optimizerDependency in optimizerDependencyDataSet.OptimizerDependencies)
			{
				OptimizerDependencyDataSet optimizerDependencyDataSet2 = _context.Dal.Operational.Optimizer.ReadDependency(optimizerDependency.DEPENDENCY_UID);
				List<Guid> list = new List<Guid>(optimizerDependencyDataSet2.OptimizerDependencyDetails.Count);
				foreach (OptimizerDependencyDataSet.OptimizerDependencyDetailsRow optimizerDependencyDetail in optimizerDependencyDataSet2.OptimizerDependencyDetails)
				{
					list.Add(optimizerDependencyDetail.PROJ_UID);
				}
				greedyResourceAllocator.AddDependency((BaseResourceAllocator.ProjectsDependencyType)optimizerDependency.DEPENDENCY_TYPE, list);
			}
			foreach (AnalysisDataSet.AnalysisRoleRatesRow analysisRoleRate in analysisDataSet.AnalysisRoleRates)
			{
				if (analysisRoleRate.RATE_TABLE == rATE_TABLE)
				{
					greedyResourceAllocator.Roles.Add(analysisRoleRate.LT_STRUCT_UID, analysisRoleRate.STANDARD_RATE);
				}
			}
			foreach (AnalysisDataSet.AnalysisRemainingCapacityByRoleRow item in analysisDataSet.AnalysisRemainingCapacityByRole)
			{
				if (!greedyResourceAllocator.Roles.ContainsKey(item.LT_STRUCT_UID))
				{
					greedyResourceAllocator.Roles.Add(item.LT_STRUCT_UID, 0.0);
				}
				greedyResourceAllocator.Capacities.Add(new RoleTimeKey(item.LT_STRUCT_UID, DateToIdx(item.START_DATE)), (double)item.REM_CAPACITY / 600.0);
			}
			foreach (AnalysisDataSet.AnalysisProjectRequirementsByRoleRow item2 in analysisDataSet.AnalysisProjectRequirementsByRole)
			{
				if (dictionary.ContainsKey(item2.PROJ_UID))
				{
					RoleTimeKey key = new RoleTimeKey(item2.LT_STRUCT_UID, DateToIdx(item2.START_DATE) + dictionary[item2.PROJ_UID]);
					if (!greedyResourceAllocator.Capacities.ContainsKey(key))
					{
						greedyResourceAllocator.Capacities.Add(key, 0.0);
					}
					greedyResourceAllocator.Requirements.Add(new ProjRoleTimeKey(item2.PROJ_UID, item2.LT_STRUCT_UID, DateToIdx(item2.START_DATE) + dictionary[item2.PROJ_UID]), (double)item2.PROJECT_REQUIREMENT / 600.0);
				}
			}
			InitCalendarData();
			DateTime nextStartDateForTimeScale = dtStart;
			while (nextStartDateForTimeScale < dtEnd)
			{
				greedyResourceAllocator.WorkTime.Add(DateToIdx(nextStartDateForTimeScale), (double)GetWorkTimeBetween(nextStartDateForTimeScale, GetNextStartDateForTimeScale(nextStartDateForTimeScale, tIME_SCALE)) / 600.0);
				nextStartDateForTimeScale = GetNextStartDateForTimeScale(nextStartDateForTimeScale, tIME_SCALE);
			}
			greedyResourceAllocator.defaultWorkTime = GetDefaultWorkTime(tIME_SCALE);
			greedyResourceAllocator.HireExternal = plannerSolutionDataSet.Solutions[0].HIRING_TYPE == 1;
			greedyResourceAllocator.BudgetType = ((plannerSolutionDataSet.Solutions[0].CONSTRAINT_TYPE != 1) ? BaseResourceAllocator.BudgetMethod.Dollars : BaseResourceAllocator.BudgetMethod.FTE);
			try
			{
				double num = (double)plannerSolutionDataSet.Solutions[0].CONSTRAINT_VALUE;
				if (num > (double)ValidationConst.MaxProjectCost)
				{
					throw new OverflowException();
				}
				greedyResourceAllocator.Compute(num, out var usedBudget, out var _, out var _);
				switch (greedyResourceAllocator.Status)
				{
				case BaseResourceAllocator.SolutionStatus.Unfeasible:
					_context.Error.AddGeneralErrorTag(1836676450u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "analysis", PSErrorID.PlannerResourceAllocationInfeasibleSolution, usedBudget);
					bErrorIsFinal = true;
					return false;
				case BaseResourceAllocator.SolutionStatus.InternalError:
					_context.Error.AddGeneralErrorTag(1836676451u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "analysis", PSErrorID.PlannerResourceAllocationInternalError);
					bErrorIsFinal = true;
					return false;
				default:
				{
					if (greedyResourceAllocator.Value > (double)ValidationConst.MaxProjectCost)
					{
						throw new OverflowException();
					}
					foreach (PlannerSolutionDataSet.SolutionProjectsRow solutionProject in plannerSolutionDataSet.SolutionProjects)
					{
						if (greedyResourceAllocator.ProjDecisions.ContainsKey(solutionProject.PROJ_UID))
						{
							BaseResourceAllocator.DecisionStatus decisionStatus = greedyResourceAllocator.ProjDecisions[solutionProject.PROJ_UID];
							solutionProject.STATUS = (byte)((decisionStatus == BaseResourceAllocator.DecisionStatus.ForceIn || decisionStatus == BaseResourceAllocator.DecisionStatus.In) ? 1 : 0);
						}
					}
					foreach (KeyValuePair<ProjRoleTimeKey, double> roleAllocation in greedyResourceAllocator.RoleAllocations)
					{
						if (roleAllocation.Value > ValidationConst.MaxProjectWork)
						{
							throw new OverflowException();
						}
						plannerSolutionDataSet.SolutionProjectRequirementsByRole.AddSolutionProjectRequirementsByRoleRow(plannerSolutionDataSet.Solutions[0], roleAllocation.Key.projectUID, rOLE_CUSTOM_FIELD_UID, roleAllocation.Key.roleUID, IdxToDate(roleAllocation.Key.timeframe), System.Convert.ToDecimal(roleAllocation.Value), PSUtility.NewSequentialUid(), string.Empty, string.Empty);
					}
					PlannerSolutionDataSet.SolutionProjectsRow solutionProjectsRow3 = null;
					foreach (ProjRoleHireData item3 in greedyResourceAllocator.RoleHire)
					{
						if (solutionProjectsRow3 == null || solutionProjectsRow3.PROJ_UID != item3.projectUID)
						{
							solutionProjectsRow3 = plannerSolutionDataSet.SolutionProjects.FindBySOLUTION_UIDPROJ_UID(sOLUTION_UID, item3.projectUID);
							if (solutionProjectsRow3 == null)
							{
								continue;
							}
						}
						decimal num2 = System.Convert.ToDecimal(item3.work);
						solutionProjectsRow3.RESOURCE_WORK += num2 * 600m;
						if ((double)solutionProjectsRow3.RESOURCE_WORK > ValidationConst.MaxProjectWork)
						{
							throw new OverflowException();
						}
						decimal num3 = System.Convert.ToDecimal(item3.cost);
						solutionProjectsRow3.RESOURCE_COST += num3;
						if (solutionProjectsRow3.RESOURCE_COST > ValidationConst.MaxProjectCost)
						{
							throw new OverflowException();
						}
						plannerSolutionDataSet.SolutionResHired.AddSolutionResHiredRow(plannerSolutionDataSet.Solutions[0], item3.roleUID, rOLE_CUSTOM_FIELD_UID, item3.projectUID, IdxToDate(item3.start), item3.duration, num3, num2, PSUtility.NewSequentialUid(), string.Empty, string.Empty);
					}
					break;
				}
				}
			}
			catch (OverflowException ex)
			{
				_context.Error.AddGeneralErrorTag(846619956u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Planner solution", PSErrorID.PlannerDecimalOverflowError, null);
				_context.Error.SendTraceTag(846619957u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Medium, "HandleCreatePlannerSolution error: {0}", ex);
				return false;
			}
			_context.Dal.Operational.Optimizer.UpdatePlannerSolutionViaADONET(plannerSolutionDataSet);
			newSolutionUid = plannerSolutionDataSet.Solutions[0].SOLUTION_UID;
			_context.Error.SendTraceTag(17884316u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Verbose, "Leaving HandleCreatePlannerSolution");
			return true;
		}
		catch
		{
			_context.Error.AddGeneralErrorTag(825386593u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Planner solution", PSErrorID.PlannerCannotCreateSolution, null);
			throw;
		}
	}

	internal bool HandleCreateTemporaryPlannerSolution(PlannerSolutionDataSet plannerSolutionDataSet, out bool bErrorIsFinal)
	{
		bErrorIsFinal = false;
		Guid empty = Guid.Empty;
		Guid newSolutionUid = Guid.Empty;
		string sOLUTION_NAME = plannerSolutionDataSet.Solutions[0].SOLUTION_NAME;
		Guid oPTIMIZER_SOLUTION_UID = plannerSolutionDataSet.Solutions[0].OPTIMIZER_SOLUTION_UID;
		if (!HandleCreatePlannerSolution(plannerSolutionDataSet, out newSolutionUid, out bErrorIsFinal))
		{
			return false;
		}
		empty = _context.Dal.Operational.Optimizer.GetTemporaryPlannerSolutionUid(oPTIMIZER_SOLUTION_UID, _context.ResId);
		_context.Dal.BeginTransaction();
		try
		{
			if (!empty.Equals(Guid.Empty) && !HandleDeletePlannerSolution(empty))
			{
				throw new Exception("Could not delete temporary solution");
			}
			_context.Dal.Operational.Optimizer.UpdatePlannerSolutionProperties(newSolutionUid, sOLUTION_NAME, isTemporary: true);
			_context.Dal.CommitTransaction();
			return true;
		}
		catch
		{
			_context.Dal.RollbackTransaction();
			_context.Error.AddGeneralErrorTag(825386594u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Planner solution", PSErrorID.PlannerCannotCreateSolution, null);
			throw;
		}
	}

	private PlannerSolutionDataSet CreatePlannerSolutionDataSet(Guid analysisUid, Guid optimizerSolutionUid, Guid oldSolutionUid, string[] solutionOptions, string solutionGridChangesJson, string[] costPerRoleValues, out Guid SolutionUid, out bool CreateBaseline)
	{
		PlannerSolutionDataSet plannerSolutionDataSet = new PlannerSolutionDataSet();
		SolutionUid = PSUtility.NewSequentialUid();
		bool flag = false;
		bool flag2 = false;
		byte b = 0;
		byte b2 = 1;
		int num = 0;
		double num2 = 100.0;
		CreateBaseline = false;
		string empty = string.Empty;
		try
		{
			flag = solutionOptions[0].Length != 0 && System.Convert.ToBoolean(solutionOptions[0], CultureInfo.InvariantCulture);
			flag2 = solutionOptions[1].Length != 0 && System.Convert.ToBoolean(solutionOptions[1], CultureInfo.InvariantCulture);
			b = (byte)((solutionOptions[2].Length != 0) ? System.Convert.ToByte(solutionOptions[2], CultureInfo.InvariantCulture) : 0);
			b2 = (byte)((solutionOptions[3].Length != 0) ? System.Convert.ToByte(solutionOptions[3], CultureInfo.InvariantCulture) : 0);
			num = ((solutionOptions[4].Length != 0) ? System.Convert.ToInt32(solutionOptions[4], CultureInfo.InvariantCulture) : 0);
			num2 = ((solutionOptions[5].Length == 0) ? 1.0 : (System.Convert.ToDouble(solutionOptions[5], CultureInfo.InvariantCulture) / 100.0));
			CreateBaseline = solutionOptions[6].Length != 0 && System.Convert.ToBoolean(solutionOptions[6], CultureInfo.InvariantCulture);
			empty = solutionOptions[7];
		}
		catch (InvalidCastException)
		{
			_context.Error.AddGeneralErrorTag(1969973868u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "CreatePlannerSolutionDataSet", PSErrorID.PlannerInvalidInputData, null);
			return plannerSolutionDataSet;
		}
		catch (IndexOutOfRangeException)
		{
			_context.Error.AddGeneralErrorTag(1969973869u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "CreatePlannerSolutionDataSet", PSErrorID.PlannerInvalidInputData, null);
			return plannerSolutionDataSet;
		}
		PlannerSolutionDataSet.SolutionsRow solutionsRow = plannerSolutionDataSet.Solutions.NewSolutionsRow();
		solutionsRow.SOLUTION_UID = SolutionUid;
		solutionsRow.OPTIMIZER_SOLUTION_UID = optimizerSolutionUid;
		solutionsRow.ANALYSIS_UID = analysisUid;
		solutionsRow.SOLUTION_NAME = (CreateBaseline ? empty : SolutionUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		solutionsRow.CONSTRAINT_TYPE = b;
		try
		{
			TextConverter textConverter = new TextConverter(_context);
			textConverter.SetCurrency(new Admin(_context).GetServerCurrency());
			textConverter.Cost.MultiplierEnabled = false;
			solutionsRow.CONSTRAINT_VALUE = (decimal)(CreateBaseline ? 0.0 : ((b == 0) ? textConverter.Cost.Parse(costPerRoleValues[0]) : textConverter.Number.Parse(costPerRoleValues[0])));
			if (solutionsRow.CONSTRAINT_VALUE > ValidationConst.MaxProjectCost)
			{
				throw new OverflowException();
			}
		}
		catch (FormatException)
		{
			_context.Error.AddGeneralErrorTag(963996208u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "CreatePlannerSolutionDataSet", PSErrorID.PlannerInvalidInputData, null);
			return plannerSolutionDataSet;
		}
		catch (OverflowException)
		{
			_context.Error.AddGeneralErrorTag(825571449u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "CreatePlannerSolutionDataSet", PSErrorID.PlannerInvalidInputData, null);
			return plannerSolutionDataSet;
		}
		solutionsRow.HIRING_TYPE = b2;
		solutionsRow.OPT_ENF_SCHEDULING_CONS = flag;
		solutionsRow.OPT_ENF_PROJ_DEP = flag2;
		solutionsRow.RATE_TABLE = (byte)num;
		solutionsRow.ALLOCATION_THRESHOLD = num2;
		plannerSolutionDataSet.Solutions.AddSolutionsRow(solutionsRow);
		AnalysisDataSet analysisDataSet = _context.Dal.Operational.Optimizer.ReadAnalysis(analysisUid);
		if (analysisDataSet == null || analysisDataSet.Analysis.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(1969973870u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "CreatePlannerSolutionDataSet", PSErrorID.PlannerCannotCreateSolution, null);
			return plannerSolutionDataSet;
		}
		if (CreateBaseline)
		{
			short tIME_SCALE = analysisDataSet.Analysis[0].TIME_SCALE;
			DataRow[] array = analysisDataSet.AnalysisPlannerSolutions.Select(string.Format(CultureInfo.InvariantCulture, "SOLUTION_UID = '{0}'", new object[1] { SolutionUid.ToString(string.Empty, CultureInfo.InvariantCulture) }));
			if (array.Length > 0)
			{
				_context.Error.AddGeneralErrorTag(1969973871u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "CreatePlannerSolutionDataSet", PSErrorID.PlannerCannotCreateSolution, null);
				return plannerSolutionDataSet;
			}
			OptimizerSolutionDataSet optimizerSolutionDataSet = _context.Dal.Operational.Optimizer.ReadSolutions(Guid.Empty, optimizerSolutionUid.ToString(string.Empty, CultureInfo.InvariantCulture), withTemp: false, _context.LCID);
			foreach (OptimizerSolutionDataSet.SolutionProjectsRow solutionProject in optimizerSolutionDataSet.SolutionProjects)
			{
				if (solutionProject.STATUS != 0)
				{
					PlannerSolutionDataSet.SolutionProjectsRow solutionProjectsRow2 = plannerSolutionDataSet.SolutionProjects.NewSolutionProjectsRow();
					solutionProjectsRow2.SOLUTION_UID = SolutionUid;
					solutionProjectsRow2.PROJ_UID = solutionProject.PROJ_UID;
					AnalysisDataSet.AnalysisProjectsRow analysisProjectsRow = analysisDataSet.AnalysisProjects.FindByANALYSIS_UIDPROJ_UID(analysisUid, solutionProject.PROJ_UID);
					if (analysisProjectsRow == null || analysisProjectsRow.IsORIGINAL_START_DATENull())
					{
						_context.Error.AddGeneralErrorTag(1969973872u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "CreatePlannerSolutionDataSet", PSErrorID.PlannerCannotCreateSolution, null);
						break;
					}
					solutionProjectsRow2.NEW_START_DATE = SnapStartDateToTimeScale(analysisProjectsRow.ORIGINAL_START_DATE, tIME_SCALE);
					solutionProjectsRow2.FORCE_STATUS = 2;
					plannerSolutionDataSet.SolutionProjects.AddSolutionProjectsRow(solutionProjectsRow2);
				}
			}
		}
		else
		{
			CreatePlannerSolutionTable(plannerSolutionDataSet, analysisDataSet, oldSolutionUid, SolutionUid, solutionGridChangesJson);
		}
		return plannerSolutionDataSet;
	}

	private void CreatePlannerSolutionTable(PlannerSolutionDataSet pds, AnalysisDataSet analysisds, Guid solutionUid, Guid newSolutionUid, string solutionGridChangesJson)
	{
		LookupTableMultiLangDataSet ltDS = GetForcedLookupTableDataset(analysisds.Analysis[0]);
		PlannerSolutionDataSet plannerSolutionDataSet = _context.Dal.Operational.Optimizer.ReadPlannerSolution(solutionUid, _context.LCID);
		foreach (PlannerSolutionDataSet.SolutionProjectsRow solutionProject in plannerSolutionDataSet.SolutionProjects)
		{
			PlannerSolutionDataSet.SolutionProjectsRow solutionProjectsRow2 = pds.SolutionProjects.NewSolutionProjectsRow();
			solutionProjectsRow2.SOLUTION_UID = newSolutionUid;
			solutionProjectsRow2.PROJ_UID = solutionProject.PROJ_UID;
			solutionProjectsRow2.NEW_START_DATE = solutionProject.NEW_START_DATE;
			solutionProjectsRow2.FORCE_STATUS = solutionProject.FORCE_STATUS;
			if (!solutionProject.IsFORCE_ALIAS_LT_STRUCT_UIDNull())
			{
				solutionProjectsRow2.FORCE_ALIAS_LT_STRUCT_UID = GetForcedLtStructUid(solutionProject, ltDS, analysisds.Analysis[0], _context);
			}
			pds.SolutionProjects.AddSolutionProjectsRow(solutionProjectsRow2);
		}
		NormalizedGridChangeList normalizedGridChangeList = new NormalizedGridChangeList(_context, ViewConstants.ViewType.ANALYSIS, new TextConverter(_context));
		normalizedGridChangeList.PopulateFromJson(solutionGridChangesJson);
		normalizedGridChangeList.Apply(delegate(Change change)
		{
			change.Updates.Where((Update update) => (int)update.Type == 2).OfType<PropUpdate>().Apply(delegate(PropUpdate update)
			{
				PlannerSolutionDataSet.SolutionProjectsRow solutionProjectsRow3 = pds.SolutionProjects.FindBySOLUTION_UIDPROJ_UID(newSolutionUid, (Guid)((Update)update).RecordKey);
				if (solutionProjectsRow3 != null && update.NewProp.HasDataValue)
				{
					if (update.FieldKey == Microsoft.Office.Project.Server.Library.Optimizer.ForcedStatusColumnName)
					{
						Guid guid = new Guid((string)update.NewProp.DataValue);
						if (guid != Guid.Empty)
						{
							bool useLT = false;
							solutionProjectsRow3.FORCE_STATUS = (byte)GetForcedStatus(guid, ltDS, analysisds.Analysis[0], out useLT);
							if (useLT)
							{
								solutionProjectsRow3.FORCE_ALIAS_LT_STRUCT_UID = guid;
							}
							else
							{
								solutionProjectsRow3.SetFORCE_ALIAS_LT_STRUCT_UIDNull();
							}
						}
					}
					else if (update.FieldKey == "TASK_START_DATE")
					{
						solutionProjectsRow3.NEW_START_DATE = (DateTime)update.NewProp.DataValue;
					}
				}
			});
		});
	}

	private void HandlePlannerDataChanged(AnalysisDataSet ds, bool projectListChanged, bool plannerDataChanged, bool projectDatesCFChanged, bool forceRefreshPlannerData)
	{
		if (ds.Analysis[0].ANALYSIS_TYPE == 0 || (!projectListChanged && !plannerDataChanged && !forceRefreshPlannerData))
		{
			return;
		}
		bool flag = ds.Analysis[0].RowState == DataRowState.Added;
		bool flag2 = ds.Analysis[0].RowState == DataRowState.Added || !ds.Analysis[0].HasVersion(DataRowVersion.Original) || ds.Analysis[0].ANALYSIS_TYPE != (int)ds.Analysis[0]["ANALYSIS_TYPE", DataRowVersion.Original];
		bool flag3 = flag || !ds.Analysis[0].ROLE_CUSTOM_FIELD_UID.Equals(ds.Analysis[0][ds.Analysis.ROLE_CUSTOM_FIELD_UIDColumn.ColumnName, DataRowVersion.Original]);
		short tIME_SCALE = ds.Analysis[0].TIME_SCALE;
		bool includeProposedBookings = ds.Analysis[0].BOOKING_TYPE == 1;
		DateTime hORIZON_START_DATE = ds.Analysis[0].HORIZON_START_DATE;
		DateTime hORIZON_END_DATE = ds.Analysis[0].HORIZON_END_DATE;
		if (!flag)
		{
			foreach (AnalysisDataSet.AnalysisProjectRequirementsByRoleRow row in ds.AnalysisProjectRequirementsByRole.Rows)
			{
				row.Delete();
			}
			foreach (AnalysisDataSet.AnalysisRemainingCapacityByRoleRow row2 in ds.AnalysisRemainingCapacityByRole.Rows)
			{
				row2.Delete();
			}
			if (flag3)
			{
				foreach (AnalysisDataSet.AnalysisRoleRatesRow row3 in ds.AnalysisRoleRates.Rows)
				{
					row3.Delete();
				}
			}
		}
		if (projectListChanged || flag2 || projectDatesCFChanged || forceRefreshPlannerData)
		{
			AnalysisDataSet.AnalysisProjectsDataTable analysisProjectsDataTable = ((!flag2 && !forceRefreshPlannerData) ? (ds.AnalysisProjects.GetChanges(DataRowState.Added) as AnalysisDataSet.AnalysisProjectsDataTable) : ds.AnalysisProjects);
			List<Guid> list = new List<Guid>();
			if (analysisProjectsDataTable != null)
			{
				foreach (AnalysisDataSet.AnalysisProjectsRow row4 in analysisProjectsDataTable.Rows)
				{
					if (row4.RowState != DataRowState.Deleted)
					{
						list.Add(row4.PROJ_UID);
					}
				}
				ISet<Guid> projUids = new HashSet<Guid>(list);
				ProjectDataSet projectsDs = _context.Dal.Operational.Optimizer.ReadProjects(PSDBUtility.GuidArrayToCommaDelimitedString(list.ToArray()), string.Empty, _context.LCID);
				ResourcePlanDataSet resplansDs = _context.Dal.Operational.Optimizer.ReadResourcePlans(PSDBUtility.GuidArrayToCommaDelimitedString(list.ToArray()));
				ProjectDataSet engagementProjectDs = _context.Dal.Operational.Optimizer.ReadEngagementProjects(projUids, includeProposedBookings);
				foreach (AnalysisDataSet.AnalysisProjectsRow row5 in ds.AnalysisProjects.Rows)
				{
					if (row5.RowState != DataRowState.Deleted && GetProjectStartFinishDates(row5.PROJ_UID, projectsDs, resplansDs, engagementProjectDs, out var projectStartDate, out var projectFinishDate))
					{
						row5.ORIGINAL_START_DATE = projectStartDate;
						row5.ORIGINAL_END_DATE = projectFinishDate;
						row5.START_DATE = SnapStartDateToTimeScale(row5.ORIGINAL_START_DATE, tIME_SCALE);
						row5.DURATION = ((!projectStartDate.Equals(projectFinishDate)) ? GetDuration(row5.START_DATE, SnapEndDateToTimeScale(row5.ORIGINAL_END_DATE, tIME_SCALE), tIME_SCALE) : 0);
					}
				}
			}
		}
		List<Guid> list2 = new List<Guid>(ds.AnalysisProjects.Count);
		foreach (AnalysisDataSet.AnalysisProjectsRow row6 in ds.AnalysisProjects.Rows)
		{
			if (row6.RowState != DataRowState.Deleted)
			{
				row6.LOCKED = (byte)GetLockedStatus(row6.START_DATE, row6.DURATION, hORIZON_START_DATE, hORIZON_END_DATE, tIME_SCALE);
				list2.Add(row6.PROJ_UID);
			}
		}
		AnalysisDataSet.AnalysisRow analysisRow = ds.Analysis[0];
		Guid empty = Guid.Empty;
		Guid empty2 = Guid.Empty;
		if (!analysisRow.IsUSE_ALT_PROJ_DATES_FOR_RES_PLANNull() && analysisRow.USE_ALT_PROJ_DATES_FOR_RES_PLAN && !analysisRow.IsALT_PROJ_START_DATE_CF_UIDNull() && !analysisRow.IsALT_PROJ_END_DATE_CF_UIDNull())
		{
			empty = analysisRow.ALT_PROJ_START_DATE_CF_UID;
			empty2 = analysisRow.ALT_PROJ_END_DATE_CF_UID;
			if (projectListChanged || flag2 || projectDatesCFChanged || forceRefreshPlannerData)
			{
				SetAnalysisProjectStartEndDatesFromCF(list2, empty, empty2, ds);
			}
			foreach (AnalysisDataSet.AnalysisProjectsRow row7 in ds.AnalysisProjects.Rows)
			{
				if (row7.RowState != DataRowState.Deleted)
				{
					row7.LOCKED = (byte)GetLockedStatus(row7.START_DATE, row7.DURATION, hORIZON_START_DATE, hORIZON_END_DATE, tIME_SCALE);
				}
			}
		}
		Guid depVal = Guid.Empty;
		Guid rbsVal = Guid.Empty;
		if (!analysisRow.IsFILTER_RESOURCES_BY_DEPNull() && analysisRow.FILTER_RESOURCES_BY_DEP && !analysisRow.IsDEPARTMENT_UIDNull())
		{
			depVal = analysisRow.DEPARTMENT_UID;
		}
		if (!analysisRow.IsFILTER_RESOURCES_BY_RBSNull() && analysisRow.FILTER_RESOURCES_BY_RBS && !analysisRow.IsFILTER_RESOURCES_RBS_VALNull())
		{
			rbsVal = analysisRow.FILTER_RESOURCES_RBS_VAL;
		}
		DateTime analysisCreateDate = (ds.Analysis[0].IsCREATED_DATENull() ? DateTime.UtcNow : ds.Analysis[0].CREATED_DATE);
		if (flag3 || forceRefreshPlannerData)
		{
			FillAnalysisRoleRates(ref ds, list2, depVal, rbsVal, analysisCreateDate);
		}
		FillAnalysisTimePhasedData(ref ds, list2, depVal, rbsVal);
	}

	private void SetAnalysisProjectStartEndDatesFromCF(List<Guid> projectInAnalysisGuids, Guid ProjStartDateCfUid, Guid ProjEndDateCfUid, AnalysisDataSet ds)
	{
		if (ProjStartDateCfUid.Equals(Guid.Empty) || ProjEndDateCfUid.Equals(Guid.Empty))
		{
			return;
		}
		ProjectDataSet projectDataSet = _context.Dal.Operational.Optimizer.ReadProjects(PSDBUtility.GuidArrayToCommaDelimitedString(projectInAnalysisGuids.ToArray()), ProjStartDateCfUid.ToString(string.Empty, CultureInfo.InvariantCulture) + "," + ProjEndDateCfUid.ToString(string.Empty, CultureInfo.InvariantCulture), _context.LCID);
		Dictionary<Guid, AltProjDates> dictionary = new Dictionary<Guid, AltProjDates>(projectDataSet.ProjectCustomFields.Count / 2);
		short tIME_SCALE = ds.Analysis[0].TIME_SCALE;
		foreach (ProjectDataSet.ProjectCustomFieldsRow projectCustomField in projectDataSet.ProjectCustomFields)
		{
			if (!dictionary.ContainsKey(projectCustomField.PROJ_UID))
			{
				dictionary.Add(projectCustomField.PROJ_UID, new AltProjDates
				{
					sd = (projectCustomField.MD_PROP_UID.Equals(ProjStartDateCfUid) ? projectCustomField.DATE_VALUE : DateTime.MaxValue),
					ed = (projectCustomField.MD_PROP_UID.Equals(ProjEndDateCfUid) ? projectCustomField.DATE_VALUE : DateTime.MinValue)
				});
			}
			else if (projectCustomField.MD_PROP_UID.Equals(ProjStartDateCfUid))
			{
				dictionary[projectCustomField.PROJ_UID].sd = projectCustomField.DATE_VALUE;
			}
			else if (projectCustomField.MD_PROP_UID.Equals(ProjEndDateCfUid))
			{
				dictionary[projectCustomField.PROJ_UID].ed = projectCustomField.DATE_VALUE;
			}
		}
		foreach (AnalysisDataSet.AnalysisProjectsRow row in ds.AnalysisProjects.Rows)
		{
			if (row.RowState != DataRowState.Deleted && dictionary.ContainsKey(row.PROJ_UID))
			{
				AltProjDates altProjDates = dictionary[row.PROJ_UID];
				if (!(altProjDates.sd > altProjDates.ed))
				{
					row.ORIGINAL_START_DATE = altProjDates.sd;
					row.ORIGINAL_END_DATE = altProjDates.ed;
					row.START_DATE = SnapStartDateToTimeScale(row.ORIGINAL_START_DATE, tIME_SCALE);
					row.DURATION = GetDuration(row.START_DATE, SnapEndDateToTimeScale(row.ORIGINAL_END_DATE, tIME_SCALE), tIME_SCALE);
				}
			}
		}
	}

	private static DateTime SnapStartDateToTimeScale(DateTime originalDate, short TimeScale)
	{
		if (TimeScale == 5)
		{
			return new DateTime(originalDate.Year, originalDate.Month, 1);
		}
		return new DateTime(originalDate.Year, 3 * System.Convert.ToInt16((originalDate.Month - 1) / 3) + 1, 1);
	}

	private static DateTime SnapEndDateToTimeScale(DateTime originalDate, short TimeScale)
	{
		if (TimeScale == 5)
		{
			return new DateTime(originalDate.Year, originalDate.Month, 1).AddMonths(1).AddDays(-1.0);
		}
		return new DateTime(originalDate.Year, 3 * System.Convert.ToInt16((originalDate.Month - 1) / 3) + 1, 1).AddMonths(3).AddDays(-1.0);
	}

	private static Planner.ProjectPlannerState GetLockedStatus(DateTime startDate, int duration, DateTime horizonStartDate, DateTime horizonEndDate, short TimeScale)
	{
		DateTime dateTime = ((TimeScale == 5) ? startDate.AddMonths(duration).AddDays(-1.0) : startDate.AddMonths(duration * 3).AddDays(-1.0));
		if (!(startDate < horizonStartDate) && !(dateTime > horizonEndDate))
		{
			return Planner.ProjectPlannerState.Unlocked;
		}
		return Planner.ProjectPlannerState.Locked;
	}

	private static int GetDuration(DateTime startDate, DateTime endDate, short TimeScale)
	{
		if (startDate.Equals(endDate))
		{
			return 0;
		}
		if (TimeScale != 5)
		{
			return (12 * (endDate.Year - startDate.Year) + (1 - startDate.Month) + endDate.Month) / 3;
		}
		return 12 * (endDate.Year - startDate.Year) + (1 - startDate.Month) + endDate.Month;
	}

	private static bool CheckProjectEndDateInsideHorizon(DateTime newProjectStart, int duration, short timeScale, DateTime horizonEnd)
	{
		return GetDuration(newProjectStart, horizonEnd, timeScale) >= duration;
	}

	private bool GetProjectStartFinishDates(Guid projUid, ProjectDataSet projectsDs, ResourcePlanDataSet resplansDs, ProjectDataSet engagementProjectDs, out DateTime projectStartDate, out DateTime projectFinishDate)
	{
		projectStartDate = (projectFinishDate = WinConst.s_bad_date);
		ProjectDataSet.ProjectRow projectRow = projectsDs.Project.FindByPROJ_UID(projUid);
		if (projectRow == null)
		{
			return false;
		}
		ResourcePlanDataSet.UtilizationRow utilizationRow = resplansDs.Utilization.FindByPROJ_UID(projUid);
		ProjectDataSet.ProjectRow projectRow2 = null;
		if (engagementProjectDs != null)
		{
			projectRow2 = engagementProjectDs.Project.FindByPROJ_UID(projUid);
		}
		if (utilizationRow != null && !utilizationRow.IsRESPLAN_START_DATENull() && !utilizationRow.IsRESPLAN_FINISH_DATENull() && !Engagement.IsResourceEngagementsFeatureEnabled(_context))
		{
			switch ((ResourcePlanConst.UtilizationType)utilizationRow.RESPLAN_UTILIZATION_TYPE)
			{
			case ResourcePlanConst.UtilizationType.s_utilization_from_resourceplan:
				projectStartDate = utilizationRow.RESPLAN_START_DATE;
				projectFinishDate = utilizationRow.RESPLAN_FINISH_DATE;
				return true;
			case ResourcePlanConst.UtilizationType.s_utilization_from_assignments:
				projectStartDate = projectRow.PROJ_INFO_START_DATE;
				projectFinishDate = projectRow.PROJ_INFO_FINISH_DATE;
				return true;
			case ResourcePlanConst.UtilizationType.s_utilization_from_both:
				projectStartDate = projectRow.PROJ_INFO_START_DATE;
				projectFinishDate = utilizationRow.RESPLAN_FINISH_DATE;
				return true;
			default:
				return false;
			}
		}
		if (Engagement.IsResourceEngagementsFeatureEnabled(_context) && projectRow2 != null && !projectRow2.IsPROJ_INFO_START_DATENull() && !projectRow2.IsPROJ_INFO_FINISH_DATENull())
		{
			switch (projectRow2.PROJ_UTILIZATION_TYPE)
			{
			case 0:
				projectStartDate = projectRow.PROJ_INFO_START_DATE;
				projectFinishDate = projectRow.PROJ_INFO_FINISH_DATE;
				return true;
			case 1:
				projectStartDate = projectRow2.PROJ_INFO_START_DATE;
				projectFinishDate = projectRow2.PROJ_INFO_FINISH_DATE;
				return true;
			case 2:
				if (projectRow.PROJ_INFO_START_DATE >= projectRow2.PROJ_UTILIZATION_DATE)
				{
					projectStartDate = projectRow2.PROJ_INFO_START_DATE;
					projectFinishDate = projectRow2.PROJ_INFO_FINISH_DATE;
				}
				else
				{
					projectStartDate = projectRow.PROJ_INFO_START_DATE;
					projectFinishDate = projectRow2.PROJ_INFO_FINISH_DATE;
				}
				return true;
			default:
				return false;
			}
		}
		projectStartDate = projectRow.PROJ_INFO_START_DATE;
		projectFinishDate = projectRow.PROJ_INFO_FINISH_DATE;
		return true;
	}

	public OptimizerMetricValue[] ReadMetricsValuesForPlannerSolutions(Guid analysisUid, Guid[] solutionUIDs)
	{
		_context.Error.SendTraceTag(1953722730u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Verbose, "Entering OptimizerReadMetricsValuesForSolutions");
		string text = PSDBUtility.GuidArrayToCommaDelimitedString(solutionUIDs);
		if (text == null)
		{
			text = string.Empty;
		}
		OptimizerMetricValue[] array = null;
		DataSet dataSet = _context.Dal.Operational.Optimizer.ReadPlannerMetricTotalsValuesForSolutions(analysisUid, text);
		if (dataSet == null || dataSet.Tables[0] == null || dataSet.Tables[0].Rows.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(1953722731u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Analysis", PSErrorID.OptimizerInvalidAnalysisUid);
		}
		else
		{
			int count = dataSet.Tables[0].Rows.Count;
			array = new OptimizerMetricValue[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = new OptimizerMetricValue();
				DataRow dataRow = dataSet.Tables[0].Rows[i];
				array[i].SolutionUID = new Guid(dataRow["SOLUTION_UID"].ToString());
				array[i].MetricUID = new Guid(dataRow["METRIC_UID"].ToString());
				if (array[i].MetricUID == Microsoft.Office.Project.Server.Library.Optimizer.MetricUidProjectsSelected)
				{
					array[i].Name = PSResourceManager.PSI.GetString("OPTIMIZER_METRICS_PROJECTS_SELECTED_NAME", _context.LanguageCulture);
				}
				else if (array[i].MetricUID == Microsoft.Office.Project.Server.Library.Optimizer.MetricUidStrategicValue)
				{
					array[i].Name = PSResourceManager.PSI.GetString("OPTIMIZER_METRICS_STRATEGIC_VALUE_NAME", _context.LanguageCulture);
				}
				else if (array[i].MetricUID == Planner.MetricUidAdditionalResourcesCost)
				{
					array[i].Name = PSResourceManager.PSI.GetString("PLANNER_ADDITIONAL_RESOURCES_COST_COLUMN_CAPTION", _context.LanguageCulture);
				}
				else
				{
					if (array[i].MetricUID == Planner.MetricUidAdditionalResourcesFTE)
					{
						array[i].Name = PSResourceManager.PSI.GetString("PLANNER_ADDITIONAL_RESOURCES_FTE_COLUMN_CAPTION", _context.LanguageCulture);
						array[i].value = System.Convert.ToDouble(dataRow["NUM_VALUE"]);
						continue;
					}
					array[i].Name = (dataRow.IsNull("METRIC_NAME") ? PSResourceManager.PSI.GetString("OPTIMIZER_TAG_DELETED_FIELD", _context.LanguageCulture) : ((string)dataRow["METRIC_NAME"]));
				}
				array[i].value = System.Convert.ToDouble(dataRow["NUM_VALUE"]);
			}
		}
		_context.Error.SendTraceTag(1953722732u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Verbose, "Leaving OptimizerReadMetricsValuesForSolutions");
		return array;
	}

	public PlannerSolutionDataSet ReadPlannerEfficientFrontier(Guid optimizerSolutionUid, Guid selectedSolutionUid)
	{
		_context.Error.SendTraceTag(946103139u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering ReadPlannerEfficientFrontier for solutionUid = {0}", new object[1] { selectedSolutionUid }));
		PlannerSolutionDataSet plannerSolutionDataSet = _context.Dal.Operational.Optimizer.ReadPlannerEfficientFrontierTyped(optimizerSolutionUid, selectedSolutionUid);
		if (plannerSolutionDataSet == null || plannerSolutionDataSet.Solutions == null || plannerSolutionDataSet.Solutions.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(946103348u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Solutions", PSErrorID.GeneralItemDoesNotExist);
		}
		_context.Error.SendTraceTag(946103349u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving ReadOptimizerEfficientFrontier for solutionUid = {0}", new object[1] { selectedSolutionUid }));
		return plannerSolutionDataSet;
	}

	public string GetPlannerSolutionDashboardJSON(Guid solutionUid, Guid viewUid, string[] sortColNames, bool[] sortColOrders, string compareToProjectStatusesJson, string unchangedStartDatesJson, long utcOffsetTicks)
	{
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Expected O, but got Unknown
		if (viewUid == Guid.Empty)
		{
			_context.Error.AddGeneralErrorTag(962950259u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Solutions", PSErrorID.OptimizerInvalidViewUid);
			return string.Empty;
		}
		PlannerSolutionDataSet plannerSolutionDataSet = _context.Dal.Operational.Optimizer.ReadPlannerSolution(solutionUid, _context.LCID);
		if (plannerSolutionDataSet == null || plannerSolutionDataSet.Solutions == null || plannerSolutionDataSet.Solutions.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(962950257u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Solutions", PSErrorID.GeneralItemDoesNotExist);
			return string.Empty;
		}
		Guid aNALYSIS_UID = plannerSolutionDataSet.Solutions[0].ANALYSIS_UID;
		AnalysisDataSet analysisDataSet = _context.Dal.Operational.Optimizer.ReadAnalysis(aNALYSIS_UID);
		if (analysisDataSet == null || analysisDataSet.Analysis == null || analysisDataSet.Analysis.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(962950258u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Analysis", PSErrorID.GeneralItemDoesNotExist);
			return string.Empty;
		}
		IEnumerable<Guid> projectUids = from row in plannerSolutionDataSet.SolutionProjects.Rows.OfType<PlannerSolutionDataSet.SolutionProjectsRow>()
			select row.PROJ_UID;
		ViewManager viewManager = new ViewManager();
		viewManager.ViewType = ViewConstants.ViewType.ANALYSIS;
		if (!viewManager.InitViewReportInfo(new View(_context).ReadView(viewUid), viewUid, _context.LCID, normalizeCustomFieldNames: true))
		{
			_context.Error.AddGeneralErrorTag(1681289060u, ULSCat.msoulscat_PS_PortfolioStrategyOptimizer, "Failed to Read View", PSErrorID.GeneralInvalidObject);
			return string.Empty;
		}
		Filter filter = viewManager.CreateFilterObject();
		ViewPropertyGroup viewPropertyGroup = new ViewPropertyGroup();
		PropertyManager propertyManager = new PropertyManager();
		string persistenceKey = string.Format(CultureInfo.InvariantCulture, "{{Planner}}{{{0}}}{{{1}}}", new object[2] { aNALYSIS_UID, viewUid });
		propertyManager.Init(viewManager, viewPropertyGroup, new Admin(_context), persistenceKey);
		viewPropertyGroup.ViewOutlineLevel = -1;
		PlannerDashboardQueryInfo plannerDashboardQueryInfo = new PlannerDashboardQueryInfo(_context, projectUids, filter, analysisDataSet, plannerSolutionDataSet, SerializerHelpers.DeserializeDictionary<Guid, int>(compareToProjectStatusesJson), SerializerHelpers.DeserializeDictionary<Guid, bool>(unchangedStartDatesJson), GetForcedLookupTableDataset(analysisDataSet.Analysis[0]), TimeSpan.FromTicks(utcOffsetTicks));
		FieldOrderCollection sortOrder = new FieldOrderCollection((IEnumerable<string>)sortColNames, (IEnumerable<bool>)sortColOrders);
		GridSerializer value = plannerDashboardQueryInfo.InitializeGridSerializer(sortOrder, viewManager, viewPropertyGroup);
		IDictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("InitialData", value);
		dictionary.Add("Constraints", plannerDashboardQueryInfo.Constraints);
		dictionary.Add("SolutionData", plannerDashboardQueryInfo.SolutionData);
		dictionary.Add("SolutionList", plannerDashboardQueryInfo.SolutionList);
		dictionary.Add("GanttZoomLevel", plannerDashboardQueryInfo.DefaultGanttZoomLevel);
		dictionary.Add("GanttStartDate", plannerDashboardQueryInfo.GanttStartDate);
		dictionary.Add("RoleCFDeletedStatus", GetRoleCFDeletedStatus(analysisDataSet.Analysis[0].ROLE_CUSTOM_FIELD_UID));
		dictionary.Add("ViewPropertyManager", propertyManager);
		return Serializer.Shared.SerializeToJson((object)dictionary);
	}

	private bool GetRoleCFDeletedStatus(Guid roleCFGuid)
	{
		CustomFieldDataSet customFieldDataSet = _context.Dal.CustomField.ReadCustomFieldsByEntityUid(new Guid(EntityCollection.Entities.ResourceEntity.UniqueId));
		return customFieldDataSet.CustomFields.FindByMD_PROP_UID(roleCFGuid)?.IsMD_LOOKUP_TABLE_UIDNull() ?? true;
	}

	public string GetPlannerSolutionReportJSON(int reportType, Guid analysisUid, Guid solutionUid, string[] sortColNames, bool[] sortColOrders, Guid[] projUids, Guid[] roleUids, string fromDate, string toDate)
	{
		string sProjs = PSDBUtility.GuidArrayToCommaDelimitedString(projUids).Trim();
		DateTime todaysDate = PlatformContextUtility.GetTodaysDate(_context);
		DateTime fromDate2 = todaysDate.AddYears(-100);
		DateTime toDate2 = todaysDate.AddYears(500);
		if (fromDate.Length > 0)
		{
			fromDate2 = DateTime.ParseExact(fromDate, "s", CultureInfo.InvariantCulture.DateTimeFormat);
		}
		if (toDate.Length > 0)
		{
			toDate2 = DateTime.ParseExact(toDate, "s", CultureInfo.InvariantCulture.DateTimeFormat);
		}
		return reportType switch
		{
			0 => GetPlannerResDeficitSurplus(analysisUid, solutionUid, sortColNames, sortColOrders, sProjs, roleUids, fromDate2, toDate2), 
			1 => GetPlannerResHired(analysisUid, solutionUid, sortColNames, sortColOrders, sProjs, roleUids, fromDate2, toDate2), 
			_ => "", 
		};
	}

	internal static string SQLDateToPeriodName(string sd, ITextConvCultureProvider context, TimeScaleClass.TimeScale timeScale)
	{
		if (sd.Length == 0)
		{
			return "";
		}
		try
		{
			DateTime dt = DateTime.ParseExact(sd, "yyyyMMdd", CultureInfo.InvariantCulture.DateTimeFormat);
			return DateTimeToTimeScaleBasedString(dt, timeScale, context);
		}
		catch (FormatException)
		{
			return "";
		}
	}

	private static void BuildConstraints(Guid solutionUid, DataTable dt, TextConverter tc, out Dictionary<Guid, object[]> Constraints)
	{
		Constraints = new Dictionary<Guid, object[]>(1);
		double num = 0.0;
		if (dt.Rows.Count != 0)
		{
			DataRow dataRow = dt.Rows[0];
			num = System.Convert.ToDouble(dataRow[dt.Columns["CONSTRAINT_VALUE"]]);
			Constraints.Add(Planner.ConstraintUidAdditResCost, new object[1] { ((byte)dataRow["CONSTRAINT_TYPE"] == 0) ? tc.Cost.ToString(num) : tc.Number.ToString(num) });
		}
	}

	private void BuildOptionsSolList(Guid solutionUid, DataTable dtOptions, DataTable dtSol, out Dictionary<string, object> SolOptions, out Dictionary<Guid, string> SolList)
	{
		SolOptions = new Dictionary<string, object>();
		SolList = new Dictionary<Guid, string>();
		if (dtOptions.Rows.Count == 0)
		{
			return;
		}
		DataRow dataRow = dtOptions.Rows[0];
		SolOptions.Add("ConstraintType", System.Convert.ToInt32(dataRow["CONSTRAINT_TYPE"], CultureInfo.InvariantCulture));
		SolOptions.Add("AllocationThreshold", System.Convert.ToDouble(dataRow["ALLOCATION_THRESHOLD"], CultureInfo.InvariantCulture));
		SolOptions.Add("RateTable", System.Convert.ToInt32(dataRow["RATE_TABLE"], CultureInfo.InvariantCulture));
		SolOptions.Add("EnforceDep", System.Convert.ToInt32(dataRow["OPT_ENF_PROJ_DEP"], CultureInfo.InvariantCulture));
		SolOptions.Add("EnforceSchedDep", System.Convert.ToBoolean(dataRow["OPT_ENF_SCHEDULING_CONS"], CultureInfo.InvariantCulture));
		SolOptions.Add("HiringType", System.Convert.ToBoolean(dataRow["HIRING_TYPE"], CultureInfo.InvariantCulture));
		foreach (DataRow row in dtSol.Rows)
		{
			Guid key = (Guid)row["SOLUTION_UID"];
			if ((bool)row["IS_TEMPORARY"])
			{
				SolList.Add(key, PSResourceManager.PSI.GetString("PLANNER_SOLUTION_CURRENT", _context.LanguageCulture));
			}
			else
			{
				SolList.Add(key, (string)row["SOLUTION_NAME"]);
			}
		}
	}

	private void UpdateDataTableForDeletedRoles(DataTable dt, DataTable deletedRoles)
	{
		if (dt.Rows.Count > 0 && deletedRoles.Rows.Count > 0)
		{
			string sReferenceToDeletedRole = PSResourceManager.PSI.GetString("PLANNER_TAG_DELETED_ROLE", _context.LanguageCulture);
			(from dr in deletedRoles.Rows.OfType<DataRow>()
				join r in dt.Rows.OfType<DataRow>() on dr["LT_STRUCT_UID"] equals r["LT_STRUCT_UID"]
				select r).Apply(delegate(DataRow r)
			{
				r["ROLE_NAME"] = sReferenceToDeletedRole;
			});
		}
	}

	private string GetPlannerResDeficitSurplus(Guid analysisUid, Guid solutionUid, string[] sortColNames, bool[] sortColOrders, string sProjs, Guid[] roleUids, DateTime fromDate, DateTime toDate)
	{
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Expected O, but got Unknown
		string roleUids2 = PSDBUtility.GuidArrayToCommaDelimitedString(roleUids).Trim();
		DataSet dataSet;
		try
		{
			dataSet = _context.Dal.Operational.Optimizer.ReadResourceSurplusAndDeficit(analysisUid, solutionUid, sProjs, roleUids2, fromDate, toDate, _context.LCID);
		}
		catch (SqlException ex)
		{
			_context.Error.AddGeneralErrorTag(1647653731u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "DeficitSurplus", PSErrorID.GeneralItemDoesNotExist, ex.Message);
			return string.Empty;
		}
		if (dataSet.Tables.Count < 6)
		{
			_context.Error.AddGeneralErrorTag(1647653732u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "DeficitSurplus", PSErrorID.PlannerAnalysisNoCapacityData);
			return string.Empty;
		}
		DataTable dataTable = dataSet.Tables[0];
		dataTable.Columns["ROLE_NAME"].Caption = PSResourceManager.PSI.GetString("PLANNER_ROLE_COLUMN_CAPTION", _context.LanguageCulture);
		UpdateDataTableForDeletedRoles(dataTable, dataSet.Tables[5]);
		if (dataSet.Tables.Count > 3 && dataSet.Tables[3].Rows.Count > 0)
		{
			DataRow dataRow = dataSet.Tables[3].Rows[0];
			timeScale = (TimeScaleClass.TimeScale)(byte)dataRow["TIME_SCALE"];
			DateTime horizonStartDate = (DateTime)dataRow["HORIZON_START_DATE"];
			DateTime horizonEndDate = (DateTime)dataRow["HORIZON_END_DATE"];
			TransformDeficitSurplusWorkToFTE(dataSet, horizonStartDate, horizonEndDate);
			for (int i = iDefSurpFixedCols; i < dataTable.Columns.Count; i++)
			{
				dataTable.Columns[i].Caption = SQLDateToPeriodName(dataTable.Columns[i].ColumnName, _context, timeScale);
			}
			ViewPropertyGroup viewPropertyGroup = new ViewPropertyGroup();
			PropertyManager propertyManager = new PropertyManager();
			string persistenceKey = string.Format(CultureInfo.InvariantCulture, "{{PlannerDef}}{{{0}}}", new object[1] { analysisUid });
			propertyManager.Init(null, viewPropertyGroup, new Admin(_context), persistenceKey);
			DeficitSurplusQueryInfo deficitSurplusQueryInfo = new DeficitSurplusQueryInfo(dataSet, _context);
			GridSerializer value = deficitSurplusQueryInfo.InitializeGridSerializer(new FieldOrderCollection((IEnumerable<string>)sortColNames, (IEnumerable<bool>)sortColOrders), viewPropertyGroup);
			IDictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("InitialData", value);
			dictionary.Add("ViewPropertyManager", propertyManager);
			if (dataSet.Tables.Count > 1)
			{
				BuildConstraints(solutionUid, dataSet.Tables[1], deficitSurplusQueryInfo.TextConverter, out var Constraints);
				dictionary.Add("Constraints", Constraints);
			}
			if (dataSet.Tables.Count > 2)
			{
				BuildOptionsSolList(solutionUid, dataSet.Tables[1], dataSet.Tables[2], out var SolOptions, out var SolList);
				dictionary.Add("SolOptions", SolOptions);
				dictionary.Add("SolList", SolList);
			}
			if (dataSet.Tables.Count > 3)
			{
				dictionary.Add("RoleCFDeletedStatus", GetRoleCFDeletedStatus((Guid)dataSet.Tables[3].Rows[0]["ROLE_CUSTOM_FIELD_UID"]));
			}
			return Serializer.Shared.SerializeToJson((object)dictionary);
		}
		_context.Error.AddGeneralErrorTag(1647653733u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "DeficitSurplus", PSErrorID.GeneralItemDoesNotExist);
		return string.Empty;
	}

	private string GetPlannerResHired(Guid analysisUid, Guid solutionUid, string[] sortColNames, bool[] sortColOrders, string sProjs, Guid[] roleUids, DateTime fromDate, DateTime toDate)
	{
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected O, but got Unknown
		string roleUids2 = PSDBUtility.GuidArrayToCommaDelimitedString(roleUids).Trim();
		DataSet dataSet = _context.Dal.Operational.Optimizer.ReadResourceHired(analysisUid, solutionUid, sProjs, roleUids2, fromDate, toDate, _context.LCID);
		DataTable dataTable = dataSet.Tables[0];
		if (dataTable.Rows.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(1681091379u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "ResourceHired", PSErrorID.PlannerNoHiredResource);
			return string.Empty;
		}
		UpdateDataTableForDeletedRoles(dataTable, dataSet.Tables[4]);
		if (dataSet.Tables.Count <= 3 || dataSet.Tables[3].Rows.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(1647653734u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "ResourceHired", PSErrorID.GeneralItemDoesNotExist);
			return string.Empty;
		}
		ViewPropertyGroup viewPropertyGroup = new ViewPropertyGroup();
		PropertyManager propertyManager = new PropertyManager();
		string persistenceKey = string.Format(CultureInfo.InvariantCulture, "{{PlannerRes}}{{{0}}}", new object[1] { analysisUid });
		propertyManager.Init(null, viewPropertyGroup, new Admin(_context), persistenceKey);
		ResourcesHiredQueryInfo resourcesHiredQueryInfo = new ResourcesHiredQueryInfo(dataSet, _context);
		GridSerializer value = resourcesHiredQueryInfo.InitializeGridSerializer(new FieldOrderCollection((IEnumerable<string>)sortColNames, (IEnumerable<bool>)sortColOrders), viewPropertyGroup);
		IDictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("InitialData", value);
		dictionary.Add("ViewPropertyManager", propertyManager);
		if (dataSet.Tables.Count > 1)
		{
			BuildConstraints(solutionUid, dataSet.Tables[1], resourcesHiredQueryInfo.TextConverter, out var Constraints);
			dictionary.Add("Constraints", Constraints);
		}
		if (dataSet.Tables.Count > 2)
		{
			BuildOptionsSolList(solutionUid, dataSet.Tables[1], dataSet.Tables[2], out var SolOptions, out var SolList);
			dictionary.Add("SolOptions", SolOptions);
			dictionary.Add("SolList", SolList);
		}
		if (dataSet.Tables.Count > 3)
		{
			dictionary.Add("RoleCFDeletedStatus", GetRoleCFDeletedStatus((Guid)dataSet.Tables[3].Rows[0]["ROLE_CUSTOM_FIELD_UID"]));
		}
		return Serializer.Shared.SerializeToJson((object)dictionary);
	}

	public string GetPlannerRequestAvailabilityReportJSON(Guid analysisUid, Guid solutionUid, Guid[] projUids, Guid[] roleUids, string fromDateString, string toDateString, Guid viewUid, string[] sortColNames, bool[] sortColOrders, int sortGridType, long utcOffsetTicks)
	{
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		if (viewUid == Guid.Empty)
		{
			_context.Error.AddGeneralErrorTag(1681289061u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "No View Uid Was Specified", PSErrorID.OptimizerInvalidViewUid);
			return string.Empty;
		}
		string text = PSDBUtility.GuidArrayToCommaDelimitedString(projUids);
		string text2 = PSDBUtility.GuidArrayToCommaDelimitedString(roleUids);
		text = text.Trim();
		text2 = text2.Trim();
		DateTime todaysDate = PlatformContextUtility.GetTodaysDate(_context);
		DateTime fromDate = ((fromDateString.Length > 0) ? DateTime.ParseExact(fromDateString, "s", CultureInfo.InvariantCulture.DateTimeFormat) : todaysDate.AddYears(-100));
		DateTime toDate = ((toDateString.Length > 0) ? DateTime.ParseExact(toDateString, "s", CultureInfo.InvariantCulture.DateTimeFormat) : todaysDate.AddYears(500));
		DataSet dataSet = _context.Dal.Operational.Optimizer.ReadResourceAvailAndReq(analysisUid, solutionUid, text, text2, fromDate, toDate, _context.LCID);
		if (dataSet.Tables.Count < 7)
		{
			_context.Error.AddGeneralErrorTag(963996209u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "RequestAvailability", PSErrorID.PlannerAnalysisNoCapacityData);
			return string.Empty;
		}
		dataSet.Tables[0].TableName = "AVAILABILITY";
		dataSet.Tables[1].TableName = "REQUIREMENTS";
		dataSet.Tables[5].TableName = "RES_HIRED";
		if (dataSet.Tables[2].Rows.Count == 0)
		{
			_context.Error.AddGeneralErrorTag(1647653735u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "RequestAvailability", PSErrorID.GeneralItemDoesNotExist);
			return string.Empty;
		}
		Dictionary<string, byte> dAColors = null;
		Dictionary<string, byte> dRColors = null;
		DataRow dataRow = dataSet.Tables[2].Rows[0];
		timeScale = (TimeScaleClass.TimeScale)(byte)dataRow["TIME_SCALE"];
		DateTime horizonStartDate = (DateTime)dataRow["HORIZON_START_DATE"];
		DateTime horizonEndDate = (DateTime)dataRow["HORIZON_END_DATE"];
		TransformWorkToFTE(dataSet, horizonStartDate, horizonEndDate, out dAColors, out dRColors);
		GetForceAliasData(dataSet, out var forceInAliasLTUID, out var forceOutAliasLTUID, out var ltDS);
		AdjustForceStatus(dataSet, ltDS);
		UpdateDataTableForDeletedRoles(dataSet.Tables["AVAILABILITY"], dataSet.Tables[6]);
		UpdateDataTableForDeletedRoles(dataSet.Tables["REQUIREMENTS"], dataSet.Tables[6]);
		IEnumerable<Guid> projectUids = (from row in dataSet.Tables["REQUIREMENTS"].Rows.OfType<DataRow>()
			select (Guid)row["PROJ_UID"]).Distinct();
		ViewPropertyGroup viewPropertyGroup = new ViewPropertyGroup();
		PropertyManager propertyManager = new PropertyManager();
		string persistenceKey = string.Format(CultureInfo.InvariantCulture, "{{PlannerAvail}}{{{0}}}", new object[1] { analysisUid });
		propertyManager.Init(null, viewPropertyGroup, new Admin(_context), persistenceKey);
		AvailabilityQueryInfo availabilityQueryInfo = new AvailabilityQueryInfo(dataSet, _context, timeScale);
		GridSerializer value = availabilityQueryInfo.InitializeGridSerializer((sortGridType != 0) ? ((FieldOrderCollection)null) : new FieldOrderCollection((IEnumerable<string>)sortColNames, (IEnumerable<bool>)sortColOrders), viewPropertyGroup);
		ViewManager viewManager = new ViewManager();
		viewManager.ViewType = ViewConstants.ViewType.ANALYSIS;
		if (!viewManager.InitViewReportInfo(new View(_context).ReadView(viewUid), viewUid, _context.LCID, normalizeCustomFieldNames: true))
		{
			_context.Error.AddGeneralErrorTag(1681289062u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Failed to Read View", PSErrorID.GeneralInvalidObject);
			return string.Empty;
		}
		Filter filter = viewManager.CreateFilterObject();
		viewPropertyGroup = new ViewPropertyGroup();
		PropertyManager propertyManager2 = new PropertyManager();
		persistenceKey = string.Format(CultureInfo.InvariantCulture, "{{PlannerReq}}{{{0}}}{{{1}}}", new object[2] { analysisUid, viewUid });
		propertyManager2.Init(viewManager, viewPropertyGroup, new Admin(_context), persistenceKey);
		RequirementsQueryInfo requirementsQueryInfo = new RequirementsQueryInfo(_context, projectUids, filter, dataSet, timeScale, horizonStartDate, horizonEndDate, ltDS, forceInAliasLTUID, forceOutAliasLTUID, TimeSpan.FromTicks(utcOffsetTicks));
		viewPropertyGroup.ViewOutlineLevel = -1;
		GridSerializer value2 = requirementsQueryInfo.InitializeGridSerializer((sortGridType != 1) ? ((FieldOrderCollection)null) : new FieldOrderCollection((IEnumerable<string>)sortColNames, (IEnumerable<bool>)sortColOrders), viewManager, viewPropertyGroup);
		IDictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("InitialData", value);
		dictionary.Add("InitialData2", value2);
		if (dAColors != null)
		{
			dictionary.Add("AColors", dAColors);
		}
		if (dRColors != null)
		{
			dictionary.Add("RColors", dRColors);
		}
		BuildConstraints(solutionUid, dataSet.Tables[3], availabilityQueryInfo.TextConverter, out var Constraints);
		dictionary.Add("Constraints", Constraints);
		BuildOptionsSolList(solutionUid, dataSet.Tables[3], dataSet.Tables[4], out var SolOptions, out var SolList);
		dictionary.Add("SolOptions", SolOptions);
		dictionary.Add("SolList", SolList);
		dictionary.Add("AvailViewPropertyManager", propertyManager);
		dictionary.Add("ReqViewPropertyManager", propertyManager2);
		dictionary.Add("RoleCFDeletedStatus", GetRoleCFDeletedStatus((Guid)dataRow["ROLE_CUSTOM_FIELD_UID"]));
		return Serializer.Shared.SerializeToJson((object)dictionary);
	}

	private void GetForceAliasData(DataSet ds, out Guid? forceInAliasLTUID, out Guid? forceOutAliasLTUID, out LookupTableMultiLangDataSet ltDS)
	{
		forceInAliasLTUID = null;
		forceOutAliasLTUID = null;
		if (ds.Tables.Count > 2)
		{
			DataTable dataTable = ds.Tables[2];
			if (dataTable.Rows.Count > 0)
			{
				DataRow dataRow = dataTable.Rows[0];
				if (!dataRow.IsNull("FORCE_IN_ALIAS_LT_UID"))
				{
					forceInAliasLTUID = (Guid)dataRow["FORCE_IN_ALIAS_LT_UID"];
				}
				if (!dataRow.IsNull("FORCE_OUT_ALIAS_LT_UID"))
				{
					forceInAliasLTUID = (Guid)dataRow["FORCE_OUT_ALIAS_LT_UID"];
				}
			}
		}
		string text = string.Empty;
		ltDS = null;
		if (forceInAliasLTUID.HasValue && forceInAliasLTUID != Guid.Empty)
		{
			text += forceInAliasLTUID.Value.ToString(string.Empty, CultureInfo.InvariantCulture);
		}
		if (forceOutAliasLTUID.HasValue && forceOutAliasLTUID != Guid.Empty)
		{
			text = text + ((text.Length > 0) ? "," : "") + forceOutAliasLTUID.Value.ToString(string.Empty, CultureInfo.InvariantCulture);
		}
		if (text.Length > 0)
		{
			ltDS = _context.Dal.LookupTable.ReadLookupTablesByUID(text, string.Empty);
		}
	}

	private void InitWorkTime(DateTime startDate, DateTime endDate)
	{
		if (WorkTime == null)
		{
			WorkTime = new Dictionary<string, double>(50);
			InitCalendarData();
			DateTime dateTime = startDate;
			while (dateTime < endDate)
			{
				WorkTime.Add(dateTime.ToString("yyyyMMdd", CultureInfo.InvariantCulture), (double)GetWorkTimeBetween(dateTime, GetNextStartDateForTimeScale(dateTime, timeScale)) / 600.0);
				dateTime = GetNextStartDateForTimeScale(dateTime, timeScale);
			}
		}
	}

	private static string BuildColorKey(Guid roleUid, string colName)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2]
		{
			roleUid.ToString(string.Empty, CultureInfo.InvariantCulture),
			colName
		});
	}

	private void TransformDeficitSurplusWorkToFTE(DataSet ds, DateTime horizonStartDate, DateTime horizonEndDate)
	{
		ds.Tables[0].TableName = "AVAILABILITY";
		ds.Tables[4].TableName = "RES_HIRED";
		InitWorkTime(horizonStartDate, horizonEndDate);
		DataTable dataTable = ds.Tables[0];
		dataTable.DefaultView.Sort = "LT_STRUCT_UID";
		RefreshAvailibilityTableAdditionalResHired(ds);
		foreach (DataColumn column in dataTable.Columns)
		{
			if (!WorkTime.ContainsKey(column.ColumnName))
			{
				continue;
			}
			double num = WorkTime[column.ColumnName];
			foreach (DataRow row in dataTable.Rows)
			{
				double num2 = (row.IsNull(column) ? 0.0 : ((double)(decimal)row[column]));
				row[column] = (decimal)(num2 / (600.0 * num));
			}
		}
	}

	private void TransformWorkToFTE(DataSet ds, DateTime horizonStartDate, DateTime horizonEndDate, out Dictionary<string, byte> dAColors, out Dictionary<string, byte> dRColors)
	{
		InitWorkTime(horizonStartDate, horizonEndDate);
		DataTable dataTable = ds.Tables["AVAILABILITY"];
		dAColors = new Dictionary<string, byte>((dataTable.Columns.Count - 3) * (dataTable.Rows.Count + 2));
		byte b = 0;
		byte b2 = 1;
		DataColumn column = dataTable.Columns["ROW_KEY"];
		dataTable.DefaultView.Sort = "LT_STRUCT_UID";
		RefreshAvailibilityTableAdditionalResHired(ds);
		for (int i = 3; i < dataTable.Columns.Count; i++)
		{
			string columnName = dataTable.Columns[i].ColumnName;
			if (!WorkTime.ContainsKey(columnName))
			{
				continue;
			}
			double num = WorkTime[columnName];
			foreach (DataRow row in dataTable.Rows)
			{
				double num2 = (row.IsNull(i) ? 0.0 : ((double)(decimal)row[i]));
				row[i] = (decimal)(num2 / (600.0 * num));
				if (num2 != 0.0)
				{
					dAColors.Add(BuildColorKey((Guid)row[column], columnName), (num2 > 0.0) ? b2 : b);
					string key = BuildColorKey(Planner.RolesGroupUid, columnName);
					if (!dAColors.ContainsKey(key))
					{
						dAColors.Add(key, (num2 > 0.0) ? b2 : b);
					}
					else if (num2 <= 0.0)
					{
						dAColors[key] = b;
					}
				}
			}
		}
		DataTable dataTable2 = ds.Tables["REQUIREMENTS"];
		DataColumn column2 = dataTable2.Columns.Add(Planner.TotalRequirementsColumnName, typeof(double));
		DataColumn column3 = dataTable2.Columns.Add(Planner.TotalDeficitColumnName, typeof(double));
		DataColumn column4 = dataTable2.Columns["LT_STRUCT_UID"];
		DataColumn column5 = dataTable2.Columns["STATUS"];
		dRColors = new Dictionary<string, byte>();
		for (int j = 11; j < dataTable2.Columns.Count - 2; j++)
		{
			string columnName = dataTable2.Columns[j].ColumnName;
			if (!WorkTime.ContainsKey(columnName))
			{
				continue;
			}
			double num = WorkTime[columnName];
			foreach (DataRow row2 in dataTable2.Rows)
			{
				bool flag = (byte)row2[column5] == 0;
				string key2 = BuildColorKey(row2.Field<Guid>("PROJ_UID"), columnName);
				string key3 = BuildColorKey(Planner.RolesGroupUid, columnName);
				string key4 = BuildColorKey(row2.IsNull("REQUIREMENT_UID") ? row2.Field<Guid>("PROJ_UID") : row2.Field<Guid>("REQUIREMENT_UID"), columnName);
				double num2 = (row2.IsNull(j) ? 0.0 : ((double)(decimal)row2[j] / (600.0 * num)));
				row2[j] = (decimal)num2;
				int recordIndex;
				double num3 = (((recordIndex = dataTable.DefaultView.Find(row2[column4])) < 0) ? 0.0 : ((double)(decimal)dataTable.DefaultView[recordIndex].Row[columnName]));
				if (row2.IsNull(column2))
				{
					row2[column2] = 0.0;
					if (flag)
					{
						row2[column3] = 0.0;
					}
				}
				row2[column2] = (double)row2[column2] + num2;
				if (flag && num2 > 0.0 && num2 > num3)
				{
					row2[column3] = (double)row2[column3] + num3 - num2;
				}
				if (num2 == 0.0)
				{
					continue;
				}
				if (!dRColors.ContainsKey(key2))
				{
					dRColors.Add(key2, b2);
				}
				if (!dRColors.ContainsKey(key3))
				{
					dRColors.Add(key3, b2);
				}
				string text = null;
				if (!row2.IsNull("LT_STRUCT_UID"))
				{
					text = BuildColorKey(row2.Field<Guid>("LT_STRUCT_UID"), columnName);
					if (!dRColors.ContainsKey(text))
					{
						dRColors.Add(text, b2);
					}
				}
				if (flag)
				{
					string key5 = BuildColorKey(Planner.UnselectedProjectsGroupUid, columnName);
					if (!dRColors.ContainsKey(key5))
					{
						dRColors.Add(key5, b2);
					}
					if (num2 > num3)
					{
						dRColors[key5] = b;
						dRColors[key2] = b;
						dRColors[key4] = b;
						dRColors[key3] = b;
						if (!string.IsNullOrEmpty(text))
						{
							dRColors[text] = b;
						}
					}
					else if (!dRColors.ContainsKey(key4))
					{
						dRColors.Add(key4, b2);
					}
				}
				else
				{
					string key6 = BuildColorKey(Planner.SelectedProjectsGroupUid, columnName);
					if (!dRColors.ContainsKey(key6))
					{
						dRColors.Add(key6, b2);
					}
					if (!dRColors.ContainsKey(key4))
					{
						dRColors.Add(key4, b2);
					}
				}
			}
		}
	}

	private void RefreshAvailibilityTableAdditionalResHired(DataSet ds)
	{
		DataTable dataTable = ds.Tables["RES_HIRED"];
		DataTable dataTable2 = ds.Tables["AVAILABILITY"];
		foreach (DataRow row in dataTable.Rows)
		{
			int recordIndex;
			if ((recordIndex = dataTable2.DefaultView.Find(row["LT_STRUCT_UID"])) >= 0)
			{
				DateTime dateTime = (DateTime)row["START_DATE"];
				DateTime endDateForTimeScale = GetEndDateForTimeScale(dateTime, (int)row["DURATION"], timeScale);
				double num = GetWorkTimeBetween(dateTime, endDateForTimeScale.AddDays(1.0));
				int num2 = (int)((double)(decimal)row["RESOURCE_WORK"] * 600.0 / num);
				double num3 = (double)(decimal)row["RESOURCE_WORK"] * 600.0 - num * (double)num2;
				while (dateTime < endDateForTimeScale)
				{
					string text = dateTime.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
					double num4 = WorkTime[text] * 600.0;
					decimal num5 = (dataTable2.DefaultView[recordIndex].Row.IsNull(text) ? 0.0m : ((decimal)dataTable2.DefaultView[recordIndex].Row[text]));
					decimal num6 = ((num3 > 0.0) ? ((decimal)Math.Min(num3, num4)) : 0.0m);
					dataTable2.DefaultView[recordIndex].Row[text] = num5 + (decimal)num4 * (decimal)num2 + num6;
					num3 -= num4;
					dateTime = GetNextStartDateForTimeScale(dateTime, timeScale);
				}
			}
		}
	}

	private void AdjustForceStatus(DataSet ds, LookupTableMultiLangDataSet ltDS)
	{
		DataTable dataTable = ds.Tables["REQUIREMENTS"];
		foreach (DataRow row in dataTable.Rows)
		{
			if (row.IsNull("FORCE_ALIAS_LT_STRUCT_UID") || ltDS.LookupTableValues.FindByLT_STRUCT_UIDLCID((Guid)row["FORCE_ALIAS_LT_STRUCT_UID"], _context.LCID) == null)
			{
				switch ((byte)row["FORCE_STATUS"])
				{
				case 0:
					row["FORCE_ALIAS_LT_STRUCT_UID"] = Microsoft.Office.Project.Server.Library.Optimizer.ForceInUid;
					break;
				case 1:
					row["FORCE_ALIAS_LT_STRUCT_UID"] = Microsoft.Office.Project.Server.Library.Optimizer.ForceOutUid;
					break;
				case 2:
					row["FORCE_ALIAS_LT_STRUCT_UID"] = Microsoft.Office.Project.Server.Library.Optimizer.AutoUid;
					break;
				}
			}
		}
	}

	internal static LookupTypeInfo BuildDateLookupType(DateTime startDate, DateTime endDate, TimeScaleClass.TimeScale timeScale, ITextConvCultureProvider context)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		List<LookupTypeItem> list = new List<LookupTypeItem>(24);
		DateTime dateTime = startDate;
		while (dateTime < endDate)
		{
			list.Add(new LookupTypeItem((object)dateTime, DateTimeToTimeScaleBasedString(dateTime, timeScale, context)));
			dateTime = GetNextStartDateForTimeScale(dateTime, timeScale);
		}
		return new LookupTypeInfo("DateLookupType", (IEnumerable<LookupTypeItem>)list);
	}

	internal static string DateTimeToTimeScaleBasedString(DateTime dt, TimeScaleClass.TimeScale timeScale, ITextConvCultureProvider context)
	{
		int month = ((timeScale == TimeScaleClass.TimeScale.Months) ? dt.Month : ((dt.Month - 1) / 3 * 3 + 1));
		DateTime dateTime = new DateTime(dt.Year, month, dt.Day);
		TextConverter textConverter = new TextConverter(context);
		return textConverter.Date.ToString(dateTime, DateFormatType.YearMonth);
	}

	private static void FillAnalysisRemainingCapacity(ref AnalysisDataSet analysisDS, Dictionary<RemCapacityKey, decimal> remainingCapacity)
	{
		foreach (KeyValuePair<RemCapacityKey, decimal> item in remainingCapacity)
		{
			if ((double)item.Value > ValidationConst.MaxProjectWork)
			{
				throw new OverflowException();
			}
			analysisDS.AnalysisRemainingCapacityByRole.AddAnalysisRemainingCapacityByRoleRow(analysisDS.Analysis[0].ANALYSIS_UID, analysisDS.Analysis[0].ROLE_CUSTOM_FIELD_UID, item.Key.RoleUid, item.Key.StartDate, GetEndDateForTimeScale(item.Key.StartDate, (TimeScaleClass.TimeScale)analysisDS.Analysis[0].TIME_SCALE), (item.Value < 0m) ? 0m : item.Value, PSUtility.NewSequentialUid());
		}
	}

	private static void FillAnalysisProjectRequirements(ref AnalysisDataSet analysisDS, Dictionary<ProjReqKey, decimal> projectRequirements)
	{
		foreach (KeyValuePair<ProjReqKey, decimal> projectRequirement in projectRequirements)
		{
			if ((double)projectRequirement.Value > ValidationConst.MaxProjectWork)
			{
				throw new OverflowException();
			}
			analysisDS.AnalysisProjectRequirementsByRole.AddAnalysisProjectRequirementsByRoleRow(analysisDS.Analysis[0].ANALYSIS_UID, projectRequirement.Key.ProjUid, analysisDS.Analysis[0].ROLE_CUSTOM_FIELD_UID, projectRequirement.Key.RoleUid, projectRequirement.Key.StartDate, projectRequirement.Value, PSUtility.NewSequentialUid());
		}
	}

	private void FillAnalysisTimePhasedData(ref AnalysisDataSet analysisDS, List<Guid> projectInAnalysisGuids, Guid depVal, Guid rbsVal)
	{
		DateTime hORIZON_START_DATE = analysisDS.Analysis[0].HORIZON_START_DATE;
		DateTime hORIZON_END_DATE = analysisDS.Analysis[0].HORIZON_END_DATE;
		TimeScaleClass.TimeScale tIME_SCALE = (TimeScaleClass.TimeScale)analysisDS.Analysis[0].TIME_SCALE;
		int bOOKING_TYPE = analysisDS.Analysis[0].BOOKING_TYPE;
		Guid rOLE_CUSTOM_FIELD_UID = analysisDS.Analysis[0].ROLE_CUSTOM_FIELD_UID;
		BuildResource2RoleMap(rOLE_CUSTOM_FIELD_UID, projectInAnalysisGuids, depVal, rbsVal);
		Guid[] array = new Guid[res2Role.Keys.Count];
		res2Role.Keys.CopyTo(array, 0);
		DataSet dataSet = Resource.CreateResAvailabilityDataSetStructure(hORIZON_START_DATE, hORIZON_END_DATE.Date.AddDays(1.0), (short)tIME_SCALE, _context, includeResPlanUtilization: false);
		SvrDataEditSRA svrDataEditSRA = new SvrDataEditSRA(_context, DataStoreEnum.PublishedStore);
		if (bOOKING_TYPE == 0)
		{
			HashSet<Guid> projUidsToIncludeProposedBookings = new HashSet<Guid>(projectInAnalysisGuids);
			svrDataEditSRA.GetResUsageAndAvailability(array, dataSet, projUidsToIncludeProposedBookings, includeProposedBookingsForProjectLevelSRAs: true, includeResPlanUtilization: false, (short)tIME_SCALE);
		}
		else
		{
			svrDataEditSRA.GetResUsageAndAvailability(array, dataSet, includeProposedBookings: true, includeResPlanUtilization: false, (short)tIME_SCALE);
		}
		FillRemainingCapacityAndProjectRequirements(dataSet, out var remainingCapacity, out var projectRequirements, projectInAnalysisGuids, res2Role, res2ResType, bOOKING_TYPE);
		FillAnalysisProjectRequirements(ref analysisDS, projectRequirements);
		FillAnalysisRemainingCapacity(ref analysisDS, remainingCapacity);
	}

	private static void FillRemainingCapacityAndProjectRequirements(DataSet dsAvailAndReq, out Dictionary<RemCapacityKey, decimal> remainingCapacity, out Dictionary<ProjReqKey, decimal> projectRequirements, List<Guid> projectUids, Dictionary<Guid, Guid> resGuid2RoleGuid, Dictionary<Guid, int> resGuid2ResType, int booking)
	{
		DataView dataView = new DataView(dsAvailAndReq.Tables["TimephasedData"], string.Format(CultureInfo.InvariantCulture, "RowType <> {0}", new object[1] { 0 }), "", DataViewRowState.CurrentRows);
		Dictionary<string, DateTime> dictionary = new Dictionary<string, DateTime>(dsAvailAndReq.Tables["Dates"].Rows.Count);
		foreach (DataRowView item in dsAvailAndReq.Tables["Dates"].DefaultView)
		{
			dictionary.Add(item["IntervalName"].ToString(), System.Convert.ToDateTime(item["StartDate"], CultureInfo.InvariantCulture));
		}
		int count = dictionary.Count;
		remainingCapacity = new Dictionary<RemCapacityKey, decimal>((projectUids.Count > 0) ? (dataView.Count / projectUids.Count / 3 * count) : 0);
		projectRequirements = new Dictionary<ProjReqKey, decimal>(dataView.Count * count / 3);
		if (projectUids.Count == 0)
		{
			return;
		}
		foreach (DataRowView item2 in dataView)
		{
			Guid key = new Guid(item2["ResUID"].ToString());
			if (!resGuid2RoleGuid.ContainsKey(key))
			{
				continue;
			}
			Guid roleUid = resGuid2RoleGuid[key];
			Guid guid = new Guid(item2["ProjUID"].ToString());
			bool flag = !projectUids.Contains(guid) && !guid.Equals(Guid.Empty);
			int num = 0;
			int num2 = count;
			short num3 = (short)item2[ResourceAvailabilityTimephasedDataRow.BookingType.ToString()];
			for (int i = num; i < num2; i++)
			{
				string text = "Interval" + i.ToString(CultureInfo.InvariantCulture);
				DateTime startDate = dictionary[text];
				decimal num4 = System.Convert.ToDecimal(item2[text], CultureInfo.InvariantCulture);
				if (!Resource.IsGenericResource(resGuid2ResType[key]) && (!flag || (booking != 1 && num3 == 1)))
				{
					RemCapacityKey key2;
					if (!remainingCapacity.ContainsKey(key2 = new RemCapacityKey
					{
						RoleUid = roleUid,
						StartDate = startDate
					}))
					{
						remainingCapacity.Add(key2, num4);
					}
					else
					{
						remainingCapacity[key2] += num4;
					}
				}
				if (!flag && !guid.Equals(Guid.Empty) && !(num4 == 0m))
				{
					ProjReqKey key3;
					if (!projectRequirements.ContainsKey(key3 = new ProjReqKey
					{
						ProjUid = guid,
						RoleUid = roleUid,
						StartDate = startDate
					}))
					{
						projectRequirements.Add(key3, num4);
					}
					else
					{
						projectRequirements[key3] += num4;
					}
				}
			}
		}
	}

	private void InitCalendarData()
	{
		DalDataAccess dalDataAccess = new DalDataAccess(_context.Dal, DataStoreEnum.PublishedStore);
		SvrDoc svrDoc = null;
		Guid globalDocGuid = dalDataAccess.GetGlobalDocGuid();
		if (globalDocGuid != WinConst.s_bad_guid)
		{
			svrDoc = new SvrDoc(globalDocGuid, dalDataAccess, null);
			calCntr = svrDoc.GetCalCntr();
			calCntr.FindCalNode(calCntr.GlobalStandardCalendar.guid);
			return;
		}
		throw new Exception("InitCalendarData: Could not find Standard Global Enterprise calendar.");
	}

	private long GetWorkTimeBetween(DateTime startDate, DateTime endDate)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		return RelTime.op_Implicit(calCntr.WorkTimeBetween(calCntr.GlobalStandardCalendar.guid, startDate, endDate));
	}

	private static long GetDefaultWorkTime(TimeScaleClass.TimeScale timeScale)
	{
		return 0L;
	}

	private void FillAnalysisRoleRates(ref AnalysisDataSet analysisDS, List<Guid> projectInAnalysisGuids, Guid depVal, Guid rbsVal, DateTime analysisCreateDate)
	{
		GetRatesForRoles(analysisDS.Analysis[0].ROLE_CUSTOM_FIELD_UID, projectInAnalysisGuids, depVal, rbsVal, analysisCreateDate, out var role2Rates);
		foreach (KeyValuePair<Guid, Dictionary<int, double>> item in role2Rates)
		{
			if (item.Value == null)
			{
				continue;
			}
			foreach (KeyValuePair<int, double> item2 in item.Value)
			{
				if (item2.Value > (double)ValidationConst.MaxProjectCost)
				{
					throw new OverflowException();
				}
				AnalysisDataSet.AnalysisRoleRatesRow analysisRoleRatesRow = analysisDS.AnalysisRoleRates.FindByANALYSIS_UIDCUSTOM_FIELD_UIDLT_STRUCT_UIDRATE_TABLE(analysisDS.Analysis[0].ANALYSIS_UID, analysisDS.Analysis[0].ROLE_CUSTOM_FIELD_UID, item.Key, (byte)item2.Key);
				if (analysisRoleRatesRow == null)
				{
					analysisDS.AnalysisRoleRates.AddAnalysisRoleRatesRow(analysisDS.Analysis[0].ANALYSIS_UID, analysisDS.Analysis[0].ROLE_CUSTOM_FIELD_UID, item.Key, item2.Value, (byte)item2.Key);
				}
				else
				{
					analysisRoleRatesRow.STANDARD_RATE = item2.Value;
				}
			}
		}
	}

	private ResourceDataSet BuildResource2RoleMap(Guid roleCustomFieldGuid, List<Guid> projUids, Guid depVal, Guid rbsVal)
	{
		if (res2Role != null)
		{
			return rds;
		}
		res2Role = new Dictionary<Guid, Guid>();
		res2ResType = new Dictionary<Guid, int>();
		role2ResNumber = new Dictionary<Guid, int>();
		rds = _context.Dal.Operational.Optimizer.ReadPlannerResources(roleCustomFieldGuid, PSDBUtility.GuidArrayToCommaDelimitedString(projUids.ToArray()), depVal, rbsVal);
		ResourceDataSet.ResourceCustomFieldsDataTable resourceCustomFields = rds.ResourceCustomFields;
		ResourceDataSet.ResourcesDataTable resources = rds.Resources;
		for (int i = 0; i < resourceCustomFields.Count; i++)
		{
			Guid cODE_VALUE = resourceCustomFields[i].CODE_VALUE;
			ResourceDataSet.ResourcesRow resourcesRow = resources.FindByRES_UID(resourceCustomFields[i].RES_UID);
			if (resourcesRow != null)
			{
				res2Role.Add(resourcesRow.RES_UID, cODE_VALUE);
				res2ResType.Add(resourcesRow.RES_UID, resourcesRow.RES_TYPE);
				if (role2ResNumber.ContainsKey(cODE_VALUE))
				{
					role2ResNumber[cODE_VALUE]++;
				}
				else
				{
					role2ResNumber.Add(cODE_VALUE, 1);
				}
			}
		}
		return rds;
	}

	public int GetAnalysisResourceCount(Guid roleCustomFieldGuid, string projUids, Guid deptGuid, Guid rbsGuid)
	{
		ResourceDataSet resourceDataSet = _context.Dal.Operational.Optimizer.ReadPlannerResources(roleCustomFieldGuid, projUids, deptGuid, rbsGuid);
		return resourceDataSet.Resources.Count;
	}

	private void GetRatesForRoles(Guid roleCustomFieldGuid, List<Guid> projectInAnalysisGuids, Guid depVal, Guid rbsVal, DateTime analysisCreatedDate, out Dictionary<Guid, Dictionary<int, double>> role2Rates)
	{
		role2Rates = new Dictionary<Guid, Dictionary<int, double>>();
		ResourceDataSet resourceDataSet = BuildResource2RoleMap(roleCustomFieldGuid, projectInAnalysisGuids, depVal, rbsVal);
		Resource resource = new Resource(_context);
		resource.DecodeRatesBlobIntoDataTable(resourceDataSet);
		CalculateRoleRates(analysisCreatedDate, resourceDataSet, role2Rates);
	}

	internal void CalculateRoleRates(DateTime analysisCreatedDate, ResourceDataSet rds, Dictionary<Guid, Dictionary<int, double>> role2Rates)
	{
		ResourceDataSet.ResourceRatesDataTable resourceRates = rds.ResourceRates;
		ResourceDataSet.ResourcesDataTable resources = rds.Resources;
		DataView dataView = new DataView(resourceRates, "", "RES_UID", DataViewRowState.OriginalRows);
		for (int i = 0; i < resources.Count; i++)
		{
			if (!res2Role.ContainsKey(resources[i].RES_UID))
			{
				continue;
			}
			Guid guid = res2Role[resources[i].RES_UID];
			DataRowView[] array = dataView.FindRows(resources[i].RES_UID);
			if (array == null || array.Length == 0)
			{
				continue;
			}
			Guid guid2 = new Guid("78af1ef4-9704-4da0-8583-347807049388");
			if (!SPKillSwitch.IsActivated(guid2, "11/10/2017", "Project_UseEffectiveRatesInPlannerKillSwitch"))
			{
				CalculateRoleRatesUsingEffectiveDates(guid, array, analysisCreatedDate, role2Rates);
				continue;
			}
			for (int j = 0; j < array.Length; j++)
			{
				int key = (int)array[j]["RES_RATE_TABLE"];
				double num = (double)array[j]["RES_STD_RATE"];
				if (!role2Rates.ContainsKey(guid))
				{
					role2Rates.Add(guid, new Dictionary<int, double>());
				}
				if (role2Rates[guid].ContainsKey(key))
				{
					role2Rates[guid][key] += num / (double)role2ResNumber[guid];
				}
				else
				{
					role2Rates[guid].Add(key, num / (double)role2ResNumber[guid]);
				}
			}
		}
	}

	private void CalculateRoleRatesUsingEffectiveDates(Guid roleUid, DataRowView[] dvRates, DateTime analysisCreatedDate, Dictionary<Guid, Dictionary<int, double>> role2Rates)
	{
		Dictionary<int, DateTime> dictionary = new Dictionary<int, DateTime>();
		Dictionary<int, double> dictionary2 = new Dictionary<int, double>();
		for (int i = 0; i < dvRates.Length; i++)
		{
			if (!(dvRates[i].Row is ResourceDataSet.ResourceRatesRow { RES_RATE_TABLE: var rES_RATE_TABLE, RES_STD_RATE: var rES_STD_RATE } resourceRatesRow))
			{
				continue;
			}
			DateTime value2;
			if (!resourceRatesRow.IsRES_RATE_EFFECTIVE_DATENull())
			{
				if (resourceRatesRow.RES_RATE_EFFECTIVE_DATE > analysisCreatedDate)
				{
					continue;
				}
				if (dictionary.TryGetValue(rES_RATE_TABLE, out var value))
				{
					if (resourceRatesRow.RES_RATE_EFFECTIVE_DATE > value || value == DateTime.MaxValue)
					{
						dictionary[rES_RATE_TABLE] = resourceRatesRow.RES_RATE_EFFECTIVE_DATE;
						dictionary2[rES_RATE_TABLE] = rES_STD_RATE;
					}
				}
				else
				{
					dictionary[rES_RATE_TABLE] = resourceRatesRow.RES_RATE_EFFECTIVE_DATE;
					dictionary2[rES_RATE_TABLE] = rES_STD_RATE;
				}
			}
			else if (!dictionary.TryGetValue(rES_RATE_TABLE, out value2))
			{
				dictionary[rES_RATE_TABLE] = DateTime.MaxValue;
				dictionary2[rES_RATE_TABLE] = rES_STD_RATE;
			}
		}
		if (!role2Rates.ContainsKey(roleUid))
		{
			role2Rates.Add(roleUid, new Dictionary<int, double>());
		}
		foreach (KeyValuePair<int, double> item in dictionary2)
		{
			int key = item.Key;
			double value3 = item.Value;
			if (role2Rates[roleUid].ContainsKey(key))
			{
				role2Rates[roleUid][key] += value3 / (double)role2ResNumber[roleUid];
			}
			else
			{
				role2Rates[roleUid].Add(key, value3 / (double)role2ResNumber[roleUid]);
			}
		}
	}

	private static DateTime GetEndDateForTimeScale(DateTime startDate, int duration, TimeScaleClass.TimeScale TimeScale)
	{
		if (TimeScale != TimeScaleClass.TimeScale.Months)
		{
			return startDate.AddMonths(duration * 3).AddDays(-1.0);
		}
		return startDate.AddMonths(duration).AddDays(-1.0);
	}

	private static DateTime GetEndDateForTimeScale(DateTime startDate, TimeScaleClass.TimeScale timescale)
	{
		return GetEndDateForTimeScale(startDate, 1, timescale);
	}

	internal static DateTime GetNextStartDateForTimeScale(DateTime startDate, TimeScaleClass.TimeScale timescale)
	{
		return GetEndDateForTimeScale(startDate, timescale).AddDays(1.0);
	}
}
