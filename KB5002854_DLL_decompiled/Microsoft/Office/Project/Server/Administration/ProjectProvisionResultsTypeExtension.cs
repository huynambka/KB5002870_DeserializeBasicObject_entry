using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Administration;

internal static class ProjectProvisionResultsTypeExtension
{
	private const long SUCCESS_BITS = 16777215L;

	public const long FAILURE_BITS = 4278190080L;

	public static bool IsSuccess(this ProjectProvisionResultsType value)
	{
		return (value & (ProjectProvisionResultsType)(-16777216L)) == 0;
	}

	public static bool HasWarnings(this ProjectProvisionResultsType value)
	{
		if (value.IsSuccess())
		{
			return (value & (ProjectProvisionResultsType)16777215L) != 0;
		}
		return (value & (ProjectProvisionResultsType)(-16777216L) & ~ProjectProvisionResultsType.Failed) != 0;
	}

	public static IEnumerable<string> GetDetailedLocalizedStrings(this ProjectProvisionResultsType status, CultureInfo culture)
	{
		if (status.HasFlag(ProjectProvisionResultsType.PostProvisioningStepIsIncomplete))
		{
			yield return PrjAdminResourceManager.GetString("ProvStatus_PostProvisioningStepIsIncomplete", culture);
		}
		if (status.HasFlag(ProjectProvisionResultsType.BiCenterNotCreated))
		{
			yield return PrjAdminResourceManager.GetString("ProvStatus_BiCenterNotCreated", culture);
		}
	}

	public static string GetLocalizedStatusString(this ProjectProvisionResultsType status, CultureInfo culture)
	{
		if (status.IsSuccess())
		{
			if (!status.HasWarnings())
			{
				return PrjAdminResourceManager.GetString("ProvStatus_Provisioned", culture);
			}
			return PrjAdminResourceManager.GetString("ProvStatus_Provisioned_Warnings", culture);
		}
		return PrjAdminResourceManager.GetString("ProvStatus_Failed", culture);
	}
}
