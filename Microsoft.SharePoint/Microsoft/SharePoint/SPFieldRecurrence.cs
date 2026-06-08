using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x02001405 RID: 5125
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFieldRecurrence : SPField
	{
		// Token: 0x0600CD55 RID: 52565 RVA: 0x00520C52 File Offset: 0x0051EE52
		public SPFieldRecurrence(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0600CD56 RID: 52566 RVA: 0x00520C5C File Offset: 0x0051EE5C
		internal SPFieldRecurrence(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x17003E35 RID: 15925
		// (get) Token: 0x0600CD57 RID: 52567 RVA: 0x00520C66 File Offset: 0x0051EE66
		public override Type FieldValueType
		{
			get
			{
				return typeof(bool);
			}
		}

		// Token: 0x17003E36 RID: 15926
		// (get) Token: 0x0600CD58 RID: 52568 RVA: 0x00520C72 File Offset: 0x0051EE72
		public override object PreviewValueTyped
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17003E37 RID: 15927
		// (get) Token: 0x0600CD59 RID: 52569 RVA: 0x00520C7C File Offset: 0x0051EE7C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new RecurrenceField
				{
					FieldName = base.InternalName
				};
			}
		}

		// Token: 0x17003E38 RID: 15928
		// (get) Token: 0x0600CD5A RID: 52570 RVA: 0x00520C9C File Offset: 0x0051EE9C
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return new Microsoft.SharePoint.MobileControls.SPMobileRecurrenceField();
			}
		}

		// Token: 0x17003E39 RID: 15929
		// (get) Token: 0x0600CD5B RID: 52571 RVA: 0x00520CA3 File Offset: 0x0051EEA3
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl
		{
			get
			{
				return new Microsoft.SharePoint.Mobile.WebControls.SPMobileRecurrenceField();
			}
		}

		// Token: 0x17003E3A RID: 15930
		// (get) Token: 0x0600CD5C RID: 52572 RVA: 0x00520CAA File Offset: 0x0051EEAA
		public override object DefaultValueTyped
		{
			get
			{
				if ((string)base.DefaultValueTyped == "1")
				{
					return true;
				}
				return false;
			}
		}

		// Token: 0x0600CD5D RID: 52573 RVA: 0x00520CD0 File Offset: 0x0051EED0
		public override string GetFieldValueAsText(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			bool flag;
			if (value is bool)
			{
				flag = (bool)value;
			}
			else
			{
				flag = SPField.GetBoolValueFromString(value as string, base.Fields.Web.UICulture.LCID);
			}
			return SPFieldBoolean.GetFieldValueAsText(flag);
		}

		// Token: 0x0600CD5E RID: 52574 RVA: 0x00520D20 File Offset: 0x0051EF20
		internal override int Compare(string lhs, string rhs, params object[] argsRest)
		{
			int num;
			if (string.IsNullOrEmpty(lhs) || string.IsNullOrEmpty(rhs))
			{
				if (!string.IsNullOrEmpty(lhs))
				{
					num = 1;
				}
				else if (!string.IsNullOrEmpty(rhs))
				{
					num = -1;
				}
				else
				{
					num = 0;
				}
			}
			else
			{
				bool flag = (bool)this.GetFieldValue(lhs);
				bool flag2 = (bool)this.GetFieldValue(rhs);
				num = flag.CompareTo(flag2);
			}
			return num;
		}

		// Token: 0x0600CD5F RID: 52575 RVA: 0x00520D7F File Offset: 0x0051EF7F
		internal override bool IsOperationSupported(SPDataCompOp op)
		{
			return op == SPDataCompOp.Eq || op == SPDataCompOp.Neq || op == SPDataCompOp.IsNull || op == SPDataCompOp.IsNotNull;
		}
	}
}
