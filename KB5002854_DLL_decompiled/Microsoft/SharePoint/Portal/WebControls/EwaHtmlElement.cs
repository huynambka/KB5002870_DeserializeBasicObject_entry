using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class EwaHtmlElement
{
	internal static class ElementType
	{
		internal const string Anchor = "a";

		internal const string Button = "button";

		internal const string Div = "div";

		internal const string Image = "img";

		internal const string Input = "input";

		internal const string Literal = "Literal";

		internal const string Span = "span";

		internal const string Sub = "sub";

		internal const string Sup = "sup";

		internal const string Table = "table";

		internal const string TableCell = "td";

		internal const string TableColumn = "col";

		internal const string TableColumnGroup = "colgroup";

		internal const string TableRow = "tr";
	}

	internal sealed class EwaHtmlElementCollection : Collection<EwaHtmlElement>
	{
		private EwaHtmlElement m_parent;

		internal EwaHtmlElementCollection(EwaHtmlElement parent)
		{
			m_parent = parent;
		}

		protected override void ClearItems()
		{
			foreach (EwaHtmlElement item in base.Items)
			{
				item.Parent = null;
			}
			base.ClearItems();
		}

		protected override void InsertItem(int index, EwaHtmlElement item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (item.Parent != null)
			{
				item.Parent.Controls.Remove(item);
			}
			item.Parent = m_parent;
			base.InsertItem(index, item);
		}

		protected override void RemoveItem(int index)
		{
			base.Items[index].Parent = null;
			base.RemoveItem(index);
		}

		protected override void SetItem(int index, EwaHtmlElement item)
		{
			RemoveAt(index);
			InsertItem(index, item);
		}
	}

	private static class Constants
	{
		internal const string StylePrefix = " style=\"";

		internal const string StyleSuffix = "\"";

		internal const string ClassPrefix = " class=\"";

		internal const string ClassSuffix = "\"";
	}

	private StringBuilder m_styleBuilder = new StringBuilder();

	private StringBuilder m_attributesBuilder = new StringBuilder();

	private StringBuilder m_cssClassBuilder = new StringBuilder();

	private EwaHtmlElementCollection m_controls;

	private string m_innerText = string.Empty;

	private string m_tagName;

	private EwaHtmlElement m_parent;

	internal string InnerText
	{
		get
		{
			return m_innerText;
		}
		set
		{
			m_innerText = value;
		}
	}

	internal EwaHtmlElementCollection Controls
	{
		get
		{
			if (m_controls == null)
			{
				m_controls = new EwaHtmlElementCollection(this);
			}
			return m_controls;
		}
	}

	internal EwaHtmlElement Parent
	{
		get
		{
			return m_parent;
		}
		private set
		{
			m_parent = value;
		}
	}

	internal EwaHtmlElement(string tagName)
	{
		m_tagName = tagName;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (StringWriter writer = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
		{
			using HtmlTextWriter output = new HtmlTextWriter(writer);
			Write(output);
		}
		return stringBuilder.ToString();
	}

	internal static void BuildStyleNoEncode(string key, string value, string valueSuffix, StringBuilder strBuilder)
	{
		strBuilder.Append(key);
		strBuilder.Append(':');
		strBuilder.Append(value);
		strBuilder.Append(valueSuffix);
		strBuilder.Append(';');
	}

	internal static void BuildStyleNoEncode(string key, string value, StringBuilder strBuilder)
	{
		strBuilder.Append(key);
		strBuilder.Append(':');
		strBuilder.Append(value);
		strBuilder.Append(';');
	}

	internal bool IsEmptyHtmlTag()
	{
		if (!(m_tagName == "img") && !(m_tagName == "colgroup"))
		{
			return m_tagName == "input";
		}
		return true;
	}

	internal void Write(HtmlTextWriter output, bool compactCloseTag)
	{
		if (string.IsNullOrEmpty(InnerText) && Controls.Count == 0 && (compactCloseTag || IsEmptyHtmlTag()))
		{
			WriteBeginTag(output, compactCloseTag: true);
			return;
		}
		WriteBeginTag(output);
		WriteChild(output);
		WriteEndTag(output);
	}

	internal void Write(HtmlTextWriter output)
	{
		Write(output, compactCloseTag: false);
	}

	internal void WriteBeginTag(HtmlTextWriter output)
	{
		WriteBeginTag(output, compactCloseTag: false);
	}

	internal void WriteChild(HtmlTextWriter output)
	{
		if (Controls.Count > 0)
		{
			foreach (EwaHtmlElement control in Controls)
			{
				control.Write(output);
			}
		}
		if (!string.IsNullOrEmpty(InnerText))
		{
			output.Write(InnerText);
		}
	}

	internal void WriteEndTag(HtmlTextWriter output)
	{
		if (!(m_tagName == "Literal"))
		{
			output.Write('<');
			output.Write('/');
			output.Write(m_tagName);
			output.Write('>');
		}
	}

	internal void AddStyleListNoEncode(string styleList)
	{
		m_styleBuilder.Append(styleList);
	}

	internal void AddStyleNoEncode(string key, string value, string valueSuffix)
	{
		BuildStyleNoEncode(key, value, valueSuffix, m_styleBuilder);
	}

	internal void AddStyleNoEncode(string key, string value)
	{
		BuildStyleNoEncode(key, value, m_styleBuilder);
	}

	internal void AddAttributeNoEncode(string key, string value)
	{
		AddAttributeNoEncode(key, value, null);
	}

	internal void AddAttributeNoEncode(string key, string value, string valueSuffix)
	{
		if (m_attributesBuilder.Length > 0)
		{
			m_attributesBuilder.Append(' ');
		}
		m_attributesBuilder.Append(key);
		m_attributesBuilder.Append('=');
		m_attributesBuilder.Append('"');
		m_attributesBuilder.Append(value);
		if (!string.IsNullOrEmpty(valueSuffix))
		{
			m_attributesBuilder.Append(valueSuffix);
		}
		m_attributesBuilder.Append('"');
	}

	internal void CloneAttributes(EwaHtmlElement source)
	{
		if (source.m_attributesBuilder.Length != 0)
		{
			if (m_attributesBuilder.Length > 0)
			{
				m_attributesBuilder.Append(' ');
			}
			m_attributesBuilder.Append(source.m_attributesBuilder.ToString());
		}
	}

	internal void CloneCssClasses(EwaHtmlElement source)
	{
		if (source.m_cssClassBuilder.Length != 0)
		{
			AddCssClass(source.m_cssClassBuilder.ToString());
		}
	}

	internal void AddCssClass(string value)
	{
		if (m_cssClassBuilder.Length > 0)
		{
			m_cssClassBuilder.Append(' ');
		}
		m_cssClassBuilder.Append(value);
	}

	internal void Clear()
	{
		m_attributesBuilder.Length = 0;
		m_cssClassBuilder.Length = 0;
		m_styleBuilder.Length = 0;
		Controls.Clear();
		InnerText = string.Empty;
	}

	private void WriteBeginTag(HtmlTextWriter output, bool compactCloseTag)
	{
		if (!(m_tagName == "Literal"))
		{
			output.Write('<');
			output.Write(m_tagName);
			if (m_attributesBuilder.Length > 0)
			{
				output.Write(' ');
				output.Write(m_attributesBuilder.ToString());
			}
			if (m_cssClassBuilder.Length > 0)
			{
				output.Write(" class=\"");
				output.Write(m_cssClassBuilder.ToString());
				output.Write("\"");
			}
			if (m_styleBuilder.Length > 0)
			{
				output.Write(" style=\"");
				output.Write(m_styleBuilder.ToString());
				output.Write("\"");
			}
			if (compactCloseTag)
			{
				output.Write(' ');
				output.Write('/');
			}
			output.Write('>');
		}
	}
}
