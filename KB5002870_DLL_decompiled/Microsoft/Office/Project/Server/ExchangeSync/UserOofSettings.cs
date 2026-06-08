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
public class UserOofSettings
{
	private OofState oofStateField;

	private ExternalAudience externalAudienceField;

	private Duration durationField;

	private ReplyBody internalReplyField;

	private ReplyBody externalReplyField;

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
