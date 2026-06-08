using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal static class SPWikiUtility
{
	private abstract class WriteHtmlLinkPostProcessRecord
	{
		private int m_offset;

		private string m_keyword;

		private string m_target;

		private string m_display;

		private bool m_broken;

		private uint m_linkIndex;

		private string m_serverRelativeUrl;

		public int Offset => m_offset;

		public string Keyword => m_keyword;

		public string Target
		{
			get
			{
				return m_target;
			}
			protected set
			{
				m_target = value;
			}
		}

		public string Display => m_display;

		public uint LinkIndex => m_linkIndex;

		public bool Broken
		{
			get
			{
				return m_broken;
			}
			set
			{
				m_broken = value;
			}
		}

		public string ServerRelativeUrl
		{
			get
			{
				return m_serverRelativeUrl;
			}
			protected set
			{
				m_serverRelativeUrl = value;
			}
		}

		public WriteHtmlLinkPostProcessRecord(int offset, string keyword, string target, string display, uint linkIndex, string serverRelUrl)
		{
			m_offset = offset;
			m_keyword = keyword;
			m_target = target;
			m_display = display;
			m_linkIndex = linkIndex;
			m_serverRelativeUrl = serverRelUrl;
			m_broken = true;
		}

		public abstract void AppendSqlQuery(SPSqlCommand cmd, SPWeb currentWeb);

		public abstract void ProcessSqlResult(SqlDataReader reader, SPWeb currentWeb);

		public virtual void WriteHtmlLink(StringBuilder output, SPList list)
		{
			AppendHtmlLink(output, list, LinkIndex, Keyword, Target, Display, Broken, ServerRelativeUrl, Display);
		}
	}

	private class FileOrFolderWriteHtmlLinkPostProcessRecord : WriteHtmlLinkPostProcessRecord
	{
		private string m_fileNameTry1;

		private string m_fileNameTry2;

		private string m_folderNameTry1;

		public FileOrFolderWriteHtmlLinkPostProcessRecord(int offset, string keyword, string target, string display, uint linkIndex, string serverRelativeUrl, string fileNameTry1, string folderNameTry1, string fileNameTry2)
			: base(offset, keyword, target, display, linkIndex, serverRelativeUrl)
		{
			m_fileNameTry1 = fileNameTry1;
			m_folderNameTry1 = folderNameTry1;
			m_fileNameTry2 = fileNameTry2;
		}

		public override void AppendSqlQuery(SPSqlCommand cmd, SPWeb currentWeb)
		{
			cmd.AppendQuery("EXEC dbo.proc_ResolveWikiLinkFile ");
			cmd.AppendGuid(currentWeb.Site.ID, bAddComma: true);
			cmd.AppendInt((int)base.LinkIndex, bAddComma: true);
			cmd.AppendLiteral(SPUtility.ServerUrlToStoreUrl(m_fileNameTry1), bAddComma: true);
			cmd.AppendLiteral(SPUtility.ServerUrlToStoreUrl(m_folderNameTry1), bAddComma: true);
			if (m_fileNameTry1 == m_fileNameTry2)
			{
				cmd.AppendLiteral(null);
			}
			else
			{
				cmd.AppendLiteral(SPUtility.ServerUrlToStoreUrl(m_fileNameTry2));
			}
			cmd.AppendQuery(";");
		}

		public override void ProcessSqlResult(SqlDataReader reader, SPWeb currentWeb)
		{
			if (reader.GetValue(1) is string text)
			{
				base.Broken = false;
				base.ServerRelativeUrl = "/" + text;
			}
		}
	}

	private class ListItemWriteHtmlLinkPostProcessRecord : WriteHtmlLinkPostProcessRecord
	{
		private string m_listName;

		private Guid m_listId;

		private int m_itemId;

		public ListItemWriteHtmlLinkPostProcessRecord(int offset, string keyword, string target, string display, uint linkIndex, string serverRelativeUrl, string listName, Guid listId, int itemId)
			: base(offset, keyword, target, display, linkIndex, serverRelativeUrl)
		{
			m_listName = listName;
			m_listId = listId;
			m_itemId = itemId;
		}

		public override void AppendSqlQuery(SPSqlCommand cmd, SPWeb currentWeb)
		{
			cmd.AppendQuery("EXEC dbo.proc_ResolveWikiLinkItem ");
			cmd.AppendGuid(currentWeb.Site.ID, bAddComma: true);
			cmd.AppendInt((int)base.LinkIndex, bAddComma: true);
			cmd.AppendGuid(m_listId, bAddComma: true);
			cmd.AppendInt(m_itemId);
			cmd.AppendQuery(";");
		}

		public override void ProcessSqlResult(SqlDataReader reader, SPWeb currentWeb)
		{
			if (reader.GetValue(1) is string text)
			{
				base.Broken = false;
				base.ServerRelativeUrl = "/" + text;
				base.Target = m_listName + "/" + m_itemId.ToString(CultureInfo.InvariantCulture);
			}
		}
	}

	private const string WIKIOPENBRACKET = "[[";

	private const string WIKICLOSEBRACKET = "]]";

	private const string WIKIOPENESCAPED = "\\[[";

	private const string WIKICLOSEESCAPED = "\\]]";

	internal const string WikiKeywordSharepoint = "List";

	internal const string WikiKeywordEmbed = "File";

	internal const string WikiKeywordListview = "View";

	internal const string WikiKeywordCategory = "Category";

	internal const string WikiKeywordReserved = "Reserved";

	internal const string WikiRedirectUrlQueryParam = "url";

	internal const string WikiRedirectKeywordQueryParam = "keyword";

	internal const string WikiRedirectTargetQueryParam = "target";

	internal const string FormsFolder = "Forms/";

	private static Regex m_RegexWikiLinkV4Split;

	private static Regex m_RegexWikiLinkV4Match;

	private static Regex m_RegexWikiLinkV3Match;

	internal static Regex RegexWikiLinkV4Split
	{
		get
		{
			if (m_RegexWikiLinkV4Split == null)
			{
				m_RegexWikiLinkV4Split = new Regex("(?<wikilink><a[^>]*?class=\"?(ms-wikilink|ms-missinglink)\"?\\s+href=\"[^\"]*\">.*?</a>)", RegexOptions.ExplicitCapture | RegexOptions.Compiled | RegexOptions.Singleline);
			}
			return m_RegexWikiLinkV4Split;
		}
	}

	internal static Regex RegexWikiLinkV4Match
	{
		get
		{
			if (m_RegexWikiLinkV4Match == null)
			{
				m_RegexWikiLinkV4Match = new Regex("^<a\\s+id=\"?(?<idData>[^\"]*?)\"?\\s+class=\"?(?<linkClass>ms-wikilink|ms-missinglink)\"?\\s+href=\"(?<url>[^\"]*)\">(?<display>.*?)</a>$", RegexOptions.Compiled | RegexOptions.Singleline);
			}
			return m_RegexWikiLinkV4Match;
		}
	}

	internal static Regex RegexWikiLinkV3Match
	{
		get
		{
			if (m_RegexWikiLinkV3Match == null)
			{
				m_RegexWikiLinkV3Match = new Regex("^<a\\s+class=\"?(?<linkClass>ms-wikilink|ms-missinglink)\"?\\s+href=\"(?<url>[^\"]*)\">(?<display>.*?)</a>$", RegexOptions.Compiled | RegexOptions.Singleline);
			}
			return m_RegexWikiLinkV3Match;
		}
	}

	internal static string ConvertHtmlLinkToWikiLink(string input, SPList list, string folderUrl, bool compatibility)
	{
		if (compatibility)
		{
			return ConvertHtmlLinkToWikiLinkCompatible(input, folderUrl);
		}
		SPWeb parentWeb = list.ParentWeb;
		input = input.Replace("[[", "\\[[");
		input = input.Replace("]]", "\\]]");
		StringBuilder stringBuilder = new StringBuilder();
		string[] array = RegexWikiLinkV4Split.Split(input);
		string[] array2 = array;
		foreach (string text in array2)
		{
			Match match = RegexWikiLinkV4Match.Match(text);
			if (match.Success)
			{
				string value = match.Groups["url"].Value;
				value = SPHttpUtility.UrlPathDecode(value, allowHashParameter: true);
				value = parentWeb.Request.DecodeEntities(value);
				string value2 = match.Groups["idData"].Value;
				value2 = value2.Replace("&#58;", ":");
				int num = value2.IndexOf(':');
				if (num < 0)
				{
					stringBuilder.Append(text);
					continue;
				}
				value2 = value2.Substring(num + 1);
				num = value2.IndexOf(':');
				if (num < 0)
				{
					stringBuilder.Append(text);
					continue;
				}
				string text2 = SPHttpUtility.HtmlDecode(value2.Substring(0, num));
				string text3 = text2;
				value2 = value2.Substring(num + 1);
				num = value2.IndexOf('|');
				if (num < 0)
				{
					stringBuilder.Append(text);
					continue;
				}
				string text4 = parentWeb.Request.DecodeEntities(value2.Substring(0, num));
				string text5 = text4;
				string display = parentWeb.Request.DecodeEntities(value2.Substring(num + 1));
				if (!string.IsNullOrEmpty(value) && (string.IsNullOrEmpty(text2) || string.Compare(text2, "List", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(text2, "File", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(text2, "View", StringComparison.OrdinalIgnoreCase) == 0 || !IsReservedWikiKeyword(text2)))
				{
					bool flag = false;
					SPList sPList;
					if (string.IsNullOrEmpty(text2))
					{
						sPList = list;
					}
					else if (!IsReservedWikiKeyword(text2))
					{
						try
						{
							sPList = parentWeb.Lists[text2];
						}
						catch (ArgumentException)
						{
							sPList = list;
							text2 = null;
						}
					}
					else
					{
						try
						{
							int num2 = text4.IndexOf('/');
							if (num2 > 0)
							{
								string strListName = text4.Substring(0, num2);
								text4 = text4.Substring(num2 + 1);
								sPList = parentWeb.Lists[strListName];
							}
							else if (string.Compare(text2, "List", StringComparison.OrdinalIgnoreCase) == 0)
							{
								string strListName2 = text4;
								text4 = null;
								flag = true;
								sPList = parentWeb.Lists[strListName2];
							}
							else
							{
								sPList = list;
							}
						}
						catch (ArgumentException)
						{
							sPList = list;
						}
					}
					if (string.IsNullOrEmpty(text4) || text4.Equals("/"))
					{
						flag = true;
					}
					string serverRelativeUrl = sPList.RootFolder.ServerRelativeUrl;
					bool flag2 = false;
					bool flag3 = false;
					if (!value.StartsWith(serverRelativeUrl))
					{
						using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
						{
							try
							{
								string strUrl = value;
								SPList sPList2 = sPList;
								if (!flag)
								{
									strUrl = '/' + SPUtility.GetUrlDirectory(value);
								}
								SPWeb sPWeb = parentWeb.Site.OpenWeb();
								sPList = sPWeb.GetList(strUrl);
								if (sPList != null)
								{
									serverRelativeUrl = sPList.RootFolder.ServerRelativeUrl;
									if (sPWeb != parentWeb)
									{
										flag2 = true;
									}
								}
								else
								{
									sPList = sPList2;
									flag2 = true;
								}
							}
							catch (UnauthorizedAccessException)
							{
								flag3 = true;
								flag2 = true;
							}
							catch (Exception)
							{
								flag2 = true;
							}
						}
					}
					if (!flag2)
					{
						if (string.Compare(text2, "View", StringComparison.OrdinalIgnoreCase) == 0)
						{
							string strTitle = text4;
							int num3 = value.IndexOf('?');
							if (num3 > 0)
							{
								value = value.Substring(0, num3);
							}
							string text6 = null;
							try
							{
								text6 = sPList.Views[strTitle].ServerRelativeUrl;
							}
							catch (ArgumentException)
							{
							}
							if (string.IsNullOrEmpty(text6) || !text6.Equals(value))
							{
								text4 = SPUtility.GetUrlFileName(value);
								text4 = SPUtility.StripUrlFileExtension(text4);
							}
						}
						else if (!flag)
						{
							if (SPBaseType.DocumentLibrary == sPList.BaseType || SPListTemplateType.DiscussionBoard == sPList.BaseTemplate)
							{
								text4 = ((value.Length > serverRelativeUrl.Length) ? value.Substring(serverRelativeUrl.Length + 1) : string.Empty);
								if (SPListTemplateType.WebPageLibrary == sPList.BaseTemplate)
								{
									text4 = SPUtility.StripUrlFileExtension(text4);
								}
								else if (sPList.BaseType == SPBaseType.DocumentLibrary)
								{
									string text7 = "";
									int num4 = text4.LastIndexOf('.');
									if (num4 > 0)
									{
										text7 = text4.Substring(num4 + 1);
										if (string.Compare(text7, "aspx", StringComparison.OrdinalIgnoreCase) == 0)
										{
											text4 = SPUtility.StripUrlFileExtension(text4);
										}
									}
								}
							}
							else
							{
								SPListItem sPListItem = null;
								SPFile file = parentWeb.GetFile(value);
								SPFolder folder = parentWeb.GetFolder(value);
								if (file.Exists)
								{
									sPListItem = file.Item;
								}
								else if (folder.Exists)
								{
									sPListItem = folder.Item;
								}
								text4 = ((sPListItem != null) ? Convert.ToString(sPListItem.ID, CultureInfo.InvariantCulture) : value.Substring(serverRelativeUrl.Length + 1));
							}
						}
					}
					string title = sPList.Title;
					if (flag3)
					{
						text2 = text3;
						text4 = text5;
					}
					else if (text2 != null && (string.Compare(text2, "File", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(text2, "View", StringComparison.OrdinalIgnoreCase) == 0))
					{
						text4 = title + '/' + text4;
					}
					else if (flag)
					{
						text2 = "List";
						text4 = title;
					}
					else if (title.Equals(list.Title))
					{
						text2 = null;
					}
					else
					{
						text4 = title + '/' + text4;
						text2 = "List";
					}
				}
				WriteWikiLink(stringBuilder, text2, text4, display);
				continue;
			}
			Match match2 = RegexWikiLinkV3Match.Match(text);
			if (match2.Success)
			{
				string value3 = match2.Groups["display"].Value;
				string value4 = match2.Groups["url"].Value;
				string valueToDecode = SPHttpUtility.UrlPathDecode(value4, allowHashParameter: true);
				valueToDecode = SPHttpUtility.HtmlDecode(valueToDecode);
				SPList sPList3 = null;
				string serverRelativeUrl2 = list.RootFolder.ServerRelativeUrl;
				string keyword;
				string text8;
				if (valueToDecode.StartsWith(serverRelativeUrl2))
				{
					keyword = null;
					sPList3 = list;
					text8 = serverRelativeUrl2;
				}
				else
				{
					string text9 = valueToDecode;
					while (true)
					{
						try
						{
							SPWeb sPWeb2 = parentWeb.Site.OpenWeb();
							sPList3 = sPWeb2.GetList(text9);
						}
						catch (Exception)
						{
							text9 = '/' + SPUtility.GetUrlDirectory(text9);
							if (text9.Equals("/"))
							{
								break;
							}
							continue;
						}
						break;
					}
					if (sPList3 == null)
					{
						stringBuilder.Append("<a href=\"");
						stringBuilder.Append(value4);
						stringBuilder.Append("\">");
						stringBuilder.Append(value3);
						stringBuilder.Append("</a>");
						continue;
					}
					keyword = "List";
					text8 = sPList3.RootFolder.ServerRelativeUrl;
				}
				bool flag4 = false;
				string text10;
				if (valueToDecode.Equals(text8))
				{
					flag4 = true;
					keyword = "List";
					text10 = sPList3.Title;
				}
				else if (SPBaseType.DocumentLibrary == sPList3.BaseType || SPListTemplateType.DiscussionBoard == sPList3.BaseTemplate)
				{
					text10 = valueToDecode.Substring(text8.Length + 1);
					if (SPListTemplateType.WebPageLibrary == sPList3.BaseTemplate)
					{
						text10 = SPUtility.StripUrlFileExtension(text10);
					}
					else if (sPList3.BaseType == SPBaseType.DocumentLibrary)
					{
						string text11 = "";
						int num5 = text10.LastIndexOf('.');
						if (num5 > 0)
						{
							text11 = text10.Substring(num5 + 1);
							if (string.Compare(text11, "aspx", StringComparison.OrdinalIgnoreCase) == 0)
							{
								text10 = SPUtility.StripUrlFileExtension(text10);
							}
						}
					}
				}
				else
				{
					SPListItem sPListItem2 = null;
					SPFile file2 = parentWeb.GetFile(valueToDecode);
					SPFolder folder2 = parentWeb.GetFolder(valueToDecode);
					if (file2.Exists)
					{
						sPListItem2 = file2.Item;
					}
					else if (folder2.Exists)
					{
						sPListItem2 = folder2.Item;
					}
					text10 = ((sPListItem2 != null) ? Convert.ToString(sPListItem2.ID, CultureInfo.InvariantCulture) : valueToDecode.Substring(text8.Length + 1));
				}
				if (!flag4 && list != sPList3)
				{
					text10 = sPList3.Title + '/' + text10;
					keyword = "List";
				}
				WriteWikiLink(stringBuilder, keyword, text10, value3);
			}
			else
			{
				stringBuilder.Append(text);
			}
		}
		return stringBuilder.ToString();
	}

	internal static string ConvertHtmlLinkToWikiLinkCompatible(string input, string folder)
	{
		input = input.Replace("[[", "\\[[");
		input = input.Replace("]]", "\\]]");
		StringBuilder stringBuilder = new StringBuilder();
		string str = SPHttpUtility.UrlPathEncode(folder, allowHashParameter: true);
		string text = Regex.Escape(str);
		string[] array = Regex.Split(input, "(<a class=ms-wikilink href=\"" + text + "/.*?.aspx\">.*?</a>)");
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			Match match = Regex.Match(text2, "<a class=ms-wikilink href=\"" + text + "/(?<target>.*?).aspx\">(?<display>.*?)</a>");
			if (match.Success)
			{
				string valueToEncode = SPHttpUtility.UrlPathDecode(match.Groups["target"].Value, allowHashParameter: true);
				valueToEncode = SPHttpUtility.HtmlEncode(valueToEncode);
				string value = match.Groups["display"].Value;
				stringBuilder.Append("[[");
				stringBuilder.Append(valueToEncode);
				if (!valueToEncode.Equals(value))
				{
					stringBuilder.Append('|');
					stringBuilder.Append(value);
				}
				stringBuilder.Append("]]");
			}
			else
			{
				stringBuilder.Append(text2);
			}
		}
		return stringBuilder.ToString();
	}

	internal static string ConvertWikiLinkToHtmlLink(string input, SPList list, string folderUrl, bool compatibility)
	{
		WikiParseState wikiParseState = WikiParseState.Outside;
		int num = 1;
		bool flag = false;
		string keyword = null;
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		StringBuilder stringBuilder3 = new StringBuilder();
		StringBuilder stringBuilder4 = new StringBuilder();
		List<WriteHtmlLinkPostProcessRecord> list2 = new List<WriteHtmlLinkPostProcessRecord>();
		uint num2 = 0u;
		foreach (char c in input)
		{
			if (c == '\\')
			{
				num = 0;
			}
			else if (num < 3)
			{
				num++;
			}
			switch (c)
			{
			case '<':
				flag = true;
				break;
			case '>':
				flag = false;
				break;
			}
			switch (wikiParseState)
			{
			case WikiParseState.Outside:
				if (c == '[' && !flag)
				{
					wikiParseState = WikiParseState.OutsideOneBracket;
					stringBuilder4.Remove(0, stringBuilder4.Length);
					stringBuilder4.Append('[');
				}
				else
				{
					stringBuilder.Append(c);
				}
				break;
			case WikiParseState.OutsideOneBracket:
				if (c == '[' && num > 2)
				{
					wikiParseState = WikiParseState.Inside;
					stringBuilder4.Append('[');
					keyword = null;
					stringBuilder2.Remove(0, stringBuilder2.Length);
					stringBuilder3.Remove(0, stringBuilder3.Length);
				}
				else
				{
					stringBuilder.Append('[');
					stringBuilder.Append(c);
					wikiParseState = WikiParseState.Outside;
				}
				break;
			case WikiParseState.Inside:
				stringBuilder4.Append(c);
				if (c == ']' && !flag)
				{
					wikiParseState = WikiParseState.InsideOneBracket;
				}
				else if (c == ':' && !flag)
				{
					wikiParseState = WikiParseState.Target;
					keyword = stringBuilder2.ToString();
					stringBuilder2.Remove(0, stringBuilder2.Length);
				}
				else if (c == '|' && !flag)
				{
					wikiParseState = WikiParseState.Display;
				}
				else if (c == '\r' || c == '\n' || c == '<')
				{
					stringBuilder.Append(stringBuilder4.ToString());
					wikiParseState = WikiParseState.Outside;
				}
				else if (!flag && c != '>')
				{
					stringBuilder2.Append(c);
				}
				break;
			case WikiParseState.InsideOneBracket:
				stringBuilder4.Append(c);
				if (c == ']' && num > 2)
				{
					int num4 = stringBuilder2.ToString().LastIndexOf("/", StringComparison.OrdinalIgnoreCase) + 1;
					string display2 = ((num4 <= 0 || num4 >= stringBuilder2.ToString().Length) ? stringBuilder2.ToString() : stringBuilder2.ToString().Substring(num4));
					if (compatibility)
					{
						WriteHtmlLink(stringBuilder, WikiPageNameFilter(stringBuilder2.ToString()), display2, folderUrl);
					}
					else
					{
						WriteHtmlLink(stringBuilder, null, stringBuilder2.ToString(), display2, list, num2, list2);
					}
					num2++;
					wikiParseState = WikiParseState.Outside;
					break;
				}
				switch (c)
				{
				case ':':
					stringBuilder2.Append(']');
					wikiParseState = WikiParseState.Target;
					keyword = stringBuilder2.ToString();
					stringBuilder2.Remove(0, stringBuilder2.Length);
					break;
				case '|':
					stringBuilder2.Append(']');
					wikiParseState = WikiParseState.Display;
					break;
				case '\n':
				case '\r':
					stringBuilder.Append(stringBuilder4.ToString());
					wikiParseState = WikiParseState.Outside;
					break;
				default:
					stringBuilder2.Append(']');
					stringBuilder2.Append(c);
					wikiParseState = WikiParseState.Inside;
					break;
				}
				break;
			case WikiParseState.Target:
				stringBuilder4.Append(c);
				if (c == ']' && !flag)
				{
					wikiParseState = WikiParseState.TargetOneBracket;
				}
				else if (c == '|' && !flag)
				{
					wikiParseState = WikiParseState.Display;
				}
				else if (c == '\r' || c == '\n')
				{
					stringBuilder.Append(stringBuilder4.ToString());
					wikiParseState = WikiParseState.Outside;
				}
				else
				{
					stringBuilder2.Append(c);
				}
				break;
			case WikiParseState.TargetOneBracket:
				stringBuilder4.Append(c);
				if (c == ']' && num > 2)
				{
					int num3 = stringBuilder2.ToString().LastIndexOf("/", StringComparison.OrdinalIgnoreCase) + 1;
					string display = ((num3 <= 0 || num3 >= stringBuilder2.ToString().Length) ? stringBuilder2.ToString() : stringBuilder2.ToString().Substring(num3));
					if (compatibility)
					{
						WriteHtmlLink(stringBuilder, WikiPageNameFilter(stringBuilder2.ToString()), display, folderUrl);
					}
					else
					{
						WriteHtmlLink(stringBuilder, keyword, stringBuilder2.ToString(), display, list, num2, list2);
					}
					num2++;
					wikiParseState = WikiParseState.Outside;
					break;
				}
				switch (c)
				{
				case '|':
					stringBuilder2.Append(']');
					wikiParseState = WikiParseState.Display;
					break;
				case '\n':
				case '\r':
					stringBuilder.Append(stringBuilder4.ToString());
					wikiParseState = WikiParseState.Outside;
					break;
				default:
					stringBuilder2.Append(']');
					stringBuilder2.Append(c);
					wikiParseState = WikiParseState.Target;
					break;
				}
				break;
			case WikiParseState.Display:
				stringBuilder4.Append(c);
				if (c == ']' && !flag)
				{
					wikiParseState = WikiParseState.DisplayOneBracket;
				}
				else if (c == '\r' || c == '\n')
				{
					stringBuilder.Append(stringBuilder4.ToString());
					wikiParseState = WikiParseState.Outside;
				}
				else
				{
					stringBuilder3.Append(c);
				}
				break;
			case WikiParseState.DisplayOneBracket:
				stringBuilder4.Append(c);
				if (c == ']' && num > 2)
				{
					if (compatibility)
					{
						WriteHtmlLink(stringBuilder, WikiPageNameFilter(stringBuilder2.ToString()), stringBuilder3.ToString(), folderUrl);
					}
					else
					{
						WriteHtmlLink(stringBuilder, keyword, stringBuilder2.ToString(), stringBuilder3.ToString(), list, num2, list2);
					}
					num2++;
					wikiParseState = WikiParseState.Outside;
				}
				else if (c == '\r' || c == '\n')
				{
					stringBuilder.Append(stringBuilder4.ToString());
					wikiParseState = WikiParseState.Outside;
				}
				else
				{
					stringBuilder3.Append(']');
					stringBuilder3.Append(c);
					wikiParseState = WikiParseState.Display;
				}
				break;
			}
		}
		switch (wikiParseState)
		{
		case WikiParseState.OutsideOneBracket:
			stringBuilder.Append('[');
			break;
		case WikiParseState.Inside:
			stringBuilder.Append(stringBuilder4.ToString());
			break;
		case WikiParseState.InsideOneBracket:
			stringBuilder.Append(stringBuilder4.ToString());
			break;
		case WikiParseState.Target:
			stringBuilder.Append(stringBuilder4.ToString());
			break;
		case WikiParseState.TargetOneBracket:
			stringBuilder.Append(stringBuilder4.ToString());
			break;
		case WikiParseState.Display:
			stringBuilder.Append(stringBuilder4.ToString());
			break;
		case WikiParseState.DisplayOneBracket:
			stringBuilder.Append(stringBuilder4.ToString());
			break;
		}
		SQM.SetDpIfMax(SQMDP.DATAID_WIKIPAGELINKMAX, num2);
		SQM.AddToAvgDp(SQMDP.DATAID_WIKIPAGELINKAVG, num2);
		if (list2.Count > 0)
		{
			SPSqlCommand sPSqlCommand = new SPSqlCommand();
			Dictionary<int, WriteHtmlLinkPostProcessRecord> dictionary = new Dictionary<int, WriteHtmlLinkPostProcessRecord>();
			foreach (WriteHtmlLinkPostProcessRecord item in list2)
			{
				dictionary[(int)item.LinkIndex] = item;
				item.AppendSqlQuery(sPSqlCommand, list.ParentWeb);
			}
			using (SqlDataReader sqlDataReader = list.ParentWeb.Site.SqlSession.ExecuteReader(sPSqlCommand))
			{
				do
				{
					if (sqlDataReader.Read())
					{
						int @int = sqlDataReader.GetInt32(0);
						if (dictionary.TryGetValue(@int, out var value))
						{
							value.ProcessSqlResult(sqlDataReader, list.ParentWeb);
						}
					}
				}
				while (sqlDataReader.NextResult());
			}
			StringBuilder stringBuilder5 = new StringBuilder();
			int j = 0;
			foreach (WriteHtmlLinkPostProcessRecord item2 in list2)
			{
				for (; j < item2.Offset; j++)
				{
					stringBuilder5.Append(stringBuilder[j]);
				}
				item2.WriteHtmlLink(stringBuilder5, list);
			}
			for (; j < stringBuilder.Length; j++)
			{
				stringBuilder5.Append(stringBuilder[j]);
			}
			stringBuilder = stringBuilder5;
		}
		return WikiEscapeBrackets(stringBuilder.ToString());
	}

	internal static string WikiEscapeBrackets(string input)
	{
		input = input.Replace("\\[[", "[[");
		return input.Replace("\\]]", "]]");
	}

	internal static string WikiPageNameFilter(string name)
	{
		if (name == null)
		{
			return null;
		}
		name = Regex.Replace(name, "(&.*?;)|(<.*?>)|^\\.*|\\.$|\\.\\.+", "");
		name = Regex.Replace(name, "[\\\\:*?\"<>#\\t{}%~&]", "");
		name = Regex.Replace(name, "\\s+", " ");
		return name;
	}

	private static void WriteHtmlLink(StringBuilder output, string keyword, string target, string display, SPList list, uint linkIndex, IList<WriteHtmlLinkPostProcessRecord> records)
	{
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			bool flag = false;
			try
			{
				WriteHtmlLink(output, keyword, target, display, list, linkIndex, null, records);
			}
			catch (UnauthorizedAccessException)
			{
				flag = true;
			}
			if (flag)
			{
				SPWeb sPWeb = null;
				if (SPContext.Current != null && SPContext.Current.Web != null)
				{
					sPWeb = SPContext.Current.Web;
				}
				else if (list != null)
				{
					sPWeb = list.ParentWeb;
				}
				if (sPWeb != null)
				{
					WriteHtmlLinkElevated(output, keyword, target, display, list, linkIndex, sPWeb.Site.ID, sPWeb.ID, records);
				}
			}
		}
	}

	private static void WriteHtmlLink(StringBuilder output, string keyword, string target, string display, SPList list, uint linkIndex, SPWeb webElevated, IList<WriteHtmlLinkPostProcessRecord> records)
	{
		bool flag = false;
		bool flag2 = string.Compare(target, display, StringComparison.OrdinalIgnoreCase) == 0;
		SPList sPList = null;
		SPWeb sPWeb = ((webElevated != null) ? webElevated : ((SPContext.Current != null && SPContext.Current.Web != null) ? SPContext.Current.Web : list?.ParentWeb));
		keyword = SPHttpUtility.HtmlDecode(keyword);
		target = SPHttpUtility.HtmlDecode(target, decodeNbsp: true);
		string text;
		string str;
		if (IsReservedWikiKeyword(keyword))
		{
			int num = target.IndexOf('/');
			if (num > 0)
			{
				do
				{
					text = target.Substring(0, num);
					str = target.Substring(num + 1);
					try
					{
						sPList = sPWeb.Lists[text];
					}
					catch (ArgumentException)
					{
					}
					if (sPList != null)
					{
						break;
					}
					num = target.IndexOf('/', num + 1);
				}
				while (num > 0 && sPList == null);
			}
			else
			{
				text = target;
				str = string.Empty;
			}
		}
		else if (keyword != null)
		{
			text = keyword;
			keyword = "List";
			str = target;
		}
		else
		{
			text = null;
			str = target;
		}
		if (flag2)
		{
			display = ProcessDisplayName(display);
		}
		str = ProcessTargetName(str);
		string text2 = str;
		if (str.Length > SPGlobal.iMaxLengthOfFileNameNoSuffix)
		{
			str = str.Substring(0, SPGlobal.iMaxLengthOfFileNameNoSuffix);
			str = str.Trim();
		}
		target = string.Empty;
		string text3 = string.Empty;
		if (text != null)
		{
			target = target + text + '/';
			text3 = text3 + text + '/';
		}
		target += str;
		text3 += text2;
		string serverRelUrl = null;
		StringBuilder stringBuilder = new StringBuilder();
		bool isBroken = false;
		if (keyword != null && string.Compare(keyword, "View", StringComparison.OrdinalIgnoreCase) == 0)
		{
			target = text3;
			str = text2;
			string text4 = str;
			if (string.IsNullOrEmpty(text4))
			{
				WriteHtmlLink(output, "List", text, display, list, linkIndex, webElevated, records);
				return;
			}
			if (sPList == null)
			{
				WriteWikiLink(output, keyword, target, display);
				return;
			}
			try
			{
				SPView sPView = sPList.Views[text4];
				serverRelUrl = sPView.ServerRelativeUrl;
				if (sPView.PersonalView)
				{
					serverRelUrl = serverRelUrl + "?PageView=Personal&ShowWebPart=" + SPHttpUtility.UrlKeyValueEncode(sPView.ID);
				}
			}
			catch (ArgumentException)
			{
			}
			if (string.IsNullOrEmpty(serverRelUrl))
			{
				serverRelUrl = sPList.RootFolder.ServerRelativeUrl + '/';
				if (SPBaseType.DocumentLibrary == sPList.BaseType)
				{
					serverRelUrl += "Forms/";
				}
				serverRelUrl = serverRelUrl + text4 + ".aspx";
				isBroken = true;
			}
			stringBuilder.Append(display);
		}
		else
		{
			bool flag3 = false;
			string displayFormUrl = null;
			try
			{
				sPList = ((!string.IsNullOrEmpty(keyword)) ? sPWeb.Lists[text] : list);
			}
			catch (ArgumentException)
			{
				if (webElevated != null)
				{
					sPList = list;
				}
			}
			if (webElevated == null && sPList == null && sPWeb != null)
			{
				try
				{
					WriteHtmlLinkElevated(output, keyword, target, display, list, linkIndex, sPWeb.Site.ID, sPWeb.ID, records);
					return;
				}
				catch (Exception)
				{
					sPList = list;
				}
			}
			if (sPList != null && sPList.HasExternalDataSource)
			{
				sPList = list;
			}
			if (string.IsNullOrEmpty(str) || str.Equals("/"))
			{
				serverRelUrl = sPList.RootFolderUrl;
				flag3 = true;
			}
			if (!flag3)
			{
				int itemId;
				if (SPBaseType.DocumentLibrary == sPList.BaseType || SPListTemplateType.DiscussionBoard == sPList.BaseTemplate)
				{
					str = RemoveInvalidFolders(sPList, str);
					string text5 = str + ".aspx";
					string text6 = str;
					string text7 = str;
					serverRelUrl = sPList.RootFolderUrl + "/" + text5;
					flag = true;
					FileOrFolderWriteHtmlLinkPostProcessRecord item = new FileOrFolderWriteHtmlLinkPostProcessRecord(output.Length, keyword, target, display, linkIndex, serverRelUrl, sPList.RootFolderUrl + "/" + text5, sPList.RootFolderUrl + "/" + text6, sPList.RootFolderUrl + "/" + text7);
					records.Add(item);
				}
				else if (TryGetItemIdFromTargetName(str, out itemId))
				{
					serverRelUrl = sPList.RootFolderUrl + "/" + str;
					flag = true;
					ListItemWriteHtmlLinkPostProcessRecord item2 = new ListItemWriteHtmlLinkPostProcessRecord(output.Length, keyword, target, display, linkIndex, serverRelUrl, sPList.Title, sPList.ID, itemId);
					records.Add(item2);
				}
				else
				{
					GenerateListItemLinkData(sPList, str, out itemId, out serverRelUrl, out displayFormUrl);
					if (list.BaseTemplate == SPListTemplateType.UserInformation)
					{
						serverRelUrl = displayFormUrl;
					}
					if (itemId > 0)
					{
						str = Convert.ToString(itemId, CultureInfo.InvariantCulture);
						target = text + '/' + str;
					}
					else
					{
						isBroken = true;
					}
				}
			}
			stringBuilder.Append(display);
		}
		if (!flag)
		{
			AppendHtmlLink(output, list, linkIndex, keyword, target, display, isBroken, serverRelUrl, stringBuilder.ToString());
		}
	}

	private static void AppendHtmlLink(StringBuilder output, SPList list, uint linkIndex, string keyword, string target, string display, bool isBroken, string serverRelUrl, string innerHtml)
	{
		output.Append("<a id=\"");
		output.Append(linkIndex.ToString(CultureInfo.InvariantCulture));
		output.Append(':');
		output.Append(SPHttpUtility.HtmlEncode(keyword));
		output.Append(':');
		output.Append(SPHttpUtility.HtmlEncode(target));
		output.Append('|');
		output.Append(SPHttpUtility.HtmlEncode(display));
		output.Append("\" class=\"");
		if (list.BaseTemplate != SPListTemplateType.UserInformation)
		{
			output.Append(isBroken ? "ms-missinglink" : "ms-wikilink");
		}
		output.Append("\" href=\"");
		output.Append(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(serverRelUrl, allowHashParameter: true)));
		output.Append("\">");
		output.Append(innerHtml);
		output.Append("</a>");
	}

	private static void WriteHtmlLinkElevated(StringBuilder output, string keyword, string target, string display, SPList list, uint linkIndex, Guid guidSite, Guid guidWeb, IList<WriteHtmlLinkPostProcessRecord> records)
	{
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite = new SPSite(guidSite);
			using SPWeb sPWeb = sPSite.OpenWeb(guidWeb);
			if (list == null)
			{
				WriteHtmlLink(output, keyword, target, display, null, linkIndex, sPWeb, records);
			}
			else
			{
				SPList listById = sPWeb.Lists.GetListById(list.ID, bThrowException: true);
				WriteHtmlLink(output, keyword, target, display, listById, linkIndex, sPWeb, records);
			}
		});
	}

	internal static void WriteHtmlLink(StringBuilder output, string target, string display, string folder)
	{
		if (target.Length == 0)
		{
			output.Append("[[");
			if (display.Length > 0)
			{
				output.Append('|');
				output.Append(display);
			}
			output.Append("]]");
			return;
		}
		target = target.Trim();
		if (display.Length == 0)
		{
			output.Append("[[");
			output.Append(target);
			output.Append('|');
			output.Append("]]");
			return;
		}
		if (target.Length > SPGlobal.iMaxLengthOfFileNameNoSuffix)
		{
			target = target.Substring(0, SPGlobal.iMaxLengthOfFileNameNoSuffix);
		}
		output.Append("<a class=ms-wikilink href=\"");
		output.Append(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(folder + '/' + target + ".aspx", allowHashParameter: true)));
		output.Append("\">");
		output.Append(SPHttpUtility.NoEncode(display));
		output.Append("</a>");
	}

	internal static string RemoveInvalidFolders(SPList list, string listRelTarget)
	{
		if (SPBaseType.DocumentLibrary == list.BaseType)
		{
			while (listRelTarget.StartsWith("Forms/", StringComparison.OrdinalIgnoreCase))
			{
				listRelTarget = listRelTarget.Substring("Forms/".Length);
			}
		}
		return listRelTarget;
	}

	internal static string ProcessTargetName(string str)
	{
		string[] array = str.Split('/');
		string text = string.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = array[i].Trim();
			text += array[i];
			if (i != array.Length - 1)
			{
				text += '/';
			}
		}
		string text2 = SPHttpUtility.UrlKeyValueEncode(text);
		while (text2.Length > 1024)
		{
			text = text.Substring(0, text.Length / 2 + 1);
			text2 = SPHttpUtility.UrlKeyValueEncode(text);
		}
		if (text.Length > 0 && text[text.Length - 1] == '/')
		{
			text = text.Remove(text.Length - 1);
		}
		return text.Replace(":", "");
	}

	private static string ProcessDisplayName(string strDisplay)
	{
		if (strDisplay.Length > 0 && strDisplay[strDisplay.Length - 1] == '/')
		{
			strDisplay = strDisplay.Remove(strDisplay.Length - 1);
		}
		return strDisplay;
	}

	private static bool TryGetItemIdFromTargetName(string targetname, out int itemId)
	{
		int num = targetname.LastIndexOf('/');
		if (num >= 0)
		{
			targetname = targetname.Substring(num + 1);
		}
		bool flag = int.TryParse(targetname, out itemId);
		if (flag && itemId < 0)
		{
			flag = false;
		}
		return flag;
	}

	private static void GenerateListItemLinkData(SPList targetList, string targetname, out int targetID, out string serverRelUrl, out string displayFormUrl)
	{
		int num = targetname.LastIndexOf('/');
		string text2;
		if (num >= 0)
		{
			string text = targetname.Substring(0, num);
			targetname = targetname.Substring(num + 1);
			text2 = targetList.RootFolder.ServerRelativeUrl + '/' + text;
		}
		else
		{
			string text = null;
			text2 = targetList.RootFolder.ServerRelativeUrl;
		}
		targetID = -1;
		serverRelUrl = null;
		bool flag = false;
		try
		{
			targetID = int.Parse(targetname, CultureInfo.InvariantCulture);
			SPListItem itemById = targetList.GetItemById(targetID);
			serverRelUrl = itemById["FileRef"].ToString();
			flag = itemById.FileSystemObjectType == SPFileSystemObjectType.Folder;
		}
		catch (FormatException)
		{
		}
		catch (OverflowException)
		{
		}
		catch (ArgumentException)
		{
			targetID = -1;
		}
		if (targetID <= 0)
		{
			SPListItemCollection itemsByTitle = targetList.GetItemsByTitle(targetname, 1u, text2, cacheRowsetAndId: false);
			if (itemsByTitle.Count >= 1)
			{
				SPListItem sPListItem = itemsByTitle[0];
				targetID = sPListItem.ID;
				serverRelUrl = sPListItem["FileRef"].ToString();
				flag = sPListItem.FileSystemObjectType == SPFileSystemObjectType.Folder;
			}
			else
			{
				targetname = WikiPageNameFilter(targetname);
				serverRelUrl = text2 + '/' + targetname;
				SPListItem sPListItem2 = null;
				SPFile file = targetList.ParentWeb.GetFile(serverRelUrl);
				SPFolder folder = targetList.ParentWeb.GetFolder(serverRelUrl);
				if (file.Exists)
				{
					sPListItem2 = file.Item;
				}
				else if (folder.Exists)
				{
					sPListItem2 = folder.Item;
				}
				if (sPListItem2 != null)
				{
					targetID = sPListItem2.ID;
				}
			}
		}
		if (flag)
		{
			displayFormUrl = serverRelUrl;
			return;
		}
		if (targetID > 0)
		{
			targetname = Convert.ToString(targetID, CultureInfo.InvariantCulture);
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(targetList.Forms[PAGETYPE.PAGE_DISPLAYFORM].ServerRelativeUrl);
		stringBuilder.Append('?');
		stringBuilder.Append((targetID > 0) ? "ID" : "Title");
		stringBuilder.Append('=');
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(targetname));
		if (targetID <= 0)
		{
			stringBuilder.Append("&RootFolder=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text2));
		}
		displayFormUrl = stringBuilder.ToString();
	}

	internal static void WriteWikiLink(StringBuilder output, string keyword, string target, string display)
	{
		keyword = SPHttpUtility.HtmlEncode(keyword);
		string value = SPHttpUtility.HtmlEncode(target);
		string value2;
		using (SPRequestAny sPRequestAny = SPFarm.RequestAny)
		{
			value2 = sPRequestAny.Request.DecodeEntities(display);
		}
		output.Append("[[");
		if (!string.IsNullOrEmpty(keyword))
		{
			output.Append(keyword);
			output.Append(':');
		}
		output.Append(value);
		if (!target.Equals(value2))
		{
			output.Append('|');
			output.Append(display);
		}
		output.Append("]]");
	}

	internal static bool IsReservedWikiKeyword(string str)
	{
		if (string.Compare(str, "List", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(str, "File", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(str, "View", StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(str, "Category", StringComparison.OrdinalIgnoreCase) != 0)
		{
			return 0 == string.Compare(str, "Reserved", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	internal static string GetEmbeddedDocumentHTML(string urlPathEncodedTargetUrl, string urlPathEncodedIconUrl, string displayName, bool includeLink)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (includeLink)
		{
			stringBuilder.Append("<a href=\"");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(urlPathEncodedTargetUrl));
			stringBuilder.Append("\">");
		}
		stringBuilder.Append("<img class=\"ms-asset-icon ms-rtePosition-4\" src=\"");
		stringBuilder.Append(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(urlPathEncodedIconUrl)));
		stringBuilder.Append("\" alt=\"");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(displayName));
		stringBuilder.Append("\"/>");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(displayName));
		if (includeLink)
		{
			stringBuilder.Append("</a>");
		}
		return stringBuilder.ToString();
	}
}
