using System;

namespace Microsoft.AnalysisServices.Tabular;

public class ExternalModelRoleMember : ModelRoleMember
{
	public new string IdentityProvider
	{
		get
		{
			return base.IdentityProvider;
		}
		set
		{
			if (Parent != null)
			{
				throw new InvalidOperationException(TomSR.Exception_CantChangeImmutableProperty("IdentityProvider", "ExternalModelRoleMember"));
			}
			OnPropertySettingIdentityProvider(value);
			base.IdentityProvider = value;
		}
	}

	public new RoleMemberType MemberType
	{
		get
		{
			return base.MemberType;
		}
		set
		{
			if (Parent != null)
			{
				throw new InvalidOperationException(TomSR.Exception_CantChangeImmutableProperty("MemberType", "ExternalModelRoleMember"));
			}
			base.MemberType = value;
		}
	}

	private void OnAfterConstructor()
	{
		IdentityProvider = "default";
	}

	private void OnPropertySettingIdentityProvider(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			throw new ArgumentException(TomSR.Exception_ExternalRoleMemberEmptyIdentityProvider);
		}
	}

	public ExternalModelRoleMember()
	{
		OnAfterConstructor();
	}

	internal override MetadataObject CreateObjectOfSameType()
	{
		return new ExternalModelRoleMember();
	}
}
