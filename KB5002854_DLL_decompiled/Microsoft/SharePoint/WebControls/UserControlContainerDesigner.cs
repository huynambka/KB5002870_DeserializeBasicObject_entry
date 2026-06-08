using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.Design;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.Web.Design;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class UserControlContainerDesigner : ControlDesigner
{
	internal static readonly Guid ReturnEmptyDesignTimeHtmlKillSwitch = new Guid("7D142508-20AE-4FC4-8DB0-A049876AA2E5");

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public override void Initialize(IComponent component)
	{
		base.Initialize(component);
		if (component is Control control)
		{
			control.Init += OnControlInit;
		}
	}

	internal void OnControlInit(object sender, EventArgs e)
	{
		if (!(base.Component is Control control))
		{
			throw new ArgumentException();
		}
		if (!(control.Site.GetService(typeof(IDesignerHost)) is IDesignerHost designerHost))
		{
			return;
		}
		foreach (Control control2 in control.Controls)
		{
			string text = "~" + SPUtility.ContextControlTemplatesFolder + "/";
			string text2 = control2.ID;
			if (text2 == null)
			{
				text2 = control2.ClientID;
			}
			if (control2 is UserControl { AppRelativeVirtualPath: not null } userControl && userControl.AppRelativeVirtualPath.StartsWith(text))
			{
				string text3 = "_controltemplates:";
				text3 += userControl.AppRelativeVirtualPath.Substring(text.Length);
				((IUserControlDesignerAccessor)userControl).TagName = text3;
				designerHost.Container.Add(userControl, text2);
			}
			else
			{
				designerHost.Container.Add(control2, text2);
			}
		}
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public override string GetDesignTimeHtml()
	{
		if (!SPKillSwitch.IsActivated(ReturnEmptyDesignTimeHtmlKillSwitch, "03/10/2018", "ReturnEmptyDesignTimeHtmlKillSwitch"))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		if (base.Component is Control control && base.Component.Site.GetService(typeof(IDesignerHost)) is IDesignerHost designerHost)
		{
			List<Control> list = new List<Control>();
			foreach (Control control2 in control.Controls)
			{
				list.Add(control2);
			}
			foreach (Control item in list)
			{
				ControlDesigner controlDesigner = designerHost.GetDesigner(item) as ControlDesigner;
				if (controlDesigner == null)
				{
					string text = item.ID;
					if (text == null)
					{
						text = item.ClientID;
					}
					designerHost.Container.Add(item, text);
					controlDesigner = designerHost.GetDesigner(item) as ControlDesigner;
				}
				if (controlDesigner != null && controlDesigner.GetType().Equals(typeof(UserControlContainerDesigner)))
				{
					stringBuilder.Append(UseDesignerHtml(designerHost, controlDesigner, item));
				}
				else if (item is IDesignTimeHtmlProvider designTimeHtmlProvider)
				{
					stringBuilder.Append(designTimeHtmlProvider.GetDesignTimeHtml());
				}
				else if (controlDesigner != null)
				{
					stringBuilder.Append(UseDesignerHtml(designerHost, controlDesigner, item));
				}
				if (item is LiteralControl literalControl)
				{
					if (literalControl.Text.Trim().Length > 0)
					{
						flag = true;
					}
				}
				else if (!(TypeDescriptor.GetAttributes(item)[typeof(NonVisualControlAttribute)] is NonVisualControlAttribute { IsNonVisual: not false }))
				{
					flag = true;
				}
			}
		}
		if (!flag)
		{
			return WrapInHiddenSpan(stringBuilder.ToString());
		}
		return stringBuilder.ToString();
	}

	private static string UseDesignerHtml(IDesignerHost designerHost, ControlDesigner designer, Control ctlChild)
	{
		if (designer.GetType().Equals(typeof(UserControlDesigner)) && ctlChild is UserControl userControl)
		{
			try
			{
				userControl.Controls.Clear();
			}
			catch (HttpException)
			{
				string text = "~" + SPUtility.ContextControlTemplatesFolder + "/";
				string text2 = "_controltemplates:";
				text2 += userControl.AppRelativeVirtualPath.Substring(text.Length);
				UserControl userControl2 = new UserControl();
				((IUserControlDesignerAccessor)userControl2).TagName = text2;
				string text3 = userControl2.ID;
				if (text3 == null)
				{
					text3 = userControl2.ClientID;
				}
				designerHost.Container.Add(userControl2, text3);
				designer = designerHost.GetDesigner(userControl2) as ControlDesigner;
			}
		}
		ViewRendering viewRendering = designer.GetViewRendering();
		return viewRendering.Content;
	}

	private string WrapInHiddenSpan(string str)
	{
		return "<span style=\"display:none\">" + str + "</span>";
	}
}
