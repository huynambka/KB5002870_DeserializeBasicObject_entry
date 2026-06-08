using System;
using Microsoft.Office.ConversionServices.Service;

namespace Microsoft.Office.Word.Server.Service;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class WordServiceApplicationProxyBackupAttribute : ConversionServiceApplicationProxyBackupAttribute
{
}
