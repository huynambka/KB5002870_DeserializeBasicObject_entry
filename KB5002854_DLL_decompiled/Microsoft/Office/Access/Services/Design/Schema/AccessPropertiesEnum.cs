using System;

namespace Microsoft.Office.Access.Services.Design.Schema;

[Flags]
internal enum AccessPropertiesEnum
{
	None = 0,
	Caption = 1,
	CurrencyLocale = 2,
	CurrencySymbol = 4,
	DecimalPlacesToShow = 8,
	Description = 0x10,
	DisplayOrder = 0x20,
	Format = 0x40,
	Lookup = 0x80,
	TextType = 0x100,
	Unicode = 0x200,
	Image = 0x400,
	Udt = 0x800,
	AllowMultipleValue = 0x1000
}
