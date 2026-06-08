using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPDiscussionEmailHandler : SPEmailHandler
{
	private enum ItemStatus
	{
		IsNew,
		NeedsUpdate,
		IsDuplicate
	}

	private struct ThreadingHeaders
	{
		public string messageId;

		public string inReplyTo;

		public string threadTopic;

		public string threadIndex;

		public string threadIndexHeader;

		public string emailReferences;

		public string[] references;

		public string normalizedSubject;

		public ThreadingHeaders(SPEmailMessage msg)
		{
			messageId = CleanMessageId(msg.Headers["message-id"]);
			messageId = SPEmailHandler.Truncate(messageId, 254);
			if (messageId == null)
			{
				throw new SPException("Message-Id missing.");
			}
			string value = msg.Headers["in-reply-to"];
			value = CompressWhiteSpaceAndTrim(value);
			inReplyTo = CleanMessageId(value);
			threadIndex = SPUtility.Base64ToHex(msg.Headers["thread-index"]);
			threadIndexHeader = ExtractHeaderFromThreadIndex(threadIndex);
			threadTopic = msg.Headers["thread-topic"];
			threadTopic = SPEmailHandler.Truncate(threadTopic, 254);
			if (threadIndex != null && string.IsNullOrEmpty(threadTopic))
			{
				threadTopic = emptyTopic;
			}
			if (threadIndex != null && threadIndex.Length > 46)
			{
				threadIndexHeader = threadIndex.Substring(0, 46);
			}
			references = null;
			emailReferences = msg.Headers["references"];
			emailReferences = CompressWhiteSpaceAndTrim(emailReferences);
			if (string.IsNullOrEmpty(emailReferences))
			{
				emailReferences = null;
			}
			if (emailReferences != null)
			{
				string input = CleanMessageIds(emailReferences);
				references = Regex.Split(input, "[\\s]+");
				int num = references.Length;
				if (inReplyTo == null || inReplyTo == references[num - 1])
				{
					Array.Reverse(references);
				}
				else
				{
					references = null;
					emailReferences = null;
				}
			}
			if (references == null)
			{
				if (inReplyTo != null)
				{
					references = new string[1];
					references[0] = inReplyTo;
					emailReferences = value;
				}
				else
				{
					references = new string[0];
					emailReferences = null;
				}
			}
			normalizedSubject = GetNormalizedSubject(msg);
		}
	}

	private struct MessageContainer
	{
		public SPEmailMessage message;

		public ThreadingHeaders headers;

		public MessageContainer(SPEmailMessage msg)
		{
			message = msg;
			headers = new ThreadingHeaders(message);
		}
	}

	private struct ProcessingOptions
	{
		public bool SaveOriginal;

		public bool SaveSenderAddress;

		public bool ImpersonateDuringParentUpdate;
	}

	internal static class QuotedTextDetector
	{
		private class HtmlLine
		{
			private const string nbsp = "&nbsp;";

			private string m_text;

			private int m_end;

			public int StartingIndex { get; private set; }

			public bool LooksLikeHeaderLine { get; private set; }

			public bool IsHtmlWhitespace { get; private set; }

			public bool IsOptionalBeforeHeader { get; private set; }

			public HtmlLine(string htmlText, int startingPosition, int endingPosition)
			{
				m_text = htmlText;
				StartingIndex = startingPosition;
				m_end = endingPosition;
				if (string.IsNullOrEmpty(htmlText))
				{
					throw new ArgumentException("htmlText");
				}
				if (startingPosition < 0 || startingPosition > htmlText.Length)
				{
					throw new ArgumentException("startingPosition");
				}
				if (endingPosition <= startingPosition || endingPosition >= htmlText.Length)
				{
					throw new ArgumentException("endingPosition");
				}
				AnalyzeText();
			}

			private void AnalyzeText()
			{
				IsHtmlWhitespace = true;
				IsOptionalBeforeHeader = false;
				LooksLikeHeaderLine = false;
				int num = -1;
				bool flag = false;
				for (int i = StartingIndex; i <= m_end; i++)
				{
					if (i <= num)
					{
						i = num + 1;
					}
					num = i;
					char c = m_text[i];
					if (c == '<')
					{
						if (flag)
						{
							IsHtmlWhitespace = false;
							IsOptionalBeforeHeader = false;
							LooksLikeHeaderLine = false;
							break;
						}
						HtmlTag htmlTag = new HtmlTag(m_text, i);
						if (IsContentTag(htmlTag))
						{
							IsHtmlWhitespace = false;
							IsOptionalBeforeHeader = false;
							LooksLikeHeaderLine = false;
							break;
						}
						i = ((!htmlTag.ForbidsTruncation) ? (i + (htmlTag.Length - 1)) : (i + (htmlTag.LengthOfClosure - 1)));
						continue;
					}
					int num2 = LengthOfNextWhitespace(i);
					if (num2 > 0)
					{
						i += num2 - 1;
						continue;
					}
					if (c == ':')
					{
						if (flag)
						{
							LooksLikeHeaderLine = true;
							IsHtmlWhitespace = false;
							IsOptionalBeforeHeader = false;
						}
						else
						{
							LooksLikeHeaderLine = false;
							IsHtmlWhitespace = false;
							IsOptionalBeforeHeader = false;
						}
						break;
					}
					if (IsWordCharacter(m_text, i))
					{
						flag = true;
						IsHtmlWhitespace = false;
						IsOptionalBeforeHeader = false;
						continue;
					}
					LooksLikeHeaderLine = false;
					IsHtmlWhitespace = false;
					if (NextTextIs("-----Original Message-----", i) || NextTextIs("-----Original Appointment-----", i) || TheRestIsUnderscores(i))
					{
						IsOptionalBeforeHeader = true;
					}
					else
					{
						IsOptionalBeforeHeader = false;
					}
					break;
				}
			}

			private bool IsWordCharacter(string s, int index)
			{
				switch (char.GetUnicodeCategory(s, index))
				{
				case UnicodeCategory.UppercaseLetter:
				case UnicodeCategory.LowercaseLetter:
				case UnicodeCategory.TitlecaseLetter:
				case UnicodeCategory.ModifierLetter:
				case UnicodeCategory.OtherLetter:
				case UnicodeCategory.NonSpacingMark:
				case UnicodeCategory.SpacingCombiningMark:
				case UnicodeCategory.EnclosingMark:
				case UnicodeCategory.DecimalDigitNumber:
				case UnicodeCategory.Format:
				case UnicodeCategory.Surrogate:
				case UnicodeCategory.ConnectorPunctuation:
				case UnicodeCategory.DashPunctuation:
					return true;
				default:
					return false;
				}
			}

			private int LengthOfNextWhitespace(int index)
			{
				if (NextTextIs("&nbsp;", index))
				{
					return "&nbsp;".Length;
				}
				if (char.IsWhiteSpace(m_text[index]))
				{
					return 1;
				}
				return 0;
			}

			private bool NextTextIs(string searchText, int index)
			{
				return QuotedTextDetector.NextTextIs(m_text, index, searchText);
			}

			private static bool IsContentTag(HtmlTag tag)
			{
				return tag.NameIs("IMG");
			}

			private bool TheRestIsUnderscores(int start)
			{
				if (m_text[start] != '_')
				{
					return false;
				}
				int num = Math.Min(m_end, m_text.Length);
				for (int i = start; i < num; i++)
				{
					if (m_text[i] != '_')
					{
						return TheRestIsHtmlWhitespace(i);
					}
				}
				return true;
			}

			private bool TheRestIsHtmlWhitespace(int start)
			{
				int num = Math.Min(m_end, m_text.Length);
				int num2;
				for (num2 = start; num2 < num; num2++)
				{
					int num3 = LengthOfNextWhitespace(num2);
					if (num3 > 0)
					{
						num2 += num3 - 1;
					}
					else
					{
						if (m_text[num2] != '<')
						{
							return false;
						}
						HtmlTag htmlTag = new HtmlTag(m_text, num2);
						if (IsContentTag(htmlTag))
						{
							return false;
						}
						num2 = ((!htmlTag.ForbidsTruncation) ? (num2 + (htmlTag.Length - 1)) : (num2 + (htmlTag.LengthOfClosure - 1)));
					}
				}
				return true;
			}
		}

		private class HtmlTag
		{
			private string m_text;

			private int m_startIndex;

			private int m_lengthOfClosure;

			public string Name { get; private set; }

			public int Length { get; private set; }

			public bool SelfClosing { get; private set; }

			public bool ForbidsTruncation { get; private set; }

			public bool IsComment { get; private set; }

			public int LengthOfClosure
			{
				get
				{
					if (m_lengthOfClosure < 0)
					{
						m_lengthOfClosure = DetermineNaiveLengthOfClosure();
					}
					return m_lengthOfClosure;
				}
			}

			private HtmlTag()
			{
			}

			public HtmlTag(string text, int start)
			{
				if (text == null)
				{
					throw new ArgumentException("text");
				}
				if (start < 0 || start >= text.Length)
				{
					throw new ArgumentException("start");
				}
				m_text = text;
				m_startIndex = start;
				Name = GetTagName(m_text, m_startIndex);
				IsComment = NameIs("!--");
				ForbidsTruncation = DoesTagForbidTruncation();
				m_lengthOfClosure = -1;
				int num = m_text.IndexOf('>', m_startIndex);
				if (num > m_startIndex && num < m_text.Length)
				{
					Length = num - m_startIndex + 1;
					if (m_text[num - 1] == '/')
					{
						SelfClosing = true;
					}
				}
				else
				{
					Length = 0;
					SelfClosing = false;
				}
			}

			public bool NameIs(string name)
			{
				if (string.Compare(name, Name, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return true;
				}
				return false;
			}

			private static string GetTagName(string text, int start)
			{
				int num = start;
				if (text[start] != '<')
				{
					return string.Empty;
				}
				num++;
				if (start + 1 < text.Length && text[start + 1] == '/')
				{
					num++;
				}
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = num; i < text.Length; i++)
				{
					char c = char.ToUpperInvariant(text[i]);
					if (!IsTagNameCharacter(c))
					{
						break;
					}
					stringBuilder.Append(c);
				}
				return stringBuilder.ToString();
			}

			private static bool IsTagNameCharacter(char c)
			{
				char c2 = char.ToUpperInvariant(c);
				if ('A' <= c2 && c2 <= 'Z')
				{
					return true;
				}
				char c3 = c2;
				if (c3 == '!' || c3 == '-')
				{
					return true;
				}
				return false;
			}

			private bool DoesTagForbidTruncation()
			{
				if (IsComment || NameIs("STYLE") || NameIs("SCRIPT") || NameIs("HEAD"))
				{
					return true;
				}
				return false;
			}

			private int DetermineNaiveLengthOfClosure()
			{
				if (SelfClosing)
				{
					return Length;
				}
				CompareInfo compareInfo = CultureInfo.InvariantCulture.CompareInfo;
				int num = ((!IsComment) ? compareInfo.IndexOf(m_text, "</" + Name, m_startIndex, CompareOptions.IgnoreCase) : compareInfo.IndexOf(m_text, "-->", m_startIndex, CompareOptions.IgnoreCase));
				if (num >= m_startIndex)
				{
					int num2 = compareInfo.IndexOf(m_text, '>', num, CompareOptions.IgnoreCase);
					if (num2 > num)
					{
						return num - m_startIndex + 1;
					}
					return m_text.Length - m_startIndex;
				}
				return Length;
			}
		}

		public static int IndexOfQuotedText(string body)
		{
			bool flag = false;
			int result = -1;
			int num = 0;
			foreach (HtmlLine item in HtmlLines(body))
			{
				if (flag)
				{
					if (item.IsHtmlWhitespace || item.IsOptionalBeforeHeader)
					{
						if (num != 0)
						{
							num = 0;
							result = item.StartingIndex;
						}
					}
					else if (item.LooksLikeHeaderLine)
					{
						num++;
						if (num == 3)
						{
							return result;
						}
					}
					else
					{
						flag = false;
						num = 0;
					}
				}
				else if (item.IsHtmlWhitespace || item.IsOptionalBeforeHeader || item.LooksLikeHeaderLine)
				{
					result = item.StartingIndex;
					flag = true;
				}
			}
			return -1;
		}

		internal static bool NextTextIs(string strMain, int index, string strNext)
		{
			int num = string.Compare(strMain, index, strNext, 0, strNext.Length, StringComparison.OrdinalIgnoreCase);
			return num == 0;
		}

		private static IEnumerable<HtmlLine> HtmlLines(string htmlText)
		{
			Regex newline = new Regex("<(br|p|div|blockquote|hr)\\W", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture);
			int startOfCurrentLine = 0;
			bool isFirstIteration = true;
			foreach (Match match in newline.Matches(htmlText))
			{
				if (isFirstIteration)
				{
					startOfCurrentLine = match.Index;
					isFirstIteration = false;
				}
				else
				{
					int endOfCurrentLine = match.Index - 1;
					yield return new HtmlLine(htmlText, startOfCurrentLine, endOfCurrentLine);
					startOfCurrentLine = endOfCurrentLine + 1;
				}
			}
			if (startOfCurrentLine > 0 && startOfCurrentLine < htmlText.Length - 1)
			{
				int endOfCurrentLine = htmlText.Length - 1;
				yield return new HtmlLine(htmlText, startOfCurrentLine, endOfCurrentLine);
			}
		}
	}

	private static class EmailRegularExpressions
	{
		private const string LINE_SEPARATOR_TAG = "/?(br|p|div|blockquote)\\b[^>]*";

		private const string NON_LINE_SEPARATOR_TAG = "(?!/?(br|p|div|blockquote)\\b[^>]*)";

		private const string HTML_LINE_SEPARATOR = "\\s*</?(br|p|div|blockquote)\\b[^>]*>(\\s*<(?!/?(br|p|div|blockquote)\\b[^>]*)[^>]*>)*";

		private const string GENERIC_HEADER_PATTERN_TEMPLATE = "([^<]|<(?!/?(br|p|div|blockquote)\\b[^>]*>))*\\b(\\w|\\s)(\\w|\\s)+:([^<]|<(?!/?(br|p|div|blockquote)\\b[^>]*>))*";

		private static Regex m_header_pine;

		private static CultureInfo Culture => CultureInfo.InvariantCulture;

		public static Regex HeaderPine
		{
			get
			{
				if (m_header_pine == null)
				{
					m_header_pine = makeRegexMultiLine(makeHeaderPatternPine());
				}
				return m_header_pine;
			}
		}

		static EmailRegularExpressions()
		{
		}

		private static string makeHeaderPatternPine()
		{
			return makeLine("[^<]* wrote:");
		}

		public static string makeLine(string pattern)
		{
			return string.Format(Culture, "\\s*</?(br|p|div|blockquote)\\b[^>]*>(\\s*<(?!/?(br|p|div|blockquote)\\b[^>]*)[^>]*>)*{0}(?=\\s*</?(br|p|div|blockquote)\\b[^>]*>(\\s*<(?!/?(br|p|div|blockquote)\\b[^>]*)[^>]*>)*)", new object[1] { pattern });
		}

		public static Regex makeRegexMultiLine(string pattern, params string[] parameters)
		{
			return new Regex(string.Format(Culture, pattern, parameters), RegexOptions.IgnoreCase | RegexOptions.Multiline);
		}
	}

	private const int c_threadHeaderSize = 46;

	private SPList m_List;

	private SPContentType m_ContentTypeDiscussion;

	private SPContentType m_ContentTypeMessage;

	private static readonly string emptyTopic = string.Empty;

	private static readonly int maxGenDifference = 5;

	private string m_noTitleString;

	private string NoTitle
	{
		get
		{
			if (m_noTitleString == null)
			{
				SPWeb parentWeb = m_List.ParentWeb;
				m_noTitleString = parentWeb.Request.LocalizeText("$Resources:NoTitle", parentWeb.Language, null, fIsXml: false);
				if (string.IsNullOrEmpty(m_noTitleString))
				{
					m_noTitleString = parentWeb.Request.LocalizeText("$Resources:NoTitle", 1033u, null, fIsXml: false);
					if (string.IsNullOrEmpty(m_noTitleString))
					{
						m_noTitleString = "(no title)";
					}
				}
				m_noTitleString = SPUtility.SanitizeFilenameAndTruncate(m_noTitleString, string.Empty, SPGlobal.MAX_LEAFNAME_LENGTH, SPUtilityInternal.DisallowPoundPercentUnsafe());
			}
			return m_noTitleString;
		}
	}

	public SPDiscussionEmailHandler(SPList list)
	{
		m_List = list;
		SPContentTypeId directChildContentType = m_List.GetDirectChildContentType(SPBuiltInContentTypeId.Discussion);
		SPContentTypeId directChildContentType2 = m_List.GetDirectChildContentType(SPBuiltInContentTypeId.Message);
		SPContentTypeCollection contentTypes = m_List.ContentTypes;
		m_ContentTypeDiscussion = contentTypes[directChildContentType];
		m_ContentTypeMessage = contentTypes[directChildContentType2];
	}

	public override void EnsureFields()
	{
		SPFieldCollection fields = m_List.Fields;
		SPFieldLinkCollection fieldLinks = m_ContentTypeDiscussion.FieldLinks;
		SPFieldLinkCollection fieldLinks2 = m_ContentTypeMessage.FieldLinks;
		Guid[] emailFields = SPEmailHandler.EmailFields;
		foreach (Guid guid in emailFields)
		{
			SPEmailHandler.EnsureField(fields, guid);
			if (fields.Contains(guid))
			{
				if (fieldLinks[guid] == null)
				{
					fieldLinks.Add(new SPFieldLink(fields[guid]));
				}
				if (fieldLinks2[guid] == null)
				{
					fieldLinks2.Add(new SPFieldLink(fields[guid]));
				}
			}
		}
		m_ContentTypeDiscussion.Update();
		m_ContentTypeMessage.Update();
	}

	public override SPEmailHandlerResult ProcessMessage(SPEmailMessage message)
	{
		object obj = m_List.RootFolder.Properties["vti_emailsavemeetings"];
		if ((obj == null || 1 != (int)obj) && SPEmailHandler.IsMeetingInvitation(message))
		{
			return SPEmailHandlerResult.DeleteMessageNow;
		}
		object obj2 = m_List.RootFolder.Properties["vti_emailsaveoriginal"];
		bool saveOriginal = obj2 != null && 0 != (int)obj2;
		ProcessingOptions options = new ProcessingOptions
		{
			SaveOriginal = saveOriginal,
			SaveSenderAddress = true,
			ImpersonateDuringParentUpdate = false
		};
		SPBasePermissions acutalPermission = SPBasePermissions.EmptyMask;
		SPUser user = SPEmailHandler.EnsureUserAndCheckPermissions(m_List, null, m_List.ParentWeb, message.Sender, SPBasePermissions.AddListItems, out acutalPermission);
		ProcessMessageFromUserCore(user, message, options, acutalPermission);
		return SPEmailHandlerResult.DeleteMessageNow;
	}

	public SPListItem ProcessMessageFromUser(SPUser user, SPEmailMessage message)
	{
		return ProcessMessageFromUserCore(user, message, new ProcessingOptions
		{
			SaveOriginal = false,
			SaveSenderAddress = false,
			ImpersonateDuringParentUpdate = true
		}, SPBasePermissions.FullMask);
	}

	private SPListItem ProcessMessageFromUserCore(SPUser user, SPEmailMessage message, ProcessingOptions options, SPBasePermissions actualPerms)
	{
		MessageContainer container = new MessageContainer(message);
		bool duplicate;
		SPListItem parent;
		Dictionary<string, object> parentProperties;
		SPListItem threadedListItem = GetThreadedListItem(container, options, out duplicate, out parent, out parentProperties);
		if (duplicate)
		{
			return threadedListItem;
		}
		string senderAddress = null;
		if (options.SaveSenderAddress)
		{
			senderAddress = SPEmailHandler.Truncate(message.Sender, 254);
		}
		SPEmailHandler.SetUserIdFields(senderAddress, user, threadedListItem);
		SetNonThreadingFields(message, threadedListItem, options, actualPerms);
		if (parent != null)
		{
			if (parentProperties == null)
			{
				parentProperties = new Dictionary<string, object>();
			}
			parentProperties["ShortestThreadIndexId"] = threadedListItem.ID;
			parentProperties["DiscussionLastUpdated"] = m_List.ParentWeb.ServerNow;
			UpdateParentItem(parent, parentProperties, options);
		}
		return threadedListItem;
	}

	public override void FinishBatch()
	{
	}

	public override void LogSuccess()
	{
		SQM.DpIncrementOne(SQMDP.DATAID_EMAILHANDLEDISCUSSION);
	}

	public override void LogFailure()
	{
		SQM.DpIncrementOne(SQMDP.DATAID_EMAILWARNDISCUSSION);
	}

	private SPListItem GetThreadedListItem(MessageContainer container, ProcessingOptions options, out bool duplicate, out SPListItem parent, out Dictionary<string, object> parentProperties)
	{
		SPListItem sPListItem = null;
		duplicate = false;
		parent = null;
		parentProperties = null;
		ThreadingHeaders headers = container.headers;
		SPListItemCollection candidates;
		SPListItem folder = GetFolder(container, out candidates);
		if (folder == null)
		{
			sPListItem = candidates.Add(m_List.RootFolderUrl, SPFileSystemObjectType.Folder, string.Empty);
			if (string.IsNullOrEmpty(headers.normalizedSubject))
			{
				sPListItem.Name = NoTitle;
			}
			sPListItem["ContentType"] = m_ContentTypeDiscussion.Name;
			sPListItem["RelevantMessages"] = headers.messageId;
			sPListItem["ThreadTopic"] = headers.threadTopic;
			sPListItem["MessageId"] = headers.messageId;
			sPListItem["EmailReferences"] = headers.emailReferences;
			string hexString = (string)(sPListItem["ThreadIndex"] = (string.IsNullOrEmpty(headers.threadIndex) ? SPUtility.CreateThreadIndex(null, m_List.ParentWeb.ServerNow) : headers.threadIndex));
			sPListItem["ShortestThreadIndex"] = ConvertToUpperCaseHex(hexString);
			sPListItem["ShortestThreadIndexId"] = "0";
			sPListItem["DiscussionLastUpdated"] = m_List.ParentWeb.ServerNow;
			return sPListItem;
		}
		string text = (string)folder["MessageId"];
		if (text != null && SPUtility.StsCompareStrings(text, headers.messageId))
		{
			duplicate = true;
			return folder;
		}
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = GetQueryString(headers);
		sPQuery.Folder = folder.Folder;
		sPQuery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"MessageId\"/><FieldRef Name=\"EmailReferences\"/><FieldRef Name=\"ThreadIndex\"/><FieldRef Name=\"ThreadTopic\"/>";
		SPListItemCollection items = m_List.GetItems(sPQuery);
		List<SPListItem> list = new List<SPListItem>(items.Count + 1);
		list.Add(folder);
		foreach (SPListItem item in items)
		{
			list.Add(item);
		}
		string messageId = headers.messageId;
		string threadTopic = headers.threadTopic;
		string threadIndex = headers.threadIndex;
		string[] references = headers.references;
		SPListItem sPListItem2 = null;
		int num = 0;
		int num2 = int.MaxValue;
		bool flag = false;
		SPListItem sPListItem3 = null;
		int num3 = int.MaxValue;
		bool flag2 = false;
		foreach (SPListItem item2 in list)
		{
			string value = (string)item2["MessageId"];
			if (messageId.Equals(value))
			{
				duplicate = true;
				return item2;
			}
			if (references.Length > 0 && 0 < num3)
			{
				int num4 = Array.IndexOf(references, value);
				if (num4 >= 0 && num4 <= num3)
				{
					flag2 = true;
					sPListItem3 = item2;
					num3 = num4;
				}
			}
			string text2 = (string)item2["EmailReferences"];
			if (text2 != null && 0 < num3)
			{
				string[] array = Regex.Split(text2, "[\\s]+");
				int num5 = Array.IndexOf(array, messageId);
				if (num5 >= 0)
				{
					flag2 = true;
					sPListItem3 = item2;
					num3 = num5 - array.Length;
				}
			}
			if (threadIndex != null)
			{
				string text3 = (string)item2["ThreadIndex"];
				if (threadIndex.Equals(text3))
				{
					throw new SPException(SPResource.GetString("DuplicateThreadIndexError"));
				}
				if ((text3.Length > num && SPUtility.StsStartsWith(threadIndex, text3)) || SPUtility.StsStartsWith(text3, threadIndex))
				{
					flag = true;
					sPListItem2 = item2;
					num = text3.Length;
					num2 = (threadIndex.Length - num) / 10 - 1;
				}
			}
		}
		sPListItem = items.Add(folder.Folder.ServerRelativeUrl, SPFileSystemObjectType.File);
		SPListItem sPListItem4 = null;
		int num6 = 0;
		if (flag2 || flag)
		{
			if (flag2 && num3 < num2)
			{
				sPListItem4 = sPListItem3;
				num6 = num3;
			}
			else
			{
				sPListItem4 = sPListItem2;
				num6 = num2;
			}
		}
		else
		{
			sPListItem4 = folder;
			if (threadIndex == null)
			{
				num6 = 1;
			}
		}
		string text4 = threadIndex;
		string text5 = (string)sPListItem4["ThreadIndex"];
		if (text4 == null)
		{
			if (num6 < 0)
			{
				text4 = text5.Substring(0, text5.Length + 10 * num6);
			}
			else
			{
				DateTime serverNow = m_List.ParentWeb.ServerNow;
				Random random = new Random();
				serverNow = serverNow.AddSeconds(0.1 * random.NextDouble()).AddTicks(1L);
				text4 = text5;
				for (int i = 0; i <= num6; i++)
				{
					text4 = SPUtility.CreateThreadIndex(text4, serverNow);
					serverNow = serverNow.AddSeconds(0.1 * random.NextDouble());
				}
			}
		}
		parentProperties = new Dictionary<string, object>();
		string text6 = (string)folder["RelevantMessages"];
		if (text6 == null)
		{
			parentProperties["RelevantMessages"] = messageId;
		}
		else if (0 > SPUtility.StsBinaryCompareIndexOf(text6, messageId))
		{
			parentProperties["RelevantMessages"] = text6 + " " + messageId;
		}
		string text7 = (string)folder["ShortestThreadIndex"];
		if (flag && !string.IsNullOrEmpty(text7) && text4.Length < text7.Length)
		{
			parentProperties["ShortestThreadIndex"] = ConvertToUpperCaseHex(text4);
			parent = folder;
		}
		else
		{
			parentProperties["DiscussionLastUpdated"] = m_List.ParentWeb.ServerNow;
			UpdateParentItem(folder, parentProperties, options);
		}
		sPListItem["ContentType"] = m_ContentTypeMessage.Name;
		sPListItem["MessageId"] = messageId;
		sPListItem["ThreadTopic"] = threadTopic;
		sPListItem["ThreadIndex"] = text4;
		sPListItem["EmailReferences"] = headers.emailReferences;
		sPListItem["ParentFolderId"] = folder.ID;
		return sPListItem;
	}

	private void UpdateParentItem(SPListItem item, Dictionary<string, object> properties, ProcessingOptions options)
	{
		if (!options.ImpersonateDuringParentUpdate)
		{
			CopyPropertiesToListItem(properties, item);
			item.SystemUpdate();
			return;
		}
		SPWeb parentWeb = m_List.ParentWeb;
		using SPSite sPSite = new SPSite(parentWeb.Site.ID, parentWeb.SiteUsers.GetByIDNoThrow(1073741823).UserToken);
		sPSite.AllowUnsafeUpdates = true;
		SPWeb sPWeb = sPSite.OpenWeb(parentWeb.ServerRelativeUrl);
		sPWeb.AllowUnsafeUpdates = true;
		SPList sPList = sPWeb.Lists[m_List.ID];
		SPQuery sPQuery = SPQuery.TrivialItemQuery(item.ID, null);
		sPQuery.SingleItemId = item.ID;
		sPQuery.DatesInUtc = true;
		SPListItemCollection items = sPList.GetItems(sPQuery);
		if (items.Count > 0)
		{
			SPListItem sPListItem = items[0];
			CopyPropertiesToListItem(properties, sPListItem);
			sPListItem.SystemUpdate();
		}
	}

	private void CopyPropertiesToListItem(Dictionary<string, object> properties, SPListItem item)
	{
		if (properties == null)
		{
			return;
		}
		foreach (KeyValuePair<string, object> property in properties)
		{
			item[property.Key] = property.Value;
		}
	}

	private SPListItemCollection GetTrivialListItemCollection()
	{
		SPQuery trivialQuery = SPQuery.TrivialQuery;
		trivialQuery.DatesInUtc = true;
		return m_List.GetItems(trivialQuery);
	}

	private SPListItem GetFolder(MessageContainer container, out SPListItemCollection candidates)
	{
		ThreadingHeaders headers = container.headers;
		string[] references = headers.references;
		string messageId = headers.messageId;
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = GenerateFolderQuery(container);
		sPQuery.QueryOpt = SPQuery.SPQueryOpt.FileRef;
		sPQuery.DatesInUtc = true;
		sPQuery.ViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"ThreadIndex\"/><FieldRef Name=\"ThreadTopic\"/><FieldRef Name=\"RelevantMessages\"/><FieldRef Name=\"MessageId\"/><FieldRef Name=\"FileRef\"/><FieldRef Name=\"FileDirRef\"/><FieldRef Name=\"FileLeafRef\"/><FieldRef Name=\"EmailReferences\"/><FieldRef Name=\"RelevantMessages\"/><FieldRef Name=\"ShortestThreadIndex\"/>";
		sPQuery.RowLimit = 200u;
		try
		{
			candidates = m_List.GetItems(sPQuery);
			if (candidates.Count < 1)
			{
				return null;
			}
		}
		catch
		{
			candidates = GetTrivialListItemCollection();
			return null;
		}
		foreach (SPListItem candidate in candidates)
		{
			string index = (string)candidate["ThreadIndex"];
			string topic = (string)candidate["ThreadTopic"];
			if (SameThread(headers.threadIndexHeader, headers.threadTopic, index, topic))
			{
				return candidate;
			}
			string text = (string)candidate["RelevantMessages"];
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			if (SPUtility.StsBinaryCompareIndexOf(text, messageId) > -1)
			{
				return candidate;
			}
			string[] array = references;
			foreach (string str in array)
			{
				if (SPUtility.StsBinaryCompareIndexOf(text, str) > -1)
				{
					return candidate;
				}
			}
		}
		return null;
	}

	private static bool SameThread(string index1, string topic1, string index2, string topic2)
	{
		if (index1 == null || index2 == null)
		{
			return false;
		}
		if (topic1 == null)
		{
			topic1 = string.Empty;
		}
		if (topic2 == null)
		{
			topic2 = string.Empty;
		}
		string strA = ExtractHeaderFromThreadIndex(index1);
		string strB = ExtractHeaderFromThreadIndex(index2);
		if (0 != string.Compare(strA, strB, ignoreCase: true, CultureInfo.InvariantCulture))
		{
			return false;
		}
		if (0 == string.Compare(topic1, topic2, ignoreCase: true, CultureInfo.InvariantCulture))
		{
			return true;
		}
		return false;
	}

	private string GetSanitizedBaseFolderNameFromSubject(string subject)
	{
		int num = SPEmailHandler.GetMaxFolderNameLength(m_List.RootFolderUrl);
		if (num <= 0)
		{
			num = SPGlobal.MAX_LEAFNAME_LENGTH;
		}
		string text = SPResource.GetString("FileNameTruncationIndicator");
		string newBasename = SPUtility.SanitizeFilenameAndTruncate(subject, string.Empty, num, SPUtilityInternal.DisallowPoundPercentUnsafe());
		string newExtension = string.Empty;
		SPUtility.PrepareRandomizedFilename(newBasename, newExtension, num, text, out newBasename, out newExtension, out var randomChars);
		if (string.IsNullOrEmpty(newBasename))
		{
			SPUtility.PrepareRandomizedFilename(NoTitle, newExtension, num, text, out newBasename, out newExtension, out randomChars);
		}
		if (newBasename.Length > text.Length && newBasename.EndsWith(text, StringComparison.Ordinal))
		{
			newBasename = newBasename.Remove(newBasename.Length - text.Length);
		}
		return newBasename;
	}

	private string GenerateFolderQuery(MessageContainer container)
	{
		string text = m_List.ParentWeb.GetServerRelativeUrlFromUrl(m_List.RootFolderUrl);
		if (text != null && text.Length > 1 && text.StartsWith("/"))
		{
			text = text.Substring(1);
		}
		string sanitizedBaseFolderNameFromSubject = GetSanitizedBaseFolderNameFromSubject(container.headers.normalizedSubject);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n<Where>\r\n  <And>\r\n    <And>\r\n      <Eq>\r\n        <FieldRef Name=\"FileDirRef\"/>\r\n        <Value Type=\"Text\"><![CDATA[");
		stringBuilder.Append(text);
		stringBuilder.Append("]]>\r\n        </Value>\r\n      </Eq>\r\n      <BeginsWith>\r\n        <FieldRef Name=\"FileLeafRef\"/>\r\n        <Value Type=\"Text\"><![CDATA[");
		stringBuilder.Append(sanitizedBaseFolderNameFromSubject);
		stringBuilder.AppendLine("]]>\r\n        </Value>\r\n      </BeginsWith>\r\n    </And>");
		ThreadingHeaders headers = container.headers;
		string[] references = headers.references;
		string messageId = headers.messageId;
		string threadIndexHeader = headers.threadIndexHeader;
		int num = references.Length + ((threadIndexHeader != null) ? 1 : 0);
		for (int i = 0; i < num; i++)
		{
			stringBuilder.Append("<Or>");
		}
		stringBuilder.Append("<Contains><FieldRef Name=\"RelevantMessages\"/><Value Type=\"Note\">");
		stringBuilder.Append(SPEncode.HtmlEncode(messageId));
		stringBuilder.Append("</Value></Contains>");
		string[] array = references;
		foreach (string str in array)
		{
			stringBuilder.Append("<Contains><FieldRef Name=\"RelevantMessages\"/><Value Type=\"Note\">");
			stringBuilder.Append(SPEncode.HtmlEncode(str));
			stringBuilder.Append("</Value></Contains></Or>");
		}
		if (threadIndexHeader != null)
		{
			stringBuilder.Append("<And><Geq><FieldRef Name=\"ThreadIndex\"/><Value Type=\"ThreadIndex\">");
			stringBuilder.Append(threadIndexHeader);
			stringBuilder.Append("</Value></Geq><Lt><FieldRef Name=\"ThreadIndex\"/><Value Type=\"ThreadIndex\">");
			stringBuilder.Append(IncrementHexString(threadIndexHeader));
			stringBuilder.Append("</Value></Lt></And></Or>");
		}
		stringBuilder.AppendLine("\r\n  </And>\r\n</Where>\r\n<OrderBy Override=\"TRUE\">\r\n  <FieldRef Name=\"FileDirRef\"/>\r\n  <FieldRef Name=\"FileLeafRef\"/>\r\n</OrderBy>");
		return stringBuilder.ToString();
	}

	private static string GetQueryString(ThreadingHeaders headers)
	{
		int num = 100;
		string text = null;
		string text2 = null;
		string text3 = null;
		StringBuilder stringBuilder = new StringBuilder();
		string value = SPEncode.HtmlEncode(headers.messageId);
		stringBuilder.Append("<Or><Eq><FieldRef Name=\"MessageId\"/><Value Type=\"Text\">");
		stringBuilder.Append(value);
		stringBuilder.Append("</Value></Eq><Contains><FieldRef Name=\"EmailReferences\"/><Value Type=\"Text\">");
		stringBuilder.Append(value);
		stringBuilder.Append("</Value></Contains></Or>");
		text3 = stringBuilder.ToString();
		num += text3.Length;
		if (headers.references.Length > 0)
		{
			int num2 = headers.references.Length;
			if (num2 > maxGenDifference)
			{
				num2 = maxGenDifference;
			}
			StringBuilder stringBuilder2 = new StringBuilder(150 * num2);
			for (int i = 0; i < num2 - 1; i++)
			{
				stringBuilder2.Append("<Or>");
			}
			for (int j = 0; j < num2; j++)
			{
				stringBuilder2.Append("<Eq><FieldRef Name=\"MessageId\"/>");
				stringBuilder2.Append("<Value Type=\"Text\">");
				stringBuilder2.Append(SPEncode.HtmlEncode(headers.references[j]));
				stringBuilder2.Append("</Value></Eq>");
				if (j != 0)
				{
					stringBuilder2.Append("</Or>");
				}
			}
			text2 = stringBuilder2.ToString();
			num += text2.Length;
		}
		if (headers.threadIndex != null && headers.threadTopic != null)
		{
			int num3 = (headers.threadIndex.Length - 46) / 10;
			if (num3 > maxGenDifference)
			{
				num3 = maxGenDifference;
			}
			else if (num3 < 0)
			{
				num3 = 0;
			}
			int capacity = 80 + headers.threadTopic.Length + maxGenDifference * (80 + headers.threadIndex.Length);
			StringBuilder stringBuilder3 = new StringBuilder(capacity);
			stringBuilder3.Append("<And><Eq><FieldRef Name=\"ThreadTopic\"/>");
			stringBuilder3.Append("<Value Type=\"Text\">");
			stringBuilder3.Append(SPEncode.HtmlEncode(headers.threadTopic));
			stringBuilder3.Append("</Value></Eq>");
			for (int k = 0; k < num3; k++)
			{
				stringBuilder3.Append("<Or>");
			}
			for (int l = 0; l <= num3; l++)
			{
				int length = headers.threadIndex.Length - 10 * l;
				string str = headers.threadIndex.Substring(0, length);
				stringBuilder3.Append("<Eq><FieldRef Name=\"ThreadIndex\"/>");
				stringBuilder3.Append("<Value Type=\"ThreadIndex\">");
				stringBuilder3.Append(SPEncode.HtmlEncode(str));
				stringBuilder3.Append("</Value></Eq>");
				if (l != 0)
				{
					stringBuilder3.Append("</Or>");
				}
			}
			stringBuilder3.Append("</And>");
			text = stringBuilder3.ToString();
			num += text.Length;
		}
		StringBuilder stringBuilder4 = new StringBuilder(num);
		stringBuilder4.Append("<OrderBy Override=\"TRUE\"/><Where>");
		if (text2 != null && text != null)
		{
			stringBuilder4.Append("<Or><Or>");
			stringBuilder4.Append(text3);
			stringBuilder4.Append(text2);
			stringBuilder4.Append("</Or>");
			stringBuilder4.Append(text);
			stringBuilder4.Append("</Or></Where>");
		}
		else if (text2 != null || text != null)
		{
			stringBuilder4.Append("<Or>");
			stringBuilder4.Append(text3);
			if (text2 != null)
			{
				stringBuilder4.Append(text2);
			}
			else
			{
				stringBuilder4.Append(text);
			}
			stringBuilder4.Append("</Or></Where>");
		}
		else
		{
			stringBuilder4.Append(text3);
			stringBuilder4.Append("</Where>");
		}
		return stringBuilder4.ToString();
	}

	private static string ExtractHeaderFromThreadIndex(string threadIndex)
	{
		string result = null;
		if (threadIndex != null && threadIndex.Length >= 46)
		{
			result = threadIndex.Substring(0, 46);
		}
		return result;
	}

	private static string IncrementHexString(string hexString)
	{
		if (hexString == null || !SPUtility.StsStartsWith(hexString, "0x"))
		{
			throw new ArgumentException();
		}
		char[] array = hexString.ToLowerInvariant().ToCharArray();
		int num = hexString.Length - 1;
		while (num > 1)
		{
			if (('0' <= array[num] && array[num] < '9') || ('a' <= array[num] && array[num] < 'f'))
			{
				array[num] += '\u0001';
				break;
			}
			if (array[num] == '9')
			{
				array[num] = 'a';
				break;
			}
			if (array[num] == 'f')
			{
				array[num] = '0';
				if (num <= 2)
				{
					throw new OverflowException();
				}
				num--;
				continue;
			}
			throw new ArgumentException();
		}
		return new string(array);
	}

	private static string ConvertToUpperCaseHex(string hexString)
	{
		if (hexString == null)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder(hexString.Length);
		for (int i = 0; i < hexString.Length; i++)
		{
			char c = hexString[i];
			if ('a' <= c && c <= 'f')
			{
				stringBuilder.Append(c.ToString(CultureInfo.InvariantCulture).ToUpper(CultureInfo.InvariantCulture));
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	public static string CleanMessageId(string messageId)
	{
		if (messageId == null)
		{
			return null;
		}
		Regex regex = new Regex("[\\s]+");
		string messageIds = regex.Split(messageId.Trim(), 1)[0];
		return CleanMessageIds(messageIds);
	}

	private static string CleanMessageIds(string messageIds)
	{
		if (messageIds == null)
		{
			return null;
		}
		return Regex.Replace(messageIds, "[\\]\\[\\)\\(:;,\\\\\"]", "");
	}

	private static string NormalizeSubject(string subject)
	{
		if (string.IsNullOrEmpty(subject))
		{
			return string.Empty;
		}
		return Regex.Replace(subject, "^([^ 0-9:]{1,3}[:][ ]+)*", string.Empty);
	}

	private static string GetNormalizedSubject(SPEmailMessage msg)
	{
		string header = SPEmailHandler.GetHeader(msg, "subject", truncate: true, htmlEncode: false);
		return NormalizeSubject(header);
	}

	private static string CompressWhiteSpaceAndTrim(string value)
	{
		if (value == null)
		{
			return null;
		}
		return Regex.Replace(value, "[\\s]+", " ").Trim();
	}

	internal static string GetTrimmedBody(string body)
	{
		string result = null;
		int num = QuotedTextDetector.IndexOfQuotedText(body);
		Match match = EmailRegularExpressions.HeaderPine.Match(body);
		if (num > 0 || match.Success)
		{
			int num2 = body.Length - 1;
			if (num > 0)
			{
				num2 = num;
			}
			if (match.Success)
			{
				num2 = Math.Min(num2, match.Index);
			}
			result = body.Substring(0, num2) + "</div></div>";
		}
		return result;
	}

	private void SetNonThreadingFields(SPEmailMessage message, SPListItem item, ProcessingOptions options, SPBasePermissions actualPerms)
	{
		if (!string.IsNullOrEmpty((string)item["ThreadTopic"]))
		{
			item[SPBuiltInFieldId.Title] = item["ThreadTopic"];
		}
		else
		{
			SPEmailHandler.SetHeaderField(message, "subject", item, SPBuiltInFieldId.Title, truncate: true, htmlEncode: false);
			item[SPBuiltInFieldId.Title] = NormalizeSubject((string)item[SPBuiltInFieldId.Title]);
		}
		SPEmailHandler.SetStandardHeaderFields(message, item);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		try
		{
			string body = (string)(item["Body"] = message.GetHtmlBodyAndInlineImageCids(dictionary));
			item["TrimmedBody"] = GetTrimmedBody(body);
		}
		catch (ArgumentException)
		{
		}
		if (options.SaveOriginal)
		{
			SPEmailHandler.SaveOriginalMessageAsAttachment(message, item);
		}
		SPEmailHandler.ProcessAttachmentsAndUpdateItem(message, item, dictionary, 0 == (actualPerms & SPBasePermissions.AddAndCustomizePages));
		try
		{
			if (dictionary != null && dictionary.Count > 0)
			{
				item = item.ParentList.GetItemById(item.ID);
				item["TrimmedBody"] = GetTrimmedBody((string)item["Body"]);
				item.SystemUpdate();
			}
		}
		catch (ArgumentException)
		{
		}
	}
}
