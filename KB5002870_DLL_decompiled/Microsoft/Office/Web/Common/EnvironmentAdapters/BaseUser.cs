using System;
using Microsoft.Office.ConnectedServices.Identity;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

[Serializable]
public abstract class BaseUser : IBaseUser
{
	public abstract bool IsAuthenticated { get; }

	public abstract string UserString { get; }

	public virtual string DisplayName => null;

	public abstract RegionalSettings RegionalSettings { get; }

	public virtual Guid UserGuid => Guid.Empty;

	public virtual bool ShouldShowAds => false;

	public virtual bool IsFacebookUser => false;

	public virtual string ExtraAuthenticationData => string.Empty;

	public virtual bool NeedsSignOutChecking => false;

	public virtual string LogString => UserString;

	public virtual string MemberName => null;

	public virtual string SigninName => null;

	public virtual AuthResult AuthInfo => null;

	public virtual short LanguagePreference => 0;

	public virtual string Country => null;

	public virtual int Region => 0;

	public virtual uint TargetId => 0u;

	public virtual string ProxyTicket => string.Empty;

	public virtual uint Reputation => 0u;

	public virtual int LegalAgeGroup => -1;

	public abstract bool IsSameUser(BaseUser user);

	public abstract byte[] SerializeBaseUser();
}
