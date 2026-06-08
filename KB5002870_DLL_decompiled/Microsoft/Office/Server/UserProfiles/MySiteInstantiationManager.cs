using System;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Office.Server.SiteProvisioning;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.UserProfiles;

[Guid("18E8C9B8-6045-4853-9058-1E43FC03BB0C")]
internal class MySiteInstantiationManager : Microsoft.Office.Server.SiteProvisioning.SiteProvisioningManager<Microsoft.Office.Server.UserProfiles.MySiteProvisioningContext>
{
	internal class PersonalSiteInstantiationContext
	{
		internal SQMResult m_SQMResult;

		internal bool BlockDefaultDocLibAccess
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal bool CanCreatePersonalSite
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal bool CanPersonalize
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal bool CanUseMicrobloggingAndFollowing
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal bool CanUseStorage
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal Exception LastException
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal int MySiteHostLcid
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal bool MySiteHostSupportsPersonalSiteCreation
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal string QuotaTemplate
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal PersonalSiteInstantiationContext(UserProfileManager objManager, UserProfile userProfile)
		{
		}

		internal static string GetLayoutsFolder(int compatibilityLevel)
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}

		internal void AppendCanCreatePersonalSiteDiagnosticInformation(StringBuilder sb)
		{
		}

		internal PersonalSiteInstantiationState GetCanCreatePersonalSiteInstantiationFailureState()
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal enum SQMResult
	{
		Failure = 3,
		FullPersonalSite = 0,
		FullPersonalSiteS0 = 4,
		FullPersonalSiteS0WithDocumentWebParserDisabled = 7,
		FullPersonalSiteS0WithMUI = 6,
		FullPersonalSiteS0WithMUIAndDocumentWebParserDisabled = 8,
		FullPersonalSiteWithMUI = 5,
		MyBraryOnly = 2,
		SocialOnly = 1
	}

	protected override bool IgnoreCollisionWithDeletedSites
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal PersonalSiteInstantiationContext UserPersonalSiteInstantiationContext
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal MySiteInstantiationManager(UserProfile profile)
	{
	}

	internal MySiteInstantiationManager(Microsoft.Office.Server.UserProfiles.MySiteProvisioningContext provCtx)
	{
	}

	internal static PersonalSiteInstantiationContext InitPersonalSiteInstantiationContext(UserProfile profile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool GetNewMySiteUrl(UserProfile profile, out string relativeUrl, out string absoluteUrl)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void UpdateMySiteCreationMonitoringData(UserProfile profile, string error, PersonalSiteInstantiationState? state, bool allowUnsafeUpdates = false)
	{
	}

	internal static void PostSelfServiceCreateSite(UserProfile profile, SPSite site, ref string strError, Microsoft.Office.Server.UserProfiles.PersonalSiteConfiguration personalSiteConfiguration)
	{
	}

	internal static void RemovePermissionsFromList(SPList list)
	{
	}

	internal static bool IsExpectedMySiteUrl(UserProfile profile, string url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static long GetExecutionTime(SPMonitoredScope scope)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetEncodedUserClaim(string loginId, SPWeb web)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void SetUserLicenseAndQuotaForUser(UserProfile userProfile, SPSite mySiteHost, bool perUserQuotaFlightEnabled, ref bool isUserLicensedForMySites, out string quotaTemplateName)
	{
	}

	internal static void SetUserLicenseAndQuota(SPWebApplication webApp, string accountName, SPSite mySiteHost, out bool m_bIsUserLicensedForMySites, out string m_quotaTemplateName)
	{
	}

	internal static void SQMLogResult(SQMResult sqmResult)
	{
	}

	internal static Uri GetDesiredAbsoluteUri(UserProfile profile, Uri rootSiteUri)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetDesiredRelativeUrl(UserProfile profile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override void RunPreEnqueueingTasks()
	{
	}

	protected override void RunPostEnqueueingTasks()
	{
	}

	protected override SiteReconnectResult RunPreProvisioningTasks(out SPSite existingSite)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override void RunPostProvisioningTasks(SPSite newSite, SPWeb newRootWeb, SPMonitoredScope scope, ref string strError)
	{
	}

	protected override void HandleProvisioningException(Exception e)
	{
	}

	protected override bool CanSiteReconnect(SPSite site)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override Uri GetNextAbsoluteUri(int attemptIndex)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override void ReconnectToSite(SPSite existingSite)
	{
	}

	protected override Guid InitCorrelationId()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override string InitDenyPermissionsMaskGroupId()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override string InitDescription()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override Uri InitDesiredAbsoluteUri()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override string InitOwner()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override string InitOwnerName()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override string InitOwnerEmail()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override bool InitShareByEmailEnabled()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override bool InitIsShareByEmailGuestUser()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override string InitQuotaTemplate()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override Uri InitRootSiteUri()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override string InitSecondaryOwner()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override string InitTitle()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override string InitWebTemplate()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override void GetCreateSiteMonitorTags(out uint startTag, out uint successTag, out uint unexpectedFailureTag, out uint expectedFailureTag)
	{
	}

	internal static Microsoft.Office.Server.UserProfiles.PersonalSiteConfiguration InitPersonalSiteConfiguration(UserProfile profile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool ReconnectProfileToMySiteIfExist(out string siteUrl, out Guid siteId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static bool IsUserAssignedLicensesEligibleForPersonalSite(string accountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
