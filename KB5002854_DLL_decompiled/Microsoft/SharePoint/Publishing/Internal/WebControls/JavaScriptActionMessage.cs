using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class JavaScriptActionMessage : FileMessage
{
	public string action { get; set; }

	public JavaScriptActionMessage()
	{
	}

	internal JavaScriptActionMessage(FileMessageType type, string tokenId, string javaScriptAction)
		: base(type, tokenId)
	{
		action = javaScriptAction;
	}

	internal override string GenerateMessage()
	{
		return string.Format(CultureInfo.CurrentCulture, base.GenerateMessage(), new object[1] { action });
	}
}
