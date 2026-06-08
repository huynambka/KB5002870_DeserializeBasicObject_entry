using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Microsoft.Office.TranslationServices.Parsing;

internal sealed class PlainTextParser : IDocumentParser
{
	private struct ParagraphRange
	{
		public int ich;

		public int ichEnd;
	}

	private Encoding m_encoding;

	private List<ParagraphRange> m_ranges;

	private string m_originalContent;

	public virtual IEnumerable<string> SupportedFileExtensions => new string[1] { "txt" };

	public virtual string DisplayName => ParserResourceHelper.GetString("PlainTextParserName");

	public ParsedDocument ParseDocument(string inputFile)
	{
		StreamReader streamReader = new StreamReader(inputFile, detectEncodingFromByteOrderMarks: true);
		try
		{
			ParsedDocument result = ParseDocumentString(streamReader.ReadToEnd());
			if ((m_encoding = streamReader.CurrentEncoding) is ASCIIEncoding)
			{
				m_encoding = Encoding.UTF8;
			}
			return result;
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
			streamWriter.Write(ConstructDocumentString(document));
		}
		finally
		{
			streamWriter.Close();
		}
	}

	public ParsedDocument ParseDocumentString(string content)
	{
		ParsedDocument parsedDocument = new ParsedDocument();
		List<DocumentParagraph> list = new List<DocumentParagraph>(10);
		int num = 0;
		parsedDocument.Paragraphs = list;
		m_ranges = new List<ParagraphRange>(10);
		m_originalContent = content;
		if (0 < content.Length)
		{
			do
			{
				ParagraphRange item = default(ParagraphRange);
				int num2 = content.IndexOf('\n', num);
				if (num2 == -1)
				{
					num2 = content.Length;
				}
				item.ich = num;
				if (num < num2)
				{
					int ich;
					do
					{
						ich = item.ich;
					}
					while (char.IsWhiteSpace(content[ich]) && (item.ich = ich + 1) < num2);
				}
				item.ichEnd = num2;
				if (num2 > item.ich)
				{
					while (char.IsWhiteSpace(content[item.ichEnd - 1]) && --item.ichEnd > item.ich)
					{
					}
				}
				int ich2 = item.ich;
				int ichEnd = item.ichEnd;
				if (ich2 < ichEnd)
				{
					DocumentParagraph item2 = default(DocumentParagraph);
					DocumentRun item3 = new DocumentRun
					{
						Text = content.Substring(ich2, ichEnd - ich2),
						Style = 0,
						Language = null
					};
					(item2.Runs = new List<DocumentRun>(1)).Add(item3);
					item2.Annotations = null;
					list.Add(item2);
					m_ranges.Add(item);
				}
				num = num2 + 1;
			}
			while (num < content.Length);
		}
		return parsedDocument;
	}

	public string ConstructDocumentString(ParsedDocument document)
	{
		int length = m_originalContent.Length;
		int num = length / 2 + length;
		num = ((num < 0) ? length : num);
		StringBuilder stringBuilder = new StringBuilder(num);
		for (int i = 0; i <= m_ranges.Count; i++)
		{
			int num2 = ((i != 0) ? m_ranges[i - 1].ichEnd : 0);
			int num3 = ((i != m_ranges.Count) ? m_ranges[i].ich : length);
			if (num3 > num2)
			{
				stringBuilder.Append(m_originalContent, num2, num3 - num2);
			}
			if (i >= m_ranges.Count)
			{
				continue;
			}
			foreach (DocumentRun run in document.Paragraphs[i].Runs)
			{
				stringBuilder.Append(run.Text);
			}
		}
		return stringBuilder.ToString();
	}
}
