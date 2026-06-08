using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002D7C RID: 11644
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class CSRListFieldIterator : ListFieldIterator
	{
		// Token: 0x170092E9 RID: 37609
		// (get) Token: 0x0601C39C RID: 115612 RVA: 0x0099E84D File Offset: 0x0099CA4D
		protected override string DefaultTemplateName
		{
			get
			{
				return "CSRListFieldIterator";
			}
		}

		// Token: 0x0601C39D RID: 115613 RVA: 0x0099E854 File Offset: 0x0099CA54
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (base.ClientFormManager != null)
			{
				base.ClientFormManager.PureCSRForm = true;
			}
		}

		// Token: 0x0601C39E RID: 115614 RVA: 0x0099E871 File Offset: 0x0099CA71
		protected override bool IsFieldExcluded(SPField field)
		{
			return base.IsFieldExcluded(field) || !field.HasClientFieldTemplate;
		}

		// Token: 0x0601C39F RID: 115615 RVA: 0x0099E888 File Offset: 0x0099CA88
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			if (base.ItemContext == null || base.ItemContext.FormContext == null || base.ItemContext.FormContext.ClientFormManager == null)
			{
				return;
			}
			if (this.ControlTemplate == null)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "CSRListFieldIteratorNotFound", new object[0]));
			}
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
			int count = base.Fields.Count;
			for (int i = 0; i < count; i++)
			{
				SPField spfield = base.Fields[i];
				if (!this.IsFieldExcluded(spfield))
				{
					string internalName = spfield.InternalName;
					string text = base.ControlMode.ToString();
					string text2 = internalName + text;
					if (!dictionary.ContainsKey(text2))
					{
						dictionary[text2] = true;
						TemplateContainer templateContainer = new TemplateContainer();
						this.Controls.Add(templateContainer);
						templateContainer.FieldName = internalName;
						templateContainer.ItemContext = base.ItemContext;
						templateContainer.ControlMode = base.ControlMode;
						this.ControlTemplate.InstantiateIn(templateContainer);
					}
				}
			}
			SPControlMode formMode = base.ItemContext.FormContext.FormMode;
			if (formMode != SPControlMode.New)
			{
				if (formMode != SPControlMode.Display)
				{
					base.ItemContext.FormContext.IsMixedModeForm = true;
				}
				string text3 = SPControlMode.Display.ToString();
				foreach (string text4 in new string[] { "Author", "Editor", "Created", "Modified" })
				{
					string text5 = text4 + text3;
					if (!dictionary.ContainsKey(text5))
					{
						TemplateContainer templateContainer2 = new TemplateContainer();
						this.Controls.Add(templateContainer2);
						templateContainer2.ControlMode = SPControlMode.Display;
						templateContainer2.FieldName = text4;
						templateContainer2.ItemContext = base.ItemContext;
						this.ControlTemplate.InstantiateIn(templateContainer2);
					}
				}
			}
		}

		// Token: 0x0601C3A0 RID: 115616 RVA: 0x0099EA7C File Offset: 0x0099CC7C
		internal bool FieldEnabledForClientForm(SPField fld)
		{
			return !this.IsFieldExcluded(fld);
		}
	}
}
