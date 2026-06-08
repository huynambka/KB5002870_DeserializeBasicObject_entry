using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022A3 RID: 8867
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class NumberField : BaseNumberField
	{
		// Token: 0x1700678D RID: 26509
		// (get) Token: 0x06015C65 RID: 89189 RVA: 0x00856E78 File Offset: 0x00855078
		public override object Value
		{
			get
			{
				SPFieldNumber spfieldNumber = (SPFieldNumber)this.Field;
				if (spfieldNumber == null)
				{
					return null;
				}
				if (!spfieldNumber.ShowAsPercentage)
				{
					return base.Value;
				}
				if (base.Value == null)
				{
					return null;
				}
				return (double)base.Value / 100.0;
			}
		}

		// Token: 0x1700678E RID: 26510
		// (get) Token: 0x06015C66 RID: 89190 RVA: 0x00856EC9 File Offset: 0x008550C9
		protected override string DefaultAlternateTemplateName
		{
			get
			{
				return "PercentageNumberField";
			}
		}

		// Token: 0x1700678F RID: 26511
		// (get) Token: 0x06015C67 RID: 89191 RVA: 0x00856ED0 File Offset: 0x008550D0
		protected override ITemplate ControlTemplate
		{
			get
			{
				SPFieldNumber spfieldNumber = (SPFieldNumber)this.Field;
				if (spfieldNumber == null)
				{
					return null;
				}
				if (spfieldNumber.ShowAsPercentage)
				{
					return base.AlternateTemplate;
				}
				return base.Template;
			}
		}

		// Token: 0x06015C68 RID: 89192 RVA: 0x00856F04 File Offset: 0x00855104
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			if (base.ControlMode == SPControlMode.Display || !base.IsValid)
			{
				return;
			}
			SPFieldNumber spfieldNumber = (SPFieldNumber)this.Field;
			if (spfieldNumber == null)
			{
				return;
			}
			double num = spfieldNumber.MinimumValue;
			double num2 = spfieldNumber.MaximumValue;
			if (spfieldNumber.ShowAsPercentage)
			{
				if (num != -1.7976931348623157E+308)
				{
					num *= 100.0;
				}
				if (num2 != 1.7976931348623157E+308)
				{
					num2 *= 100.0;
				}
			}
			base.ValidateNumber(num, num2);
		}
	}
}
