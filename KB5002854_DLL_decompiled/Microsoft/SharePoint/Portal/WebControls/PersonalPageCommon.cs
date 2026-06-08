using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PersonalPageCommon : IPersonalPage
{
	private SPSite m_objSite;

	private SPWeb m_objWeb;

	private bool m_manualLoadSite;

	private string m_strPersonalSiteUrl;

	private string m_strPersonalSiteLayoutsUrl;

	private UserProfile m_objProfile;

	private UserProfile m_objMyProfile;

	private bool m_objMyProfileInited;

	private bool m_bIsPersonal;

	private bool m_bIsDisposed;

	protected ProfilePropertyLoader m_objLoader;

	public ProfilePropertyLoader ProfilePropertyLoader => m_objLoader;

	public bool IsProfileError
	{
		get
		{
			if (m_objLoader != null)
			{
				return m_objLoader.IsError;
			}
			return true;
		}
	}

	public bool IsPersonal => m_bIsPersonal;

	public SPSite PersonalSite
	{
		get
		{
			if (m_objSite == null)
			{
				try
				{
					if (m_objProfile != null)
					{
						m_objSite = m_objProfile.GetPersonalSite(GetPersonalSiteOptions.NoRootWebLoad);
						m_manualLoadSite = true;
					}
				}
				catch (UnauthorizedAccessException ex)
				{
					ResetAll();
					if (m_bIsPersonal)
					{
						ULS.SendTraceTag(2474888u, ULSCat.msoulscat_personalpages_cs, ULSTraceLevel.High, "UnauthorizedAccessException occurred in PersonalPageCommon.get_PersonalSite ({0}): {1}.", SPAlternateUrl.ContextUri.PathAndQuery, ex);
						SPUtility.HandleAccessDenied((Exception)ex);
					}
				}
			}
			return m_objSite;
		}
	}

	public SPWeb PersonalWeb
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Expected O, but got Unknown
			if (m_objWeb == null)
			{
				try
				{
					SPSite personalSite = PersonalSite;
					if (personalSite != null)
					{
						SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
						try
						{
							m_objWeb = personalSite.OpenWeb(personalSite.ServerRelativeUrl);
							SPSocialWebCache.PersonalWeb = m_objWeb;
						}
						finally
						{
							((IDisposable)val)?.Dispose();
						}
					}
				}
				catch (UnauthorizedAccessException ex)
				{
					ResetAll();
					if (m_bIsPersonal)
					{
						ULS.SendTraceTag(2474889u, ULSCat.msoulscat_personalpages_cs, ULSTraceLevel.High, "UnauthorizedAccessException occurred in PersonalPageCommon.get_PersonalWeb ({0}): {1}.", SPAlternateUrl.ContextUri.PathAndQuery, ex);
						SPUtility.HandleAccessDenied((Exception)ex);
					}
				}
			}
			return m_objWeb;
		}
	}

	public UserProfile Profile => m_objProfile;

	public UserProfile MyProfile
	{
		get
		{
			if (m_objMyProfileInited)
			{
				return m_objMyProfile;
			}
			try
			{
				m_objMyProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
			}
			catch
			{
				m_objMyProfile = null;
			}
			m_objMyProfileInited = true;
			return m_objMyProfile;
		}
	}

	public string PersonalSiteUrl => m_strPersonalSiteUrl;

	public string PersonalSiteLayoutsUrl => m_strPersonalSiteLayoutsUrl;

	public SPSite HostSite { get; private set; }

	public SPWeb HostWeb { get; private set; }

	private bool AtMySiteHost { get; set; }

	internal void Dispose()
	{
		if (m_bIsDisposed)
		{
			return;
		}
		if (m_manualLoadSite && m_objSite != null)
		{
			m_objSite.Close();
			m_objSite = null;
		}
		if (!AtMySiteHost)
		{
			if (HostWeb != null)
			{
				HostWeb.Dispose();
				HostWeb = null;
			}
			if (HostSite != null)
			{
				HostSite.Dispose();
				HostSite = null;
			}
		}
		m_bIsDisposed = true;
	}

	internal void OnInit(Page objPage)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PersonalPageCommon.OnInit");
		try
		{
			if (m_objLoader == null)
			{
				m_objLoader = ProfilePropertyLoader.FindLoader(objPage);
			}
			HandleCacheFallbackMode(objPage);
			if (m_objLoader != null)
			{
				m_bIsPersonal = false;
				m_objProfile = m_objLoader.ProfileLoaded;
			}
			else
			{
				m_bIsPersonal = true;
				ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
				profileLoader.LoadFullProfile = true;
				m_objMyProfile = profileLoader.GetUserProfile();
				m_objMyProfileInited = true;
				m_objProfile = m_objMyProfile;
			}
			if (m_objProfile != null && (m_objLoader == null || !m_objLoader.IsSkyDrivePage))
			{
				try
				{
					SPSite val2 = new SPSite(m_objProfile.UserProfileManager.MySiteHostUrl);
					if (val2 != null)
					{
						SPSite contextSite = SPControl.GetContextSite(HttpContext.Current);
						AtMySiteHost = contextSite != null && contextSite.ID == val2.ID;
						if (AtMySiteHost)
						{
							val2.Dispose();
							HostSite = contextSite;
							HostWeb = HostSite.RootWeb;
						}
						else
						{
							HostSite = val2;
							HostWeb = HostSite.OpenWeb(HostSite.ServerRelativeUrl, (SPSiteOpenWebOptions)1);
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2486620u, ULSCat.msoulscat_personalpages_cs, ULSTraceLevel.High, "Could not open my site host", ex);
				}
			}
			if ((m_objLoader == null || !m_objLoader.IsError) && m_objProfile != null)
			{
				string text = (string)m_objProfile["PersonalSpace"].Value;
				text = ((text != null) ? PersonalSpaceGlobal.EnsureTrailingSlash(text) : null);
				SPSite site = SPContext.Current.Site;
				if (site.RootWeb.WebTemplateId == 21 && PersonalSpaceGlobal.EnsureTrailingSlash(site.ServerRelativeUrl).Equals(text, StringComparison.OrdinalIgnoreCase))
				{
					m_objSite = site;
					m_manualLoadSite = false;
				}
				m_strPersonalSiteUrl = m_objProfile.MakePersonalSiteUrl();
				m_strPersonalSiteLayoutsUrl = ((m_strPersonalSiteUrl != null) ? (PersonalSpaceGlobal.EnsureTrailingSlash(m_strPersonalSiteUrl) + "_layouts/") : null);
			}
		}
		catch (UnauthorizedAccessException ex2)
		{
			ResetAll();
			if (m_bIsPersonal)
			{
				ULS.SendTraceTag(2474890u, ULSCat.msoulscat_personalpages_cs, ULSTraceLevel.High, "UnauthorizedAccessException occurred in PersonalPageCommon.OnInit ({0}): {1}.", SPAlternateUrl.ContextUri.PathAndQuery, ex2);
				SPUtility.HandleAccessDenied((Exception)ex2);
			}
		}
		catch (ArgumentNullException ex3)
		{
			ULS.SendTraceTag(930116211u, ULSCat.msoulscat_personalpages_cs, ULSTraceLevel.High, "Exception occurred viewing personal page ({0}): {1}.", SPAlternateUrl.ContextUri.PathAndQuery, ex3);
		}
		catch (Exception ex4)
		{
			ResetAll();
			if (!(ex4 is UserProfileException) && !(ex4 is SPException))
			{
				ULS.SendTraceTag(930116212u, ULSCat.msoulscat_personalpages_cs, ULSTraceLevel.High, "Exception occurred viewing personal page ({0}): {1}.", SPAlternateUrl.ContextUri.PathAndQuery, ex4);
				throw;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void HandleCacheFallbackMode(Page objPage)
	{
		if (SPAlternateUrl.ContextUri.ToString().EndsWith("newsfeed.aspx", StringComparison.OrdinalIgnoreCase) && m_objLoader == null)
		{
			objPage.Controls.Add(new ProfilePropertyLoader());
			m_objLoader = ProfilePropertyLoader.FindLoader(objPage);
		}
	}

	private void ResetAll()
	{
		if (m_manualLoadSite && m_objSite != null)
		{
			m_objSite.Close();
		}
		m_objSite = null;
		m_objWeb = null;
		SPSocialWebCache.PersonalWeb = null;
		m_strPersonalSiteUrl = null;
		m_strPersonalSiteLayoutsUrl = null;
	}
}
