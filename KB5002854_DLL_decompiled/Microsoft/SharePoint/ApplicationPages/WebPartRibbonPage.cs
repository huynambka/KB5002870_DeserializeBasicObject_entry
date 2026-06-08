using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationPages;

public class WebPartRibbonPage : LayoutsPageBase
{
	protected PlaceHolder PlaceHolderToolBar;

	protected ViewToolBar m_viewToolBar;

	private SPList m_list;

	private SPView m_view;

	private SPWebPartPageComponent m_pageComponent;

	private Guid ListId => SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "List").Value;

	private Guid ViewId => SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "View").Value;

	private string PageComponentId => SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "PageComponentId");

	private SPList List
	{
		get
		{
			if (m_list == null)
			{
				m_list = ((UnsecuredLayoutsPageBase)this).Web.Lists.GetList(ListId, true, false);
			}
			return m_list;
		}
	}

	private SPView View
	{
		get
		{
			if (m_view == null)
			{
				m_view = List.Views[ViewId];
			}
			return m_view;
		}
	}

	private ViewType ViewType
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "ViewType");
			if (!string.IsNullOrEmpty(value))
			{
				return (ViewType)Enum.Parse(typeof(ViewType), value);
			}
			return (ViewType)2;
		}
	}

	private string Qualifier => SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Qualifier");

	protected override bool AllowAnonymousAccess => true;

	protected override void OnInit(EventArgs e)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)List;
		SPRibbon.ToolbarRibbonAdapterDataRenderingOnly = true;
		m_pageComponent = (SPWebPartPageComponent)new SPListViewWebPartPageComponent(PageComponentId, List, View);
		m_viewToolBar = ListViewWebPart.CreateViewToolBar(SPContext.Current.Web, List, View, m_pageComponent, ViewType, Qualifier);
		PlaceHolderToolBar.Controls.Add((Control)(object)m_viewToolBar);
	}

	protected override void OnUnload(EventArgs e)
	{
		SPRibbon.ToolbarRibbonAdapterDataRenderingOnly = false;
		((Control)this).OnUnload(e);
	}
}
