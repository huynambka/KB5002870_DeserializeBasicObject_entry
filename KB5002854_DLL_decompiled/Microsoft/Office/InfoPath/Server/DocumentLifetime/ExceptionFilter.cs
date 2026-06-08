using System;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal delegate ExceptionFilterResult ExceptionFilter(Exception e, out Exception convertedException);
