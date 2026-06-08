using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200226E RID: 8814
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class BackLinksIterator : FormComponent
	{
		// Token: 0x170066AB RID: 26283
		// (get) Token: 0x060159C0 RID: 88512 RVA: 0x0084B218 File Offset: 0x00849418
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170066AC RID: 26284
		// (get) Token: 0x060159C1 RID: 88513 RVA: 0x0084B21B File Offset: 0x0084941B
		protected override string DefaultTemplateName
		{
			get
			{
				return "BackLinksIterator";
			}
		}

		// Token: 0x060159C2 RID: 88514 RVA: 0x0084B224 File Offset: 0x00849424
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			if (this.ControlTemplate == null)
			{
				throw new ArgumentException(SPResource.GetString("MissingControlTemplate", new object[0]));
			}
			SPList list = base.List;
			if (list == null)
			{
				throw new SPException(SPResource.GetString("ListGone", new object[0]));
			}
			SPListItem listItem = this.ListItem;
			if (listItem.ID == 0)
			{
				throw new SPException(SPResource.GetString("ItemGone", new object[0]));
			}
			string text;
			if (listItem.File != null)
			{
				text = SPResourcePath.GetDecodedUrlOrDefault(listItem.File.ServerRelativePath);
			}
			else
			{
				if (listItem.Folder == null)
				{
					throw new SPException(SPResource.GetString("UnknownError", new object[0]));
				}
				text = SPResourcePath.GetDecodedUrlOrDefault(listItem.Folder.ServerRelativePath);
			}
			if (listItem.Web == null)
			{
				throw new SPException(SPResource.GetString("NoWebException", new object[0]));
			}
			string text2 = listItem.Web.ServerRelativeUrl;
			if (text2.EndsWith("/"))
			{
				text2 = text2.Substring(0, text2.Length - 1);
			}
			int length = text2.Length;
			string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(list.RootFolder.ServerRelativePath);
			int length2 = decodedUrlOrDefault.Length;
			Hashtable hashtable = new Hashtable();
			SPLinkCollection backwardLinks = listItem.BackwardLinks;
			foreach (object obj in backwardLinks)
			{
				SPLink splink = (SPLink)obj;
				string serverRelativeUrl = splink.ServerRelativeUrl;
				if (hashtable[serverRelativeUrl] == null)
				{
					hashtable[serverRelativeUrl] = 1;
					if (!(serverRelativeUrl == text) && serverRelativeUrl.EndsWith(".aspx"))
					{
						string text3;
						if (serverRelativeUrl.StartsWith(decodedUrlOrDefault + '/'))
						{
							text3 = serverRelativeUrl.Substring(length2 + 1);
						}
						else
						{
							if (!serverRelativeUrl.StartsWith(text2 + '/'))
							{
								continue;
							}
							text3 = serverRelativeUrl.Substring(length + 1);
						}
						string text4 = SPUtility.StripUrlFileExtension(text3);
						if (!string.IsNullOrEmpty(text4))
						{
							TemplateContainer templateContainer = new TemplateContainer();
							this.Controls.Add(templateContainer);
							this.ControlTemplate.InstantiateIn(templateContainer);
							HyperLink hyperLink = (HyperLink)templateContainer.FindControl("BackLink");
							if (hyperLink != null)
							{
								hyperLink.NavigateUrl = SPHttpUtility.UrlPathEncode(serverRelativeUrl, false);
								hyperLink.Text = SPHttpUtility.HtmlEncode(text4);
							}
						}
					}
				}
			}
			SQM.DpIncrementOne(SQMDP.DATAID_WIKIINCLINKSPAGE);
		}
	}
}
