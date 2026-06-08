using System;
using System.Web.UI;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Portal.WebControls;

namespace Microsoft.SharePoint.Portal.MobileControls;

[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
internal class ProfileManipulator : IProfileManipulator
{
	private Page m_page;

	private ProfilePropertyLoader m_loader;

	private UserProfile m_profileLoaded;

	private UserProfile m_profileCurrentUser;

	public ProfilePropertyLoader ProfilePropertyLoader
	{
		get
		{
			if (m_loader == null)
			{
				m_loader = ProfilePropertyLoader.FindLoader(m_page);
			}
			return m_loader;
		}
	}

	public UserProfile ProfileLoaded
	{
		get
		{
			if (m_profileLoaded == null && ProfilePropertyLoader != null)
			{
				m_profileLoaded = ProfilePropertyLoader.ProfileLoaded;
			}
			return m_profileLoaded;
		}
	}

	public UserProfile ProfileCurrentUser
	{
		get
		{
			if (m_profileCurrentUser == null && ProfilePropertyLoader != null)
			{
				m_profileCurrentUser = ProfilePropertyLoader.ProfileCurrentUser;
			}
			return m_profileCurrentUser;
		}
	}

	public bool IsProfileOwner => ProfilePropertyLoader.IsProfileOwner;

	public ProfileManipulator(Page page)
	{
		m_page = page;
	}

	public string GetProfileValue(string key)
	{
		return GetProfileValue(ProfileLoaded, key);
	}

	public string GetProfileValue(UserProfile profile, string key)
	{
		if (profile == null)
		{
			throw new ArgumentNullException("profile");
		}
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentNullException("key");
		}
		ProfileValueCollectionBase profileValueCollectionBase = profile[key];
		if (profileValueCollectionBase == null || profileValueCollectionBase.Value == null)
		{
			return string.Empty;
		}
		return profileValueCollectionBase.Value.ToString();
	}

	public void SetProfileValue(string key, string value)
	{
		SetProfileValue(ProfileLoaded, key, value);
	}

	public void SetProfileValue(UserProfile profile, string key, string value)
	{
		if (profile == null)
		{
			throw new ArgumentNullException("profile");
		}
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentNullException("key");
		}
		ProfileValueCollectionBase profileValueCollectionBase = profile[key];
		if (profileValueCollectionBase == null)
		{
			return;
		}
		try
		{
			profileValueCollectionBase.Value = value;
			profile.Commit();
		}
		catch (CommitPartialException)
		{
		}
		catch (CommitFailedException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
		catch (InvalidValueException)
		{
		}
		catch (Exception)
		{
		}
	}
}
