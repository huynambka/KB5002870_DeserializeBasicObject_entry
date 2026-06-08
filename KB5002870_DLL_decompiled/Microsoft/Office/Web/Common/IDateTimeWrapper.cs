using System;

namespace Microsoft.Office.Web.Common;

public interface IDateTimeWrapper
{
	DateTime UtcNow { get; }
}
