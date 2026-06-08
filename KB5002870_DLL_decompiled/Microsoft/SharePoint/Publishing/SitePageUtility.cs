using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Publishing;

internal static class SitePageUtility
{
	private const string CheckedOutUserIdField = "CheckedOutUserId";

	internal static readonly HashSet<char> IllegalChars = new HashSet<char>
	{
		'^', '\'', '"', '#', '%', '*', ':', '<', '>', '?',
		'/', '\\', '.', '|', '&', ',', ';', '+'
	};

	internal static readonly Version MinNewsFeatureVersion = new Version("16.0.1.0");

	private static readonly Guid PageApiExtensioKillSwitchId = new Guid("C73429F3-BD87-48B1-80DD-510420449030");

	private static readonly Guid VersionInfoNullKillSwitch = new Guid("3ab77da9-d117-48ca-b08b-174510e7f822");

	private static readonly char[] invalidPaddingChars = new char[2] { '.', ' ' };

	private static readonly char[] invalidFileNameChars = GetInvalidFileNameChars();

	internal static bool IsNewsDigestFlightEnabled
	{
		get
		{
			if (SPContext.Current != null)
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexNewsLetterApiExtension);
			}
			return false;
		}
	}

	internal static bool IsPageCloneFlightEnabled
	{
		get
		{
			if (SPContext.Current != null)
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexSitePagesCopyWithMetadata);
			}
			return false;
		}
	}

	internal static bool IsPageApiExtensionKillSwitchActivated => SPKillSwitch.IsActivated(PageApiExtensioKillSwitchId, "08/17/2017", "Extend SitePageAPIs");

	private static char[] GetInvalidFileNameChars()
	{
		List<char> list = new List<char>();
		list.AddRange(Path.GetInvalidFileNameChars());
		list.Add('#');
		list.Add('%');
		return list.ToArray();
	}

	internal static string GetNameFromTitle(string title)
	{
		char value = '-';
		bool flag = true;
		bool flag2 = false;
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < title.Length; i = checked(i + 1))
		{
			if (char.IsWhiteSpace(title[i]) || title[i] == '\u200b')
			{
				flag2 = true;
			}
			else if (!IllegalChars.Contains(title[i]))
			{
				if (flag2 && !flag)
				{
					stringBuilder.Append(value);
				}
				flag = false;
				flag2 = false;
				stringBuilder.Append(title[i]);
			}
		}
		return stringBuilder.ToString();
	}

	internal static void ThrowIfNewsNotAvailable()
	{
		if (!IsNewsAvailable())
		{
			ClientServiceException ex = new ClientServiceException();
			ex.ErrorInformation = new ErrorInformation
			{
				HttpStatusCode = HttpStatusCode.NotImplemented
			};
			throw ex;
		}
	}

	internal static bool IsNewsProvisionedAndActive()
	{
		if (IsNewsAvailable())
		{
			SPFeature sitePageResourcesFeature = GetSitePageResourcesFeature(SPContext.Current.Site);
			if (sitePageResourcesFeature != null && sitePageResourcesFeature.Version >= MinNewsFeatureVersion)
			{
				return true;
			}
		}
		return false;
	}

	internal static bool IsItemCheckedOutByCurrentUser(SPListItem item)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		return (int)item.Level == 255;
	}

	internal static bool IsNewsAvailable()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ClientSideTeamNews))
		{
			return false;
		}
		if (SPContext.IsCurrentContextInitialized && SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.ContentTypes != null)
		{
			SPContentType val = null;
			val = SPContext.Current.Web.AvailableContentTypes[SitePageCollection.SitePageContentTypeId];
			if (val != null)
			{
				return true;
			}
		}
		return false;
	}

	internal static UserInfo GetUserInfo(object userField, SPWeb web)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		UserInfo userInfo = new UserInfo();
		string text = userField as string;
		if (!string.IsNullOrEmpty(text))
		{
			SPFieldUserValue val = new SPFieldUserValue(web, text);
			userInfo.Name = val.Title;
			userInfo.Acronym = SharePointHomeServiceManager.GenerateSimpleAcronym(userInfo.Name);
			userInfo.Color = SharePointHomeServiceManager.GenerateBackgroundColor(userInfo.Name);
			userInfo.AccountName = val.LoginName;
		}
		return userInfo;
	}

	internal static SitePageVersionInfo GetPreviousVersionInfo(SPListItem item)
	{
		SitePageVersionInfo sitePageVersionInfo = new SitePageVersionInfo();
		SPListItemVersionCollection versions = item.Versions;
		int num = 1;
		if (((SPBaseCollection)versions).Count > num)
		{
			if (!SPKillSwitch.IsActivated(VersionInfoNullKillSwitch, "03/22/2018", "Version Info Null check"))
			{
				if (versions[num] != null && versions[num].CreatedBy != null && versions[num].CreatedBy.User != null)
				{
					sitePageVersionInfo.LastVersionCreated = versions[num].Created;
					sitePageVersionInfo.LastVersionCreatedBy = ((SPPrincipal)versions[num].CreatedBy.User).Name;
				}
				else
				{
					sitePageVersionInfo.LastVersionCreated = DateTime.MinValue;
					sitePageVersionInfo.LastVersionCreatedBy = string.Empty;
				}
			}
			else
			{
				sitePageVersionInfo.LastVersionCreated = versions[num].Created;
				sitePageVersionInfo.LastVersionCreatedBy = ((SPPrincipal)versions[num].CreatedBy.User).Name;
			}
		}
		else
		{
			sitePageVersionInfo.LastVersionCreated = DateTime.MinValue;
			sitePageVersionInfo.LastVersionCreatedBy = string.Empty;
		}
		return sitePageVersionInfo;
	}

	internal static bool IsSitePagesFeatureEnabled(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return web.Features[FeatureIds.SitePages] != null;
	}

	internal static SPFeature GetSitePageResourcesFeature(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		return site.Features[FeatureIds.SitePageResources];
	}

	internal static bool IsNewsReliabilityScenario(PromotedState promotedState)
	{
		return promotedState != PromotedState.NotPromoted;
	}

	internal static string GetUniqueFileName(SPFolder folder, string pageTitle)
	{
		return folder.GetUniqueFilename(SPResourcePath.FromDecodedUrl(string.Format(CultureInfo.InvariantCulture, "{0}.aspx", new object[1] { ComputeFileName(pageTitle) })), SPResourcePath.FromDecodedUrl("("), SPResourcePath.FromDecodedUrl(")")).DecodedUrl;
	}

	internal static string ComputeFileName(string title)
	{
		title = title.Trim(invalidPaddingChars);
		if (title.Length == 0)
		{
			return Path.GetFileNameWithoutExtension(Path.GetRandomFileName());
		}
		bool flag = SPKillSwitch.IsActivated(new Guid("116ba098-5bed-4493-aafa-167b8c985cab"), "02/12/2018", "SitePageWhiteSpaceToDash");
		StringBuilder stringBuilder = new StringBuilder(title.Length);
		string text = title;
		foreach (char c in text)
		{
			char value = ((Array.IndexOf(invalidFileNameChars, c) == -1 && (flag || !char.IsWhiteSpace(c))) ? c : '-');
			stringBuilder.Append(value);
		}
		return stringBuilder.ToString();
	}
}
