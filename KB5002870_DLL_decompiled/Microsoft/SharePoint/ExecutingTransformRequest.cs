using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class ExecutingTransformRequest : SPExecutingConversionRequest
{
	protected string strChildFileName;

	protected string strChildFileNameEncoded;

	protected string strChildFileUrl;

	protected string strParentFileName;

	protected string strParentFileUrl;

	protected SPContentDatabase m_ContentDatabase;

	internal bool SendNotification => !string.IsNullOrEmpty(base.PeopleToAlert);

	internal string ChildFileName
	{
		get
		{
			return strChildFileName;
		}
		set
		{
			strChildFileName = value;
			strChildFileNameEncoded = SPHttpUtility.HtmlEncode(value);
		}
	}

	internal string ChildFileNameEncoded => strChildFileNameEncoded;

	internal string ChildFileUrl
	{
		get
		{
			return strChildFileUrl;
		}
		set
		{
			strChildFileUrl = value;
		}
	}

	internal string ParentFileName
	{
		get
		{
			return strParentFileName;
		}
		set
		{
			strParentFileName = value;
		}
	}

	internal string ParentFileUrl
	{
		get
		{
			return strParentFileUrl;
		}
		set
		{
			strParentFileUrl = value;
		}
	}

	internal string ChildFileNameLinked => "<a href=\"" + ChildFileUrl + "\">" + ChildFileNameEncoded + "</a>";

	internal string ParentFileNameLinked => "<a href=\"" + ParentFileUrl + "\">" + ParentFileName + "</a>";

	internal string ParentFileUrlLinked => "<a href=\"" + ParentFileUrl + "\">" + ParentFileUrl + "</a>";

	internal ExecutingTransformRequest()
	{
	}

	internal ExecutingTransformRequest(SPContentDatabase contentDatabase)
	{
		m_ContentDatabase = contentDatabase;
	}
}
