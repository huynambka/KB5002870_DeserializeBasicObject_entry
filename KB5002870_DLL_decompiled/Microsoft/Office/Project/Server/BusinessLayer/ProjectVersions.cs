using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class ProjectVersions
{
	private IPlatformContext _context;

	private static readonly Guid BuildNumberRangeCheckKillSwitch = new Guid("3262d7ca-eaba-4b59-9a9e-ef0d52f3ff5a");

	public ProjectVersions(IPlatformContext context)
	{
		_context = context;
	}

	internal PSErrorID TryValidateVersions(string rawVersions)
	{
		if (string.IsNullOrWhiteSpace(rawVersions))
		{
			return PSErrorID.AdminNullProjectProfessionalVersions;
		}
		List<System.Version> list = ParseVersions(rawVersions);
		if (list.Count == 0)
		{
			return PSErrorID.AdminInvalidProjectProfessionalVersion;
		}
		if (list.Count > Microsoft.Office.Project.Server.Library.Admin.BaselineVersionsLookup.Count)
		{
			return PSErrorID.AdminTooManyProjectProfessionalVersions;
		}
		foreach (IGrouping<int, System.Version> item in from x in list
			group x by x.Major)
		{
			if (item.FirstOrDefault().Major != 16)
			{
				continue;
			}
			if (!SPKillSwitch.IsActivated(BuildNumberRangeCheckKillSwitch, "25/06/2018", "ProjectServer_BuildNumberRangeCheck"))
			{
				if (item.Count() > 3)
				{
					return PSErrorID.AdminTooManyProjectProfessionalVersions;
				}
				if (item.Distinct().Count() != item.Count())
				{
					return PSErrorID.AdminDuplicateProjectProfessionalMajorVersions;
				}
				if (item.Count() == 2 && (item.All((System.Version b) => IsP16O365Version(b)) || item.All((System.Version b) => IsProject2016(b)) || item.All((System.Version b) => IsProject2019(b))))
				{
					return PSErrorID.AdminDuplicateProjectProfessionalMajorVersions;
				}
				if (item.Count() == 3 && (!item.Any((System.Version b) => IsP16O365Version(b)) || !item.Any((System.Version b) => IsProject2016(b)) || !item.Any((System.Version b) => IsProject2019(b))))
				{
					return PSErrorID.AdminDuplicateProjectProfessionalMajorVersions;
				}
			}
			else
			{
				if (item.Count() > 2)
				{
					return PSErrorID.AdminTooManyProjectProfessionalVersions;
				}
				if (item.Distinct().Count() != item.Count())
				{
					return PSErrorID.AdminDuplicateProjectProfessionalMajorVersions;
				}
				if (item.Count() == 2 && (item.All((System.Version b) => IsP16O365Version(b)) || item.All((System.Version b) => !IsP16O365Version(b))))
				{
					return PSErrorID.AdminDuplicateProjectProfessionalMajorVersions;
				}
			}
		}
		foreach (System.Version item2 in list)
		{
			if (!IsSupportedVersion(item2))
			{
				return PSErrorID.AdminInvalidProjectProfessionalVersion;
			}
		}
		return PSErrorID.NoError;
	}

	internal bool ValidateWinProjVersion(string rawVersion)
	{
		System.Version version = ParseVersion(rawVersion);
		if (version != null)
		{
			string projectProfessionalMinimumBuildNumbers = _context.Dal.Operational.Admin.GetProjectProfessionalMinimumBuildNumbers();
			return ValidateWinprojVersionInternal(ParseVersions(projectProfessionalMinimumBuildNumbers), version);
		}
		return false;
	}

	internal bool ValidateWinprojVersionInternal(List<System.Version> enforceVersions, System.Version winprojVersion)
	{
		System.Version version = new System.Version();
		if (winprojVersion.Major == 16)
		{
			if (!SPKillSwitch.IsActivated(BuildNumberRangeCheckKillSwitch, "25/06/2018", "ProjectServer_BuildNumberRangeCheck"))
			{
				if (IsProject2016(winprojVersion))
				{
					version = enforceVersions.Where((System.Version b) => b.Major == 16 && IsProject2016(b)).FirstOrDefault() ?? GetMinSupportedVersion(winprojVersion);
					return winprojVersion >= version;
				}
				if (IsProject2019(winprojVersion))
				{
					version = enforceVersions.Where((System.Version b) => b.Major == 16 && IsProject2019(b)).FirstOrDefault() ?? GetMinSupportedVersion(winprojVersion);
					return winprojVersion >= version;
				}
				version = enforceVersions.Where((System.Version b) => b.Major == 16 && IsP16O365Version(b)).FirstOrDefault() ?? GetMinSupportedVersion(winprojVersion);
				return winprojVersion >= version;
			}
			if (IsP16O365Version(winprojVersion))
			{
				version = enforceVersions.Where((System.Version b) => b.Major == 16 && IsP16O365Version(b)).FirstOrDefault() ?? GetMinSupportedVersion(winprojVersion);
				return winprojVersion >= version;
			}
			version = enforceVersions.Where((System.Version b) => b.Major == 16 && !IsP16O365Version(b)).FirstOrDefault() ?? GetMinSupportedVersion(winprojVersion);
			return winprojVersion >= version;
		}
		return false;
	}

	internal bool IsSupportedVersion(System.Version version)
	{
		System.Version minSupportedVersion = GetMinSupportedVersion(version);
		if (minSupportedVersion != null)
		{
			return version >= minSupportedVersion;
		}
		return false;
	}

	internal System.Version GetMinSupportedVersion(System.Version version)
	{
		System.Version result = null;
		if (version.Major == 16)
		{
			result = ((!SPKillSwitch.IsActivated(BuildNumberRangeCheckKillSwitch, "25/06/2018", "ProjectServer_BuildNumberRangeCheck")) ? (IsProject2016(version) ? ((version >= Microsoft.Office.Project.Server.Library.Admin.BaselineVersionsLookup[Microsoft.Office.Project.Server.Library.Admin.BaselineVersions.P16Baseline]) ? version : Microsoft.Office.Project.Server.Library.Admin.BaselineVersionsLookup[Microsoft.Office.Project.Server.Library.Admin.BaselineVersions.P16Baseline]) : ((!IsProject2019(version)) ? ((version >= Microsoft.Office.Project.Server.Library.Admin.BaselineVersionsLookup[Microsoft.Office.Project.Server.Library.Admin.BaselineVersions.P16O365Baseline]) ? version : Microsoft.Office.Project.Server.Library.Admin.BaselineVersionsLookup[Microsoft.Office.Project.Server.Library.Admin.BaselineVersions.P16O365Baseline]) : ((version >= Microsoft.Office.Project.Server.Library.Admin.BaselineVersionsLookup[Microsoft.Office.Project.Server.Library.Admin.BaselineVersions.P19Baseline]) ? version : Microsoft.Office.Project.Server.Library.Admin.BaselineVersionsLookup[Microsoft.Office.Project.Server.Library.Admin.BaselineVersions.P19Baseline]))) : ((!IsP16O365Version(version)) ? ((version >= Microsoft.Office.Project.Server.Library.Admin.BaselineVersionsLookup[Microsoft.Office.Project.Server.Library.Admin.BaselineVersions.P16Baseline]) ? version : Microsoft.Office.Project.Server.Library.Admin.BaselineVersionsLookup[Microsoft.Office.Project.Server.Library.Admin.BaselineVersions.P16Baseline]) : ((version >= Microsoft.Office.Project.Server.Library.Admin.BaselineVersionsLookup[Microsoft.Office.Project.Server.Library.Admin.BaselineVersions.P16O365Baseline]) ? version : Microsoft.Office.Project.Server.Library.Admin.BaselineVersionsLookup[Microsoft.Office.Project.Server.Library.Admin.BaselineVersions.P16O365Baseline])));
		}
		return result;
	}

	private bool IsP16O365Version(System.Version version)
	{
		if (!SPKillSwitch.IsActivated(BuildNumberRangeCheckKillSwitch, "25/06/2018", "ProjectServer_BuildNumberRangeCheck"))
		{
			if (!IsProject2016(version))
			{
				return !IsProject2019(version);
			}
			return false;
		}
		return version.Build / 1000 >= 6;
	}

	private bool IsProject2016(System.Version version)
	{
		return version.Build <= 5999;
	}

	private bool IsProject2019(System.Version version)
	{
		if (version.Build >= 10336)
		{
			return version.Build <= 10699;
		}
		return false;
	}

	private List<System.Version> ParseVersions(string rawVersions)
	{
		List<System.Version> list = new List<System.Version>();
		rawVersions = rawVersions ?? string.Empty;
		string[] array = rawVersions.Split(',');
		foreach (string text in array)
		{
			System.Version result = new System.Version();
			if (System.Version.TryParse(text, out result))
			{
				list.Add(result);
				_context.SendTraceTag(20563597u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Verbose, "successfully parsed build version {0}", text);
			}
			else
			{
				_context.SendTraceTag(20563598u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Unexpected, "Unable to parse build version {0}", text);
			}
		}
		return list;
	}

	private System.Version ParseVersion(string rawVersion)
	{
		return ParseVersions(rawVersion)[0];
	}

	internal VersionsDataSet GetSupportedVersionDataset(string rawVersions)
	{
		VersionsDataSet versionsDataSet = new VersionsDataSet();
		foreach (System.Version item in ParseVersions(rawVersions))
		{
			System.Version minSupportedVersion = GetMinSupportedVersion(item);
			if (minSupportedVersion != null)
			{
				versionsDataSet.Versions.AddVersionsRow(minSupportedVersion.Major, minSupportedVersion.Minor, minSupportedVersion.Build, minSupportedVersion.Revision);
			}
		}
		return versionsDataSet;
	}

	internal string GetProjectProfessionalBuildNumbersString(VersionsDataSet versions)
	{
		if (versions == null || versions.Versions == null || versions.Versions.Rows == null || versions.Versions.Count <= 0)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder(versions.Versions.Count * 15);
		for (int i = 0; i < versions.Versions.Count; i++)
		{
			VersionsDataSet.VersionsRow versionsRow = versions.Versions[i];
			try
			{
				System.Version version = new System.Version(versionsRow.Major, versionsRow.Minor, versionsRow.Build, versionsRow.Revision);
				if (i > 0)
				{
					stringBuilder.Append(',');
				}
				stringBuilder.Append(version.ToString());
			}
			catch (Exception ex)
			{
				_context.Error.SendTraceTag(8263562u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Unexpected, "Parsing winproj build version - Major: {0} Minor: {1} Build: {2} Revision {3} - failed with exception {4}", versionsRow.Major, versionsRow.Minor, versionsRow.Build, versionsRow.Revision, ex);
				return string.Empty;
			}
		}
		return stringBuilder.ToString();
	}

	public VersionsDataSet GetProjectProfessionalMinimumBuildNumbers()
	{
		string projectProfessionalMinimumBuildNumbers = _context.Dal.Operational.Admin.GetProjectProfessionalMinimumBuildNumbers();
		return GetSupportedVersionDataset(projectProfessionalMinimumBuildNumbers);
	}

	internal VersionsDataSet GetVersionDataSetFromProjectProfessionalBuildNumbersString(string versionsStr)
	{
		VersionsDataSet versionsDataSet = new VersionsDataSet();
		if (!string.IsNullOrEmpty(versionsStr))
		{
			string[] array = versionsStr.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				try
				{
					System.Version version = new System.Version(array[i]);
					VersionsDataSet.VersionsRow versionsRow = versionsDataSet.Versions.NewVersionsRow();
					versionsRow.Major = version.Major;
					versionsRow.Minor = version.Minor;
					versionsRow.Build = version.Build;
					versionsRow.Revision = version.Revision;
					versionsDataSet.Versions.AddVersionsRow(versionsRow);
				}
				catch (Exception ex)
				{
					_context.Error.SendTraceTag(8263563u, ULSCat.msoulscat_PS_Administration, ULSTraceLevel.Unexpected, "Parsing winproj build version {0} failed with exception {1}", array[i], ex);
				}
			}
		}
		return versionsDataSet;
	}

	public void SetProjectProfessionalMinimumBuildNumbers(VersionsDataSet versions)
	{
		string projectProfessionalBuildNumbersString = GetProjectProfessionalBuildNumbersString(versions);
		PSErrorID pSErrorID = TryValidateVersions(projectProfessionalBuildNumbersString);
		if (pSErrorID != PSErrorID.NoError)
		{
			_context.Error.AddGeneralErrorTag(20563599u, ULSCat.msoulscat_PS_Administration, pSErrorID.ToString(), pSErrorID, projectProfessionalBuildNumbersString);
		}
		else
		{
			_context.Dal.Operational.Admin.SetProjectProfessionalMinimumBuildNumbers(projectProfessionalBuildNumbersString);
			_context.Error.SendEventTag(8263565u, ULSCat.msoulscat_PS_Administration, PSUlsEventID.AdminProjectProfessionalMinimumBuildNumbersChanged, projectProfessionalBuildNumbersString);
		}
	}
}
