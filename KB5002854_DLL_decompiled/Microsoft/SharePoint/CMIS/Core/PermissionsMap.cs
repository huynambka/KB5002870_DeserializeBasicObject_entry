using System;
using System.Collections.Generic;
using Microsoft.SharePoint.CMIS.Data;

namespace Microsoft.SharePoint.CMIS.Core;

internal static class PermissionsMap
{
	private static readonly Dictionary<enumAllowableActionsKey, SPBasePermissions> requiredPermissionsMap = InitializeRequiredPermissionsMap();

	private static Dictionary<enumAllowableActionsKey, SPBasePermissions> InitializeRequiredPermissionsMap()
	{
		Dictionary<enumAllowableActionsKey, SPBasePermissions> dictionary = new Dictionary<enumAllowableActionsKey, SPBasePermissions>();
		dictionary[(enumAllowableActionsKey)0] = (SPBasePermissions)0;
		dictionary[(enumAllowableActionsKey)1] = (SPBasePermissions)65536;
		dictionary[(enumAllowableActionsKey)2] = (SPBasePermissions)65536;
		dictionary[(enumAllowableActionsKey)3] = (SPBasePermissions)65536;
		dictionary[(enumAllowableActionsKey)4] = (SPBasePermissions)2;
		dictionary[(enumAllowableActionsKey)5] = (SPBasePermissions)2;
		dictionary[(enumAllowableActionsKey)6] = (SPBasePermissions)0;
		dictionary[(enumAllowableActionsKey)7] = (SPBasePermissions)0;
		dictionary[(enumAllowableActionsKey)8] = (SPBasePermissions)1;
		dictionary[(enumAllowableActionsKey)9] = (SPBasePermissions)1;
		dictionary[(enumAllowableActionsKey)10] = (SPBasePermissions)4;
		dictionary[(enumAllowableActionsKey)11] = (SPBasePermissions)4;
		dictionary[(enumAllowableActionsKey)12] = (SPBasePermissions)1;
		dictionary[(enumAllowableActionsKey)13] = (SPBasePermissions)1;
		dictionary[(enumAllowableActionsKey)14] = (SPBasePermissions)8;
		dictionary[(enumAllowableActionsKey)15] = (SPBasePermissions)8;
		dictionary[(enumAllowableActionsKey)16] = (SPBasePermissions)4;
		dictionary[(enumAllowableActionsKey)17] = (SPBasePermissions)0;
		dictionary[(enumAllowableActionsKey)18] = (SPBasePermissions)0;
		dictionary[(enumAllowableActionsKey)19] = (SPBasePermissions)0;
		dictionary[(enumAllowableActionsKey)20] = (SPBasePermissions)0;
		dictionary[(enumAllowableActionsKey)21] = (SPBasePermissions)0;
		dictionary[(enumAllowableActionsKey)22] = (SPBasePermissions)4;
		dictionary[(enumAllowableActionsKey)23] = (SPBasePermissions)256;
		dictionary[(enumAllowableActionsKey)24] = (SPBasePermissions)4;
		dictionary[(enumAllowableActionsKey)25] = (SPBasePermissions)64;
		dictionary[(enumAllowableActionsKey)26] = (SPBasePermissions)0;
		dictionary[(enumAllowableActionsKey)27] = (SPBasePermissions)0;
		dictionary[(enumAllowableActionsKey)28] = (SPBasePermissions)0;
		dictionary[(enumAllowableActionsKey)29] = (SPBasePermissions)0;
		dictionary[(enumAllowableActionsKey)30] = (SPBasePermissions)0;
		dictionary[(enumAllowableActionsKey)31] = (SPBasePermissions)0;
		dictionary[(enumAllowableActionsKey)32] = (SPBasePermissions)4611686018427387904L;
		dictionary[(enumAllowableActionsKey)33] = (SPBasePermissions)33554432;
		return dictionary;
	}

	public static IEnumerable<SPBasePermissions> GetMappedSPBasePermissions()
	{
		foreach (SPBasePermissions perms in requiredPermissionsMap.Values)
		{
			if ((long)perms != 0)
			{
				yield return perms;
			}
		}
	}

	public static IEnumerable<enumAllowableActionsKey> GeAlloweableActionsKeys()
	{
		foreach (enumAllowableActionsKey key in requiredPermissionsMap.Keys)
		{
			if ((long)requiredPermissionsMap[key] != 0)
			{
				yield return key;
			}
		}
	}

	public static bool IsActionAllowed(enumAllowableActionsKey action, SPSecurableObject theObject)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I8
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (theObject == null)
		{
			throw new ArgumentNullException("theObject");
		}
		SPBasePermissions val = requiredPermissionsMap[action];
		if ((long)val != 0)
		{
			return theObject.DoesUserHavePermissions(val);
		}
		return false;
	}

	public static SPBasePermissions GetRequiredPermission(enumAllowableActionsKey action)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return requiredPermissionsMap[action];
	}
}
