using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class UserIdType
{
	private string sIDField;

	private string primarySmtpAddressField;

	private string displayNameField;

	private DistinguishedUserType distinguishedUserField;

	private bool distinguishedUserFieldSpecified;

	[XmlElement(Order = 0)]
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

	[XmlElement(Order = 1)]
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

	[XmlElement(Order = 2)]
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

	[XmlElement(Order = 3)]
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
}
