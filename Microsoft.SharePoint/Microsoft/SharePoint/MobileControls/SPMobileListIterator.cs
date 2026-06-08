using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200261A RID: 9754
	[Obsolete("Do not use this class since it is deprecated. Use SPMobileGenericListIterator instead")]
	[ParseChildren(false)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileListIterator : SPMobileComponent
	{
		// Token: 0x17007278 RID: 29304
		// (get) Token: 0x06017BD5 RID: 97237 RVA: 0x00902B3C File Offset: 0x00900D3C
		public override string DefaultTemplateName
		{
			get
			{
				return "MobileListIterator";
			}
		}

		// Token: 0x06017BD6 RID: 97238 RVA: 0x00902B44 File Offset: 0x00900D44
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Controls == null || this.Controls.Count == 0)
			{
				return;
			}
			foreach (object obj in this.Controls)
			{
				Control control = (Control)obj;
				SPMobileList spmobileList = control as SPMobileList;
				if (spmobileList != null)
				{
					CultureInfo invariantCulture = CultureInfo.InvariantCulture;
					string text = SPBaseType.UnspecifiedBaseType.ToString();
					string text2 = Convert.ToString(-1, invariantCulture);
					string baseType = spmobileList.BaseType;
					if (!baseType.Equals(text) && !baseType.Equals(text2))
					{
						this.BaseTypes.Add(baseType);
					}
					string text3 = SPListTemplateType.InvalidType.ToString();
					string text4 = Convert.ToString(-1, invariantCulture);
					string templateType = spmobileList.TemplateType;
					if (!templateType.Equals(text3) && !templateType.Equals(text4))
					{
						this.TemplateTypes.Add(templateType);
					}
				}
			}
		}

		// Token: 0x06017BD7 RID: 97239 RVA: 0x00902C54 File Offset: 0x00900E54
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			foreach (object obj in this.MobileContext.CachedListCollection)
			{
				SPList splist = (SPList)obj;
				if (!string.IsNullOrEmpty(splist.MobileDefaultViewUrl) && !this.IsListExcluded(splist))
				{
					SPMobileTemplateContainer spmobileTemplateContainer = new SPMobileTemplateContainer();
					spmobileTemplateContainer.List = splist;
					this.Template.InstantiateIn(spmobileTemplateContainer);
					this.Controls.Add(spmobileTemplateContainer);
					if (SPMobileUtility.SupportsTouchUserInterface(this.Context))
					{
						this.Controls.Add(new SPMobileLabel());
					}
				}
			}
		}

		// Token: 0x17007279 RID: 29305
		// (get) Token: 0x06017BD8 RID: 97240 RVA: 0x00902D10 File Offset: 0x00900F10
		internal Collection<string> BaseTypes
		{
			get
			{
				if (this.m_BaseTypes == null)
				{
					this.m_BaseTypes = new Collection<string>();
				}
				return this.m_BaseTypes;
			}
		}

		// Token: 0x1700727A RID: 29306
		// (get) Token: 0x06017BD9 RID: 97241 RVA: 0x00902D2B File Offset: 0x00900F2B
		internal Collection<string> TemplateTypes
		{
			get
			{
				if (this.m_TemplateTypes == null)
				{
					this.m_TemplateTypes = new Collection<string>();
				}
				return this.m_TemplateTypes;
			}
		}

		// Token: 0x06017BDA RID: 97242 RVA: 0x00902D48 File Offset: 0x00900F48
		private bool IsListExcluded(SPList list)
		{
			if (list == null || list.Hidden)
			{
				return true;
			}
			bool flag = (list.Flags & 16UL) > 0UL;
			if (flag)
			{
				return true;
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			bool flag2 = false;
			if (this.TemplateTypes != null && this.TemplateTypes.Count > 0)
			{
				string text = list.BaseTemplate.ToString();
				string text2 = Convert.ToString((int)list.BaseTemplate, invariantCulture);
				flag2 = this.TemplateTypes.Contains(text) || this.TemplateTypes.Contains(text2);
			}
			bool flag3 = false;
			if (this.BaseTypes != null && this.BaseTypes.Count > 0)
			{
				string text3 = list.BaseType.ToString();
				string text4 = Convert.ToString((int)list.BaseType, invariantCulture);
				flag3 = this.BaseTypes.Contains(text3) || this.BaseTypes.Contains(text4);
			}
			return !flag2 && !flag3;
		}

		// Token: 0x0400F2D3 RID: 62163
		private Collection<string> m_BaseTypes;

		// Token: 0x0400F2D4 RID: 62164
		private Collection<string> m_TemplateTypes;
	}
}
