using System;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Vroom.Application.Logging;

namespace Microsoft.Vroom.Extensions;

public static class ExceptionExtensions
{
	public static T ID<T>(this T ex, uint throwSite) where T : Exception
	{
		string tagFromiTag = TaggingUtilities.GetTagFromiTag(throwSite);
		ThrowSite val = ThrowSite.ID(tagFromiTag, VroomULS.ULSThrowSiteFilename);
		ThrowSiteExtensions.SetThrowSite<T>(ex, val);
		return ex;
	}
}
