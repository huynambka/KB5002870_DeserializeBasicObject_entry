using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Project.Server.Library;

public class Admin
{
	[ClientCallableType(ServerTypeId = "956102a2-1ffd-4f35-b270-eea2d9d0d560", ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful))]
	public enum ReportingTimephasedMode
	{
		Disabled,
		Daily,
		Weekly,
		Monthly,
		FiscalYear
	}

	public enum ArchiveOpcode
	{
		None,
		Projects,
		Resources,
		CustomFields,
		EnterpriseGlobal,
		SystemSettings,
		Categories,
		ViewDefinitions
	}

	public enum BaselineVersions
	{
		P16Baseline,
		P19Baseline,
		P16O365Baseline
	}

	[Flags]
	public enum UserSyncSettings
	{
		Enabled = 0,
		DisablePWA = 1,
		DisablePWS = 2,
		[PSObsolete]
		DisableEmailSync = 3,
		[PSObsolete]
		DisableAll = 4,
		DisableVisbilityProjects = 8,
		DisableEverything = 0xFF
	}

	public const string SiteIDParameter = "siteId";

	public const string LogLevelManager = "LogLevelManager";

	private static readonly char[] _InvalidVersionNameCharacters = new char[14]
	{
		'/', '\\', '"', ':', ';', '<', '>', '|', ',', '.',
		'\'', '?', '*', '#'
	};

	private static readonly char[] _InvalidSecurityNameCharacters = new char[2] { '[', ']' };

	public static readonly Guid PublishedVersionGuid = new Guid("{C171F99F-E955-43B8-851B-2C775D91C4EC}");

	public static readonly Guid WorkingVersionGuid = new Guid("{34E87EEE-A225-486B-BCC5-82EAD4B18C7C}");

	public static readonly Guid GenericGroupSchemeUid = new Guid("{00003F24-E40C-4345-982A-E383A88C3DE1}");

	internal static readonly Guid ProjectServerSystemAccountResUid = new Guid("0000DE44-D02C-4F5C-98B5-D373C77471C6");

	public static Dictionary<BaselineVersions, System.Version> BaselineVersionsLookup = new Dictionary<BaselineVersions, System.Version>
	{
		{
			BaselineVersions.P16Baseline,
			new System.Version(16, 0, 4266, 1000)
		},
		{
			BaselineVersions.P19Baseline,
			new System.Version(16, 0, 10336, 10000)
		},
		{
			BaselineVersions.P16O365Baseline,
			new System.Version(16, 0, 6741, 2071)
		}
	};

	public static char[] InvalidVersionNameCharacters()
	{
		return (char[])_InvalidVersionNameCharacters.Clone();
	}

	public static char[] InvalidSecurityNameCharacters()
	{
		return (char[])_InvalidSecurityNameCharacters.Clone();
	}
}
