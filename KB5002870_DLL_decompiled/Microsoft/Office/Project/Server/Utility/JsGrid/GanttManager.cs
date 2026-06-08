using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal class GanttManager
{
	public enum BarStyle
	{
		BaselineTask,
		BaselineMilestone,
		BaselineSummary,
		PreleveledTask,
		PreleveledMilestone,
		PreleveledSummary,
		NormalTask,
		Milestone,
		Progress,
		Delay,
		Slack,
		Slippage,
		SummaryTask,
		CriticalTask,
		CriticalProgress,
		ProjectSummary,
		GroupBySummary,
		SummaryProgress,
		ExternalTask,
		ExternalMilestone,
		Deliverable,
		Dependency,
		InactiveTask,
		InactiveMilestone,
		InactiveSummary,
		Manual,
		ManualMilestone,
		ManualSummaryRollup,
		ManualSummary,
		ManualStartOnly,
		ManualFinishOnly,
		StartOnlyMilestone,
		FinishOnlyMilestone,
		CriticalManualTask,
		ManualProgress,
		Deadline,
		EarlySchedule,
		LateSchedule,
		OldNormal,
		OldSummary,
		OldCritical,
		OldProgress,
		OldProjectSummary,
		OldMilestone,
		OldManual,
		OldManualFinishOnly,
		OldManualStartOnly,
		OldManualSummary,
		OldManualProgress,
		OldManualMilestone,
		NewNormal,
		NewSummary,
		NewCritical,
		NewProgress,
		NewProjectSummary,
		NewMilestone,
		NewManual,
		NewManualFinishOnly,
		NewManualStartOnly,
		NewManualSummary,
		NewManualProgress,
		NewManualMilestone,
		CustomDuration1,
		CustomDuration2,
		CustomDuration3,
		CustomDuration4,
		CustomDuration5,
		CustomDuration6,
		CustomDuration7,
		CustomDuration8,
		CustomDuration9,
		CustomDuration10
	}

	[Flags]
	internal enum GanttBarCondition
	{
		Milestone = 1,
		NotMilestone = 2,
		Summary = 4,
		NotSummary = 8,
		NotSubProj = 0x10,
		Critical = 0x20,
		ProjectSummary = 0x40,
		NotProjectSummary = 0x80,
		External = 0x100,
		Active = 0x200,
		NotActive = 0x400,
		Manual = 0x800,
		NotManual = 0x1000,
		Placeholder = 0x2000,
		NotPlaceholder = 0x4000,
		PlaceholderStart = 0x8000,
		PlaceholderFinish = 0x10000,
		Deliverable = 0x20000,
		Dependency = 0x40000,
		GroupBySummary = 0x80000,
		NotGroupBySummary = 0x100000,
		Normal = 0x1A
	}

	private class BarStyleInfo
	{
		public string StartField { get; set; }

		public string FinishField { get; set; }

		public GanttBarCondition Conditions { get; set; }

		public int LinkPriority { get; set; }
	}

	private static Color[] _ganttColorMap = new Color[19]
	{
		Color.FromArgb(43, 163, 173),
		Color.FromArgb(0),
		Color.FromArgb(255),
		Color.FromArgb(116, 204, 212),
		Color.FromArgb(59, 135, 212),
		Color.FromArgb(4343106),
		Color.FromArgb(8421504),
		Color.FromArgb(141, 190, 76),
		Color.FromArgb(138, 187, 237),
		Color.FromArgb(255, 166, 20),
		Color.FromArgb(206, 217, 232),
		Color.FromArgb(9452601),
		Color.FromArgb(116, 73, 148),
		Color.FromArgb(255, 0, 0),
		Color.FromArgb(192, 0, 0),
		Color.FromArgb(4547207),
		Color.FromArgb(23, 54, 93),
		Color.FromArgb(16776960),
		Color.FromArgb(16777215)
	};

	private static Dictionary<GanttBarCondition, IEnumerable<string>> _ganttBarConditionFields = new Dictionary<GanttBarCondition, IEnumerable<string>>
	{
		{
			GanttBarCondition.Milestone,
			new string[1] { "TASK_IS_MILESTONE" }
		},
		{
			GanttBarCondition.NotMilestone,
			new string[1] { "TASK_IS_MILESTONE" }
		},
		{
			GanttBarCondition.Summary,
			new string[1] { "TASK_IS_SUMMARY" }
		},
		{
			GanttBarCondition.NotSummary,
			new string[1] { "TASK_IS_SUMMARY" }
		},
		{
			GanttBarCondition.NotSubProj,
			new string[1] { "TASK_IS_SUBPROJ" }
		},
		{
			GanttBarCondition.Critical,
			new string[1] { "TASK_IS_CRITICAL" }
		},
		{
			GanttBarCondition.ProjectSummary,
			new string[1] { "TASK_IS_PROJECT_SUMMARY" }
		},
		{
			GanttBarCondition.NotProjectSummary,
			new string[1] { "TASK_IS_PROJECT_SUMMARY" }
		},
		{
			GanttBarCondition.External,
			new string[1] { "TASK_IS_EXTERNAL" }
		},
		{
			GanttBarCondition.Active,
			new string[1] { "TASK_IS_ACTIVE" }
		},
		{
			GanttBarCondition.NotActive,
			new string[1] { "TASK_IS_ACTIVE" }
		},
		{
			GanttBarCondition.Manual,
			new string[1] { "TASK_IS_MANUAL" }
		},
		{
			GanttBarCondition.NotManual,
			new string[1] { "TASK_IS_MANUAL" }
		},
		{
			GanttBarCondition.Placeholder,
			new string[3] { "TASK_START_DATE", "TASK_FINISH_DATE", "TASK_DUR" }
		},
		{
			GanttBarCondition.NotPlaceholder,
			new string[3] { "TASK_START_DATE", "TASK_FINISH_DATE", "TASK_DUR" }
		},
		{
			GanttBarCondition.PlaceholderStart,
			new string[2] { "TASK_START_DATE", "TASK_FINISH_DATE" }
		},
		{
			GanttBarCondition.PlaceholderFinish,
			new string[2] { "TASK_START_DATE", "TASK_FINISH_DATE" }
		},
		{
			GanttBarCondition.Deliverable,
			new string[1] { "TASK_COMMITMENT_TYPE" }
		},
		{
			GanttBarCondition.Dependency,
			new string[1] { "TASK_COMMITMENT_TYPE" }
		},
		{
			GanttBarCondition.GroupBySummary,
			new string[0]
		},
		{
			GanttBarCondition.NotGroupBySummary,
			new string[0]
		}
	};

	private static Dictionary<BarStyle, BarStyleInfo> _barStyleInfoMap = new Dictionary<BarStyle, BarStyleInfo>
	{
		{
			BarStyle.BaselineTask,
			new BarStyleInfo
			{
				StartField = "TB_BASE_START_0",
				FinishField = "TB_BASE_FINISH_0",
				Conditions = (GanttBarCondition.Normal | GanttBarCondition.NotPlaceholder),
				LinkPriority = 5
			}
		},
		{
			BarStyle.BaselineMilestone,
			new BarStyleInfo
			{
				StartField = "TB_BASE_FINISH_0",
				FinishField = "TB_BASE_FINISH_0",
				Conditions = (GanttBarCondition.Milestone | GanttBarCondition.Active | GanttBarCondition.NotPlaceholder),
				LinkPriority = 5
			}
		},
		{
			BarStyle.BaselineSummary,
			new BarStyleInfo
			{
				StartField = "TB_BASE_START_0",
				FinishField = "TB_BASE_FINISH_0",
				Conditions = (GanttBarCondition.Summary | GanttBarCondition.Active | GanttBarCondition.NotPlaceholder),
				LinkPriority = 5
			}
		},
		{
			BarStyle.PreleveledTask,
			new BarStyleInfo
			{
				StartField = "TASK_PRELEVELED_START",
				FinishField = "TASK_PRELEVELED_FINISH",
				Conditions = (GanttBarCondition.Normal | GanttBarCondition.Active | GanttBarCondition.NotPlaceholder),
				LinkPriority = 10
			}
		},
		{
			BarStyle.PreleveledMilestone,
			new BarStyleInfo
			{
				StartField = "TASK_PRELEVELED_FINISH",
				FinishField = "TASK_PRELEVELED_FINISH",
				Conditions = (GanttBarCondition.Milestone | GanttBarCondition.Active | GanttBarCondition.NotPlaceholder),
				LinkPriority = 10
			}
		},
		{
			BarStyle.PreleveledSummary,
			new BarStyleInfo
			{
				StartField = "TASK_PRELEVELED_START",
				FinishField = "TASK_PRELEVELED_FINISH",
				Conditions = (GanttBarCondition.Summary | GanttBarCondition.Active | GanttBarCondition.NotPlaceholder),
				LinkPriority = 10
			}
		},
		{
			BarStyle.NormalTask,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.Normal | GanttBarCondition.Active | GanttBarCondition.NotManual),
				LinkPriority = 100
			}
		},
		{
			BarStyle.Milestone,
			new BarStyleInfo
			{
				StartField = "TASK_FINISH_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.Milestone | GanttBarCondition.Active | GanttBarCondition.NotManual),
				LinkPriority = 100
			}
		},
		{
			BarStyle.Progress,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_COMPLETE_THROUGH",
				Conditions = (GanttBarCondition.Normal | GanttBarCondition.Active | GanttBarCondition.NotManual)
			}
		},
		{
			BarStyle.Delay,
			new BarStyleInfo
			{
				StartField = "TASK_EARLY_START",
				FinishField = "TASK_START_DATE",
				Conditions = (GanttBarCondition.Active | GanttBarCondition.NotPlaceholder)
			}
		},
		{
			BarStyle.Slack,
			new BarStyleInfo
			{
				StartField = "TASK_FINISH_DATE",
				FinishField = "TASK_LATE_FINISH",
				Conditions = (GanttBarCondition.Active | GanttBarCondition.NotPlaceholder)
			}
		},
		{
			BarStyle.Slippage,
			new BarStyleInfo
			{
				StartField = "TB_BASE_START_0",
				FinishField = "TASK_START_DATE",
				Conditions = (GanttBarCondition.Active | GanttBarCondition.NotPlaceholder)
			}
		},
		{
			BarStyle.SummaryTask,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.Summary | GanttBarCondition.Active | GanttBarCondition.NotManual),
				LinkPriority = 100
			}
		},
		{
			BarStyle.CriticalTask,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.Normal | GanttBarCondition.Critical | GanttBarCondition.NotPlaceholder),
				LinkPriority = 100
			}
		},
		{
			BarStyle.CriticalProgress,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_COMPLETE_THROUGH",
				Conditions = (GanttBarCondition.Normal | GanttBarCondition.Critical | GanttBarCondition.NotPlaceholder)
			}
		},
		{
			BarStyle.ProjectSummary,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.ProjectSummary | GanttBarCondition.NotPlaceholder),
				LinkPriority = 100
			}
		},
		{
			BarStyle.GroupBySummary,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = GanttBarCondition.GroupBySummary,
				LinkPriority = 100
			}
		},
		{
			BarStyle.SummaryProgress,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_COMPLETE_THROUGH",
				Conditions = (GanttBarCondition.ProjectSummary | GanttBarCondition.NotPlaceholder)
			}
		},
		{
			BarStyle.ExternalTask,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.NotMilestone | GanttBarCondition.External),
				LinkPriority = 100
			}
		},
		{
			BarStyle.ExternalMilestone,
			new BarStyleInfo
			{
				StartField = "TASK_FINISH_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.Milestone | GanttBarCondition.External | GanttBarCondition.NotPlaceholder),
				LinkPriority = 100
			}
		},
		{
			BarStyle.Deliverable,
			new BarStyleInfo
			{
				StartField = "TASK_COMMITMENT_START",
				FinishField = "TASK_COMMITMENT_FINISH",
				Conditions = GanttBarCondition.Deliverable
			}
		},
		{
			BarStyle.Dependency,
			new BarStyleInfo
			{
				StartField = "TASK_COMMITMENT_START",
				FinishField = "TASK_COMMITMENT_FINISH",
				Conditions = GanttBarCondition.Dependency
			}
		},
		{
			BarStyle.InactiveTask,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.Normal | GanttBarCondition.NotActive | GanttBarCondition.NotPlaceholder),
				LinkPriority = 100
			}
		},
		{
			BarStyle.InactiveMilestone,
			new BarStyleInfo
			{
				StartField = "TASK_FINISH_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.Milestone | GanttBarCondition.NotActive | GanttBarCondition.NotPlaceholder),
				LinkPriority = 100
			}
		},
		{
			BarStyle.InactiveSummary,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.Summary | GanttBarCondition.NotActive | GanttBarCondition.NotPlaceholder),
				LinkPriority = 100
			}
		},
		{
			BarStyle.Manual,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.Normal | GanttBarCondition.Active | GanttBarCondition.Manual),
				LinkPriority = 100
			}
		},
		{
			BarStyle.ManualMilestone,
			new BarStyleInfo
			{
				StartField = "TASK_FINISH_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.Milestone | GanttBarCondition.Active | GanttBarCondition.Manual | GanttBarCondition.NotPlaceholder),
				LinkPriority = 100
			}
		},
		{
			BarStyle.ManualSummaryRollup,
			new BarStyleInfo
			{
				StartField = "TASK_SCHED_START",
				FinishField = "TASK_SCHED_FINISH",
				Conditions = (GanttBarCondition.Summary | GanttBarCondition.Active | GanttBarCondition.Manual)
			}
		},
		{
			BarStyle.ManualSummary,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.Summary | GanttBarCondition.Active | GanttBarCondition.Manual | GanttBarCondition.NotPlaceholder),
				LinkPriority = 100
			}
		},
		{
			BarStyle.ManualStartOnly,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_START_DATE",
				Conditions = (GanttBarCondition.NotMilestone | GanttBarCondition.Manual | GanttBarCondition.PlaceholderStart),
				LinkPriority = 100
			}
		},
		{
			BarStyle.ManualFinishOnly,
			new BarStyleInfo
			{
				StartField = "TASK_FINISH_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.NotMilestone | GanttBarCondition.Manual | GanttBarCondition.PlaceholderFinish),
				LinkPriority = 100
			}
		},
		{
			BarStyle.StartOnlyMilestone,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_START_DATE",
				Conditions = (GanttBarCondition.Milestone | GanttBarCondition.Active | GanttBarCondition.Manual | GanttBarCondition.PlaceholderStart),
				LinkPriority = 100
			}
		},
		{
			BarStyle.FinishOnlyMilestone,
			new BarStyleInfo
			{
				StartField = "TASK_FINISH_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.Milestone | GanttBarCondition.Active | GanttBarCondition.Manual | GanttBarCondition.PlaceholderFinish),
				LinkPriority = 100
			}
		},
		{
			BarStyle.CriticalManualTask,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.Normal | GanttBarCondition.Critical | GanttBarCondition.Active | GanttBarCondition.Manual),
				LinkPriority = 100
			}
		},
		{
			BarStyle.ManualProgress,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_COMPLETE_THROUGH",
				Conditions = (GanttBarCondition.Normal | GanttBarCondition.Active | GanttBarCondition.Manual | GanttBarCondition.NotPlaceholder)
			}
		},
		{
			BarStyle.Deadline,
			new BarStyleInfo
			{
				StartField = "TASK_DEADLINE",
				FinishField = "TASK_DEADLINE",
				Conditions = (GanttBarCondition)0
			}
		},
		{
			BarStyle.EarlySchedule,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.Manual | GanttBarCondition.NotManual)
			}
		},
		{
			BarStyle.LateSchedule,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.Manual | GanttBarCondition.NotManual)
			}
		},
		{
			BarStyle.OldNormal,
			new BarStyleInfo
			{
				StartField = "TASK_SCHED_START_PREVIOUS",
				FinishField = "TASK_SCHED_FINISH_PREVIOUS",
				Conditions = (GanttBarCondition.Normal | GanttBarCondition.NotManual),
				LinkPriority = 20
			}
		},
		{
			BarStyle.OldSummary,
			new BarStyleInfo
			{
				StartField = "TASK_SCHED_START_PREVIOUS",
				FinishField = "TASK_SCHED_FINISH_PREVIOUS",
				Conditions = (GanttBarCondition.Summary | GanttBarCondition.NotManual),
				LinkPriority = 20
			}
		},
		{
			BarStyle.OldCritical,
			new BarStyleInfo
			{
				StartField = "TASK_SCHED_START_PREVIOUS",
				FinishField = "TASK_SCHED_FINISH_PREVIOUS",
				Conditions = (GanttBarCondition.Normal | GanttBarCondition.Critical | GanttBarCondition.NotPlaceholder),
				LinkPriority = 20
			}
		},
		{
			BarStyle.OldProgress,
			new BarStyleInfo
			{
				StartField = "TASK_SCHED_START_PREVIOUS",
				FinishField = "TASK_COMPLETE_THROUGH_PREVIOUS",
				Conditions = (GanttBarCondition.Normal | GanttBarCondition.NotManual)
			}
		},
		{
			BarStyle.OldProjectSummary,
			new BarStyleInfo
			{
				StartField = "TASK_SCHED_START_PREVIOUS",
				FinishField = "TASK_SCHED_FINISH_PREVIOUS",
				Conditions = (GanttBarCondition.ProjectSummary | GanttBarCondition.NotPlaceholder),
				LinkPriority = 20
			}
		},
		{
			BarStyle.OldMilestone,
			new BarStyleInfo
			{
				StartField = "TASK_SCHED_FINISH_PREVIOUS",
				FinishField = "TASK_SCHED_FINISH_PREVIOUS",
				Conditions = (GanttBarCondition.Milestone | GanttBarCondition.NotManual),
				LinkPriority = 20
			}
		},
		{
			BarStyle.OldManual,
			new BarStyleInfo
			{
				StartField = "TASK_SCHED_START_PREVIOUS",
				FinishField = "TASK_SCHED_FINISH_PREVIOUS",
				Conditions = (GanttBarCondition.Normal | GanttBarCondition.Manual),
				LinkPriority = 20
			}
		},
		{
			BarStyle.OldManualFinishOnly,
			new BarStyleInfo
			{
				StartField = "TASK_SCHED_FINISH_PREVIOUS",
				FinishField = "TASK_SCHED_FINISH_PREVIOUS",
				Conditions = (GanttBarCondition.NotMilestone | GanttBarCondition.Manual | GanttBarCondition.PlaceholderFinish),
				LinkPriority = 20
			}
		},
		{
			BarStyle.OldManualStartOnly,
			new BarStyleInfo
			{
				StartField = "TASK_SCHED_START_PREVIOUS",
				FinishField = "TASK_SCHED_START_PREVIOUS",
				Conditions = (GanttBarCondition.NotMilestone | GanttBarCondition.Manual | GanttBarCondition.PlaceholderStart),
				LinkPriority = 20
			}
		},
		{
			BarStyle.OldManualSummary,
			new BarStyleInfo
			{
				StartField = "TASK_SCHED_START_PREVIOUS",
				FinishField = "TASK_SCHED_FINISH_PREVIOUS",
				Conditions = (GanttBarCondition.Summary | GanttBarCondition.Manual | GanttBarCondition.NotPlaceholder),
				LinkPriority = 20
			}
		},
		{
			BarStyle.OldManualProgress,
			new BarStyleInfo
			{
				StartField = "TASK_SCHED_START_PREVIOUS",
				FinishField = "TASK_COMPLETE_THROUGH_PREVIOUS",
				Conditions = (GanttBarCondition.Normal | GanttBarCondition.Manual | GanttBarCondition.NotPlaceholder)
			}
		},
		{
			BarStyle.OldManualMilestone,
			new BarStyleInfo
			{
				StartField = "TASK_SCHED_FINISH_PREVIOUS",
				FinishField = "TASK_SCHED_FINISH_PREVIOUS",
				Conditions = (GanttBarCondition.Milestone | GanttBarCondition.Manual | GanttBarCondition.NotPlaceholder),
				LinkPriority = 20
			}
		},
		{
			BarStyle.NewNormal,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.Normal | GanttBarCondition.NotManual),
				LinkPriority = 100
			}
		},
		{
			BarStyle.NewSummary,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.Summary | GanttBarCondition.NotManual),
				LinkPriority = 100
			}
		},
		{
			BarStyle.NewCritical,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.Normal | GanttBarCondition.Critical | GanttBarCondition.NotPlaceholder),
				LinkPriority = 100
			}
		},
		{
			BarStyle.NewProgress,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_COMPLETE_THROUGH",
				Conditions = (GanttBarCondition.Normal | GanttBarCondition.NotManual)
			}
		},
		{
			BarStyle.NewProjectSummary,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.ProjectSummary | GanttBarCondition.NotPlaceholder),
				LinkPriority = 100
			}
		},
		{
			BarStyle.NewMilestone,
			new BarStyleInfo
			{
				StartField = "TASK_FINISH_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.Milestone | GanttBarCondition.NotManual),
				LinkPriority = 100
			}
		},
		{
			BarStyle.NewManual,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.Normal | GanttBarCondition.Manual),
				LinkPriority = 100
			}
		},
		{
			BarStyle.NewManualFinishOnly,
			new BarStyleInfo
			{
				StartField = "TASK_FINISH_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.NotMilestone | GanttBarCondition.Manual | GanttBarCondition.PlaceholderFinish),
				LinkPriority = 100
			}
		},
		{
			BarStyle.NewManualStartOnly,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_START_DATE",
				Conditions = (GanttBarCondition.NotMilestone | GanttBarCondition.Manual | GanttBarCondition.PlaceholderStart),
				LinkPriority = 100
			}
		},
		{
			BarStyle.NewManualSummary,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.Summary | GanttBarCondition.Manual | GanttBarCondition.NotPlaceholder),
				LinkPriority = 100
			}
		},
		{
			BarStyle.NewManualProgress,
			new BarStyleInfo
			{
				StartField = "TASK_START_DATE",
				FinishField = "TASK_COMPLETE_THROUGH",
				Conditions = (GanttBarCondition.Normal | GanttBarCondition.Manual | GanttBarCondition.NotPlaceholder)
			}
		},
		{
			BarStyle.NewManualMilestone,
			new BarStyleInfo
			{
				StartField = "TASK_FINISH_DATE",
				FinishField = "TASK_FINISH_DATE",
				Conditions = (GanttBarCondition.Milestone | GanttBarCondition.Manual | GanttBarCondition.NotPlaceholder),
				LinkPriority = 100
			}
		},
		{
			BarStyle.CustomDuration1,
			new BarStyleInfo
			{
				StartField = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START1.ToString(string.Empty, CultureInfo.InvariantCulture),
				FinishField = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH1.ToString(string.Empty, CultureInfo.InvariantCulture),
				Conditions = (GanttBarCondition)0,
				LinkPriority = 3
			}
		},
		{
			BarStyle.CustomDuration2,
			new BarStyleInfo
			{
				StartField = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START2.ToString(string.Empty, CultureInfo.InvariantCulture),
				FinishField = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH2.ToString(string.Empty, CultureInfo.InvariantCulture),
				Conditions = (GanttBarCondition)0,
				LinkPriority = 3
			}
		},
		{
			BarStyle.CustomDuration3,
			new BarStyleInfo
			{
				StartField = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START3.ToString(string.Empty, CultureInfo.InvariantCulture),
				FinishField = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH3.ToString(string.Empty, CultureInfo.InvariantCulture),
				Conditions = (GanttBarCondition)0,
				LinkPriority = 3
			}
		},
		{
			BarStyle.CustomDuration4,
			new BarStyleInfo
			{
				StartField = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START4.ToString(string.Empty, CultureInfo.InvariantCulture),
				FinishField = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH4.ToString(string.Empty, CultureInfo.InvariantCulture),
				Conditions = (GanttBarCondition)0,
				LinkPriority = 3
			}
		},
		{
			BarStyle.CustomDuration5,
			new BarStyleInfo
			{
				StartField = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START5.ToString(string.Empty, CultureInfo.InvariantCulture),
				FinishField = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH5.ToString(string.Empty, CultureInfo.InvariantCulture),
				Conditions = (GanttBarCondition)0,
				LinkPriority = 3
			}
		},
		{
			BarStyle.CustomDuration6,
			new BarStyleInfo
			{
				StartField = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START6.ToString(string.Empty, CultureInfo.InvariantCulture),
				FinishField = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH6.ToString(string.Empty, CultureInfo.InvariantCulture),
				Conditions = (GanttBarCondition)0,
				LinkPriority = 3
			}
		},
		{
			BarStyle.CustomDuration7,
			new BarStyleInfo
			{
				StartField = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START7.ToString(string.Empty, CultureInfo.InvariantCulture),
				FinishField = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH7.ToString(string.Empty, CultureInfo.InvariantCulture),
				Conditions = (GanttBarCondition)0,
				LinkPriority = 3
			}
		},
		{
			BarStyle.CustomDuration8,
			new BarStyleInfo
			{
				StartField = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START8.ToString(string.Empty, CultureInfo.InvariantCulture),
				FinishField = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH8.ToString(string.Empty, CultureInfo.InvariantCulture),
				Conditions = (GanttBarCondition)0,
				LinkPriority = 3
			}
		},
		{
			BarStyle.CustomDuration9,
			new BarStyleInfo
			{
				StartField = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START9.ToString(string.Empty, CultureInfo.InvariantCulture),
				FinishField = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH9.ToString(string.Empty, CultureInfo.InvariantCulture),
				Conditions = (GanttBarCondition)0,
				LinkPriority = 3
			}
		},
		{
			BarStyle.CustomDuration10,
			new BarStyleInfo
			{
				StartField = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START10.ToString(string.Empty, CultureInfo.InvariantCulture),
				FinishField = CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH10.ToString(string.Empty, CultureInfo.InvariantCulture),
				Conditions = (GanttBarCondition)0,
				LinkPriority = 3
			}
		}
	};

	private static Dictionary<string, string> _taskFieldToAssignFieldMap = new Dictionary<string, string>
	{
		{ "TASK_START_DATE", "ASSN_START_DATE" },
		{ "TASK_FINISH_DATE", "ASSN_FINISH_DATE" },
		{ "TASK_COMPLETE_THROUGH", "ASSN_STOP_DATE" },
		{ "TB_BASE_START_0", "AB_BASE_START_0" },
		{ "TB_BASE_FINISH_0", "AB_BASE_FINISH_0" },
		{
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START1.ToString(string.Empty, CultureInfo.InvariantCulture),
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START1.ToString(string.Empty, CultureInfo.InvariantCulture)
		},
		{
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH1.ToString(string.Empty, CultureInfo.InvariantCulture),
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH1.ToString(string.Empty, CultureInfo.InvariantCulture)
		},
		{
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START2.ToString(string.Empty, CultureInfo.InvariantCulture),
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START2.ToString(string.Empty, CultureInfo.InvariantCulture)
		},
		{
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH2.ToString(string.Empty, CultureInfo.InvariantCulture),
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH2.ToString(string.Empty, CultureInfo.InvariantCulture)
		},
		{
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START3.ToString(string.Empty, CultureInfo.InvariantCulture),
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START3.ToString(string.Empty, CultureInfo.InvariantCulture)
		},
		{
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH3.ToString(string.Empty, CultureInfo.InvariantCulture),
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH3.ToString(string.Empty, CultureInfo.InvariantCulture)
		},
		{
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START4.ToString(string.Empty, CultureInfo.InvariantCulture),
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START4.ToString(string.Empty, CultureInfo.InvariantCulture)
		},
		{
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH4.ToString(string.Empty, CultureInfo.InvariantCulture),
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH4.ToString(string.Empty, CultureInfo.InvariantCulture)
		},
		{
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START5.ToString(string.Empty, CultureInfo.InvariantCulture),
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START5.ToString(string.Empty, CultureInfo.InvariantCulture)
		},
		{
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH5.ToString(string.Empty, CultureInfo.InvariantCulture),
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH5.ToString(string.Empty, CultureInfo.InvariantCulture)
		},
		{
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START6.ToString(string.Empty, CultureInfo.InvariantCulture),
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START6.ToString(string.Empty, CultureInfo.InvariantCulture)
		},
		{
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH6.ToString(string.Empty, CultureInfo.InvariantCulture),
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH6.ToString(string.Empty, CultureInfo.InvariantCulture)
		},
		{
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START7.ToString(string.Empty, CultureInfo.InvariantCulture),
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START7.ToString(string.Empty, CultureInfo.InvariantCulture)
		},
		{
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH7.ToString(string.Empty, CultureInfo.InvariantCulture),
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH7.ToString(string.Empty, CultureInfo.InvariantCulture)
		},
		{
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START8.ToString(string.Empty, CultureInfo.InvariantCulture),
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START8.ToString(string.Empty, CultureInfo.InvariantCulture)
		},
		{
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH8.ToString(string.Empty, CultureInfo.InvariantCulture),
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH8.ToString(string.Empty, CultureInfo.InvariantCulture)
		},
		{
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START9.ToString(string.Empty, CultureInfo.InvariantCulture),
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START9.ToString(string.Empty, CultureInfo.InvariantCulture)
		},
		{
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH9.ToString(string.Empty, CultureInfo.InvariantCulture),
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH9.ToString(string.Empty, CultureInfo.InvariantCulture)
		},
		{
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_START10.ToString(string.Empty, CultureInfo.InvariantCulture),
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_START10.ToString(string.Empty, CultureInfo.InvariantCulture)
		},
		{
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_FINISH10.ToString(string.Empty, CultureInfo.InvariantCulture),
			CustomField.LOCAL_CUSTOM_FIELD_MD_PROP_UID_TASK_ASSIGNMENT_FINISH10.ToString(string.Empty, CultureInfo.InvariantCulture)
		}
	};

	private static Dictionary<BarStyle, BarStyleInfo> _barStyleInfoMapForTasks = _barStyleInfoMap;

	private static Dictionary<BarStyle, BarStyleInfo> _barStyleInfoMapForAssignments = _barStyleInfoMap.ToDictionary((KeyValuePair<BarStyle, BarStyleInfo> entry) => entry.Key, (KeyValuePair<BarStyle, BarStyleInfo> entry) => new BarStyleInfo
	{
		StartField = (_taskFieldToAssignFieldMap.ContainsKey(entry.Value.StartField) ? _taskFieldToAssignFieldMap[entry.Value.StartField] : entry.Value.StartField),
		FinishField = (_taskFieldToAssignFieldMap.ContainsKey(entry.Value.FinishField) ? _taskFieldToAssignFieldMap[entry.Value.FinishField] : entry.Value.FinishField),
		Conditions = entry.Value.Conditions
	});

	private static HashSet<string> _fieldsUsedByGantt = _barStyleInfoMap.Values.Select((BarStyleInfo val) => val.StartField).Concat(_barStyleInfoMap.Values.Select((BarStyleInfo val) => val.FinishField)).Concat(_taskFieldToAssignFieldMap.Values)
		.Concat(_ganttBarConditionFields.Values.SelectMany((IEnumerable<string> val) => val))
		.ToSet();

	public GanttStyleInfo StyleInfo { get; private set; }

	public HashSet<string> RequiredFields { get; private set; }

	public GanttBarCondition RequiredConditions { get; private set; }

	public IDictionary<BarStyle, GanttBarCondition> BarStyleConditionsMap { get; private set; }

	public static Color[] GanttColorMap => _ganttColorMap;

	public static bool IsFieldNeededForGantt(string fieldKey)
	{
		return _fieldsUsedByGantt.Contains(fieldKey);
	}

	public void Populate(TableQueryInfo tableInfo, Guid ganttSchemeUid)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected O, but got Unknown
		StyleInfo = new GanttStyleInfo();
		RequiredFields = new HashSet<string>();
		BarStyleConditionsMap = new Dictionary<BarStyle, GanttBarCondition>();
		GanttSettingsDataSet specifiedGanttSettingsForGridDS = new Microsoft.Office.Project.Server.BusinessLayer.Admin(tableInfo.Context).GetSpecifiedGanttSettingsForGridDS(ganttSchemeUid);
		Dictionary<BarStyle, BarStyleInfo> dictionary = ((tableInfo.GanttSource == TableQueryInfo.GanttSourceType.Task) ? _barStyleInfoMapForTasks : _barStyleInfoMapForAssignments);
		foreach (GanttSettingsDataSet.GanttSettingsRow row in specifiedGanttSettingsForGridDS.GanttSettings.Rows)
		{
			if (row.WGANTT_SHOW != 0)
			{
				BarStyle wGANTT_STYLE_ID = (BarStyle)row.WGANTT_STYLE_ID;
				BarStyleInfo barStyleInfo = dictionary[wGANTT_STYLE_ID];
				BarStyleConditionsMap[wGANTT_STYLE_ID] = barStyleInfo.Conditions;
				if (wGANTT_STYLE_ID != BarStyle.GroupBySummary)
				{
					BarStyleConditionsMap[wGANTT_STYLE_ID] |= GanttBarCondition.NotGroupBySummary;
				}
				StyleInfo.AddBarStyle(new GanttBarStyle((object)wGANTT_STYLE_ID, (BarShape)row.WGANTT_BAR_TYPE, _ganttColorMap[row.WGANTT_BAR_COLOR], (BarPattern)row.WGANTT_BAR_PATTERN, (BarEndShape)row.WGANTT_START_SHAPE, _ganttColorMap[row.WGANTT_START_COLOR], (BarShapePattern)0, (BarEndShape)row.WGANTT_END_SHAPE, _ganttColorMap[row.WGANTT_END_COLOR], (BarShapePattern)0, barStyleInfo.StartField, barStyleInfo.FinishField, barStyleInfo.LinkPriority));
				RequiredFields.Add(barStyleInfo.StartField);
				RequiredFields.Add(barStyleInfo.FinishField);
				RequiredConditions |= barStyleInfo.Conditions;
			}
		}
		foreach (GanttBarCondition value in Enum.GetValues(typeof(GanttBarCondition)))
		{
			if ((RequiredConditions & value) == value && _ganttBarConditionFields.ContainsKey(value))
			{
				RequiredFields.UnionWith(_ganttBarConditionFields[value]);
			}
		}
		StyleInfo.FieldKeyRedrawFilter = RequiredFields;
		if (tableInfo.LinksEnabled)
		{
			StyleInfo.FieldKeyRedrawFilter = StyleInfo.FieldKeyRedrawFilter.Concat(new string[1] { tableInfo.ImportantColumnNames[TableQueryInfo.ImportantColumn.Predecessors] }).ToArray();
		}
	}
}
