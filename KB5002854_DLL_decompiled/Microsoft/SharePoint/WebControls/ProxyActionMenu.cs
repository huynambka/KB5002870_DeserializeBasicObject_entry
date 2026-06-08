using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.ServiceModel;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ProxyActionMenu : WebControl
{
	internal class ActionComparer : IComparer<IAction>
	{
		public int Compare(IAction x, IAction y)
		{
			if (x == null || y == null)
			{
				return 0;
			}
			string strA = (((IMetadataObject)x).ContainsLocalizedDisplayName() ? ((IMetadataObject)x).GetLocalizedDisplayName() : ((IMetadataObject)x).GetDefaultDisplayName());
			string strB = (((IMetadataObject)y).ContainsLocalizedDisplayName() ? ((IMetadataObject)y).GetLocalizedDisplayName() : ((IMetadataObject)y).GetDefaultDisplayName());
			return string.Compare(strA, strB, StringComparison.CurrentCulture);
		}
	}

	public const string ParentApplicationParameterName = "ParentApplication";

	public const string ParentEntityNamespaceParameterName = "ParentEntityNamespace";

	public const string ParentEntityNameParameterName = "ParentEntityName";

	public const string ParentSpecificFinderNameParameterName = "ParentSpecificFinderName";

	public const string ParentAssociationNameParameterName = "ParentAssociationName";

	public const string ApplicationParameterName = "Application";

	public const string EntityNamespaceParameterName = "EntityNamespace";

	public const string EntityNameParameterName = "EntityName";

	public const string ItemIdParameterName = "ItemID";

	public const string MenuTextParameterName = "MenuText";

	public const string ShowMenuImageParameterName = "ShowMenuImage";

	protected override void Render(HtmlTextWriter output)
	{
		if (!Enabled)
		{
			return;
		}
		bool flag = false;
		IMetadataCatalog catalog = null;
		MenuTemplate menuTemplate = new MenuTemplate();
		menuTemplate.ID = Guid.NewGuid().ToString();
		Menu menu = new Menu();
		menu.ID = Guid.NewGuid().ToString();
		menu.Template = menuTemplate;
		menu.MenuFormat = MenuFormat.ArrowSplitButton;
		menu.MenuAlignment = MenuAlignment.Left;
		menu.ImageAlternativeText = SPResource.GetString("BusinessDataActionsMenu_ImgAltText");
		string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "MenuText");
		if (!string.IsNullOrEmpty(value))
		{
			menu.Text = value;
		}
		Controls.Add(menuTemplate);
		try
		{
			string value2 = SPRequestParameterUtility.GetValue<string>(Page.Request, "ParentApplication");
			string value3 = SPRequestParameterUtility.GetValue<string>(Page.Request, "ParentEntityNamespace");
			string value4 = SPRequestParameterUtility.GetValue<string>(Page.Request, "ParentEntityName");
			string value5 = SPRequestParameterUtility.GetValue<string>(Page.Request, "ParentSpecificFinderName");
			string value6 = SPRequestParameterUtility.GetValue<string>(Page.Request, "ParentAssociationName");
			string value7 = SPRequestParameterUtility.GetValue<string>(Page.Request, "Application");
			string value8 = SPRequestParameterUtility.GetValue<string>(Page.Request, "EntityNamespace");
			string value9 = SPRequestParameterUtility.GetValue<string>(Page.Request, "EntityName");
			try
			{
				catalog = BdcClientUtil.MetadataCatalog;
			}
			catch (SPException ex)
			{
				flag = true;
				ULS.SendTraceTag(1667391800u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception in ProxyActionMenu::Render: " + ex.ToString());
			}
			IEntity entity = BdcClientUtil.GetEntity(catalog, value8, value9);
			string value10 = SPRequestParameterUtility.GetValue<string>(Page.Request, "ItemID");
			IAction val = (((IDataClass)entity).ContainsDefaultAction() ? ((IDataClass)entity).GetDefaultAction() : null);
			List<IAction> list = new List<IAction>();
			INamedActionDictionary actions = ((IDataClass)entity).GetActions();
			foreach (IAction value11 in ((IReadOnlyDictionary<string, IAction>)(object)actions).Values)
			{
				list.Add(value11);
			}
			list.Sort(new ActionComparer());
			foreach (IAction item in list)
			{
				MenuItemTemplate menuItemTemplate = new MenuItemTemplate();
				menuItemTemplate.ID = Guid.NewGuid().ToString();
				menuItemTemplate.Text = (((IMetadataObject)item).ContainsLocalizedDisplayName() ? ((IMetadataObject)item).GetLocalizedDisplayName() : ((IMetadataObject)item).GetDefaultDisplayName());
				menuItemTemplate.Title = menuItemTemplate.Text;
				if (!string.IsNullOrEmpty(item.ImageUrl))
				{
					menuItemTemplate.ImageUrl = BdcClientUtil.GetMappedUrl(item.ImageUrl);
				}
				string text = null;
				text = ((string.IsNullOrEmpty(value3) || string.IsNullOrEmpty(value4) || string.IsNullOrEmpty(value2) || string.IsNullOrEmpty(value5) || string.IsNullOrEmpty(value6)) ? string.Format(CultureInfo.InvariantCulture, "~site{0}", new object[1] { BdcClientUtil.BuildActionRedirectorUrl(((IDataClass)entity).Namespace, ((IMetadataStruct)entity).Name, value7, ((IMetadataStruct)item).Name, value10, prepareForItemId: false) }) : string.Format(CultureInfo.InvariantCulture, "~site{0}", new object[1] { BdcClientUtil.BuildActionRedirectorUrlForAssociatedEntityInstance(value3, value4, value2, value5, value6, ((IDataClass)entity).Namespace, ((IMetadataStruct)entity).Name, value7, ((IMetadataStruct)item).Name, value10, prepareForItemId: false) }));
				if (item.IsOpenedInNewWindow)
				{
					menuItemTemplate.ClientOnClickScriptContainingPrefixedUrl = "window.open('" + text + "')";
				}
				else
				{
					menuItemTemplate.ClientOnClickNavigateUrl = text;
				}
				menuTemplate.Controls.Add(menuItemTemplate);
				if (val != null && !string.IsNullOrEmpty(menu.Text) && ((IMetadataStruct)item).Id == ((IMetadataStruct)val).Id)
				{
					menu.NavigateUrl = text;
					menu.MenuFormat = MenuFormat.ArrowOnHover;
				}
			}
		}
		catch (ServerTooBusyException ex2)
		{
			flag = true;
			ULS.SendTraceTag(1681291373u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception in ProxyActionMenu::Render: " + ex2.ToString());
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(913597289u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception in ProxyActionMenu::Render: " + ex3.ToString());
		}
		if (menuTemplate.Controls.Count == 0)
		{
			MenuItemTemplate menuItemTemplate2 = new MenuItemTemplate();
			menuItemTemplate2.ID = Guid.NewGuid().ToString();
			if (flag)
			{
				menuItemTemplate2.Text = SPResource.GetString("BusinessDataActionsMenu_BDCServiceUnavailable");
			}
			else
			{
				menuItemTemplate2.Text = SPResource.GetString("BusinessDataActionsMenu_NoActions");
			}
			menuTemplate.Controls.Add(menuItemTemplate2);
			menu.DisabledMenuItems.Add(menuItemTemplate2);
		}
		if (SPRequestParameterUtility.QueryStringEquals(Page.Request, "ShowMenuImage", "true", StringComparison.OrdinalIgnoreCase))
		{
			menu.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/bizdataactionicon.gif";
		}
		menu.Width = 12;
		menu.InitializeControlIds(this);
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
		xmlTextWriter.WriteRaw("<?xml version=\"1.0\"?>");
		xmlTextWriter.WriteStartElement("root");
		xmlTextWriter.WriteStartElement("menubutton");
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter(CultureInfo.CurrentCulture));
		menu.RenderControl(htmlTextWriter);
		xmlTextWriter.WriteElementString("menubuttonmarkup", htmlTextWriter.InnerWriter.ToString());
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.WriteStartElement("menu");
		HtmlTextWriter htmlTextWriter2 = new HtmlTextWriter(new StringWriter(CultureInfo.CurrentCulture));
		menuTemplate.RenderControl(htmlTextWriter2);
		xmlTextWriter.WriteElementString("menumarkup", htmlTextWriter2.InnerWriter.ToString());
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.WriteEndElement();
		output.Write(stringWriter);
	}
}
