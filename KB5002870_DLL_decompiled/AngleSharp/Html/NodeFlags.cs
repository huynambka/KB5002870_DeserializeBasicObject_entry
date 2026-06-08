using System;

namespace AngleSharp.Html;

[Flags]
internal enum NodeFlags : uint
{
	None = 0u,
	SelfClosing = 1u,
	Special = 2u,
	LiteralText = 4u,
	LineTolerance = 8u,
	ImplicitelyClosed = 0x10u,
	ImpliedEnd = 0x20u,
	Scoped = 0x40u,
	HtmlMember = 0x100u,
	HtmlTip = 0x200u,
	HtmlFormatting = 0x800u,
	HtmlListScoped = 0x1000u,
	HtmlSelectScoped = 0x2000u,
	HtmlTableSectionScoped = 0x4000u,
	HtmlTableScoped = 0x8000u,
	MathMember = 0x10000u,
	MathTip = 0x20000u,
	SvgMember = 0x1000000u,
	SvgTip = 0x2000000u
}
