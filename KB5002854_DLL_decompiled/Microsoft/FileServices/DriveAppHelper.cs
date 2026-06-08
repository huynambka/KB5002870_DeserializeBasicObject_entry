using System;
using System.Collections.Generic;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices;

internal static class DriveAppHelper
{
	private const string GraphVersion = "v1.0";

	internal static readonly Guid VroomXGeoKillSwitch_GetProofTokenedUrls = Guid.Parse("AB34D9A8-7AAA-4DC7-B05A-59566C87780E");

	internal static List<string> GetProofTokenedUrls(List<string> itemUrls)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		if (itemUrls == null)
		{
			return null;
		}
		List<string> list = new List<string>();
		UriBuilder uriBuilder = new UriBuilder();
		uriBuilder.Host = SPEnvironment.GraphEndpointHost;
		uriBuilder.Port = -1;
		uriBuilder.Scheme = "https";
		UriBuilder uriBuilder2 = uriBuilder;
		string text = null;
		SPSite val = (SPSite)(FeatureHelper.Instance.IsKilled(VroomXGeoKillSwitch_GetProofTokenedUrls, "10/20/2017", "VroomXGeoKillSwitch_GetProofTokenedUrls") ? ((object)new SPSite(itemUrls[0])) : ((object)new SPSiteWrapper(itemUrls[0]).WrappedSite));
		SPSite val2 = val;
		try
		{
			SPWeb val3 = val.OpenWeb();
			try
			{
				foreach (string itemUrl in itemUrls)
				{
					if (!itemUrl.StartsWith(val3.Url, StringComparison.OrdinalIgnoreCase))
					{
						throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "All urls need to be from the same site.");
					}
					text = ProofTokenUtility.AddHashedProofTokenToUri(val3, new Uri(itemUrl), DateTime.UtcNow.AddDays(1.0), false, false).OriginalString;
					uriBuilder2.Path = SPUrlUtility.CombineUrl(new string[4]
					{
						"v1.0",
						"shares",
						"u!" + SPHttpUtility.Base64UrlEncode(text),
						"driveItem"
					});
					list.Add(uriBuilder2.Uri.ToString());
				}
				return list;
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}
}
