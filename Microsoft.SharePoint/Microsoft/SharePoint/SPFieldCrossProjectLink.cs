using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x02001406 RID: 5126
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPFieldCrossProjectLink : SPField
	{
		// Token: 0x0600CD60 RID: 52576 RVA: 0x00520D9C File Offset: 0x0051EF9C
		public SPFieldCrossProjectLink(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0600CD61 RID: 52577 RVA: 0x00520DA6 File Offset: 0x0051EFA6
		internal SPFieldCrossProjectLink(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x17003E3B RID: 15931
		// (get) Token: 0x0600CD62 RID: 52578 RVA: 0x00520DB0 File Offset: 0x0051EFB0
		public override Type FieldValueType
		{
			get
			{
				return typeof(bool);
			}
		}

		// Token: 0x17003E3C RID: 15932
		// (get) Token: 0x0600CD63 RID: 52579 RVA: 0x00520DBC File Offset: 0x0051EFBC
		public override object PreviewValueTyped
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17003E3D RID: 15933
		// (get) Token: 0x0600CD64 RID: 52580 RVA: 0x00520DC4 File Offset: 0x0051EFC4
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new CrossProjectLinkField
				{
					FieldName = base.InternalName
				};
			}
		}

		// Token: 0x17003E3E RID: 15934
		// (get) Token: 0x0600CD65 RID: 52581 RVA: 0x00520DE4 File Offset: 0x0051EFE4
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

		// Token: 0x0600CD66 RID: 52582 RVA: 0x00520E0C File Offset: 0x0051F00C
		public override string GetFieldValueAsText(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			bool flag = (bool)value;
			return SPFieldBoolean.GetFieldValueAsText(flag);
		}

		// Token: 0x0600CD67 RID: 52583 RVA: 0x00520E30 File Offset: 0x0051F030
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

		// Token: 0x0600CD68 RID: 52584 RVA: 0x00520E8F File Offset: 0x0051F08F
		internal override bool IsOperationSupported(SPDataCompOp op)
		{
			return op == SPDataCompOp.Eq || op == SPDataCompOp.Neq || op == SPDataCompOp.IsNull || op == SPDataCompOp.IsNotNull;
		}
	}
}
