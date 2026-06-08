using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.SharePoint.Portal;

internal sealed class CapabilitiesUtility : SPWebEventReceiver
{
	private SPSite m_SiteContext;

	private UserProfileManager m_UPM;

	private string m_UserLoginName;

	private byte[] m_UserSID;

	private bool m_Initialized;

	public CapabilitiesUtility()
	{
	}

	internal CapabilitiesUtility(SPSite site)
	{
		m_Initialized = InitializeContext(site);
	}

	private bool InitializeContext(SPSite site)
	{
		bool result = false;
		if (site == null)
		{
			throw new ArgumentException("SPSite not supplied as context to CapabilitiesUtility");
		}
		try
		{
			m_SiteContext = site;
			SPUser owner = m_SiteContext.Owner;
			m_UserLoginName = ((SPPrincipal)owner).LoginName;
			if (UserProfileGlobal.IsFlightEnabled(ExpFeatureId.UserProfileUPNRenaming))
			{
				m_UserSID = Helpers.GetUpaSidForWssUser(owner);
			}
			try
			{
				if (SPClaimProviderManager.IsEncodedClaim(m_UserLoginName))
				{
					m_UserLoginName = UserProfileGlobal.EnsureWindowsLegacyAndClaimsEquivalence(m_UserLoginName);
				}
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(2495621u, ULSCat.msoulscat_SPS_PersonalSiteInstantiation, ULSTraceLevel.Medium, "Unable to decode claim '{0}' for Capabilities Utility.", m_UserLoginName);
			}
			SPServiceContext context = SPServiceContext.GetContext(m_SiteContext);
			m_UPM = new UserProfileManager(context);
			RegisterSiteDeletingEventReceiverIfRequired();
			result = true;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1853122u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "PersonalSiteCapabilities: InitializeContext failed for Site = [{0}]", ex2.ToString());
		}
		return result;
	}

	private bool int_FindUserProfile(out UserProfile userProfile)
	{
		bool result = false;
		bool flag = UserProfileGlobal.IsFlightEnabled(ExpFeatureId.UserProfileUPNRenaming);
		try
		{
			if (!flag)
			{
				userProfile = new UserProfile(m_UPM, m_UserLoginName, doNotResolveToMasterAccount: false, forceUserIsSelf: true, loadFullProfile: true);
			}
			else
			{
				userProfile = new UserProfile(m_UPM, m_UserSID, loadFullProfile: true, loadColleagueRecordIds: false, forceIsSelf: true);
			}
			result = true;
		}
		catch (Exception ex)
		{
			userProfile = null;
			string text = (flag ? BitConverter.ToString(m_UserSID) : "unknown");
			ULS.SendTraceTag(2474185u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "PersonalSiteCapabilities: (Add) Unable to locate user profile for: {0} (SID: {1}) : {2}", m_UserLoginName, text, ex);
		}
		return result;
	}

	private bool SiteDeletingEventReceiverRegistered()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		foreach (SPEventReceiverDefinition item in (SPBaseCollection)m_SiteContext.EventReceivers)
		{
			SPEventReceiverDefinition val = item;
			if (val.Class == typeof(CapabilitiesUtility).FullName)
			{
				return true;
			}
		}
		return false;
	}

	private void RegisterSiteDeletingEventReceiverIfRequired()
	{
		try
		{
			if (!SiteDeletingEventReceiverRegistered())
			{
				SPEventReceiverDefinition val = m_SiteContext.EventReceivers.Add();
				Type typeFromHandle = typeof(CapabilitiesUtility);
				val.Type = (SPEventReceiverType)201;
				val.Assembly = typeFromHandle.Assembly.FullName;
				val.Class = typeFromHandle.FullName;
				val.Synchronization = (SPEventReceiverSynchronization)1;
				val.Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2114850u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "PersonalSiteCapabilities: Failed to register site deleting event receiver [{0}]", ex.ToString());
		}
	}

	public override void SiteDeleting(SPWebEventProperties properties)
	{
		try
		{
			SPWeb web = properties.Web;
			SPSite site = web.Site;
			if (!m_Initialized)
			{
				m_Initialized = InitializeContext(site);
			}
			if (m_Initialized && int_FindUserProfile(out var userProfile))
			{
				userProfile.OnPersonalSiteDeleting();
			}
			else
			{
				ULS.SendTraceTag(2114851u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "PersonalSiteCapabilities: Profile clean-up of during SiteDeleting has failed. [context not initialized or user not found]");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2487580u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "PersonalSiteCapabilities: Site Deleting Event Receiver failed to execute completely for Site = [{0}]", ex.ToString());
		}
	}

	internal void Add(PersonalSiteCapabilities Capabilities)
	{
		if (!m_Initialized)
		{
			ULS.SendTraceTag(1861699u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "PersonalSiteCapabilities: (Add) failed - not Initialized, this is a performance warning");
			return;
		}
		try
		{
			if (int_FindUserProfile(out var userProfile))
			{
				userProfile.UpdatePersonalSiteCapabilities(userProfile.PersonalSiteCapabilities | Capabilities);
			}
		}
		catch (Exception ex)
		{
			string text = (UserProfileGlobal.IsFlightEnabled(ExpFeatureId.UserProfileUPNRenaming) ? BitConverter.ToString(m_UserSID) : "unknown");
			ULS.SendTraceTag(2487581u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "PersonalSiteCapabilities: (Add) An unexpected error occured: {0} (SID: {1}) : {2}", m_UserLoginName, text, ex);
		}
	}

	internal void Remove(PersonalSiteCapabilities Capabilities)
	{
		if (!m_Initialized)
		{
			ULS.SendTraceTag(1861700u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "PersonalSiteCapabilities: (Remove) failed - not Initialized, this is a performance warning");
			return;
		}
		try
		{
			if (int_FindUserProfile(out var userProfile))
			{
				PersonalSiteCapabilities personalSiteCapabilities = userProfile.PersonalSiteCapabilities;
				userProfile.UpdatePersonalSiteCapabilities(personalSiteCapabilities & ~Capabilities);
			}
		}
		catch (Exception ex)
		{
			string text = (UserProfileGlobal.IsFlightEnabled(ExpFeatureId.UserProfileUPNRenaming) ? BitConverter.ToString(m_UserSID) : "unknown");
			ULS.SendTraceTag(2474186u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "PersonalSiteCapabilities: (Remove) An unexpected error occured: {0} (SID: {1}): {2}", m_UserLoginName, text, ex);
		}
	}

	internal bool VerifyCapabilities(PersonalSiteCapabilities capabilities)
	{
		if (!m_Initialized)
		{
			ULS.SendTraceTag(5572486u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "CapabilitiesUtility: VerifyCapabilities failed - not initialized");
			return false;
		}
		bool result = false;
		try
		{
			if (int_FindUserProfile(out var userProfile))
			{
				result = HasCapabilities(userProfile, capabilities);
			}
			else
			{
				ULS.SendTraceTag(5572487u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "CapabilitiesUtility: VerifyCapabilities failed - profile not found");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5572488u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "CapabilitiesUtility: VerifyCapabilities failed - exception: {0}", ex);
		}
		return result;
	}

	private static bool HasCapabilities(UserProfile userProfile, PersonalSiteCapabilities capabilities)
	{
		return (userProfile.PersonalSiteCapabilities & capabilities) == capabilities;
	}

	private static PersonalSiteCapabilities Common(UserProfile userProfile1, UserProfile userProfile2)
	{
		return userProfile1.PersonalSiteCapabilities & userProfile2.PersonalSiteCapabilities;
	}

	internal void EnsureCapabilities(PersonalSiteCapabilities Capabilities)
	{
		Add(Capabilities);
	}
}
