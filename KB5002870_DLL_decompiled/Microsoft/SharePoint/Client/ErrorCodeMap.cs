using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;

namespace Microsoft.SharePoint.Client;

internal static class ErrorCodeMap
{
	internal const string UnknownErrorTypeName = "Microsoft.SharePoint.Client.UnknownError";

	private static Dictionary<Type, int> s_map;

	private static List<Type> s_exceptionsToHideDetails;

	static ErrorCodeMap()
	{
		s_map = new Dictionary<Type, int>();
		s_map[typeof(ArgumentException)] = -2147024809;
		s_map[typeof(ArgumentOutOfRangeException)] = -2146233086;
		s_map[typeof(ArgumentNullException)] = -2147467261;
		s_map[typeof(NullReferenceException)] = -2147467261;
		s_map[typeof(UnauthorizedAccessException)] = -2147024891;
		s_map[typeof(FileNotFoundException)] = -2147024894;
		s_map[typeof(DirectoryNotFoundException)] = -2147024893;
		s_map[typeof(TimeoutException)] = -2146233083;
		s_exceptionsToHideDetails = new List<Type>
		{
			typeof(InvalidCastException),
			typeof(NullReferenceException),
			typeof(SqlException),
			typeof(StackOverflowException)
		};
	}

	public static bool TryGetErrorCode(Type exceptionType, out int errorCode)
	{
		return s_map.TryGetValue(exceptionType, out errorCode);
	}

	public static bool ShouldHideExceptionDetails(Type exceptionType)
	{
		foreach (Type s_exceptionsToHideDetail in s_exceptionsToHideDetails)
		{
			if (s_exceptionsToHideDetail == exceptionType || s_exceptionsToHideDetail.IsAssignableFrom(exceptionType))
			{
				return true;
			}
		}
		return false;
	}
}
