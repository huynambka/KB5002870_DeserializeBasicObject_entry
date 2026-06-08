using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ScheduleWebPartErrorsAndMessages
{
	internal enum SchedulingErrorAction
	{
		BlockSave,
		AutoUndo
	}

	internal class SchedulingErrorInfo
	{
		public string SchedulingErrorToken { get; set; }

		public SchedulingErrorAction SchedulingErrorAction { get; set; }
	}

	internal class SchedulingMessageInfo
	{
		public string SchedulingMessageToken { get; set; }
	}

	internal static Dictionary<SchedulingErrorId, SchedulingErrorInfo> errorIdErrorInfoMap = new Dictionary<SchedulingErrorId, SchedulingErrorInfo>
	{
		{
			SchedulingErrorId.CannotEditFreeformField,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_INVALID_EDIT_IN_AUTO_SCHEDULED_TASK"
			}
		},
		{
			SchedulingErrorId.Unknown,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_GENERAL_ERROR"
			}
		},
		{
			SchedulingErrorId.OnlyBudgetOnSummary,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_COST_MATERIAL_BUDGET_RESOURCES_MODIFIED_ERROR"
			}
		},
		{
			SchedulingErrorId.OnlyNonBudgetOnNonSummary,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_COST_MATERIAL_BUDGET_RESOURCES_MODIFIED_ERROR"
			}
		},
		{
			SchedulingErrorId.PropertyNotEditable,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_NOT_EDITABLE_PROPERTY"
			}
		},
		{
			SchedulingErrorId.ProtectedBaselinePermission,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "PROJ_DRILLDOWN_BASELINE_CANNOT_SAVE_PROTECTED"
			}
		},
		{
			SchedulingErrorId.UnprotectedBaselinePermission,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "PROJ_DRILLDOWN_BASELINE_CANNOT_SAVE_UNPROTECTED"
			}
		},
		{
			SchedulingErrorId.CircularLink,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_CIRCULAR_DEPENDENCY"
			}
		},
		{
			SchedulingErrorId.LinkParent,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_LINKPARENT"
			}
		},
		{
			SchedulingErrorId.BadNumber,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADNUMBER"
			}
		},
		{
			SchedulingErrorId.BadYesNo,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADYESNO"
			}
		},
		{
			SchedulingErrorId.BadDate,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADDATE"
			}
		},
		{
			SchedulingErrorId.BadDuration,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADDURATION"
			}
		},
		{
			SchedulingErrorId.BadFreeformDuration,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADFREEFORMDURATION"
			}
		},
		{
			SchedulingErrorId.BadCurrency,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADCURRENCY"
			}
		},
		{
			SchedulingErrorId.BadWork,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADWORK"
			}
		},
		{
			SchedulingErrorId.BadSummaryActualWork,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADSUMMARYACTUALWORK"
			}
		},
		{
			SchedulingErrorId.BadRate,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADRATE"
			}
		},
		{
			SchedulingErrorId.BadListEntryArg,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADLISTENTRYARG"
			}
		},
		{
			SchedulingErrorId.BadPriority,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADPRIORITY"
			}
		},
		{
			SchedulingErrorId.BadConsType,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADCONSTYPE"
			}
		},
		{
			SchedulingErrorId.BadTaskName,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADTASKNAME"
			}
		},
		{
			SchedulingErrorId.BadTask,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADTASK"
			}
		},
		{
			SchedulingErrorId.BadResName,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADRESNAME"
			}
		},
		{
			SchedulingErrorId.InvalidEntry,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_INVALIDENTRY"
			}
		},
		{
			SchedulingErrorId.BadUnits,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADUNITS"
			}
		},
		{
			SchedulingErrorId.BadAssnDelay,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADASSNDELAY"
			}
		},
		{
			SchedulingErrorId.BadDelaySign,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADDELAYSIGN"
			}
		},
		{
			SchedulingErrorId.BadAccrual,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADACCRUAL"
			}
		},
		{
			SchedulingErrorId.BadWGUser,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADWGUSER"
			}
		},
		{
			SchedulingErrorId.BadTaskType,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADTASKTYPE"
			}
		},
		{
			SchedulingErrorId.BadPercentComp,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADPERCENTCOMP"
			}
		},
		{
			SchedulingErrorId.BadPercentageForAccrual,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADPERCENTAGEFORACCRUAL"
			}
		},
		{
			SchedulingErrorId.NegativeCostValue,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_NEGATIVECOSTVALUE"
			}
		},
		{
			SchedulingErrorId.BadConsDate,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADCONSDATE"
			}
		},
		{
			SchedulingErrorId.BadLag,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADLAG"
			}
		},
		{
			SchedulingErrorId.BadDepType,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADDEPTYPE"
			}
		},
		{
			SchedulingErrorId.BadCurrentDate,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADCURRENTDATE"
			}
		},
		{
			SchedulingErrorId.BadProjFinish,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADPROJFINISH"
			}
		},
		{
			SchedulingErrorId.BadProjStart,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADPROJSTART"
			}
		},
		{
			SchedulingErrorId.BadTaskID,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADTASKID"
			}
		},
		{
			SchedulingErrorId.BadField,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADFIELD"
			}
		},
		{
			SchedulingErrorId.BadResource,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADRESOURCE"
			}
		},
		{
			SchedulingErrorId.CantAssignToItself,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_CANTASSIGNTOITSELF"
			}
		},
		{
			SchedulingErrorId.DupPred,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_DUPPRED"
			}
		},
		{
			SchedulingErrorId.BadLinkSyntax,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADLINKSYNTAX"
			}
		},
		{
			SchedulingErrorId.CantEnterDelay,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_CANTENTERDELAY"
			}
		},
		{
			SchedulingErrorId.CantEnterUnits,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_CANTENTERUNITS"
			}
		},
		{
			SchedulingErrorId.BadPred,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADPRED"
			}
		},
		{
			SchedulingErrorId.BadSucc,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADSUCC"
			}
		},
		{
			SchedulingErrorId.DupSucc,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_DUPSUCC"
			}
		},
		{
			SchedulingErrorId.MoteCausedLinkCycle,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_MOTECAUSEDLINKCYCLE"
			}
		},
		{
			SchedulingErrorId.OnlyStartRels,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_ONLYSTARTRELS"
			}
		},
		{
			SchedulingErrorId.DupRes,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_DUPRES"
			}
		},
		{
			SchedulingErrorId.BadCalendar,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADCALENDAR"
			}
		},
		{
			SchedulingErrorId.CalendarNotFound,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_CALENDARNOTFOUND"
			}
		},
		{
			SchedulingErrorId.BadOperator,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADOPERATOR"
			}
		},
		{
			SchedulingErrorId.BadValue,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADVALUE"
			}
		},
		{
			SchedulingErrorId.TestNotSupported,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_TESTNOTSUPPORTED"
			}
		},
		{
			SchedulingErrorId.BadTest,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADTEST"
			}
		},
		{
			SchedulingErrorId.CircRecalc,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_CIRCRECALC"
			}
		},
		{
			SchedulingErrorId.Conflict,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_CONFLICT"
			}
		},
		{
			SchedulingErrorId.ResOutOfRange,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_RESOUTOFRANGE"
			}
		},
		{
			SchedulingErrorId.BlowAwaySummaryConsUndo,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BLOWAWAYSUMMARYCONSUNDO"
			}
		},
		{
			SchedulingErrorId.ProjSummaryCantEditField,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_PROJSUMMARYCANTEDITFIELD"
			}
		},
		{
			SchedulingErrorId.ProjSummaryCantChange,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_PROJSUMMARYCANTCHANGE"
			}
		},
		{
			SchedulingErrorId.ProjSummaryCantMove,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_PROJSUMMARYCANTMOVE"
			}
		},
		{
			SchedulingErrorId.CantPushBeyondEdge,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_CANTPUSHBEYONDEDGE"
			}
		},
		{
			SchedulingErrorId.NoTasksCopied,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_NOTASKSCOPIED"
			}
		},
		{
			SchedulingErrorId.CantDoWithMult,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_CANTDOWITHMULT"
			}
		},
		{
			SchedulingErrorId.MultiSelRowOrCell,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_MULTISELROWORCELL"
			}
		},
		{
			SchedulingErrorId.MultiSelRect,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_MULTISELRECT"
			}
		},
		{
			SchedulingErrorId.MultiSelCols,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_MULTISELCOLS"
			}
		},
		{
			SchedulingErrorId.CantPasteResData,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_CANTPASTERESDATA"
			}
		},
		{
			SchedulingErrorId.UnitsNotAllowed,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_UNITSNOTALLOWED"
			}
		},
		{
			SchedulingErrorId.DiffCurSym,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_DIFFCURSYM"
			}
		},
		{
			SchedulingErrorId.PoolDiffCurSym,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_POOLDIFFCURSYM"
			}
		},
		{
			SchedulingErrorId.CantMoveAcrossFiles,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_CANTMOVEACROSSFILES"
			}
		},
		{
			SchedulingErrorId.CantOpenSubShare,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_CANTOPENSUBSHARE"
			}
		},
		{
			SchedulingErrorId.WorkBelowOvtRate,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_WORKBELOWOVTRATE"
			}
		},
		{
			SchedulingErrorId.RctNonWorking,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_RCTNONWORKING"
			}
		},
		{
			SchedulingErrorId.RCTZeroOccur,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_RCTZEROOCCUR"
			}
		},
		{
			SchedulingErrorId.AskBlowAwayLinks,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_ASKBLOWAWAYLINKS"
			}
		},
		{
			SchedulingErrorId.MissingRBracket,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_MISSINGRBRACKET"
			}
		},
		{
			SchedulingErrorId.MPXFatalErr,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_MPXFATALERR"
			}
		},
		{
			SchedulingErrorId.MPXFormatErr,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_MPXFORMATERR"
			}
		},
		{
			SchedulingErrorId.DupSubProj,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_DUPSUBPROJ"
			}
		},
		{
			SchedulingErrorId.SelfSubProj,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_SELFSUBPROJ"
			}
		},
		{
			SchedulingErrorId.PasteError,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_PASTEERROR"
			}
		},
		{
			SchedulingErrorId.ImportValueError,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_IMPORTVALUEERROR"
			}
		},
		{
			SchedulingErrorId.ImportError,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_IMPORTERROR"
			}
		},
		{
			SchedulingErrorId.InvalidEntityUid,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_INVALIDENTITYUID"
			}
		},
		{
			SchedulingErrorId.MPW95Error,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_MPW95ERROR"
			}
		},
		{
			SchedulingErrorId.ConsAfterDeadline,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_CONSAFTERDEADLINE"
			}
		},
		{
			SchedulingErrorId.FinishAfterDeadline,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_FINISHAFTERDEADLINE"
			}
		},
		{
			SchedulingErrorId.NoMFOOnDeadlineTask,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_NOMFOONDEADLINETASK"
			}
		},
		{
			SchedulingErrorId.LevCantResolve,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_LEVCANTRESOLVE"
			}
		},
		{
			SchedulingErrorId.LevSummarySubord,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_LEVSUMMARYSUBORD"
			}
		},
		{
			SchedulingErrorId.LevSingleTaskOver,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_LEVSINGLETASKOVER"
			}
		},
		{
			SchedulingErrorId.ErasingActualCosts,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_ERASINGACTUALCOSTS"
			}
		},
		{
			SchedulingErrorId.MPWLoadError,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_MPWLOADERROR"
			}
		},
		{
			SchedulingErrorId.TSPctCompleteOvrFlow,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_TSPCTCOMPLETEOVRFLOW"
			}
		},
		{
			SchedulingErrorId.CPLinkInvalidIndex,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_CPLINKINVALIDINDEX"
			}
		},
		{
			SchedulingErrorId.NonWorkingTSEdit,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_NONWORKINGTSEDIT"
			}
		},
		{
			SchedulingErrorId.ShiftIgnored,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_SHIFTIGNORED"
			}
		},
		{
			SchedulingErrorId.GhostCantAssignRes,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_GHOSTCANTASSIGNRES"
			}
		},
		{
			SchedulingErrorId.ListTooLarge,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_LISTTOOLARGE"
			}
		},
		{
			SchedulingErrorId.SummaryNoFForSF,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_SUMMARYNOFFORSF"
			}
		},
		{
			SchedulingErrorId.CannotResourceShareEmbed,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_CANNOTRESOURCESHAREEMBED"
			}
		},
		{
			SchedulingErrorId.RedoLinks,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_REDOLINKS"
			}
		},
		{
			SchedulingErrorId.DDEResShareOkay,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_DDERESSHAREOKAY"
			}
		},
		{
			SchedulingErrorId.ResDoesntExist,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_RESDOESNTEXIST"
			}
		},
		{
			SchedulingErrorId.BadResourceID,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADRESOURCEID"
			}
		},
		{
			SchedulingErrorId.CanCloseSharer,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_CANCLOSESHARER"
			}
		},
		{
			SchedulingErrorId.LoadSharerToDoThis,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_LOADSHARERTODOTHIS"
			}
		},
		{
			SchedulingErrorId.XPLinkFailNotInMem,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_XPLINKFAILNOTINMEM"
			}
		},
		{
			SchedulingErrorId.WorkNotAllowed,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_WORKNOTALLOWED"
			}
		},
		{
			SchedulingErrorId.TooManyExceptions,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_TOOMANYEXCEPTIONS"
			}
		},
		{
			SchedulingErrorId.BadColLoad,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADCOLLOAD"
			}
		},
		{
			SchedulingErrorId.BadColSave,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADCOLSAVE"
			}
		},
		{
			SchedulingErrorId.EmbedXPLinkErr,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_EMBEDXPLINKERR"
			}
		},
		{
			SchedulingErrorId.BadTblLoad,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADTBLLOAD"
			}
		},
		{
			SchedulingErrorId.BadTblSave,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADTBLSAVE"
			}
		},
		{
			SchedulingErrorId.TruncateActualWork,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_TRUNCATEACTUALWORK"
			}
		},
		{
			SchedulingErrorId.SelTooLargeForUndo,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_SELTOOLARGEFORUNDO"
			}
		},
		{
			SchedulingErrorId.WBSDoesNotFitMask,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_WBSDOESNOTFITMASK"
			}
		},
		{
			SchedulingErrorId.NonOverlappingCal,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_NONOVERLAPPINGCAL"
			}
		},
		{
			SchedulingErrorId.CantFindAssn,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_CANTFINDASSN"
			}
		},
		{
			SchedulingErrorId.ActualsOnSumTask,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_ACTUALSONSUMTASK"
			}
		},
		{
			SchedulingErrorId.OutlineCodeDoesNotFitMask,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_OUTLINECODEDOESNOTFITMASK"
			}
		},
		{
			SchedulingErrorId.OutlineCodeNotFull,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_OUTLINECODENOTFULL"
			}
		},
		{
			SchedulingErrorId.OutlineCodeNotInLookupTable,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_OUTLINECODENOTINLOOKUPTABLE"
			}
		},
		{
			SchedulingErrorId.OutlCodeNoMaskDefined,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_OUTLCODENOMASKDEFINED"
			}
		},
		{
			SchedulingErrorId.WBSNotUnique,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_WBSNOTUNIQUE"
			}
		},
		{
			SchedulingErrorId.BadResLabel,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADRESLABEL"
			}
		},
		{
			SchedulingErrorId.BadRscType,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADRSCTYPE"
			}
		},
		{
			SchedulingErrorId.ChangeRscType,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_CHANGERSCTYPE"
			}
		},
		{
			SchedulingErrorId.UnknownRscLabel,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_UNKNOWNRSCLABEL"
			}
		},
		{
			SchedulingErrorId.RscSameNameDiffType,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_RSCSAMENAMEDIFFTYPE"
			}
		},
		{
			SchedulingErrorId.RscSameTypeDiffLabel,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_RSCSAMETYPEDIFFLABEL"
			}
		},
		{
			SchedulingErrorId.WBSCannotAutoGenerate,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_WBSCANNOTAUTOGENERATE"
			}
		},
		{
			SchedulingErrorId.WBSMoreThan255,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_WBSMORETHAN255"
			}
		},
		{
			SchedulingErrorId.WBSNeedParentCode,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_WBSNEEDPARENTCODE"
			}
		},
		{
			SchedulingErrorId.WBSEditCodeDefOver255,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_WBSEDITCODEDEFOVER255"
			}
		},
		{
			SchedulingErrorId.BadReplaceResource,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADREPLACERESOURCE"
			}
		},
		{
			SchedulingErrorId.WBSImportBadType,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_WBSIMPORTBADTYPE"
			}
		},
		{
			SchedulingErrorId.MessFull,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_MESSFULL"
			}
		},
		{
			SchedulingErrorId.ValueNotInPickList,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_VALUENOTINPICKLIST"
			}
		},
		{
			SchedulingErrorId.CanAddValueToPicklist,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_CANADDVALUETOPICKLIST"
			}
		},
		{
			SchedulingErrorId.SubProjValueNotInPickList,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_SUBPROJVALUENOTINPICKLIST"
			}
		},
		{
			SchedulingErrorId.ResPoolValueNotInPickList,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_RESPOOLVALUENOTINPICKLIST"
			}
		},
		{
			SchedulingErrorId.NoSupportForWebFolderCPIP,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_NOSUPPORTFORWEBFOLDERCPIP"
			}
		},
		{
			SchedulingErrorId.CantSaveBaselineDueToCustField,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_CANTSAVEBASELINEDUETOCUSTFIELD"
			}
		},
		{
			SchedulingErrorId.FormulaTooLong,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_FORMULATOOLONG"
			}
		},
		{
			SchedulingErrorId.TimephaseDataError,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_TIMEPHASEDATAERROR"
			}
		},
		{
			SchedulingErrorId.DelegateTaskID,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_DELEGATETASKID"
			}
		},
		{
			SchedulingErrorId.WCResourceNotFound,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_WCRESOURCENOTFOUND"
			}
		},
		{
			SchedulingErrorId.RollbackDeletedTask,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_ROLLBACKDELETEDTASK"
			}
		},
		{
			SchedulingErrorId.NoCopyCutEntRes,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_NOCOPYCUTENTRES"
			}
		},
		{
			SchedulingErrorId.NoDeleteCheckedOutEntRes,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_NODELETECHECKEDOUTENTRES"
			}
		},
		{
			SchedulingErrorId.OutlineCodeLeafSelOnly,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_OUTLINECODELEAFSELONLY"
			}
		},
		{
			SchedulingErrorId.EntOutlineCodeNotInLookupTable,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_ENTOUTLINECODENOTINLOOKUPTABLE"
			}
		},
		{
			SchedulingErrorId.BadDemReqVal,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADDEMREQVAL"
			}
		},
		{
			SchedulingErrorId.BadEVMeth,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADEVMETH"
			}
		},
		{
			SchedulingErrorId.CantLinkDifferentVersions,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_CANTLINKDIFFERENTVERSIONS"
			}
		},
		{
			SchedulingErrorId.UpdateFromPCAskStatusDate,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_UPDATEFROMPCASKSTATUSDATE"
			}
		},
		{
			SchedulingErrorId.DefCalChanging,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_DEFCALCHANGING"
			}
		},
		{
			SchedulingErrorId.DeletingNonLeafNodes,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_DELETINGNONLEAFNODES"
			}
		},
		{
			SchedulingErrorId.AttemptingToChangeCurSym,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_ATTEMPTINGTOCHANGECURSYM"
			}
		},
		{
			SchedulingErrorId.ResourceNotTeamMember,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_RESOURCENOTTEAMMEMBER"
			}
		},
		{
			SchedulingErrorId.InvalidMultiValueEntry,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_INVALIDMULTIVALUEENTRY"
			}
		},
		{
			SchedulingErrorId.TooManyERMV,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_TOOMANYERMV"
			}
		},
		{
			SchedulingErrorId.CannotRemoveEROCfromERMV,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_CANNOTREMOVEEROCFROMERMV"
			}
		},
		{
			SchedulingErrorId.DelAssnWithProtActuals,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_DELASSNWITHPROTACTUALS"
			}
		},
		{
			SchedulingErrorId.DelResWithProtActuals,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_DELRESWITHPROTACTUALS"
			}
		},
		{
			SchedulingErrorId.BadBookingVal,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADBOOKINGVAL"
			}
		},
		{
			SchedulingErrorId.RBSInvalidDueToSecurity,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_RBSINVALIDDUETOSECURITY"
			}
		},
		{
			SchedulingErrorId.DDEENTPROJSAVE,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_DDEENTPROJSAVE"
			}
		},
		{
			SchedulingErrorId.UnknownCurrency,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_UNKNOWNCURRENCY"
			}
		},
		{
			SchedulingErrorId.DiffCurrencies,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_DIFFCURRENCIES"
			}
		},
		{
			SchedulingErrorId.BadExchangeType,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADEXCHANGETYPE"
			}
		},
		{
			SchedulingErrorId.CannotChangeBudgetOnInUse,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_CANNOTCHANGEBUDGETONINUSE"
			}
		},
		{
			SchedulingErrorId.OpeningSharedFile,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_OPENINGSHAREDFILE"
			}
		},
		{
			SchedulingErrorId.CPLinkUnsavedProjects,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_CPLINKUNSAVEDPROJECTS"
			}
		},
		{
			SchedulingErrorId.NoAssignmentOnSubProj,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_NOASSIGNMENTONSUBPROJ"
			}
		},
		{
			SchedulingErrorId.UnknownAssignmentOwner,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_UNKNOWNASSIGNMENTOWNER"
			}
		},
		{
			SchedulingErrorId.BadReplaceBudgetResource,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADREPLACEBUDGETRESOURCE"
			}
		},
		{
			SchedulingErrorId.LinkMismatchedProjVersions,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_LINKMISMATCHEDPROJVERSIONS"
			}
		},
		{
			SchedulingErrorId.PoolMismatchedProjVersions,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_POOLMISMATCHEDPROJVERSIONS"
			}
		},
		{
			SchedulingErrorId.BadMoveTaskDays,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_BADMOVETASKDAYS"
			}
		},
		{
			SchedulingErrorId.CantInactivateActuals,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_CANTINACTIVATEACTUALS"
			}
		},
		{
			SchedulingErrorId.ViolatesProtectedActuals,
			new SchedulingErrorInfo
			{
				SchedulingErrorAction = SchedulingErrorAction.AutoUndo,
				SchedulingErrorToken = "SCHEDULING_ERROR_VIOLATESPROTECTEDACTUALS"
			}
		}
	};

	internal static Dictionary<SchedulingMessageId, SchedulingMessageInfo> messageIdMessageInfoMap = new Dictionary<SchedulingMessageId, SchedulingMessageInfo>
	{
		{
			SchedulingMessageId.FieldTooLong,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_FIELDTOOLONG"
			}
		},
		{
			SchedulingMessageId.BadField,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_BADFIELD"
			}
		},
		{
			SchedulingMessageId.StartB4ProjStart,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_STARTB4PROJSTART"
			}
		},
		{
			SchedulingMessageId.FinishAfterProjFinish,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_FINISHAFTERPROJFINISH"
			}
		},
		{
			SchedulingMessageId.NoTaskAsstsOnCut,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_NOTASKASSTSONCUT"
			}
		},
		{
			SchedulingMessageId.AssnPushesTaskStart,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_ASSNPUSHESTASKSTART"
			}
		},
		{
			SchedulingMessageId.AssnPushesTaskFinish,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_ASSNPUSHESTASKFINISH"
			}
		},
		{
			SchedulingMessageId.PasteLineTooLong,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_PASTELINETOOLONG"
			}
		},
		{
			SchedulingMessageId.LineTooLong,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_LINETOOLONG"
			}
		},
		{
			SchedulingMessageId.EscapeFromLevel,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_ESCAPEFROMLEVEL"
			}
		},
		{
			SchedulingMessageId.ClearDelay,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_CLEARDELAY"
			}
		},
		{
			SchedulingMessageId.ConstraintRemovesDelay,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_CONSTRAINTREMOVESDELAY"
			}
		},
		{
			SchedulingMessageId.BckConstraintRemovesDelay,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_BCKCONSTRAINTREMOVESDELAY"
			}
		},
		{
			SchedulingMessageId.CanDeleteActualAssns,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_CANDELETEACTUALASSNS"
			}
		},
		{
			SchedulingMessageId.WBSCodeTooLarge,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_WBSCODETOOLARGE"
			}
		},
		{
			SchedulingMessageId.MergeKeyOutOfContext,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_MERGEKEYOUTOFCONTEXT"
			}
		},
		{
			SchedulingMessageId.ResReplaceFinishedTask,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_RESREPLACEFINISHEDTASK"
			}
		},
		{
			SchedulingMessageId.RenamingWCResource,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_RENAMINGWCRESOURCE"
			}
		},
		{
			SchedulingMessageId.NoRescheduleDueToConstraint,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_NORESCHEDULEDUETOCONSTRAINT"
			}
		},
		{
			SchedulingMessageId.AdjustActual,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_ADJUSTACTUAL"
			}
		},
		{
			SchedulingMessageId.ResourceInOtherProjects,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_RESOURCEINOTHERPROJECTS"
			}
		},
		{
			SchedulingMessageId.BaseCalsOverwrittenByVirtPool,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_BASECALSOVERWRITTENBYVIRTPOOL"
			}
		},
		{
			SchedulingMessageId.ExtendLastUnits,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_EXTENDLASTUNITS"
			}
		},
		{
			SchedulingMessageId.WCResourceNameError,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_WCRESOURCENAMEERROR"
			}
		},
		{
			SchedulingMessageId.CanDeleteActualDate,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_CANDELETEACTUALDATE"
			}
		},
		{
			SchedulingMessageId.CanPinWithActExcOrOvertimeWork,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_CANPINWITHACTEXCOROVERTIMEWORK"
			}
		},
		{
			SchedulingMessageId.ChangingAnchoredDuration,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_CHANGINGANCHOREDDURATION"
			}
		},
		{
			SchedulingMessageId.FormulaEvaluationFailed,
			new SchedulingMessageInfo
			{
				SchedulingMessageToken = "SCHEDULING_MESSAGE_FORMULAEVALUATIONFAILED"
			}
		}
	};

	internal static void GetSchedulingErrorInfo(IPlatformContext context, SchedulingError schedulingError, int undoChangeNumber, IDictionary<string, object> scheduleErrorInfo)
	{
		if (schedulingError == null || schedulingError.errorId == SchedulingErrorId.NoError)
		{
			return;
		}
		if (context == null)
		{
			ULS.SendTraceTag(1714065u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "context is null here");
			return;
		}
		if (scheduleErrorInfo == null)
		{
			ULS.SendTraceTag(1714066u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "scheduleErrorInfo is null here");
			return;
		}
		if (!errorIdErrorInfoMap.TryGetValue(schedulingError.errorId, out var value))
		{
			context.Error.SendTraceTag(1410144u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "Unknown warning from the scheduling engine = {0}", schedulingError.errorId);
			SchedulingErrorInfo schedulingErrorInfo = new SchedulingErrorInfo();
			schedulingErrorInfo.SchedulingErrorAction = SchedulingErrorAction.AutoUndo;
			schedulingErrorInfo.SchedulingErrorToken = "SCHEDULING_GENERAL_ERROR";
			value = schedulingErrorInfo;
		}
		if (value.SchedulingErrorAction == SchedulingErrorAction.AutoUndo && undoChangeNumber == -1)
		{
			context.Error.SendTraceTag(1410145u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "Unknown warning from the scheduling engine = {0}. This is an AutoUndo error, but there is no explicit user change to undo.", schedulingError.errorId);
		}
		if (!scheduleErrorInfo.ContainsKey("messages"))
		{
			scheduleErrorInfo.Add("messages", new List<string>());
		}
		if (!scheduleErrorInfo.ContainsKey("mustAutoUndo"))
		{
			scheduleErrorInfo.Add("mustAutoUndo", false);
		}
		if (!scheduleErrorInfo.ContainsKey("isSavingBlocked"))
		{
			scheduleErrorInfo.Add("isSavingBlocked", false);
		}
		if (!scheduleErrorInfo.ContainsKey("undoChangeNumber"))
		{
			scheduleErrorInfo.Add("undoChangeNumber", 0);
		}
		context.Error.SendTraceTag(1622413u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Warning from the scheduling engine = {0}, token = {1}", schedulingError.errorId, value.SchedulingErrorToken);
		(scheduleErrorInfo["messages"] as IList<string>).Add(PSResourceManager.PSI.GetString(value.SchedulingErrorToken));
		scheduleErrorInfo["messages"] = (scheduleErrorInfo["messages"] as IList<string>).Distinct(StringComparer.Create(context.LanguageCulture, ignoreCase: true)).ToList();
		scheduleErrorInfo["mustAutoUndo"] = (bool.Parse(scheduleErrorInfo["mustAutoUndo"].ToString()) || value.SchedulingErrorAction == SchedulingErrorAction.AutoUndo) && undoChangeNumber != -1;
		scheduleErrorInfo["isSavingBlocked"] = bool.Parse(scheduleErrorInfo["isSavingBlocked"].ToString()) || value.SchedulingErrorAction == SchedulingErrorAction.BlockSave;
		scheduleErrorInfo["undoChangeNumber"] = (bool.Parse(scheduleErrorInfo["mustAutoUndo"].ToString()) ? new int?(undoChangeNumber) : ((int?)null));
	}

	internal static void GetSchedulingMessageInfo(IPlatformContext context, SchedulingMessage schedulingMessage, IDictionary<string, object> scheduleMessageInfo)
	{
		if (schedulingMessage == null || schedulingMessage.messageId == SchedulingMessageId.NoMessage)
		{
			return;
		}
		if (context == null)
		{
			ULS.SendTraceTag(1714067u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "context is null here");
			return;
		}
		if (scheduleMessageInfo == null)
		{
			ULS.SendTraceTag(1714068u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "scheduleMessageInfo is null here");
			return;
		}
		if (!messageIdMessageInfoMap.TryGetValue(schedulingMessage.messageId, out var value))
		{
			context.Error.SendTraceTag(1410146u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "Unknown message from the scheduling engine = {0}", schedulingMessage.messageId);
			SchedulingMessageInfo schedulingMessageInfo = new SchedulingMessageInfo();
			schedulingMessageInfo.SchedulingMessageToken = "SCHEDULING_UNKNOWN_MESSAGE";
			value = schedulingMessageInfo;
		}
		if (!scheduleMessageInfo.ContainsKey("messages"))
		{
			scheduleMessageInfo.Add("messages", new List<string>());
		}
		context.Error.SendTraceTag(1622414u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "Warning from the scheduling engine = {0}, token = {1}", schedulingMessage.messageId, value.SchedulingMessageToken);
		(scheduleMessageInfo["messages"] as IList<string>).Add(PSResourceManager.PSI.GetString(value.SchedulingMessageToken));
		scheduleMessageInfo["messages"] = (scheduleMessageInfo["messages"] as IList<string>).Distinct(StringComparer.Create(context.LanguageCulture, ignoreCase: true));
	}
}
