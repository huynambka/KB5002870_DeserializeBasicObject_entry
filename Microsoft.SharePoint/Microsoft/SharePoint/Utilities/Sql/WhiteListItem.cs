using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x0200018A RID: 394
	internal class WhiteListItem : IEquatable<WhiteListItem>
	{
		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x0600176A RID: 5994 RVA: 0x001988AF File Offset: 0x00196AAF
		public string[] Files
		{
			get
			{
				return this.files;
			}
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x0600176B RID: 5995 RVA: 0x001988B7 File Offset: 0x00196AB7
		public string ObjectId
		{
			get
			{
				return this.objectId;
			}
		}

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x0600176C RID: 5996 RVA: 0x001988BF File Offset: 0x00196ABF
		public string ErrorId
		{
			get
			{
				return this.errorId;
			}
		}

		// Token: 0x0600176D RID: 5997 RVA: 0x001988C8 File Offset: 0x00196AC8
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
			string[] array = itemText.Split(new char[] { ',' });
			if (array.Length < 3)
			{
				return null;
			}
			string text = Environment.ExpandEnvironmentVariables(array[0]);
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			list.Add(text);
			Regex regex = new Regex("<.+?>", RegexOptions.CultureInvariant);
			int num2 = 0;
			Match match = null;
			do
			{
				text = text.Substring(num2);
				match = regex.Match(text);
				if (match.Success)
				{
					foreach (object obj in match.Groups)
					{
						Group group = (Group)obj;
						list2.Add(group.Value);
						num2 = group.Index + group.Length;
					}
				}
			}
			while (match.Success);
			string[] array2 = WhiteListItem.ExpandPath(list.ToArray<string>(), list2.ToArray<string>(), 0);
			if (array2 != null && array2.Length > 0)
			{
				string text2 = array[1];
				string text3 = array[2];
				if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3))
				{
					return new WhiteListItem
					{
						files = array2,
						errorId = text3,
						objectId = text2
					};
				}
			}
			return null;
		}

		// Token: 0x0600176E RID: 5998 RVA: 0x00198A4C File Offset: 0x00196C4C
		private static string[] ExpandPath(string[] pathes, string[] wildcards, int index = 0)
		{
			if (pathes == null || wildcards == null || index < 0)
			{
				return pathes;
			}
			if (index < 0 || index >= wildcards.Length)
			{
				return pathes;
			}
			List<string> list = new List<string>();
			string text = wildcards[index];
			if (!text.StartsWith("<", StringComparison.OrdinalIgnoreCase) || !text.EndsWith(">", StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, "Invalid wildcard: {0}", new object[] { text }));
			}
			string[] array = text.Substring(1, text.Length - 2).Split("|".ToCharArray());
			foreach (string text2 in pathes)
			{
				foreach (string text3 in array)
				{
					list.Add(text2.Replace(text, text3));
				}
			}
			return WhiteListItem.ExpandPath(list.ToArray<string>(), wildcards, index + 1);
		}

		// Token: 0x0600176F RID: 5999 RVA: 0x00198B37 File Offset: 0x00196D37
		public override bool Equals(object obj)
		{
			return obj != null && obj is WhiteListItem && this.GetHashCode() == obj.GetHashCode();
		}

		// Token: 0x06001770 RID: 6000 RVA: 0x00198B54 File Offset: 0x00196D54
		public static bool operator ==(WhiteListItem left, WhiteListItem right)
		{
			if (object.ReferenceEquals(left, null))
			{
				return object.ReferenceEquals(right, null);
			}
			return left.Equals(right);
		}

		// Token: 0x06001771 RID: 6001 RVA: 0x00198B6E File Offset: 0x00196D6E
		public static bool operator !=(WhiteListItem left, WhiteListItem right)
		{
			return !(left == right);
		}

		// Token: 0x06001772 RID: 6002 RVA: 0x00198B8C File Offset: 0x00196D8C
		public override string ToString()
		{
			IEnumerable<string> enumerable = from f in this.files
				orderby f.ToUpperInvariant()
				select f.ToUpperInvariant();
			StringBuilder stringBuilder = new StringBuilder((enumerable == null) ? "" : string.Join("|", enumerable.ToArray<string>()));
			stringBuilder.AppendFormat("|{0}", this.errorId);
			stringBuilder.AppendFormat("|{0}", this.objectId);
			return stringBuilder.ToString();
		}

		// Token: 0x06001773 RID: 6003 RVA: 0x00198C2E File Offset: 0x00196E2E
		public override int GetHashCode()
		{
			return this.ToString().GetHashCode();
		}

		// Token: 0x06001774 RID: 6004 RVA: 0x00198C3B File Offset: 0x00196E3B
		public bool Equals(WhiteListItem other)
		{
			return other != null && this.GetHashCode() == other.GetHashCode();
		}

		// Token: 0x04000ADB RID: 2779
		private string[] files;

		// Token: 0x04000ADC RID: 2780
		private string objectId;

		// Token: 0x04000ADD RID: 2781
		private string errorId;
	}
}
