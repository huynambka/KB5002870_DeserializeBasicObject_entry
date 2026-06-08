using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Microsoft.Office.Project.Server.Library;

public static class AppPermissions
{
	public enum Scope
	{
		Administrative,
		BasicProjectAll,
		BasicProjectSpecific,
		EnterpriseResources,
		Statusing,
		Reporting,
		Workflow
	}

	[Flags]
	public enum Right
	{
		None = 0,
		Manage = 1,
		Read = 2,
		Write = 4,
		SubmitStatus = 8,
		Elevate = 0x10,
		BypassDelegate = 0x20,
		AllRights = 0x3F
	}

	public const string SPProjectServerAppPermissionProviderTypeId = "99dce5f7-7743-4b6d-89d4-5bfbbbc2ef63";

	public const string SPProjectSiteFeatureId = "697C64B9-3DFF-4981-9394-0A62632120EC";

	internal static Lazy<Dictionary<Scope, string>> AppPermissionTypeScope = new Lazy<Dictionary<Scope, string>>(() => new Dictionary<Scope, string>
	{
		{
			Scope.Administrative,
			"http://sharepoint/projectserver"
		},
		{
			Scope.BasicProjectAll,
			"http://sharepoint/projectserver/projects"
		},
		{
			Scope.BasicProjectSpecific,
			"http://sharepoint/projectserver/projects/project"
		},
		{
			Scope.EnterpriseResources,
			"http://sharepoint/projectserver/enterpriseresources"
		},
		{
			Scope.Statusing,
			"http://sharepoint/projectserver/statusing"
		},
		{
			Scope.Reporting,
			"http://sharepoint/projectserver/reporting"
		},
		{
			Scope.Workflow,
			"http://sharepoint/projectserver/workflow"
		}
	});

	internal static Lazy<Dictionary<Scope, List<Right>>> AppPermissionTypeRight = new Lazy<Dictionary<Scope, List<Right>>>(() => new Dictionary<Scope, List<Right>>
	{
		{
			Scope.Administrative,
			new List<Right> { Right.Manage }
		},
		{
			Scope.BasicProjectAll,
			new List<Right>
			{
				Right.Read,
				Right.Write
			}
		},
		{
			Scope.BasicProjectSpecific,
			new List<Right>
			{
				Right.Read,
				Right.Write
			}
		},
		{
			Scope.EnterpriseResources,
			new List<Right>
			{
				Right.Read,
				Right.Write,
				Right.BypassDelegate
			}
		},
		{
			Scope.Statusing,
			new List<Right> { Right.SubmitStatus }
		},
		{
			Scope.Reporting,
			new List<Right> { Right.Read }
		},
		{
			Scope.Workflow,
			new List<Right> { Right.Elevate }
		}
	});

	private static IEnumerable<Right> GetMaskedRights()
	{
		yield return Right.None;
		yield return Right.AllRights;
	}

	private static IEnumerable<Right> GetValidRights()
	{
		return Enum.GetValues(typeof(Right)).Cast<Right>().Except(GetMaskedRights());
	}

	private static List<Right> GetAllRightsGranted(int perm)
	{
		Right grantedRights = (Right)perm;
		return (from r in GetValidRights()
			where grantedRights.HasFlag(r)
			select r).ToList();
	}

	public static Right GetAppPermissionRightFromStr(string right)
	{
		if (!Enum.TryParse<Right>(right, out var result))
		{
			throw new ArgumentException("Invalid right", "right");
		}
		return result;
	}

	public static void ValidatePermForScope(Scope appPermissionType, int permKind)
	{
		List<Right> allRightsGranted = GetAllRightsGranted(permKind);
		string text = string.Empty;
		foreach (Right item in allRightsGranted)
		{
			if (!AppPermissionTypeRight.Value[appPermissionType].Contains(item))
			{
				text += string.Format(CultureInfo.InvariantCulture, "Invalid Permission Type: {0} Specified for Scope: {1}. ", new object[2]
				{
					item.ToString(),
					AppPermissionTypeScope.Value[appPermissionType]
				});
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			throw new ArgumentException(text, "permKind");
		}
	}
}
