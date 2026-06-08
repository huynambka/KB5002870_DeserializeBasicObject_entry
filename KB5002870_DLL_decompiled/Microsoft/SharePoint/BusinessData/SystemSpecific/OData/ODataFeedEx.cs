using Microsoft.Data.OData;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal sealed class ODataFeedEx : ODataItemEx
{
	public ODataFeed Feed
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			return (ODataFeed)base.ThisItem;
		}
		set
		{
			base.ThisItem = (ODataItem)(object)value;
		}
	}

	internal override PayloadKind Kind => PayloadKind.Feed;

	public ODataFeedEx(ODataFeed feed)
		: base((ODataItem)(object)feed)
	{
	}
}
