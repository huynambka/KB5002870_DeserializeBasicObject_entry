using System;

namespace Microsoft.Office.Project.Server.Library;

public interface IPSContextInfoInternal : ITextConvCultureProvider
{
	Guid SiteGuid { get; }

	int UrlZone { get; }

	Guid PWAWebId { get; }

	Guid RawPWAWebId { get; }

	Guid RequestSiteId { get; }

	Guid RequestWebId { get; }

	Guid UlsCorrelationUid { get; }

	Guid TrackingGuid { get; }

	bool IsWindowsUser { get; }

	string UserName { get; }

	Guid UserGuid { get; }

	Guid DelegateGuid { get; }

	string DelegateName { get; }

	bool OmitDatasetSchema { get; }
}
