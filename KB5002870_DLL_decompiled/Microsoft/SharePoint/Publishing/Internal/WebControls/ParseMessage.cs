using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ParseMessage : FileMessage
{
	public string Text { get; set; }

	public DateTime Time { get; set; }

	public ParseMessage()
	{
	}

	internal ParseMessage(FileMessageType type, string tokenId, string parseMessage)
		: base(type, tokenId)
	{
		Text = parseMessage;
		Time = DateTime.UtcNow;
	}

	internal override string GenerateMessage()
	{
		string text = ((SPContext.Current == null) ? Time.ToUniversalTime().ToString() : SPContext.Current.RegionalSettings.TimeZone.UTCToLocalTime(Time).ToString());
		return string.Format(CultureInfo.CurrentCulture, base.GenerateMessage(), new object[2]
		{
			SPHttpUtility.HtmlEncode(Text),
			text
		});
	}
}
