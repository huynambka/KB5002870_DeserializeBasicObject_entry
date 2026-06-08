using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001572 RID: 5490
	internal class MessageSplitter
	{
		// Token: 0x170044B1 RID: 17585
		// (get) Token: 0x0600E08B RID: 57483 RVA: 0x0058AB5B File Offset: 0x00588D5B
		// (set) Token: 0x0600E08C RID: 57484 RVA: 0x0058AB63 File Offset: 0x00588D63
		public SPMobileMessageServiceProvider.SmsSenderInfo SenderInfo
		{
			get
			{
				return this.m_SenderInfo;
			}
			set
			{
				this.m_SenderInfo = value;
			}
		}

		// Token: 0x0600E08D RID: 57485 RVA: 0x0058AB6C File Offset: 0x00588D6C
		public MessageSplitter(SPMobileMessageServiceProvider.SmsSenderInfo senderInfo)
		{
			if (senderInfo != null)
			{
				this.m_SenderInfo = senderInfo;
				this.m_Page = new StringBuilder(Math.Max(senderInfo.MaxSbcsPerMessage, senderInfo.MaxDbcsPerMessage) + 10);
			}
		}

		// Token: 0x0600E08E RID: 57486 RVA: 0x0058ABA0 File Offset: 0x00588DA0
		public virtual bool SplitText(string text, int maxPages, bool hasPageNo, List<string> pages)
		{
			if (text == null || pages == null)
			{
				throw new ArgumentException("Null parameter!");
			}
			pages.Clear();
			maxPages = Math.Min(maxPages, this.SenderInfo.MaxMessagesPerSend);
			if (maxPages == 0)
			{
				return true;
			}
			if (maxPages == 1)
			{
				hasPageNo = false;
			}
			if (text.Length == this.SplitOnePage(text, 0, 0, null, pages))
			{
				return true;
			}
			pages.Clear();
			int num = (hasPageNo ? this.GetLengthOfMaxPageNumber() : 0);
			int num2 = 0;
			while (num2 < text.Length && pages.Count < maxPages)
			{
				int num3 = this.SplitOnePage(text, num2, num, null, pages);
				num2 += num3;
			}
			if (hasPageNo)
			{
				this.AddPageNumber(pages);
			}
			return num2 == text.Length;
		}

		// Token: 0x0600E08F RID: 57487 RVA: 0x0058AC4B File Offset: 0x00588E4B
		public virtual bool SplitChunks(List<string> chunks, int maxPagesPerChunk, bool hasPageNo, List<string> pages)
		{
			return this.SplitChunks(chunks, int.MaxValue, maxPagesPerChunk, hasPageNo, pages);
		}

		// Token: 0x0600E090 RID: 57488 RVA: 0x0058AC60 File Offset: 0x00588E60
		public virtual bool SplitChunks(List<string> chunks, int maxPages, int maxPagesPerChunk, bool hasPageNo, List<string> pages)
		{
			if (chunks == null || pages == null)
			{
				throw new ArgumentException("Null parameter!");
			}
			if (maxPages <= 0)
			{
				throw new ArgumentException("maxPages must greater than one!");
			}
			maxPages = Math.Min(maxPages, this.SenderInfo.MaxMessagesPerSend);
			if (maxPages == 1)
			{
				hasPageNo = false;
			}
			pages.Clear();
			List<int> list = new List<int>();
			string text = this.MergeChunks(chunks, list);
			if (this.SenderInfo.IsLongSMS)
			{
				return text.Length == this.SplitOnePage(text, 0, 0, null, pages);
			}
			int num = 0;
			if (hasPageNo)
			{
				if (text.Length == this.SplitOnePage(text, 0, 0, null, pages))
				{
					return true;
				}
				num = this.GetLengthOfMaxPageNumber();
				pages.Clear();
			}
			int num2 = 0;
			int num3 = 0;
			while (num2 < text.Length && pages.Count < maxPages)
			{
				int num4 = this.SplitOnePage(text, num2, num, list, pages);
				if (num2 + num4 < list[0])
				{
					if (pages.Count - num3 == maxPagesPerChunk)
					{
						num2 = list[0];
						num3 = pages.Count;
					}
					else
					{
						num2 += num4;
					}
				}
				else
				{
					num2 += num4;
					num3 = pages.Count;
				}
				while (list.Count > 0 && num2 >= list[0])
				{
					list.RemoveAt(0);
				}
			}
			if (hasPageNo)
			{
				this.AddPageNumber(pages);
			}
			return num2 == text.Length;
		}

		// Token: 0x0600E091 RID: 57489 RVA: 0x0058ADA8 File Offset: 0x00588FA8
		private int SplitOnePage(string text, int ichStart, int cchReserved, List<int> hardBreaks, List<string> pages)
		{
			this.m_Page.Length = 0;
			if (text.Length == 0)
			{
				pages.Add(this.m_Page.ToString());
				return 0;
			}
			int i = ichStart;
			while (i < text.Length && char.IsWhiteSpace(text[i]))
			{
				i++;
			}
			bool flag = false;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = -1;
			while (i < text.Length)
			{
				char c = text[i];
				UnicodeCategory unicodeCategory = char.GetUnicodeCategory(c);
				if (!this.IsSkipChar(c, unicodeCategory))
				{
					if (!flag && this.IsDbcsChar(c))
					{
						if (this.m_Page.Length + cchReserved > this.SenderInfo.MaxDbcsPerMessage)
						{
							break;
						}
						flag = true;
					}
					if (this.CanBreakBefore(c, unicodeCategory))
					{
						num2 = i;
						num = this.m_Page.Length;
					}
					this.m_Page.Append(c);
				}
				i++;
				if (hardBreaks != null && i == hardBreaks[num3])
				{
					num3++;
					while (num3 < hardBreaks.Count && i == hardBreaks[num3])
					{
						num3++;
					}
					num4 = this.m_Page.Length;
					break;
				}
				if (this.CanBreakAfter(c, unicodeCategory))
				{
					num2 = i;
					num = this.m_Page.Length;
				}
				if (this.m_Page.Length + cchReserved >= this.CalcMaxCharPerMessage(this.SenderInfo, flag))
				{
					if (i >= text.Length)
					{
						break;
					}
					if (num3 > 0)
					{
						i = hardBreaks[num3 - 1];
						this.m_Page.Length = num4;
						break;
					}
					if (num + cchReserved >= (int)((double)this.CalcMaxCharPerMessage(this.SenderInfo, flag) * 0.9))
					{
						i = num2;
						this.m_Page.Length = num;
						break;
					}
					break;
				}
			}
			if (pages != null && this.m_Page.Length > 0)
			{
				pages.Add(this.m_Page.ToString());
			}
			return i - ichStart;
		}

		// Token: 0x0600E092 RID: 57490 RVA: 0x0058AF8A File Offset: 0x0058918A
		private int CalcMaxCharPerMessage(SPMobileMessageServiceProvider.SmsSenderInfo SenderInfo, bool isDbcs)
		{
			if (!isDbcs)
			{
				return SenderInfo.MaxSbcsPerMessage;
			}
			return SenderInfo.MaxDbcsPerMessage;
		}

		// Token: 0x0600E093 RID: 57491 RVA: 0x0058AF9C File Offset: 0x0058919C
		private string GeneratePageNo(int pageNo, int totalPages)
		{
			pageNo %= 100;
			totalPages %= 100;
			return string.Format("({0}/{1})", pageNo, totalPages);
		}

		// Token: 0x0600E094 RID: 57492 RVA: 0x0058AFC0 File Offset: 0x005891C0
		private int GetLengthOfMaxPageNumber()
		{
			int num = this.GeneratePageNo(99, 99).Length;
			if (num >= this.SenderInfo.MaxDbcsPerMessage || num >= this.SenderInfo.MaxSbcsPerMessage)
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x0600E095 RID: 57493 RVA: 0x0058AFFC File Offset: 0x005891FC
		private bool IsSkipChar(char ch, UnicodeCategory cat)
		{
			return (cat == UnicodeCategory.Control && !char.IsWhiteSpace(ch)) || cat == UnicodeCategory.Surrogate || cat == UnicodeCategory.PrivateUse;
		}

		// Token: 0x0600E096 RID: 57494 RVA: 0x0058B018 File Offset: 0x00589218
		private bool IsDbcsChar(char ch)
		{
			return ch >= 'ᄀ' && ((ch >= '一' && ch <= '鿿') || (ch >= '\u3000' && ch <= '㏿') || (ch >= 'ᄀ' && ch <= 'ᇹ') || (ch >= '가' && ch <= '힣') || (ch >= '\ue815' && ch <= '\ue864') || (ch >= '豈' && ch <= '\ufaff') || (ch >= '︰' && ch <= '\ufe4f') || (ch >= '\uff00' && ch <= '｟') || (ch >= '\ue000' && ch <= '\ue7ff') || (ch >= '㐀' && ch <= '䶵') || (ch >= '①' && ch <= '⓿'));
		}

		// Token: 0x0600E097 RID: 57495 RVA: 0x0058B0EB File Offset: 0x005892EB
		private bool CanBreakBefore(char ch, UnicodeCategory cat)
		{
			return char.IsWhiteSpace(ch) || cat == UnicodeCategory.OpenPunctuation || cat == UnicodeCategory.InitialQuotePunctuation;
		}

		// Token: 0x0600E098 RID: 57496 RVA: 0x0058B102 File Offset: 0x00589302
		private bool CanBreakAfter(char ch, UnicodeCategory cat)
		{
			return cat == UnicodeCategory.OtherPunctuation || cat == UnicodeCategory.ClosePunctuation || cat == UnicodeCategory.FinalQuotePunctuation || cat == UnicodeCategory.ConnectorPunctuation || cat == UnicodeCategory.DashPunctuation || cat == UnicodeCategory.EnclosingMark;
		}

		// Token: 0x0600E099 RID: 57497 RVA: 0x0058B124 File Offset: 0x00589324
		private string MergeChunks(List<string> chunks, List<int> breaks)
		{
			breaks.Clear();
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in chunks)
			{
				stringBuilder.Append(text);
				num += text.Length;
				breaks.Add(num);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600E09A RID: 57498 RVA: 0x0058B198 File Offset: 0x00589398
		private void AddPageNumber(List<string> pages)
		{
			for (int i = 0; i < pages.Count; i++)
			{
				pages[i] = pages[i].Insert(0, this.GeneratePageNo(i + 1, pages.Count));
			}
		}

		// Token: 0x04008D40 RID: 36160
		private const int MaxPageNo = 99;

		// Token: 0x04008D41 RID: 36161
		private const double MinBreakRatio = 0.9;

		// Token: 0x04008D42 RID: 36162
		private StringBuilder m_Page;

		// Token: 0x04008D43 RID: 36163
		private SPMobileMessageServiceProvider.SmsSenderInfo m_SenderInfo;
	}
}
