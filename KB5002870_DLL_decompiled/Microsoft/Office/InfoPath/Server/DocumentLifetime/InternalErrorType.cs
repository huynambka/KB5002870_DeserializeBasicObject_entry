using System;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

[Flags]
internal enum InternalErrorType
{
	SchemaValidation = 1,
	SystemGeneratedCode = 2,
	SystemGeneratedXsf = 4,
	UserDefined = 8,
	NameWasSerialized = 0x10
}
