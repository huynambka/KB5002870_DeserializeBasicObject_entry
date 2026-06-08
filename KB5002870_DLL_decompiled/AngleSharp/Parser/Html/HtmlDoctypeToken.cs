using System;
using AngleSharp.Extensions;

namespace AngleSharp.Parser.Html;

internal sealed class HtmlDoctypeToken : HtmlToken
{
	private bool _quirks;

	private string _publicIdentifier;

	private string _systemIdentifier;

	public bool IsQuirksForced
	{
		get
		{
			return _quirks;
		}
		set
		{
			_quirks = value;
		}
	}

	public bool IsPublicIdentifierMissing => _publicIdentifier == null;

	public bool IsSystemIdentifierMissing => _systemIdentifier == null;

	public string PublicIdentifier
	{
		get
		{
			return _publicIdentifier ?? string.Empty;
		}
		set
		{
			_publicIdentifier = value;
		}
	}

	public string SystemIdentifier
	{
		get
		{
			return _systemIdentifier ?? string.Empty;
		}
		set
		{
			_systemIdentifier = value;
		}
	}

	public bool IsLimitedQuirks
	{
		get
		{
			if (PublicIdentifier.StartsWith("-//W3C//DTD XHTML 1.0 Frameset//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//W3C//DTD XHTML 1.0 Transitional//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (SystemIdentifier.StartsWith("-//W3C//DTD HTML 4.01 Frameset//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (SystemIdentifier.StartsWith("-//W3C//DTD HTML 4.01 Transitional//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return false;
		}
	}

	public bool IsFullQuirks
	{
		get
		{
			if (IsQuirksForced)
			{
				return true;
			}
			if (!base.Name.Is("html"))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("+//Silmaril//dtd html Pro v0r11 19970101//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//AdvaSoft Ltd//DTD HTML 3.0 asWedit + extensions//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//AS//DTD HTML 3.0 asWedit + extensions//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//IETF//DTD HTML 2.0 Level 1//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//IETF//DTD HTML 2.0 Level 2//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//IETF//DTD HTML 2.0 Strict Level 1//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//IETF//DTD HTML 2.0 Strict Level 2//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//IETF//DTD HTML 2.0 Strict//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//IETF//DTD HTML 2.0//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//IETF//DTD HTML 2.1E//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//IETF//DTD HTML 3.0//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//IETF//DTD HTML 3.2 Final//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//IETF//DTD HTML 3.2//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//IETF//DTD HTML 3//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//IETF//DTD HTML Level 0//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//IETF//DTD HTML Level 1//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//IETF//DTD HTML Level 2//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//IETF//DTD HTML Level 3//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//IETF//DTD HTML Strict Level 0//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//IETF//DTD HTML Strict Level 1//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//IETF//DTD HTML Strict Level 2//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//IETF//DTD HTML Strict Level 3//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//IETF//DTD HTML Strict//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//IETF//DTD HTML//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//Metrius//DTD Metrius Presentational//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//Microsoft//DTD Internet Explorer 2.0 HTML Strict//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//Microsoft//DTD Internet Explorer 2.0 HTML//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//Microsoft//DTD Internet Explorer 2.0 Tables//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//Microsoft//DTD Internet Explorer 3.0 HTML Strict//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//Microsoft//DTD Internet Explorer 3.0 HTML//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//Microsoft//DTD Internet Explorer 3.0 Tables//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//Netscape Comm. Corp.//DTD HTML//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//Netscape Comm. Corp.//DTD Strict HTML//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//O'Reilly and Associates//DTD HTML 2.0//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//O'Reilly and Associates//DTD HTML Extended 1.0//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//O'Reilly and Associates//DTD HTML Extended Relaxed 1.0//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//SoftQuad Software//DTD HoTMetaL PRO 6.0::19990601::extensions to HTML 4.0//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//SoftQuad//DTD HoTMetaL PRO 4.0::19971010::extensions to HTML 4.0//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//Spyglass//DTD HTML 2.0 Extended//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//SQ//DTD HTML 2.0 HoTMetaL + extensions//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//Sun Microsystems Corp.//DTD HotJava HTML//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//Sun Microsystems Corp.//DTD HotJava Strict HTML//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//W3C//DTD HTML 3 1995-03-24//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//W3C//DTD HTML 3.2 Draft//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//W3C//DTD HTML 3.2 Final//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//W3C//DTD HTML 3.2//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//W3C//DTD HTML 3.2S Draft//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//W3C//DTD HTML 4.0 Frameset//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//W3C//DTD HTML 4.0 Transitional//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//W3C//DTD HTML Experimental 19960712//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//W3C//DTD HTML Experimental 970421//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//W3C//DTD W3 HTML//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//W3O//DTD W3 HTML 3.0//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.Isi("-//W3O//DTD W3 HTML Strict 3.0//EN//"))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//WebTechs//DTD Mozilla HTML 2.0//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.StartsWith("-//WebTechs//DTD Mozilla HTML//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (PublicIdentifier.Isi("-/W3C/DTD HTML 4.0 Transitional/EN"))
			{
				return true;
			}
			if (PublicIdentifier.Isi("HTML"))
			{
				return true;
			}
			if (SystemIdentifier.Equals("http://www.ibm.com/data/dtd/v11/ibmxhtml1-transitional.dtd", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (IsSystemIdentifierMissing && PublicIdentifier.StartsWith("-//W3C//DTD HTML 4.01 Frameset//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (IsSystemIdentifierMissing && PublicIdentifier.StartsWith("-//W3C//DTD HTML 4.01 Transitional//", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return false;
		}
	}

	public bool IsValid
	{
		get
		{
			if (base.Name.Is("html"))
			{
				if (IsPublicIdentifierMissing)
				{
					if (!IsSystemIdentifierMissing)
					{
						return SystemIdentifier.Is("about:legacy-compat");
					}
					return true;
				}
				if (PublicIdentifier.Is("-//W3C//DTD HTML 4.0//EN"))
				{
					if (!IsSystemIdentifierMissing)
					{
						return SystemIdentifier.Is("http://www.w3.org/TR/REC-html40/strict.dtd");
					}
					return true;
				}
				if (PublicIdentifier.Is("-//W3C//DTD HTML 4.01//EN"))
				{
					if (!IsSystemIdentifierMissing)
					{
						return SystemIdentifier.Is("http://www.w3.org/TR/html4/strict.dtd");
					}
					return true;
				}
				if (PublicIdentifier.Is("-//W3C//DTD XHTML 1.0 Strict//EN"))
				{
					return SystemIdentifier.Is("http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd");
				}
				if (PublicIdentifier.Is("-//W3C//DTD XHTML 1.1//EN"))
				{
					return SystemIdentifier.Is("http://www.w3.org/TR/xhtml11/DTD/xhtml11.dtd");
				}
				return false;
			}
			return false;
		}
	}

	public HtmlDoctypeToken(bool quirksForced, TextPosition position)
		: base(HtmlTokenType.Doctype, position)
	{
		_publicIdentifier = null;
		_systemIdentifier = null;
		_quirks = quirksForced;
	}
}
