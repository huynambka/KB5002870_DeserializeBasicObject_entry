using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class HtmlParser
{
	private readonly MarkupReader reader;

	private MarkupTag table;

	private bool isInsideTable;

	private int columnCount;

	private int rowCount;

	private readonly bool useExcelFormat;

	private int returnedRowCount;

	private Dictionary<string, string> cellStyles;

	public bool UseExcelFormat => useExcelFormat;

	private string TryAndGetUnicodeHtmlString(string htmlString)
	{
		string result = htmlString;
		try
		{
			UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
			byte[] bytes = unicodeEncoding.GetBytes(htmlString);
			MemoryStream inStream = new MemoryStream(bytes);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(inStream);
			result = xmlDocument.InnerXml;
		}
		catch (Exception)
		{
		}
		return result;
	}

	public HtmlParser(string htmlString, bool useExcelFormat)
	{
		if (string.IsNullOrEmpty(htmlString))
		{
			throw new ArgumentException("htmlString");
		}
		htmlString = TryAndGetUnicodeHtmlString(htmlString);
		reader = new MarkupReader(htmlString, 0);
		this.useExcelFormat = useExcelFormat;
	}

	public List<DataModelingColumnInfo> GetColumnsInfo()
	{
		List<DataModelingColumnInfo> list = new List<DataModelingColumnInfo>();
		JumpToTable();
		try
		{
			do
			{
				MarkupTag current = reader.Current;
				if (current.Type == MarkupTagType.ProcessingInstruction)
				{
					MarkupTag markupTag = current;
					int startPosition = markupTag.StartPosition;
					do
					{
						current = reader.ReadNext();
					}
					while (current != null && current.Type != MarkupTagType.ProcessingInstruction && (current.Type != MarkupTagType.CloseTag || ((useExcelFormat || !string.Equals(current.Name, "tr", StringComparison.OrdinalIgnoreCase)) && (!useExcelFormat || !string.Equals(current.Name, "row", StringComparison.OrdinalIgnoreCase)))));
					if (current == null)
					{
						JumpToTable();
						return null;
					}
					int startPosition2 = current.StartPosition;
					if (startPosition < 0 || startPosition >= startPosition2 || startPosition2 >= reader.text.Length)
					{
						throw new InvalidOperationException();
					}
					string s = reader.text.Substring(startPosition, startPosition2 - startPosition);
					byte[] bytes = Encoding.UTF8.GetBytes(s);
					MemoryStream stream = new MemoryStream(bytes);
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(DataModelingColumnInfo));
					DataModelingColumnInfo item = xmlSerializer.Deserialize(stream) as DataModelingColumnInfo;
					list.Add(item);
				}
				else
				{
					if (current.Type == MarkupTagType.CloseTag && ((!useExcelFormat && string.Equals(current.Name, "tr", StringComparison.OrdinalIgnoreCase)) || (useExcelFormat && string.Equals(current.Name, "row", StringComparison.OrdinalIgnoreCase))))
					{
						reader.ReadNext();
						break;
					}
					reader.ReadNext();
				}
			}
			while (reader.Current != null);
		}
		catch
		{
			JumpToTable();
			return null;
		}
		if (list.Count == 0)
		{
			JumpToTable();
			return null;
		}
		return list;
	}

	public object[] GetHeaders()
	{
		object[] result = null;
		JumpToTable();
		if (useExcelFormat && cellStyles == null)
		{
			LoadStyles();
		}
		do
		{
			MarkupTag current = reader.Current;
			if (current.Type == MarkupTagType.Element)
			{
				Element element = current as Element;
				if (element.IsInlineClosed || ((useExcelFormat || !string.Equals(element.Name, "tr", StringComparison.OrdinalIgnoreCase)) && (!useExcelFormat || !string.Equals(element.Name, "row", StringComparison.OrdinalIgnoreCase))))
				{
					continue;
				}
				MarkupTag current2 = reader.Current;
				int result2 = -1;
				if (useExcelFormat)
				{
					for (int i = 0; i < element.Attributes.Count; i++)
					{
						if (string.Equals(element.Attributes[i].LocalName, "index", StringComparison.OrdinalIgnoreCase))
						{
							int.TryParse(element.Attributes[i].Value, NumberStyles.None, CultureInfo.GetCultureInfo(1033), out result2);
							break;
						}
					}
				}
				if (result2 > 1)
				{
					List<object> list = new List<object>(columnCount);
					for (int j = 0; j < columnCount; j++)
					{
						list.Add(null);
					}
					result = list.ToArray();
					reader.BackTrackTo(current2);
					break;
				}
				object[] array = ParseTR(parsingHeaders: true);
				if (array.Length <= 0)
				{
					reader.BackTrackTo(current2);
					break;
				}
				result = array;
			}
			else if (current.Type == MarkupTagType.CloseTag && string.Equals(current.Name, "table", StringComparison.OrdinalIgnoreCase))
			{
				break;
			}
		}
		while (reader.ReadNext() != null);
		return result;
	}

	public List<object[]> GetNextBlockOfRows(int numOfRows)
	{
		if (useExcelFormat && cellStyles == null)
		{
			LoadStyles();
		}
		List<object[]> list = new List<object[]>();
		if (!isInsideTable)
		{
			JumpToTable();
		}
		while (numOfRows > 0 && reader.Current != null)
		{
			MarkupTag current = reader.Current;
			if (current.Type == MarkupTagType.Element)
			{
				Element element = current as Element;
				if (!element.IsInlineClosed && ((!useExcelFormat && string.Equals(element.Name, "tr", StringComparison.OrdinalIgnoreCase)) || (useExcelFormat && string.Equals(element.Name, "row", StringComparison.OrdinalIgnoreCase))))
				{
					int result = -1;
					if (useExcelFormat)
					{
						for (int i = 0; i < element.Attributes.Count; i++)
						{
							if (string.Equals(element.Attributes[i].LocalName, "index", StringComparison.OrdinalIgnoreCase))
							{
								int.TryParse(element.Attributes[i].Value, NumberStyles.None, CultureInfo.GetCultureInfo(1033), out result);
								break;
							}
						}
					}
					object[] array;
					if (result > returnedRowCount + list.Count + 1)
					{
						List<object> list2 = new List<object>(columnCount);
						for (int j = 0; j < columnCount; j++)
						{
							list2.Add(null);
						}
						array = list2.ToArray();
						if (array.Length > 0)
						{
							list.Add(array);
							numOfRows--;
						}
						continue;
					}
					array = ParseTR(parsingHeaders: false);
					if (array.Length > 0)
					{
						list.Add(array);
						numOfRows--;
					}
				}
			}
			else if (current.Type == MarkupTagType.CloseTag && string.Equals(current.Name, "table", StringComparison.OrdinalIgnoreCase))
			{
				break;
			}
			reader.ReadNext();
		}
		if (list.Count < numOfRows && returnedRowCount + list.Count < rowCount)
		{
			List<object> list3 = new List<object>(columnCount);
			for (int k = 0; k < columnCount; k++)
			{
				list3.Add(null);
			}
			while (list.Count < numOfRows && returnedRowCount + list.Count < rowCount)
			{
				list.Add(list3.ToArray());
			}
		}
		returnedRowCount += list.Count;
		return list;
	}

	public string GetCaption()
	{
		JumpToTable();
		do
		{
			MarkupTag current = reader.Current;
			if (current.Type == MarkupTagType.Element)
			{
				Element element = current as Element;
				if (string.Equals(element.Name, "caption", StringComparison.OrdinalIgnoreCase))
				{
					if (element.IsInlineClosed)
					{
						return string.Empty;
					}
					return reader.GetInnerText();
				}
				if ((!useExcelFormat && string.Equals(element.Name, "tr", StringComparison.OrdinalIgnoreCase)) || (useExcelFormat && string.Equals(element.Name, "row", StringComparison.OrdinalIgnoreCase)))
				{
					break;
				}
			}
			else if ((current.Type == MarkupTagType.CloseTag && string.Equals(current.Name, "table", StringComparison.OrdinalIgnoreCase)) || current.Type == MarkupTagType.ProcessingInstruction)
			{
				break;
			}
		}
		while (reader.ReadNext() != null);
		return string.Empty;
	}

	internal void JumpToTable()
	{
		returnedRowCount = 0;
		if (table == null)
		{
			for (MarkupTag markupTag = reader.ReadNext(); markupTag != null; markupTag = reader.ReadNext())
			{
				if (markupTag.Type == MarkupTagType.Element)
				{
					Element element = markupTag as Element;
					if (string.Equals(element.Name, "table", StringComparison.OrdinalIgnoreCase))
					{
						table = element;
						if (!useExcelFormat)
						{
							break;
						}
						for (int i = 0; i < element.Attributes.Count; i++)
						{
							if (string.Equals(element.Attributes[i].LocalName, "ExpandedColumnCount", StringComparison.OrdinalIgnoreCase))
							{
								int.TryParse(element.Attributes[i].Value, NumberStyles.None, CultureInfo.GetCultureInfo(1033), out columnCount);
							}
							if (string.Equals(element.Attributes[i].LocalName, "ExpandedRowCount", StringComparison.OrdinalIgnoreCase))
							{
								int.TryParse(element.Attributes[i].Value, NumberStyles.None, CultureInfo.GetCultureInfo(1033), out rowCount);
							}
						}
						break;
					}
				}
			}
		}
		if (table != null)
		{
			reader.BackTrackTo(table);
			reader.ReadNext();
			if (reader.Current == null)
			{
				throw new StorageException(StorageSR.HtmlContentNotHaveTable);
			}
			isInsideTable = true;
			return;
		}
		throw new StorageException(StorageSR.HtmlContentNotHaveTable);
	}

	private void LoadStyles()
	{
		if (!useExcelFormat)
		{
			return;
		}
		cellStyles = new Dictionary<string, string>();
		MarkupTag current = reader.Current;
		reader.Rewind();
		try
		{
			for (MarkupTag markupTag = reader.ReadNext(); markupTag != null; markupTag = reader.ReadNext())
			{
				if (markupTag.Type == MarkupTagType.Element)
				{
					Element element = markupTag as Element;
					if (!element.IsInlineClosed && string.Equals(element.Name, "Styles", StringComparison.OrdinalIgnoreCase))
					{
						while (reader.Current != null)
						{
							MarkupTag current2 = reader.Current;
							if (current2.Type == MarkupTagType.Element)
							{
								Element element2 = current2 as Element;
								if (!element2.IsInlineClosed && string.Equals(element2.Name, "Style", StringComparison.OrdinalIgnoreCase))
								{
									ParseStyle();
								}
							}
							else if (current2.Type == MarkupTagType.CloseTag && string.Equals(current2.Name, "Styles", StringComparison.OrdinalIgnoreCase))
							{
								break;
							}
							reader.ReadNext();
						}
					}
				}
			}
		}
		finally
		{
			if (current != null)
			{
				reader.BackTrackTo(current);
			}
			else
			{
				reader.Rewind();
			}
		}
	}

	private void ParseStyle()
	{
		string text = null;
		string value = null;
		for (MarkupTag markupTag = reader.Current; markupTag != null; markupTag = reader.ReadNext())
		{
			if (markupTag.Type == MarkupTagType.Element)
			{
				Element element = markupTag as Element;
				if (string.Equals(element.Name, "Style", StringComparison.OrdinalIgnoreCase))
				{
					for (int i = 0; i < element.Attributes.Count; i++)
					{
						if (string.Equals(element.Attributes[i].LocalName, "ID", StringComparison.OrdinalIgnoreCase))
						{
							text = element.Attributes[i].Value;
							break;
						}
					}
				}
				if (string.Equals(element.Name, "NumberFormat", StringComparison.OrdinalIgnoreCase))
				{
					for (int j = 0; j < element.Attributes.Count; j++)
					{
						if (string.Equals(element.Attributes[j].LocalName, "Format", StringComparison.OrdinalIgnoreCase))
						{
							value = element.Attributes[j].Value;
							break;
						}
					}
				}
			}
			else if (markupTag.Type == MarkupTagType.CloseTag && string.Equals(markupTag.Name, "Style", StringComparison.OrdinalIgnoreCase))
			{
				break;
			}
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(value))
			{
				if (cellStyles.ContainsKey(text))
				{
					cellStyles.Remove(text);
				}
				cellStyles.Add(text, value);
				break;
			}
		}
	}

	private object[] ParseTR(bool parsingHeaders)
	{
		List<object> list = new List<object>();
		int num = 0;
		for (MarkupTag markupTag = reader.Current; markupTag != null; markupTag = reader.ReadNext())
		{
			if (markupTag.Type == MarkupTagType.Element)
			{
				Element element = markupTag as Element;
				if (!element.IsInlineClosed && string.Equals(element.Name, "table", StringComparison.OrdinalIgnoreCase))
				{
					num++;
				}
				else if (((((!useExcelFormat && string.Equals(element.Name, "td", StringComparison.OrdinalIgnoreCase)) || (useExcelFormat && string.Equals(element.Name, "cell", StringComparison.OrdinalIgnoreCase))) && !parsingHeaders) || (string.Equals(element.Name, "th", StringComparison.OrdinalIgnoreCase) && parsingHeaders)) && num == 0)
				{
					object obj = null;
					bool flag = false;
					if (useExcelFormat)
					{
						int result = -1;
						string text = null;
						for (int i = 0; i < element.Attributes.Count; i++)
						{
							if (string.Equals(element.Attributes[i].LocalName, "index", StringComparison.OrdinalIgnoreCase))
							{
								int.TryParse(element.Attributes[i].Value, NumberStyles.None, CultureInfo.GetCultureInfo(1033), out result);
							}
							else if (string.Equals(element.Attributes[i].LocalName, "StyleID", StringComparison.OrdinalIgnoreCase))
							{
								text = element.Attributes[i].Value;
							}
						}
						while (result > list.Count + 1)
						{
							list.Add(null);
						}
						if (!string.IsNullOrEmpty(text) && cellStyles.ContainsKey(text))
						{
							if (string.Equals(cellStyles[text], "Currency", StringComparison.OrdinalIgnoreCase))
							{
								flag = true;
							}
							string value = string.Format(CultureInfo.CurrentCulture, "\"{0}\"", CultureInfo.CurrentCulture.NumberFormat.CurrencySymbol);
							if (cellStyles[text].StartsWith(value, ignoreCase: true, CultureInfo.CurrentCulture) || cellStyles[text].EndsWith(value, ignoreCase: true, CultureInfo.CurrentCulture))
							{
								flag = true;
							}
						}
					}
					if (!useExcelFormat && !element.IsInlineClosed)
					{
						obj = reader.GetInnerText();
					}
					if (useExcelFormat)
					{
						MarkupTag current = reader.Current;
						MarkupTag markupTag2 = reader.ReadNext();
						if (markupTag2 != null && markupTag2.Type == MarkupTagType.Element && string.Equals(markupTag2.LocalName, "data", StringComparison.OrdinalIgnoreCase))
						{
							obj = reader.GetInnerText();
							Element element2 = markupTag2 as Element;
							for (int j = 0; j < element2.Attributes.Count; j++)
							{
								if (!string.Equals(element2.Attributes[j].LocalName, "type", StringComparison.OrdinalIgnoreCase))
								{
									continue;
								}
								string value2 = element2.Attributes[j].Value;
								if (string.Equals(value2, "String", StringComparison.OrdinalIgnoreCase))
								{
									break;
								}
								if (string.Equals(value2, "Number", StringComparison.OrdinalIgnoreCase))
								{
									if (double.TryParse(obj.ToString(), NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.GetCultureInfo(1033), out var result2))
									{
										obj = (flag ? new Currency(result2) : ((object)result2));
									}
								}
								else if (string.Equals(value2, "DateTime", StringComparison.OrdinalIgnoreCase))
								{
									if (DateTime.TryParse(obj.ToString(), CultureInfo.GetCultureInfo(1033), DateTimeStyles.None, out var result3))
									{
										obj = result3;
									}
								}
								else if (string.Equals(value2, "Boolean", StringComparison.OrdinalIgnoreCase))
								{
									obj = ((!string.Equals(obj.ToString().Trim(), "0", StringComparison.OrdinalIgnoreCase)) ? ((object)true) : ((object)false));
								}
								break;
							}
						}
						reader.BackTrackTo(current);
					}
					if (obj != null && obj is string && string.IsNullOrEmpty(obj.ToString()))
					{
						obj = null;
					}
					list.Add(obj);
				}
			}
			else if (markupTag.Type == MarkupTagType.CloseTag)
			{
				if (string.Equals(markupTag.Name, "table", StringComparison.OrdinalIgnoreCase))
				{
					num--;
				}
				else if (((!useExcelFormat && string.Equals(markupTag.Name, "tr", StringComparison.OrdinalIgnoreCase)) || (useExcelFormat && string.Equals(markupTag.Name, "row", StringComparison.OrdinalIgnoreCase))) && num == 0)
				{
					break;
				}
			}
		}
		if (columnCount == 0)
		{
			columnCount = list.Count;
		}
		else if (columnCount != list.Count && (list.Count != 0 || (useExcelFormat && !parsingHeaders)))
		{
			if (!useExcelFormat)
			{
				throw new FormatException(StorageSR.ClipboardTableDifferentRowLength);
			}
			while (list.Count < columnCount)
			{
				list.Add(null);
			}
		}
		return list.ToArray();
	}
}
