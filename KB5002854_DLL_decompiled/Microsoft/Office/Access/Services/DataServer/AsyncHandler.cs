namespace Microsoft.Office.Access.Services.DataServer;

internal delegate void AsyncHandler<T>(T args) where T : AsyncArgs;
