using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200140B RID: 5131
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFieldDecimal : SPFieldText
	{
		// Token: 0x0600CDB4 RID: 52660 RVA: 0x00522A78 File Offset: 0x00520C78
		internal SPFieldDecimal(SPFieldCollection fields, int index, string typeName)
			: base(fields, index, typeName)
		{
		}

		// Token: 0x0600CDB5 RID: 52661 RVA: 0x00522A84 File Offset: 0x00520C84
		public override string GetValidatedString(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			string text = value as string;
			decimal num;
			if (text != null)
			{
				if (text.Length == 0)
				{
					return string.Empty;
				}
				num = decimal.Parse(value.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture);
			}
			else
			{
				num = (decimal)value;
			}
			return num.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x0600CDB6 RID: 52662 RVA: 0x00522ADF File Offset: 0x00520CDF
		public override object GetFieldValue(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return null;
			}
			return decimal.Parse(value, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600CDB7 RID: 52663 RVA: 0x00522AFC File Offset: 0x00520CFC
		public override string GetFieldValueAsText(object value)
		{
			if (value == null || string.IsNullOrEmpty(value.ToString()))
			{
				return string.Empty;
			}
			decimal num = Convert.ToDecimal(value, CultureInfo.InvariantCulture);
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			return num.ToString(currentCulture);
		}

		// Token: 0x0600CDB8 RID: 52664 RVA: 0x00522B3E File Offset: 0x00520D3E
		internal override bool IsOperationSupported(SPDataCompOp op)
		{
			return op == SPDataCompOp.Eq || op == SPDataCompOp.Neq || op == SPDataCompOp.Gt || op == SPDataCompOp.Lt || op == SPDataCompOp.Geq || op == SPDataCompOp.Leq || op == SPDataCompOp.IsNull || op == SPDataCompOp.IsNotNull;
		}

		// Token: 0x0600CDB9 RID: 52665 RVA: 0x00522B70 File Offset: 0x00520D70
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
				decimal num2 = (decimal)this.GetFieldValue(lhs);
				decimal num3 = (decimal)this.GetFieldValue(rhs);
				num = num2.CompareTo(num3);
			}
			return num;
		}

		// Token: 0x17003E53 RID: 15955
		// (get) Token: 0x0600CDBA RID: 52666 RVA: 0x00522BCF File Offset: 0x00520DCF
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return new Microsoft.SharePoint.MobileControls.SPMobileDecimalField();
			}
		}

		// Token: 0x17003E54 RID: 15956
		// (get) Token: 0x0600CDBB RID: 52667 RVA: 0x00522BD6 File Offset: 0x00520DD6
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl
		{
			get
			{
				return new Microsoft.SharePoint.Mobile.WebControls.SPMobileDecimalField();
			}
		}

		// Token: 0x17003E55 RID: 15957
		// (get) Token: 0x0600CDBC RID: 52668 RVA: 0x00522BE0 File Offset: 0x00520DE0
		// (set) Token: 0x0600CDBD RID: 52669 RVA: 0x00522C20 File Offset: 0x00520E20
		public override string JSLink
		{
			get
			{
				string jslink = base.JSLink;
				if (!string.IsNullOrEmpty(jslink))
				{
					return jslink;
				}
				if (base.GetType() == typeof(SPFieldDecimal))
				{
					return "clienttemplates.js";
				}
				return string.Empty;
			}
			set
			{
				base.JSLink = value;
			}
		}
	}
}
