using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x020013FE RID: 5118
	[ClientCallableType(Name = "FieldComputed", ServerTypeId = "{379B8994-F0E7-4c74-A1E6-185EB8600C3C}")]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFieldComputed : SPField
	{
		// Token: 0x0600CD14 RID: 52500 RVA: 0x005202E5 File Offset: 0x0051E4E5
		public SPFieldComputed(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0600CD15 RID: 52501 RVA: 0x005202EF File Offset: 0x0051E4EF
		public SPFieldComputed(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0600CD16 RID: 52502 RVA: 0x005202FA File Offset: 0x0051E4FA
		internal SPFieldComputed(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x17003E16 RID: 15894
		// (get) Token: 0x0600CD17 RID: 52503 RVA: 0x00520304 File Offset: 0x0051E504
		internal override bool ShowInVersionHistoryDefault
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17003E17 RID: 15895
		// (get) Token: 0x0600CD18 RID: 52504 RVA: 0x00520307 File Offset: 0x0051E507
		// (set) Token: 0x0600CD19 RID: 52505 RVA: 0x00520314 File Offset: 0x0051E514
		[ClientCallable]
		public bool EnableLookup
		{
			get
			{
				return base.GetFieldBoolValue("EnableLookup");
			}
			set
			{
				base.SetFieldBoolValue("EnableLookup", value);
			}
		}

		// Token: 0x17003E18 RID: 15896
		// (get) Token: 0x0600CD1A RID: 52506 RVA: 0x00520324 File Offset: 0x0051E524
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new ComputedField
				{
					FieldName = base.InternalName
				};
			}
		}

		// Token: 0x17003E19 RID: 15897
		// (get) Token: 0x0600CD1B RID: 52507 RVA: 0x00520344 File Offset: 0x0051E544
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return new Microsoft.SharePoint.MobileControls.SPMobileComputedField();
			}
		}

		// Token: 0x17003E1A RID: 15898
		// (get) Token: 0x0600CD1C RID: 52508 RVA: 0x0052034B File Offset: 0x0051E54B
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl
		{
			get
			{
				return new Microsoft.SharePoint.Mobile.WebControls.SPMobileComputedField();
			}
		}
	}
}
