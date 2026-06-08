using System;

namespace Microsoft.Office.Project.Conversion;

public abstract class ConverterFactory<ConverterType, SysType> : IConverterFactory where ConverterType : Converter<SysType>
{
	public Type SystemType => typeof(SysType);

	public abstract ConversionType ConvType { get; }

	IConverter IConverterFactory.CreateConverter(TextConverter textConv, ResourceCache rc)
	{
		return CreateConverter(textConv, rc);
	}

	public abstract ConverterType CreateConverter(TextConverter textConv, ResourceCache rc);
}
