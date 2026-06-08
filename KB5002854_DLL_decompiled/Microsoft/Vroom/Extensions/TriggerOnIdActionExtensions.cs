using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Vroom.Application.Logging;

namespace Microsoft.Vroom.Extensions;

public static class TriggerOnIdActionExtensions
{
	public static void ID(this TriggerOnIdAction trigger, uint tagId)
	{
		ThrowSite val = ThrowSite.ID(TaggingUtilities.GetTagFromiTag(tagId), VroomULS.ULSThrowSiteFilename);
		trigger.Action(((object)val).ToString());
	}
}
