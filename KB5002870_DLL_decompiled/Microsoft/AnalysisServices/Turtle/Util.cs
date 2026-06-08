using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public static class Util
{
	public static IEnumerable<XmlaResult> ToEnumerable(XmlaResultCollection coll)
	{
		foreach (XmlaResult item in (IEnumerable)coll)
		{
			yield return item;
		}
	}

	public static IEnumerable<XmlaMessage> ToEnumerable(XmlaMessageCollection coll)
	{
		foreach (XmlaMessage item in (IEnumerable)coll)
		{
			yield return item;
		}
	}

	public static void AddXmlaResultCollection(List<XmlaResult> list, XmlaResultCollection coll)
	{
		if (coll != null)
		{
			list.AddRange(ToEnumerable(coll));
		}
	}

	public static void CheckErrors(IEnumerable<XmlaResult> results)
	{
		if (GetErrors(results).Any())
		{
			throw new XmlaException(results);
		}
	}

	internal static void CheckErrors(XmlaResultCollection results)
	{
		if (results != null && results.ContainsErrors)
		{
			throw new XmlaException(ToEnumerable(results));
		}
	}

	internal static void CheckErrors(DatabaseUpdateResult result)
	{
		CheckErrors(result.DbResults);
		CheckErrors(result.ModelResults);
	}

	internal static IEnumerable<XmlaError> GetErrors(IEnumerable<XmlaResult> results)
	{
		return results.Where((XmlaResult r) => r != null).SelectMany((XmlaResult r) => (from msg in ToEnumerable(r.Messages)
			where msg is XmlaError
			select msg).Select((Func<XmlaMessage, XmlaError>)((XmlaMessage msg) => (XmlaError)msg)));
	}

	internal static void Oops()
	{
		Oops("oops");
	}

	internal static void Oops(string message)
	{
		throw new OopsException(message);
	}

	internal static void Oops(string format, params object[] args)
	{
		Oops(string.Format(format, args));
	}

	internal static void Verify(bool condition)
	{
		if (!condition)
		{
			Oops();
		}
	}

	internal static void Verify(bool condition, string message)
	{
		if (!condition)
		{
			Oops(message);
		}
	}

	internal static void Verify(bool condition, string format, params object[] args)
	{
		if (!condition)
		{
			Oops(format, args);
		}
	}

	internal static void DebugVerify(bool condition)
	{
	}

	internal static void DebugVerify(bool condition, string message)
	{
	}

	internal static void DebugVerify(bool condition, string format, params object[] args)
	{
	}
}
