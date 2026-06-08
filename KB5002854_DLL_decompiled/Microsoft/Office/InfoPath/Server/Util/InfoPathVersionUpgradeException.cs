using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;

namespace Microsoft.Office.InfoPath.Server.Util;

[Serializable]
public class InfoPathVersionUpgradeException : InfoPathException
{
	private Document.VersionUpgradePromptReason _promptReason;

	internal Document.VersionUpgradePromptReason PromptReason => _promptReason;

	internal InfoPathVersionUpgradeException(Document.VersionUpgradePromptReason reason)
	{
		_promptReason = reason;
		base.BypassWatson = true;
	}

	public InfoPathVersionUpgradeException()
	{
		base.BypassWatson = true;
	}

	public InfoPathVersionUpgradeException(string message)
		: base(message)
	{
		base.BypassWatson = true;
	}

	public InfoPathVersionUpgradeException(string message, Exception innerException)
		: base(message, innerException)
	{
		base.BypassWatson = true;
	}

	internal InfoPathVersionUpgradeException(InfoPathResourceManager.Ids id, params string[] args)
		: base((args.Length == 0) ? InfoPathResourceManager.GetString(id) : string.Format(CultureInfo.CurrentUICulture, InfoPathResourceManager.GetString(id), args))
	{
		base.BypassWatson = true;
	}

	internal InfoPathVersionUpgradeException(InfoPathResourceManager.Ids id, Exception innerException, params string[] args)
		: base((args.Length == 0) ? InfoPathResourceManager.GetString(id) : string.Format(CultureInfo.CurrentUICulture, InfoPathResourceManager.GetString(id), args), innerException)
	{
		base.BypassWatson = true;
	}

	protected InfoPathVersionUpgradeException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info != null)
		{
			_promptReason = (Document.VersionUpgradePromptReason)info.GetInt16("_promptReason");
		}
		base.BypassWatson = true;
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info?.AddValue("_promptReason", (short)_promptReason);
	}
}
