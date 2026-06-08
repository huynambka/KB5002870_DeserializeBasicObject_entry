using System;

namespace Microsoft.Office.Web.Common;

public class DateTimeWrapper : IDateTimeWrapper
{
	public DateTime UtcNow => DateTime.UtcNow;
}
