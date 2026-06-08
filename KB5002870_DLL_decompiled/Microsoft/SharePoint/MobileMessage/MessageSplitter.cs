using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.MobileMessage;

internal class MessageSplitter
{
	private const int MaxPageNo = 99;

	private const double MinBreakRatio = 0.9;

	private StringBuilder m_Page;

	private SPMobileMessageServiceProvider.SmsSenderInfo m_SenderInfo;

	public SPMobileMessageServiceProvider.SmsSenderInfo SenderInfo
	{
		get
		{
			return m_SenderInfo;
		}
		set
		{
			m_SenderInfo = value;
		}
	}

	public MessageSplitter(SPMobileMessageServiceProvider.SmsSenderInfo senderInfo)
	{
		if (senderInfo != null)
		{
			m_SenderInfo = senderInfo;
			m_Page = new StringBuilder(Math.Max(senderInfo.MaxSbcsPerMessage, senderInfo.MaxDbcsPerMessage) + 10);
		}
	}

	public virtual bool SplitText(string text, int maxPages, bool hasPageNo, List<string> pages)
	{
		if (text == null || pages == null)
		{
			throw new ArgumentException("Null parameter!");
		}
		pages.Clear();
		maxPages = Math.Min(maxPages, SenderInfo.MaxMessagesPerSend);
		switch (maxPages)
		{
		case 0:
			return true;
		case 1:
			hasPageNo = false;
			break;
		}
		if (text.Length == SplitOnePage(text, 0, 0, null, pages))
		{
			return true;
		}
		pages.Clear();
		int cchReserved = (hasPageNo ? GetLengthOfMaxPageNumber() : 0);
		int i;
		int num;
		for (i = 0; i < text.Length; i += num)
		{
			if (pages.Count >= maxPages)
			{
				break;
			}
			num = SplitOnePage(text, i, cchReserved, null, pages);
		}
		if (hasPageNo)
		{
			AddPageNumber(pages);
		}
		return i == text.Length;
	}

	public virtual bool SplitChunks(List<string> chunks, int maxPagesPerChunk, bool hasPageNo, List<string> pages)
	{
		return SplitChunks(chunks, int.MaxValue, maxPagesPerChunk, hasPageNo, pages);
	}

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
		maxPages = Math.Min(maxPages, SenderInfo.MaxMessagesPerSend);
		if (maxPages == 1)
		{
			hasPageNo = false;
		}
		pages.Clear();
		List<int> list = new List<int>();
		string text = MergeChunks(chunks, list);
		if (SenderInfo.IsLongSMS)
		{
			return text.Length == SplitOnePage(text, 0, 0, null, pages);
		}
		int cchReserved = 0;
		if (hasPageNo)
		{
			if (text.Length == SplitOnePage(text, 0, 0, null, pages))
			{
				return true;
			}
			cchReserved = GetLengthOfMaxPageNumber();
			pages.Clear();
		}
		int num = 0;
		int num2 = 0;
		while (num < text.Length && pages.Count < maxPages)
		{
			int num3 = SplitOnePage(text, num, cchReserved, list, pages);
			if (num + num3 < list[0])
			{
				if (pages.Count - num2 == maxPagesPerChunk)
				{
					num = list[0];
					num2 = pages.Count;
				}
				else
				{
					num += num3;
				}
			}
			else
			{
				num += num3;
				num2 = pages.Count;
			}
			while (list.Count > 0 && num >= list[0])
			{
				list.RemoveAt(0);
			}
		}
		if (hasPageNo)
		{
			AddPageNumber(pages);
		}
		return num == text.Length;
	}

	private int SplitOnePage(string text, int ichStart, int cchReserved, List<int> hardBreaks, List<string> pages)
	{
		m_Page.Length = 0;
		if (text.Length == 0)
		{
			pages.Add(m_Page.ToString());
			return 0;
		}
		int i;
		for (i = ichStart; i < text.Length && char.IsWhiteSpace(text[i]); i++)
		{
		}
		bool flag = false;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int length = -1;
		while (i < text.Length)
		{
			char c = text[i];
			UnicodeCategory unicodeCategory = char.GetUnicodeCategory(c);
			if (!IsSkipChar(c, unicodeCategory))
			{
				if (!flag && IsDbcsChar(c))
				{
					if (m_Page.Length + cchReserved > SenderInfo.MaxDbcsPerMessage)
					{
						break;
					}
					flag = true;
				}
				if (CanBreakBefore(c, unicodeCategory))
				{
					num2 = i;
					num = m_Page.Length;
				}
				m_Page.Append(c);
			}
			i++;
			if (hardBreaks != null && i == hardBreaks[num3])
			{
				for (num3++; num3 < hardBreaks.Count && i == hardBreaks[num3]; num3++)
				{
				}
				length = m_Page.Length;
				break;
			}
			if (CanBreakAfter(c, unicodeCategory))
			{
				num2 = i;
				num = m_Page.Length;
			}
			if (m_Page.Length + cchReserved < CalcMaxCharPerMessage(SenderInfo, flag))
			{
				continue;
			}
			if (i < text.Length)
			{
				if (num3 > 0)
				{
					i = hardBreaks[num3 - 1];
					m_Page.Length = length;
				}
				else if (num + cchReserved >= (int)((double)CalcMaxCharPerMessage(SenderInfo, flag) * 0.9))
				{
					i = num2;
					m_Page.Length = num;
				}
			}
			break;
		}
		if (pages != null && m_Page.Length > 0)
		{
			pages.Add(m_Page.ToString());
		}
		return i - ichStart;
	}

	private int CalcMaxCharPerMessage(SPMobileMessageServiceProvider.SmsSenderInfo SenderInfo, bool isDbcs)
	{
		if (!isDbcs)
		{
			return SenderInfo.MaxSbcsPerMessage;
		}
		return SenderInfo.MaxDbcsPerMessage;
	}

	private string GeneratePageNo(int pageNo, int totalPages)
	{
		pageNo %= 100;
		totalPages %= 100;
		return $"({pageNo}/{totalPages})";
	}

	private int GetLengthOfMaxPageNumber()
	{
		int num = GeneratePageNo(99, 99).Length;
		if (num >= SenderInfo.MaxDbcsPerMessage || num >= SenderInfo.MaxSbcsPerMessage)
		{
			num = 0;
		}
		return num;
	}

	private bool IsSkipChar(char ch, UnicodeCategory cat)
	{
		if ((cat == UnicodeCategory.Control && !char.IsWhiteSpace(ch)) || cat == UnicodeCategory.Surrogate || cat == UnicodeCategory.PrivateUse)
		{
			return true;
		}
		return false;
	}

	private bool IsDbcsChar(char ch)
	{
		if (ch < 'ᄀ')
		{
			return false;
		}
		if ((ch >= '一' && ch <= '鿿') || (ch >= '\u3000' && ch <= '㏿') || (ch >= 'ᄀ' && ch <= 'ᇹ') || (ch >= '가' && ch <= '힣') || (ch >= '\ue815' && ch <= '\ue864') || (ch >= '豈' && ch <= '\ufaff') || (ch >= '︰' && ch <= '\ufe4f') || (ch >= '\uff00' && ch <= '｟') || (ch >= '\ue000' && ch <= '\ue7ff') || (ch >= '㐀' && ch <= '䶵') || (ch >= '①' && ch <= '⓿'))
		{
			return true;
		}
		return false;
	}

	private bool CanBreakBefore(char ch, UnicodeCategory cat)
	{
		if (char.IsWhiteSpace(ch) || cat == UnicodeCategory.OpenPunctuation || cat == UnicodeCategory.InitialQuotePunctuation)
		{
			return true;
		}
		return false;
	}

	private bool CanBreakAfter(char ch, UnicodeCategory cat)
	{
		if (cat == UnicodeCategory.OtherPunctuation || cat == UnicodeCategory.ClosePunctuation || cat == UnicodeCategory.FinalQuotePunctuation || cat == UnicodeCategory.ConnectorPunctuation || cat == UnicodeCategory.DashPunctuation || cat == UnicodeCategory.EnclosingMark)
		{
			return true;
		}
		return false;
	}

	private string MergeChunks(List<string> chunks, List<int> breaks)
	{
		breaks.Clear();
		int num = 0;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string chunk in chunks)
		{
			stringBuilder.Append(chunk);
			num += chunk.Length;
			breaks.Add(num);
		}
		return stringBuilder.ToString();
	}

	private void AddPageNumber(List<string> pages)
	{
		for (int i = 0; i < pages.Count; i++)
		{
			pages[i] = pages[i].Insert(0, GeneratePageNo(i + 1, pages.Count));
		}
	}
}
