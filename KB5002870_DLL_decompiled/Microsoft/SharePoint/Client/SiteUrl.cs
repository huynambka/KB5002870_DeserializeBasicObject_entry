using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.SiteUrl", ServerTypeId = "{d7da1187-8020-42ec-97f4-823ac965ac75}")]
public class SiteUrl : ClientObject
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public SiteUrl(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}
}
