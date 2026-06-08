namespace Microsoft.SharePoint.Calculation;

internal enum AstFunctionTypeInformation
{
	Undefined = 0,
	StaticFunction = 256,
	DynamicFunction = 512,
	UserFunction = 1024,
	FunctionMask = 1792
}
