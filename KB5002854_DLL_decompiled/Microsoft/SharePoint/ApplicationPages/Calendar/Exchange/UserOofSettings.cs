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
public class UserOofSettings
{
	private OofState oofStateField;

	private ExternalAudience externalAudienceField;

	private Duration durationField;

	private ReplyBody internalReplyField;

	private ReplyBody externalReplyField;

	[XmlElement(Order = 0)]
	public OofState OofState
	{
		get
		{
			return oofStateField;
		}
		set
		{
			oofStateField = value;
		}
	}

	[XmlElement(Order = 1)]
	public ExternalAudience ExternalAudience
	{
		get
		{
			return externalAudienceField;
		}
		set
		{
			externalAudienceField = value;
		}
	}

	[XmlElement(Order = 2)]
	public Duration Duration
	{
		get
		{
			return durationField;
		}
		set
		{
			durationField = value;
		}
	}

	[XmlElement(Order = 3)]
	public ReplyBody InternalReply
	{
		get
		{
			return internalReplyField;
		}
		set
		{
			internalReplyField = value;
		}
	}

	[XmlElement(Order = 4)]
	public ReplyBody ExternalReply
	{
		get
		{
			return externalReplyField;
		}
		set
		{
			externalReplyField = value;
		}
	}
}
