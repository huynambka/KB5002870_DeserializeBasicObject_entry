using System;

namespace Microsoft.Office.Project.Conversion;

public interface IConverterFactory
{
	Type SystemType { get; }

	ConversionType ConvType { get; }

	IConverter CreateConverter(TextConverter textConv, ResourceCache rc);
}
