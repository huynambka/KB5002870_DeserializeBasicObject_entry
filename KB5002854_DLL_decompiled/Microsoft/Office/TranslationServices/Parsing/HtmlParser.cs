using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Web;

namespace Microsoft.Office.TranslationServices.Parsing;

internal sealed class HtmlParser : IDocumentParser
{
	private struct Range
	{
		public int ich;

		public int ichEnd;

		public int iParagraph;
	}

	private class TagStack
	{
		private struct TagEntry
		{
			public int tag;

			public int tagCacheId;

			public CultureInfo language;
		}

		private List<TagEntry> m_tags = new List<TagEntry>(15);

		private CultureInfo m_currentLanguage = CultureInfo.InvariantCulture;

		private int m_ignoredLevel = 0;

		private int m_ignoredSpanLevel = 0;

		public void Push(int tag, int tagCacheId, string lang, [MarshalAs(UnmanagedType.U1)] bool ignoredSpanTag)
		{
			TagEntry item = new TagEntry
			{
				tag = tag,
				tagCacheId = tagCacheId
			};
			if (lang == null)
			{
				item.language = null;
			}
			else if (lang.Length == 0)
			{
				item.language = CultureInfo.InvariantCulture;
			}
			else
			{
				try
				{
					item.language = CultureInfo.GetCultureInfo(lang);
				}
				catch (ArgumentException)
				{
					item.language = null;
				}
			}
			CultureInfo language = item.language;
			if (language != null)
			{
				m_currentLanguage = language;
			}
			if (HtmlElementParser.IsIgnoredTag(tag))
			{
				m_ignoredLevel++;
			}
			if (ignoredSpanTag)
			{
				m_ignoredSpanLevel++;
			}
			m_tags.Add(item);
		}

		public int Pop(int tag)
		{
			int num = m_tags.Count - 1;
			if (num >= 0)
			{
				do
				{
					TagEntry tagEntry = m_tags[num];
					if (tagEntry.tag != tag)
					{
						num += -1;
						continue;
					}
					m_tags.RemoveAt(num);
					if (tagEntry.language != null)
					{
						m_currentLanguage = CultureInfo.InvariantCulture;
						int num2 = num - 1;
						if (num2 >= 0)
						{
							do
							{
								if (m_tags[num2].language == null)
								{
									num2 += -1;
									continue;
								}
								m_currentLanguage = m_tags[num2].language;
								break;
							}
							while (num2 >= 0);
						}
					}
					if (HtmlElementParser.IsIgnoredTag(tag))
					{
						m_ignoredLevel--;
					}
					if (m_ignoredSpanLevel > 0 && HtmlElementParser.IsSpanTag(tag))
					{
						m_ignoredSpanLevel--;
					}
					return tagEntry.tagCacheId;
				}
				while (num >= 0);
			}
			return -1;
		}

		public CultureInfo GetCurrentLanguage()
		{
			CultureInfo currentLanguage = m_currentLanguage;
			return (currentLanguage != CultureInfo.InvariantCulture) ? currentLanguage : null;
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public bool InIgnoredSection()
		{
			int num = ((m_ignoredLevel > 0 || m_ignoredSpanLevel > 0) ? 1 : 0);
			return (byte)num != 0;
		}
	}

	private class TagCache
	{
		private struct TagEntry
		{
			public string tag;

			public string closeTag;

			public List<Range> translatedRanges;
		}

		private Dictionary<string, int> m_tagToId = new Dictionary<string, int>(20);

		private List<TagEntry> m_idToTag = new List<TagEntry>(20);

		private int m_maxId = 0;

		private IList<DocumentParagraph> m_translatedParagraphs;

		public unsafe int GetTagId(string tag, List<Range> translatedRanges, bool* addedNew)
		{
			*addedNew = false;
			if (!m_tagToId.TryGetValue(tag, out var value))
			{
				int maxId = m_maxId;
				value = maxId;
				m_maxId = maxId + 1;
				m_tagToId[tag] = value;
				TagEntry item = new TagEntry
				{
					tag = tag,
					closeTag = GetCloseTag(tag),
					translatedRanges = translatedRanges
				};
				m_idToTag.Add(item);
				*addedNew = true;
			}
			return value;
		}

		public void WriteTag(int id, TextWriter writer)
		{
			TagEntry tagEntry = m_idToTag[id];
			WriteTranslatedTag(m_idToTag[id].tag, tagEntry.translatedRanges, writer);
		}

		public void WriteCloseTag(int id, TextWriter writer)
		{
			writer.Write(m_idToTag[id].closeTag);
		}

		public void SetTranslatedParagraphs(IList<DocumentParagraph> paragraphs)
		{
			m_translatedParagraphs = paragraphs;
		}

		private static string GetCloseTag(string tag)
		{
			int num = 0;
			while (true)
			{
				char c = tag[num];
				if (((uint)c >= 97u && (uint)c <= 122u) || ((uint)c >= 65u && (uint)c <= 90u))
				{
					break;
				}
				num++;
			}
			int num2 = num + 1;
			while (true)
			{
				char c2 = tag[num2];
				if (((uint)c2 < 97u || (uint)c2 > 122u) && (uint)(ushort)(c2 + 65471) > 25u)
				{
					break;
				}
				num2++;
			}
			return "</" + tag.Substring(num, num2 - num) + ">";
		}

		private void WriteTranslatedTag(string tag, List<Range> translatedRanges, TextWriter writer)
		{
			_ = new object[0];
			if (translatedRanges == null)
			{
				writer.Write(tag);
				return;
			}
			int num = 0;
			if (0 > translatedRanges.Count)
			{
				return;
			}
			do
			{
				int num2 = ((num != 0) ? translatedRanges[num - 1].ichEnd : 0);
				int num3 = ((num != translatedRanges.Count) ? translatedRanges[num].ich : tag.Length);
				if (num3 > num2)
				{
					writer.Write(tag.Substring(num2, num3 - num2));
				}
				if (num < translatedRanges.Count)
				{
					Range range = translatedRanges[num];
					WriteTranslatedAttributeValue(m_translatedParagraphs[range.iParagraph].Runs, writer);
				}
				num++;
			}
			while (num <= translatedRanges.Count);
		}
	}

	private class StyleCache
	{
		private SortedDictionary<int, int> m_currentTagCounts = new SortedDictionary<int, int>();

		private Dictionary<string, int> m_tagsToStyle = new Dictionary<string, int>(40);

		private List<int[]> m_styleToTags = new List<int[]>(40);

		private int m_curStyle = 0;

		private int m_maxStyle = 1;

		public int GetCurrentStyle()
		{
			return m_curStyle;
		}

		public int GetStyleCount()
		{
			return m_maxStyle - 1;
		}

		public int[] GetTagsForStyle(int style)
		{
			if (style == 0)
			{
				return null;
			}
			try
			{
				return m_styleToTags[style - 1];
			}
			catch (ArgumentOutOfRangeException)
			{
				return null;
			}
		}

		public void AddTag(int tag, int tagId)
		{
			if (!HtmlElementParser.IsRemovedTextLevelTag(tag))
			{
				int num = (m_currentTagCounts.TryGetValue(tagId, out num) ? num : 0);
				m_currentTagCounts[tagId] = num + 1;
				if (num == 0)
				{
					UpdateCurrentStyle();
				}
			}
		}

		public void RemoveTag(int tag, int tagId)
		{
			if (!HtmlElementParser.IsRemovedTextLevelTag(tag))
			{
				if (!m_currentTagCounts.TryGetValue(tagId, out var value))
				{
					_ = new object[0];
				}
				else if (value == 1)
				{
					m_currentTagCounts.Remove(tagId);
					UpdateCurrentStyle();
				}
				else
				{
					m_currentTagCounts[tagId] = value - 1;
				}
			}
		}

		private void UpdateCurrentStyle()
		{
			if (m_currentTagCounts.Count == 0)
			{
				m_curStyle = 0;
				return;
			}
			StringBuilder stringBuilder = new StringBuilder(m_currentTagCounts.Count * 3);
			bool flag = true;
			SortedDictionary<int, int>.KeyCollection.Enumerator enumerator = m_currentTagCounts.Keys.GetEnumerator();
			if (enumerator.MoveNext())
			{
				do
				{
					int current = enumerator.Current;
					if (flag)
					{
						flag = false;
					}
					else
					{
						stringBuilder.Append(124);
					}
					stringBuilder.Append(current);
				}
				while (enumerator.MoveNext());
			}
			string key = stringBuilder.ToString();
			if (!m_tagsToStyle.TryGetValue(key, out m_curStyle))
			{
				m_maxStyle = (m_curStyle = m_maxStyle) + 1;
				m_tagsToStyle[key] = m_curStyle;
				int[] array = new int[m_currentTagCounts.Count];
				m_currentTagCounts.Keys.CopyTo(array, 0);
				m_styleToTags.Add(array);
			}
		}
	}

	private class ParagraphInfo
	{
		private struct RunEntry
		{
			public int ich;

			public int style;

			public CultureInfo language;
		}

		private StringBuilder m_text = new StringBuilder(2000);

		private List<RunEntry> m_runs = new List<RunEntry>(10);

		private List<Range> m_tagRanges = new List<Range>(10);

		private Range m_range;

		private bool m_hasContent = false;

		public ParagraphInfo()
		{
			m_range.ich = -1;
		}

		public void AddText(string text, int style, CultureInfo language)
		{
			int num = 0;
			int length = text.Length;
			if (!m_hasContent)
			{
				if (0 < length)
				{
					while (char.IsWhiteSpace(text[num]) && text[num] != '\u00a0')
					{
						num++;
						if (num >= length)
						{
							break;
						}
					}
				}
				if (num == length)
				{
					return;
				}
				m_hasContent = true;
				if (text[num] == '\u00a0')
				{
					int num2 = num + 1;
					if (num2 < length)
					{
						while (char.IsWhiteSpace(text[num2]))
						{
							num2++;
							if (num2 >= length)
							{
								break;
							}
						}
					}
					if (num2 == length)
					{
						m_hasContent = false;
					}
				}
			}
			if (m_runs.Count == 0 || m_runs[m_runs.Count - 1].style != style || m_runs[m_runs.Count - 1].language != language)
			{
				RunEntry item = new RunEntry
				{
					ich = m_text.Length,
					style = style,
					language = language
				};
				m_runs.Add(item);
			}
			m_text.Append(text, num, length - num);
		}

		public void AddRange(int startPosition, int endPosition)
		{
			if (m_range.ich == -1)
			{
				m_range.ich = startPosition;
			}
			m_range.ichEnd = endPosition;
		}

		public void AddTagRange(int startPosition, int endPosition)
		{
			Range item = new Range
			{
				ich = startPosition,
				ichEnd = endPosition,
				iParagraph = -1
			};
			m_tagRanges.Add(item);
		}

		public List<Range> GetTagRanges()
		{
			return m_tagRanges;
		}

		public Range GetRange(string content, int iParagraph)
		{
			m_range.iParagraph = iParagraph;
			if (char.IsWhiteSpace(content[m_range.ich]))
			{
				int num;
				do
				{
					num = m_range.ich + 1;
					m_range.ich = num;
				}
				while (char.IsWhiteSpace(content[num]));
			}
			if (char.IsWhiteSpace(content[m_range.ichEnd - 1]))
			{
				int num2;
				do
				{
					num2 = m_range.ichEnd - 1;
					m_range.ichEnd = num2;
				}
				while (char.IsWhiteSpace(content[num2 - 1]));
			}
			_ = new object[0];
			return m_range;
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public bool HasContent()
		{
			return m_hasContent;
		}

		public DocumentParagraph CreateDocumentParagraph()
		{
			_ = new object[0];
			int num = m_text.Length;
			int num2 = num - 1;
			if (char.IsWhiteSpace(m_text[num2]))
			{
				int num3 = num2;
				while (m_text[num3] != '\u00a0')
				{
					num += -1;
					num3 += -1;
					if (!char.IsWhiteSpace(m_text[num3]))
					{
						break;
					}
				}
			}
			List<DocumentRun> list = new List<DocumentRun>(m_runs.Count);
			int num4 = 0;
			if (0 < m_runs.Count)
			{
				do
				{
					int ich = m_runs[num4].ich;
					if (ich >= num)
					{
						break;
					}
					int num5 = ((num4 + 1 >= m_runs.Count) ? num : m_runs[num4 + 1].ich);
					int num6 = num5;
					num6 = ((num5 > num) ? num : num6);
					if (ich != num6)
					{
						if (num4 > 0 && num4 < m_runs.Count - 1)
						{
							int num7 = ich;
							if (ich < num6)
							{
								while (char.IsWhiteSpace(m_text[num7]))
								{
									num7++;
									if (num7 >= num6)
									{
										break;
									}
								}
							}
							if (num7 == num6)
							{
								DocumentRun value = list[list.Count - 1];
								value.Text += m_text.ToString(ich, num6 - ich);
								list[list.Count - 1] = value;
								goto IL_01cd;
							}
						}
						list.Add(new DocumentRun
						{
							Text = m_text.ToString(ich, num6 - ich),
							Style = m_runs[num4].style,
							Language = m_runs[num4].language
						});
					}
					goto IL_01cd;
					IL_01cd:
					num4++;
				}
				while (num4 < m_runs.Count);
			}
			return new DocumentParagraph
			{
				Runs = list,
				Annotations = null
			};
		}

		public void Clear()
		{
			m_text.Clear();
			m_runs.Clear();
			m_tagRanges.Clear();
			m_range.ich = -1;
			m_hasContent = false;
		}
	}

	private class ParagraphWriter
	{
		private TextWriter m_writer;

		private TagCache m_tagCache;

		private StyleCache m_styleCache;

		private Stack<int> m_currentTags;

		private List<int> m_tagsToAdd;

		private List<int> m_tagsToRemove;

		private bool m_isWikiPage;

		public ParagraphWriter(TextWriter writer, TagCache tagCache, StyleCache styleCache, [MarshalAs(UnmanagedType.U1)] bool isWikiPage)
		{
			m_writer = writer;
			m_tagCache = tagCache;
			m_styleCache = styleCache;
			m_currentTags = new Stack<int>(10);
			m_tagsToAdd = new List<int>(10);
			m_tagsToRemove = new List<int>(10);
			m_isWikiPage = isWikiPage;
			base._002Ector();
		}

		public void WriteParagraph(IList<DocumentRun> runs)
		{
			int count = runs.Count;
			int[] runTags = null;
			int num = 0;
			_ = m_currentTags.Count;
			_ = new object[0];
			int num2 = 0;
			if (0 < count)
			{
				do
				{
					int style = runs[num2].Style;
					m_tagsToAdd.Clear();
					m_tagsToRemove.Clear();
					if (num != style)
					{
						int[] tagsForStyle = m_styleCache.GetTagsForStyle(style);
						CompareTags(runTags, tagsForStyle);
						runTags = tagsForStyle;
						num = style;
					}
					WriteCloseTags();
					SortOpenTags(runs, num2);
					int num3 = m_tagsToAdd.Count - 1;
					if (num3 >= 0)
					{
						do
						{
							int num4 = m_tagsToAdd[num3];
							m_tagCache.WriteTag(num4, m_writer);
							m_currentTags.Push(num4);
							num3 += -1;
						}
						while (num3 >= 0);
					}
					string text = runs[num2].Text;
					if (m_isWikiPage)
					{
						text = text.Replace("[[", "\\[[").Replace("]]", "\\]]");
					}
					HttpUtility.HtmlEncode(text, m_writer);
					num2++;
				}
				while (num2 < count);
			}
			if (m_currentTags.Count > 0)
			{
				do
				{
					WriteCloseTag();
				}
				while (m_currentTags.Count > 0);
			}
		}

		private void CompareTags(int[] runTags1, int[] runTags2)
		{
			if (runTags1 == null)
			{
				if (runTags2 == null)
				{
					return;
				}
				int num = 0;
				if (0 < (nint)runTags2.LongLength)
				{
					do
					{
						m_tagsToAdd.Add(runTags2[num]);
						num++;
					}
					while (num < (nint)runTags2.LongLength);
				}
				return;
			}
			if (runTags2 == null)
			{
				int num2 = 0;
				if (0 < (nint)runTags1.LongLength)
				{
					do
					{
						m_tagsToRemove.Add(runTags1[num2]);
						num2++;
					}
					while (num2 < (nint)runTags1.LongLength);
				}
				return;
			}
			int num3 = 0;
			int num4 = 0;
			int num5 = runTags1.Length;
			int num6 = runTags2.Length;
			while (true)
			{
				if (num3 >= num5)
				{
					if (num4 >= num6)
					{
						break;
					}
				}
				else
				{
					long num7 = num4;
					long num8 = num6;
					while (num7 == num8 || runTags1[num3] < runTags2[num4])
					{
						int item = runTags1[num3];
						num3++;
						m_tagsToRemove.Add(item);
						if (num3 >= num5)
						{
							break;
						}
					}
				}
				if (num4 < num6)
				{
					long num9 = num3;
					long num10 = num5;
					while (num9 == num10 || runTags2[num4] < runTags1[num3])
					{
						int item2 = runTags2[num4];
						num4++;
						m_tagsToAdd.Add(item2);
						if (num4 >= num6)
						{
							break;
						}
					}
				}
				if (num3 >= num5)
				{
					continue;
				}
				while (num4 < num6 && runTags1[num3] == runTags2[num4])
				{
					num3++;
					num4++;
					if (num3 >= num5)
					{
						break;
					}
				}
			}
		}

		private void WriteCloseTags()
		{
			int num = 0;
			if (0 >= m_tagsToRemove.Count)
			{
				return;
			}
			do
			{
				int item = WriteCloseTag();
				if (m_tagsToRemove.BinarySearch(item) >= 0)
				{
					num++;
				}
				else
				{
					m_tagsToAdd.Add(item);
				}
			}
			while (num < m_tagsToRemove.Count);
		}

		private int WriteCloseTag()
		{
			_ = m_currentTags.Count;
			_ = new object[0];
			int num = m_currentTags.Pop();
			m_tagCache.WriteCloseTag(num, m_writer);
			return num;
		}

		private void SortOpenTags(IList<DocumentRun> runs, int irun)
		{
			int count = m_tagsToAdd.Count;
			if (count <= 1)
			{
				return;
			}
			int count2 = runs.Count;
			int num = count2 - irun - 1;
			if (num > 200 || count > 200 || num * count > 200)
			{
				return;
			}
			int num2 = 0;
			irun++;
			if (irun >= count2)
			{
				return;
			}
			do
			{
				DocumentRun documentRun = runs[irun];
				int[] tagsForStyle = m_styleCache.GetTagsForStyle(documentRun.Style);
				if (tagsForStyle == null)
				{
					break;
				}
				int num3 = num2;
				if (num2 < count)
				{
					do
					{
						int value = m_tagsToAdd[num3];
						if (Array.BinarySearch(tagsForStyle, value) < 0)
						{
							if (num3 > num2)
							{
								int value2 = m_tagsToAdd[num2];
								m_tagsToAdd[num2] = m_tagsToAdd[num3];
								m_tagsToAdd[num3] = value2;
							}
							num2++;
							if (num2 + 1 == count)
							{
								return;
							}
						}
						num3++;
					}
					while (num3 < count);
				}
				irun++;
			}
			while (irun < count2);
		}
	}

	private Encoding m_encoding;

	private List<Range> m_paragraphRanges;

	private List<Range> m_deletedRanges;

	private string m_originalContent;

	private TagCache m_tagCache;

	private StyleCache m_styleCache;

	private bool m_foundDocumentLevelTag;

	private bool m_isWikiPage;

	public virtual IEnumerable<string> SupportedFileExtensions => new string[5] { "html", "htm", "aspx", "xhtml", "xhtm" };

	public virtual string DisplayName => ParserResourceHelper.GetString("HtmlParserName");

	public ParsedDocument ParseDocument(string inputFile)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		object[] array = null;
		ParsedDocument parsedDocument = null;
		Exception ex = null;
		StreamReader streamReader = new StreamReader(inputFile, detectEncodingFromByteOrderMarks: true);
		try
		{
			Log.TraceTag(33650074u, Log.Level.Info, "HTML parser: Extracting file to string");
			text = streamReader.ReadToEnd();
			Log.TraceTag(data: new object[1] { text }, tag: 33650075u, level: Log.Level.Info, formatString: "HTML parser: Contents of string to parse: {0}");
			parsedDocument = ParseDocumentString(text);
			if ((m_encoding = streamReader.CurrentEncoding) is ASCIIEncoding)
			{
				m_encoding = Encoding.UTF8;
			}
			if (inputFile.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
			{
				m_isWikiPage = true;
			}
			return parsedDocument;
		}
		catch (Exception ex2)
		{
			Log.TraceTag(data: new object[1] { ex2 }, tag: 33650076u, level: Log.Level.Info, formatString: "HTML parser: Error encountered: {0}");
			throw ex2;
		}
		finally
		{
			streamReader.Close();
		}
	}

	public void ConstructDocument(string outputFile, ParsedDocument document, CultureInfo language)
	{
		StreamWriter streamWriter = new StreamWriter(outputFile, append: false, m_encoding);
		try
		{
			streamWriter.Write(ConstructDocumentString(document, language));
		}
		finally
		{
			streamWriter.Close();
		}
	}

	public unsafe ParsedDocument ParseDocumentString(string content)
	{
		//Discarded unreachable code: IL_0492
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		List<Range> list = null;
		Log.TraceTag(data: new object[1] { content.Length }, tag: 836750u, level: Log.Level.Info, formatString: "HTML parser: Parsing doc of length {0}");
		_ = new object[0];
		HtmlElementParser htmlElementParser = new HtmlElementParser(content);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out HtmlElementParserHolder htmlElementParserHolder);
		global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003ATranslationServices_003A_003AParsing_003A_003AHtmlElementParser_0020_005E_003E_002E_007Bctor_007D((gcroot_003CMicrosoft_003A_003AOffice_003A_003ATranslationServices_003A_003AParsing_003A_003AHtmlElementParser_0020_005E_003E*)(&htmlElementParserHolder));
		try
		{
			global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003ATranslationServices_003A_003AParsing_003A_003AHtmlElementParser_0020_005E_003E_002E_003D((gcroot_003CMicrosoft_003A_003AOffice_003A_003ATranslationServices_003A_003AParsing_003A_003AHtmlElementParser_0020_005E_003E*)(&htmlElementParserHolder), htmlElementParser);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CMicrosoft_003A_003AOffice_003A_003ATranslationServices_003A_003AParsing_003A_003AHtmlElementParser_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AOffice_003A_003ATranslationServices_003A_003AParsing_003A_003AHtmlElementParser_0020_005E_003E_002E_007Bdtor_007D), &htmlElementParserHolder);
			throw;
		}
		ParsedDocument parsedDocument;
		try
		{
			parsedDocument = new ParsedDocument();
			TagStack tagStack = new TagStack();
			ParagraphInfo paragraphInfo = new ParagraphInfo();
			m_paragraphRanges = new List<Range>(50);
			m_deletedRanges = new List<Range>(30);
			m_originalContent = content;
			m_tagCache = new TagCache();
			m_styleCache = new StyleCache();
			m_foundDocumentLevelTag = false;
			m_isWikiPage = false;
			parsedDocument.Paragraphs = new List<DocumentParagraph>(10);
			if (!htmlElementParser.Parse())
			{
				Log.TraceTag(data: new object[1] { content }, tag: 33650081u, level: Log.Level.Error, formatString: "HTML parser::There was error in parsing the content: {0}");
				throw new InvalidOperationException("Invalid HTML");
			}
			int elementCount = htmlElementParser.GetElementCount();
			Log.TraceTag(data: new object[1] { elementCount }, tag: 33650082u, level: Log.Level.Info, formatString: "HTML parser::ParseDocumentString: Found {0} elements");
			int num = 0;
			if (0 <= elementCount)
			{
				do
				{
					if (num < elementCount)
					{
						htmlElementParser.GetElement(num, parseAttributes: true);
					}
					if (num == 0)
					{
						Log.TraceTag(0u, Log.Level.Info, "HTML parser::ParseDocumentString: GetElement completed for first run");
					}
					if (num == elementCount)
					{
						Log.TraceTag(0u, Log.Level.Info, "HTML parser::ParseDocumentString: last iteration");
						goto IL_039f;
					}
					HtmlElementParser.ElementType type = htmlElementParser.Type;
					if (type == HtmlElementParser.ElementType.Text)
					{
						Log.TraceTag(0u, Log.Level.Info, "HTML parser::ParseDocumentString: TextElement");
						if (!tagStack.InIgnoredSection())
						{
							paragraphInfo.AddText(htmlElementParser.Text, m_styleCache.GetCurrentStyle(), tagStack.GetCurrentLanguage());
						}
					}
					else
					{
						bool flag2;
						if (type == HtmlElementParser.ElementType.HtmlOpenTag)
						{
							Log.TraceTag(data: new object[1] { htmlElementParser.Tag }, tag: 0u, level: Log.Level.Info, formatString: "HTML parser::ParseDocumentString: Open Tag: {0}");
							int num2 = -1;
							List<string> list2 = null;
							bool flag = false;
							bool ignoredSpanTag = false;
							flag2 = IsOpenTagParagraphBreak(htmlElementParser, num, &ignoredSpanTag);
							if (!flag2)
							{
								text = null;
								list = null;
								Log.TraceTag(0u, Log.Level.Info, "HTML parser::ParseDocumentString: Open Tag !paragraphBreak");
								list2 = ProcessAttributesForTextLevelTag(htmlElementParser, parsedDocument.Paragraphs.Count, ref text, ref list);
								num2 = m_tagCache.GetTagId(text, list, &flag);
								m_styleCache.AddTag(htmlElementParser.Tag, num2);
								paragraphInfo.AddTagRange(htmlElementParser.StartPosition, htmlElementParser.EndPosition);
							}
							tagStack.Push(htmlElementParser.Tag, num2, htmlElementParser.Lang, ignoredSpanTag);
							Log.TraceTag(0u, Log.Level.Info, "HTML parser::ParseDocumentString: Open Tag Processing");
							if (flag2)
							{
								ProcessAttributesForParagraphBreakingTag(htmlElementParser, parsedDocument.Paragraphs, tagStack);
							}
							if (list2 != null && flag)
							{
								List<string>.Enumerator enumerator = list2.GetEnumerator();
								if (enumerator.MoveNext())
								{
									do
									{
										string current = enumerator.Current;
										AddTranslation(current, parsedDocument.Paragraphs, tagStack);
									}
									while (enumerator.MoveNext());
								}
							}
							Log.TraceTag(0u, Log.Level.Info, "HTML parser::ParseDocumentString: Open Tag CheckForDocumentLevelTag");
							CheckForDocumentLevelTag(htmlElementParser);
						}
						else
						{
							if (type == HtmlElementParser.ElementType.HtmlCloseTag)
							{
								Log.TraceTag(data: new object[1] { htmlElementParser.Tag }, tag: 0u, level: Log.Level.Info, formatString: "HTML parser::ParseDocumentString: Close Tag: {0}");
								int num3 = tagStack.Pop(htmlElementParser.Tag);
								if (num3 == -1)
								{
									goto IL_039f;
								}
								Log.TraceTag(0u, Log.Level.Info, "HTML parser::ParseDocumentString: Close Tag: tagId != -1");
								m_styleCache.RemoveTag(htmlElementParser.Tag, num3);
								paragraphInfo.AddTagRange(htmlElementParser.StartPosition, htmlElementParser.EndPosition);
								goto IL_0423;
							}
							Log.TraceTag(0u, Log.Level.Info, "HTML parser::ParseDocumentString: Other Element");
							flag2 = true;
						}
						if (flag2)
						{
							goto IL_039f;
						}
					}
					goto IL_0423;
					IL_0423:
					paragraphInfo.AddRange(htmlElementParser.StartPosition, htmlElementParser.EndPosition);
					goto IL_0435;
					IL_0435:
					Log.TraceTag(data: new object[1] { num }, tag: 0u, level: Log.Level.Info, formatString: "HTML parser::ParseDocumentString: Finished loop {0}");
					num++;
					continue;
					IL_039f:
					Log.TraceTag(0u, Log.Level.Info, "HTML parser::ParseDocumentString: Paragraph break");
					if (paragraphInfo.HasContent())
					{
						Log.TraceTag(0u, Log.Level.Info, "HTML parser::ParseDocumentString: paragraph has content");
						Range range = paragraphInfo.GetRange(content, parsedDocument.Paragraphs.Count);
						m_paragraphRanges.Add(range);
						DocumentParagraph item = paragraphInfo.CreateDocumentParagraph();
						parsedDocument.Paragraphs.Add(item);
					}
					else
					{
						RemoveTextLevelTags(paragraphInfo.GetTagRanges());
					}
					Log.TraceTag(0u, Log.Level.Info, "HTML parser::ParseDocumentString: Paragraph clear");
					paragraphInfo.Clear();
					goto IL_0435;
				}
				while (num <= elementCount);
			}
			Log.TraceTag(33650083u, Log.Level.Info, "HTML parser::ParseDocumentString: Finished constructing document");
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<HtmlElementParserHolder*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002ETranslationServices_002EParsing_002EHtmlElementParserHolder_002E_007Bdtor_007D), &htmlElementParserHolder);
			throw;
		}
		global::_003CModule_003E.Microsoft_002EOffice_002ETranslationServices_002EParsing_002EHtmlElementParserHolder_002E_007Bdtor_007D(&htmlElementParserHolder);
		return parsedDocument;
	}

	public string ConstructDocumentString(ParsedDocument document, CultureInfo language)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Log.TraceTag(data: new object[1] { document.Paragraphs.Count }, tag: 836752u, level: Log.Level.Verbose, formatString: "HTML parser: Constructing HTML with {0} paragraphs");
		_ = new object[0];
		if (m_paragraphRanges != null)
		{
			string originalContent = m_originalContent;
			if (originalContent != null)
			{
				int length = originalContent.Length;
				int num = length / 2 + length;
				num = ((num < 0) ? length : num);
				StringBuilder stringBuilder = new StringBuilder(num);
				TextWriter writer = new StringWriter(stringBuilder);
				ParagraphWriter paragraphWriter = new ParagraphWriter(writer, m_tagCache, m_styleCache, m_isWikiPage);
				m_tagCache.SetTranslatedParagraphs(document.Paragraphs);
				int num2 = 0;
				if (!m_foundDocumentLevelTag && !m_isWikiPage)
				{
					stringBuilder.Append("<span");
					WriteLanguageAttributes(language, writer);
					stringBuilder.Append(">");
				}
				int num3 = 0;
				if (0 <= m_paragraphRanges.Count)
				{
					do
					{
						int num4 = ((num3 != 0) ? m_paragraphRanges[num3 - 1].ichEnd : 0);
						int num5 = ((num3 != m_paragraphRanges.Count) ? m_paragraphRanges[num3].ich : length);
						if (num2 < m_deletedRanges.Count)
						{
							while (m_deletedRanges[num2].ich < num5)
							{
								int ich = m_deletedRanges[num2].ich;
								if (ich > num4)
								{
									stringBuilder.Append(m_originalContent, num4, ich - num4);
								}
								int iParagraph = m_deletedRanges[num2].iParagraph;
								if (iParagraph > -1)
								{
									WriteTranslatedAttributeValue(document.Paragraphs[iParagraph].Runs, writer);
								}
								if (iParagraph == -2)
								{
									WriteLanguageAttributes(language, writer);
								}
								num4 = m_deletedRanges[num2].ichEnd;
								num2++;
								if (num2 >= m_deletedRanges.Count)
								{
									break;
								}
							}
						}
						object[] array = new object[2] { num4, num5 };
						if (num5 > num4)
						{
							stringBuilder.Append(m_originalContent, num4, num5 - num4);
						}
						if (num3 < m_paragraphRanges.Count)
						{
							Range range = m_paragraphRanges[num3];
							paragraphWriter.WriteParagraph(document.Paragraphs[range.iParagraph].Runs);
						}
						num3++;
					}
					while (num3 <= m_paragraphRanges.Count);
				}
				if (!m_foundDocumentLevelTag && !m_isWikiPage)
				{
					stringBuilder.Append("</span>");
				}
				return stringBuilder.ToString();
			}
		}
		throw new InvalidOperationException("m_paragraphRanges and/or m_originalContent undefined. ParseDocument should be called before ConstructDocument");
	}

	private static void WriteTranslatedAttributeValue(IList<DocumentRun> runs, TextWriter writer)
	{
		writer.Write('"');
		foreach (DocumentRun run in runs)
		{
			HttpUtility.HtmlAttributeEncode(run.Text, writer);
		}
		writer.Write('"');
	}

	private static void WriteLanguageAttributes(CultureInfo language, TextWriter writer)
	{
		writer.Write(" lang=\"");
		writer.Write(language.Name);
		writer.Write('"');
		if (language.TextInfo.IsRightToLeft)
		{
			writer.Write(" dir=\"rtl\"");
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private unsafe bool IsOpenTagParagraphBreak(HtmlElementParser parser, int iElement, bool* pfIgnoredSpanTag)
	{
		int tag = parser.Tag;
		if (!HtmlElementParser.IsTextLevelTag(tag))
		{
			return true;
		}
		if (parser.EndPosition == parser.StartPosition)
		{
			return true;
		}
		if (HtmlElementParser.IsSpanTag(tag) && IsIgnoredSpanTag(parser))
		{
			*pfIgnoredSpanTag = true;
			return true;
		}
		if (m_styleCache.GetStyleCount() > 2000)
		{
			return true;
		}
		if (!HtmlElementParser.IsHybridTag(tag))
		{
			return false;
		}
		int elementCount = parser.GetElementCount();
		int num = 1;
		bool flag = false;
		int num2 = 0;
		int num3 = iElement + 1;
		if (num3 < elementCount)
		{
			while (num > 0 && !flag)
			{
				parser.GetElement(num3, parseAttributes: false);
				int num4;
				switch (parser.Type)
				{
				case HtmlElementParser.ElementType.HtmlOpenTag:
				{
					num2++;
					int num5 = ((!HtmlElementParser.IsTextLevelTag(parser.Tag) || num2 == 10) ? 1 : 0);
					flag = (byte)num5 != 0;
					if (parser.Tag == tag)
					{
						num++;
					}
					goto IL_00e4;
				}
				case HtmlElementParser.ElementType.HtmlCloseTag:
					if (parser.Tag == tag)
					{
						num += -1;
					}
					goto IL_00e4;
				default:
					num4 = (flag ? 1 : 0);
					break;
				case HtmlElementParser.ElementType.Other:
					num4 = 1;
					break;
				}
				flag = (byte)num4 != 0;
				goto IL_00e4;
				IL_00e4:
				num3++;
				if (num3 >= elementCount)
				{
					break;
				}
			}
		}
		parser.GetElement(iElement, parseAttributes: false);
		return flag;
	}

	private void CheckForDocumentLevelTag(HtmlElementParser parser)
	{
		if (!m_foundDocumentLevelTag && HtmlElementParser.IsDocumentLevelTag(parser.Tag))
		{
			int endPosition = parser.EndPosition;
			if (endPosition != parser.StartPosition)
			{
				Range item = default(Range);
				item.ichEnd = (item.ich = endPosition - 1);
				item.iParagraph = -2;
				m_deletedRanges.Add(item);
				m_foundDocumentLevelTag = true;
			}
		}
	}

	private void ProcessAttributesForParagraphBreakingTag(HtmlElementParser parser, IList<DocumentParagraph> paragraphs, TagStack tagStack)
	{
		int num = 0;
		if (0 >= parser.GetAttributeCount())
		{
			return;
		}
		do
		{
			HtmlElementParser.Attribute attribute = parser.GetAttribute(num);
			Range item = default(Range);
			HtmlElementParser.AttributeName name = attribute.Name;
			if (name != HtmlElementParser.AttributeName.Id)
			{
				item.ichEnd = parser.StartPosition + attribute.EndPosition;
				if (HtmlElementParser.IsTranslatableAttribute(name))
				{
					string value = attribute.Value;
					if (value.Length == 0)
					{
						goto IL_00db;
					}
					item.ich = parser.StartPosition + attribute.ValueStartPosition;
					item.iParagraph = paragraphs.Count;
					AddTranslation(value, paragraphs, tagStack);
				}
				else
				{
					item.ich = parser.StartPosition + attribute.StartPosition;
					item.iParagraph = -1;
					int num2 = item.ich - 1;
					if (m_originalContent[num2] == ' ')
					{
						item.ich = num2;
					}
				}
				m_deletedRanges.Add(item);
			}
			goto IL_00db;
			IL_00db:
			num++;
		}
		while (num < parser.GetAttributeCount());
	}

	private List<string> ProcessAttributesForTextLevelTag(HtmlElementParser parser, int iParagraph, ref string tag, ref List<Range> translatedRanges)
	{
		List<string> list = null;
		int num = 0;
		translatedRanges = null;
		int startPosition = parser.StartPosition;
		tag = m_originalContent.Substring(startPosition, parser.EndPosition - startPosition);
		int num2 = 0;
		if (0 < parser.GetAttributeCount())
		{
			do
			{
				HtmlElementParser.Attribute attribute = parser.GetAttribute(num2);
				HtmlElementParser.AttributeName name = attribute.Name;
				if (HtmlElementParser.IsTranslatableAttribute(name))
				{
					string value = attribute.Value;
					if (value.Length != 0)
					{
						if (list == null)
						{
							list = new List<string>(3);
							translatedRanges = new List<Range>(3);
						}
						Range item = new Range
						{
							ich = attribute.ValueStartPosition - num,
							ichEnd = attribute.EndPosition - num,
							iParagraph = list.Count + iParagraph
						};
						list.Add(value);
						translatedRanges.Add(item);
					}
				}
				else if (name != HtmlElementParser.AttributeName.Id)
				{
					int startPosition2 = attribute.StartPosition;
					if (tag[startPosition2 - num - 1] == ' ')
					{
						attribute.StartPosition = startPosition2 - 1;
					}
					int startPosition3 = attribute.StartPosition;
					int num3 = attribute.EndPosition - startPosition3;
					tag = tag.Remove(startPosition3 - num, num3);
					num += num3;
				}
				num2++;
			}
			while (num2 < parser.GetAttributeCount());
		}
		return list;
	}

	private void AddTranslation(string value, IList<DocumentParagraph> paragraphs, TagStack tagStack)
	{
		DocumentRun item = new DocumentRun
		{
			Text = value,
			Style = 0,
			Language = tagStack.GetCurrentLanguage()
		};
		paragraphs.Add(new DocumentParagraph
		{
			Runs = { item },
			Annotations = null
		});
	}

	private void RemoveTextLevelTags(List<Range> tagRanges)
	{
		if (tagRanges.Count == 0)
		{
			return;
		}
		int num = m_deletedRanges.Count;
		if (num > 0)
		{
			do
			{
				Range range = tagRanges[0];
				Range range2 = m_deletedRanges[num - 1];
				if (range.ich > range2.ich)
				{
					break;
				}
				num--;
			}
			while (num > 0);
		}
		m_deletedRanges.InsertRange(num, tagRanges);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private bool IsIgnoredSpanTag(HtmlElementParser parser)
	{
		int num = 0;
		if (0 < parser.GetAttributeCount())
		{
			do
			{
				HtmlElementParser.Attribute attribute = parser.GetAttribute(num);
				if (attribute.Name != HtmlElementParser.AttributeName.Id)
				{
					num++;
					continue;
				}
				return string.Compare(attribute.Value, "layoutsData", StringComparison.OrdinalIgnoreCase) == 0;
			}
			while (num < parser.GetAttributeCount());
		}
		return false;
	}
}
