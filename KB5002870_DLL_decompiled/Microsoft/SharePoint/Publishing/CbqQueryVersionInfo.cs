using System.Security.Permissions;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CbqQueryVersionInfo
{
	private CrossListQueryInfo versionCrossListQueryInfo;

	private bool webAndBelow;

	private string feedTitle;

	private string feedDescription;

	private ContentByQueryWebPart.ProcessData processDataDelegate;

	private bool useCopyUtil;

	private string dataColumnRenames;

	private string dataMappings;

	public CrossListQueryInfo VersionCrossListQueryInfo
	{
		get
		{
			return versionCrossListQueryInfo;
		}
		set
		{
			versionCrossListQueryInfo = value;
		}
	}

	public bool WebAndBelow
	{
		get
		{
			return webAndBelow;
		}
		set
		{
			webAndBelow = value;
		}
	}

	public string FeedTitle
	{
		get
		{
			return feedTitle;
		}
		set
		{
			feedTitle = value;
		}
	}

	public string FeedDescription
	{
		get
		{
			return feedDescription;
		}
		set
		{
			feedDescription = value;
		}
	}

	public ContentByQueryWebPart.ProcessData ProcessDataDelegate
	{
		get
		{
			return processDataDelegate;
		}
		set
		{
			processDataDelegate = value;
		}
	}

	public bool UseCopyUtil
	{
		get
		{
			return useCopyUtil;
		}
		set
		{
			useCopyUtil = value;
		}
	}

	public string DataColumnRenames
	{
		get
		{
			return dataColumnRenames;
		}
		set
		{
			dataColumnRenames = value;
		}
	}

	public string DataMappings
	{
		get
		{
			return dataMappings;
		}
		set
		{
			dataMappings = value;
		}
	}
}
