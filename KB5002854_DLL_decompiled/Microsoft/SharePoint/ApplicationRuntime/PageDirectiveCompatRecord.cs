namespace Microsoft.SharePoint.ApplicationRuntime;

internal class PageDirectiveCompatRecord : ModifyTagCompatRecord
{
	internal PageDirectiveCompatRecord(TagParser tagParser)
		: base(tagParser, writeEvenIfGhosted: true)
	{
	}
}
