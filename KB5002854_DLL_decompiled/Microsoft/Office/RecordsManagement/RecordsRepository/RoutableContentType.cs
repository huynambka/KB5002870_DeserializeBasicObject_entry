using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal class RoutableContentType
{
	internal const char TokenSeparator = '|';

	private string ctString;

	private string idToken;

	private string localizedNameToken;

	internal string ID => idToken;

	internal string LocalizedName => localizedNameToken;

	private RoutableContentType()
	{
	}

	private RoutableContentType(string localNameString)
	{
		localizedNameToken = localNameString;
	}

	internal unsafe RoutableContentType(string localNameString, SPContentTypeId id)
	{
		localizedNameToken = localNameString;
		idToken = ((object)(*(SPContentTypeId*)(&id))/*cast due to .constrained prefix*/).ToString();
	}

	private RoutableContentType(string localNameString, string idString, string ctString)
	{
		this.ctString = ctString;
		idToken = idString;
		localizedNameToken = localNameString;
	}

	internal RoutableContentType(SPContentType ct)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (ct != null)
		{
			idToken = ((object)ct.Id/*cast due to .constrained prefix*/).ToString();
			localizedNameToken = ct.Name;
		}
	}

	public override string ToString()
	{
		if (string.IsNullOrEmpty(ID) || string.IsNullOrEmpty(LocalizedName))
		{
			throw new InvalidOperationException();
		}
		if (string.IsNullOrEmpty(ctString))
		{
			ctString = idToken + '|' + localizedNameToken;
		}
		return ctString;
	}

	internal bool Matches(string matchCtString)
	{
		RoutableContentType fromString = GetFromString(matchCtString);
		if (fromString != null)
		{
			if (string.Compare(ID, fromString.ID, StringComparison.OrdinalIgnoreCase) != 0)
			{
				return string.Compare(LocalizedName, fromString.LocalizedName, StringComparison.OrdinalIgnoreCase) == 0;
			}
			return true;
		}
		return string.Compare(LocalizedName, matchCtString, StringComparison.OrdinalIgnoreCase) == 0;
	}

	internal void EnsureIDAndLocalizedName(SPWeb web)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(ID) || string.IsNullOrEmpty(LocalizedName))
		{
			SPContentType matchingContentTypeFromWeb = GetMatchingContentTypeFromWeb(web);
			if (matchingContentTypeFromWeb == null)
			{
				throw new ArgumentException();
			}
			ctString = null;
			idToken = ((object)matchingContentTypeFromWeb.Id/*cast due to .constrained prefix*/).ToString();
			localizedNameToken = matchingContentTypeFromWeb.Name;
		}
	}

	internal SPContentType GetMatchingContentTypeFromWeb(SPWeb web)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		SPContentTypeCollection availableContentTypes = web.AvailableContentTypes;
		if (ID != null && availableContentTypes[new SPContentTypeId(ID)] != null)
		{
			return availableContentTypes[new SPContentTypeId(ID)];
		}
		if (!string.IsNullOrEmpty(LocalizedName) && availableContentTypes[LocalizedName] != null)
		{
			return availableContentTypes[LocalizedName];
		}
		return null;
	}

	internal static RoutableContentType GetFromString(string ctString)
	{
		if (!string.IsNullOrEmpty(ctString))
		{
			string[] array = ctString.Split('|');
			if (array.Length == 2)
			{
				return new RoutableContentType(array[1], array[0], ctString);
			}
			if (array.Length == 1)
			{
				return new RoutableContentType(array[0]);
			}
		}
		return null;
	}

	internal static string GetLocalizedName(string ctString)
	{
		RoutableContentType fromString = GetFromString(ctString);
		if (fromString == null)
		{
			return ctString;
		}
		return fromString.LocalizedName;
	}
}
