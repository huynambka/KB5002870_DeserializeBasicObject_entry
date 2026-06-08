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
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200356C RID: 13676
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ProxyActionMenu : WebControl
	{
		// Token: 0x0601FD34 RID: 130356 RVA: 0x00B078C4 File Offset: 0x00B05AC4
		protected override void Render(HtmlTextWriter output)
		{
			if (!this.Enabled)
			{
				return;
			}
			bool flag = false;
			IMetadataCatalog metadataCatalog = null;
			MenuTemplate menuTemplate = new MenuTemplate();
			menuTemplate.ID = Guid.NewGuid().ToString();
			Menu menu = new Menu();
			menu.ID = Guid.NewGuid().ToString();
			menu.Template = menuTemplate;
			menu.MenuFormat = MenuFormat.ArrowSplitButton;
			menu.MenuAlignment = MenuAlignment.Left;
			menu.ImageAlternativeText = SPResource.GetString("BusinessDataActionsMenu_ImgAltText", new object[0]);
			string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "MenuText");
			if (!string.IsNullOrEmpty(value))
			{
				menu.Text = value;
			}
			this.Controls.Add(menuTemplate);
			try
			{
				string value2 = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "ParentApplication");
				string value3 = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "ParentEntityNamespace");
				string value4 = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "ParentEntityName");
				string value5 = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "ParentSpecificFinderName");
				string value6 = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "ParentAssociationName");
				string value7 = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "Application");
				string value8 = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "EntityNamespace");
				string value9 = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "EntityName");
				try
				{
					metadataCatalog = BdcClientUtil.MetadataCatalog;
				}
				catch (SPException ex)
				{
					flag = true;
					ULS.SendTraceTag(1667391800U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception in ProxyActionMenu::Render: " + ex.ToString());
				}
				IEntity entity = BdcClientUtil.GetEntity(metadataCatalog, value8, value9);
				string value10 = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "ItemID");
				IAction action = (entity.ContainsDefaultAction() ? entity.GetDefaultAction() : null);
				List<IAction> list = new List<IAction>();
				INamedActionDictionary actions = entity.GetActions();
				foreach (IAction action2 in actions.Values)
				{
					list.Add(action2);
				}
				list.Sort(new ProxyActionMenu.ActionComparer());
				foreach (IAction action3 in list)
				{
					MenuItemTemplate menuItemTemplate = new MenuItemTemplate();
					menuItemTemplate.ID = Guid.NewGuid().ToString();
					menuItemTemplate.Text = (action3.ContainsLocalizedDisplayName() ? action3.GetLocalizedDisplayName() : action3.GetDefaultDisplayName());
					menuItemTemplate.Title = menuItemTemplate.Text;
					if (!string.IsNullOrEmpty(action3.ImageUrl))
					{
						menuItemTemplate.ImageUrl = BdcClientUtil.GetMappedUrl(action3.ImageUrl);
					}
					string text;
					if (!string.IsNullOrEmpty(value3) && !string.IsNullOrEmpty(value4) && !string.IsNullOrEmpty(value2) && !string.IsNullOrEmpty(value5) && !string.IsNullOrEmpty(value6))
					{
						text = string.Format(CultureInfo.InvariantCulture, "~site{0}", new object[] { BdcClientUtil.BuildActionRedirectorUrlForAssociatedEntityInstance(value3, value4, value2, value5, value6, entity.Namespace, entity.Name, value7, action3.Name, value10, false) });
					}
					else
					{
						text = string.Format(CultureInfo.InvariantCulture, "~site{0}", new object[] { BdcClientUtil.BuildActionRedirectorUrl(entity.Namespace, entity.Name, value7, action3.Name, value10, false) });
					}
					if (action3.IsOpenedInNewWindow)
					{
						menuItemTemplate.ClientOnClickScriptContainingPrefixedUrl = "window.open('" + text + "')";
					}
					else
					{
						menuItemTemplate.ClientOnClickNavigateUrl = text;
					}
					menuTemplate.Controls.Add(menuItemTemplate);
					if (action != null && !string.IsNullOrEmpty(menu.Text) && action3.Id == action.Id)
					{
						menu.NavigateUrl = text;
						menu.MenuFormat = MenuFormat.ArrowOnHover;
					}
				}
			}
			catch (ServerTooBusyException ex2)
			{
				flag = true;
				ULS.SendTraceTag(1681291373U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception in ProxyActionMenu::Render: " + ex2.ToString());
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(913597289U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception in ProxyActionMenu::Render: " + ex3.ToString());
			}
			if (menuTemplate.Controls.Count == 0)
			{
				MenuItemTemplate menuItemTemplate2 = new MenuItemTemplate();
				menuItemTemplate2.ID = Guid.NewGuid().ToString();
				if (flag)
				{
					menuItemTemplate2.Text = SPResource.GetString("BusinessDataActionsMenu_BDCServiceUnavailable", new object[0]);
				}
				else
				{
					menuItemTemplate2.Text = SPResource.GetString("BusinessDataActionsMenu_NoActions", new object[0]);
				}
				menuTemplate.Controls.Add(menuItemTemplate2);
				menu.DisabledMenuItems.Add(menuItemTemplate2);
			}
			if (SPRequestParameterUtility.QueryStringEquals(this.Page.Request, "ShowMenuImage", "true", StringComparison.OrdinalIgnoreCase))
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

		// Token: 0x04019FAB RID: 106411
		public const string ParentApplicationParameterName = "ParentApplication";

		// Token: 0x04019FAC RID: 106412
		public const string ParentEntityNamespaceParameterName = "ParentEntityNamespace";

		// Token: 0x04019FAD RID: 106413
		public const string ParentEntityNameParameterName = "ParentEntityName";

		// Token: 0x04019FAE RID: 106414
		public const string ParentSpecificFinderNameParameterName = "ParentSpecificFinderName";

		// Token: 0x04019FAF RID: 106415
		public const string ParentAssociationNameParameterName = "ParentAssociationName";

		// Token: 0x04019FB0 RID: 106416
		public const string ApplicationParameterName = "Application";

		// Token: 0x04019FB1 RID: 106417
		public const string EntityNamespaceParameterName = "EntityNamespace";

		// Token: 0x04019FB2 RID: 106418
		public const string EntityNameParameterName = "EntityName";

		// Token: 0x04019FB3 RID: 106419
		public const string ItemIdParameterName = "ItemID";

		// Token: 0x04019FB4 RID: 106420
		public const string MenuTextParameterName = "MenuText";

		// Token: 0x04019FB5 RID: 106421
		public const string ShowMenuImageParameterName = "ShowMenuImage";

		// Token: 0x0200356D RID: 13677
		internal class ActionComparer : IComparer<IAction>
		{
			// Token: 0x0601FD35 RID: 130357 RVA: 0x00B07F10 File Offset: 0x00B06110
			public int Compare(IAction x, IAction y)
			{
				if (x == null || y == null)
				{
					return 0;
				}
				string text = (x.ContainsLocalizedDisplayName() ? x.GetLocalizedDisplayName() : x.GetDefaultDisplayName());
				string text2 = (y.ContainsLocalizedDisplayName() ? y.GetLocalizedDisplayName() : y.GetDefaultDisplayName());
				return string.Compare(text, text2, StringComparison.CurrentCulture);
			}
		}
	}
}
