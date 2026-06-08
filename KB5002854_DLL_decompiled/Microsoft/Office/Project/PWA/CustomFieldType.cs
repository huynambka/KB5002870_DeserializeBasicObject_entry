using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CustomFieldType
{
	public enum SummaryRollupType
	{
		pjSummaryRollupMax,
		pjSummaryRollupMin,
		pjSummaryRollupCount,
		pjSummaryRollupSum,
		pjSummaryRollupAvg,
		pjSummaryRollupAvgSublevel,
		pjSummaryRollupCountSublevel,
		pjSummaryRollupCountNonSumm,
		pjSummaryRollupStdDev,
		pjSummaryRollupFormula
	}

	public enum FlagRollupType
	{
		pjOr,
		pjAnd
	}

	public enum AttributeOptions
	{
		None,
		SingleLine,
		MultiLine,
		Lookup,
		Formula
	}

	public enum SummaryCalcOptions
	{
		None,
		Rollup,
		Formula
	}

	public enum AssignmentCalcOptions
	{
		None,
		Rolldown
	}

	public enum BuiltInType
	{
		Rbs,
		ProjectDepartments,
		ResourceDepartments,
		CostType,
		TeamMembership,
		State
	}
}
