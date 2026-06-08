using System;

namespace Cobalt;

public delegate void HowToHandleRequestExceptionHandler(Request request, Exception exception, out RequestProcessor.HowToHandleRequestException howToHandle, out Error requestFailureError);
