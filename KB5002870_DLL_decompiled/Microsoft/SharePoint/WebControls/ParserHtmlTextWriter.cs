using System.Globalization;
using System.IO;
using System.Web.UI;

namespace Microsoft.SharePoint.WebControls;

internal sealed class ParserHtmlTextWriter : HtmlTextWriter
{
	private bool _writingForm;

	private string _formAction;

	private string _formEnctype;

	private bool _writingHead;

	private bool _writingStyle;

	private StringWriter _stringCss;

	public string FormAction => _formAction;

	public string FormEnctype => _formEnctype;

	public string StyleSheet => _stringCss.ToString();

	public ParserHtmlTextWriter(TextWriter writer)
		: base(writer)
	{
		_stringCss = new StringWriter(CultureInfo.CurrentCulture);
	}

	public override void RenderBeginTag(HtmlTextWriterTag tagKey)
	{
		base.RenderBeginTag(tagKey);
		if (HtmlTextWriterTag.Head == tagKey)
		{
			_writingHead = true;
		}
		else if (HtmlTextWriterTag.Style == tagKey)
		{
			_writingStyle = true;
		}
	}

	public override void RenderEndTag()
	{
		if (HtmlTextWriterTag.Head == base.TagKey)
		{
			_writingHead = false;
		}
		else if (HtmlTextWriterTag.Style == base.TagKey)
		{
			_writingStyle = false;
		}
		base.RenderEndTag();
	}

	public override void WriteBeginTag(string tagName)
	{
		base.WriteBeginTag(tagName);
		_writingForm = "form" == tagName;
		if (!_writingHead)
		{
			_writingHead = "head" == tagName;
		}
		if (!_writingStyle)
		{
			_writingStyle = "style" == tagName;
		}
	}

	public override void WriteEndTag(string tagName)
	{
		base.WriteEndTag(tagName);
		_writingForm = false;
		if (_writingHead && "head" == tagName)
		{
			_writingHead = false;
		}
		if (_writingStyle && "style" == tagName)
		{
			_writingStyle = false;
		}
	}

	public override void Write(string s)
	{
		base.Write(s);
		if (_writingHead && _writingStyle)
		{
			_stringCss.Write(s);
		}
	}

	public override void Write(char c)
	{
		base.Write(c);
		if (_writingHead && _writingStyle)
		{
			_stringCss.Write(c);
		}
	}

	public override void WriteLine(string s)
	{
		base.WriteLine(s);
		if (_writingHead && _writingStyle)
		{
			_stringCss.WriteLine(s);
		}
	}

	public override void WriteAttribute(string name, string value, bool fEncode)
	{
		base.WriteAttribute(name, value, fEncode);
		if (_writingForm)
		{
			if (name == "action")
			{
				_formAction = value;
			}
			else if (name == "enctype")
			{
				_formEnctype = value;
			}
		}
	}
}
