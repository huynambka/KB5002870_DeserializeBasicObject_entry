using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class PrioritizedLocationList : LocationList
{
	private Location _resultLocation;

	internal override ExecutionStrategies ExecutionStrategy => _xstrategy;

	public Location ResultLocation => _resultLocation;

	public PrioritizedLocationList()
	{
		_itemsPerPage = 1;
		_xstrategy = ExecutionStrategies.WAITFORONELOCATION;
		ULS.SendTraceTag(1684828208u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "New TopAnswerLocationList");
	}

	public override XmlDocument AggregateResults(QueryManager qdra, int count, int start)
	{
		if (qdra == null)
		{
			throw new ArgumentNullException("qdra");
		}
		if (start < 1 || start > 1)
		{
			throw new ArgumentOutOfRangeException(StringResourceManager.GetString(LocStringId.Federation_StartMustBe1));
		}
		if (count < 1)
		{
			throw new ArgumentOutOfRangeException(StringResourceManager.GetString(LocStringId.Federation_CountMustBe1));
		}
		XmlDocument xmlDocument = null;
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Location current = enumerator.Current;
				if (current != null && current.MappedQueryTemplateUrl != null && current._result == null)
				{
					current.Wait();
				}
			}
		}
		using (Enumerator enumerator2 = GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				Location current2 = enumerator2.Current;
				if (current2 == null)
				{
					continue;
				}
				xmlDocument = current2._result;
				if (xmlDocument == null || current2.ReturnedResults <= 0)
				{
					continue;
				}
				if (qdra.TrimDuplicates)
				{
					if (current2._resultUsed)
					{
						continue;
					}
					current2._resultUsed = true;
				}
				_resultLocation = current2;
				return xmlDocument;
			}
		}
		return null;
	}
}
