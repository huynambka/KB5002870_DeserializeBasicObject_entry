using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022CA RID: 8906
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SpecifiedListFieldIterator : ListFieldIterator
	{
		// Token: 0x170067FF RID: 26623
		// (get) Token: 0x06015DA5 RID: 89509 RVA: 0x0085FB6B File Offset: 0x0085DD6B
		protected override string DefaultTemplateName
		{
			get
			{
				return "SpecifiedListFieldIterator";
			}
		}

		// Token: 0x17006800 RID: 26624
		// (get) Token: 0x06015DA6 RID: 89510 RVA: 0x0085FB72 File Offset: 0x0085DD72
		// (set) Token: 0x06015DA7 RID: 89511 RVA: 0x0085FB7A File Offset: 0x0085DD7A
		public string ShownFields
		{
			get
			{
				return this.m_shownFields;
			}
			set
			{
				this.m_shownFields = value;
			}
		}

		// Token: 0x06015DA8 RID: 89512 RVA: 0x0085FB84 File Offset: 0x0085DD84
		protected bool IsShownField(SPField field)
		{
			string text = ";#" + this.ShownFields + ";#";
			string text2 = ";#" + field.InternalName + ";#";
			if (text.IndexOf(text2) != -1)
			{
				return true;
			}
			text2 = ";#" + field.Title + ";#";
			return text.IndexOf(text2) != -1;
		}

		// Token: 0x06015DA9 RID: 89513 RVA: 0x0085FBEC File Offset: 0x0085DDEC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			if (this.ControlTemplate == null)
			{
				throw new ArgumentException("Could not find SpecifiedListFieldIterator control template.");
			}
			for (int i = 0; i < base.Fields.Count; i++)
			{
				SPField spfield = base.Fields[i];
				if (this.IsShownField(spfield))
				{
					TemplateContainer templateContainer = new TemplateContainer();
					this.Controls.Add(templateContainer);
					templateContainer.ControlMode = base.ControlMode;
					templateContainer.FieldName = spfield.InternalName;
					this.ControlTemplate.InstantiateIn(templateContainer);
				}
			}
		}

		// Token: 0x0400E0AC RID: 57516
		private string m_shownFields = "";
	}
}
