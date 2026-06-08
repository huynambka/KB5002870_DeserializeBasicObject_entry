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
public class SerializedSecurityContextType
{
	private string userSidField;

	private SidAndAttributesType[] groupSidsField;

	private SidAndAttributesType[] restrictedGroupSidsField;

	private string primarySmtpAddressField;

	[XmlElement(Order = 0)]
	public string UserSid
	{
		get
		{
			return userSidField;
		}
		set
		{
			userSidField = value;
		}
	}

	[XmlArray(Order = 1)]
	[XmlArrayItem("GroupIdentifier", IsNullable = false)]
	public SidAndAttributesType[] GroupSids
	{
		get
		{
			return groupSidsField;
		}
		set
		{
			groupSidsField = value;
		}
	}

	[XmlArray(Order = 2)]
	[XmlArrayItem("RestrictedGroupIdentifier", IsNullable = false)]
	public SidAndAttributesType[] RestrictedGroupSids
	{
		get
		{
			return restrictedGroupSidsField;
		}
		set
		{
			restrictedGroupSidsField = value;
		}
	}

	[XmlElement(Order = 3)]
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
}
