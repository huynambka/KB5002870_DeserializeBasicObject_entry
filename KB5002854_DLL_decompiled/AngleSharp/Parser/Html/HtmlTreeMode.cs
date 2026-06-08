namespace AngleSharp.Parser.Html;

internal enum HtmlTreeMode
{
	Initial,
	BeforeHtml,
	BeforeHead,
	InHead,
	InHeadNoScript,
	AfterHead,
	InBody,
	Text,
	InTable,
	InCaption,
	InColumnGroup,
	InTableBody,
	InRow,
	InCell,
	InSelect,
	InSelectInTable,
	InTemplate,
	AfterBody,
	InFrameset,
	AfterFrameset,
	AfterAfterBody,
	AfterAfterFrameset
}
