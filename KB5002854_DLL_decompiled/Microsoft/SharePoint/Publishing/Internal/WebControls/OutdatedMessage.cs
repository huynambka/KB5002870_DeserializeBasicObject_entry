using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.Design;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class OutdatedMessage : FileMessage
{
	[NonSerialized]
	private DesignFile pageLayoutDesign;

	internal override Control RenderingControl => new OutdatedMessageControl(this, pageLayoutDesign);

	public OutdatedMessage()
	{
	}

	internal OutdatedMessage(FileMessageType type, string tokenId, DesignFile pageLayoutDesignFile)
		: base(type, tokenId)
	{
		pageLayoutDesign = pageLayoutDesignFile;
	}
}
