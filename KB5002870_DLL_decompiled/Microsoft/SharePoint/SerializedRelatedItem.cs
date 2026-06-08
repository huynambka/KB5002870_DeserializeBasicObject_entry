using System.Web.Script.Serialization;

namespace Microsoft.SharePoint;

internal sealed class SerializedRelatedItem
{
	[ScriptIgnore]
	public string ListName
	{
		get
		{
			return ListId;
		}
		set
		{
			ListId = value;
		}
	}

	[ScriptIgnore]
	public string WebUrl
	{
		get
		{
			return WebId;
		}
		set
		{
			WebId = value;
		}
	}

	public int ItemId { get; set; }

	public string WebId { get; set; }

	public string ListId { get; set; }
}
