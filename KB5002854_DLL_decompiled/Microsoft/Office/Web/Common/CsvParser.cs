using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.VisualBasic.FileIO;

namespace Microsoft.Office.Web.Common;

public class CsvParser : ICsvParser, IDisposable
{
	private readonly FileStream _csvFileStream;

	private readonly TextFieldParser _csvParser;

	private readonly bool _containsHeader;

	private readonly string[] _fields;

	internal CsvRowEntry CurrentRow;

	public bool EndOfData => _csvParser.EndOfData;

	internal CsvParser()
	{
		CurrentRow = new CsvRowEntry();
	}

	public CsvParser(string csvFilePath, bool containsHeader = false, string[] fields = null, string[] delimiters = null)
		: this(new FileStream(csvFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete), containsHeader, fields, delimiters)
	{
	}

	public CsvParser(FileStream inputFileStream, bool containsHeader = false, string[] fields = null, string[] delimiters = null)
		: this()
	{
		_csvFileStream = inputFileStream;
		_csvParser = new TextFieldParser(_csvFileStream)
		{
			Delimiters = ((delimiters != null && delimiters.Length != 0) ? delimiters : new string[1] { "," }),
			TextFieldType = FieldType.Delimited
		};
		_containsHeader = containsHeader;
		_fields = fields;
		if (_containsHeader)
		{
			string[] header = null;
			while (!_csvParser.EndOfData && !IsHeader(header))
			{
				header = _csvParser.ReadFields();
			}
			FilterFields(header, _fields);
		}
	}

	public CsvRowEntry ReadNext()
	{
		CurrentRow.CsvRow = _csvParser.ReadFields();
		if (_containsHeader && IsHeader(CurrentRow.CsvRow))
		{
			FilterFields(CurrentRow.CsvRow, _fields);
			return ReadNext();
		}
		return CurrentRow;
	}

	internal void FilterFields(string[] header, string[] fields)
	{
		if (!IsHeader(header))
		{
			return;
		}
		header[0] = (header[0].Contains(" ") ? header[0].Split(' ')[1] : header[0].Split(':')[1]);
		CurrentRow.CsvRow = header;
		CurrentRow.FilteredFields = new Dictionary<string, int>(StringComparer.InvariantCultureIgnoreCase);
		checked
		{
			if (fields == null || fields.Length == 0)
			{
				for (int i = 0; i < header.Length; i++)
				{
					CurrentRow.FilteredFields.Add(header[i], i);
				}
				return;
			}
			foreach (string text in fields)
			{
				for (int k = 0; k < header.Length; k++)
				{
					if (header[k].Equals(text, StringComparison.OrdinalIgnoreCase))
					{
						CurrentRow.FilteredFields.Add(text, k);
						break;
					}
				}
			}
		}
	}

	internal bool IsHeader(string[] header)
	{
		if (header != null && header.Length != 0)
		{
			return header[0].StartsWith("#Fields:", StringComparison.InvariantCultureIgnoreCase);
		}
		return false;
	}

	public void Dispose()
	{
		_csvFileStream?.Dispose();
		_csvParser?.Dispose();
		GC.SuppressFinalize(this);
	}
}
