using System;
using Microsoft.Office.ConnectedServices.Identity;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public interface IBaseUser
{
	bool IsAuthenticated { get; }

	string UserString { get; }

	string DisplayName { get; }

	RegionalSettings RegionalSettings { get; }

	Guid UserGuid { get; }

	bool ShouldShowAds { get; }

	bool IsFacebookUser { get; }

	string ExtraAuthenticationData { get; }

	bool NeedsSignOutChecking { get; }

	string LogString { get; }

	string MemberName { get; }

	string SigninName { get; }

	AuthResult AuthInfo { get; }

	short LanguagePreference { get; }

	string Country { get; }

	int Region { get; }

	uint Reputation { get; }

	uint TargetId { get; }

	string ProxyTicket { get; }

	int LegalAgeGroup { get; }

	bool IsSameUser(BaseUser user);

	byte[] SerializeBaseUser();
}
