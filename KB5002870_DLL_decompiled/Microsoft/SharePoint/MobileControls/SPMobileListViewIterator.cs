using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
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
				return "MobileListViewIterator";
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
					BreakAfter = BreakAfter
				};
			}
			return m_ListViewSelectionListControl;
		}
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

	internal MobileListItem ConvertToListItem(SPView view)
	{
		MobileListItem mobileListItem = new MobileListItem();
		if (view != null)
		{
			mobileListItem.Text = GetEllipsisString(view.Title);
			mobileListItem.Value = Convert.ToString(view.ID, CultureInfo.InvariantCulture);
			if (ViewId != Guid.Empty)
			{
				mobileListItem.Selected = view.ID == ViewId;
			}
			else
			{
				mobileListItem.Selected = view.ID == FirstValidMobileView.ID;
			}
		}
		return mobileListItem;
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
				MobileListItem item = ConvertToListItem(item3);
				ListViewSelectionListControl.Items.Add(item);
				continue;
			}
			break;
		}
		MobileListItem item2 = ConvertToListItem(FirstValidMobileView);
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
		string format = SPResource.GetString("MobileViewSelectorLabel");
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
