using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace Microsoft.SharePoint.Utilities.Sql;

internal class WhiteListFile
{
	public const string CommentLeading = "//";

	private Dictionary<string, IList<WhiteListItem>> whiteListItems = new Dictionary<string, IList<WhiteListItem>>();

	private WhiteListFile()
	{
	}

	public static WhiteListFile Load(string filePath)
	{
		if (!File.Exists(filePath))
		{
			throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, "White list file does not exist: {0}", new object[1] { filePath }));
		}
		WhiteListFile whiteListFile = new WhiteListFile();
		using StreamReader streamReader = new StreamReader(filePath);
		string text = null;
		while ((text = streamReader.ReadLine()) != null)
		{
			WhiteListItem whiteListItem = WhiteListItem.Parse(text);
			if (!(whiteListItem == null) && !string.IsNullOrEmpty(whiteListItem.ErrorId))
			{
				if (!whiteListFile.whiteListItems.ContainsKey(whiteListItem.ErrorId))
				{
					whiteListFile.whiteListItems[whiteListItem.ErrorId] = new List<WhiteListItem>();
				}
				if (!whiteListFile.whiteListItems[whiteListItem.ErrorId].Contains(whiteListItem))
				{
					whiteListFile.whiteListItems[whiteListItem.ErrorId].Add(whiteListItem);
				}
			}
		}
		return whiteListFile;
	}

	private bool WildcardMatch(string s, string wildcard)
	{
		string pattern = "^" + Regex.Escape(wildcard).Replace("\\*", ".*").Replace("\\?", ".") + "$";
		Regex regex = new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
		return regex.IsMatch(s);
	}

	public bool ContainsObject(string objectName)
	{
		if (string.IsNullOrEmpty(objectName))
		{
			return false;
		}
		foreach (IList<WhiteListItem> value in whiteListItems.Values)
		{
			foreach (WhiteListItem item in value)
			{
				string objectId = item.ObjectId;
				if (string.CompareOrdinal(objectId, objectName) == 0 || WildcardMatch(objectName, objectId) || string.CompareOrdinal("dbo." + objectName + ".*", objectId) == 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsInWhiteList(string file, ValidationError error)
	{
		if (error == null)
		{
			throw new ArgumentNullException("error");
		}
		bool flag = false;
		lock (whiteListItems)
		{
			if (!whiteListItems.ContainsKey(error.ErrorId))
			{
				return false;
			}
			IEnumerable<WhiteListItem> source = whiteListItems[error.ErrorId].Where((WhiteListItem i) => i.Files != null && i.Files.Contains(file, StringComparer.OrdinalIgnoreCase) && (i.ObjectId.Equals(error.ObjectId, StringComparison.OrdinalIgnoreCase) || WildcardMatch(error.ObjectId, i.ObjectId)));
			return source.Count() > 0;
		}
	}
}
