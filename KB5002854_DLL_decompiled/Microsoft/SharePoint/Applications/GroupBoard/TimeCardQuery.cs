using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard;

internal sealed class TimeCardQuery
{
	private DateTime m_begin;

	private DateTime m_end;

	public SPQuery Query
	{
		get
		{
			SPQuery sPQuery = new SPQuery();
			sPQuery.RowLimit = 100u;
			sPQuery.Query = QueryCondition;
			return sPQuery;
		}
	}

	public string QueryCondition => "<OrderBy><FieldRef Name=\"Date\"/></OrderBy> \r\n<Where><And><Eq><FieldRef Name=\"UserName\" /><Value Type=\"\"><UserID /></Value></Eq>\r\n<And><Leq>\r\n<FieldRef Name=\"Date\" />\r\n<Value Type=\"DateTime\">" + SPUtility.CreateISO8601DateTimeFromSystemDateTime(m_end) + "</Value></Leq><Geq>\r\n<FieldRef Name=\"Date\" />\r\n<Value Type=\"DateTime\">" + SPUtility.CreateISO8601DateTimeFromSystemDateTime(m_begin) + "</Value></Geq></And></And></Where>";

	public TimeCardQuery(DateTime begin, DateTime end)
	{
		m_begin = begin;
		m_end = end;
	}
}
