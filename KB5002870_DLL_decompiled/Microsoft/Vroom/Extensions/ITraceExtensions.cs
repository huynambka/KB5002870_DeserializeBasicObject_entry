using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Vroom.Application.Logging;

namespace Microsoft.Vroom.Extensions;

public static class ITraceExtensions
{
	public static ITrace ID(this ITrace trace, uint tagId)
	{
		ThrowSite val = ThrowSite.ID(TaggingUtilities.GetTagFromiTag(tagId), VroomULS.ULSThrowSiteFilename);
		return trace.ID(((object)val).ToString());
	}
}
