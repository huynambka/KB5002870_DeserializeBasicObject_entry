using System;

namespace Microsoft.SharePoint.Utilities;

internal class SystemDateTimeProvider : IDateTimeProvider
{
	private static SystemDateTimeProvider instance = new SystemDateTimeProvider();

	public static SystemDateTimeProvider Instance => instance;

	public DateTime UtcNow => DateTime.UtcNow;

	public DateTime Now => DateTime.Now;
}
