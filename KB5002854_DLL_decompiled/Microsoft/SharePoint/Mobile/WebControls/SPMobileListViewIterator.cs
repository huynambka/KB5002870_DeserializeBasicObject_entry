using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileListViewIterator : SPMobileComponent
{
	private SPMobileListViewIteratorFormat m_Format = SPMobileListViewIteratorFormat.List;

	private SPView m_firstValidMobileView;

	private SelectionList m_ListViewSelectionListControl;

	protected override string SubControlNumberLimitKey => "mobile_viewnumberlimit";

	protected override string TextLengthLimitKey => "mobile_viewtitlelimit";

	protected override bool IsEllipsisRenderingText => SubControlNumberLimit > 0;

	public SPMobileListViewIteratorFormat Format
	{
		get
		{
			return m_Format;
		}
		set
		{
			m_Format = value;
		}
	}

	public override string DefaultTemplateName
	{
		get
		{
			if (Format == SPMobileListViewIteratorFormat.List)
			{
				return "Adv_MobileListViewIterator";
			}
			return base.DefaultTemplateName;
		}
	}

	private SPView FirstValidMobileView
	{
		get
		{
			if (m_firstValidMobileView == null)
			{
				m_firstValidMobileView = SPMobileUtility.GetMobileViewFromList(List, SharePointContext);
			}
			return m_firstValidMobileView;
		}
	}

	public SelectionList ListViewSelectionListControl
	{
		get
		{
			if (m_ListViewSelectionListControl == null)
			{
				m_ListViewSelectionListControl = new SelectionList
				{
					AutoPostBack = true
				};
				m_ListViewSelectionListControl.SelectedIndexChanged += ListViewSelectionListControl_SelectedIndexChanged;
			}
			return m_ListViewSelectionListControl;
		}
	}

	private void ListViewSelectionListControl_SelectedIndexChanged(object sender, EventArgs e)
	{
		string selectedValue = ListViewSelectionListControl.SelectedValue;
		SPView view = List.GetView(new Guid(selectedValue));
		string viewUrl = SPMobileUtility.GetViewUrl(List, view);
		viewUrl = SPMobileUtility.AppendViewModeQueryString(viewUrl, SPMobileUtility.GetViewMode());
		SPMobileUtility.Redirect(viewUrl, SPRedirectFlags.DoNotEncodeUrl, Context);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		if (Format == SPMobileListViewIteratorFormat.DropDown)
		{
			CreateChildControlsAsDropDown();
		}
		else if (Format == SPMobileListViewIteratorFormat.List)
		{
			CreateChildControlsAsList();
		}
	}

	private List<SPView> GetUnmatchMobileViews(SPView targetView)
	{
		if (targetView == null)
		{
			throw new ArgumentNullException("targetView");
		}
		string serverRelativeUrl = targetView.ServerRelativeUrl;
		List<SPView> list = new List<SPView>();
		foreach (SPView lightweightView in List.LightweightViews)
		{
			if (!SPMobileUtility.IsViewExcluded(lightweightView, SharePointContext) && !serverRelativeUrl.Equals(lightweightView.ServerRelativeUrl))
			{
				list.Add(lightweightView);
			}
		}
		list.Sort(new ViewNameComparer());
		return list;
	}

	internal ListItem ConvertToListItem(SPView view)
	{
		ListItem listItem = new ListItem();
		if (view != null)
		{
			listItem.Text = SPHttpUtility.HtmlEncode(GetEllipsisString(view.Title));
			listItem.Value = Convert.ToString(view.ID, CultureInfo.InvariantCulture);
			if (ViewId != Guid.Empty)
			{
				listItem.Selected = view.ID == ViewId;
			}
			else
			{
				listItem.Selected = view.ID == FirstValidMobileView.ID;
			}
		}
		return listItem;
	}

	private void CreateChildControlsAsDropDown()
	{
		if (FirstValidMobileView == null || View == null)
		{
			return;
		}
		List<SPView> unmatchMobileViews = GetUnmatchMobileViews(FirstValidMobileView);
		if (unmatchMobileViews.Count == 0 || SubControlNumberLimit == 1)
		{
			CreateCurrentViewLabel(FirstValidMobileView);
			return;
		}
		int num = 1;
		foreach (SPView item3 in unmatchMobileViews)
		{
			if (!NeedEllipsisRendering || num++ < SubControlNumberLimit)
			{
				ListItem item = ConvertToListItem(item3);
				ListViewSelectionListControl.Items.Add(item);
				continue;
			}
			break;
		}
		ListItem item2 = ConvertToListItem(FirstValidMobileView);
		ListViewSelectionListControl.Items.Insert(0, item2);
		Controls.Add(ListViewSelectionListControl);
	}

	private void CreateCurrentViewLabel(SPView view)
	{
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string format = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileViewSelectorLabel");
		SPMobileLabel sPMobileLabel = new SPMobileLabel();
		sPMobileLabel.Text = string.Format(invariantCulture, format, new object[1] { view.Title });
		SPMobileLabel child = sPMobileLabel;
		Controls.Add(child);
	}

	private void CreateChildControlsAsList()
	{
		foreach (SPView view in List.Views)
		{
			if (!SPMobileUtility.IsViewExcluded(view, SharePointContext))
			{
				SPMobileTemplateContainer sPMobileTemplateContainer = new SPMobileTemplateContainer();
				sPMobileTemplateContainer.View = view;
				Controls.Add(sPMobileTemplateContainer);
				Template.InstantiateIn(sPMobileTemplateContainer);
			}
		}
	}
}
