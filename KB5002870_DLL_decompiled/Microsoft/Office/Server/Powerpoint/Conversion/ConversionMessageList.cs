using System;
using System.Collections.Generic;
using Microsoft.Office.Web.Common.RequestPipe;

namespace Microsoft.Office.Server.PowerPoint.Conversion;

internal static class ConversionMessageList
{
	public static bool s_typesRegistered;

	private static readonly object s_lock = new object();

	public static void RegisterTypes()
	{
		lock (s_lock)
		{
			if (!s_typesRegistered)
			{
				MessageList.RegisterMessages(new List<Type> { typeof(ConversionWorkerRequest) });
				s_typesRegistered = true;
			}
		}
	}

	public static IEnumerable<Type> GetKnownTypes()
	{
		return new List<Type> { typeof(ConversionWorkerRequest) };
	}
}
