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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class GetUserOofSettingsResponse
{
	private ResponseMessageType responseMessageField;

	private UserOofSettings oofSettingsField;

	private ExternalAudience allowExternalOofField;

	private bool allowExternalOofFieldSpecified;

	[XmlElement(Order = 0)]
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

	[XmlElement(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", Order = 1)]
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

	[XmlElement(Order = 2)]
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
