using System;

namespace Microsoft.Office.Project.Server.Library;

public interface IPSContextInfo : ITextConvCultureProvider
{
	string UserName { get; }

	Guid UserGuid { get; }

	Guid TrackingGuid { get; }

	Guid SiteGuid { get; }

	int UrlZone { get; }

	bool IsWindowsUser { get; }

	Guid DelegateGuid { get; }

	string DelegateName { get; }

	Guid UlsCorrelationUid { get; }
}
