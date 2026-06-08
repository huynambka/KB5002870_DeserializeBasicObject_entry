using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlRoot("SerializedSecurityContext", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class SerializedSecurityContextType : SoapHeader
{
	private string userSidField;

	private SidAndAttributesType[] groupSidsField;

	private SidAndAttributesType[] restrictedGroupSidsField;

	private string primarySmtpAddressField;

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
