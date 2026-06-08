using System.Collections.Generic;
using System.IO;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class SimpleSelector : ICssComponent
{
	private bool _matchAllElements;

	private string _elementName;

	private List<string> _classes;

	private List<string> _ids;

	private List<string> _pseudos;

	public bool Initialized
	{
		get
		{
			if (_elementName == null)
			{
				return _matchAllElements;
			}
			return true;
		}
	}

	internal string ElementName
	{
		get
		{
			return _elementName;
		}
		set
		{
			_elementName = value;
		}
	}

	internal List<string> Classes => _classes;

	internal List<string> Ids => _ids;

	internal List<string> Pseudos => _pseudos;

	internal bool MatchAllElements
	{
		get
		{
			return _matchAllElements;
		}
		set
		{
			_matchAllElements = value;
		}
	}

	internal SimpleSelector()
	{
		_classes = new List<string>();
		_ids = new List<string>();
		_pseudos = new List<string>();
	}

	public void Render(TextWriter writer)
	{
		if (_matchAllElements)
		{
			writer.Write("*");
		}
		else
		{
			writer.Write(_elementName);
		}
		foreach (string @class in _classes)
		{
			writer.Write('.');
			writer.Write(@class);
		}
		foreach (string id in _ids)
		{
			writer.Write('#');
			writer.Write(id);
		}
	}

	public void Parse(CssScanner scanner)
	{
		if (scanner.Kind == CssScanner.LexKind.Identifier)
		{
			_elementName = scanner.StringValue.ToLowerInvariant();
			_matchAllElements = false;
			scanner.NextLex();
		}
		else
		{
			if (scanner.Kind == CssScanner.LexKind.Star)
			{
				scanner.NextLex();
			}
			_matchAllElements = true;
		}
		while (scanner.Kind == CssScanner.LexKind.Dot || scanner.Kind == CssScanner.LexKind.Hash || scanner.Kind == CssScanner.LexKind.Colon)
		{
			switch (scanner.Kind)
			{
			case CssScanner.LexKind.Dot:
				scanner.NextLex();
				if (scanner.Kind == CssScanner.LexKind.Identifier)
				{
					_classes.Add(scanner.StringValue.ToLowerInvariant());
					scanner.NextLex();
				}
				else
				{
					scanner.ConverterLog.Add(ConverterLogId.ConverterCssExpectedClassName, scanner.LogLocation);
				}
				break;
			case CssScanner.LexKind.Hash:
				scanner.NextLex();
				if (scanner.Kind == CssScanner.LexKind.Identifier)
				{
					_ids.Add(scanner.StringValue);
					scanner.NextLex();
				}
				else
				{
					scanner.ConverterLog.Add(ConverterLogId.ConverterCssExpectedId, scanner.LogLocation);
				}
				break;
			case CssScanner.LexKind.Colon:
				scanner.NextLex();
				if (scanner.Kind == CssScanner.LexKind.Identifier)
				{
					_pseudos.Add(scanner.StringValue);
					scanner.NextLex();
				}
				else
				{
					scanner.ConverterLog.Add(ConverterLogId.ConverterCssExpectedPseudo, scanner.LogLocation);
				}
				break;
			}
		}
	}

	internal static bool CanStartWith(CssScanner scanner)
	{
		if (scanner.Kind != CssScanner.LexKind.Star && scanner.Kind != CssScanner.LexKind.Dot && scanner.Kind != CssScanner.LexKind.Colon && scanner.Kind != CssScanner.LexKind.Hash)
		{
			return scanner.Kind == CssScanner.LexKind.Identifier;
		}
		return true;
	}

	internal SimpleSelector Clone()
	{
		SimpleSelector simpleSelector = new SimpleSelector();
		simpleSelector.MatchAllElements = MatchAllElements;
		simpleSelector.ElementName = ElementName;
		foreach (string @class in Classes)
		{
			simpleSelector.Classes.Add(@class);
		}
		foreach (string id in Ids)
		{
			simpleSelector.Ids.Add(id);
		}
		return simpleSelector;
	}
}
