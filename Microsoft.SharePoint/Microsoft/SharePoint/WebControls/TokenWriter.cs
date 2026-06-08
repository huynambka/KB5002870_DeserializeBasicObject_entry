using System;
using System.Collections;
using System.Text;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023E0 RID: 9184
	internal class TokenWriter
	{
		// Token: 0x06016900 RID: 92416 RVA: 0x008A0F12 File Offset: 0x0089F112
		public TokenWriter()
		{
			this.m_sb = new StringBuilder();
		}

		// Token: 0x06016901 RID: 92417 RVA: 0x008A0F25 File Offset: 0x0089F125
		public TokenWriter(StringBuilder sb)
		{
			this.m_sb = sb;
			this.Reset();
		}

		// Token: 0x06016902 RID: 92418 RVA: 0x008A0F3A File Offset: 0x0089F13A
		public void Reset()
		{
			this.m_sb.Remove(0, this.m_sb.Length);
		}

		// Token: 0x17006C2C RID: 27692
		// (get) Token: 0x06016903 RID: 92419 RVA: 0x008A0F54 File Offset: 0x0089F154
		public int Length
		{
			get
			{
				return this.m_sb.Length;
			}
		}

		// Token: 0x06016904 RID: 92420 RVA: 0x008A0F64 File Offset: 0x0089F164
		public void Write(string s)
		{
			if (this.m_sb.Length != 0)
			{
				this.m_sb.Append("|t");
			}
			if (s.IndexOf("|") >= 0)
			{
				this.m_sb.Append(s.Replace("|", "||"));
				return;
			}
			this.m_sb.Append(s);
		}

		// Token: 0x06016905 RID: 92421 RVA: 0x008A0FC7 File Offset: 0x0089F1C7
		public override string ToString()
		{
			return this.m_sb.ToString();
		}

		// Token: 0x06016906 RID: 92422 RVA: 0x008A0FD4 File Offset: 0x0089F1D4
		public static string[] GetTokens(string s)
		{
			ArrayList arrayList = new ArrayList();
			if (!string.IsNullOrEmpty(s))
			{
				int num = -2;
				for (int i = 0; i < s.Length - 1; i++)
				{
					if (s[i] == '|' && s[i + 1] == 't' && TokenWriter.IsTokenDelimitingPipe(s, i))
					{
						arrayList.Add(s.Substring(num + 2, i - (num + 2)).Replace("||", "|"));
						num = i;
						i++;
					}
				}
				if (num + 2 < s.Length)
				{
					arrayList.Add(s.Substring(num + 2, s.Length - (num + 2)).Replace("||", "|"));
				}
			}
			return (string[])arrayList.ToArray(typeof(string));
		}

		// Token: 0x06016907 RID: 92423 RVA: 0x008A109C File Offset: 0x0089F29C
		private static bool IsTokenDelimitingPipe(string s, int i)
		{
			if (string.IsNullOrEmpty(s) || i < 0)
			{
				return false;
			}
			int num = 0;
			while (i > 0 && s[i--] == '|')
			{
				num++;
			}
			return num % 2 == 1;
		}

		// Token: 0x0400E6BF RID: 59071
		private readonly StringBuilder m_sb;
	}
}
