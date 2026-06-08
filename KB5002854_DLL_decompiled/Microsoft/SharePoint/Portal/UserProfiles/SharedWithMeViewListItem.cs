using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SharedWithMeViewListItem : SharedWithMeViewListObject, IComparable, IMergeable
{
	private class SortByDateTimeComparer : IComparer<SharedWithMeViewListItem>
	{
		private string _fieldName = string.Empty;

		private bool _isAscending = true;

		public SortByDateTimeComparer(string fieldName, bool isAscending)
		{
			_fieldName = fieldName;
			_isAscending = isAscending;
		}

		public int Compare(SharedWithMeViewListItem item1, SharedWithMeViewListItem item2)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			try
			{
				text = item1.GetValue(_fieldName);
				text2 = item2.GetValue(_fieldName);
				if (!string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(text2))
				{
					DateTime dateTime = Convert.ToDateTime(text, CultureInfo.CurrentCulture);
					DateTime dateTime2 = Convert.ToDateTime(text2, CultureInfo.CurrentCulture);
					return _isAscending ? DateTime.Compare(dateTime, dateTime2) : DateTime.Compare(dateTime2, dateTime);
				}
				throw new InvalidOperationException("SortByDateTimeComparer: Can not sort list due to null or empty field value for field:\"" + _fieldName + "\"");
			}
			catch (Exception)
			{
				ULS.SendTraceTag(17114314u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "SharedWithMeViewListItem.SortByDateTimeComparer: Unable to compare date/time values. Value1:'" + text + "', Value2:'" + text2 + "'.");
				throw;
			}
		}
	}

	private class SortByStringComparer : IComparer<SharedWithMeViewListItem>
	{
		private string _fieldName = string.Empty;

		private bool _isAscending = true;

		public SortByStringComparer(string fieldName, bool isAscending)
		{
			_fieldName = fieldName;
			_isAscending = isAscending;
		}

		public int Compare(SharedWithMeViewListItem item1, SharedWithMeViewListItem item2)
		{
			string value = item1.GetValue(_fieldName);
			string value2 = item2.GetValue(_fieldName);
			if (value != null && value2 != null)
			{
				if (!_isAscending)
				{
					return string.Compare(value2, value, StringComparison.CurrentCulture);
				}
				return string.Compare(value, value2, StringComparison.CurrentCulture);
			}
			throw new InvalidOperationException("SortByStringComparer: Can not sort list due to null value for field:\"" + _fieldName + "\"");
		}
	}

	private class SortByUserNameComparer : IComparer<SharedWithMeViewListItem>
	{
		private string _fieldName = string.Empty;

		private bool _isAscending = true;

		public SortByUserNameComparer(string fieldName, bool isAscending)
		{
			_fieldName = fieldName;
			_isAscending = isAscending;
		}

		public int Compare(SharedWithMeViewListItem item1, SharedWithMeViewListItem item2)
		{
			SharedWithMeViewListObject[] arrayValue = item1.GetArrayValue(_fieldName);
			SharedWithMeViewListObject[] arrayValue2 = item2.GetArrayValue(_fieldName);
			if (arrayValue != null && arrayValue2 != null && arrayValue.Length > 0 && arrayValue2.Length > 0)
			{
				SharedWithMeViewListObject sharedWithMeViewListObject = arrayValue[0];
				SharedWithMeViewListObject sharedWithMeViewListObject2 = arrayValue2[0];
				if (sharedWithMeViewListObject != null && sharedWithMeViewListObject2 != null)
				{
					string value = sharedWithMeViewListObject.GetValue("title");
					string value2 = sharedWithMeViewListObject2.GetValue("title");
					if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(value2))
					{
						if (!_isAscending)
						{
							return string.Compare(value2, value, StringComparison.CurrentCulture);
						}
						return string.Compare(value, value2, StringComparison.CurrentCulture);
					}
				}
			}
			throw new InvalidOperationException("SortByUserNameComparer: Can not sort list due to null or empty field value for field:\"" + _fieldName + "\"");
		}
	}

	internal const string SharedByFieldName = "SharedBy";

	internal const string SharedDateTimeFieldName = "SharedDateTime";

	internal const string AuthorFieldName = "Author";

	internal const string SWMSourceFlagName = "SourceFlag";

	internal const string ModifiedDateTimeUtcFieldName = "ModifiedDateTimeUtc";

	internal const string CreatedDateTimeUtcFieldName = "CreatedDateTimeUtc";

	internal const string SharedDateTimeUtcFieldName = "SharedDateTimeUtc";

	private string compositeKey;

	public SWMListItemState ItemState { get; set; }

	public int SWMSourceFlag { get; set; }

	public DateTime ActionDateTime
	{
		get
		{
			string value = GetValue("Modified");
			if (string.IsNullOrEmpty(value) || !DateTime.TryParse(value, out var result))
			{
				return DateTime.MinValue;
			}
			return result;
		}
	}

	[JsonProperty]
	internal Dictionary<string, string> FieldValuePairs => m_fieldValuePairs;

	public static IComparer<SharedWithMeViewListItem> SortByModifiedDateAscending => new SortByDateTimeComparer("Modified", isAscending: true);

	public static IComparer<SharedWithMeViewListItem> SortByModifiedDateDescending => new SortByDateTimeComparer("Modified", isAscending: false);

	public static IComparer<SharedWithMeViewListItem> SortByTitleAscending => new SortByStringComparer("Title", isAscending: true);

	public static IComparer<SharedWithMeViewListItem> SortByTitleDescending => new SortByStringComparer("Title", isAscending: false);

	public static IComparer<SharedWithMeViewListItem> SortByFileExtensionAscending => new SortByStringComparer("File_x0020_Type", isAscending: true);

	public static IComparer<SharedWithMeViewListItem> SortByFileExtensionDescending => new SortByStringComparer("File_x0020_Type", isAscending: false);

	public static IComparer<SharedWithMeViewListItem> SortByModifiedByAscending => new SortByUserNameComparer("Editor", isAscending: true);

	public static IComparer<SharedWithMeViewListItem> SortByModifiedByDescending => new SortByUserNameComparer("Editor", isAscending: false);

	public string GetCompositeKey()
	{
		if (compositeKey == null)
		{
			compositeKey = BuildCompositeKey();
		}
		return compositeKey;
	}

	private string BuildCompositeKey()
	{
		string[] array = new string[3] { "SiteId", "WebId", "UniqueId" };
		StringBuilder stringBuilder = new StringBuilder();
		string[] array2 = array;
		foreach (string text in array2)
		{
			try
			{
				string value = GetValue(text);
				if (string.IsNullOrEmpty(value))
				{
					ULS.SendTraceTag(21103458u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "SharedWithViewWorker.GetCompositeKey: The value of key, {0}, is null or Empty.", value);
					throw new ArgumentException(text);
				}
				stringBuilder.Append(Guid.Parse(value).ToString());
			}
			catch (FormatException)
			{
				ULS.SendTraceTag(21103459u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ULSTraceLevel.Unexpected, "SharedWithViewWorker.GetCompositeKey: Guid of {0} is in bad format.", text);
			}
		}
		return stringBuilder.ToString();
	}

	public void GetMergableFieldValues(out Dictionary<string, string> mergableValueFields, out Dictionary<string, SharedWithMeViewListObject[]> mergableArrayFields)
	{
		mergableValueFields = new Dictionary<string, string>();
		mergableArrayFields = new Dictionary<string, SharedWithMeViewListObject[]>();
		SharedWithMeViewListObject[] array = (ContainsArrayField("SharedBy") ? GetArrayValue("SharedBy") : null);
		if (array != null)
		{
			mergableArrayFields.Add("SharedBy", GetArrayValue("SharedBy"));
		}
		SharedWithMeViewListObject[] array2 = (ContainsArrayField("Author") ? GetArrayValue("Author") : null);
		if (array2 != null)
		{
			mergableArrayFields.Add("Author", array2);
		}
		string value = GetValue("SharedDateTime");
		if (!string.IsNullOrEmpty(value))
		{
			mergableValueFields.Add("SharedDateTime", value);
		}
		if (!SPKillSwitch.IsActivated(SharedWithViewWorker.AddDateTimeUTCFields, "1/24/2018", "Add fields for passing date time in UTC"))
		{
			string value2 = GetValue("SharedDateTimeUtc");
			if (!string.IsNullOrEmpty(value2))
			{
				mergableValueFields.Add("SharedDateTimeUtc", value2);
			}
		}
	}

	public void MergeFields(IMergeable anotherItem)
	{
		Dictionary<string, string> mergableValueFields = null;
		Dictionary<string, SharedWithMeViewListObject[]> mergableArrayFields = null;
		if (anotherItem == null)
		{
			return;
		}
		anotherItem.GetMergableFieldValues(out mergableValueFields, out mergableArrayFields);
		if (mergableValueFields != null)
		{
			foreach (KeyValuePair<string, string> item in mergableValueFields)
			{
				if (!ContainsValueField(item.Key))
				{
					AddField(item.Key, item.Value);
				}
			}
		}
		if (mergableArrayFields != null)
		{
			foreach (KeyValuePair<string, SharedWithMeViewListObject[]> item2 in mergableArrayFields)
			{
				if (!ContainsArrayField(item2.Key))
				{
					AddFieldAsArray(item2.Key, item2.Value);
				}
			}
		}
		SWMSourceFlag |= anotherItem.SWMSourceFlag;
	}

	int IComparable.CompareTo(object obj)
	{
		SharedWithMeViewListObject sharedWithMeViewListObject = (SharedWithMeViewListObject)obj;
		return string.Compare(GetValue("Title"), sharedWithMeViewListObject.GetValue("Title"), StringComparison.OrdinalIgnoreCase);
	}
}
