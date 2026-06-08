using System;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Delve;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.Office.Server.Search.EmailDigest.Common;

internal class ManagerBase
{
	private const string ColorCSS = "<a style='color:#999;' href={0}>";

	private const string AnchorTag = "</a>";

	private readonly string ULSPrefix;

	internal ManagerBase()
	{
	}

	internal ManagerBase(string ULSPrefix)
	{
		this.ULSPrefix = ULSPrefix;
	}

	protected bool IsCurrentUserOptedOut(string personEmail, UserProfileManager profileManger)
	{
		try
		{
			UserProfile userProfileByEmail = profileManger.GetUserProfileByEmail(personEmail);
			return DelveSettings.GetFlag(userProfileByEmail, DelveSettings.Flag.EmailDigestOptOut);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7644048u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, ULSPrefix + "Cannot get profile or delve settings for the user. Will consider it opted out. Exception: {0}", ex.GetType());
			return true;
		}
	}

	protected void PopulateDelveIcon(ContentBase content, TenantCacheBase tenantCache, string delveIconName, string iconFileExtension)
	{
		if (tenantCache.DelveIconCache.Data == null)
		{
			tenantCache.DelveIconCache = CommonUtils.GetDelveIcon(delveIconName, iconFileExtension);
			ULS.SendTraceTag(7644049u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, ULSPrefix + "loaded Delve icon");
		}
		content.DelveIcon = tenantCache.DelveIconCache;
	}

	protected void PopulateContentId(ContentBase content)
	{
		content.Id = Guid.NewGuid();
		content.SlapiLogEntries["contentId"] = content.Id.ToString();
	}

	protected void PopulateLinkToUnsubscribe(ContentBase content, TenantCacheBase tenantCache)
	{
		content.LinkToUnsubscribe = CommonUtils.GetUnsubscribeLink(tenantCache.DelveUserPath, content.Id);
	}

	protected void PopulateUnsubscribeText(ContentBase content, string unsubscribeString)
	{
		try
		{
			content.UnsubscribeText = unsubscribeString.Replace("{0}", string.Format(CultureInfo.InvariantCulture, "<a style='color:#999;' href={0}>", new object[1] { content.LinkToUnsubscribe })).Replace("{1}", "</a>");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7644050u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, ULSPrefix + "Failed to extract Unsubscribe Text {0}", ex.GetType());
		}
	}

	protected string GenerateHtml(ContentBase content, IEmailXslt emailXslt)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		DataContractSerializer dataContractSerializer = new DataContractSerializer(content.GetType(), CommonUtils.KnownXsltTypes);
		SPChunkedStream val = new SPChunkedStream();
		try
		{
			dataContractSerializer.WriteObject((Stream)(object)val, content);
			((Stream)(object)val).Position = 0L;
			ULS.SendTraceTag(7644051u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "serialized content length: {0}", ((Stream)(object)val).Length);
			content.SlapiLogEntries["contentlength"] = ((Stream)(object)val).Length;
			return emailXslt.GetHtml((Stream)(object)val);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
