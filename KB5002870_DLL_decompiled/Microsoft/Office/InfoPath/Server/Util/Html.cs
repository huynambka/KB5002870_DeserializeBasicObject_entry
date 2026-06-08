using System;
using System.Collections.Generic;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class Html
{
	internal struct ElementInformation
	{
		internal string Name;

		internal ElementType ElementType;

		internal ElementInformation(string name, ElementType elementType)
		{
			Name = name;
			ElementType = elementType;
		}
	}

	internal enum ElementType
	{
		Inline,
		NonClosing,
		Other
	}

	internal struct AttributeInformation
	{
		internal string Name;

		internal bool IsUrl;

		internal bool IsScript;

		internal bool Encode;

		internal bool DropFromHtml;

		internal AttributeInformation(string name, bool encode, bool isUrl, bool isScript, bool dropFromHtml)
		{
			Name = name;
			Encode = encode;
			IsUrl = isUrl;
			IsScript = isScript;
			DropFromHtml = dropFromHtml;
		}
	}

	private static ElementInformation[] _elementNameLookupArray;

	private static AttributeInformation[] _attributeNameLookupArray;

	private static Dictionary<string, HtmlElement> _elementKeyLookupTable;

	private static Dictionary<string, HtmlAttribute> _attributeKeyLookupTable;

	internal static Dictionary<string, HtmlAttribute> AttributeKeyLookupTable => _attributeKeyLookupTable;

	internal static Dictionary<string, HtmlElement> ElementKeyLookupTable => _elementKeyLookupTable;

	static Html()
	{
		_elementKeyLookupTable = new Dictionary<string, HtmlElement>(88, StringComparer.OrdinalIgnoreCase);
		_elementNameLookupArray = new ElementInformation[88];
		RegisterElement("a", HtmlElement.A, ElementType.Inline);
		RegisterElement("acronym", HtmlElement.Acronym, ElementType.Inline);
		RegisterElement("address", HtmlElement.Address, ElementType.Other);
		RegisterElement("area", HtmlElement.Area, ElementType.NonClosing);
		RegisterElement("b", HtmlElement.B, ElementType.Inline);
		RegisterElement("base", HtmlElement.Base, ElementType.NonClosing);
		RegisterElement("basefont", HtmlElement.BaseFont, ElementType.NonClosing);
		RegisterElement("big", HtmlElement.Big, ElementType.Inline);
		RegisterElement("blockquote", HtmlElement.BlockQuote, ElementType.Other);
		RegisterElement("body", HtmlElement.Body, ElementType.Other);
		RegisterElement("br", HtmlElement.BR, ElementType.NonClosing);
		RegisterElement("button", HtmlElement.Button, ElementType.Inline);
		RegisterElement("caption", HtmlElement.Caption, ElementType.Other);
		RegisterElement("center", HtmlElement.Center, ElementType.Other);
		RegisterElement("cite", HtmlElement.Cite, ElementType.Inline);
		RegisterElement("code", HtmlElement.Code, ElementType.Inline);
		RegisterElement("col", HtmlElement.Col, ElementType.NonClosing);
		RegisterElement("colgroup", HtmlElement.ColGroup, ElementType.Other);
		RegisterElement("del", HtmlElement.Del, ElementType.Inline);
		RegisterElement("dd", HtmlElement.DD, ElementType.Inline);
		RegisterElement("dir", HtmlElement.Dir, ElementType.Other);
		RegisterElement("div", HtmlElement.Div, ElementType.Other);
		RegisterElement("dl", HtmlElement.DL, ElementType.Other);
		RegisterElement("dt", HtmlElement.DT, ElementType.Inline);
		RegisterElement("em", HtmlElement.EM, ElementType.Inline);
		RegisterElement("embed", HtmlElement.Embed, ElementType.NonClosing);
		RegisterElement("fieldset", HtmlElement.FieldSet, ElementType.Other);
		RegisterElement("font", HtmlElement.Font, ElementType.Inline);
		RegisterElement("form", HtmlElement.Form, ElementType.Other);
		RegisterElement("frame", HtmlElement.Frame, ElementType.NonClosing);
		RegisterElement("frameset", HtmlElement.Frameset, ElementType.Other);
		RegisterElement("h1", HtmlElement.H1, ElementType.Other);
		RegisterElement("h2", HtmlElement.H2, ElementType.Other);
		RegisterElement("h3", HtmlElement.H3, ElementType.Other);
		RegisterElement("h4", HtmlElement.H4, ElementType.Other);
		RegisterElement("h5", HtmlElement.H5, ElementType.Other);
		RegisterElement("h6", HtmlElement.H6, ElementType.Other);
		RegisterElement("head", HtmlElement.Head, ElementType.Other);
		RegisterElement("hr", HtmlElement.HR, ElementType.NonClosing);
		RegisterElement("html", HtmlElement.Html, ElementType.Other);
		RegisterElement("i", HtmlElement.I, ElementType.Inline);
		RegisterElement("iframe", HtmlElement.IFrame, ElementType.Other);
		RegisterElement("img", HtmlElement.Img, ElementType.NonClosing);
		RegisterElement("input", HtmlElement.Input, ElementType.NonClosing);
		RegisterElement("ins", HtmlElement.Ins, ElementType.Inline);
		RegisterElement("isindex", HtmlElement.IsIndex, ElementType.NonClosing);
		RegisterElement("label", HtmlElement.Label, ElementType.Inline);
		RegisterElement("legend", HtmlElement.Legend, ElementType.Other);
		RegisterElement("li", HtmlElement.LI, ElementType.Inline);
		RegisterElement("link", HtmlElement.Link, ElementType.NonClosing);
		RegisterElement("map", HtmlElement.Map, ElementType.Other);
		RegisterElement("marquee", HtmlElement.Marquee, ElementType.Other);
		RegisterElement("menu", HtmlElement.Menu, ElementType.Other);
		RegisterElement("meta", HtmlElement.Meta, ElementType.NonClosing);
		RegisterElement("nobr", HtmlElement.NoBR, ElementType.Inline);
		RegisterElement("noframes", HtmlElement.NoFrames, ElementType.Other);
		RegisterElement("noscript", HtmlElement.NoScript, ElementType.Other);
		RegisterElement("object", HtmlElement.Object, ElementType.Other);
		RegisterElement("ol", HtmlElement.OL, ElementType.Other);
		RegisterElement("option", HtmlElement.Option, ElementType.Other);
		RegisterElement("p", HtmlElement.P, ElementType.Inline);
		RegisterElement("pre", HtmlElement.Pre, ElementType.Other);
		RegisterElement("ruby", HtmlElement.Ruby, ElementType.Other);
		RegisterElement("rt", HtmlElement.RT, ElementType.Other);
		RegisterElement("q", HtmlElement.Q, ElementType.Inline);
		RegisterElement("s", HtmlElement.S, ElementType.Inline);
		RegisterElement("script", HtmlElement.Script, ElementType.Other);
		RegisterElement("select", HtmlElement.Select, ElementType.Other);
		RegisterElement("small", HtmlElement.Small, ElementType.Other);
		RegisterElement("span", HtmlElement.Span, ElementType.Inline);
		RegisterElement("strike", HtmlElement.Strike, ElementType.Inline);
		RegisterElement("strong", HtmlElement.Strong, ElementType.Inline);
		RegisterElement("style", HtmlElement.Style, ElementType.Other);
		RegisterElement("sub", HtmlElement.Sub, ElementType.Inline);
		RegisterElement("sup", HtmlElement.Sup, ElementType.Inline);
		RegisterElement("table", HtmlElement.Table, ElementType.Other);
		RegisterElement("tbody", HtmlElement.TBody, ElementType.Other);
		RegisterElement("td", HtmlElement.TD, ElementType.Inline);
		RegisterElement("textarea", HtmlElement.TextArea, ElementType.Inline);
		RegisterElement("tfoot", HtmlElement.TFoot, ElementType.Other);
		RegisterElement("th", HtmlElement.TH, ElementType.Inline);
		RegisterElement("thead", HtmlElement.THead, ElementType.Other);
		RegisterElement("title", HtmlElement.Title, ElementType.Other);
		RegisterElement("tr", HtmlElement.TR, ElementType.Other);
		RegisterElement("u", HtmlElement.U, ElementType.Inline);
		RegisterElement("ul", HtmlElement.UL, ElementType.Other);
		RegisterElement("var", HtmlElement.Var, ElementType.Inline);
		RegisterElement("xml", HtmlElement.Xml, ElementType.Other);
		_attributeKeyLookupTable = new Dictionary<string, HtmlAttribute>(112, StringComparer.OrdinalIgnoreCase);
		_attributeNameLookupArray = new AttributeInformation[112];
		RegisterAttribute("accesskey", HtmlAttribute.Accesskey, encode: true, isUrl: false, isScript: false);
		RegisterAttribute("align", HtmlAttribute.Align, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("alt", HtmlAttribute.Alt, encode: true, isUrl: false, isScript: false);
		RegisterAttribute("autocomplete", HtmlAttribute.AutoComplete, encode: false, isUrl: false, isScript: false, dropFromHtml: true);
		RegisterAttribute("background", HtmlAttribute.Background, encode: true, isUrl: true, isScript: false);
		RegisterAttribute("bgcolor", HtmlAttribute.Bgcolor, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("border", HtmlAttribute.Border, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("bordercolor", HtmlAttribute.Bordercolor, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("cellpadding", HtmlAttribute.Cellpadding, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("cellspacing", HtmlAttribute.Cellspacing, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("checked", HtmlAttribute.Checked, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("class", HtmlAttribute.Class, encode: true, isUrl: false, isScript: false);
		RegisterAttribute("cols", HtmlAttribute.Cols, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("colspan", HtmlAttribute.Colspan, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("coords", HtmlAttribute.Coords, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("dir", HtmlAttribute.Dir, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("disabled", HtmlAttribute.Disabled, encode: false, isUrl: false, isScript: false, dropFromHtml: true);
		RegisterAttribute("for", HtmlAttribute.For, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("headers", HtmlAttribute.Headers, encode: true, isUrl: false, isScript: false);
		RegisterAttribute("height", HtmlAttribute.Height, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("href", HtmlAttribute.Href, encode: true, isUrl: true, isScript: false);
		RegisterAttribute("id", HtmlAttribute.Id, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("formid", HtmlAttribute.FormId, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("originalid", HtmlAttribute.OriginalId, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("longdesc", HtmlAttribute.Longdesc, encode: true, isUrl: true, isScript: false);
		RegisterAttribute("maxlength", HtmlAttribute.Maxlength, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("multiple", HtmlAttribute.Multiple, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("name", HtmlAttribute.Name, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("nowrap", HtmlAttribute.Nowrap, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("readonly", HtmlAttribute.ReadOnly, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("rel", HtmlAttribute.Rel, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("rows", HtmlAttribute.Rows, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("rowspan", HtmlAttribute.Rowspan, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("rules", HtmlAttribute.Rules, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("scope", HtmlAttribute.Scope, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("selected", HtmlAttribute.Selected, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("shape", HtmlAttribute.Shape, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("size", HtmlAttribute.Size, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("src", HtmlAttribute.Src, encode: true, isUrl: true, isScript: false);
		RegisterAttribute("start", HtmlAttribute.Start, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("style", HtmlAttribute.Style, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("tabindex", HtmlAttribute.Tabindex, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("target", HtmlAttribute.Target, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("title", HtmlAttribute.Title, encode: true, isUrl: false, isScript: false);
		RegisterAttribute("type", HtmlAttribute.Type, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("usemap", HtmlAttribute.Usemap, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("valign", HtmlAttribute.Valign, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("value", HtmlAttribute.Value, encode: true, isUrl: false, isScript: false);
		RegisterAttribute("width", HtmlAttribute.Width, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("wrap", HtmlAttribute.Wrap, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("face", HtmlAttribute.Face, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("hidefocus", HtmlAttribute.HideFocus, encode: false, isUrl: false, isScript: false, dropFromHtml: true);
		RegisterAttribute("frameborder", HtmlAttribute.FrameBorder, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("scrolling", HtmlAttribute.Scrolling, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("unselectable", HtmlAttribute.Unselectable, encode: false, isUrl: false, isScript: false, dropFromHtml: true);
		RegisterAttribute("contenteditable", HtmlAttribute.ContentEditable, encode: false, isUrl: false, isScript: false, dropFromHtml: true);
		RegisterAttribute("NDListNewStart", HtmlAttribute.NDListNewStart, encode: false, isUrl: false, isScript: false, dropFromHtml: true);
		RegisterAttribute("onClick", HtmlAttribute.OnClick, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onMouseOver", HtmlAttribute.OnMouseOver, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onMouseOut", HtmlAttribute.OnMouseOut, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onMouseUp", HtmlAttribute.OnMouseUp, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onMouseDown", HtmlAttribute.OnMouseDown, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onChange", HtmlAttribute.OnChange, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onFocus", HtmlAttribute.OnFocus, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onBlur", HtmlAttribute.OnBlur, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onLoad", HtmlAttribute.OnLoad, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onUnLoad", HtmlAttribute.OnUnLoad, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onKeyPress", HtmlAttribute.OnKeyPress, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onKeyDown", HtmlAttribute.OnKeyDown, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onKeyUp", HtmlAttribute.OnKeyUp, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onResize", HtmlAttribute.OnResize, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onDragStart", HtmlAttribute.OnDragStart, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onDragOver", HtmlAttribute.OnDragOver, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onDrop", HtmlAttribute.OnDrop, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onCopy", HtmlAttribute.OnCopy, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onCut", HtmlAttribute.OnCut, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onPaste", HtmlAttribute.OnPaste, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onPropertyChange", HtmlAttribute.OnPropertyChange, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onInput", HtmlAttribute.OnInput, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onActivate", HtmlAttribute.OnActivate, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onControlSelect", HtmlAttribute.OnControlSelect, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onDblClick", HtmlAttribute.OnDblClick, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onError", HtmlAttribute.OnError, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onFocusIn", HtmlAttribute.OnFocusIn, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("onScroll", HtmlAttribute.OnScroll, encode: true, isUrl: false, isScript: true);
		RegisterAttribute("buttonid", HtmlAttribute.ButtonId, encode: true, isUrl: false, isScript: false);
		RegisterAttribute("solutionid", HtmlAttribute.SolutionId, encode: true, isUrl: false, isScript: false);
		RegisterAttribute("fingerprint", HtmlAttribute.Fingerprint, encode: true, isUrl: false, isScript: false);
		RegisterAttribute("serverversion", HtmlAttribute.ServerVersion, encode: true, isUrl: false, isScript: false);
		RegisterAttribute("controlversion", HtmlAttribute.ControlVersion, encode: true, isUrl: false, isScript: false);
		RegisterAttribute("signedblock", HtmlAttribute.SignedDataBlock, encode: true, isUrl: false, isScript: false);
		RegisterAttribute("verifymessage", HtmlAttribute.VerifyMessage, encode: true, isUrl: false, isScript: false);
		RegisterAttribute("viewname", HtmlAttribute.CurrentViewName, encode: true, isUrl: false, isScript: false);
		RegisterAttribute("signed", HtmlAttribute.Signed, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("canaddsignature", HtmlAttribute.CanAddSignature, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("canremovesignature", HtmlAttribute.CanRemoveSignature, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("lcid", HtmlAttribute.Lcid, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("scriptclass", HtmlAttribute.ScriptClass, encode: true, isUrl: false, isScript: false);
		RegisterAttribute("wrapped", HtmlAttribute.Wrapped, encode: true, isUrl: false, isScript: false);
		RegisterAttribute("msoghosted", HtmlAttribute.Ghosted, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("widthFactor", HtmlAttribute.WidthFactor, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("viewDataNode", HtmlAttribute.ViewDataNode, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("horizontalOffset", HtmlAttribute.HorizontalOffset, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("maxlines", HtmlAttribute.MaxLines, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("hoverSrc", HtmlAttribute.HoverSrc, encode: true, isUrl: true, isScript: false);
		RegisterAttribute("originalSrc", HtmlAttribute.OriginalSrc, encode: true, isUrl: true, isScript: false);
		RegisterAttribute("customItem", HtmlAttribute.CustomItem, encode: true, isUrl: false, isScript: false);
		RegisterAttribute("role", HtmlAttribute.Role, encode: true, isUrl: false, isScript: false);
		RegisterAttribute("aria-hidden", HtmlAttribute.AriaHidden, encode: true, isUrl: false, isScript: false);
		RegisterAttribute("aria-invalid", HtmlAttribute.AriaInvalid, encode: false, isUrl: false, isScript: false);
		RegisterAttribute("primaryValue", HtmlAttribute.PrimaryValue, encode: true, isUrl: false, isScript: false);
		RegisterAttribute("secondaryValue", HtmlAttribute.SecondaryValue, encode: true, isUrl: false, isScript: false);
	}

	private Html()
	{
	}

	private static void RegisterElement(string name, HtmlElement key, ElementType type)
	{
		if (HtmlElement.A <= key && (int)key < _elementNameLookupArray.Length)
		{
			_elementKeyLookupTable.Add(name, key);
			ref ElementInformation reference = ref _elementNameLookupArray[(int)key];
			reference = new ElementInformation(name, type);
		}
	}

	private static void RegisterAttribute(string name, HtmlAttribute key, bool encode, bool isUrl, bool isScript)
	{
		RegisterAttribute(name, key, encode, isUrl, isScript, dropFromHtml: false);
	}

	private static void RegisterAttribute(string name, HtmlAttribute key, bool encode, bool isUrl, bool isScript, bool dropFromHtml)
	{
		if (HtmlAttribute.Accesskey <= key && (int)key < _attributeNameLookupArray.Length)
		{
			_attributeKeyLookupTable.Add(name, key);
			ref AttributeInformation reference = ref _attributeNameLookupArray[(int)key];
			reference = new AttributeInformation(name, encode, isUrl, isScript, dropFromHtml);
		}
	}

	internal static ElementInformation GetElementInformation(HtmlElement key)
	{
		if (HtmlElement.A <= key && (int)key > _elementNameLookupArray.Length)
		{
			throw new ArgumentException(string.Empty, "key");
		}
		return _elementNameLookupArray[(int)key];
	}

	internal static string GetElementName(HtmlElement key)
	{
		return GetElementInformation(key).Name;
	}

	internal static AttributeInformation GetAttributeInformation(HtmlAttribute key)
	{
		if (HtmlAttribute.Accesskey <= key && (int)key > _attributeNameLookupArray.Length)
		{
			throw new ArgumentException(string.Empty, "key");
		}
		return _attributeNameLookupArray[(int)key];
	}

	internal static string GetAttributeName(HtmlAttribute key)
	{
		return GetAttributeInformation(key).Name;
	}
}
