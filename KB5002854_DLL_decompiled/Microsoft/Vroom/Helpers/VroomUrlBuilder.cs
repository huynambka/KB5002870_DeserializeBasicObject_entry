using System;
using System.Collections.Specialized;
using System.Web;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Application.Formatter.Serialization;
using Microsoft.Vroom.Models.Keys;
using Microsoft.Vroom.Wrappers;
using OneDrive.DotNetUtilities.Extensions.Collections;

namespace Microsoft.Vroom.Helpers;

internal static class VroomUrlBuilder
{
	public static UriBuilder BuildDriveUrl(ISPWeb targetWeb, DriveKey targetDrive, IStringSerializer<DriveKey> driveKeySerializer, IFeatureHelper featureHelper)
	{
		UriBuilder uriBuilder = new UriBuilder(string.Format(arg0: (!featureHelper.IsKilled(VroomSPConstants.KillSwitches.UseSPResourcePathForUrls, "20180321", "UseSPResourcePathForUrls")) ? targetWeb.Path.ToUri().AbsoluteUri : targetWeb.Url, format: VroomSPConstants.UrlTemplates.Drives, arg1: driveKeySerializer.Serialize(targetDrive)));
		uriBuilder.Port = -1;
		return uriBuilder;
	}

	public static UriBuilder BuildOperationUrl(ISPWeb targetWeb, DriveKey targetDrive, string operationId, IStringSerializer<DriveKey> driveKeySerializer, IFeatureHelper featureHelper)
	{
		UriBuilder uriBuilder = BuildDriveUrl(targetWeb, targetDrive, driveKeySerializer, featureHelper);
		uriBuilder.Path = string.Format(VroomSPConstants.UrlTemplates.Segments.Operations, uriBuilder.Path, operationId);
		return uriBuilder;
	}

	public static UriBuilder BuildOperationUrlForMoveCopyRedirect(ISPWeb sourceWeb, DriveKey sourceDrive, string operationId, string operationContext, ISPWeb targetWeb, ISPList targetList, DriveKey targetDrive, string targetServerRelativeUrl, IStringSerializer<DriveKey> driveKeySerializer, IFeatureHelper featureHelper, bool addProofToken = true)
	{
		string text = SPHttpUtility.UrlPathEncode(SPUrlUtility.CombineUrl(new string[3]
		{
			BuildDriveUrl(targetWeb, targetDrive, driveKeySerializer, featureHelper).ToString(),
			"root:",
			targetServerRelativeUrl.Substring(targetList.RootFolder.ServerRelativeUrl.Length)
		}), false);
		UriBuilder uriBuilder = BuildOperationUrl(sourceWeb, sourceDrive, operationId, driveKeySerializer, featureHelper);
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString("");
		nameValueCollection.Add("c", operationContext);
		nameValueCollection.Add("trl", SPHttpUtility.Base64UrlEncode(text));
		nameValueCollection.Add("v", "2.1");
		uriBuilder.Query = NameValueCollectionExtensions.ToQueryString(nameValueCollection);
		if (!addProofToken)
		{
			return uriBuilder;
		}
		return new UriBuilder(ProofTokenUtility.AddHashedProofTokenToUri(SPWrapperBase<SPWeb>.Unwrap(sourceWeb), uriBuilder.Uri, DateTime.UtcNow.AddDays(1.0), false, false));
	}

	public static string ConvertAbsolutePathToSPPath(string path, out string driveId, out string itemId)
	{
		driveId = null;
		itemId = null;
		if (path == null)
		{
			return ConvertAbsolutePathToSPPath(null);
		}
		string[] array = path.TrimStart('/').Split('/');
		for (int i = 0; array.Length > i && i < 3; i++)
		{
			int num;
			if (array[i].Equals("drives", StringComparison.OrdinalIgnoreCase) && array.Length > (num = i + 1))
			{
				driveId = array[num];
				i = num;
				continue;
			}
			if (array[i].Equals("drive", StringComparison.OrdinalIgnoreCase))
			{
				driveId = "drive";
				continue;
			}
			if (array[i].Equals("items", StringComparison.OrdinalIgnoreCase) && array.Length > (num = i + 1))
			{
				itemId = array[num].TrimEnd(':');
				break;
			}
			if (array[i].Equals("root", StringComparison.OrdinalIgnoreCase) || array[i].Equals("root:", StringComparison.OrdinalIgnoreCase))
			{
				itemId = "root";
				break;
			}
		}
		return ConvertAbsolutePathToSPPath(path);
	}

	public static string ConvertAbsolutePathToSPPath(string path)
	{
		if (path == null)
		{
			path = "/";
		}
		int num = path.IndexOf(':');
		if (num > 0)
		{
			path = path.Substring(num + 1);
			if (string.IsNullOrEmpty(path))
			{
				path = "/";
			}
		}
		return path;
	}
}
