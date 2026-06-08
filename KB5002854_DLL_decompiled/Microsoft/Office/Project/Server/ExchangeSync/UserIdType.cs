using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class UserIdType
{
	private string sIDField;

	private string primarySmtpAddressField;

	private string displayNameField;

	private DistinguishedUserType distinguishedUserField;

	private bool distinguishedUserFieldSpecified;

	private string externalUserIdentityField;

	public string SID
	{
		get
		{
			return sIDField;
		}
		set
		{
			sIDField = value;
		}
	}

	public string PrimarySmtpAddress
	{
		get
		{
			return primarySmtpAddressField;
		}
		set
		{
			primarySmtpAddressField = value;
		}
	}

	public string DisplayName
	{
		get
		{
			return displayNameField;
		}
		set
		{
			displayNameField = value;
		}
	}

	public DistinguishedUserType DistinguishedUser
	{
		get
		{
			return distinguishedUserField;
		}
		set
		{
			distinguishedUserField = value;
		}
	}

	[XmlIgnore]
	public bool DistinguishedUserSpecified
	{
		get
		{
			return distinguishedUserFieldSpecified;
		}
		set
		{
			distinguishedUserFieldSpecified = value;
		}
	}

	public string ExternalUserIdentity
	{
		get
		{
			return externalUserIdentityField;
		}
		set
		{
			externalUserIdentityField = value;
		}
	}
}
