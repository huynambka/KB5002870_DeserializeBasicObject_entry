using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x0200118D RID: 4493
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class AccessRequestsPermissionLevelField : SPFieldNumber
	{
		// Token: 0x0600B50D RID: 46349 RVA: 0x0048CD7E File Offset: 0x0048AF7E
		public AccessRequestsPermissionLevelField(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0600B50E RID: 46350 RVA: 0x0048CD88 File Offset: 0x0048AF88
		public AccessRequestsPermissionLevelField(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x1700369A RID: 13978
		// (get) Token: 0x0600B50F RID: 46351 RVA: 0x0048CD94 File Offset: 0x0048AF94
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new AccessRequestsPermissionLevelFieldControl
				{
					FieldName = base.InternalName
				};
			}
		}

		// Token: 0x0600B510 RID: 46352 RVA: 0x0048CDB4 File Offset: 0x0048AFB4
		public override string GetValidatedString(object value)
		{
			string text = ((value == null) ? null : value.ToString());
			if (base.Required && string.IsNullOrEmpty(text))
			{
				throw new SPFieldValidationException(SPResource.GetString(CultureInfo.CurrentCulture, "AccessRequestsPermissionLevelFieldRequired", new object[] { base.Title }));
			}
			int num;
			if (!SPAccessRequestsUtility.TryParseValueAsInt(value, out num))
			{
				throw new SPFieldValidationException(SPResource.GetString(CultureInfo.CurrentCulture, "AccessRequestsPermissionLevelFieldValueMustBeInteger", new object[] { base.Title }));
			}
			return base.GetValidatedString(value);
		}
	}
}
