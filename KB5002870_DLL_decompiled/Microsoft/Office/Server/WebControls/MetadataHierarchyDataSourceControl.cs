using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.DocumentManagement.MetadataNavigation;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[MdsCompliant(IsCompliant = true)]
[NonVisualControl]
[ParseChildren(ChildrenAsProperties = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MetadataHierarchyDataSourceControl : HierarchicalDataSourceControl, IHierarchicalDataSource
{
	private string underlyingSPHierarchyDataSourceId;

	private SPHierarchyDataSourceControl underlyingSPHierarchyDSControl;

	private MetadataHierarchyDataSource metaDataHierarchyDataSource;

	private static readonly object EventDataSourceChanged = new object();

	[IDReferenceProperty(typeof(SPHierarchyDataSourceControl))]
	public string SPHierarchyDataSourceId
	{
		get
		{
			return underlyingSPHierarchyDataSourceId;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				underlyingSPHierarchyDataSourceId = string.Empty;
			}
			else
			{
				underlyingSPHierarchyDataSourceId = value;
			}
		}
	}

	internal SPHierarchyDataSourceControl UnderlyingSPDataSource
	{
		get
		{
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected O, but got Unknown
			if (underlyingSPHierarchyDSControl == null && !string.IsNullOrEmpty(SPHierarchyDataSourceId))
			{
				ref SPHierarchyDataSourceControl reference = ref underlyingSPHierarchyDSControl;
				Control control = NamingContainer.FindControl(SPHierarchyDataSourceId);
				reference = (SPHierarchyDataSourceControl)(object)((control is SPHierarchyDataSourceControl) ? control : null);
			}
			if (underlyingSPHierarchyDSControl == null)
			{
				underlyingSPHierarchyDSControl = new SPHierarchyDataSourceControl();
			}
			return underlyingSPHierarchyDSControl;
		}
	}

	internal MetadataHierarchyDataSource DataSource
	{
		get
		{
			if (metaDataHierarchyDataSource == null)
			{
				metaDataHierarchyDataSource = new MetadataHierarchyDataSource(UnderlyingSPDataSource);
			}
			return metaDataHierarchyDataSource;
		}
	}

	public SPWeb Web => UnderlyingSPDataSource.Web;

	public string AdditionalQueryString { get; set; }

	public event EventHandler DataSourceChanged
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		add
		{
			base.Events.AddHandler(EventDataSourceChanged, value);
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		remove
		{
			base.Events.RemoveHandler(EventDataSourceChanged, value);
		}
	}

	internal void ResetUnderlyingSPDataSourceContext()
	{
		UnderlyingSPDataSource.Web = MetadataNavigationContext.Current.Web;
		UnderlyingSPDataSource.ShowListChildren = true;
	}

	public MetadataHierarchyDataSourceControl()
	{
	}

	public MetadataHierarchyDataSourceControl(SPHierarchyDataSourceControl underlyingSPHierarchyDataSource)
	{
		CommonUtilities.ConfirmNotNull((object)underlyingSPHierarchyDataSource, "underlyingSPHierarchyDataSource");
		underlyingSPHierarchyDSControl = underlyingSPHierarchyDataSource;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		string text = "_spNavigateHierarchyEx";
		if (!SPPageContentManager.IsStartupScriptRegistered(Page, typeof(MetadataHierarchyDataSourceControl), text))
		{
			string text2 = "\r\nfunction _spNavigateHierarchyEx(nodeDiv, dataSourceId, dataPath, url, listInContext, type, additionalQString) {\r\n    CoreInvoke('SetAdditionalNavigateHierarchyQString', additionalQString);\r\n    g_originalSPNavigateFunc(nodeDiv, dataSourceId, dataPath, url, listInContext, type);\r\n}\r\n\r\ng_originalSPNavigateFunc = _spNavigateHierarchy;\r\n_spNavigateHierarchy = _spNavigateHierarchyEx;\r\n";
			SPPageContentManager.RegisterStartupScript(Page, typeof(MetadataHierarchyDataSourceControl), text, text2);
		}
		base.OnLoad(e);
	}

	protected override void OnInit(EventArgs e)
	{
		MetadataNavigationContext.Current.HierarchyDataSourceControl = this;
		base.OnInit(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override HierarchicalDataSourceView GetHierarchicalView(string viewName)
	{
		return DataSource.GetHierarchicalView(viewName);
	}
}
