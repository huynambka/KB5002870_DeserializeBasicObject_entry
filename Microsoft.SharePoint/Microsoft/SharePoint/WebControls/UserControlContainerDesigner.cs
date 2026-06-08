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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023C7 RID: 9159
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class UserControlContainerDesigner : ControlDesigner
	{
		// Token: 0x06016823 RID: 92195 RVA: 0x0089C348 File Offset: 0x0089A548
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			Control control = component as Control;
			if (control != null)
			{
				control.Init += this.OnControlInit;
			}
		}

		// Token: 0x06016824 RID: 92196 RVA: 0x0089C378 File Offset: 0x0089A578
		internal void OnControlInit(object sender, EventArgs e)
		{
			Control control = base.Component as Control;
			if (control == null)
			{
				throw new ArgumentException();
			}
			IDesignerHost designerHost = control.Site.GetService(typeof(IDesignerHost)) as IDesignerHost;
			if (designerHost != null)
			{
				foreach (object obj in control.Controls)
				{
					Control control2 = (Control)obj;
					string text = "~" + SPUtility.ContextControlTemplatesFolder + "/";
					string text2 = control2.ID;
					if (text2 == null)
					{
						text2 = control2.ClientID;
					}
					UserControl userControl = control2 as UserControl;
					if (userControl != null && userControl.AppRelativeVirtualPath != null && userControl.AppRelativeVirtualPath.StartsWith(text))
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
		}

		// Token: 0x06016825 RID: 92197 RVA: 0x0089C4A4 File Offset: 0x0089A6A4
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		public override string GetDesignTimeHtml()
		{
			if (!SPKillSwitch.IsActivated(UserControlContainerDesigner.ReturnEmptyDesignTimeHtmlKillSwitch, "03/10/2018", "ReturnEmptyDesignTimeHtmlKillSwitch"))
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			Control control = base.Component as Control;
			if (control != null)
			{
				IDesignerHost designerHost = base.Component.Site.GetService(typeof(IDesignerHost)) as IDesignerHost;
				if (designerHost != null)
				{
					List<Control> list = new List<Control>();
					foreach (object obj in control.Controls)
					{
						Control control2 = (Control)obj;
						list.Add(control2);
					}
					foreach (Control control3 in list)
					{
						ControlDesigner controlDesigner = designerHost.GetDesigner(control3) as ControlDesigner;
						if (controlDesigner == null)
						{
							string text = control3.ID;
							if (text == null)
							{
								text = control3.ClientID;
							}
							designerHost.Container.Add(control3, text);
							controlDesigner = designerHost.GetDesigner(control3) as ControlDesigner;
						}
						if (controlDesigner != null && controlDesigner.GetType().Equals(typeof(UserControlContainerDesigner)))
						{
							stringBuilder.Append(UserControlContainerDesigner.UseDesignerHtml(designerHost, controlDesigner, control3));
						}
						else
						{
							IDesignTimeHtmlProvider designTimeHtmlProvider = control3 as IDesignTimeHtmlProvider;
							if (designTimeHtmlProvider != null)
							{
								stringBuilder.Append(designTimeHtmlProvider.GetDesignTimeHtml());
							}
							else if (controlDesigner != null)
							{
								stringBuilder.Append(UserControlContainerDesigner.UseDesignerHtml(designerHost, controlDesigner, control3));
							}
						}
						LiteralControl literalControl = control3 as LiteralControl;
						if (literalControl != null)
						{
							if (literalControl.Text.Trim().Length > 0)
							{
								flag = true;
							}
						}
						else
						{
							NonVisualControlAttribute nonVisualControlAttribute = TypeDescriptor.GetAttributes(control3)[typeof(NonVisualControlAttribute)] as NonVisualControlAttribute;
							if (nonVisualControlAttribute == null || !nonVisualControlAttribute.IsNonVisual)
							{
								flag = true;
							}
						}
					}
				}
			}
			if (!flag)
			{
				return this.WrapInHiddenSpan(stringBuilder.ToString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06016826 RID: 92198 RVA: 0x0089C6D0 File Offset: 0x0089A8D0
		private static string UseDesignerHtml(IDesignerHost designerHost, ControlDesigner designer, Control ctlChild)
		{
			if (designer.GetType().Equals(typeof(Microsoft.Web.Design.UserControlDesigner)))
			{
				UserControl userControl = ctlChild as UserControl;
				if (userControl != null)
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
			}
			ViewRendering viewRendering = designer.GetViewRendering();
			return viewRendering.Content;
		}

		// Token: 0x06016827 RID: 92199 RVA: 0x0089C7A4 File Offset: 0x0089A9A4
		private string WrapInHiddenSpan(string str)
		{
			return "<span style=\"display:none\">" + str + "</span>";
		}

		// Token: 0x0400E651 RID: 58961
		internal static readonly Guid ReturnEmptyDesignTimeHtmlKillSwitch = new Guid("7D142508-20AE-4FC4-8DB0-A049876AA2E5");
	}
}
