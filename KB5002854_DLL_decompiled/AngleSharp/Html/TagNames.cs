using System.Collections.Generic;

namespace AngleSharp.Html;

public static class TagNames
{
	public static readonly string Doctype = "DOCTYPE";

	public static readonly string Html = "html";

	public static readonly string Body = "body";

	public static readonly string Head = "head";

	public static readonly string Meta = "meta";

	public static readonly string Title = "title";

	public static readonly string Bgsound = "bgsound";

	public static readonly string Script = "script";

	public static readonly string Style = "style";

	public static readonly string NoEmbed = "noembed";

	public static readonly string NoScript = "noscript";

	public static readonly string NoFrames = "noframes";

	public static readonly string Menu = "menu";

	public static readonly string MenuItem = "menuitem";

	public static readonly string Var = "var";

	public static readonly string Ruby = "ruby";

	public static readonly string Sub = "sub";

	public static readonly string Sup = "sup";

	public static readonly string Rp = "rp";

	public static readonly string Rt = "rt";

	public static readonly string Rb = "rb";

	public static readonly string Rtc = "rtc";

	public static readonly string Applet = "applet";

	public static readonly string Embed = "embed";

	public static readonly string Marquee = "marquee";

	public static readonly string Param = "param";

	public static readonly string Object = "object";

	public static readonly string Canvas = "canvas";

	public static readonly string Font = "font";

	public static readonly string Ins = "ins";

	public static readonly string Del = "del";

	public static readonly string Template = "template";

	public static readonly string Slot = "slot";

	public static readonly string Caption = "caption";

	public static readonly string Col = "col";

	public static readonly string Colgroup = "colgroup";

	public static readonly string Table = "table";

	public static readonly string Thead = "thead";

	public static readonly string Tbody = "tbody";

	public static readonly string Tfoot = "tfoot";

	public static readonly string Th = "th";

	public static readonly string Td = "td";

	public static readonly string Tr = "tr";

	public static readonly string Input = "input";

	public static readonly string Keygen = "keygen";

	public static readonly string Textarea = "textarea";

	public static readonly string P = "p";

	public static readonly string Span = "span";

	public static readonly string Dialog = "dialog";

	public static readonly string Fieldset = "fieldset";

	public static readonly string Legend = "legend";

	public static readonly string Label = "label";

	public static readonly string Details = "details";

	public static readonly string Form = "form";

	public static readonly string IsIndex = "isindex";

	public static readonly string Pre = "pre";

	public static readonly string Data = "data";

	public static readonly string Datalist = "datalist";

	public static readonly string Ol = "ol";

	public static readonly string Ul = "ul";

	public static readonly string Dl = "dl";

	public static readonly string Li = "li";

	public static readonly string Dd = "dd";

	public static readonly string Dt = "dt";

	public static readonly string B = "b";

	public static readonly string Big = "big";

	public static readonly string Strike = "strike";

	public static readonly string Code = "code";

	public static readonly string Em = "em";

	public static readonly string I = "i";

	public static readonly string S = "s";

	public static readonly string Small = "small";

	public static readonly string Strong = "strong";

	public static readonly string U = "u";

	public static readonly string Tt = "tt";

	public static readonly string NoBr = "nobr";

	public static readonly string Select = "select";

	public static readonly string Option = "option";

	public static readonly string Optgroup = "optgroup";

	public static readonly string Link = "link";

	public static readonly string Frameset = "frameset";

	public static readonly string Frame = "frame";

	public static readonly string Iframe = "iframe";

	public static readonly string Audio = "audio";

	public static readonly string Video = "video";

	public static readonly string Source = "source";

	public static readonly string Track = "track";

	public static readonly string H1 = "h1";

	public static readonly string H2 = "h2";

	public static readonly string H3 = "h3";

	public static readonly string H4 = "h4";

	public static readonly string H5 = "h5";

	public static readonly string H6 = "h6";

	public static readonly string Div = "div";

	public static readonly string Quote = "quote";

	public static readonly string BlockQuote = "blockquote";

	public static readonly string Q = "q";

	public static readonly string Base = "base";

	public static readonly string BaseFont = "basefont";

	public static readonly string A = "a";

	public static readonly string Area = "area";

	public static readonly string Button = "button";

	public static readonly string Cite = "cite";

	public static readonly string Main = "main";

	public static readonly string Summary = "summary";

	public static readonly string Xmp = "xmp";

	public static readonly string Br = "br";

	public static readonly string Wbr = "wbr";

	public static readonly string Hr = "hr";

	public static readonly string Dir = "dir";

	public static readonly string Center = "center";

	public static readonly string Listing = "listing";

	public static readonly string Img = "img";

	public static readonly string Image = "image";

	public static readonly string Nav = "nav";

	public static readonly string Address = "address";

	public static readonly string Article = "article";

	public static readonly string Aside = "aside";

	public static readonly string Figcaption = "figcaption";

	public static readonly string Figure = "figure";

	public static readonly string Section = "section";

	public static readonly string Footer = "footer";

	public static readonly string Header = "header";

	public static readonly string Hgroup = "hgroup";

	public static readonly string Plaintext = "plaintext";

	public static readonly string Time = "time";

	public static readonly string Progress = "progress";

	public static readonly string Meter = "meter";

	public static readonly string Output = "output";

	public static readonly string Map = "map";

	public static readonly string Picture = "picture";

	public static readonly string Math = "math";

	public static readonly string Mi = "mi";

	public static readonly string Mo = "mo";

	public static readonly string Mn = "mn";

	public static readonly string Ms = "ms";

	public static readonly string Mtext = "mtext";

	public static readonly string AnnotationXml = "annotation-xml";

	public static readonly string Svg = "svg";

	public static readonly string ForeignObject = "foreignObject";

	public static readonly string Desc = "desc";

	public static readonly string Circle = "circle";

	public static readonly string Xml = "xml";

	internal static readonly HashSet<string> AllForeignExceptions = new HashSet<string>
	{
		B, Big, BlockQuote, Body, Br, Center, Code, Dd, Div, Dl,
		Dt, Em, Embed, Head, Hr, I, Img, Li, Ul, H3,
		H2, H4, H1, H6, H5, Listing, Menu, Meta, NoBr, Ol,
		P, Pre, Ruby, S, Small, Span, Strike, Strong, Sub, Sup,
		Table, Tt, U, Var
	};

	internal static readonly HashSet<string> AllBeforeHead = new HashSet<string> { Html, Body, Br, Head };

	internal static readonly HashSet<string> AllNoShadowRoot = new HashSet<string> { Button, Details, Input, Marquee, Meter, Progress, Select, Textarea, Keygen };

	internal static readonly HashSet<string> AllHead = new HashSet<string> { Style, Link, Meta, Title, NoFrames, Template, Base, BaseFont, Bgsound };

	internal static readonly HashSet<string> AllHeadNoTemplate = new HashSet<string> { Link, Meta, Script, Style, Title, Base, BaseFont, Bgsound, NoFrames };

	internal static readonly HashSet<string> AllHeadBase = new HashSet<string> { Link, Base, BaseFont, Bgsound };

	internal static readonly HashSet<string> AllBodyBreakrow = new HashSet<string> { Br, Area, Embed, Keygen, Wbr };

	internal static readonly HashSet<string> AllBodyClosed = new HashSet<string> { MenuItem, Param, Source, Track };

	internal static readonly HashSet<string> AllNoScript = new HashSet<string> { Style, Link, BaseFont, Meta, NoFrames, Bgsound };

	internal static readonly HashSet<string> AllHeadings = new HashSet<string> { H3, H2, H4, H1, H6, H5 };

	internal static readonly HashSet<string> AllBlocks = new HashSet<string>
	{
		Ol, Ul, Dl, Fieldset, Button, Figcaption, Figure, Article, Aside, BlockQuote,
		Center, Address, Dialog, Dir, Summary, Details, Listing, Footer, Header, Nav,
		Section, Menu, Hgroup, Main, Pre
	};

	internal static readonly HashSet<string> AllBody = new HashSet<string>
	{
		Ol, Dl, Fieldset, Figcaption, Figure, Article, Aside, BlockQuote, Center, Address,
		Dialog, Dir, Summary, Details, Main, Footer, Header, Nav, Section, Menu,
		Hgroup
	};

	internal static readonly HashSet<string> AllBodyObsolete = new HashSet<string> { Applet, Marquee, Object };

	internal static readonly HashSet<string> AllInput = new HashSet<string> { Input, Keygen, Textarea };

	internal static readonly HashSet<string> AllBasicBlocks = new HashSet<string> { Address, Div, P };

	internal static readonly HashSet<string> AllSemanticFormatting = new HashSet<string> { B, Strong, Code, Em, U, I };

	internal static readonly HashSet<string> AllClassicFormatting = new HashSet<string> { Font, S, Small, Strike, Big, Tt };

	internal static readonly HashSet<string> AllFormatting = new HashSet<string>
	{
		B, Strong, Code, Em, U, I, NoBr, Font, S, Small,
		Strike, Big, Tt
	};

	internal static readonly HashSet<string> AllNested = new HashSet<string>
	{
		Tbody, Td, Tfoot, Th, Thead, Tr, Caption, Col, Colgroup, Frame,
		Head
	};

	internal static readonly HashSet<string> AllCaptionEnd = new HashSet<string> { Tbody, Col, Tfoot, Td, Thead, Caption, Th, Colgroup, Tr };

	internal static readonly HashSet<string> AllCaptionStart = new HashSet<string> { Tbody, Col, Tfoot, Td, Thead, Tr, Body, Th, Colgroup, Html };

	internal static readonly HashSet<string> AllTable = new HashSet<string> { Tbody, Col, Tfoot, Td, Thead, Tr };

	internal static readonly HashSet<string> AllTableRoot = new HashSet<string> { Caption, Colgroup, Tbody, Tfoot, Thead };

	internal static readonly HashSet<string> AllTableGeneral = new HashSet<string> { Caption, Colgroup, Col, Tbody, Tfoot, Thead };

	internal static readonly HashSet<string> AllTableSections = new HashSet<string> { Tbody, Tfoot, Thead };

	internal static readonly HashSet<string> AllTableMajor = new HashSet<string> { Tbody, Tfoot, Thead, Table, Tr };

	internal static readonly HashSet<string> AllTableSpecial = new HashSet<string> { Td, Th, Body, Caption, Col, Colgroup, Html };

	internal static readonly HashSet<string> AllTableCore = new HashSet<string> { Tr, Table, Tbody, Tfoot, Thead };

	internal static readonly HashSet<string> AllTableInner = new HashSet<string> { Tbody, Tr, Thead, Th, Tfoot, Td };

	internal static readonly HashSet<string> AllTableSelects = new HashSet<string> { Tr, Table, Tbody, Tfoot, Thead, Td, Th, Caption };

	internal static readonly HashSet<string> AllTableCells = new HashSet<string> { Td, Th };

	internal static readonly HashSet<string> AllTableCellsRows = new HashSet<string> { Tr, Td, Th };

	internal static readonly HashSet<string> AllTableHead = new HashSet<string> { Script, Style, Template };
}
