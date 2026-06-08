using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Project.Server.Library;

public class Project
{
	[ClientCallableType(Name = "ProjectUtilizationType", ServerTypeId = "EC659898-3253-435E-ABB2-4EAE712599FA")]
	public enum UtilizationType
	{
		ProjectPlan,
		ResourceEngagements,
		ProjectPlanUntil
	}

	[ClientCallableType(ServerTypeId = "938B8657-A40B-42F9-B42A-6246AB4286B1")]
	public enum ProjectType
	{
		MinRequestValue = 0,
		[ClientCallableMember(Name = "NotSpecified")]
		Void = -1,
		Project = 0,
		Template = 1,
		Global = 2,
		ResGlobal = 3,
		LightWeightProject = 4,
		InsertedProject = 5,
		MasterProject = 6,
		TimesheetAdminProject = 7,
		NewProject = 100,
		NewTemplate = 101,
		NewGlobal = 102,
		NewResGlobal = 103,
		InactiveProject = 1000,
		InactiveTemplate = 1001,
		InactiveGlobal = 1002,
		NewOffset = 100,
		InactiveOffset = 1000,
		MaxRequestValue = 101
	}

	public enum CurrencySymbolPosition
	{
		Before,
		After,
		BeforeWithSpace,
		AfterWithSpace
	}

	[ClientCallableType(ServerTypeId = "E7545CFC-DBF7-4671-A17E-A938AFC5E704")]
	public enum WorkFormat
	{
		Minute = 1,
		Hour,
		Day,
		Week,
		Month
	}

	[Flags]
	public enum StaleFlags
	{
		WBS = 1,
		EarnedValue = 2,
		Rollups = 4,
		SubProjectPublish = 8,
		Calcs = 0x10,
		GhostTasks = 0x20
	}

	public enum ProjectRelationship
	{
		InWorkingMaster = 1,
		InPublishedMaster
	}

	public static readonly int MAX_PROJECT_NAME_LEN = 200;

	private static readonly char[] _InvalidCharacters = new char[18]
	{
		'\'', '#', ':', ';', '<', '>', '/', '|', '?', '\\',
		'.', '*', '"', '~', '%', '{', '}', '+'
	};

	public static readonly int MIN_CURRENCY_DIGITS = 0;

	public static readonly int MAX_CURRENCY_DIGITS = 2;

	public static readonly int MIN_CRITICAL_SLACK_LIMIT = 0;

	public static readonly int MAX_CRITICAL_SLACK_LIMIT = 9999;

	public static readonly int MAX_CURRENCY_SYMBOL_LENGTH = 7;

	public static readonly int CurrencyCodeLength = 3;

	private static readonly ProjectType[] _PublishableProjects = new ProjectType[3]
	{
		ProjectType.MasterProject,
		ProjectType.InsertedProject,
		ProjectType.MinRequestValue
	};

	public static char[] InvalidCharacters()
	{
		return (char[])_InvalidCharacters.Clone();
	}

	public static ProjectType[] PublishableProjects()
	{
		return (ProjectType[])_PublishableProjects.Clone();
	}
}
