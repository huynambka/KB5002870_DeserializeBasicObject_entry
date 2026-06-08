using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002619 RID: 9753
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileGenericListIterator : SPMobileComponent
	{
		// Token: 0x06017BCF RID: 97231 RVA: 0x009028FC File Offset: 0x00900AFC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			foreach (object obj in this.MobileContext.CachedListCollection)
			{
				SPList splist = (SPList)obj;
				if (!string.IsNullOrEmpty(splist.MobileDefaultViewUrl) && !this.IsListExcluded(splist))
				{
					if (splist.BaseType == SPBaseType.GenericList)
					{
						this.GenericLists.Add(splist);
					}
					if (splist.BaseType == SPBaseType.DocumentLibrary)
					{
						if (splist.BaseTemplate != SPListTemplateType.PictureLibrary)
						{
							this.DocumentLists.Add(splist);
						}
						else
						{
							this.PictureLists.Add(splist);
						}
					}
				}
			}
		}

		// Token: 0x06017BD0 RID: 97232 RVA: 0x009029B4 File Offset: 0x00900BB4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			this.CreateLabelForLists(SPResource.GetString("mobile_listcategory_genericlists", new object[0]), this.GenericLists);
			this.CreateLabelForLists(SPResource.GetString("mobile_listcategory_documents", new object[0]), this.DocumentLists);
			this.CreateLabelForLists(SPResource.GetString("mobile_listcategory_pictures", new object[0]), this.PictureLists);
		}

		// Token: 0x06017BD1 RID: 97233 RVA: 0x00902A20 File Offset: 0x00900C20
		private void CreateLabelForLists(string category, List<SPList> lists)
		{
			if (string.IsNullOrEmpty(category) || lists == null)
			{
				return;
			}
			SPMobileLabel spmobileLabel = new SPMobileLabel();
			spmobileLabel.Text = category;
			this.Controls.Add(spmobileLabel);
			foreach (SPList splist in lists)
			{
				SPMobileTemplateContainer spmobileTemplateContainer = new SPMobileTemplateContainer();
				spmobileTemplateContainer.List = splist;
				spmobileTemplateContainer.MobileDefaultViewUrl = splist.MobileDefaultViewUrl;
				this.Template.InstantiateIn(spmobileTemplateContainer);
				this.Controls.Add(spmobileTemplateContainer);
				if (SPMobileUtility.SupportsTouchUserInterface(this.Context))
				{
					this.Controls.Add(new SPMobileLabel());
				}
			}
		}

		// Token: 0x17007277 RID: 29303
		// (get) Token: 0x06017BD2 RID: 97234 RVA: 0x00902ADC File Offset: 0x00900CDC
		public override string DefaultTemplateName
		{
			get
			{
				return "MobileListIterator";
			}
		}

		// Token: 0x06017BD3 RID: 97235 RVA: 0x00902AE4 File Offset: 0x00900CE4
		private bool IsListExcluded(SPList list)
		{
			return list == null || list.Hidden || (list.Flags & 16UL) > 0UL;
		}

		// Token: 0x0400F2D0 RID: 62160
		private List<SPList> GenericLists = new List<SPList>();

		// Token: 0x0400F2D1 RID: 62161
		private List<SPList> DocumentLists = new List<SPList>();

		// Token: 0x0400F2D2 RID: 62162
		private List<SPList> PictureLists = new List<SPList>();
	}
}
