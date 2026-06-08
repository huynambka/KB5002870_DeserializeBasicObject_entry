using System;
using System.Collections;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Security.Policy;
using System.Web;

namespace Microsoft.SharePoint;

internal class CodeAccessSecurityEnforcer
{
	public static void EnsureCodeAccessSecurity(string appVrootPath)
	{
		string text = "WSS_ExecuteOnly";
		bool flag = false;
		PolicyLevel policyLevel = FindAppDomainPolicyLevel();
		if (policyLevel == null)
		{
			policyLevel = PolicyLevel.CreateAppDomainLevel();
			flag = true;
		}
		NamedPermissionSet namedPermissionSet = policyLevel.GetNamedPermissionSet(text);
		if (namedPermissionSet == null)
		{
			namedPermissionSet = CreateExecuteOnlyPermissionSet(text);
			policyLevel.AddNamedPermissionSet(namedPermissionSet);
		}
		AddUrlCodeGroup(policyLevel, MakeFileUrl(appVrootPath) + "/bin/*", namedPermissionSet, PolicyStatementAttribute.All);
		PermissionSet permSet = new PermissionSet(PermissionState.Unrestricted);
		AddUrlCodeGroup(policyLevel, MakeFileUrl(appVrootPath) + "/_app_bin/*", permSet, PolicyStatementAttribute.All);
		if (flag)
		{
			AppDomain.CurrentDomain.SetAppDomainPolicy(policyLevel);
		}
	}

	private static string MakeFileUrl(string path)
	{
		Uri uri = new Uri(path);
		return uri.ToString();
	}

	private static void AddUrlCodeGroup(PolicyLevel policyLevel, string membershipUrl, PermissionSet permSet, PolicyStatementAttribute attributes)
	{
		UrlMembershipCondition membershipCondition = new UrlMembershipCondition(membershipUrl);
		PolicyStatement policy = new PolicyStatement(permSet, attributes);
		CodeGroup codeGroup = new UnionCodeGroup(membershipCondition, policy);
		policyLevel.RootCodeGroup.AddChild(codeGroup);
	}

	[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.ControlPolicy)]
	private static PolicyLevel FindAppDomainPolicyLevel()
	{
		IEnumerator enumerator = SecurityManager.PolicyHierarchy();
		while (enumerator.MoveNext())
		{
			PolicyLevel policyLevel = (PolicyLevel)enumerator.Current;
			if (string.Compare(policyLevel.Label, "AppDomain", ignoreCase: false, CultureInfo.InvariantCulture) == 0)
			{
				return policyLevel;
			}
		}
		return null;
	}

	private static NamedPermissionSet CreateExecuteOnlyPermissionSet(string permSetName)
	{
		NamedPermissionSet namedPermissionSet = new NamedPermissionSet(permSetName, PermissionState.None);
		SecurityPermission perm = new SecurityPermission(SecurityPermissionFlag.Execution);
		namedPermissionSet.AddPermission(perm);
		AspNetHostingPermission perm2 = new AspNetHostingPermission(AspNetHostingPermissionLevel.Minimal);
		namedPermissionSet.AddPermission(perm2);
		return namedPermissionSet;
	}
}
