using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.SocialData;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class SuggestionManager
{
	internal UserProfile m_userProfile;

	internal Guid PartitionID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SuggestionManager(UserProfile userProfile, bool bypassSecurity)
	{
	}

	public Suggestion Add(SuggestionType type, string suggestion, double weight)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Suggestion Add(SuggestionType type, string suggestion, double weight, SuggestionStatus status)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void AddMultiple(SuggestionType type, KeyValuePair<string, double>[] suggestions)
	{
	}

	public void DeleteAllSuggested(SuggestionType type)
	{
	}

	public Suggestion[] GetSuggestions(SuggestionType type, SuggestionStatus status)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void ResetArrayCache()
	{
	}

	internal SocialTerm[] GetSocialTermSuggestions(int suggestionsLimit)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
