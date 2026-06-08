using System;
using System.Collections.Generic;
using System.Diagnostics;
using AngleSharp.Dom.Events;
using AngleSharp.Extensions;
using AngleSharp.Html;
using AngleSharp.Services;

namespace AngleSharp.Parser.Html;

[DebuggerStepThrough]
internal sealed class HtmlTokenizer : BaseTokenizer
{
	private enum AttributeState
	{
		BeforeName,
		Name,
		AfterName,
		BeforeValue,
		QuotedValue,
		AfterValue,
		UnquotedValue
	}

	private enum ScriptState
	{
		Normal,
		OpenTag,
		EndTag,
		StartEscape,
		Escaped,
		StartEscapeDash,
		EscapedDash,
		EscapedDashDash,
		EscapedOpenTag,
		EscapedEndTag,
		EscapedNameEndTag,
		StartDoubleEscape,
		EscapedDouble,
		EscapedDoubleDash,
		EscapedDoubleDashDash,
		EscapedDoubleOpenTag,
		EndDoubleEscape
	}

	private readonly IEntityProvider _resolver;

	private bool _acceptsCharacterData;

	private string _lastStartTag;

	private HtmlParseMode _state;

	private TextPosition _position;

	public bool IsAcceptingCharacterData
	{
		get
		{
			return _acceptsCharacterData;
		}
		set
		{
			_acceptsCharacterData = value;
		}
	}

	public HtmlParseMode State
	{
		get
		{
			return _state;
		}
		set
		{
			_state = value;
		}
	}

	public event EventHandler<HtmlErrorEvent> Error;

	public HtmlTokenizer(TextSource source, IEntityProvider resolver)
		: base(source)
	{
		_state = HtmlParseMode.PCData;
		_acceptsCharacterData = false;
		_lastStartTag = string.Empty;
		_resolver = resolver;
	}

	public HtmlToken Get()
	{
		char next = GetNext();
		_position = GetCurrentPosition();
		if (next != '\uffff')
		{
			switch (_state)
			{
			case HtmlParseMode.PCData:
				return Data(next);
			case HtmlParseMode.RCData:
				return RCData(next);
			case HtmlParseMode.Plaintext:
				return Plaintext(next);
			case HtmlParseMode.Rawtext:
				return Rawtext(next);
			case HtmlParseMode.Script:
				return ScriptData(next);
			}
		}
		return NewEof();
	}

	internal void RaiseErrorOccurred(HtmlParseError code, TextPosition position)
	{
		EventHandler<HtmlErrorEvent> eventHandler = this.Error;
		if (eventHandler != null)
		{
			HtmlErrorEvent e = new HtmlErrorEvent(code, position);
			eventHandler(this, e);
		}
	}

	private HtmlToken Data(char c)
	{
		if (c != '<')
		{
			return DataText(c);
		}
		return TagOpen(GetNext());
	}

	private HtmlToken DataText(char c)
	{
		while (true)
		{
			switch (c)
			{
			case '<':
			case '\uffff':
				Back();
				return NewCharacter();
			case '&':
				AppendCharacterReference(GetNext());
				break;
			case '\0':
				RaiseErrorOccurred(HtmlParseError.Null);
				break;
			default:
				base.StringBuffer.Append(c);
				break;
			}
			c = GetNext();
		}
	}

	private HtmlToken Plaintext(char c)
	{
		while (true)
		{
			switch (c)
			{
			case '\0':
				RaiseErrorOccurred(HtmlParseError.Null);
				base.StringBuffer.Append('\ufffd');
				break;
			case '\uffff':
				Back();
				return NewCharacter();
			default:
				base.StringBuffer.Append(c);
				break;
			}
			c = GetNext();
		}
	}

	private HtmlToken RCData(char c)
	{
		if (c != '<')
		{
			return RCDataText(c);
		}
		return RCDataLt(GetNext());
	}

	private HtmlToken RCDataText(char c)
	{
		while (true)
		{
			switch (c)
			{
			case '&':
				AppendCharacterReference(GetNext());
				break;
			case '<':
			case '\uffff':
				Back();
				return NewCharacter();
			case '\0':
				RaiseErrorOccurred(HtmlParseError.Null);
				base.StringBuffer.Append('\ufffd');
				break;
			default:
				base.StringBuffer.Append(c);
				break;
			}
			c = GetNext();
		}
	}

	private HtmlToken RCDataLt(char c)
	{
		if (c == '/')
		{
			c = GetNext();
			if (c.IsUppercaseAscii())
			{
				base.StringBuffer.Append(char.ToLower(c));
				return RCDataNameEndTag(GetNext());
			}
			if (c.IsLowercaseAscii())
			{
				base.StringBuffer.Append(c);
				return RCDataNameEndTag(GetNext());
			}
			base.StringBuffer.Append('<').Append('/');
			return RCDataText(c);
		}
		base.StringBuffer.Append('<');
		return RCDataText(c);
	}

	private HtmlToken RCDataNameEndTag(char c)
	{
		while (true)
		{
			HtmlToken htmlToken = CreateIfAppropriate(c);
			if (htmlToken != null)
			{
				return htmlToken;
			}
			if (c.IsUppercaseAscii())
			{
				base.StringBuffer.Append(char.ToLower(c));
			}
			else
			{
				if (!c.IsLowercaseAscii())
				{
					break;
				}
				base.StringBuffer.Append(c);
			}
			c = GetNext();
		}
		base.StringBuffer.Insert(0, '<').Insert(1, '/');
		return RCDataText(c);
	}

	private HtmlToken Rawtext(char c)
	{
		if (c != '<')
		{
			return RawtextText(c);
		}
		return RawtextLT(GetNext());
	}

	private HtmlToken RawtextText(char c)
	{
		while (true)
		{
			switch (c)
			{
			case '<':
			case '\uffff':
				Back();
				return NewCharacter();
			case '\0':
				RaiseErrorOccurred(HtmlParseError.Null);
				base.StringBuffer.Append('\ufffd');
				break;
			default:
				base.StringBuffer.Append(c);
				break;
			}
			c = GetNext();
		}
	}

	private HtmlToken RawtextLT(char c)
	{
		if (c == '/')
		{
			c = GetNext();
			if (c.IsUppercaseAscii())
			{
				base.StringBuffer.Append(char.ToLower(c));
				return RawtextNameEndTag(GetNext());
			}
			if (c.IsLowercaseAscii())
			{
				base.StringBuffer.Append(c);
				return RawtextNameEndTag(GetNext());
			}
			base.StringBuffer.Append('<').Append('/');
			return RawtextText(c);
		}
		base.StringBuffer.Append('<');
		return RawtextText(c);
	}

	private HtmlToken RawtextNameEndTag(char c)
	{
		while (true)
		{
			HtmlToken htmlToken = CreateIfAppropriate(c);
			if (htmlToken != null)
			{
				return htmlToken;
			}
			if (c.IsUppercaseAscii())
			{
				base.StringBuffer.Append(char.ToLower(c));
			}
			else
			{
				if (!c.IsLowercaseAscii())
				{
					break;
				}
				base.StringBuffer.Append(c);
			}
			c = GetNext();
		}
		base.StringBuffer.Insert(0, '<').Insert(1, '/');
		return RawtextText(c);
	}

	private HtmlToken CharacterData(char c)
	{
		while (true)
		{
			switch (c)
			{
			case '\uffff':
				Back();
				break;
			case ']':
				if (!ContinuesWithSensitive("]]>"))
				{
					goto IL_002b;
				}
				Advance(2);
				break;
			default:
				goto IL_002b;
			}
			break;
			IL_002b:
			base.StringBuffer.Append(c);
			c = GetNext();
		}
		return NewCharacter();
	}

	private void AppendCharacterReference(char c, char allowedCharacter = '\0')
	{
		if (c.IsSpaceCharacter() || c == '<' || c == '\uffff' || c == '&' || c == allowedCharacter)
		{
			Back();
			base.StringBuffer.Append('&');
			return;
		}
		string text = null;
		if (c == '#')
		{
			int num = 10;
			int num2 = 1;
			int num3 = 0;
			List<int> list = new List<int>();
			c = GetNext();
			bool flag = c == 'x' || c == 'X';
			if (flag)
			{
				num = 16;
				while ((c = GetNext()).IsHex())
				{
					list.Add(c.FromHex());
				}
			}
			else
			{
				while (c.IsDigit())
				{
					list.Add(c.FromHex());
					c = GetNext();
				}
			}
			for (int num4 = list.Count - 1; num4 >= 0; num4--)
			{
				num3 += list[num4] * num2;
				num2 *= num;
			}
			if (list.Count == 0)
			{
				Back(2);
				if (flag)
				{
					Back();
				}
				RaiseErrorOccurred(HtmlParseError.CharacterReferenceWrongNumber);
				base.StringBuffer.Append('&');
				return;
			}
			if (c != ';')
			{
				RaiseErrorOccurred(HtmlParseError.CharacterReferenceSemicolonMissing);
				Back();
			}
			if (HtmlEntityService.IsInCharacterTable(num3))
			{
				RaiseErrorOccurred(HtmlParseError.CharacterReferenceInvalidCode);
				text = HtmlEntityService.GetSymbolFromTable(num3);
			}
			else if (HtmlEntityService.IsInvalidNumber(num3))
			{
				RaiseErrorOccurred(HtmlParseError.CharacterReferenceInvalidNumber);
				text = '\ufffd'.ToString();
			}
			else
			{
				if (HtmlEntityService.IsInInvalidRange(num3))
				{
					RaiseErrorOccurred(HtmlParseError.CharacterReferenceInvalidRange);
				}
				text = num3.ConvertFromUtf32();
			}
		}
		else
		{
			int insertionPoint = base.InsertionPoint - 1;
			char[] array = new char[32];
			int num5 = 0;
			char c2 = base.Current;
			while (c2 != ';' && c2.IsName())
			{
				array[num5++] = c2;
				c2 = GetNext();
				if (c2 == '\uffff' || num5 >= 31)
				{
					break;
				}
			}
			if (c2 == ';')
			{
				array[num5] = ';';
				string name = new string(array, 0, num5 + 1);
				text = _resolver.GetSymbol(name);
				if (text != null)
				{
					num5 = 0;
				}
			}
			while (num5 > 0)
			{
				string name2 = new string(array, 0, num5--);
				text = _resolver.GetSymbol(name2);
				if (text != null)
				{
					break;
				}
				Back();
			}
			c2 = base.Current;
			if (c2 != ';')
			{
				if (allowedCharacter != 0 && (c2 == '=' || c2.IsAlphanumericAscii()))
				{
					if (c2 == '=')
					{
						RaiseErrorOccurred(HtmlParseError.CharacterReferenceAttributeEqualsFound);
					}
					base.InsertionPoint = insertionPoint;
					base.StringBuffer.Append('&');
					return;
				}
				Back();
				RaiseErrorOccurred(HtmlParseError.CharacterReferenceNotTerminated);
			}
			if (text == null)
			{
				base.StringBuffer.Append('&');
				return;
			}
		}
		base.StringBuffer.Append(text);
	}

	private HtmlToken TagOpen(char c)
	{
		if (c == '/')
		{
			return TagEnd(GetNext());
		}
		if (c.IsLowercaseAscii())
		{
			base.StringBuffer.Append(c);
			return TagName(NewTagOpen());
		}
		if (c.IsUppercaseAscii())
		{
			base.StringBuffer.Append(char.ToLower(c));
			return TagName(NewTagOpen());
		}
		switch (c)
		{
		case '!':
			return MarkupDeclaration(GetNext());
		default:
			_state = HtmlParseMode.PCData;
			RaiseErrorOccurred(HtmlParseError.AmbiguousOpenTag);
			base.StringBuffer.Append('<');
			return DataText(c);
		case '?':
			RaiseErrorOccurred(HtmlParseError.BogusComment);
			return BogusComment(c);
		}
	}

	private HtmlToken TagEnd(char c)
	{
		if (c.IsLowercaseAscii())
		{
			base.StringBuffer.Append(c);
			return TagName(NewTagClose());
		}
		if (c.IsUppercaseAscii())
		{
			base.StringBuffer.Append(char.ToLower(c));
			return TagName(NewTagClose());
		}
		switch (c)
		{
		case '>':
			_state = HtmlParseMode.PCData;
			RaiseErrorOccurred(HtmlParseError.TagClosedWrong);
			return Data(GetNext());
		case '\uffff':
			Back();
			RaiseErrorOccurred(HtmlParseError.EOF);
			base.StringBuffer.Append('<').Append('/');
			return NewCharacter();
		default:
			RaiseErrorOccurred(HtmlParseError.BogusComment);
			return BogusComment(c);
		}
	}

	private HtmlToken TagName(HtmlTagToken tag)
	{
		while (true)
		{
			char next = GetNext();
			if (next == '>')
			{
				tag.Name = FlushBuffer();
				return EmitTag(tag);
			}
			if (next.IsSpaceCharacter())
			{
				tag.Name = FlushBuffer();
				return ParseAttributes(tag);
			}
			if (next == '/')
			{
				break;
			}
			if (next.IsUppercaseAscii())
			{
				base.StringBuffer.Append(char.ToLower(next));
				continue;
			}
			switch (next)
			{
			case '\0':
				RaiseErrorOccurred(HtmlParseError.Null);
				base.StringBuffer.Append('\ufffd');
				break;
			default:
				base.StringBuffer.Append(next);
				break;
			case '\uffff':
				RaiseErrorOccurred(HtmlParseError.EOF);
				return NewEof();
			}
		}
		tag.Name = FlushBuffer();
		return TagSelfClosing(tag);
	}

	private HtmlToken TagSelfClosing(HtmlTagToken tag)
	{
		switch (GetNext())
		{
		case '>':
			tag.IsSelfClosing = true;
			return EmitTag(tag);
		case '\uffff':
			RaiseErrorOccurred(HtmlParseError.EOF);
			return NewEof();
		default:
			RaiseErrorOccurred(HtmlParseError.ClosingSlashMisplaced);
			Back();
			return ParseAttributes(tag);
		}
	}

	private HtmlToken MarkupDeclaration(char c)
	{
		if (ContinuesWithSensitive("--"))
		{
			Advance();
			return CommentStart(GetNext());
		}
		if (ContinuesWithInsensitive(TagNames.Doctype))
		{
			Advance(6);
			return Doctype(GetNext());
		}
		if (_acceptsCharacterData && ContinuesWithSensitive(Keywords.CData))
		{
			Advance(6);
			return CharacterData(GetNext());
		}
		RaiseErrorOccurred(HtmlParseError.UndefinedMarkupDeclaration);
		return BogusComment(c);
	}

	private HtmlToken BogusComment(char c)
	{
		base.StringBuffer.Clear();
		while (true)
		{
			switch (c)
			{
			case '\uffff':
				Back();
				break;
			case '\0':
				base.StringBuffer.Append('\ufffd');
				c = GetNext();
				continue;
			default:
				base.StringBuffer.Append(c);
				c = GetNext();
				continue;
			case '>':
				break;
			}
			break;
		}
		_state = HtmlParseMode.PCData;
		return NewComment();
	}

	private HtmlToken CommentStart(char c)
	{
		base.StringBuffer.Clear();
		switch (c)
		{
		case '-':
			return CommentDashStart(GetNext()) ?? Comment(GetNext());
		case '\0':
			RaiseErrorOccurred(HtmlParseError.Null);
			base.StringBuffer.Append('\ufffd');
			return Comment(GetNext());
		case '>':
			_state = HtmlParseMode.PCData;
			RaiseErrorOccurred(HtmlParseError.TagClosedWrong);
			break;
		case '\uffff':
			RaiseErrorOccurred(HtmlParseError.EOF);
			Back();
			break;
		default:
			base.StringBuffer.Append(c);
			return Comment(GetNext());
		}
		return NewComment();
	}

	private HtmlToken CommentDashStart(char c)
	{
		switch (c)
		{
		case '-':
			return CommentEnd(GetNext());
		case '\0':
			RaiseErrorOccurred(HtmlParseError.Null);
			base.StringBuffer.Append('-').Append('\ufffd');
			return Comment(GetNext());
		case '>':
			_state = HtmlParseMode.PCData;
			RaiseErrorOccurred(HtmlParseError.TagClosedWrong);
			break;
		case '\uffff':
			RaiseErrorOccurred(HtmlParseError.EOF);
			Back();
			break;
		default:
			base.StringBuffer.Append('-').Append(c);
			return Comment(GetNext());
		}
		return NewComment();
	}

	private HtmlToken Comment(char c)
	{
		while (true)
		{
			switch (c)
			{
			case '-':
			{
				HtmlToken htmlToken = CommentDashEnd(GetNext());
				if (htmlToken != null)
				{
					return htmlToken;
				}
				break;
			}
			case '\uffff':
				RaiseErrorOccurred(HtmlParseError.EOF);
				Back();
				return NewComment();
			case '\0':
				RaiseErrorOccurred(HtmlParseError.Null);
				base.StringBuffer.Append('\ufffd');
				break;
			default:
				base.StringBuffer.Append(c);
				break;
			}
			c = GetNext();
		}
	}

	private HtmlToken CommentDashEnd(char c)
	{
		switch (c)
		{
		case '-':
			return CommentEnd(GetNext());
		case '\uffff':
			RaiseErrorOccurred(HtmlParseError.EOF);
			Back();
			return NewComment();
		case '\0':
			RaiseErrorOccurred(HtmlParseError.Null);
			c = '\ufffd';
			break;
		}
		base.StringBuffer.Append('-').Append(c);
		return null;
	}

	private HtmlToken CommentEnd(char c)
	{
		while (true)
		{
			switch (c)
			{
			case '>':
				_state = HtmlParseMode.PCData;
				return NewComment();
			case '\0':
				RaiseErrorOccurred(HtmlParseError.Null);
				base.StringBuffer.Append('-').Append('\ufffd');
				return null;
			case '!':
				RaiseErrorOccurred(HtmlParseError.CommentEndedWithEM);
				return CommentBangEnd(GetNext());
			case '-':
				break;
			case '\uffff':
				RaiseErrorOccurred(HtmlParseError.EOF);
				Back();
				return NewComment();
			default:
				RaiseErrorOccurred(HtmlParseError.CommentEndedUnexpected);
				base.StringBuffer.Append('-').Append('-').Append(c);
				return null;
			}
			RaiseErrorOccurred(HtmlParseError.CommentEndedWithDash);
			base.StringBuffer.Append('-');
			c = GetNext();
		}
	}

	private HtmlToken CommentBangEnd(char c)
	{
		switch (c)
		{
		case '-':
			base.StringBuffer.Append('-').Append('-').Append('!');
			return CommentDashEnd(GetNext());
		case '>':
			_state = HtmlParseMode.PCData;
			break;
		case '\0':
			RaiseErrorOccurred(HtmlParseError.Null);
			base.StringBuffer.Append('-').Append('-').Append('!')
				.Append('\ufffd');
			return null;
		case '\uffff':
			RaiseErrorOccurred(HtmlParseError.EOF);
			Back();
			break;
		default:
			base.StringBuffer.Append('-').Append('-').Append('!')
				.Append(c);
			return null;
		}
		return NewComment();
	}

	private HtmlToken Doctype(char c)
	{
		if (c.IsSpaceCharacter())
		{
			return DoctypeNameBefore(GetNext());
		}
		if (c == '\uffff')
		{
			RaiseErrorOccurred(HtmlParseError.EOF);
			Back();
			return NewDoctype(quirksForced: true);
		}
		RaiseErrorOccurred(HtmlParseError.DoctypeUnexpected);
		return DoctypeNameBefore(c);
	}

	private HtmlToken DoctypeNameBefore(char c)
	{
		while (c.IsSpaceCharacter())
		{
			c = GetNext();
		}
		if (c.IsUppercaseAscii())
		{
			HtmlDoctypeToken doctype = NewDoctype(quirksForced: false);
			base.StringBuffer.Append(char.ToLower(c));
			return DoctypeName(doctype);
		}
		switch (c)
		{
		case '\0':
		{
			HtmlDoctypeToken doctype3 = NewDoctype(quirksForced: false);
			RaiseErrorOccurred(HtmlParseError.Null);
			base.StringBuffer.Append('\ufffd');
			return DoctypeName(doctype3);
		}
		case '>':
		{
			HtmlDoctypeToken result2 = NewDoctype(quirksForced: true);
			_state = HtmlParseMode.PCData;
			RaiseErrorOccurred(HtmlParseError.TagClosedWrong);
			return result2;
		}
		case '\uffff':
		{
			HtmlDoctypeToken result = NewDoctype(quirksForced: true);
			RaiseErrorOccurred(HtmlParseError.EOF);
			Back();
			return result;
		}
		default:
		{
			HtmlDoctypeToken doctype2 = NewDoctype(quirksForced: false);
			base.StringBuffer.Append(c);
			return DoctypeName(doctype2);
		}
		}
	}

	private HtmlToken DoctypeName(HtmlDoctypeToken doctype)
	{
		while (true)
		{
			char next = GetNext();
			if (next.IsSpaceCharacter())
			{
				doctype.Name = FlushBuffer();
				return DoctypeNameAfter(doctype);
			}
			if (next == '>')
			{
				_state = HtmlParseMode.PCData;
				doctype.Name = FlushBuffer();
				break;
			}
			if (next.IsUppercaseAscii())
			{
				base.StringBuffer.Append(char.ToLower(next));
				continue;
			}
			switch (next)
			{
			case '\0':
				RaiseErrorOccurred(HtmlParseError.Null);
				base.StringBuffer.Append('\ufffd');
				continue;
			case '\uffff':
				break;
			default:
				base.StringBuffer.Append(next);
				continue;
			}
			RaiseErrorOccurred(HtmlParseError.EOF);
			Back();
			doctype.IsQuirksForced = true;
			doctype.Name = FlushBuffer();
			break;
		}
		return doctype;
	}

	private HtmlToken DoctypeNameAfter(HtmlDoctypeToken doctype)
	{
		switch (SkipSpaces())
		{
		case '>':
			_state = HtmlParseMode.PCData;
			break;
		case '\uffff':
			RaiseErrorOccurred(HtmlParseError.EOF);
			Back();
			doctype.IsQuirksForced = true;
			break;
		default:
			if (ContinuesWithInsensitive(Keywords.Public))
			{
				Advance(5);
				return DoctypePublic(doctype);
			}
			if (ContinuesWithInsensitive(Keywords.System))
			{
				Advance(5);
				return DoctypeSystem(doctype);
			}
			RaiseErrorOccurred(HtmlParseError.DoctypeUnexpectedAfterName);
			doctype.IsQuirksForced = true;
			return BogusDoctype(doctype);
		}
		return doctype;
	}

	private HtmlToken DoctypePublic(HtmlDoctypeToken doctype)
	{
		char next = GetNext();
		if (next.IsSpaceCharacter())
		{
			return DoctypePublicIdentifierBefore(doctype);
		}
		switch (next)
		{
		case '"':
			RaiseErrorOccurred(HtmlParseError.DoubleQuotationMarkUnexpected);
			doctype.PublicIdentifier = string.Empty;
			return DoctypePublicIdentifierDoubleQuoted(doctype);
		case '\'':
			RaiseErrorOccurred(HtmlParseError.SingleQuotationMarkUnexpected);
			doctype.PublicIdentifier = string.Empty;
			return DoctypePublicIdentifierSingleQuoted(doctype);
		case '>':
			_state = HtmlParseMode.PCData;
			RaiseErrorOccurred(HtmlParseError.TagClosedWrong);
			doctype.IsQuirksForced = true;
			break;
		case '\uffff':
			RaiseErrorOccurred(HtmlParseError.EOF);
			doctype.IsQuirksForced = true;
			Back();
			break;
		default:
			RaiseErrorOccurred(HtmlParseError.DoctypePublicInvalid);
			doctype.IsQuirksForced = true;
			return BogusDoctype(doctype);
		}
		return doctype;
	}

	private HtmlToken DoctypePublicIdentifierBefore(HtmlDoctypeToken doctype)
	{
		switch (SkipSpaces())
		{
		case '"':
			doctype.PublicIdentifier = string.Empty;
			return DoctypePublicIdentifierDoubleQuoted(doctype);
		case '\'':
			doctype.PublicIdentifier = string.Empty;
			return DoctypePublicIdentifierSingleQuoted(doctype);
		case '>':
			_state = HtmlParseMode.PCData;
			RaiseErrorOccurred(HtmlParseError.TagClosedWrong);
			doctype.IsQuirksForced = true;
			break;
		case '\uffff':
			RaiseErrorOccurred(HtmlParseError.EOF);
			doctype.IsQuirksForced = true;
			Back();
			break;
		default:
			RaiseErrorOccurred(HtmlParseError.DoctypePublicInvalid);
			doctype.IsQuirksForced = true;
			return BogusDoctype(doctype);
		}
		return doctype;
	}

	private HtmlToken DoctypePublicIdentifierDoubleQuoted(HtmlDoctypeToken doctype)
	{
		while (true)
		{
			char next = GetNext();
			switch (next)
			{
			case '"':
				doctype.PublicIdentifier = FlushBuffer();
				return DoctypePublicIdentifierAfter(doctype);
			case '\0':
				RaiseErrorOccurred(HtmlParseError.Null);
				base.StringBuffer.Append('\ufffd');
				continue;
			case '>':
				_state = HtmlParseMode.PCData;
				RaiseErrorOccurred(HtmlParseError.TagClosedWrong);
				doctype.IsQuirksForced = true;
				doctype.PublicIdentifier = FlushBuffer();
				break;
			case '\uffff':
				RaiseErrorOccurred(HtmlParseError.EOF);
				Back();
				doctype.IsQuirksForced = true;
				doctype.PublicIdentifier = FlushBuffer();
				break;
			default:
				base.StringBuffer.Append(next);
				continue;
			}
			break;
		}
		return doctype;
	}

	private HtmlToken DoctypePublicIdentifierSingleQuoted(HtmlDoctypeToken doctype)
	{
		while (true)
		{
			char next = GetNext();
			switch (next)
			{
			case '\'':
				doctype.PublicIdentifier = FlushBuffer();
				return DoctypePublicIdentifierAfter(doctype);
			case '\0':
				RaiseErrorOccurred(HtmlParseError.Null);
				base.StringBuffer.Append('\ufffd');
				continue;
			case '>':
				_state = HtmlParseMode.PCData;
				RaiseErrorOccurred(HtmlParseError.TagClosedWrong);
				doctype.IsQuirksForced = true;
				doctype.PublicIdentifier = FlushBuffer();
				break;
			case '\uffff':
				RaiseErrorOccurred(HtmlParseError.EOF);
				doctype.IsQuirksForced = true;
				doctype.PublicIdentifier = FlushBuffer();
				Back();
				break;
			default:
				base.StringBuffer.Append(next);
				continue;
			}
			break;
		}
		return doctype;
	}

	private HtmlToken DoctypePublicIdentifierAfter(HtmlDoctypeToken doctype)
	{
		char next = GetNext();
		if (next.IsSpaceCharacter())
		{
			return DoctypeBetween(doctype);
		}
		switch (next)
		{
		case '>':
			_state = HtmlParseMode.PCData;
			break;
		case '"':
			RaiseErrorOccurred(HtmlParseError.DoubleQuotationMarkUnexpected);
			doctype.SystemIdentifier = string.Empty;
			return DoctypeSystemIdentifierDoubleQuoted(doctype);
		case '\'':
			RaiseErrorOccurred(HtmlParseError.SingleQuotationMarkUnexpected);
			doctype.SystemIdentifier = string.Empty;
			return DoctypeSystemIdentifierSingleQuoted(doctype);
		case '\uffff':
			RaiseErrorOccurred(HtmlParseError.EOF);
			doctype.IsQuirksForced = true;
			Back();
			break;
		default:
			RaiseErrorOccurred(HtmlParseError.DoctypeInvalidCharacter);
			doctype.IsQuirksForced = true;
			return BogusDoctype(doctype);
		}
		return doctype;
	}

	private HtmlToken DoctypeBetween(HtmlDoctypeToken doctype)
	{
		switch (SkipSpaces())
		{
		case '>':
			_state = HtmlParseMode.PCData;
			break;
		case '"':
			doctype.SystemIdentifier = string.Empty;
			return DoctypeSystemIdentifierDoubleQuoted(doctype);
		case '\'':
			doctype.SystemIdentifier = string.Empty;
			return DoctypeSystemIdentifierSingleQuoted(doctype);
		case '\uffff':
			RaiseErrorOccurred(HtmlParseError.EOF);
			doctype.IsQuirksForced = true;
			Back();
			break;
		default:
			RaiseErrorOccurred(HtmlParseError.DoctypeInvalidCharacter);
			doctype.IsQuirksForced = true;
			return BogusDoctype(doctype);
		}
		return doctype;
	}

	private HtmlToken DoctypeSystem(HtmlDoctypeToken doctype)
	{
		char next = GetNext();
		if (next.IsSpaceCharacter())
		{
			_state = HtmlParseMode.PCData;
			return DoctypeSystemIdentifierBefore(doctype);
		}
		switch (next)
		{
		case '"':
			RaiseErrorOccurred(HtmlParseError.DoubleQuotationMarkUnexpected);
			doctype.SystemIdentifier = string.Empty;
			return DoctypeSystemIdentifierDoubleQuoted(doctype);
		case '\'':
			RaiseErrorOccurred(HtmlParseError.SingleQuotationMarkUnexpected);
			doctype.SystemIdentifier = string.Empty;
			return DoctypeSystemIdentifierSingleQuoted(doctype);
		case '>':
			RaiseErrorOccurred(HtmlParseError.TagClosedWrong);
			doctype.SystemIdentifier = FlushBuffer();
			doctype.IsQuirksForced = true;
			break;
		case '\uffff':
			RaiseErrorOccurred(HtmlParseError.EOF);
			doctype.IsQuirksForced = true;
			Back();
			break;
		default:
			RaiseErrorOccurred(HtmlParseError.DoctypeSystemInvalid);
			doctype.IsQuirksForced = true;
			return BogusDoctype(doctype);
		}
		return doctype;
	}

	private HtmlToken DoctypeSystemIdentifierBefore(HtmlDoctypeToken doctype)
	{
		switch (SkipSpaces())
		{
		case '"':
			doctype.SystemIdentifier = string.Empty;
			return DoctypeSystemIdentifierDoubleQuoted(doctype);
		case '\'':
			doctype.SystemIdentifier = string.Empty;
			return DoctypeSystemIdentifierSingleQuoted(doctype);
		case '>':
			_state = HtmlParseMode.PCData;
			RaiseErrorOccurred(HtmlParseError.TagClosedWrong);
			doctype.IsQuirksForced = true;
			doctype.SystemIdentifier = FlushBuffer();
			break;
		case '\uffff':
			RaiseErrorOccurred(HtmlParseError.EOF);
			doctype.IsQuirksForced = true;
			doctype.SystemIdentifier = FlushBuffer();
			Back();
			break;
		default:
			RaiseErrorOccurred(HtmlParseError.DoctypeInvalidCharacter);
			doctype.IsQuirksForced = true;
			return BogusDoctype(doctype);
		}
		return doctype;
	}

	private HtmlToken DoctypeSystemIdentifierDoubleQuoted(HtmlDoctypeToken doctype)
	{
		while (true)
		{
			char next = GetNext();
			switch (next)
			{
			case '"':
				doctype.SystemIdentifier = FlushBuffer();
				return DoctypeSystemIdentifierAfter(doctype);
			case '\0':
				RaiseErrorOccurred(HtmlParseError.Null);
				base.StringBuffer.Append('\ufffd');
				continue;
			case '>':
				_state = HtmlParseMode.PCData;
				RaiseErrorOccurred(HtmlParseError.TagClosedWrong);
				doctype.IsQuirksForced = true;
				doctype.SystemIdentifier = FlushBuffer();
				break;
			case '\uffff':
				RaiseErrorOccurred(HtmlParseError.EOF);
				doctype.IsQuirksForced = true;
				doctype.SystemIdentifier = FlushBuffer();
				Back();
				break;
			default:
				base.StringBuffer.Append(next);
				continue;
			}
			break;
		}
		return doctype;
	}

	private HtmlToken DoctypeSystemIdentifierSingleQuoted(HtmlDoctypeToken doctype)
	{
		while (true)
		{
			char next = GetNext();
			switch (next)
			{
			case '\'':
				doctype.SystemIdentifier = FlushBuffer();
				return DoctypeSystemIdentifierAfter(doctype);
			case '\0':
				RaiseErrorOccurred(HtmlParseError.Null);
				base.StringBuffer.Append('\ufffd');
				continue;
			case '>':
				_state = HtmlParseMode.PCData;
				RaiseErrorOccurred(HtmlParseError.TagClosedWrong);
				doctype.IsQuirksForced = true;
				doctype.SystemIdentifier = FlushBuffer();
				break;
			case '\uffff':
				RaiseErrorOccurred(HtmlParseError.EOF);
				doctype.IsQuirksForced = true;
				doctype.SystemIdentifier = FlushBuffer();
				Back();
				break;
			default:
				base.StringBuffer.Append(next);
				continue;
			}
			break;
		}
		return doctype;
	}

	private HtmlToken DoctypeSystemIdentifierAfter(HtmlDoctypeToken doctype)
	{
		switch (SkipSpaces())
		{
		case '>':
			_state = HtmlParseMode.PCData;
			break;
		case '\uffff':
			RaiseErrorOccurred(HtmlParseError.EOF);
			doctype.IsQuirksForced = true;
			Back();
			break;
		default:
			RaiseErrorOccurred(HtmlParseError.DoctypeInvalidCharacter);
			return BogusDoctype(doctype);
		}
		return doctype;
	}

	private HtmlToken BogusDoctype(HtmlDoctypeToken doctype)
	{
		while (true)
		{
			switch (GetNext())
			{
			default:
				continue;
			case '>':
				_state = HtmlParseMode.PCData;
				break;
			case '\uffff':
				Back();
				break;
			}
			break;
		}
		return doctype;
	}

	private HtmlToken ParseAttributes(HtmlTagToken tag)
	{
		AttributeState attributeState = AttributeState.BeforeName;
		char c = '"';
		char c2 = '\0';
		while (true)
		{
			switch (attributeState)
			{
			case AttributeState.BeforeName:
				c2 = SkipSpaces();
				switch (c2)
				{
				case '/':
					return TagSelfClosing(tag);
				case '>':
					return EmitTag(tag);
				default:
					if (c2.IsUppercaseAscii())
					{
						base.StringBuffer.Append(char.ToLower(c2));
						attributeState = AttributeState.Name;
						break;
					}
					switch (c2)
					{
					case '\0':
						RaiseErrorOccurred(HtmlParseError.Null);
						base.StringBuffer.Append('\ufffd');
						attributeState = AttributeState.Name;
						break;
					case '"':
					case '\'':
					case '<':
					case '=':
						RaiseErrorOccurred(HtmlParseError.AttributeNameInvalid);
						base.StringBuffer.Append(c2);
						attributeState = AttributeState.Name;
						break;
					default:
						base.StringBuffer.Append(c2);
						attributeState = AttributeState.Name;
						break;
					case '\uffff':
						return NewEof();
					}
					break;
				}
				break;
			case AttributeState.Name:
				c2 = GetNext();
				switch (c2)
				{
				case '=':
					tag.AddAttribute(FlushBuffer());
					attributeState = AttributeState.BeforeValue;
					break;
				case '>':
					tag.AddAttribute(FlushBuffer());
					return EmitTag(tag);
				default:
					if (c2.IsSpaceCharacter())
					{
						tag.AddAttribute(FlushBuffer());
						attributeState = AttributeState.AfterName;
						break;
					}
					if (c2 == '/')
					{
						tag.AddAttribute(FlushBuffer());
						return TagSelfClosing(tag);
					}
					if (c2.IsUppercaseAscii())
					{
						base.StringBuffer.Append(char.ToLower(c2));
						break;
					}
					switch (c2)
					{
					case '"':
					case '\'':
					case '<':
						RaiseErrorOccurred(HtmlParseError.AttributeNameInvalid);
						base.StringBuffer.Append(c2);
						break;
					case '\0':
						RaiseErrorOccurred(HtmlParseError.Null);
						base.StringBuffer.Append('\ufffd');
						break;
					default:
						base.StringBuffer.Append(c2);
						break;
					case '\uffff':
						return NewEof();
					}
					break;
				}
				break;
			case AttributeState.AfterName:
				c2 = SkipSpaces();
				switch (c2)
				{
				case '>':
					return EmitTag(tag);
				case '=':
					attributeState = AttributeState.BeforeValue;
					break;
				case '/':
					return TagSelfClosing(tag);
				default:
					if (c2.IsUppercaseAscii())
					{
						base.StringBuffer.Append(char.ToLower(c2));
						attributeState = AttributeState.Name;
						break;
					}
					switch (c2)
					{
					case '"':
					case '\'':
					case '<':
						RaiseErrorOccurred(HtmlParseError.AttributeNameInvalid);
						base.StringBuffer.Append(c2);
						attributeState = AttributeState.Name;
						break;
					case '\0':
						RaiseErrorOccurred(HtmlParseError.Null);
						base.StringBuffer.Append('\ufffd');
						attributeState = AttributeState.Name;
						break;
					default:
						base.StringBuffer.Append(c2);
						attributeState = AttributeState.Name;
						break;
					case '\uffff':
						return NewEof();
					}
					break;
				}
				break;
			case AttributeState.BeforeValue:
				c2 = SkipSpaces();
				switch (c2)
				{
				case '"':
				case '\'':
					attributeState = AttributeState.QuotedValue;
					c = c2;
					break;
				case '&':
					attributeState = AttributeState.UnquotedValue;
					break;
				case '>':
					RaiseErrorOccurred(HtmlParseError.TagClosedWrong);
					return EmitTag(tag);
				case '<':
				case '=':
				case '`':
					RaiseErrorOccurred(HtmlParseError.AttributeValueInvalid);
					base.StringBuffer.Append(c2);
					attributeState = AttributeState.UnquotedValue;
					c2 = GetNext();
					break;
				case '\0':
					RaiseErrorOccurred(HtmlParseError.Null);
					base.StringBuffer.Append('\ufffd');
					attributeState = AttributeState.UnquotedValue;
					c2 = GetNext();
					break;
				default:
					base.StringBuffer.Append(c2);
					attributeState = AttributeState.UnquotedValue;
					c2 = GetNext();
					break;
				case '\uffff':
					return NewEof();
				}
				break;
			case AttributeState.QuotedValue:
				c2 = GetNext();
				if (c2 == c)
				{
					tag.SetAttributeValue(FlushBuffer());
					attributeState = AttributeState.AfterValue;
					break;
				}
				switch (c2)
				{
				case '&':
					AppendCharacterReference(GetNext(), c);
					break;
				case '\0':
					RaiseErrorOccurred(HtmlParseError.Null);
					base.StringBuffer.Append('\ufffd');
					break;
				default:
					base.StringBuffer.Append(c2);
					break;
				case '\uffff':
					return NewEof();
				}
				break;
			case AttributeState.UnquotedValue:
				if (c2 == '>')
				{
					tag.SetAttributeValue(FlushBuffer());
					return EmitTag(tag);
				}
				if (c2.IsSpaceCharacter())
				{
					tag.SetAttributeValue(FlushBuffer());
					attributeState = AttributeState.BeforeName;
					break;
				}
				switch (c2)
				{
				case '&':
					AppendCharacterReference(GetNext(), '>');
					c2 = GetNext();
					break;
				case '\0':
					RaiseErrorOccurred(HtmlParseError.Null);
					base.StringBuffer.Append('\ufffd');
					c2 = GetNext();
					break;
				case '"':
				case '\'':
				case '<':
				case '=':
				case '`':
					RaiseErrorOccurred(HtmlParseError.AttributeValueInvalid);
					base.StringBuffer.Append(c2);
					c2 = GetNext();
					break;
				default:
					base.StringBuffer.Append(c2);
					c2 = GetNext();
					break;
				case '\uffff':
					return NewEof();
				}
				break;
			case AttributeState.AfterValue:
				c2 = GetNext();
				if (c2 == '>')
				{
					return EmitTag(tag);
				}
				if (c2.IsSpaceCharacter())
				{
					attributeState = AttributeState.BeforeName;
					break;
				}
				switch (c2)
				{
				case '/':
					return TagSelfClosing(tag);
				case '\uffff':
					return NewEof();
				default:
					RaiseErrorOccurred(HtmlParseError.AttributeNameExpected);
					Back();
					attributeState = AttributeState.BeforeName;
					break;
				}
				break;
			}
		}
	}

	private HtmlToken ScriptData(char c)
	{
		int length = _lastStartTag.Length;
		int length2 = TagNames.Script.Length;
		ScriptState scriptState = ScriptState.Normal;
		int num = 0;
		while (true)
		{
			switch (scriptState)
			{
			case ScriptState.Normal:
				switch (c)
				{
				case '\0':
					RaiseErrorOccurred(HtmlParseError.Null);
					base.StringBuffer.Append('\ufffd');
					break;
				case '<':
					base.StringBuffer.Append('<');
					scriptState = ScriptState.OpenTag;
					goto end_IL_001c;
				case '\uffff':
					Back();
					return NewCharacter();
				default:
					base.StringBuffer.Append(c);
					break;
				}
				c = GetNext();
				break;
			case ScriptState.OpenTag:
				c = GetNext();
				scriptState = c switch
				{
					'/' => ScriptState.EndTag, 
					'!' => ScriptState.StartEscape, 
					_ => ScriptState.Normal, 
				};
				break;
			case ScriptState.StartEscape:
				base.StringBuffer.Append('!');
				c = GetNext();
				scriptState = ((c == '-') ? ScriptState.StartEscapeDash : ScriptState.Normal);
				break;
			case ScriptState.StartEscapeDash:
				c = GetNext();
				base.StringBuffer.Append('-');
				if (c == '-')
				{
					base.StringBuffer.Append('-');
					scriptState = ScriptState.EscapedDashDash;
				}
				else
				{
					scriptState = ScriptState.Normal;
				}
				break;
			case ScriptState.EndTag:
			{
				c = GetNext();
				num = base.StringBuffer.Append('/').Length;
				HtmlTagToken htmlTagToken = NewTagClose();
				while (c.IsLetter())
				{
					base.StringBuffer.Append(c);
					c = GetNext();
					bool flag = c.IsSpaceCharacter();
					bool flag2 = c == '>';
					bool flag3 = c == '/';
					if (base.StringBuffer.Length - num == length && (flag || flag2 || flag3) && base.StringBuffer.ToString(num, length).Isi(_lastStartTag))
					{
						if (num > 2)
						{
							Back(3 + length);
							base.StringBuffer.Remove(num - 2, length + 2);
							return NewCharacter();
						}
						base.StringBuffer.Clear();
						if (flag)
						{
							htmlTagToken.Name = _lastStartTag;
							return ParseAttributes(htmlTagToken);
						}
						if (flag3)
						{
							htmlTagToken.Name = _lastStartTag;
							return TagSelfClosing(htmlTagToken);
						}
						if (flag2)
						{
							htmlTagToken.Name = _lastStartTag;
							return EmitTag(htmlTagToken);
						}
					}
				}
				scriptState = ScriptState.Normal;
				break;
			}
			case ScriptState.Escaped:
				switch (c)
				{
				case '-':
					base.StringBuffer.Append('-');
					c = GetNext();
					scriptState = ScriptState.EscapedDash;
					break;
				case '<':
					c = GetNext();
					scriptState = ScriptState.EscapedOpenTag;
					break;
				case '\0':
					RaiseErrorOccurred(HtmlParseError.Null);
					base.StringBuffer.Append('\ufffd');
					c = GetNext();
					break;
				case '\uffff':
					Back();
					return NewCharacter();
				default:
					scriptState = ScriptState.Normal;
					break;
				}
				break;
			case ScriptState.EscapedDash:
				switch (c)
				{
				case '-':
					base.StringBuffer.Append('-');
					scriptState = ScriptState.EscapedDashDash;
					goto end_IL_001c;
				case '<':
					c = GetNext();
					scriptState = ScriptState.EscapedOpenTag;
					goto end_IL_001c;
				case '\0':
					RaiseErrorOccurred(HtmlParseError.Null);
					base.StringBuffer.Append('\ufffd');
					break;
				case '\uffff':
					Back();
					return NewCharacter();
				default:
					base.StringBuffer.Append(c);
					break;
				}
				c = GetNext();
				scriptState = ScriptState.Escaped;
				break;
			case ScriptState.EscapedDashDash:
				c = GetNext();
				switch (c)
				{
				case '-':
					base.StringBuffer.Append('-');
					break;
				case '<':
					c = GetNext();
					scriptState = ScriptState.EscapedOpenTag;
					break;
				case '>':
					base.StringBuffer.Append('>');
					c = GetNext();
					scriptState = ScriptState.Normal;
					break;
				case '\0':
					RaiseErrorOccurred(HtmlParseError.Null);
					base.StringBuffer.Append('\ufffd');
					c = GetNext();
					scriptState = ScriptState.Escaped;
					break;
				case '\uffff':
					return NewCharacter();
				default:
					base.StringBuffer.Append(c);
					c = GetNext();
					scriptState = ScriptState.Escaped;
					break;
				}
				break;
			case ScriptState.EscapedOpenTag:
				if (c == '/')
				{
					c = GetNext();
					scriptState = ScriptState.EscapedEndTag;
				}
				else if (c.IsLetter())
				{
					num = base.StringBuffer.Append('<').Length;
					base.StringBuffer.Append(c);
					scriptState = ScriptState.StartDoubleEscape;
				}
				else
				{
					base.StringBuffer.Append('<');
					scriptState = ScriptState.Escaped;
				}
				break;
			case ScriptState.EscapedEndTag:
				num = base.StringBuffer.Append('<').Append('/').Length;
				if (c.IsLetter())
				{
					base.StringBuffer.Append(c);
					scriptState = ScriptState.EscapedNameEndTag;
				}
				else
				{
					scriptState = ScriptState.Escaped;
				}
				break;
			case ScriptState.EscapedNameEndTag:
				c = GetNext();
				if (base.StringBuffer.Length - num == length2 && (c == '/' || c == '>' || c.IsSpaceCharacter()) && base.StringBuffer.ToString(num, length2).Isi(TagNames.Script))
				{
					Back(length2 + 3);
					base.StringBuffer.Remove(num - 2, length2 + 2);
					return NewCharacter();
				}
				if (!c.IsLetter())
				{
					scriptState = ScriptState.Escaped;
				}
				else
				{
					base.StringBuffer.Append(c);
				}
				break;
			case ScriptState.StartDoubleEscape:
				c = GetNext();
				if (base.StringBuffer.Length - num == length2 && (c == '/' || c == '>' || c.IsSpaceCharacter()))
				{
					bool num3 = base.StringBuffer.ToString(num, length2).Isi(TagNames.Script);
					base.StringBuffer.Append(c);
					c = GetNext();
					scriptState = (num3 ? ScriptState.EscapedDouble : ScriptState.Escaped);
				}
				else if (c.IsLetter())
				{
					base.StringBuffer.Append(c);
				}
				else
				{
					scriptState = ScriptState.Escaped;
				}
				break;
			case ScriptState.EscapedDouble:
				switch (c)
				{
				case '-':
					base.StringBuffer.Append('-');
					c = GetNext();
					scriptState = ScriptState.EscapedDoubleDash;
					goto end_IL_001c;
				case '<':
					base.StringBuffer.Append('<');
					c = GetNext();
					scriptState = ScriptState.EscapedDoubleOpenTag;
					goto end_IL_001c;
				case '\0':
					RaiseErrorOccurred(HtmlParseError.Null);
					base.StringBuffer.Append('\ufffd');
					break;
				case '\uffff':
					RaiseErrorOccurred(HtmlParseError.EOF);
					Back();
					return NewCharacter();
				}
				base.StringBuffer.Append(c);
				c = GetNext();
				break;
			case ScriptState.EscapedDoubleDash:
				switch (c)
				{
				case '-':
					base.StringBuffer.Append('-');
					scriptState = ScriptState.EscapedDoubleDashDash;
					goto end_IL_001c;
				case '<':
					base.StringBuffer.Append('<');
					c = GetNext();
					scriptState = ScriptState.EscapedDoubleOpenTag;
					goto end_IL_001c;
				case '\0':
					RaiseErrorOccurred(HtmlParseError.Null);
					c = '\ufffd';
					break;
				case '\uffff':
					RaiseErrorOccurred(HtmlParseError.EOF);
					Back();
					return NewCharacter();
				}
				scriptState = ScriptState.EscapedDouble;
				break;
			case ScriptState.EscapedDoubleDashDash:
				c = GetNext();
				switch (c)
				{
				case '-':
					base.StringBuffer.Append('-');
					break;
				case '<':
					base.StringBuffer.Append('<');
					c = GetNext();
					scriptState = ScriptState.EscapedDoubleOpenTag;
					break;
				case '>':
					base.StringBuffer.Append('>');
					c = GetNext();
					scriptState = ScriptState.Normal;
					break;
				case '\0':
					RaiseErrorOccurred(HtmlParseError.Null);
					base.StringBuffer.Append('\ufffd');
					c = GetNext();
					scriptState = ScriptState.EscapedDouble;
					break;
				case '\uffff':
					RaiseErrorOccurred(HtmlParseError.EOF);
					Back();
					return NewCharacter();
				default:
					base.StringBuffer.Append(c);
					c = GetNext();
					scriptState = ScriptState.EscapedDouble;
					break;
				}
				break;
			case ScriptState.EscapedDoubleOpenTag:
				if (c == '/')
				{
					num = base.StringBuffer.Append('/').Length;
					scriptState = ScriptState.EndDoubleEscape;
				}
				else
				{
					scriptState = ScriptState.EscapedDouble;
				}
				break;
			case ScriptState.EndDoubleEscape:
				{
					c = GetNext();
					if (base.StringBuffer.Length - num == length2 && (c.IsSpaceCharacter() || c == '/' || c == '>'))
					{
						bool num2 = base.StringBuffer.ToString(num, length2).Isi(TagNames.Script);
						base.StringBuffer.Append(c);
						c = GetNext();
						scriptState = (num2 ? ScriptState.Escaped : ScriptState.EscapedDouble);
					}
					else if (c.IsLetter())
					{
						base.StringBuffer.Append(c);
					}
					else
					{
						scriptState = ScriptState.EscapedDouble;
					}
					break;
				}
				end_IL_001c:
				break;
			}
		}
	}

	private HtmlToken NewCharacter()
	{
		string name = FlushBuffer();
		return new HtmlToken(HtmlTokenType.Character, _position, name);
	}

	private HtmlToken NewComment()
	{
		string name = FlushBuffer();
		return new HtmlToken(HtmlTokenType.Comment, _position, name);
	}

	private HtmlToken NewEof()
	{
		return new HtmlToken(HtmlTokenType.EndOfFile, _position);
	}

	private HtmlDoctypeToken NewDoctype(bool quirksForced)
	{
		return new HtmlDoctypeToken(quirksForced, _position);
	}

	private HtmlTagToken NewTagOpen()
	{
		return new HtmlTagToken(HtmlTokenType.StartTag, _position);
	}

	private HtmlTagToken NewTagClose()
	{
		return new HtmlTagToken(HtmlTokenType.EndTag, _position);
	}

	private void RaiseErrorOccurred(HtmlParseError code)
	{
		RaiseErrorOccurred(code, GetCurrentPosition());
	}

	private HtmlToken CreateIfAppropriate(char c)
	{
		bool flag = c.IsSpaceCharacter();
		bool flag2 = c == '>';
		bool flag3 = c == '/';
		if (base.StringBuffer.Length == _lastStartTag.Length && (flag || flag2 || flag3) && base.StringBuffer.ToString().Is(_lastStartTag))
		{
			HtmlTagToken htmlTagToken = NewTagClose();
			base.StringBuffer.Clear();
			if (flag)
			{
				htmlTagToken.Name = _lastStartTag;
				return ParseAttributes(htmlTagToken);
			}
			if (flag3)
			{
				htmlTagToken.Name = _lastStartTag;
				return TagSelfClosing(htmlTagToken);
			}
			if (flag2)
			{
				htmlTagToken.Name = _lastStartTag;
				return EmitTag(htmlTagToken);
			}
		}
		return null;
	}

	private HtmlToken EmitTag(HtmlTagToken tag)
	{
		List<KeyValuePair<string, string>> attributes = tag.Attributes;
		_state = HtmlParseMode.PCData;
		switch (tag.Type)
		{
		case HtmlTokenType.StartTag:
		{
			for (int num = attributes.Count - 1; num > 0; num--)
			{
				for (int num2 = num - 1; num2 >= 0; num2--)
				{
					if (attributes[num2].Key == attributes[num].Key)
					{
						attributes.RemoveAt(num);
						RaiseErrorOccurred(HtmlParseError.AttributeDuplicateOmitted, tag.Position);
						break;
					}
				}
			}
			_lastStartTag = tag.Name;
			break;
		}
		case HtmlTokenType.EndTag:
			if (tag.IsSelfClosing)
			{
				RaiseErrorOccurred(HtmlParseError.EndTagCannotBeSelfClosed, tag.Position);
			}
			if (attributes.Count != 0)
			{
				RaiseErrorOccurred(HtmlParseError.EndTagCannotHaveAttributes, tag.Position);
			}
			break;
		}
		return tag;
	}
}
