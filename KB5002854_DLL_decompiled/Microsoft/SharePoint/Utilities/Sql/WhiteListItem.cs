using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Microsoft.SharePoint.Utilities.Sql;

internal class WhiteListItem : IEquatable<WhiteListItem>
{
	private string[] files;

	private string objectId;

	private string errorId;

	public string[] Files => files;

	public string ObjectId => objectId;

	public string ErrorId => errorId;

	public static WhiteListItem Parse(string itemText)
	{
		int num = itemText.IndexOf("//", StringComparison.OrdinalIgnoreCase);
		if (num != -1)
		{
			itemText = itemText.Substring(0, num).Trim();
		}
		if (string.IsNullOrEmpty(itemText))
		{
			return null;
		}
		string[] array = itemText.Split(',');
		if (array.Length < 3)
		{
			return null;
		}
		string text = Environment.ExpandEnvironmentVariables(array[0]);
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		list.Add(text);
		Regex regex = new Regex("<.+?>", RegexOptions.CultureInvariant);
		int startIndex = 0;
		Match match = null;
		do
		{
			text = text.Substring(startIndex);
			match = regex.Match(text);
			if (!match.Success)
			{
				continue;
			}
			foreach (Group group in match.Groups)
			{
				list2.Add(group.Value);
				startIndex = group.Index + group.Length;
			}
		}
		while (match.Success);
		string[] array2 = ExpandPath(Enumerable.ToArray(list), Enumerable.ToArray(list2));
		if (array2 != null && array2.Length > 0)
		{
			string value = array[1];
			string value2 = array[2];
			if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(value2))
			{
				WhiteListItem whiteListItem = new WhiteListItem();
				whiteListItem.files = array2;
				whiteListItem.errorId = value2;
				whiteListItem.objectId = value;
				return whiteListItem;
			}
		}
		return null;
	}

	private static string[] ExpandPath(string[] pathes, string[] wildcards, int index = 0)
	{
		if (pathes == null || wildcards == null || index < 0)
		{
			return pathes;
		}
		if (index >= 0 && index < wildcards.Length)
		{
			List<string> list = new List<string>();
			string text = wildcards[index];
			if (!text.StartsWith("<", StringComparison.OrdinalIgnoreCase) || !text.EndsWith(">", StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, "Invalid wildcard: {0}", new object[1] { text }));
			}
			string[] array = text.Substring(1, text.Length - 2).Split("|".ToCharArray());
			foreach (string text2 in pathes)
			{
				string[] array2 = array;
				foreach (string newValue in array2)
				{
					list.Add(text2.Replace(text, newValue));
				}
			}
			return ExpandPath(Enumerable.ToArray(list), wildcards, index + 1);
		}
		return pathes;
	}

	public override bool Equals(object obj)
	{
		if (obj == null || !(obj is WhiteListItem))
		{
			return false;
		}
		return GetHashCode() == obj.GetHashCode();
	}

	public static bool operator ==(WhiteListItem left, WhiteListItem right)
	{
		if (object.ReferenceEquals(left, null))
		{
			return object.ReferenceEquals(right, null);
		}
		return left.Equals(right);
	}

	public static bool operator !=(WhiteListItem left, WhiteListItem right)
	{
		return !(left == right);
	}

	public override string ToString()
	{
		IEnumerable<string> enumerable = from f in files
			orderby f.ToUpperInvariant()
			select f.ToUpperInvariant();
		StringBuilder stringBuilder = new StringBuilder((enumerable == null) ? "" : string.Join("|", enumerable.ToArray()));
		stringBuilder.AppendFormat("|{0}", errorId);
		stringBuilder.AppendFormat("|{0}", objectId);
		return stringBuilder.ToString();
	}

	public override int GetHashCode()
	{
		return ToString().GetHashCode();
	}

	public bool Equals(WhiteListItem other)
	{
		if (other != null)
		{
			return GetHashCode() == other.GetHashCode();
		}
		return false;
	}
}
