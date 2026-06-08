namespace Microsoft.Office.Server.UserProfiles;

internal delegate void FlushDelegate<T, U>(T[] objects, int count, U target);
