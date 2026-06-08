using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Web;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D20 RID: 11552
	internal abstract class BaseDdwRuntime
	{
		// Token: 0x0601BF51 RID: 114513 RVA: 0x0097F4E4 File Offset: 0x0097D6E4
		public BaseDdwRuntime()
		{
			for (int i = 0; i < BaseDdwRuntime.groupSize; i++)
			{
				this.nameIsNulls[i] = true;
			}
		}

		// Token: 0x170091BC RID: 37308
		// (get) Token: 0x0601BF52 RID: 114514 RVA: 0x0097F53B File Offset: 0x0097D73B
		public static string ThreadStampFormat
		{
			get
			{
				return BaseDdwRuntime.threadStampFormat;
			}
		}

		// Token: 0x170091BD RID: 37309
		// (get) Token: 0x0601BF53 RID: 114515 RVA: 0x0097F544 File Offset: 0x0097D744
		public string GetGuid
		{
			get
			{
				return default(Guid).ToString("D", CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x170091BE RID: 37310
		// (get) Token: 0x0601BF54 RID: 114516 RVA: 0x0097F56C File Offset: 0x0097D76C
		public string BlankGif
		{
			get
			{
				return BaseDdwRuntime.blankGif;
			}
		}

		// Token: 0x170091BF RID: 37311
		// (get) Token: 0x0601BF55 RID: 114517 RVA: 0x0097F573 File Offset: 0x0097D773
		public string FilterGif
		{
			get
			{
				return BaseDdwRuntime.filterGif;
			}
		}

		// Token: 0x170091C0 RID: 37312
		// (get) Token: 0x0601BF56 RID: 114518 RVA: 0x0097F57A File Offset: 0x0097D77A
		public string Ascending
		{
			get
			{
				return BaseDdwRuntime.ascending;
			}
		}

		// Token: 0x170091C1 RID: 37313
		// (get) Token: 0x0601BF57 RID: 114519 RVA: 0x0097F581 File Offset: 0x0097D781
		public string Descending
		{
			get
			{
				return BaseDdwRuntime.descending;
			}
		}

		// Token: 0x170091C2 RID: 37314
		// (get) Token: 0x0601BF58 RID: 114520 RVA: 0x0097F588 File Offset: 0x0097D788
		public string RSortGif
		{
			get
			{
				return BaseDdwRuntime.rSortGif;
			}
		}

		// Token: 0x170091C3 RID: 37315
		// (get) Token: 0x0601BF59 RID: 114521 RVA: 0x0097F58F File Offset: 0x0097D78F
		public string SortGif
		{
			get
			{
				return BaseDdwRuntime.sortGif;
			}
		}

		// Token: 0x170091C4 RID: 37316
		// (get) Token: 0x0601BF5A RID: 114522 RVA: 0x0097F596 File Offset: 0x0097D796
		// (set) Token: 0x0601BF5B RID: 114523 RVA: 0x0097F59E File Offset: 0x0097D79E
		internal uint InternalCounter
		{
			get
			{
				return this.internalCounter;
			}
			set
			{
				this.internalCounter = value;
			}
		}

		// Token: 0x170091C5 RID: 37317
		// (get) Token: 0x0601BF5C RID: 114524 RVA: 0x0097F5A7 File Offset: 0x0097D7A7
		// (set) Token: 0x0601BF5D RID: 114525 RVA: 0x0097F5AF File Offset: 0x0097D7AF
		internal int NameChangedCounter
		{
			get
			{
				return this.nameChangedCounter;
			}
			set
			{
				this.nameChangedCounter = value;
			}
		}

		// Token: 0x170091C6 RID: 37318
		// (get) Token: 0x0601BF5E RID: 114526 RVA: 0x0097F5B8 File Offset: 0x0097D7B8
		// (set) Token: 0x0601BF5F RID: 114527 RVA: 0x0097F5C0 File Offset: 0x0097D7C0
		internal bool RangeExceeded
		{
			get
			{
				return this.rangeExceeded;
			}
			set
			{
				this.rangeExceeded = value;
			}
		}

		// Token: 0x0601BF60 RID: 114528 RVA: 0x0097F5CC File Offset: 0x0097D7CC
		public static string GetStringBeforeSeparator(string inputString)
		{
			int num = inputString.IndexOf(";#");
			if (num == -1)
			{
				return string.Empty;
			}
			return inputString.Substring(0, num);
		}

		// Token: 0x0601BF61 RID: 114529 RVA: 0x0097F5F8 File Offset: 0x0097D7F8
		public string UrlBaseName(string targetUrl)
		{
			int num = targetUrl.LastIndexOf('/');
			int num2 = targetUrl.LastIndexOf('.');
			if (num < num2 - 1)
			{
				return targetUrl.Substring(num + 1, num2 - 1 - num);
			}
			return string.Empty;
		}

		// Token: 0x0601BF62 RID: 114530 RVA: 0x0097F634 File Offset: 0x0097D834
		public string GetFileExtension(string targetUrl)
		{
			int num = targetUrl.LastIndexOf('.');
			if (num >= 0)
			{
				return targetUrl.Substring(num + 1, targetUrl.Length - (num + 1));
			}
			return string.Empty;
		}

		// Token: 0x0601BF63 RID: 114531 RVA: 0x0097F668 File Offset: 0x0097D868
		public string ThreadStamp()
		{
			return DateTime.Now.ToString(BaseDdwRuntime.ThreadStampFormat, CultureInfo.InvariantCulture);
		}

		// Token: 0x0601BF64 RID: 114532 RVA: 0x0097F68C File Offset: 0x0097D88C
		public string UrlEncode(string stringToEncode)
		{
			return HttpUtility.UrlEncode(stringToEncode);
		}

		// Token: 0x0601BF65 RID: 114533 RVA: 0x0097F694 File Offset: 0x0097D894
		public string EcmaScriptEncode(string stringToEncode)
		{
			return SPHttpUtility.EcmaScriptStringLiteralEncode(stringToEncode);
		}

		// Token: 0x0601BF66 RID: 114534 RVA: 0x0097F69C File Offset: 0x0097D89C
		public string HtmlDecode(string stringToDecode)
		{
			return SPHttpUtility.HtmlDecode(stringToDecode, true);
		}

		// Token: 0x0601BF67 RID: 114535 RVA: 0x0097F6A8 File Offset: 0x0097D8A8
		public string UrlDirName(string targetUrl)
		{
			try
			{
				int num = targetUrl.IndexOf('/');
				int num2 = targetUrl.LastIndexOf('/');
				if (num < num2)
				{
					return targetUrl.Substring(num, num2 - num);
				}
			}
			catch (Exception)
			{
			}
			return string.Empty;
		}

		// Token: 0x0601BF68 RID: 114536 RVA: 0x0097F6F4 File Offset: 0x0097D8F4
		public int Min(XPathNodeIterator nodeIter)
		{
			int num = int.MaxValue;
			int num2 = 0;
			while (nodeIter.MoveNext())
			{
				try
				{
					int num3 = int.Parse(nodeIter.Current.Value);
					if (num3 < num)
					{
						num = num3;
					}
					num2++;
				}
				catch (FormatException)
				{
				}
			}
			if (num2 > 0)
			{
				return num;
			}
			return int.MinValue;
		}

		// Token: 0x0601BF69 RID: 114537 RVA: 0x0097F750 File Offset: 0x0097D950
		public int Max(XPathNodeIterator nodeIter)
		{
			int num = int.MinValue;
			int num2 = 0;
			while (nodeIter.MoveNext())
			{
				try
				{
					int num3 = int.Parse(nodeIter.Current.Value);
					if (num3 > num)
					{
						num = num3;
					}
					num2++;
				}
				catch (FormatException)
				{
				}
			}
			if (num2 > 0)
			{
				return num;
			}
			return int.MaxValue;
		}

		// Token: 0x0601BF6A RID: 114538 RVA: 0x0097F7AC File Offset: 0x0097D9AC
		public string EnsureAllowedProtocol(string urlToCheck)
		{
			if (urlToCheck != null && urlToCheck.Length > 0 && SPUrlUtility.IsProtocolAllowed(urlToCheck))
			{
				return urlToCheck;
			}
			return string.Empty;
		}

		// Token: 0x0601BF6B RID: 114539 RVA: 0x0097F7CC File Offset: 0x0097D9CC
		public long DateTimeTick(string stringDate)
		{
			try
			{
				if (string.IsNullOrEmpty(stringDate))
				{
					return 0L;
				}
				return this.GetDateTime(stringDate).Ticks;
			}
			catch (FormatException)
			{
			}
			return 0L;
		}

		// Token: 0x0601BF6C RID: 114540 RVA: 0x0097F810 File Offset: 0x0097DA10
		public string FormatDate(string stringDate, long lcid, long formatFlag)
		{
			if (string.IsNullOrEmpty(stringDate))
			{
				return string.Empty;
			}
			try
			{
				DateTime dateTime = this.GetDateTime(stringDate);
				string text = string.Empty;
				if (formatFlag <= 15L && formatFlag >= 1L)
				{
					switch ((int)(formatFlag - 1L))
					{
					case 0:
						text = "d";
						break;
					case 2:
						text = "D";
						break;
					case 3:
						text = "t";
						break;
					case 4:
						text = "g";
						break;
					case 6:
						text = "f";
						break;
					case 11:
						text = "T";
						break;
					case 12:
						text = "G";
						break;
					case 14:
						text = "F";
						break;
					}
				}
				if (text.Length != 0)
				{
					CultureInfo cultureInfo = (CultureInfo)BaseDdwRuntime.cultureInfoTable[lcid];
					if (cultureInfo == null)
					{
						cultureInfo = new CultureInfo((int)lcid);
						BaseDdwRuntime.cultureInfoTable[lcid] = cultureInfo;
					}
					return dateTime.ToString(text, cultureInfo);
				}
			}
			catch (Exception)
			{
				return string.Empty;
			}
			if (stringDate.Length < 12)
			{
				return string.Empty;
			}
			int num = 0;
			int num2 = (int)Convert.ToInt16(stringDate.Substring(0, 4));
			num += 5;
			int num3 = (int)Convert.ToInt16(stringDate.Substring(num, 2));
			num += 3;
			int num4 = (int)Convert.ToInt16(stringDate.Substring(num, 2));
			num += 3;
			int num5 = (int)Convert.ToInt16(stringDate.Substring(num, 2));
			num += 3;
			int num6 = (int)Convert.ToInt16(stringDate.Substring(num, 2));
			string text2 = num3.ToString();
			text2 += "/";
			text2 += num4.ToString();
			text2 += "/";
			text2 += num2.ToString();
			text2 += " ";
			if (num5 < 12)
			{
				if (num5 == 0)
				{
					num5 = 12;
				}
				text2 += num5.ToString();
				text2 += ":";
				if (num6 < 10)
				{
					text2 += "0";
				}
				text2 += num6.ToString();
				text2 += " ";
				text2 += "AM";
			}
			else
			{
				if (num5 > 12)
				{
					num5 -= 12;
				}
				text2 += num5.ToString();
				text2 += ":";
				if (num6 < 10)
				{
					text2 += "0";
				}
				text2 += num6.ToString();
				text2 += " ";
				text2 += "PM";
			}
			return text2;
		}

		// Token: 0x0601BF6D RID: 114541 RVA: 0x0097FAF8 File Offset: 0x0097DCF8
		public string FormatDateTime(string stringDate, long lcid, string formatString)
		{
			string text;
			try
			{
				DateTime dateTime = this.GetDateTime(stringDate);
				if (formatString.Length != 0)
				{
					CultureInfo cultureInfo = (CultureInfo)BaseDdwRuntime.cultureInfoTable[lcid];
					if (cultureInfo == null)
					{
						cultureInfo = new CultureInfo((int)lcid);
						BaseDdwRuntime.cultureInfoTable[lcid] = cultureInfo;
					}
					text = dateTime.ToString(formatString, cultureInfo);
				}
				else
				{
					text = string.Empty;
				}
			}
			catch (Exception)
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x0601BF6E RID: 114542 RVA: 0x0097FB78 File Offset: 0x0097DD78
		public string FormatDateUsingCurrentContext(string stringDate)
		{
			string text;
			try
			{
				text = Microsoft.SharePoint.Utilities.SPUtility.FormatDate(SPContext.Current.Web, this.GetDateTime(stringDate), SPDateFormat.DateOnly);
			}
			catch (Exception)
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x0601BF6F RID: 114543 RVA: 0x0097FBBC File Offset: 0x0097DDBC
		public string FormatDateTimeUsingCurrentContext(string stringDate)
		{
			string text;
			try
			{
				text = Microsoft.SharePoint.Utilities.SPUtility.FormatDate(SPContext.Current.Web, this.GetDateTime(stringDate), SPDateFormat.DateTime);
			}
			catch (Exception)
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x0601BF70 RID: 114544 RVA: 0x0097FC00 File Offset: 0x0097DE00
		public string Today()
		{
			return DateTime.Now.ToString("G", CultureInfo.InvariantCulture);
		}

		// Token: 0x0601BF71 RID: 114545 RVA: 0x0097FC24 File Offset: 0x0097DE24
		public string TodayIso()
		{
			return Microsoft.SharePoint.Utilities.SPUtility.CreateISO8601DateTimeFromSystemDateTime(DateTime.UtcNow);
		}

		// Token: 0x0601BF72 RID: 114546 RVA: 0x0097FC30 File Offset: 0x0097DE30
		public string GenDisplayName(string theValue)
		{
			string text;
			try
			{
				DateTime dateTime = this.GetDateTime(theValue);
				CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
				text = dateTime.ToString("d", currentCulture);
			}
			catch (Exception)
			{
				text = theValue;
			}
			return text;
		}

		// Token: 0x0601BF73 RID: 114547 RVA: 0x0097FC78 File Offset: 0x0097DE78
		public string ConnEncode(string szData)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int i = 0;
			while (i < szData.Length)
			{
				char c = szData[i];
				if (c <= '*')
				{
					switch (c)
					{
					case '#':
						stringBuilder.Append("&23");
						break;
					case '$':
					case '%':
						goto IL_009E;
					case '&':
						stringBuilder.Append("&26");
						break;
					case '\'':
						stringBuilder.Append("&27");
						break;
					default:
						if (c != '*')
						{
							goto IL_009E;
						}
						stringBuilder.Append("&2A");
						break;
					}
				}
				else if (c != ';')
				{
					if (c != '\\')
					{
						goto IL_009E;
					}
					stringBuilder.Append("&5C");
				}
				else
				{
					stringBuilder.Append("&3B");
				}
				IL_00AC:
				i++;
				continue;
				IL_009E:
				stringBuilder.Append(szData[i]);
				goto IL_00AC;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601BF74 RID: 114548 RVA: 0x0097FD48 File Offset: 0x0097DF48
		public bool IfNew(string createdTime)
		{
			bool flag;
			try
			{
				DateTime dateTime = this.GetDateTime(createdTime).AddDays(2.0);
				flag = dateTime >= DateTime.Now;
			}
			catch (Exception)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0601BF75 RID: 114549 RVA: 0x0097FD94 File Offset: 0x0097DF94
		public bool IfNewlyUpdated(string createdTime, string lastRefreshTime)
		{
			bool flag;
			try
			{
				flag = this.GetDateTime(createdTime) > this.GetDateTime(lastRefreshTime);
			}
			catch (Exception)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0601BF76 RID: 114550 RVA: 0x0097FDD0 File Offset: 0x0097DFD0
		public string Counter()
		{
			this.InternalCounter += 1U;
			return this.InternalCounter.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x0601BF77 RID: 114551 RVA: 0x0097FDFE File Offset: 0x0097DFFE
		public bool IfDebug()
		{
			return false;
		}

		// Token: 0x0601BF78 RID: 114552 RVA: 0x0097FE04 File Offset: 0x0097E004
		public string AutoNewLine(string inputString)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int i = 0;
			while (i < inputString.Length)
			{
				char c = inputString[i];
				if (c <= '"')
				{
					if (c != '\n')
					{
						switch (c)
						{
						case ' ':
							if (i > 0 && inputString[i - 1] == ' ')
							{
								stringBuilder.Append("&#160");
							}
							else
							{
								stringBuilder.Append(inputString[i]);
							}
							break;
						case '!':
							goto IL_0109;
						case '"':
							stringBuilder.Append("&quot;");
							break;
						default:
							goto IL_0109;
						}
					}
					else
					{
						stringBuilder.Append("<br/>");
					}
				}
				else
				{
					switch (c)
					{
					case '&':
						stringBuilder.Append("&amp;");
						break;
					case '\'':
						stringBuilder.Append("&#39;");
						break;
					default:
						switch (c)
						{
						case '<':
							stringBuilder.Append("&lt;");
							break;
						case '=':
							goto IL_0109;
						case '>':
							stringBuilder.Append("&gt;");
							break;
						default:
							if (c != '\u00a0')
							{
								goto IL_0109;
							}
							stringBuilder.Append("&#160");
							break;
						}
						break;
					}
				}
				IL_0117:
				i++;
				continue;
				IL_0109:
				stringBuilder.Append(inputString[i]);
				goto IL_0117;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601BF79 RID: 114553 RVA: 0x0097FF3E File Offset: 0x0097E13E
		public string Limit(string inputText, int maxLength, string additionalText)
		{
			if (inputText.Length <= maxLength)
			{
				return inputText;
			}
			return inputText.Substring(0, maxLength) + additionalText;
		}

		// Token: 0x0601BF7A RID: 114554 RVA: 0x0097FF5C File Offset: 0x0097E15C
		public string NameChanged(string theName, long id)
		{
			if (this.nameStrings == null)
			{
				return string.Empty;
			}
			if (id == -100L)
			{
				int num = this.NameChangedCounter;
				this.NameChangedCounter = 0;
				return num.ToString();
			}
			if (id == -1L || this.RangeExceeded)
			{
				if (id == -1L)
				{
					this.NameChangedCounter--;
				}
				this.RangeExceeded = true;
				return " ";
			}
			if (id == 0L)
			{
				this.NameChangedCounter++;
			}
			if (id < 0L || id >= (long)BaseDdwRuntime.groupSize)
			{
				return string.Empty;
			}
			theName = this.GenDisplayName(theName);
			checked
			{
				if (!this.nameIsNulls[(int)((IntPtr)id)] && this.nameStrings[(int)((IntPtr)id)] == theName)
				{
					return string.Empty;
				}
				string text = ((this.nameStrings[(int)((IntPtr)id)] == null || this.nameStrings[(int)((IntPtr)id)].Length == 0) ? " " : this.nameStrings[(int)((IntPtr)id)]);
				this.nameStrings[(int)((IntPtr)id)] = theName;
				this.nameIsNulls[(int)((IntPtr)id)] = false;
				return text;
			}
		}

		// Token: 0x0601BF7B RID: 114555 RVA: 0x00980054 File Offset: 0x0097E254
		private DateTime GetDateTime(string theDate)
		{
			DateTime dateTime;
			try
			{
				dateTime = DateTime.Parse(theDate, CultureInfo.InvariantCulture).ToUniversalTime().ToLocalTime();
			}
			catch (FormatException)
			{
				dateTime = DateTime.Parse(theDate, this.Wp.Web.Locale).ToUniversalTime().ToLocalTime();
			}
			return dateTime;
		}

		// Token: 0x170091C7 RID: 37319
		// (get) Token: 0x0601BF7C RID: 114556 RVA: 0x009800BC File Offset: 0x0097E2BC
		public string Filter
		{
			get
			{
				return "Filter";
			}
		}

		// Token: 0x170091C8 RID: 37320
		// (get) Token: 0x0601BF7D RID: 114557 RVA: 0x009800C3 File Offset: 0x0097E2C3
		public string View
		{
			get
			{
				return "View";
			}
		}

		// Token: 0x170091C9 RID: 37321
		// (get) Token: 0x0601BF7E RID: 114558 RVA: 0x009800CA File Offset: 0x0097E2CA
		public string FormFieldDecoration
		{
			get
			{
				return "urn:schemas-microsoft-com:office:office#";
			}
		}

		// Token: 0x170091CA RID: 37322
		// (get) Token: 0x0601BF7F RID: 114559 RVA: 0x009800D1 File Offset: 0x0097E2D1
		public string SortField
		{
			get
			{
				return "SortField";
			}
		}

		// Token: 0x170091CB RID: 37323
		// (get) Token: 0x0601BF80 RID: 114560 RVA: 0x009800D8 File Offset: 0x0097E2D8
		public string SortDir
		{
			get
			{
				return "SortDir";
			}
		}

		// Token: 0x170091CC RID: 37324
		// (get) Token: 0x0601BF81 RID: 114561 RVA: 0x009800DF File Offset: 0x0097E2DF
		public string ListParameter
		{
			get
			{
				return "ListParam";
			}
		}

		// Token: 0x170091CD RID: 37325
		// (get) Token: 0x0601BF82 RID: 114562 RVA: 0x009800E6 File Offset: 0x0097E2E6
		public string SearchString
		{
			get
			{
				return "SearchString";
			}
		}

		// Token: 0x170091CE RID: 37326
		// (get) Token: 0x0601BF83 RID: 114563 RVA: 0x009800ED File Offset: 0x0097E2ED
		public string RootFolder
		{
			get
			{
				return "RootFolder";
			}
		}

		// Token: 0x170091CF RID: 37327
		// (get) Token: 0x0601BF84 RID: 114564 RVA: 0x009800F4 File Offset: 0x0097E2F4
		public string WPQ
		{
			get
			{
				return "WPQ";
			}
		}

		// Token: 0x170091D0 RID: 37328
		// (get) Token: 0x0601BF85 RID: 114565 RVA: 0x009800FB File Offset: 0x0097E2FB
		public string FreeForm
		{
			get
			{
				return "FreeForm";
			}
		}

		// Token: 0x170091D1 RID: 37329
		// (get) Token: 0x0601BF86 RID: 114566 RVA: 0x00980104 File Offset: 0x0097E304
		public string DefaultUrl
		{
			get
			{
				int currentCompatibilityLevelIndex = this.CurrentCompatibilityLevelIndex;
				if (BaseDdwRuntime._defaultUrl[currentCompatibilityLevelIndex] == null)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						if (BaseDdwRuntime._defaultUrl[currentCompatibilityLevelIndex] == null)
						{
							this.InitializeMapIcon();
						}
					}
				}
				return BaseDdwRuntime._defaultUrl[currentCompatibilityLevelIndex];
			}
		}

		// Token: 0x170091D2 RID: 37330
		// (get) Token: 0x0601BF87 RID: 114567 RVA: 0x0098015C File Offset: 0x0097E35C
		// (set) Token: 0x0601BF88 RID: 114568 RVA: 0x009801E4 File Offset: 0x0097E3E4
		public string MapString
		{
			get
			{
				if (this._mapStr == null)
				{
					try
					{
						using (StreamReader streamReader = new StreamReader((this.wp == null) ? (Microsoft.SharePoint.Utilities.SPUtility.GetVersionedGenericSetupPath("template\\xml", 15) + BaseXsltDataWebPart.mapToIconUrl) : this.wp.StrMapPath))
						{
							this._mapStr = streamReader.ReadToEnd();
						}
					}
					catch (Exception)
					{
					}
				}
				return this._mapStr;
			}
			set
			{
				this._mapStr = value;
			}
		}

		// Token: 0x170091D3 RID: 37331
		// (get) Token: 0x0601BF89 RID: 114569 RVA: 0x009801F0 File Offset: 0x0097E3F0
		public NameValueCollection ProgIDMap
		{
			get
			{
				int currentCompatibilityLevelIndex = this.CurrentCompatibilityLevelIndex;
				if (BaseDdwRuntime._progIDMap[currentCompatibilityLevelIndex] == null)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						if (BaseDdwRuntime._progIDMap[currentCompatibilityLevelIndex] == null)
						{
							this.InitializeMapIcon();
						}
					}
				}
				return BaseDdwRuntime._progIDMap[currentCompatibilityLevelIndex];
			}
		}

		// Token: 0x170091D4 RID: 37332
		// (get) Token: 0x0601BF8A RID: 114570 RVA: 0x00980248 File Offset: 0x0097E448
		public NameValueCollection HtmlProgMap
		{
			get
			{
				return Microsoft.SharePoint.Utilities.SPUtility.HtmlProgMap;
			}
		}

		// Token: 0x170091D5 RID: 37333
		// (get) Token: 0x0601BF8B RID: 114571 RVA: 0x0098024F File Offset: 0x0097E44F
		public NameValueCollection HandleUrlMap
		{
			get
			{
				return Microsoft.SharePoint.Utilities.SPUtility.HandleUrlMap;
			}
		}

		// Token: 0x170091D6 RID: 37334
		// (get) Token: 0x0601BF8C RID: 114572 RVA: 0x00980258 File Offset: 0x0097E458
		public NameValueCollection ExtensionMap
		{
			get
			{
				int currentCompatibilityLevelIndex = this.CurrentCompatibilityLevelIndex;
				if (BaseDdwRuntime._extensionMap[currentCompatibilityLevelIndex] == null)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						if (BaseDdwRuntime._extensionMap[currentCompatibilityLevelIndex] == null)
						{
							this.InitializeMapIcon();
						}
					}
				}
				return BaseDdwRuntime._extensionMap[currentCompatibilityLevelIndex];
			}
		}

		// Token: 0x170091D7 RID: 37335
		// (get) Token: 0x0601BF8D RID: 114573 RVA: 0x009802B0 File Offset: 0x0097E4B0
		public NameValueCollection ProgIDCtrlMap
		{
			get
			{
				int currentCompatibilityLevelIndex = this.CurrentCompatibilityLevelIndex;
				if (BaseDdwRuntime._progIDCtrlMap[currentCompatibilityLevelIndex] == null)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						if (BaseDdwRuntime._progIDCtrlMap[currentCompatibilityLevelIndex] == null)
						{
							this.InitializeMapIcon();
						}
					}
				}
				return BaseDdwRuntime._progIDCtrlMap[currentCompatibilityLevelIndex];
			}
		}

		// Token: 0x170091D8 RID: 37336
		// (get) Token: 0x0601BF8E RID: 114574 RVA: 0x00980308 File Offset: 0x0097E508
		public NameValueCollection ExtensionCtrlMap
		{
			get
			{
				int currentCompatibilityLevelIndex = this.CurrentCompatibilityLevelIndex;
				if (BaseDdwRuntime._extensionCtrlMap[currentCompatibilityLevelIndex] == null)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						if (BaseDdwRuntime._extensionCtrlMap[currentCompatibilityLevelIndex] == null)
						{
							this.InitializeMapIcon();
						}
					}
				}
				return BaseDdwRuntime._extensionCtrlMap[currentCompatibilityLevelIndex];
			}
		}

		// Token: 0x170091D9 RID: 37337
		// (get) Token: 0x0601BF8F RID: 114575 RVA: 0x00980360 File Offset: 0x0097E560
		public NameValueCollection ExtensionAppMap
		{
			get
			{
				int currentCompatibilityLevelIndex = this.CurrentCompatibilityLevelIndex;
				if (BaseDdwRuntime._extensionAppMap[currentCompatibilityLevelIndex] == null)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						if (BaseDdwRuntime._extensionAppMap[currentCompatibilityLevelIndex] == null)
						{
							this.InitializeMapIcon();
						}
					}
				}
				return BaseDdwRuntime._extensionAppMap[currentCompatibilityLevelIndex];
			}
		}

		// Token: 0x170091DA RID: 37338
		// (get) Token: 0x0601BF90 RID: 114576 RVA: 0x009803B8 File Offset: 0x0097E5B8
		public NameValueCollection ProgIdAppMap
		{
			get
			{
				int currentCompatibilityLevelIndex = this.CurrentCompatibilityLevelIndex;
				if (BaseDdwRuntime._progIdAppMap[currentCompatibilityLevelIndex] == null)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						if (BaseDdwRuntime._progIdAppMap[currentCompatibilityLevelIndex] == null)
						{
							this.InitializeMapIcon();
						}
					}
				}
				return BaseDdwRuntime._progIdAppMap[currentCompatibilityLevelIndex];
			}
		}

		// Token: 0x170091DB RID: 37339
		// (get) Token: 0x0601BF91 RID: 114577 RVA: 0x00980410 File Offset: 0x0097E610
		public NameValueCollection ProgIDTextMap
		{
			get
			{
				int currentCompatibilityLevelIndex = this.CurrentCompatibilityLevelIndex;
				if (BaseDdwRuntime._progIDTextMap[currentCompatibilityLevelIndex] == null)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						if (BaseDdwRuntime._progIDTextMap[currentCompatibilityLevelIndex] == null)
						{
							this.InitializeMapIcon();
						}
					}
				}
				return BaseDdwRuntime._progIDTextMap[currentCompatibilityLevelIndex];
			}
		}

		// Token: 0x170091DC RID: 37340
		// (get) Token: 0x0601BF92 RID: 114578 RVA: 0x00980468 File Offset: 0x0097E668
		public NameValueCollection ExtensionTextMap
		{
			get
			{
				int currentCompatibilityLevelIndex = this.CurrentCompatibilityLevelIndex;
				if (BaseDdwRuntime._extensionTextMap[currentCompatibilityLevelIndex] == null)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						if (BaseDdwRuntime._extensionTextMap[currentCompatibilityLevelIndex] == null)
						{
							this.InitializeMapIcon();
						}
					}
				}
				return BaseDdwRuntime._extensionTextMap[currentCompatibilityLevelIndex];
			}
		}

		// Token: 0x170091DD RID: 37341
		// (get) Token: 0x0601BF93 RID: 114579 RVA: 0x009804C0 File Offset: 0x0097E6C0
		// (set) Token: 0x0601BF94 RID: 114580 RVA: 0x009804C8 File Offset: 0x0097E6C8
		public NameValueCollection Vars
		{
			get
			{
				return this.vars;
			}
			set
			{
				this.vars = value;
			}
		}

		// Token: 0x170091DE RID: 37342
		// (get) Token: 0x0601BF95 RID: 114581 RVA: 0x009804D1 File Offset: 0x0097E6D1
		// (set) Token: 0x0601BF96 RID: 114582 RVA: 0x009804D9 File Offset: 0x0097E6D9
		public BaseXsltDataWebPart Wp
		{
			get
			{
				return this.wp;
			}
			set
			{
				this.wp = value;
			}
		}

		// Token: 0x170091DF RID: 37343
		// (get) Token: 0x0601BF97 RID: 114583 RVA: 0x009804E2 File Offset: 0x0097E6E2
		// (set) Token: 0x0601BF98 RID: 114584 RVA: 0x009804EA File Offset: 0x0097E6EA
		internal bool RecordFirstGenConnect
		{
			get
			{
				return this._recordFirstGenConnect;
			}
			set
			{
				this._recordFirstGenConnect = value;
			}
		}

		// Token: 0x0601BF99 RID: 114585 RVA: 0x009804F3 File Offset: 0x0097E6F3
		public bool IsPrivilegedUser()
		{
			return this.Wp.Web != null && this.Wp.IsPrivilegedUser;
		}

		// Token: 0x0601BF9A RID: 114586 RVA: 0x00980510 File Offset: 0x0097E710
		public string PresenceEnabled()
		{
			if (this.Wp.Web == null)
			{
				return string.Empty;
			}
			return this.Wp.Web.EffectivePresenceEnabled.ToString();
		}

		// Token: 0x0601BF9B RID: 114587 RVA: 0x00980548 File Offset: 0x0097E748
		public virtual string FieldFilterImageUrl(string fieldName)
		{
			if (fieldName == null || fieldName.Length == 0)
			{
				return Utility.MakeLayoutsRootServerRelative(this.FilterGif);
			}
			return Utility.MakeLayoutsRootServerRelative(this.BlankGif);
		}

		// Token: 0x0601BF9C RID: 114588 RVA: 0x0098056C File Offset: 0x0097E76C
		public string FieldSortImageUrl(string direction)
		{
			if (direction == this.Descending)
			{
				return Utility.MakeLayoutsRootServerRelative(this.SortGif);
			}
			return Utility.MakeLayoutsRootServerRelative(this.RSortGif);
		}

		// Token: 0x0601BF9D RID: 114589 RVA: 0x00980593 File Offset: 0x0097E793
		public string PagingImageUrl(string direction)
		{
			if (direction == "Previous")
			{
				return Utility.MakeLayoutsRootServerRelative(BaseDdwRuntime.prevGif);
			}
			return Utility.MakeLayoutsRootServerRelative(BaseDdwRuntime.nextGif);
		}

		// Token: 0x170091E0 RID: 37344
		// (get) Token: 0x0601BF9E RID: 114590 RVA: 0x009805B7 File Offset: 0x0097E7B7
		private int CurrentCompatibilityLevelIndex
		{
			get
			{
				if (this.currentIndex == null)
				{
					this.currentIndex = new int?((Microsoft.SharePoint.Utilities.SPUtility.ContextCompatibilityLevel == 15) ? 1 : 0);
				}
				return this.currentIndex.Value;
			}
		}

		// Token: 0x0601BF9F RID: 114591 RVA: 0x009805EC File Offset: 0x0097E7EC
		private void InitializeMapIcon()
		{
			try
			{
				XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this.MapString));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				bool flag = true;
				int currentCompatibilityLevelIndex = this.CurrentCompatibilityLevelIndex;
				BaseDdwRuntime._defaultUrl[currentCompatibilityLevelIndex] = string.Empty;
				BaseDdwRuntime._progIDMap[currentCompatibilityLevelIndex] = new NameValueCollection();
				BaseDdwRuntime._extensionMap[currentCompatibilityLevelIndex] = new NameValueCollection();
				BaseDdwRuntime._progIDCtrlMap[currentCompatibilityLevelIndex] = new NameValueCollection();
				BaseDdwRuntime._progIdAppMap[currentCompatibilityLevelIndex] = new NameValueCollection();
				BaseDdwRuntime._extensionCtrlMap[currentCompatibilityLevelIndex] = new NameValueCollection();
				BaseDdwRuntime._extensionAppMap[currentCompatibilityLevelIndex] = new NameValueCollection();
				BaseDdwRuntime._progIDTextMap[currentCompatibilityLevelIndex] = new NameValueCollection();
				BaseDdwRuntime._extensionTextMap[currentCompatibilityLevelIndex] = new NameValueCollection();
				while (xmlTextReader.Read())
				{
					if (xmlTextReader.LocalName == "ByProgID")
					{
						flag = true;
					}
					else if (xmlTextReader.LocalName == "ByExtension")
					{
						flag = false;
					}
					else if (xmlTextReader.LocalName == "Mapping")
					{
						string text = null;
						string text2 = null;
						string text3 = null;
						string text4 = null;
						string text5 = null;
						if (xmlTextReader.MoveToAttribute("Key"))
						{
							text = xmlTextReader.Value;
						}
						if (xmlTextReader.MoveToAttribute("Value"))
						{
							text2 = xmlTextReader.Value;
						}
						if (xmlTextReader.MoveToAttribute("OpenControl"))
						{
							text3 = xmlTextReader.Value;
						}
						if (xmlTextReader.MoveToAttribute("OpenApp"))
						{
							text4 = xmlTextReader.Value;
						}
						if (xmlTextReader.MoveToAttribute("EditText"))
						{
							text5 = xmlTextReader.Value;
						}
						if (BaseDdwRuntime._defaultUrl[currentCompatibilityLevelIndex].Length == 0 && text2 != null && text == null)
						{
							BaseDdwRuntime._defaultUrl[currentCompatibilityLevelIndex] = text2;
						}
						else if (text2 != null && text != null)
						{
							if (flag)
							{
								this.ProgIDMap[text] = text2;
								if (text3 != null)
								{
									this.ProgIDCtrlMap[text] = text3;
								}
								if (text5 != null)
								{
									this.ProgIDTextMap[text] = text5;
								}
								if (!string.IsNullOrEmpty(text4))
								{
									this.ProgIdAppMap[text] = text4;
								}
							}
							else
							{
								this.ExtensionMap[text] = text2;
								if (text3 != null)
								{
									this.ExtensionCtrlMap[text] = text3;
								}
								else
								{
									this.ExtensionCtrlMap[text] = "SharePoint.OpenDocuments";
								}
								if (text5 == null)
								{
									text5 = " ";
								}
								this.ExtensionTextMap[text] = text5;
								if (!string.IsNullOrEmpty(text4))
								{
									this.ExtensionAppMap[text] = text4;
								}
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0601BFA0 RID: 114592 RVA: 0x00980858 File Offset: 0x0097EA58
		public string SetVar(string szName, string szValue)
		{
			this.Vars[szName] = szValue;
			return "";
		}

		// Token: 0x0601BFA1 RID: 114593 RVA: 0x0098086C File Offset: 0x0097EA6C
		public string GetVar(string szName)
		{
			if (this.Vars[szName] == null)
			{
				return "";
			}
			return this.Vars[szName];
		}

		// Token: 0x0601BFA2 RID: 114594 RVA: 0x0098088E File Offset: 0x0097EA8E
		public bool RecycleBinEnabled()
		{
			return this.wp.Web != null && this.wp.Web.Site.WebApplication.RecycleBinEnabled;
		}

		// Token: 0x0601BFA3 RID: 114595 RVA: 0x009808B9 File Offset: 0x0097EAB9
		public string AutoHyperLink(string szStr, bool preserveWhitespace)
		{
			return szStr;
		}

		// Token: 0x170091E1 RID: 37345
		// (get) Token: 0x0601BFA4 RID: 114596 RVA: 0x009808BC File Offset: 0x0097EABC
		public string GetProgID
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x0601BFA5 RID: 114597 RVA: 0x009808C3 File Offset: 0x0097EAC3
		public string FieldSortParameters(string szName)
		{
			return string.Empty;
		}

		// Token: 0x0601BFA6 RID: 114598 RVA: 0x009808CA File Offset: 0x0097EACA
		public string FieldPrefix()
		{
			return this.FormFieldDecoration;
		}

		// Token: 0x0601BFA7 RID: 114599 RVA: 0x009808D2 File Offset: 0x0097EAD2
		public string FilterLink()
		{
			return string.Empty;
		}

		// Token: 0x0601BFA8 RID: 114600 RVA: 0x009808DC File Offset: 0x0097EADC
		public string ListProperty(string szPropName)
		{
			if (this.wp.SPList == null)
			{
				return string.Empty;
			}
			string text;
			switch (text = szPropName.ToLower(CultureInfo.InvariantCulture))
			{
			case "title":
				return this.wp.SPList.Title;
			case "description":
				return this.wp.SPList.Description;
			case "direction":
				return this.wp.SPList.Direction;
			case "basetype":
				return Convert.ToInt32(this.wp.SPList.BaseType, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
			case "servertemplate":
				return Convert.ToInt32(this.wp.SPList.BaseTemplate, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
			case "defaultviewurl":
				return SPHttpUtility.UrlPathEncodeEx(this.wp.FormUrl["defaultviewurl"], true);
			case "url":
				return this.wp.ListRootFolder;
			case "rootfolderurl":
				return this.wp.ListRootFolder;
			case "version":
				return this.wp.SPList.Version.ToString(CultureInfo.InvariantCulture);
			case "name":
				return this.wp.SPList.InternalName;
			case "moderatedlist":
				if (this.wp.SPList.EnableModeration)
				{
					return "1";
				}
				return "0";
			case "attachmentsdisabled":
				if (this.wp.SPList.EnableAttachments)
				{
					return "0";
				}
				return "1";
			case "multiplemtgdatalist":
				if (this.wp.SPList.MultipleDataList)
				{
					return "1";
				}
				return "0";
			case "templateurl":
				if (this.wp.SPList is SPDocumentLibrary)
				{
					SPDocumentLibrary spdocumentLibrary = (SPDocumentLibrary)this.wp.SPList;
					return this.wp.Web.Url + "/" + spdocumentLibrary.DocumentTemplateUrl;
				}
				return string.Empty;
			case "webimagewidth":
				if (this.wp.SPList is SPDocumentLibrary)
				{
					SPDocumentLibrary spdocumentLibrary2 = (SPDocumentLibrary)this.wp.SPList;
					return spdocumentLibrary2.WebImageWidth.ToString(CultureInfo.InvariantCulture);
				}
				return string.Empty;
			case "webimageheight":
				if (this.wp.SPList is SPDocumentLibrary)
				{
					SPDocumentLibrary spdocumentLibrary3 = (SPDocumentLibrary)this.wp.SPList;
					return spdocumentLibrary3.WebImageHeight.ToString(CultureInfo.InvariantCulture);
				}
				return string.Empty;
			case "thumbnailsize":
				if (this.wp.SPList is SPDocumentLibrary)
				{
					SPDocumentLibrary spdocumentLibrary4 = (SPDocumentLibrary)this.wp.SPList;
					return spdocumentLibrary4.ThumbnailSize.ToString(CultureInfo.InvariantCulture);
				}
				return string.Empty;
			case "itemcount":
				return this.wp.SPList.ItemCount.ToString(CultureInfo.InvariantCulture);
			case "enablecontenttypes":
				if (!this.wp.SPList.ContentTypesEnabled)
				{
					return "0";
				}
				return "1";
			}
			return string.Empty;
		}

		// Token: 0x0601BFA9 RID: 114601 RVA: 0x00980D18 File Offset: 0x0097EF18
		public string MapToIcon(string szProgID, string szExt)
		{
			string text = this.MapToIconNoDefault(szProgID, szExt);
			if (text != null && text.Length != 0)
			{
				return text;
			}
			return this.DefaultUrl;
		}

		// Token: 0x0601BFAA RID: 114602 RVA: 0x00980D44 File Offset: 0x0097EF44
		internal string MapToIconNoDefault(string szProgID, string szExt)
		{
			try
			{
				string text = this.ProgIDMap[szProgID];
				if (text != null && text.Length != 0)
				{
					return text;
				}
				text = this.ExtensionMap[szExt];
				if (text != null && text.Length != 0)
				{
					return text;
				}
			}
			catch (Exception)
			{
			}
			return string.Empty;
		}

		// Token: 0x0601BFAB RID: 114603 RVA: 0x00980DA8 File Offset: 0x0097EFA8
		public string HtmlTransProgID(string szExt)
		{
			return Microsoft.SharePoint.Utilities.SPUtility.HtmlTransProgID(szExt);
		}

		// Token: 0x0601BFAC RID: 114604 RVA: 0x00980DB0 File Offset: 0x0097EFB0
		public string HtmlTransHandleUrl(string szExt)
		{
			return Microsoft.SharePoint.Utilities.SPUtility.HtmlTransHandleUrl(szExt);
		}

		// Token: 0x0601BFAD RID: 114605 RVA: 0x00980DB8 File Offset: 0x0097EFB8
		public string MapToApp(string szProgId, string szExt)
		{
			string text = this.ProgIdAppMap[szProgId];
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			text = this.ExtensionAppMap[szExt];
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return string.Empty;
		}

		// Token: 0x0601BFAE RID: 114606 RVA: 0x00980DF8 File Offset: 0x0097EFF8
		public string MapToControl(string szProgID, string szExt)
		{
			try
			{
				string text = this.ProgIDCtrlMap[szProgID];
				if (text != null && text.Length != 0)
				{
					return text;
				}
				text = this.ExtensionCtrlMap[szExt];
				if (text != null && text.Length != 0)
				{
					return text;
				}
			}
			catch (Exception)
			{
			}
			return string.Empty;
		}

		// Token: 0x0601BFAF RID: 114607 RVA: 0x00980E5C File Offset: 0x0097F05C
		public string MapToAll(string szProgID, string szExt)
		{
			try
			{
				string text = this.ProgIDTextMap[szProgID];
				if (text == null || text.Length == 0)
				{
					text = this.ExtensionTextMap[szExt];
				}
				if (text == null)
				{
					text = string.Empty;
				}
				return string.Concat(new string[]
				{
					this.MapToIcon(szProgID, szExt),
					"|",
					text,
					"|",
					this.MapToControl(szProgID, szExt),
					"|",
					this.MapToApp(szProgID, szExt)
				});
			}
			catch (Exception)
			{
			}
			return this.DefaultUrl + "||";
		}

		// Token: 0x0601BFB0 RID: 114608 RVA: 0x00980F0C File Offset: 0x0097F10C
		public string SelectOptions(string szName)
		{
			return string.Empty;
		}

		// Token: 0x0601BFB1 RID: 114609 RVA: 0x00980F13 File Offset: 0x0097F113
		public string FieldFilterOptions(string szName)
		{
			return string.Empty;
		}

		// Token: 0x0601BFB2 RID: 114610 RVA: 0x00980F1C File Offset: 0x0097F11C
		public string UserLookup(string UserName, string FieldName)
		{
			string text = UserName;
			if (FieldName == "EMail")
			{
				text = this.wp.UserEmails[UserName];
			}
			if (FieldName == "ID")
			{
				text = this.wp.UserIDs[UserName];
			}
			if (FieldName == "Login")
			{
				text = this.wp.UserLogins[UserName];
			}
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}

		// Token: 0x0601BFB3 RID: 114611
		public abstract string URLLookup(string ListName, string FieldAttributeName, string FieldPosition);

		// Token: 0x0601BFB4 RID: 114612 RVA: 0x00980F94 File Offset: 0x0097F194
		public string GenFireServerEvent(string szEventStr)
		{
			if (this.wp.Page != null)
			{
				string text;
				if (this.wp is DataFormWebPart)
				{
					DataFormWebPart dataFormWebPart = this.wp as DataFormWebPart;
					int length = "__connect={".Length;
					if (dataFormWebPart != null && dataFormWebPart.AsyncRefresh && dataFormWebPart.PostBackObject != null && string.Compare(szEventStr, 0, "__connect={", 0, length, StringComparison.Ordinal) != 0)
					{
						text = this.wp.Page.ClientScript.GetPostBackEventReference(dataFormWebPart.PostBackObject, "%%ZZ");
						return text.Replace("%%ZZ", szEventStr);
					}
				}
				text = this.wp.Page.ClientScript.GetPostBackEventReference(this.wp, "%%ZZ");
				return text.Replace("%%ZZ", szEventStr);
			}
			return string.Empty;
		}

		// Token: 0x0601BFB5 RID: 114613 RVA: 0x0098105C File Offset: 0x0097F25C
		public string GenFireServerEventEncode(string szEventStr)
		{
			if (this.wp.Page != null)
			{
				string text = this.wp.Page.ClientScript.GetPostBackEventReference(this.wp, "%%ZZ");
				text = text.Replace("'", "&apos;");
				return text.Replace("%%ZZ", szEventStr);
			}
			return string.Empty;
		}

		// Token: 0x0601BFB6 RID: 114614 RVA: 0x009810BA File Offset: 0x0097F2BA
		public string GenFireConnection(string szConnectStr, string szOtherPostback)
		{
			if (this._recordFirstGenConnect)
			{
				this.wp.RecordConnectCommand(szConnectStr, false);
			}
			return this.GenFireServerEvent("__connect={" + szConnectStr + "};" + szOtherPostback);
		}

		// Token: 0x0601BFB7 RID: 114615 RVA: 0x009810EC File Offset: 0x0097F2EC
		public XPathNodeIterator GetRatingsData(string itemId)
		{
			XPathNodeIterator xpathNodeIterator;
			try
			{
				xpathNodeIterator = BaseDdwRuntime.RatingsDataManager.GetRatingsData(itemId, this.Wp);
			}
			catch (Exception ex)
			{
				XPathDocument xpathDocument = new XPathDocument(new XmlTextReader(new StringReader("<error>" + ex.Message + "</error>"))
				{
					DtdProcessing = DtdProcessing.Prohibit
				});
				xpathNodeIterator = xpathDocument.CreateNavigator().Select("/");
			}
			return xpathNodeIterator;
		}

		// Token: 0x0601BFB8 RID: 114616 RVA: 0x0098115C File Offset: 0x0097F35C
		public string GetCurrentBuildVersion()
		{
			return Microsoft.SharePoint.Upgrade.SPUtility.CurrentBuildVersion.ToString();
		}

		// Token: 0x0601BFB9 RID: 114617 RVA: 0x00981168 File Offset: 0x0097F368
		public bool AllowSilverlightPrompt()
		{
			return SPContext.Current == null || SPContext.Current.Site.WebApplication.AllowSilverlightPrompt;
		}

		// Token: 0x0601BFBA RID: 114618 RVA: 0x00981188 File Offset: 0x0097F388
		// Note: this type is marked as 'beforefieldinit'.
		static BaseDdwRuntime()
		{
			string[] array = new string[2];
			BaseDdwRuntime._defaultUrl = array;
			NameValueCollection[] array2 = new NameValueCollection[2];
			BaseDdwRuntime._progIDMap = array2;
			NameValueCollection[] array3 = new NameValueCollection[2];
			BaseDdwRuntime._extensionMap = array3;
			NameValueCollection[] array4 = new NameValueCollection[2];
			BaseDdwRuntime._progIDCtrlMap = array4;
			NameValueCollection[] array5 = new NameValueCollection[2];
			BaseDdwRuntime._extensionCtrlMap = array5;
			NameValueCollection[] array6 = new NameValueCollection[2];
			BaseDdwRuntime._progIDTextMap = array6;
			NameValueCollection[] array7 = new NameValueCollection[2];
			BaseDdwRuntime._extensionTextMap = array7;
			NameValueCollection[] array8 = new NameValueCollection[2];
			BaseDdwRuntime._extensionAppMap = array8;
			NameValueCollection[] array9 = new NameValueCollection[2];
			BaseDdwRuntime._progIdAppMap = array9;
		}

		// Token: 0x040175EB RID: 95723
		public const string FormatDateTimeStr = "yyyy-MM-ddTHH:mm:ssZ";

		// Token: 0x040175EC RID: 95724
		public const long FORMATDATE_SHOWDATE = 1L;

		// Token: 0x040175ED RID: 95725
		public const long FORMATDATE_LONGDATE = 2L;

		// Token: 0x040175EE RID: 95726
		public const long FORMATDATE_SHOWTIME = 4L;

		// Token: 0x040175EF RID: 95727
		public const long FORMATDATE_LONGTIME = 8L;

		// Token: 0x040175F0 RID: 95728
		private const string filter = "Filter";

		// Token: 0x040175F1 RID: 95729
		internal const string view = "View";

		// Token: 0x040175F2 RID: 95730
		private const string formFieldDecoration = "urn:schemas-microsoft-com:office:office#";

		// Token: 0x040175F3 RID: 95731
		private const string sortField = "SortField";

		// Token: 0x040175F4 RID: 95732
		private const string sortDir = "SortDir";

		// Token: 0x040175F5 RID: 95733
		private const string listParameter = "ListParam";

		// Token: 0x040175F6 RID: 95734
		private const string searchString = "SearchString";

		// Token: 0x040175F7 RID: 95735
		private const string rootFolder = "RootFolder";

		// Token: 0x040175F8 RID: 95736
		private const string wpq = "WPQ";

		// Token: 0x040175F9 RID: 95737
		private const string freeForm = "FreeForm";

		// Token: 0x040175FA RID: 95738
		private static readonly int groupSize = 7;

		// Token: 0x040175FB RID: 95739
		private string[] nameStrings = new string[BaseDdwRuntime.groupSize];

		// Token: 0x040175FC RID: 95740
		private bool[] nameIsNulls = new bool[BaseDdwRuntime.groupSize];

		// Token: 0x040175FD RID: 95741
		internal BaseXsltDataWebPart wp;

		// Token: 0x040175FE RID: 95742
		private static readonly string threadStampFormat = "yyyyMMddHHmmss";

		// Token: 0x040175FF RID: 95743
		private static readonly string prevGif = "images/prev.gif";

		// Token: 0x04017600 RID: 95744
		private static readonly string nextGif = "images/next.gif";

		// Token: 0x04017601 RID: 95745
		private static readonly string sortGif = "images/sort.gif";

		// Token: 0x04017602 RID: 95746
		private static readonly string descending = "Desc";

		// Token: 0x04017603 RID: 95747
		private static readonly string ascending = "Asc";

		// Token: 0x04017604 RID: 95748
		private static readonly string rSortGif = "images/rsort.gif";

		// Token: 0x04017605 RID: 95749
		private static readonly string filterGif = "images/filter.gif";

		// Token: 0x04017606 RID: 95750
		private static readonly string blankGif = "images/blank.gif";

		// Token: 0x04017607 RID: 95751
		private uint internalCounter;

		// Token: 0x04017608 RID: 95752
		private int nameChangedCounter;

		// Token: 0x04017609 RID: 95753
		private bool rangeExceeded;

		// Token: 0x0401760A RID: 95754
		internal static Hashtable cultureInfoTable = new Hashtable();

		// Token: 0x0401760B RID: 95755
		private static string[] _defaultUrl;

		// Token: 0x0401760C RID: 95756
		private string _mapStr;

		// Token: 0x0401760D RID: 95757
		private static NameValueCollection[] _progIDMap;

		// Token: 0x0401760E RID: 95758
		private static NameValueCollection[] _extensionMap;

		// Token: 0x0401760F RID: 95759
		private static NameValueCollection[] _progIDCtrlMap;

		// Token: 0x04017610 RID: 95760
		private static NameValueCollection[] _extensionCtrlMap;

		// Token: 0x04017611 RID: 95761
		private static NameValueCollection[] _progIDTextMap;

		// Token: 0x04017612 RID: 95762
		private static NameValueCollection[] _extensionTextMap;

		// Token: 0x04017613 RID: 95763
		private static NameValueCollection[] _extensionAppMap;

		// Token: 0x04017614 RID: 95764
		private static NameValueCollection[] _progIdAppMap;

		// Token: 0x04017615 RID: 95765
		private NameValueCollection vars = new NameValueCollection();

		// Token: 0x04017616 RID: 95766
		private bool _recordFirstGenConnect;

		// Token: 0x04017617 RID: 95767
		private int? currentIndex;

		// Token: 0x02002D21 RID: 11553
		private static class RatingsDataManager
		{
			// Token: 0x0601BFBB RID: 114619 RVA: 0x00981280 File Offset: 0x0097F480
			public static XPathNodeIterator GetRatingsData(string itemId, BaseXsltDataWebPart wp)
			{
				string ratingsDataXmlString = BaseDdwRuntime.RatingsDataManager.GetRatingsDataXmlString(itemId, wp);
				XPathDocument xpathDocument = new XPathDocument(new XmlTextReader(new StringReader(ratingsDataXmlString))
				{
					DtdProcessing = DtdProcessing.Prohibit
				});
				return xpathDocument.CreateNavigator().Select("/*");
			}

			// Token: 0x0601BFBC RID: 114620 RVA: 0x009812C0 File Offset: 0x0097F4C0
			private static string GetRatingsDataXmlString(string itemId, BaseXsltDataWebPart wp)
			{
				string siteID = BaseDdwRuntime.RatingsDataManager.GetSiteID();
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<RatingsData>");
				if (itemId != "-1")
				{
					stringBuilder.Append(BaseDdwRuntime.RatingsDataManager.BuildFragmentForRatingsControlObject(itemId, siteID, wp));
				}
				else
				{
					stringBuilder.Append(BaseDdwRuntime.RatingsDataManager.GetFragmentForRatingsCommonDataObject(siteID));
				}
				stringBuilder.Append("</RatingsData>");
				return stringBuilder.ToString();
			}

			// Token: 0x0601BFBD RID: 114621 RVA: 0x00981324 File Offset: 0x0097F524
			private static string GetFragmentForRatingsCommonDataObject(string siteId)
			{
				if (string.IsNullOrEmpty(siteId))
				{
					return null;
				}
				string fragKey = BaseDdwRuntime.RatingsDataManager.GetFragKey(siteId);
				if (!BaseDdwRuntime.RatingsDataManager.cache.ContainsKey(fragKey))
				{
					BaseDdwRuntime.RatingsDataManager.cache[fragKey] = BaseDdwRuntime.RatingsDataManager.BuildFragmentForRatingsCommonDataObject(siteId);
				}
				string text = BaseDdwRuntime.RatingsDataManager.cache[fragKey];
				return text + BaseDdwRuntime.RatingsDataManager.BuildIsUserAnonymousFragment();
			}

			// Token: 0x0601BFBE RID: 114622 RVA: 0x0098137C File Offset: 0x0097F57C
			private static string BuildFragmentForRatingsCommonDataObject(string siteId)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<SessionID>");
				stringBuilder.Append(BaseDdwRuntime.RatingsDataManager.GetSessionID());
				stringBuilder.Append("</SessionID>");
				stringBuilder.Append("<WebID>");
				stringBuilder.Append(BaseDdwRuntime.RatingsDataManager.GetWebID());
				stringBuilder.Append("</WebID>");
				stringBuilder.Append("<SiteID>");
				stringBuilder.Append(BaseDdwRuntime.RatingsDataManager.GetSiteID());
				stringBuilder.Append("</SiteID>");
				stringBuilder.Append("<NewRatingIconUrl_EcmaScriptEncoded>");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(BaseDdwRuntime.RatingsDataManager.GetRootWebProperty("Ratings_NewRatingIconUrl", siteId)));
				stringBuilder.Append("</NewRatingIconUrl_EcmaScriptEncoded>");
				stringBuilder.Append("<EmptyRatingIconUrl_EcmaScriptEncoded>");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(BaseDdwRuntime.RatingsDataManager.GetRootWebProperty("Ratings_EmptyIconUrl", siteId)));
				stringBuilder.Append("</EmptyRatingIconUrl_EcmaScriptEncoded>");
				stringBuilder.Append("<CurrentBuildVersion>");
				stringBuilder.Append(Microsoft.SharePoint.Upgrade.SPUtility.CurrentBuildVersion.ToString());
				stringBuilder.Append("</CurrentBuildVersion>");
				stringBuilder.Append(BaseDdwRuntime.RatingsDataManager.BuildFeatureActivatedFragment(siteId));
				return stringBuilder.ToString();
			}

			// Token: 0x0601BFBF RID: 114623 RVA: 0x00981498 File Offset: 0x0097F698
			private static string BuildFragmentForRatingsControlObject(string itemId, string siteId, BaseXsltDataWebPart wp)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<RatingImageStripUrl>");
				if (!Thread.CurrentThread.CurrentUICulture.TextInfo.IsRightToLeft)
				{
					stringBuilder.Append(BaseDdwRuntime.RatingsDataManager.GetRootWebProperty("Ratings_ImageStripUrl", siteId));
				}
				else
				{
					stringBuilder.Append(BaseDdwRuntime.RatingsDataManager.GetRootWebProperty("Ratings_ImageStripRtlUrl", siteId));
				}
				stringBuilder.Append("</RatingImageStripUrl>");
				stringBuilder.Append(BaseDdwRuntime.RatingsDataManager.BuildFeatureActivatedFragment(siteId));
				stringBuilder.Append(BaseDdwRuntime.RatingsDataManager.BuildIsUserAnonymousFragment());
				int num = Convert.ToInt32(itemId, 10);
				XsltListViewWebPart xsltListViewWebPart = wp as XsltListViewWebPart;
				if (xsltListViewWebPart != null)
				{
					SPListNavigator splistNavigator = xsltListViewWebPart._dataNavigator as SPListNavigator;
					if (splistNavigator != null)
					{
						SPListItem itemById = splistNavigator.ListItems.GetItemById(num);
						if (itemById != null)
						{
							SPContentType contentType = itemById.ContentType;
							if (contentType != null)
							{
								if (BaseDdwRuntime.RatingsDataManager.ContainsFieldById(BaseDdwRuntime.RatingsDataManager.averageRatingFieldId, contentType.Fields))
								{
									stringBuilder.Append("<ItemContentTypeContainsField>true</ItemContentTypeContainsField>");
								}
								else
								{
									stringBuilder.Append("<ItemContentTypeContainsField>false</ItemContentTypeContainsField>");
								}
							}
						}
					}
				}
				return stringBuilder.ToString();
			}

			// Token: 0x0601BFC0 RID: 114624 RVA: 0x0098158C File Offset: 0x0097F78C
			private static string BuildFeatureActivatedFragment(string siteId)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<FeatureActivated>");
				stringBuilder.Append(BaseDdwRuntime.RatingsDataManager.GetRootWebProperty("Ratings_FeatureActivated", siteId));
				stringBuilder.Append("</FeatureActivated>");
				return stringBuilder.ToString();
			}

			// Token: 0x0601BFC1 RID: 114625 RVA: 0x009815D0 File Offset: 0x0097F7D0
			private static string BuildIsUserAnonymousFragment()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<IsUserAnonymous>");
				if (SPContext.Current.Web.CurrentUser == null)
				{
					stringBuilder.Append("true");
				}
				else
				{
					stringBuilder.Append("false");
				}
				stringBuilder.Append("</IsUserAnonymous>");
				return stringBuilder.ToString();
			}

			// Token: 0x0601BFC2 RID: 114626 RVA: 0x0098162C File Offset: 0x0097F82C
			private static bool ContainsFieldById(Guid id, SPFieldCollection fieldColl)
			{
				return BaseDdwRuntime.RatingsDataManager.GetFieldById(id, fieldColl) != null;
			}

			// Token: 0x0601BFC3 RID: 114627 RVA: 0x0098163C File Offset: 0x0097F83C
			private static SPField GetFieldById(Guid id, SPFieldCollection fieldColl)
			{
				if (fieldColl != null)
				{
					foreach (object obj in fieldColl)
					{
						SPField spfield = (SPField)obj;
						if (spfield.Id == id)
						{
							return spfield;
						}
					}
				}
				return null;
			}

			// Token: 0x0601BFC4 RID: 114628 RVA: 0x009816A4 File Offset: 0x0097F8A4
			private static string GetRootWebProperty(string propertyName, string siteId)
			{
				string text = BaseDdwRuntime.RatingsDataManager.EnsureProperitesCached(siteId);
				string text2;
				BaseDdwRuntime.RatingsDataManager.cache.TryGetValue(text, out text2);
				string text3 = text2 + "_" + propertyName;
				string rootWebPropertyFallback;
				BaseDdwRuntime.RatingsDataManager.cache.TryGetValue(text3, out rootWebPropertyFallback);
				if (string.IsNullOrEmpty(rootWebPropertyFallback))
				{
					rootWebPropertyFallback = BaseDdwRuntime.RatingsDataManager.GetRootWebPropertyFallback(propertyName);
				}
				return rootWebPropertyFallback;
			}

			// Token: 0x0601BFC5 RID: 114629 RVA: 0x009816F4 File Offset: 0x0097F8F4
			private static string EnsureProperitesCached(string siteId)
			{
				string rootWebKey = BaseDdwRuntime.RatingsDataManager.GetRootWebKey(siteId);
				if (!BaseDdwRuntime.RatingsDataManager.cache.ContainsKey(rootWebKey))
				{
					BaseDdwRuntime.RatingsDataManager.CacheRatingsProperties(rootWebKey);
				}
				return rootWebKey;
			}

			// Token: 0x0601BFC6 RID: 114630 RVA: 0x00981780 File Offset: 0x0097F980
			private static void CacheRatingsProperties(string rootWebIdKey)
			{
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					SPWeb rootWeb;
					SPPropertyBag rootWebProperties;
					try
					{
						rootWeb = SPContext.Current.Site.RootWeb;
						rootWebProperties = rootWeb.Properties;
					}
					catch (UnauthorizedAccessException)
					{
						rootWeb = null;
						rootWebProperties = null;
						try
						{
							SPSecurity.RunWithElevatedPrivileges(delegate
							{
								using (SPSite spsite = new SPSite(SPContext.Current.Site.ID))
								{
									rootWeb = spsite.RootWeb;
									rootWebProperties = rootWeb.Properties;
								}
							});
						}
						catch (Exception)
						{
							rootWeb = null;
							rootWebProperties = null;
						}
					}
					if (rootWeb != null && rootWebProperties != null)
					{
						string text = rootWeb.ID.ToString();
						string text2 = rootWebProperties["Ratings_ImageStripUrl"];
						string text3 = rootWebProperties["Ratings_ImageStripRtlUrl"];
						string text4 = rootWebProperties["Ratings_NewRatingIconUrl"];
						string text5 = rootWebProperties["Ratings_EmptyIconUrl"];
						string text6 = rootWebProperties["Ratings_FeatureActivated"];
						BaseDdwRuntime.RatingsDataManager.cache[rootWebIdKey] = text;
						BaseDdwRuntime.RatingsDataManager.cache[text + "_Ratings_ImageStripUrl"] = text2;
						BaseDdwRuntime.RatingsDataManager.cache[text + "_Ratings_ImageStripRtlUrl"] = text3;
						BaseDdwRuntime.RatingsDataManager.cache[text + "_Ratings_NewRatingIconUrl"] = text4;
						BaseDdwRuntime.RatingsDataManager.cache[text + "_Ratings_EmptyIconUrl"] = text5;
						BaseDdwRuntime.RatingsDataManager.cache[text + "_Ratings_FeatureActivated"] = text6;
					}
				}
			}

			// Token: 0x0601BFC7 RID: 114631 RVA: 0x00981974 File Offset: 0x0097FB74
			private static string GetRootWebPropertyFallback(string propertyName)
			{
				ULS.SendTraceTag(1718843696U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "RatingsDataManager: Unable to access root web properties; using default values for ratings properties", null);
				string text = "/" + Microsoft.SharePoint.Utilities.SPUtility.ContextLayoutsFolder + "/images/";
				if (propertyName != null)
				{
					if (propertyName == "Ratings_ImageStripUrl")
					{
						return text + "Ratings.png";
					}
					if (propertyName == "Ratings_ImageStripRtlUrl")
					{
						return text + "Ratingsrtl.png";
					}
					if (propertyName == "Ratings_NewRatingIconUrl")
					{
						return text + "RatingsNew.png";
					}
					if (propertyName == "Ratings_EmptyIconUrl")
					{
						return text + "RatingsEmpty.png";
					}
					if (propertyName == "Ratings_FeatureActivated")
					{
						return "false";
					}
				}
				return string.Empty;
			}

			// Token: 0x0601BFC8 RID: 114632 RVA: 0x00981A30 File Offset: 0x0097FC30
			private static string GetFragKey(string siteId)
			{
				return "frag_" + siteId;
			}

			// Token: 0x0601BFC9 RID: 114633 RVA: 0x00981A3D File Offset: 0x0097FC3D
			private static string GetRootWebKey(string siteId)
			{
				return "rwid_" + siteId;
			}

			// Token: 0x0601BFCA RID: 114634 RVA: 0x00981A4A File Offset: 0x0097FC4A
			private static string GetSessionID()
			{
				if (HttpContext.Current != null && HttpContext.Current.Session != null)
				{
					return HttpContext.Current.Session.SessionID;
				}
				return string.Empty;
			}

			// Token: 0x0601BFCB RID: 114635 RVA: 0x00981A74 File Offset: 0x0097FC74
			private static string GetWebID()
			{
				if (SPContext.Current != null && SPContext.Current.Web != null)
				{
					return SPContext.Current.Web.ID.ToString();
				}
				return string.Empty;
			}

			// Token: 0x0601BFCC RID: 114636 RVA: 0x00981AB8 File Offset: 0x0097FCB8
			private static string GetSiteID()
			{
				if (SPContext.Current != null && SPContext.Current.Site != null)
				{
					return SPContext.Current.Site.ID.ToString();
				}
				return string.Empty;
			}

			// Token: 0x04017618 RID: 95768
			private const string ImageStripUrl_Name = "Ratings_ImageStripUrl";

			// Token: 0x04017619 RID: 95769
			private const string ImageStripRtlUrl_Name = "Ratings_ImageStripRtlUrl";

			// Token: 0x0401761A RID: 95770
			private const string NewRatingIconUrl_Name = "Ratings_NewRatingIconUrl";

			// Token: 0x0401761B RID: 95771
			private const string EmptyIconUrl_Name = "Ratings_EmptyIconUrl";

			// Token: 0x0401761C RID: 95772
			private const string FeatureActivated_Name = "Ratings_FeatureActivated";

			// Token: 0x0401761D RID: 95773
			private const string ImageStripUrl_Value = "Ratings.png";

			// Token: 0x0401761E RID: 95774
			private const string ImageStripRtlUrl_Value = "Ratingsrtl.png";

			// Token: 0x0401761F RID: 95775
			private const string NewRatingIconUrl_Value = "RatingsNew.png";

			// Token: 0x04017620 RID: 95776
			private const string EmptyIconUrl_Value = "RatingsEmpty.png";

			// Token: 0x04017621 RID: 95777
			private const string FeatureActivated_False_Value = "false";

			// Token: 0x04017622 RID: 95778
			private const string rwIdKeyPrefix = "rwid_";

			// Token: 0x04017623 RID: 95779
			private const string fragKeyPrefix = "frag_";

			// Token: 0x04017624 RID: 95780
			private static Dictionary<string, string> cache = new Dictionary<string, string>();

			// Token: 0x04017625 RID: 95781
			private static readonly Guid averageRatingFieldId = new Guid("5a14d1ab-1513-48c7-97b3-657a5ba6c742");
		}
	}
}
