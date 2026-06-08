namespace Microsoft.FileServices.StsomWrappers;

internal interface ISPFieldCurrencyWrapper : ISPFieldNumberWrapper, ISPFieldWrapper
{
	int CurrencyLocaleId { get; set; }
}
