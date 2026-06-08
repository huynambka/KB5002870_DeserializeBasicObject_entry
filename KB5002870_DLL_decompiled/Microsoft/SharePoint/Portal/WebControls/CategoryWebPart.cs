using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:CategoryWebPart")]
public sealed class CategoryWebPart : LevelHierarchyWebPart
{
	private string _WebUrl = string.Empty;

	private int _CacheTimeout = 2700;

	private string _SourceListName = string.Empty;

	private string _ViewID = string.Empty;

	private bool IsEditMode => PageUtility.IsPageCurrentlyInSomeEditMode(((Control)(object)this).Page);

	[ManagedLink]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("CategoryResultsWebPart_WebUrl_Label", "", "CategoryResultsWebPart_WebUrl_ToolTip")]
	[WebBrowsable(false)]
	public string WebUrl
	{
		get
		{
			if (!string.IsNullOrEmpty(_WebUrl))
			{
				return _WebUrl;
			}
			if (HttpContext.Current != null)
			{
				return SPControl.GetContextWeb(HttpContext.Current).ServerRelativeUrl;
			}
			return string.Empty;
		}
		set
		{
			_WebUrl = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public int CacheTimeout
	{
		get
		{
			return _CacheTimeout;
		}
		set
		{
			if (value > 0)
			{
				_CacheTimeout = value;
			}
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string SourceListName
	{
		get
		{
			if (!string.IsNullOrEmpty(_SourceListName))
			{
				return _SourceListName;
			}
			return string.Empty;
		}
		set
		{
			_SourceListName = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string ViewID
	{
		get
		{
			if (!string.IsNullOrEmpty(_ViewID))
			{
				return _ViewID;
			}
			return string.Empty;
		}
		set
		{
			_ViewID = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		WebPartToolPart val = new WebPartToolPart();
		CustomPropertyToolPart val2 = new CustomPropertyToolPart();
		return (ToolPart[])(object)new ToolPart[3]
		{
			(ToolPart)new CategoryWebPartToolPart(),
			(ToolPart)val2,
			(ToolPart)val
		};
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string LoadResource(string strId)
	{
		string stringByStringId = StringResourceManager.GetStringByStringId(strId);
		if (stringByStringId == null)
		{
			return ((DataFormWebPart)this).LoadResource(strId);
		}
		return stringByStringId;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override LevelHierarchyDataSource CreateDataSource()
	{
		CategoryWebPartDataSource categoryWebPartDataSource = new CategoryWebPartDataSource();
		categoryWebPartDataSource.WebUrl = WebUrl;
		categoryWebPartDataSource.SourceListName = SourceListName;
		categoryWebPartDataSource.ViewID = ViewID;
		return (LevelHierarchyDataSource)(object)categoryWebPartDataSource;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (IsEditMode)
		{
			CategoryWebpartToolBar child = new CategoryWebpartToolBar();
			((Control)(object)this).Controls.Add(child);
		}
		((DataFormWebPart)this).CreateChildControls();
	}
}
