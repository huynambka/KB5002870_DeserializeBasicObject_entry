using System;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Applications.GroupBoard.MobileControls;
using Microsoft.SharePoint.Applications.GroupBoard.WebControls;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034C8 RID: 13512
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFieldFacilities : SPFieldLookup
	{
		// Token: 0x0601F85E RID: 129118 RVA: 0x00AF49C4 File Offset: 0x00AF2BC4
		public SPFieldFacilities(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0601F85F RID: 129119 RVA: 0x00AF49CE File Offset: 0x00AF2BCE
		public SPFieldFacilities(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0601F860 RID: 129120 RVA: 0x00AF49D9 File Offset: 0x00AF2BD9
		internal SPFieldFacilities(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x1700A228 RID: 41512
		// (get) Token: 0x0601F861 RID: 129121 RVA: 0x00AF49E4 File Offset: 0x00AF2BE4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new FacilitiesField
				{
					FieldName = base.InternalName
				};
			}
		}

		// Token: 0x0601F862 RID: 129122 RVA: 0x00AF4A04 File Offset: 0x00AF2C04
		public override object GetFieldValue(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return value;
			}
			if (this.AllowMultipleValues)
			{
				return new SPFieldLookupValueCollection(value);
			}
			return new SPFieldLookupValue(value);
		}

		// Token: 0x1700A229 RID: 41513
		// (get) Token: 0x0601F863 RID: 129123 RVA: 0x00AF4A25 File Offset: 0x00AF2C25
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		public override SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return new SPMobileGroupBoardFacilitiesField();
			}
		}
	}
}
