using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.Office.DocumentManagement.MetadataNavigation;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MobileListViewIterator : SPMobileComponent
{
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class ViewNameComparer : IComparer<SPView>
	{
		int IComparer<SPView>.Compare(SPView viewX, SPView viewY)
		{
			if (viewX == null)
			{
				throw new ArgumentNullException("viewX");
			}
			if (viewY == null)
			{
				throw new ArgumentNullException("viewY");
			}
			Comparer comparer = new Comparer(CultureInfo.InvariantCulture);
			return comparer.Compare(viewX.Title, viewY.Title);
		}
	}

	private SPMobileListViewIteratorFormat m_Format = (SPMobileListViewIteratorFormat)2;

	private SPView m_firstValidMobileView;

	private SelectionList m_ListViewSelectionListControl;

	private NodeViewSettings m_View;

	protected override string SubControlNumberLimitKey => "mobile_viewnumberlimit";

	protected override string TextLengthLimitKey => "mobile_viewtitlelimit";

	protected override bool IsEllipsisRenderingText => ((SPMobileComponent)this).SubControlNumberLimit > 0;

	public SPMobileListViewIteratorFormat Format
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_Format;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			m_Format = value;
		}
	}

	public override string DefaultTemplateName
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			if ((int)Format == 2)
			{
				return "MobileListViewIterator";
			}
			return ((SPMobileComponent)this).DefaultTemplateName;
		}
	}

	private NodeViewSettings PerLocView
	{
		get
		{
			if (m_View == null)
			{
				MetadataNavigationSettings metadataNavigationSettings = MetadataNavigationSettings.GetMetadataNavigationSettings(((SPMobileComponent)this).List);
				Guid empty = Guid.Empty;
				SPFolder folder = ((SPMobileComponent)this).Web.GetFolder(SPContext.Current.RootFolderUrl);
				empty = folder.UniqueId;
				MetadataNavigationSettings metadataNavigationSettings2 = MetadataNavigationSettings.GetMetadataNavigationSettings(((SPMobileComponent)this).Web, ((SPMobileComponent)this).ListId);
				MetadataNavigationHierarchy metadataNavigationHierarchy = metadataNavigationSettings2.ConfiguredHierarchies[0];
				m_View = metadataNavigationSettings.LookupNodeSettingsRecursiveSlow(((SPMobileComponent)this).List, metadataNavigationHierarchy.FieldId, empty.ToString());
			}
			return m_View;
		}
	}

	private SPView FirstValidMobileView
	{
		get
		{
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Expected O, but got Unknown
			if (m_firstValidMobileView == null)
			{
				if (IsPLVSupported())
				{
					foreach (ConfiguredView item in PerLocView)
					{
						if (item.Index != 0)
						{
							continue;
						}
						foreach (SPView item2 in (SPBaseCollection)((SPMobileComponent)this).List.Views)
						{
							SPView val = item2;
							if (item.ViewId == val.ID)
							{
								m_firstValidMobileView = val;
							}
						}
					}
				}
				else
				{
					m_firstValidMobileView = SPMobileUtility.GetMobileViewFromList(((SPMobileComponent)this).List, ((SPMobileComponent)this).SharePointContext);
				}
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
					BreakAfter = ((MobileControl)(object)this).BreakAfter
				};
			}
			return m_ListViewSelectionListControl;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		((Control)(object)this).Controls.Clear();
		if ((int)Format == 1)
		{
			CreateChildControlsAsDropDown();
		}
	}

	private bool IsPLVSupported()
	{
		if (PerLocView != null)
		{
			return PerLocView.Count == ((SPBaseCollection)((SPMobileComponent)this).List.Views).Count;
		}
		return false;
	}

	private List<SPView> GetUnmatchMobileViews(SPView targetView)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		if (targetView == null)
		{
			throw new ArgumentNullException("targetView");
		}
		string serverRelativeUrl = targetView.ServerRelativeUrl;
		List<SPView> list = new List<SPView>();
		if (IsPLVSupported())
		{
			foreach (ConfiguredView item in PerLocView)
			{
				if (item.Index <= 0)
				{
					continue;
				}
				foreach (SPView item2 in (SPBaseCollection)((SPMobileComponent)this).List.Views)
				{
					SPView val = item2;
					if (item.ViewId == val.ID)
					{
						list.Add(val);
					}
				}
			}
		}
		else
		{
			foreach (SPView item3 in (SPBaseCollection)((SPMobileComponent)this).List.Views)
			{
				SPView val2 = item3;
				if (!SPMobileUtility.IsViewExcluded(val2, ((SPMobileComponent)this).SharePointContext) && !serverRelativeUrl.Equals(val2.ServerRelativeUrl))
				{
					list.Add(val2);
				}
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
			mobileListItem.Text = ((SPMobileComponent)this).GetEllipsisString(view.Title);
			mobileListItem.Value = Convert.ToString(view.ID, CultureInfo.InvariantCulture);
			if (((SPMobileComponent)this).ViewId != Guid.Empty)
			{
				mobileListItem.Selected = view.ID == ((SPMobileComponent)this).ViewId;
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
		if (FirstValidMobileView == null || ((SPMobileComponent)this).View == null)
		{
			return;
		}
		List<SPView> unmatchMobileViews = GetUnmatchMobileViews(FirstValidMobileView);
		if (unmatchMobileViews.Count == 0 || ((SPMobileComponent)this).SubControlNumberLimit == 1)
		{
			CreateCurrentViewLabel(FirstValidMobileView);
			return;
		}
		int num = 1;
		foreach (SPView item3 in unmatchMobileViews)
		{
			if (!((SPMobileComponent)this).NeedEllipsisRendering || checked(num++) < ((SPMobileComponent)this).SubControlNumberLimit)
			{
				MobileListItem item = ConvertToListItem(item3);
				ListViewSelectionListControl.Items.Add(item);
				continue;
			}
			break;
		}
		MobileListItem item2 = ConvertToListItem(FirstValidMobileView);
		ListViewSelectionListControl.Items.Insert(0, item2);
		((Control)(object)this).Controls.Add(ListViewSelectionListControl);
	}

	private void CreateCurrentViewLabel(SPView view)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string format = SPResource.GetString("MobileViewSelectorLabel", new object[0]);
		SPMobileLabel val = new SPMobileLabel();
		((TextControl)(object)val).Text = string.Format(invariantCulture, format, new object[1] { view.Title });
		SPMobileLabel child = val;
		((Control)(object)this).Controls.Add((Control)(object)child);
	}
}
