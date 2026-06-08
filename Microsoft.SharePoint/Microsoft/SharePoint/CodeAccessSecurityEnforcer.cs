using System;
using System.Collections;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Security.Policy;
using System.Web;

namespace Microsoft.SharePoint
{
	// Token: 0x02001259 RID: 4697
	internal class CodeAccessSecurityEnforcer
	{
		// Token: 0x0600BA49 RID: 47689 RVA: 0x004BA8F4 File Offset: 0x004B8AF4
		public static void EnsureCodeAccessSecurity(string appVrootPath)
		{
			string text = "WSS_ExecuteOnly";
			bool flag = false;
			PolicyLevel policyLevel = CodeAccessSecurityEnforcer.FindAppDomainPolicyLevel();
			if (policyLevel == null)
			{
				policyLevel = PolicyLevel.CreateAppDomainLevel();
				flag = true;
			}
			NamedPermissionSet namedPermissionSet = policyLevel.GetNamedPermissionSet(text);
			if (namedPermissionSet == null)
			{
				namedPermissionSet = CodeAccessSecurityEnforcer.CreateExecuteOnlyPermissionSet(text);
				policyLevel.AddNamedPermissionSet(namedPermissionSet);
			}
			CodeAccessSecurityEnforcer.AddUrlCodeGroup(policyLevel, CodeAccessSecurityEnforcer.MakeFileUrl(appVrootPath) + "/bin/*", namedPermissionSet, PolicyStatementAttribute.All);
			PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
			CodeAccessSecurityEnforcer.AddUrlCodeGroup(policyLevel, CodeAccessSecurityEnforcer.MakeFileUrl(appVrootPath) + "/_app_bin/*", permissionSet, PolicyStatementAttribute.All);
			if (flag)
			{
				AppDomain.CurrentDomain.SetAppDomainPolicy(policyLevel);
			}
		}

		// Token: 0x0600BA4A RID: 47690 RVA: 0x004BA97C File Offset: 0x004B8B7C
		private static string MakeFileUrl(string path)
		{
			Uri uri = new Uri(path);
			return uri.ToString();
		}

		// Token: 0x0600BA4B RID: 47691 RVA: 0x004BA998 File Offset: 0x004B8B98
		private static void AddUrlCodeGroup(PolicyLevel policyLevel, string membershipUrl, PermissionSet permSet, PolicyStatementAttribute attributes)
		{
			UrlMembershipCondition urlMembershipCondition = new UrlMembershipCondition(membershipUrl);
			PolicyStatement policyStatement = new PolicyStatement(permSet, attributes);
			CodeGroup codeGroup = new UnionCodeGroup(urlMembershipCondition, policyStatement);
			policyLevel.RootCodeGroup.AddChild(codeGroup);
		}

		// Token: 0x0600BA4C RID: 47692 RVA: 0x004BA9C8 File Offset: 0x004B8BC8
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.ControlPolicy)]
		private static PolicyLevel FindAppDomainPolicyLevel()
		{
			IEnumerator enumerator = SecurityManager.PolicyHierarchy();
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				PolicyLevel policyLevel = (PolicyLevel)obj;
				if (string.Compare(policyLevel.Label, "AppDomain", false, CultureInfo.InvariantCulture) == 0)
				{
					return policyLevel;
				}
			}
			return null;
		}

		// Token: 0x0600BA4D RID: 47693 RVA: 0x004BAA0C File Offset: 0x004B8C0C
		private static NamedPermissionSet CreateExecuteOnlyPermissionSet(string permSetName)
		{
			NamedPermissionSet namedPermissionSet = new NamedPermissionSet(permSetName, PermissionState.None);
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.Execution);
			namedPermissionSet.AddPermission(securityPermission);
			AspNetHostingPermission aspNetHostingPermission = new AspNetHostingPermission(AspNetHostingPermissionLevel.Minimal);
			namedPermissionSet.AddPermission(aspNetHostingPermission);
			return namedPermissionSet;
		}
	}
}
