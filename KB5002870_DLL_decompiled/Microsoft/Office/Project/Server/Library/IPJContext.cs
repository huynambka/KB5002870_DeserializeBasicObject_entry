using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.Library;

public interface IPJContext : ITextConvCultureProvider
{
	Guid UserGuid { get; }

	string UserName { get; }

	SPSite Site { get; }

	Guid TrackingId { get; }

	bool IsReadOnly { get; }

	Guid CorrelationId { get; }
}
