using System;
using Microsoft.Office.ConversionServices.Service;

namespace Microsoft.Office.TranslationServices;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
internal sealed class TranslationServiceApplicationProxyBackupAttribute : ConversionServiceApplicationProxyBackupAttribute
{
}
