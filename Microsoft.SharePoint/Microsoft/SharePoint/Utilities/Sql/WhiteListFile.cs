using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x0200018B RID: 395
	internal class WhiteListFile
	{
		// Token: 0x06001778 RID: 6008 RVA: 0x00198C5E File Offset: 0x00196E5E
		private WhiteListFile()
		{
		}

		// Token: 0x06001779 RID: 6009 RVA: 0x00198C74 File Offset: 0x00196E74
		public static WhiteListFile Load(string filePath)
		{
			if (!File.Exists(filePath))
			{
				throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, "White list file does not exist: {0}", new object[] { filePath }));
			}
			WhiteListFile whiteListFile = new WhiteListFile();
			using (StreamReader streamReader = new StreamReader(filePath))
			{
				string text;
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
			}
			return whiteListFile;
		}

		// Token: 0x0600177A RID: 6010 RVA: 0x00198D5C File Offset: 0x00196F5C
		private bool WildcardMatch(string s, string wildcard)
		{
			string text = "^" + Regex.Escape(wildcard).Replace("\\*", ".*").Replace("\\?", ".") + "$";
			Regex regex = new Regex(text, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
			return regex.IsMatch(s);
		}

		// Token: 0x0600177B RID: 6011 RVA: 0x00198DB0 File Offset: 0x00196FB0
		public bool ContainsObject(string objectName)
		{
			if (string.IsNullOrEmpty(objectName))
			{
				return false;
			}
			foreach (IList<WhiteListItem> list in this.whiteListItems.Values)
			{
				foreach (WhiteListItem whiteListItem in list)
				{
					string objectId = whiteListItem.ObjectId;
					if (string.CompareOrdinal(objectId, objectName) == 0 || this.WildcardMatch(objectName, objectId) || string.CompareOrdinal("dbo." + objectName + ".*", objectId) == 0)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600177C RID: 6012 RVA: 0x00198EEC File Offset: 0x001970EC
		public bool IsInWhiteList(string file, ValidationError error)
		{
			if (error == null)
			{
				throw new ArgumentNullException("error");
			}
			bool flag = false;
			lock (this.whiteListItems)
			{
				if (!this.whiteListItems.ContainsKey(error.ErrorId))
				{
					return false;
				}
				IEnumerable<WhiteListItem> enumerable = this.whiteListItems[error.ErrorId].Where<WhiteListItem>((WhiteListItem i) => i.Files != null && i.Files.Contains(file, StringComparer.OrdinalIgnoreCase) && (i.ObjectId.Equals(error.ObjectId, StringComparison.OrdinalIgnoreCase) || this.WildcardMatch(error.ObjectId, i.ObjectId)));
				flag = enumerable.Count<WhiteListItem>() > 0;
			}
			return flag;
		}

		// Token: 0x04000AE0 RID: 2784
		public const string CommentLeading = "//";

		// Token: 0x04000AE1 RID: 2785
		private Dictionary<string, IList<WhiteListItem>> whiteListItems = new Dictionary<string, IList<WhiteListItem>>();
	}
}
