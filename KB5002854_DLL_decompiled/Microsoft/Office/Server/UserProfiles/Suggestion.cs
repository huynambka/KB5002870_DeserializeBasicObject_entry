using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class Suggestion
{
	internal const int c_MaxSuggestionLength = 256;

	public DateTime Created
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public long OwnerRecordId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public SuggestionStatus Status
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public string Value
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public double Weight
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal Suggestion(SuggestionManager suggestionManager, long recordId, SuggestionType type, string suggestion, double weight, SuggestionStatus status)
	{
	}

	internal Suggestion(SuggestionManager suggestionManager, long recordId, long id, SuggestionType type, string suggestion, double weight, SuggestionStatus status, DateTime created)
	{
	}

	public void Commit()
	{
	}

	public void Delete()
	{
	}
}
