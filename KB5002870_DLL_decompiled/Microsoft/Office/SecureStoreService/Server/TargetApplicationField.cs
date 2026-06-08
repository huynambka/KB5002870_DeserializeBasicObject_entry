using System;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class TargetApplicationField : ITargetApplicationField
{
	private const int maxApplicationFieldCount = 10;

	private const int minApplicationFieldCount = 1;

	private SecureStoreCredentialType credentialType;

	private bool masked;

	private string name;

	public static int MaxApplicationFieldCount => 10;

	public static int MinApplicationFieldCount => 1;

	public SecureStoreCredentialType CredentialType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return credentialType;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			credentialType = value;
		}
	}

	public bool IsMasked
	{
		get
		{
			return masked;
		}
		set
		{
			masked = value;
		}
	}

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			ValidateTargetApplicationFieldName(name);
			name = value;
		}
	}

	public TargetApplicationField()
	{
	}

	public TargetApplicationField(string name, bool masked, SecureStoreCredentialType credentialType)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		ValidateTargetApplicationFieldName(name);
		this.name = name;
		this.masked = masked;
		this.credentialType = credentialType;
	}

	internal static void ValidateTargetApplicationFieldName(string name)
	{
		TargetApplication.ValidateStringLength(name, isNullable: false, 1, 256, "name");
	}
}
