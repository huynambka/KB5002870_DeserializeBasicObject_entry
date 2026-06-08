using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200215D RID: 8541
	internal static class SPWikiUtility
	{
		// Token: 0x17006424 RID: 25636
		// (get) Token: 0x06014E02 RID: 85506 RVA: 0x0080A915 File Offset: 0x00808B15
		internal static Regex RegexWikiLinkV4Split
		{
			get
			{
				if (SPWikiUtility.m_RegexWikiLinkV4Split == null)
				{
					SPWikiUtility.m_RegexWikiLinkV4Split = new Regex("(?<wikilink><a[^>]*?class=\"?(ms-wikilink|ms-missinglink)\"?\\s+href=\"[^\"]*\">.*?</a>)", RegexOptions.ExplicitCapture | RegexOptions.Compiled | RegexOptions.Singleline);
				}
				return SPWikiUtility.m_RegexWikiLinkV4Split;
			}
		}

		// Token: 0x17006425 RID: 25637
		// (get) Token: 0x06014E03 RID: 85507 RVA: 0x0080A934 File Offset: 0x00808B34
		internal static Regex RegexWikiLinkV4Match
		{
			get
			{
				if (SPWikiUtility.m_RegexWikiLinkV4Match == null)
				{
					SPWikiUtility.m_RegexWikiLinkV4Match = new Regex("^<a\\s+id=\"?(?<idData>[^\"]*?)\"?\\s+class=\"?(?<linkClass>ms-wikilink|ms-missinglink)\"?\\s+href=\"(?<url>[^\"]*)\">(?<display>.*?)</a>$", RegexOptions.Compiled | RegexOptions.Singleline);
				}
				return SPWikiUtility.m_RegexWikiLinkV4Match;
			}
		}

		// Token: 0x17006426 RID: 25638
		// (get) Token: 0x06014E04 RID: 85508 RVA: 0x0080A953 File Offset: 0x00808B53
		internal static Regex RegexWikiLinkV3Match
		{
			get
			{
				if (SPWikiUtility.m_RegexWikiLinkV3Match == null)
				{
					SPWikiUtility.m_RegexWikiLinkV3Match = new Regex("^<a\\s+class=\"?(?<linkClass>ms-wikilink|ms-missinglink)\"?\\s+href=\"(?<url>[^\"]*)\">(?<display>.*?)</a>$", RegexOptions.Compiled | RegexOptions.Singleline);
				}
				return SPWikiUtility.m_RegexWikiLinkV3Match;
			}
		}

		// Token: 0x06014E05 RID: 85509 RVA: 0x0080A974 File Offset: 0x00808B74
		internal static string ConvertHtmlLinkToWikiLink(string input, SPList list, string folderUrl, bool compatibility)
		{
			if (compatibility)
			{
				return SPWikiUtility.ConvertHtmlLinkToWikiLinkCompatible(input, folderUrl);
			}
			SPWeb parentWeb = list.ParentWeb;
			input = input.Replace("[[", "\\[[");
			input = input.Replace("]]", "\\]]");
			StringBuilder stringBuilder = new StringBuilder();
			string[] array = SPWikiUtility.RegexWikiLinkV4Split.Split(input);
			foreach (string text in array)
			{
				Match match = SPWikiUtility.RegexWikiLinkV4Match.Match(text);
				if (match.Success)
				{
					string text2 = match.Groups["url"].Value;
					text2 = SPHttpUtility.UrlPathDecode(text2, true);
					text2 = parentWeb.Request.DecodeEntities(text2);
					string text3 = match.Groups["idData"].Value;
					text3 = text3.Replace("&#58;", ":");
					int num = text3.IndexOf(':');
					if (num < 0)
					{
						stringBuilder.Append(text);
					}
					else
					{
						text3 = text3.Substring(num + 1);
						num = text3.IndexOf(':');
						if (num < 0)
						{
							stringBuilder.Append(text);
						}
						else
						{
							string text4 = SPHttpUtility.HtmlDecode(text3.Substring(0, num));
							string text5 = text4;
							text3 = text3.Substring(num + 1);
							num = text3.IndexOf('|');
							if (num < 0)
							{
								stringBuilder.Append(text);
							}
							else
							{
								string text6 = parentWeb.Request.DecodeEntities(text3.Substring(0, num));
								string text7 = text6;
								string text8 = parentWeb.Request.DecodeEntities(text3.Substring(num + 1));
								if (!string.IsNullOrEmpty(text2) && (string.IsNullOrEmpty(text4) || string.Compare(text4, "List", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(text4, "File", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(text4, "View", StringComparison.OrdinalIgnoreCase) == 0 || !SPWikiUtility.IsReservedWikiKeyword(text4)))
								{
									bool flag = false;
									SPList splist;
									if (string.IsNullOrEmpty(text4))
									{
										splist = list;
									}
									else
									{
										if (!SPWikiUtility.IsReservedWikiKeyword(text4))
										{
											try
											{
												splist = parentWeb.Lists[text4];
												goto IL_027B;
											}
											catch (ArgumentException)
											{
												splist = list;
												text4 = null;
												goto IL_027B;
											}
										}
										try
										{
											int num2 = text6.IndexOf('/');
											if (num2 > 0)
											{
												string text9 = text6.Substring(0, num2);
												text6 = text6.Substring(num2 + 1);
												splist = parentWeb.Lists[text9];
											}
											else if (string.Compare(text4, "List", StringComparison.OrdinalIgnoreCase) == 0)
											{
												string text10 = text6;
												text6 = null;
												flag = true;
												splist = parentWeb.Lists[text10];
											}
											else
											{
												splist = list;
											}
										}
										catch (ArgumentException)
										{
											splist = list;
										}
									}
									IL_027B:
									if (string.IsNullOrEmpty(text6) || text6.Equals("/"))
									{
										flag = true;
									}
									string text11 = splist.RootFolder.ServerRelativeUrl;
									bool flag2 = false;
									bool flag3 = false;
									if (!text2.StartsWith(text11))
									{
										using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
										{
											try
											{
												string text12 = text2;
												SPList splist2 = splist;
												if (!flag)
												{
													text12 = '/' + SPUtility.GetUrlDirectory(text2);
												}
												SPWeb spweb = parentWeb.Site.OpenWeb();
												splist = spweb.GetList(text12);
												if (splist != null)
												{
													text11 = splist.RootFolder.ServerRelativeUrl;
													if (spweb != parentWeb)
													{
														flag2 = true;
													}
												}
												else
												{
													splist = splist2;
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
										if (string.Compare(text4, "View", StringComparison.OrdinalIgnoreCase) == 0)
										{
											string text13 = text6;
											int num3 = text2.IndexOf('?');
											if (num3 > 0)
											{
												text2 = text2.Substring(0, num3);
											}
											string text14 = null;
											try
											{
												text14 = splist.Views[text13].ServerRelativeUrl;
											}
											catch (ArgumentException)
											{
											}
											if (string.IsNullOrEmpty(text14) || !text14.Equals(text2))
											{
												text6 = SPUtility.GetUrlFileName(text2);
												text6 = SPUtility.StripUrlFileExtension(text6);
											}
										}
										else if (!flag)
										{
											if (SPBaseType.DocumentLibrary == splist.BaseType || SPListTemplateType.DiscussionBoard == splist.BaseTemplate)
											{
												if (text2.Length <= text11.Length)
												{
													text6 = string.Empty;
												}
												else
												{
													text6 = text2.Substring(text11.Length + 1);
												}
												if (SPListTemplateType.WebPageLibrary == splist.BaseTemplate)
												{
													text6 = SPUtility.StripUrlFileExtension(text6);
												}
												else if (splist.BaseType == SPBaseType.DocumentLibrary)
												{
													int num4 = text6.LastIndexOf('.');
													if (num4 > 0)
													{
														string text15 = text6.Substring(num4 + 1);
														if (string.Compare(text15, "aspx", StringComparison.OrdinalIgnoreCase) == 0)
														{
															text6 = SPUtility.StripUrlFileExtension(text6);
														}
													}
												}
											}
											else
											{
												SPListItem splistItem = null;
												SPFile file = parentWeb.GetFile(text2);
												SPFolder folder = parentWeb.GetFolder(text2);
												if (file.Exists)
												{
													splistItem = file.Item;
												}
												else if (folder.Exists)
												{
													splistItem = folder.Item;
												}
												if (splistItem == null)
												{
													text6 = text2.Substring(text11.Length + 1);
												}
												else
												{
													text6 = Convert.ToString(splistItem.ID, CultureInfo.InvariantCulture);
												}
											}
										}
									}
									string title = splist.Title;
									if (flag3)
									{
										text4 = text5;
										text6 = text7;
									}
									else if (text4 != null && (string.Compare(text4, "File", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(text4, "View", StringComparison.OrdinalIgnoreCase) == 0))
									{
										text6 = title + '/' + text6;
									}
									else if (flag)
									{
										text4 = "List";
										text6 = title;
									}
									else if (title.Equals(list.Title))
									{
										text4 = null;
									}
									else
									{
										text6 = title + '/' + text6;
										text4 = "List";
									}
								}
								SPWikiUtility.WriteWikiLink(stringBuilder, text4, text6, text8);
							}
						}
					}
				}
				else
				{
					Match match2 = SPWikiUtility.RegexWikiLinkV3Match.Match(text);
					if (match2.Success)
					{
						string value = match2.Groups["display"].Value;
						string value2 = match2.Groups["url"].Value;
						string text16 = SPHttpUtility.UrlPathDecode(value2, true);
						text16 = SPHttpUtility.HtmlDecode(text16);
						SPList splist3 = null;
						string serverRelativeUrl = list.RootFolder.ServerRelativeUrl;
						string text17;
						string text18;
						if (text16.StartsWith(serverRelativeUrl))
						{
							text17 = null;
							splist3 = list;
							text18 = serverRelativeUrl;
						}
						else
						{
							string text19 = text16;
							try
							{
								IL_05F9:
								SPWeb spweb2 = parentWeb.Site.OpenWeb();
								splist3 = spweb2.GetList(text19);
							}
							catch (Exception)
							{
								text19 = '/' + SPUtility.GetUrlDirectory(text19);
								if (!text19.Equals("/"))
								{
									goto IL_05F9;
								}
							}
							if (splist3 == null)
							{
								stringBuilder.Append("<a href=\"");
								stringBuilder.Append(value2);
								stringBuilder.Append("\">");
								stringBuilder.Append(value);
								stringBuilder.Append("</a>");
								goto IL_07E8;
							}
							text17 = "List";
							text18 = splist3.RootFolder.ServerRelativeUrl;
						}
						bool flag4 = false;
						string text20;
						if (text16.Equals(text18))
						{
							flag4 = true;
							text17 = "List";
							text20 = splist3.Title;
						}
						else if (SPBaseType.DocumentLibrary == splist3.BaseType || SPListTemplateType.DiscussionBoard == splist3.BaseTemplate)
						{
							text20 = text16.Substring(text18.Length + 1);
							if (SPListTemplateType.WebPageLibrary == splist3.BaseTemplate)
							{
								text20 = SPUtility.StripUrlFileExtension(text20);
							}
							else if (splist3.BaseType == SPBaseType.DocumentLibrary)
							{
								int num5 = text20.LastIndexOf('.');
								if (num5 > 0)
								{
									string text21 = text20.Substring(num5 + 1);
									if (string.Compare(text21, "aspx", StringComparison.OrdinalIgnoreCase) == 0)
									{
										text20 = SPUtility.StripUrlFileExtension(text20);
									}
								}
							}
						}
						else
						{
							SPListItem splistItem2 = null;
							SPFile file2 = parentWeb.GetFile(text16);
							SPFolder folder2 = parentWeb.GetFolder(text16);
							if (file2.Exists)
							{
								splistItem2 = file2.Item;
							}
							else if (folder2.Exists)
							{
								splistItem2 = folder2.Item;
							}
							if (splistItem2 == null)
							{
								text20 = text16.Substring(text18.Length + 1);
							}
							else
							{
								text20 = Convert.ToString(splistItem2.ID, CultureInfo.InvariantCulture);
							}
						}
						if (!flag4 && list != splist3)
						{
							text20 = splist3.Title + '/' + text20;
							text17 = "List";
						}
						SPWikiUtility.WriteWikiLink(stringBuilder, text17, text20, value);
					}
					else
					{
						stringBuilder.Append(text);
					}
				}
				IL_07E8:;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06014E06 RID: 85510 RVA: 0x0080B1D8 File Offset: 0x008093D8
		internal static string ConvertHtmlLinkToWikiLinkCompatible(string input, string folder)
		{
			input = input.Replace("[[", "\\[[");
			input = input.Replace("]]", "\\]]");
			StringBuilder stringBuilder = new StringBuilder();
			string text = SPHttpUtility.UrlPathEncode(folder, true);
			string text2 = Regex.Escape(text);
			string[] array = Regex.Split(input, "(<a class=ms-wikilink href=\"" + text2 + "/.*?.aspx\">.*?</a>)");
			foreach (string text3 in array)
			{
				Match match = Regex.Match(text3, "<a class=ms-wikilink href=\"" + text2 + "/(?<target>.*?).aspx\">(?<display>.*?)</a>");
				if (match.Success)
				{
					string text4 = SPHttpUtility.UrlPathDecode(match.Groups["target"].Value, true);
					text4 = SPHttpUtility.HtmlEncode(text4);
					string value = match.Groups["display"].Value;
					stringBuilder.Append("[[");
					stringBuilder.Append(text4);
					if (!text4.Equals(value))
					{
						stringBuilder.Append('|');
						stringBuilder.Append(value);
					}
					stringBuilder.Append("]]");
				}
				else
				{
					stringBuilder.Append(text3);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06014E07 RID: 85511 RVA: 0x0080B304 File Offset: 0x00809504
		internal static string ConvertWikiLinkToHtmlLink(string input, SPList list, string folderUrl, bool compatibility)
		{
			WikiParseState wikiParseState = WikiParseState.Outside;
			int num = 1;
			bool flag = false;
			string text = null;
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			StringBuilder stringBuilder3 = new StringBuilder();
			StringBuilder stringBuilder4 = new StringBuilder();
			List<SPWikiUtility.WriteHtmlLinkPostProcessRecord> list2 = new List<SPWikiUtility.WriteHtmlLinkPostProcessRecord>();
			uint num2 = 0U;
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
				if (c == '<')
				{
					flag = true;
				}
				else if (c == '>')
				{
					flag = false;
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
						text = null;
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
						text = stringBuilder2.ToString();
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
						int num3 = stringBuilder2.ToString().LastIndexOf("/", StringComparison.OrdinalIgnoreCase) + 1;
						string text2;
						if (num3 > 0 && num3 < stringBuilder2.ToString().Length)
						{
							text2 = stringBuilder2.ToString().Substring(num3);
						}
						else
						{
							text2 = stringBuilder2.ToString();
						}
						if (compatibility)
						{
							SPWikiUtility.WriteHtmlLink(stringBuilder, SPWikiUtility.WikiPageNameFilter(stringBuilder2.ToString()), text2, folderUrl);
						}
						else
						{
							SPWikiUtility.WriteHtmlLink(stringBuilder, null, stringBuilder2.ToString(), text2, list, num2, list2);
						}
						num2 += 1U;
						wikiParseState = WikiParseState.Outside;
					}
					else if (c == ':')
					{
						stringBuilder2.Append(']');
						wikiParseState = WikiParseState.Target;
						text = stringBuilder2.ToString();
						stringBuilder2.Remove(0, stringBuilder2.Length);
					}
					else if (c == '|')
					{
						stringBuilder2.Append(']');
						wikiParseState = WikiParseState.Display;
					}
					else if (c == '\r' || c == '\n')
					{
						stringBuilder.Append(stringBuilder4.ToString());
						wikiParseState = WikiParseState.Outside;
					}
					else
					{
						stringBuilder2.Append(']');
						stringBuilder2.Append(c);
						wikiParseState = WikiParseState.Inside;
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
						int num4 = stringBuilder2.ToString().LastIndexOf("/", StringComparison.OrdinalIgnoreCase) + 1;
						string text3;
						if (num4 > 0 && num4 < stringBuilder2.ToString().Length)
						{
							text3 = stringBuilder2.ToString().Substring(num4);
						}
						else
						{
							text3 = stringBuilder2.ToString();
						}
						if (compatibility)
						{
							SPWikiUtility.WriteHtmlLink(stringBuilder, SPWikiUtility.WikiPageNameFilter(stringBuilder2.ToString()), text3, folderUrl);
						}
						else
						{
							SPWikiUtility.WriteHtmlLink(stringBuilder, text, stringBuilder2.ToString(), text3, list, num2, list2);
						}
						num2 += 1U;
						wikiParseState = WikiParseState.Outside;
					}
					else if (c == '|')
					{
						stringBuilder2.Append(']');
						wikiParseState = WikiParseState.Display;
					}
					else if (c == '\r' || c == '\n')
					{
						stringBuilder.Append(stringBuilder4.ToString());
						wikiParseState = WikiParseState.Outside;
					}
					else
					{
						stringBuilder2.Append(']');
						stringBuilder2.Append(c);
						wikiParseState = WikiParseState.Target;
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
							SPWikiUtility.WriteHtmlLink(stringBuilder, SPWikiUtility.WikiPageNameFilter(stringBuilder2.ToString()), stringBuilder3.ToString(), folderUrl);
						}
						else
						{
							SPWikiUtility.WriteHtmlLink(stringBuilder, text, stringBuilder2.ToString(), stringBuilder3.ToString(), list, num2, list2);
						}
						num2 += 1U;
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
				SPSqlCommand spsqlCommand = new SPSqlCommand();
				Dictionary<int, SPWikiUtility.WriteHtmlLinkPostProcessRecord> dictionary = new Dictionary<int, SPWikiUtility.WriteHtmlLinkPostProcessRecord>();
				foreach (SPWikiUtility.WriteHtmlLinkPostProcessRecord writeHtmlLinkPostProcessRecord in list2)
				{
					dictionary[(int)writeHtmlLinkPostProcessRecord.LinkIndex] = writeHtmlLinkPostProcessRecord;
					writeHtmlLinkPostProcessRecord.AppendSqlQuery(spsqlCommand, list.ParentWeb);
				}
				using (SqlDataReader sqlDataReader = list.ParentWeb.Site.SqlSession.ExecuteReader(spsqlCommand))
				{
					do
					{
						if (sqlDataReader.Read())
						{
							int @int = sqlDataReader.GetInt32(0);
							SPWikiUtility.WriteHtmlLinkPostProcessRecord writeHtmlLinkPostProcessRecord2;
							if (dictionary.TryGetValue(@int, out writeHtmlLinkPostProcessRecord2))
							{
								writeHtmlLinkPostProcessRecord2.ProcessSqlResult(sqlDataReader, list.ParentWeb);
							}
						}
					}
					while (sqlDataReader.NextResult());
				}
				StringBuilder stringBuilder5 = new StringBuilder();
				int j = 0;
				using (List<SPWikiUtility.WriteHtmlLinkPostProcessRecord>.Enumerator enumerator2 = list2.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						SPWikiUtility.WriteHtmlLinkPostProcessRecord writeHtmlLinkPostProcessRecord3 = enumerator2.Current;
						while (j < writeHtmlLinkPostProcessRecord3.Offset)
						{
							stringBuilder5.Append(stringBuilder[j]);
							j++;
						}
						writeHtmlLinkPostProcessRecord3.WriteHtmlLink(stringBuilder5, list);
					}
					goto IL_0711;
				}
				IL_06FA:
				stringBuilder5.Append(stringBuilder[j]);
				j++;
				IL_0711:
				if (j < stringBuilder.Length)
				{
					goto IL_06FA;
				}
				stringBuilder = stringBuilder5;
			}
			return SPWikiUtility.WikiEscapeBrackets(stringBuilder.ToString());
		}

		// Token: 0x06014E08 RID: 85512 RVA: 0x0080BA68 File Offset: 0x00809C68
		internal static string WikiEscapeBrackets(string input)
		{
			input = input.Replace("\\[[", "[[");
			return input.Replace("\\]]", "]]");
		}

		// Token: 0x06014E09 RID: 85513 RVA: 0x0080BA8C File Offset: 0x00809C8C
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

		// Token: 0x06014E0A RID: 85514 RVA: 0x0080BACC File Offset: 0x00809CCC
		private static void WriteHtmlLink(StringBuilder output, string keyword, string target, string display, SPList list, uint linkIndex, IList<SPWikiUtility.WriteHtmlLinkPostProcessRecord> records)
		{
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				bool flag = false;
				try
				{
					SPWikiUtility.WriteHtmlLink(output, keyword, target, display, list, linkIndex, null, records);
				}
				catch (UnauthorizedAccessException)
				{
					flag = true;
				}
				if (flag)
				{
					SPWeb spweb = null;
					if (SPContext.Current != null && SPContext.Current.Web != null)
					{
						spweb = SPContext.Current.Web;
					}
					else if (list != null)
					{
						spweb = list.ParentWeb;
					}
					if (spweb != null)
					{
						SPWikiUtility.WriteHtmlLinkElevated(output, keyword, target, display, list, linkIndex, spweb.Site.ID, spweb.ID, records);
					}
				}
			}
		}

		// Token: 0x06014E0B RID: 85515 RVA: 0x0080BB74 File Offset: 0x00809D74
		private static void WriteHtmlLink(StringBuilder output, string keyword, string target, string display, SPList list, uint linkIndex, SPWeb webElevated, IList<SPWikiUtility.WriteHtmlLinkPostProcessRecord> records)
		{
			bool flag = false;
			bool flag2 = string.Compare(target, display, StringComparison.OrdinalIgnoreCase) == 0;
			SPList splist = null;
			SPWeb spweb;
			if (webElevated != null)
			{
				spweb = webElevated;
			}
			else if (SPContext.Current != null && SPContext.Current.Web != null)
			{
				spweb = SPContext.Current.Web;
			}
			else if (list != null)
			{
				spweb = list.ParentWeb;
			}
			else
			{
				spweb = null;
			}
			keyword = SPHttpUtility.HtmlDecode(keyword);
			target = SPHttpUtility.HtmlDecode(target, true);
			string text;
			string text2;
			if (SPWikiUtility.IsReservedWikiKeyword(keyword))
			{
				int num = target.IndexOf('/');
				if (num > 0)
				{
					do
					{
						text = target.Substring(0, num);
						text2 = target.Substring(num + 1);
						try
						{
							splist = spweb.Lists[text];
						}
						catch (ArgumentException)
						{
						}
						if (splist != null)
						{
							break;
						}
						num = target.IndexOf('/', num + 1);
						if (num <= 0)
						{
							break;
						}
					}
					while (splist == null);
				}
				else
				{
					text = target;
					text2 = string.Empty;
				}
			}
			else if (keyword != null)
			{
				text = keyword;
				keyword = "List";
				text2 = target;
			}
			else
			{
				text = null;
				text2 = target;
			}
			if (flag2)
			{
				display = SPWikiUtility.ProcessDisplayName(display);
			}
			text2 = SPWikiUtility.ProcessTargetName(text2);
			string text3 = text2;
			if (text2.Length > SPGlobal.iMaxLengthOfFileNameNoSuffix)
			{
				text2 = text2.Substring(0, SPGlobal.iMaxLengthOfFileNameNoSuffix);
				text2 = text2.Trim();
			}
			target = string.Empty;
			string text4 = string.Empty;
			if (text != null)
			{
				target = target + text + '/';
				text4 = text4 + text + '/';
			}
			target += text2;
			text4 += text3;
			string text5 = null;
			StringBuilder stringBuilder = new StringBuilder();
			bool flag3 = false;
			if (keyword != null && string.Compare(keyword, "View", StringComparison.OrdinalIgnoreCase) == 0)
			{
				target = text4;
				text2 = text3;
				string text6 = text2;
				if (string.IsNullOrEmpty(text6))
				{
					SPWikiUtility.WriteHtmlLink(output, "List", text, display, list, linkIndex, webElevated, records);
					return;
				}
				if (splist == null)
				{
					SPWikiUtility.WriteWikiLink(output, keyword, target, display);
					return;
				}
				try
				{
					SPView spview = splist.Views[text6];
					text5 = spview.ServerRelativeUrl;
					if (spview.PersonalView)
					{
						text5 = text5 + "?PageView=Personal&ShowWebPart=" + SPHttpUtility.UrlKeyValueEncode(spview.ID);
					}
				}
				catch (ArgumentException)
				{
				}
				if (string.IsNullOrEmpty(text5))
				{
					text5 = splist.RootFolder.ServerRelativeUrl + '/';
					if (SPBaseType.DocumentLibrary == splist.BaseType)
					{
						text5 += "Forms/";
					}
					text5 = text5 + text6 + ".aspx";
					flag3 = true;
				}
				stringBuilder.Append(display);
			}
			else
			{
				bool flag4 = false;
				string text7 = null;
				try
				{
					if (string.IsNullOrEmpty(keyword))
					{
						splist = list;
					}
					else
					{
						splist = spweb.Lists[text];
					}
				}
				catch (ArgumentException)
				{
					if (webElevated != null)
					{
						splist = list;
					}
				}
				if (webElevated == null && splist == null && spweb != null)
				{
					try
					{
						SPWikiUtility.WriteHtmlLinkElevated(output, keyword, target, display, list, linkIndex, spweb.Site.ID, spweb.ID, records);
						return;
					}
					catch (Exception)
					{
						splist = list;
					}
				}
				if (splist != null && splist.HasExternalDataSource)
				{
					splist = list;
				}
				if (string.IsNullOrEmpty(text2) || text2.Equals("/"))
				{
					text5 = splist.RootFolderUrl;
					flag4 = true;
				}
				if (!flag4)
				{
					int num2;
					if (SPBaseType.DocumentLibrary == splist.BaseType || SPListTemplateType.DiscussionBoard == splist.BaseTemplate)
					{
						text2 = SPWikiUtility.RemoveInvalidFolders(splist, text2);
						string text8 = text2 + ".aspx";
						string text9 = text2;
						string text10 = text2;
						text5 = splist.RootFolderUrl + "/" + text8;
						flag = true;
						SPWikiUtility.FileOrFolderWriteHtmlLinkPostProcessRecord fileOrFolderWriteHtmlLinkPostProcessRecord = new SPWikiUtility.FileOrFolderWriteHtmlLinkPostProcessRecord(output.Length, keyword, target, display, linkIndex, text5, splist.RootFolderUrl + "/" + text8, splist.RootFolderUrl + "/" + text9, splist.RootFolderUrl + "/" + text10);
						records.Add(fileOrFolderWriteHtmlLinkPostProcessRecord);
					}
					else if (SPWikiUtility.TryGetItemIdFromTargetName(text2, out num2))
					{
						text5 = splist.RootFolderUrl + "/" + text2;
						flag = true;
						SPWikiUtility.ListItemWriteHtmlLinkPostProcessRecord listItemWriteHtmlLinkPostProcessRecord = new SPWikiUtility.ListItemWriteHtmlLinkPostProcessRecord(output.Length, keyword, target, display, linkIndex, text5, splist.Title, splist.ID, num2);
						records.Add(listItemWriteHtmlLinkPostProcessRecord);
					}
					else
					{
						SPWikiUtility.GenerateListItemLinkData(splist, text2, out num2, out text5, out text7);
						if (list.BaseTemplate == SPListTemplateType.UserInformation)
						{
							text5 = text7;
						}
						if (num2 > 0)
						{
							text2 = Convert.ToString(num2, CultureInfo.InvariantCulture);
							target = text + '/' + text2;
						}
						else
						{
							flag3 = true;
						}
					}
				}
				stringBuilder.Append(display);
			}
			if (!flag)
			{
				SPWikiUtility.AppendHtmlLink(output, list, linkIndex, keyword, target, display, flag3, text5, stringBuilder.ToString());
			}
		}

		// Token: 0x06014E0C RID: 85516 RVA: 0x0080C008 File Offset: 0x0080A208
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
			output.Append(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(serverRelUrl, true)));
			output.Append("\">");
			output.Append(innerHtml);
			output.Append("</a>");
		}

		// Token: 0x06014E0D RID: 85517 RVA: 0x0080C1C4 File Offset: 0x0080A3C4
		private static void WriteHtmlLinkElevated(StringBuilder output, string keyword, string target, string display, SPList list, uint linkIndex, Guid guidSite, Guid guidWeb, IList<SPWikiUtility.WriteHtmlLinkPostProcessRecord> records)
		{
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPSite spsite = new SPSite(guidSite))
				{
					using (SPWeb spweb = spsite.OpenWeb(guidWeb))
					{
						if (list == null)
						{
							SPWikiUtility.WriteHtmlLink(output, keyword, target, display, null, linkIndex, spweb, records);
						}
						else
						{
							SPList listById = spweb.Lists.GetListById(list.ID, true);
							SPWikiUtility.WriteHtmlLink(output, keyword, target, display, listById, linkIndex, spweb, records);
						}
					}
				}
			});
		}

		// Token: 0x06014E0E RID: 85518 RVA: 0x0080C22C File Offset: 0x0080A42C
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
			output.Append(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(string.Concat(new object[] { folder, '/', target, ".aspx" }), true)));
			output.Append("\">");
			output.Append(SPHttpUtility.NoEncode(display));
			output.Append("</a>");
		}

		// Token: 0x06014E0F RID: 85519 RVA: 0x0080C333 File Offset: 0x0080A533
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

		// Token: 0x06014E10 RID: 85520 RVA: 0x0080C364 File Offset: 0x0080A564
		internal static string ProcessTargetName(string str)
		{
			string[] array = str.Split(new char[] { '/' });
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

		// Token: 0x06014E11 RID: 85521 RVA: 0x0080C432 File Offset: 0x0080A632
		private static string ProcessDisplayName(string strDisplay)
		{
			if (strDisplay.Length > 0 && strDisplay[strDisplay.Length - 1] == '/')
			{
				strDisplay = strDisplay.Remove(strDisplay.Length - 1);
			}
			return strDisplay;
		}

		// Token: 0x06014E12 RID: 85522 RVA: 0x0080C460 File Offset: 0x0080A660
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

		// Token: 0x06014E13 RID: 85523 RVA: 0x0080C498 File Offset: 0x0080A698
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
				SPListItemCollection itemsByTitle = targetList.GetItemsByTitle(targetname, 1U, text2, false);
				if (itemsByTitle.Count >= 1)
				{
					SPListItem splistItem = itemsByTitle[0];
					targetID = splistItem.ID;
					serverRelUrl = splistItem["FileRef"].ToString();
					flag = splistItem.FileSystemObjectType == SPFileSystemObjectType.Folder;
				}
				else
				{
					targetname = SPWikiUtility.WikiPageNameFilter(targetname);
					serverRelUrl = text2 + '/' + targetname;
					SPListItem splistItem2 = null;
					SPFile file = targetList.ParentWeb.GetFile(serverRelUrl);
					SPFolder folder = targetList.ParentWeb.GetFolder(serverRelUrl);
					if (file.Exists)
					{
						splistItem2 = file.Item;
					}
					else if (folder.Exists)
					{
						splistItem2 = folder.Item;
					}
					if (splistItem2 != null)
					{
						targetID = splistItem2.ID;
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

		// Token: 0x06014E14 RID: 85524 RVA: 0x0080C6C0 File Offset: 0x0080A8C0
		internal static void WriteWikiLink(StringBuilder output, string keyword, string target, string display)
		{
			keyword = SPHttpUtility.HtmlEncode(keyword);
			string text = SPHttpUtility.HtmlEncode(target);
			string text2;
			using (SPRequestAny requestAny = SPFarm.RequestAny)
			{
				text2 = requestAny.Request.DecodeEntities(display);
			}
			output.Append("[[");
			if (!string.IsNullOrEmpty(keyword))
			{
				output.Append(keyword);
				output.Append(':');
			}
			output.Append(text);
			if (!target.Equals(text2))
			{
				output.Append('|');
				output.Append(display);
			}
			output.Append("]]");
		}

		// Token: 0x06014E15 RID: 85525 RVA: 0x0080C760 File Offset: 0x0080A960
		internal static bool IsReservedWikiKeyword(string str)
		{
			return string.Compare(str, "List", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(str, "File", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(str, "View", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(str, "Category", StringComparison.OrdinalIgnoreCase) == 0 || 0 == string.Compare(str, "Reserved", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06014E16 RID: 85526 RVA: 0x0080C7B8 File Offset: 0x0080A9B8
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

		// Token: 0x0400D971 RID: 55665
		private const string WIKIOPENBRACKET = "[[";

		// Token: 0x0400D972 RID: 55666
		private const string WIKICLOSEBRACKET = "]]";

		// Token: 0x0400D973 RID: 55667
		private const string WIKIOPENESCAPED = "\\[[";

		// Token: 0x0400D974 RID: 55668
		private const string WIKICLOSEESCAPED = "\\]]";

		// Token: 0x0400D975 RID: 55669
		internal const string WikiKeywordSharepoint = "List";

		// Token: 0x0400D976 RID: 55670
		internal const string WikiKeywordEmbed = "File";

		// Token: 0x0400D977 RID: 55671
		internal const string WikiKeywordListview = "View";

		// Token: 0x0400D978 RID: 55672
		internal const string WikiKeywordCategory = "Category";

		// Token: 0x0400D979 RID: 55673
		internal const string WikiKeywordReserved = "Reserved";

		// Token: 0x0400D97A RID: 55674
		internal const string WikiRedirectUrlQueryParam = "url";

		// Token: 0x0400D97B RID: 55675
		internal const string WikiRedirectKeywordQueryParam = "keyword";

		// Token: 0x0400D97C RID: 55676
		internal const string WikiRedirectTargetQueryParam = "target";

		// Token: 0x0400D97D RID: 55677
		internal const string FormsFolder = "Forms/";

		// Token: 0x0400D97E RID: 55678
		private static Regex m_RegexWikiLinkV4Split;

		// Token: 0x0400D97F RID: 55679
		private static Regex m_RegexWikiLinkV4Match;

		// Token: 0x0400D980 RID: 55680
		private static Regex m_RegexWikiLinkV3Match;

		// Token: 0x0200215E RID: 8542
		private abstract class WriteHtmlLinkPostProcessRecord
		{
			// Token: 0x06014E17 RID: 85527 RVA: 0x0080C858 File Offset: 0x0080AA58
			public WriteHtmlLinkPostProcessRecord(int offset, string keyword, string target, string display, uint linkIndex, string serverRelUrl)
			{
				this.m_offset = offset;
				this.m_keyword = keyword;
				this.m_target = target;
				this.m_display = display;
				this.m_linkIndex = linkIndex;
				this.m_serverRelativeUrl = serverRelUrl;
				this.m_broken = true;
			}

			// Token: 0x17006427 RID: 25639
			// (get) Token: 0x06014E18 RID: 85528 RVA: 0x0080C894 File Offset: 0x0080AA94
			public int Offset
			{
				get
				{
					return this.m_offset;
				}
			}

			// Token: 0x17006428 RID: 25640
			// (get) Token: 0x06014E19 RID: 85529 RVA: 0x0080C89C File Offset: 0x0080AA9C
			public string Keyword
			{
				get
				{
					return this.m_keyword;
				}
			}

			// Token: 0x17006429 RID: 25641
			// (get) Token: 0x06014E1A RID: 85530 RVA: 0x0080C8A4 File Offset: 0x0080AAA4
			// (set) Token: 0x06014E1B RID: 85531 RVA: 0x0080C8AC File Offset: 0x0080AAAC
			public string Target
			{
				get
				{
					return this.m_target;
				}
				protected set
				{
					this.m_target = value;
				}
			}

			// Token: 0x1700642A RID: 25642
			// (get) Token: 0x06014E1C RID: 85532 RVA: 0x0080C8B5 File Offset: 0x0080AAB5
			public string Display
			{
				get
				{
					return this.m_display;
				}
			}

			// Token: 0x1700642B RID: 25643
			// (get) Token: 0x06014E1D RID: 85533 RVA: 0x0080C8BD File Offset: 0x0080AABD
			public uint LinkIndex
			{
				get
				{
					return this.m_linkIndex;
				}
			}

			// Token: 0x1700642C RID: 25644
			// (get) Token: 0x06014E1E RID: 85534 RVA: 0x0080C8C5 File Offset: 0x0080AAC5
			// (set) Token: 0x06014E1F RID: 85535 RVA: 0x0080C8CD File Offset: 0x0080AACD
			public bool Broken
			{
				get
				{
					return this.m_broken;
				}
				set
				{
					this.m_broken = value;
				}
			}

			// Token: 0x1700642D RID: 25645
			// (get) Token: 0x06014E20 RID: 85536 RVA: 0x0080C8D6 File Offset: 0x0080AAD6
			// (set) Token: 0x06014E21 RID: 85537 RVA: 0x0080C8DE File Offset: 0x0080AADE
			public string ServerRelativeUrl
			{
				get
				{
					return this.m_serverRelativeUrl;
				}
				protected set
				{
					this.m_serverRelativeUrl = value;
				}
			}

			// Token: 0x06014E22 RID: 85538
			public abstract void AppendSqlQuery(SPSqlCommand cmd, SPWeb currentWeb);

			// Token: 0x06014E23 RID: 85539
			public abstract void ProcessSqlResult(SqlDataReader reader, SPWeb currentWeb);

			// Token: 0x06014E24 RID: 85540 RVA: 0x0080C8E8 File Offset: 0x0080AAE8
			public virtual void WriteHtmlLink(StringBuilder output, SPList list)
			{
				SPWikiUtility.AppendHtmlLink(output, list, this.LinkIndex, this.Keyword, this.Target, this.Display, this.Broken, this.ServerRelativeUrl, this.Display);
			}

			// Token: 0x0400D981 RID: 55681
			private int m_offset;

			// Token: 0x0400D982 RID: 55682
			private string m_keyword;

			// Token: 0x0400D983 RID: 55683
			private string m_target;

			// Token: 0x0400D984 RID: 55684
			private string m_display;

			// Token: 0x0400D985 RID: 55685
			private bool m_broken;

			// Token: 0x0400D986 RID: 55686
			private uint m_linkIndex;

			// Token: 0x0400D987 RID: 55687
			private string m_serverRelativeUrl;
		}

		// Token: 0x0200215F RID: 8543
		private class FileOrFolderWriteHtmlLinkPostProcessRecord : SPWikiUtility.WriteHtmlLinkPostProcessRecord
		{
			// Token: 0x06014E25 RID: 85541 RVA: 0x0080C926 File Offset: 0x0080AB26
			public FileOrFolderWriteHtmlLinkPostProcessRecord(int offset, string keyword, string target, string display, uint linkIndex, string serverRelativeUrl, string fileNameTry1, string folderNameTry1, string fileNameTry2)
				: base(offset, keyword, target, display, linkIndex, serverRelativeUrl)
			{
				this.m_fileNameTry1 = fileNameTry1;
				this.m_folderNameTry1 = folderNameTry1;
				this.m_fileNameTry2 = fileNameTry2;
			}

			// Token: 0x06014E26 RID: 85542 RVA: 0x0080C950 File Offset: 0x0080AB50
			public override void AppendSqlQuery(SPSqlCommand cmd, SPWeb currentWeb)
			{
				cmd.AppendQuery("EXEC dbo.proc_ResolveWikiLinkFile ");
				cmd.AppendGuid(currentWeb.Site.ID, true);
				cmd.AppendInt((int)base.LinkIndex, true);
				cmd.AppendLiteral(SPUtility.ServerUrlToStoreUrl(this.m_fileNameTry1), true);
				cmd.AppendLiteral(SPUtility.ServerUrlToStoreUrl(this.m_folderNameTry1), true);
				if (this.m_fileNameTry1 == this.m_fileNameTry2)
				{
					cmd.AppendLiteral(null);
				}
				else
				{
					cmd.AppendLiteral(SPUtility.ServerUrlToStoreUrl(this.m_fileNameTry2));
				}
				cmd.AppendQuery(";");
			}

			// Token: 0x06014E27 RID: 85543 RVA: 0x0080C9E4 File Offset: 0x0080ABE4
			public override void ProcessSqlResult(SqlDataReader reader, SPWeb currentWeb)
			{
				string text = reader.GetValue(1) as string;
				if (text != null)
				{
					base.Broken = false;
					base.ServerRelativeUrl = "/" + text;
				}
			}

			// Token: 0x0400D988 RID: 55688
			private string m_fileNameTry1;

			// Token: 0x0400D989 RID: 55689
			private string m_fileNameTry2;

			// Token: 0x0400D98A RID: 55690
			private string m_folderNameTry1;
		}

		// Token: 0x02002160 RID: 8544
		private class ListItemWriteHtmlLinkPostProcessRecord : SPWikiUtility.WriteHtmlLinkPostProcessRecord
		{
			// Token: 0x06014E28 RID: 85544 RVA: 0x0080CA19 File Offset: 0x0080AC19
			public ListItemWriteHtmlLinkPostProcessRecord(int offset, string keyword, string target, string display, uint linkIndex, string serverRelativeUrl, string listName, Guid listId, int itemId)
				: base(offset, keyword, target, display, linkIndex, serverRelativeUrl)
			{
				this.m_listName = listName;
				this.m_listId = listId;
				this.m_itemId = itemId;
			}

			// Token: 0x06014E29 RID: 85545 RVA: 0x0080CA44 File Offset: 0x0080AC44
			public override void AppendSqlQuery(SPSqlCommand cmd, SPWeb currentWeb)
			{
				cmd.AppendQuery("EXEC dbo.proc_ResolveWikiLinkItem ");
				cmd.AppendGuid(currentWeb.Site.ID, true);
				cmd.AppendInt((int)base.LinkIndex, true);
				cmd.AppendGuid(this.m_listId, true);
				cmd.AppendInt(this.m_itemId);
				cmd.AppendQuery(";");
			}

			// Token: 0x06014E2A RID: 85546 RVA: 0x0080CAA0 File Offset: 0x0080ACA0
			public override void ProcessSqlResult(SqlDataReader reader, SPWeb currentWeb)
			{
				string text = reader.GetValue(1) as string;
				if (text != null)
				{
					base.Broken = false;
					base.ServerRelativeUrl = "/" + text;
					base.Target = this.m_listName + "/" + this.m_itemId.ToString(CultureInfo.InvariantCulture);
				}
			}

			// Token: 0x0400D98B RID: 55691
			private string m_listName;

			// Token: 0x0400D98C RID: 55692
			private Guid m_listId;

			// Token: 0x0400D98D RID: 55693
			private int m_itemId;
		}
	}
}
