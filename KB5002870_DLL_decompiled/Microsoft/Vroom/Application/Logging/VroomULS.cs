using System;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.Vroom.Application.Logging;

internal class VroomULS : IVroomULS
{
	public static readonly string ULSThrowSiteFilename = "ULS";

	public void SendTraceTag(string throwsiteId, string message, ULSTraceLevel? traceLevelOverride = null, ULSCat traceCategoryOverride = null)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		ThrowSite val = ThrowSite.ID(throwsiteId);
		VroomULSInfo vroomULSInfo;
		if (val.FileName.Equals(ULSThrowSiteFilename))
		{
			vroomULSInfo = new VroomULSInfo(TaggingUtilities.GetiTagFromTag(val.ThrowSiteId), (ULSTraceLevel)(((int?)traceLevelOverride) ?? 50), traceCategoryOverride ?? ULSCat.msoulscat_WSS_RESTfulListData);
		}
		else
		{
			vroomULSInfo = VroomULSInfo.GetInfoFromThrowsite(throwsiteId);
			vroomULSInfo.Level = (ULSTraceLevel)(((_003F?)traceLevelOverride) ?? vroomULSInfo.Level);
			vroomULSInfo.Category = traceCategoryOverride ?? vroomULSInfo.Category;
		}
		ULS.SendTraceTag(vroomULSInfo.TagId, (ULSCatBase)(object)vroomULSInfo.Category, vroomULSInfo.Level, message);
	}

	public TriggerOnIdAction SendTraceTag(string message, ULSTraceLevel? traceLevelOverride = null, ULSCat traceCategoryOverride = null)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		return new TriggerOnIdAction((Action<string>)delegate(string throwSiteId)
		{
			SendTraceTag(throwSiteId, message, traceLevelOverride, traceCategoryOverride);
		}, (string)null);
	}
}
