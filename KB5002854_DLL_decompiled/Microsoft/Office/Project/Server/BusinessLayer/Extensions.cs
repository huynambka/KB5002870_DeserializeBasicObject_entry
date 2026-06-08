using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal static class Extensions
{
	public static IEnumerable<T> GetValues<T>(this SearchResult sr, string propertyName)
	{
		return sr.Properties[propertyName].OfType<T>();
	}

	public static T GetSingleValue<T>(this SearchResult sr, string propertyName)
	{
		return sr.GetValues<T>(propertyName).FirstOrDefault();
	}

	public static IEnumerable<T> GetValues<T>(this DirectoryEntry de, string propertyName)
	{
		return de.Properties[propertyName].OfType<T>();
	}

	public static T GetSingleValue<T>(this DirectoryEntry de, string propertyName)
	{
		return de.GetValues<T>(propertyName).FirstOrDefault();
	}

	public static bool IsSecurityGroup(this ActiveDirectoryUtility.SamAccountType type)
	{
		if (type != ActiveDirectoryUtility.SamAccountType.UniversalOrGlobalSecurityGroup)
		{
			return type == ActiveDirectoryUtility.SamAccountType.DomainLocalSecurityGroup;
		}
		return true;
	}

	public static bool IsDistributionList(this ActiveDirectoryUtility.SamAccountType type)
	{
		if (type != ActiveDirectoryUtility.SamAccountType.UniversalOrGlobalDistributionList)
		{
			return type == ActiveDirectoryUtility.SamAccountType.DomainLocalDistributionList;
		}
		return true;
	}

	public static bool IsGroup(this ActiveDirectoryUtility.SamAccountType type)
	{
		if (!type.IsSecurityGroup())
		{
			return type.IsDistributionList();
		}
		return true;
	}

	public static bool MatchesOUs(this string dn, string distinguishedName)
	{
		Regex regex = new Regex("(OU=\\S*?(?=,)+)");
		return (from c in regex.Matches(dn).OfType<Capture>()
			select c.Value).SequenceEqual(from c in regex.Matches(distinguishedName).OfType<Capture>()
			select c.Value);
	}
}
