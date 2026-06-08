using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Taxonomy.WebServices;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SuggestionReturnObject : IComparable
{
	private List<string> starts = new List<string>();

	private List<string> completions = new List<string>();

	private List<string> paths;

	private List<string> pathsList = new List<string>();

	private string id;

	private int internalId;

	private Guid uniqueId = Guid.Empty;

	private string defaultLabel;

	private bool isSynonym;

	private string description = string.Empty;

	private string synonyms = string.Empty;

	private bool isAvailableForTagging;

	private bool isKeyword;

	private int lcid;

	private CultureInfo culture;

	private bool hasDefaultCompletion;

	private int defaultLabelLcid = -1;

	private Guid termSetId = Guid.Empty;

	private Comparer comparer;

	private string compareLabel;

	public bool IsKeyword
	{
		get
		{
			return isKeyword;
		}
		set
		{
			isKeyword = value;
		}
	}

	public bool IsSynonym
	{
		get
		{
			return isSynonym;
		}
		set
		{
			isSynonym = value;
		}
	}

	public string Synonyms
	{
		get
		{
			return synonyms;
		}
		set
		{
			synonyms = value;
		}
	}

	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	public string DefaultLabel
	{
		get
		{
			return defaultLabel;
		}
		set
		{
			defaultLabel = value;
		}
	}

	public List<string> Completions => completions;

	public string Id
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
		}
	}

	internal int InternalId
	{
		get
		{
			return internalId;
		}
		set
		{
			internalId = value;
		}
	}

	internal Guid UniqueId
	{
		get
		{
			return uniqueId;
		}
		set
		{
			uniqueId = value;
		}
	}

	internal bool IsAvailableForTagging
	{
		get
		{
			return isAvailableForTagging;
		}
		set
		{
			isAvailableForTagging = value;
		}
	}

	internal int Lcid
	{
		get
		{
			return lcid;
		}
		set
		{
			lcid = value;
		}
	}

	internal CultureInfo Culture
	{
		get
		{
			if (culture == null)
			{
				culture = new CultureInfo(Lcid);
			}
			return culture;
		}
	}

	internal List<string> PathsList
	{
		get
		{
			return pathsList;
		}
		set
		{
			pathsList = value;
		}
	}

	internal Guid TermSetId
	{
		get
		{
			return termSetId;
		}
		set
		{
			termSetId = value;
		}
	}

	public List<string> Paths => paths;

	public List<string> Starts => starts;

	internal bool HasDefaultCompletion
	{
		get
		{
			return hasDefaultCompletion;
		}
		set
		{
			hasDefaultCompletion = value;
		}
	}

	internal int DefaultLabelLcid
	{
		get
		{
			return defaultLabelLcid;
		}
		set
		{
			defaultLabelLcid = value;
		}
	}

	private Comparer Comparer
	{
		get
		{
			if (comparer == null)
			{
				comparer = new Comparer(Culture);
			}
			return comparer;
		}
	}

	private string CompareLabel
	{
		get
		{
			if (compareLabel == null)
			{
				compareLabel = DefaultLabel;
				if (Starts != null && Completions != null && Starts.Count == Completions.Count && Starts.Count > 0)
				{
					ArrayList arrayList = new ArrayList(Starts.Count);
					for (int i = 0; i < Starts.Count; i = checked(i + 1))
					{
						arrayList.Add(Starts[i] + Completions[i]);
					}
					arrayList.Sort(Comparer);
					compareLabel = arrayList[0] as string;
				}
			}
			return compareLabel;
		}
	}

	public void ApplyPaths(List<string> value)
	{
		paths = value;
	}

	private string GetPath()
	{
		if (Paths == null || Paths.Count <= 0)
		{
			return string.Empty;
		}
		return Paths[0];
	}

	private static int CompareSuggestion(string defaultLabel, string path, string compareDefaultLabel, string comparePath, CultureInfo culture)
	{
		int num = string.Compare(defaultLabel, compareDefaultLabel, ignoreCase: true, culture);
		if (num == 0)
		{
			num = string.Compare(path, comparePath, ignoreCase: true, culture);
		}
		return num;
	}

	public int CompareTo(object obj)
	{
		SuggestionReturnObject suggestionReturnObject = obj as SuggestionReturnObject;
		if (suggestionReturnObject != null)
		{
			string path = GetPath();
			string path2 = suggestionReturnObject.GetPath();
			return CompareSuggestion(CompareLabel, path, suggestionReturnObject.CompareLabel, path2, Culture);
		}
		return -1;
	}

	public override bool Equals(object obj)
	{
		SuggestionReturnObject suggestionReturnObject = obj as SuggestionReturnObject;
		if (suggestionReturnObject != null)
		{
			string path = GetPath();
			string path2 = suggestionReturnObject.GetPath();
			return CompareSuggestion(CompareLabel, path, suggestionReturnObject.CompareLabel, path2, Culture) == 0;
		}
		return false;
	}

	public static bool operator !=(SuggestionReturnObject obj1, SuggestionReturnObject obj2)
	{
		return !object.Equals(obj1, obj2);
	}

	public static bool operator <(SuggestionReturnObject obj1, SuggestionReturnObject obj2)
	{
		if (obj1 != null)
		{
			if (obj2 != null)
			{
				string path = obj1.GetPath();
				string path2 = obj2.GetPath();
				return CompareSuggestion(obj1.CompareLabel, path, obj2.CompareLabel, path2, obj1.Culture) < 0;
			}
			return false;
		}
		return obj2 != null;
	}

	public static bool operator ==(SuggestionReturnObject obj1, SuggestionReturnObject obj2)
	{
		return object.Equals(obj1, obj2);
	}

	public static bool operator >(SuggestionReturnObject obj1, SuggestionReturnObject obj2)
	{
		if (obj1 != null)
		{
			if (obj2 != null)
			{
				string path = obj1.GetPath();
				string path2 = obj2.GetPath();
				return CompareSuggestion(obj1.CompareLabel, path, obj2.CompareLabel, path2, obj1.Culture) > 0;
			}
			return true;
		}
		return obj1 != null;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
