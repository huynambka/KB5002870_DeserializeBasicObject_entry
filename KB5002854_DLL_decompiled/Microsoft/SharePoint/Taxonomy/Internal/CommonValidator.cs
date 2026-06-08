using System;
using System.Data.SqlTypes;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal static class CommonValidator
{
	internal const int MaximumNameLength = 255;

	internal const int MaximumCustomSortOrderLength = int.MaxValue;

	internal const int MaximumUsernameLength = 255;

	internal const int MaximumStakeholdersLength = 1000;

	internal const int MaximumEmailLength = 320;

	internal const int MaximumPropertyNameLength = 255;

	internal const int MaximumPropertyValueLength = 10240;

	internal const int MaximumDescriptionLength = 1000;

	internal const int MaximumCollationLength = 128;

	private const string InvalidCharsForName = "[;\"<>|&\\t]";

	internal static Regex trimSpacesRegex = new Regex("\\s+", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static Regex nameRegex = new Regex("[;\"<>|&\\t]", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static Regex descriptionRegex = new Regex("[\t]", RegexOptions.Compiled);

	private static Regex packageIdRegex = new Regex("[^A-Za-z0-9]", RegexOptions.Compiled);

	internal static DateTime GetValidDBTime(DateTime time)
	{
		DateTime value = SqlDateTime.MinValue.Value;
		DateTime value2 = SqlDateTime.MaxValue.Value;
		DateTime dateTime = time;
		if (dateTime < value)
		{
			dateTime = value;
		}
		if (dateTime > value2)
		{
			dateTime = value2;
		}
		return dateTime;
	}

	internal static void ValidateName(string name)
	{
		ValidateName(name, "name");
	}

	internal static string StripIllegalCharactersFromName(string input)
	{
		return nameRegex.Replace(input, string.Empty);
	}

	internal static void ValidateName(string name, string parameterName)
	{
		CommonUtilities.ConfirmNotNullOrEmpty(name, parameterName);
		if (name.Length > 255 || nameRegex.IsMatch(name))
		{
			throw new ArgumentException(Resources.GetFormattedString("ErrorInvalidName", name), parameterName);
		}
	}

	internal static void ValidateLabel(string label, string parameterName)
	{
		ValidateName(label, parameterName);
	}

	internal static void ValidateDescription(string description, string parameterName)
	{
		if (!string.IsNullOrEmpty(description))
		{
			if (descriptionRegex.IsMatch(description))
			{
				throw new ArgumentException(Resources.GetFormattedString("ErrorInvalidDescription", description), parameterName);
			}
			if (description.Length > 1000)
			{
				throw new ArgumentException(Resources.GetFormattedString("ErrorInvalidDescription", description), parameterName);
			}
		}
	}

	internal static void ValidatePropertyName(string name, string parameterName)
	{
		ValidateName(name, parameterName);
		if (name.Length > 255)
		{
			throw new ArgumentException(Resources.GetFormattedString("ErrorPropertyNameTooLong", name));
		}
	}

	internal static void ValidatePropertyValue(string value, string parameterName)
	{
		ValidatePropertyValue(value, parameterName, isForSearchByProperty: false);
	}

	internal static void ValidatePropertyValue(string value, string parameterName, bool isForSearchByProperty)
	{
		if (!isForSearchByProperty)
		{
			CommonUtilities.ConfirmNotNull(value, parameterName);
		}
		if (string.IsNullOrEmpty(value) || value.Length <= 10240)
		{
			return;
		}
		throw new ArgumentException(Resources.GetFormattedString("ErrorPropertyValueTooLong", value, 10240));
	}

	internal static void DBValidateUserName(string userName, string parameterName)
	{
		ValidateUserName(null, userName, parameterName);
	}

	internal static void ValidateUserName(TaxonomySession session, string userName, string parameterName)
	{
		if (userName != null && userName.Length == 0)
		{
			return;
		}
		CommonUtilities.ConfirmNotNullOrEmpty(userName, parameterName);
		if (userName.Length > 255)
		{
			throw new ArgumentException(Resources.GetFormattedString("ErrorUserNameTooLong", userName), parameterName);
		}
		if (session == null || session.IsSetFromUI)
		{
			return;
		}
		SPWeb rootWebOrNull = session.Context.RootWebOrNull;
		if (rootWebOrNull != null)
		{
			SPPrincipalInfo val = SPUtility.ResolvePrincipal(rootWebOrNull, userName, (SPPrincipalType)15, (SPPrincipalSource)15, (SPUserCollection)null, false);
			if (val == null)
			{
				throw new ArgumentException(Resources.GetFormattedString("ErrorUserNameNotFound", userName), parameterName);
			}
		}
		else
		{
			ULS.SendTraceTag(1668165936u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Check for existence of user skipped for user name '{0}' because the TaxonomySession was not constructed with an SPSite.", userName);
		}
	}

	internal static void ValidateStakeholders(string stakeholders, string parameterName)
	{
		if (string.IsNullOrEmpty(stakeholders) || stakeholders.Length <= 1000)
		{
			return;
		}
		throw new ArgumentException(Resources.GetFormattedString("ErrorTooManyStakeholders", stakeholders), parameterName);
	}

	internal static void ValidatePackageId(string packageId)
	{
		CommonUtilities.ConfirmNotNullOrEmpty(packageId, "packageId");
		if (packageId.Length > 512)
		{
			throw new ArgumentOutOfRangeException(packageId);
		}
		if (packageIdRegex.IsMatch(packageId))
		{
			throw new ArgumentException(Resources.GetString("ErrorInvalidPackageId"));
		}
	}

	internal static void ValidateCustomSortOrder(string customSortOrder)
	{
		CommonUtilities.ConfirmNotNull(customSortOrder, "customSortOrder");
		string[] array = customSortOrder.Split(new char[1] { ':' }, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!Guid.TryParse(text, out var _))
			{
				ULS.SendTraceTag(528843717u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Invalid guid {0} in customSortOrder {1}.", text, customSortOrder);
				throw new ArgumentException(Resources.GetString("ErrorInvalidCustomSortOrder"), "customSortOrder");
			}
		}
	}

	internal static bool IsValidHubUrl(string urlString)
	{
		return IsValidUrl(urlString);
	}

	internal static bool IsValidUrl(string urlString)
	{
		bool flag = false;
		try
		{
			new Uri(urlString);
			return true;
		}
		catch (ArgumentException)
		{
			return false;
		}
		catch (UriFormatException)
		{
			return false;
		}
	}
}
