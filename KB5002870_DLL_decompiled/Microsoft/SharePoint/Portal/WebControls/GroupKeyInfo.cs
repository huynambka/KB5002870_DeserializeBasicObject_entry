namespace Microsoft.SharePoint.Portal.WebControls;

internal class GroupKeyInfo
{
	internal string strGroupKey;

	internal string strGroupWhereMoreCondition;

	internal string strGroupDescription;

	internal GroupKeyInfo()
	{
		strGroupKey = (strGroupWhereMoreCondition = (strGroupDescription = string.Empty));
	}
}
