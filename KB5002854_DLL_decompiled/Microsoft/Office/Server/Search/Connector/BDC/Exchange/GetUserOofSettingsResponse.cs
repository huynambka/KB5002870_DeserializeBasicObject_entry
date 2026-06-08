using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class GetUserOofSettingsResponse
{
	private ResponseMessageType responseMessageField;

	private UserOofSettings oofSettingsField;

	private ExternalAudience allowExternalOofField;

	private bool allowExternalOofFieldSpecified;

	public ResponseMessageType ResponseMessage
	{
		get
		{
			return responseMessageField;
		}
		set
		{
			responseMessageField = value;
		}
	}

	[XmlElement(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public UserOofSettings OofSettings
	{
		get
		{
			return oofSettingsField;
		}
		set
		{
			oofSettingsField = value;
		}
	}

	public ExternalAudience AllowExternalOof
	{
		get
		{
			return allowExternalOofField;
		}
		set
		{
			allowExternalOofField = value;
		}
	}

	[XmlIgnore]
	public bool AllowExternalOofSpecified
	{
		get
		{
			return allowExternalOofFieldSpecified;
		}
		set
		{
			allowExternalOofFieldSpecified = value;
		}
	}
}
