using System;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom;

namespace Microsoft.FileServices;

internal static class DriveIdHelper
{
	private static readonly Guid DriveIdDecodeXGeoKillSwitch = Guid.Parse("6FD854A1-6F6F-4C79-9DE4-90A7A3B7492F");

	private static readonly Regex CompositeDriveIdPattern = new Regex("b![a-zA-Z0-9\\-_]{64}", RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex CompositeDriveIdPatternKilled = new Regex("b![a-zA-Z0-9\\-_]{64}", RegexOptions.Compiled);

	private static readonly Regex LegacyCompositeDriveIdPattern = new Regex("[a-zA-Z0-9\\-_]{147}", RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex LegacyCompositeDriveIdPatternKilled = new Regex("[a-zA-Z0-9\\-_]{147}", RegexOptions.Compiled);

	private static readonly Func<string, CompositeDriveId>[] Decoders = new Func<string, CompositeDriveId>[6] { DecodeMe, DecodeComposite, DecodeLegacyComposite, DecodeLegacy, DecodeOid, DecodeUpn };

	internal static CompositeDriveId Decode(string id)
	{
		if (string.IsNullOrWhiteSpace(id))
		{
			string message = "A valid drive id must be provided.";
			throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message);
		}
		ULS.SendTraceTag(19173390u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "DecodeDriveId: Encoded id received='{0}'", new object[1] { id });
		CompositeDriveId compositeDriveId = null;
		Func<string, CompositeDriveId>[] decoders = Decoders;
		foreach (Func<string, CompositeDriveId> func in decoders)
		{
			try
			{
				compositeDriveId = func(id);
				if (compositeDriveId != null)
				{
					break;
				}
			}
			catch (SiteMovedFileServiceException)
			{
				if (!FeatureHelper.Instance.IsKilled(DriveIdDecodeXGeoKillSwitch, "9/29/2017", "DriveIdDecodeXGeoKillSwitch"))
				{
					throw;
				}
			}
			catch
			{
			}
		}
		if (compositeDriveId == null)
		{
			string message2 = "The provided drive id appears to be malformed, or does not represent a valid drive.";
			throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message2);
		}
		return compositeDriveId;
	}

	internal static string Encode(Guid siteId, Guid webId, Guid docLibId)
	{
		return DriveIdHelper.Encode(siteId, webId, docLibId);
	}

	private static CompositeDriveId DecodeComposite(string id)
	{
		CompositeDriveId result = null;
		if (FileServiceHelper.SelectKillSwitchedObject(VroomSPConstants.KillSwitches.UseCultureInvariantRegexKillSwitch, "20180410", "UseCultureIgnoreForRegexKillSwitch", CompositeDriveIdPattern, CompositeDriveIdPatternKilled).IsMatch(id))
		{
			byte[] src = SPHttpUtility.FromBase64UrlEncodeString(id.Substring("b!".Length));
			byte[] array = new byte[16];
			Buffer.BlockCopy(src, 0, array, 0, 16);
			Guid siteId = new Guid(array);
			Buffer.BlockCopy(src, 16, array, 0, 16);
			Guid webId = new Guid(array);
			Buffer.BlockCopy(src, 32, array, 0, 16);
			Guid listId = new Guid(array);
			result = new CompositeDriveId(siteId, webId, listId);
		}
		return result;
	}

	private static CompositeDriveId DecodeLegacyComposite(string id)
	{
		CompositeDriveId result = null;
		if (FileServiceHelper.SelectKillSwitchedObject(VroomSPConstants.KillSwitches.UseCultureInvariantRegexKillSwitch, "20180410", "UseCultureIgnoreForRegexKillSwitch", LegacyCompositeDriveIdPattern, LegacyCompositeDriveIdPatternKilled).IsMatch(id))
		{
			byte[] bytes = SPHttpUtility.FromBase64UrlEncodeString(id);
			string text = Encoding.UTF8.GetString(bytes);
			ULS.SendTraceTag(19173391u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "DecodeDriveId: Decoded id='{0}'", new object[1] { text });
			string[] array = text.Split(',');
			if (array.Length != 3)
			{
				ULS.SendTraceTag(19173392u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "DecodeDriveId: Decoded id has '{0}' segments while we expected '{1}'", new object[2] { array.Length, 3 });
				return null;
			}
			if (!Guid.TryParse(array[0], out var result2))
			{
				ULS.SendTraceTag(19173393u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "DecodeDriveId: Could not parse the siteId '{0}' in the composite id", new object[1] { array[0] });
				string message = "The provided drive id is malformed.";
				throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message);
			}
			if (!Guid.TryParse(array[1], out var result3))
			{
				ULS.SendTraceTag(19173394u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "DecodeDriveId: Could not parse the webId '{0}' in the composite id", new object[1] { array[1] });
				string message2 = "The provided drive id is malformed.";
				throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message2);
			}
			if (!Guid.TryParse(array[2], out var result4))
			{
				ULS.SendTraceTag(19173395u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "DecodeDriveId: Could not parse the document library id '{0}' in the composite id", new object[1] { array[2] });
				string message3 = "The provided drive id is malformed.";
				throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, message3);
			}
			result = new CompositeDriveId(result2, result3, result4);
		}
		return result;
	}

	private static CompositeDriveId DecodeLegacy(string id)
	{
		CompositeDriveId result = null;
		if (SPContext.Current == null)
		{
			ULS.SendTraceTag(19173396u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Drive.GetById: SPContext.Current is null");
			throw new AssertionFileServiceException(null, exposeMessageToClient: false, isExpected: false, null, "Request context is null");
		}
		if (!FileServiceHelper.DecodeId(id, SPContext.Current.Site.ID, SPContext.Current.Site.ID).Equals(Guid.Empty))
		{
			SPDocumentLibrary val = FileService.DefaultDocumentLibrary(SPContext.Current.Web);
			SPWeb parentWeb = ((SPList)val).ParentWeb;
			SPSite site = parentWeb.Site;
			result = new CompositeDriveId(site.ID, parentWeb.ID, ((SPList)val).ID);
		}
		return result;
	}

	private static CompositeDriveId DecodeMe(string id)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		CompositeDriveId result = null;
		if ("me".Equals(id, StringComparison.OrdinalIgnoreCase))
		{
			IProfileProxy profileProxy = ProfileProxyProvider.GetProfileProxy();
			string mySiteUrl = profileProxy.GetMySiteUrl();
			if (!FeatureHelper.Instance.IsKilled(DriveIdDecodeXGeoKillSwitch, "10/20/2017", "DriveIdDecodeXGeoKillSwitch"))
			{
				SPSite wrappedSite = new SPSiteWrapper(mySiteUrl, redirectIfHostMismatch: true).WrappedSite;
				try
				{
					result = DeriveCompositeDriveIdFromSite(wrappedSite);
				}
				finally
				{
					((IDisposable)wrappedSite)?.Dispose();
				}
			}
			else
			{
				SPSite val = new SPSite(mySiteUrl);
				try
				{
					result = DeriveCompositeDriveIdFromSite(val);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
		}
		return result;
	}

	private static CompositeDriveId DecodeOid(string id)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		CompositeDriveId result = null;
		try
		{
			if (Guid.TryParse(id, out var result2))
			{
				IProfileProxy profileProxy = ProfileProxyProvider.GetProfileProxy();
				string mySiteUrlFromOid = profileProxy.GetMySiteUrlFromOid(result2);
				if (!FeatureHelper.Instance.IsKilled(DriveIdDecodeXGeoKillSwitch, "10/20/2017", "DriveIdDecodeXGeoKillSwitch"))
				{
					SPSite wrappedSite = new SPSiteWrapper(mySiteUrlFromOid, redirectIfHostMismatch: true).WrappedSite;
					try
					{
						result = DeriveCompositeDriveIdFromSite(wrappedSite);
					}
					finally
					{
						((IDisposable)wrappedSite)?.Dispose();
					}
				}
				else
				{
					SPSite val = new SPSite(mySiteUrlFromOid);
					try
					{
						result = DeriveCompositeDriveIdFromSite(val);
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
			}
		}
		catch (UserNotFoundException)
		{
		}
		return result;
	}

	private static CompositeDriveId DecodeUpn(string id)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		CompositeDriveId result = null;
		try
		{
			IProfileProxy profileProxy = ProfileProxyProvider.GetProfileProxy();
			string mySiteUrlFromUpn = profileProxy.GetMySiteUrlFromUpn(id);
			if (!FeatureHelper.Instance.IsKilled(DriveIdDecodeXGeoKillSwitch, "10/20/2017", "DriveIdDecodeXGeoKillSwitch"))
			{
				SPSite wrappedSite = new SPSiteWrapper(mySiteUrlFromUpn, redirectIfHostMismatch: true).WrappedSite;
				try
				{
					result = DeriveCompositeDriveIdFromSite(wrappedSite);
				}
				finally
				{
					((IDisposable)wrappedSite)?.Dispose();
				}
			}
			else
			{
				SPSite val = new SPSite(mySiteUrlFromUpn);
				try
				{
					result = DeriveCompositeDriveIdFromSite(val);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
		}
		catch (UserNotFoundException)
		{
		}
		return result;
	}

	private static CompositeDriveId DeriveCompositeDriveIdFromSite(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		SPList val = (SPList)(object)FileService.DefaultDocumentLibrary(rootWeb);
		return new CompositeDriveId(site.ID, rootWeb.ID, val.ID);
	}
}
