using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x020013F6 RID: 5110
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFieldBoolean : SPField
	{
		// Token: 0x0600CC6C RID: 52332 RVA: 0x0051C490 File Offset: 0x0051A690
		public SPFieldBoolean(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0600CC6D RID: 52333 RVA: 0x0051C49A File Offset: 0x0051A69A
		public SPFieldBoolean(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0600CC6E RID: 52334 RVA: 0x0051C4A5 File Offset: 0x0051A6A5
		internal SPFieldBoolean(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x0600CC6F RID: 52335 RVA: 0x0051C4AF File Offset: 0x0051A6AF
		internal SPFieldBoolean(SPFieldCollection fields, int index, string typeName)
			: base(fields, index, typeName)
		{
		}

		// Token: 0x17003DD0 RID: 15824
		// (get) Token: 0x0600CC70 RID: 52336 RVA: 0x0051C4BA File Offset: 0x0051A6BA
		// (set) Token: 0x0600CC71 RID: 52337 RVA: 0x0051C4C7 File Offset: 0x0051A6C7
		public string JumpToYesField
		{
			get
			{
				return base.GetFieldAttributeValue("JumpToYes");
			}
			set
			{
				if (!string.IsNullOrEmpty(value))
				{
					base.SetFieldAttributeValue("JumpToYes", value);
					return;
				}
				base.RemoveFieldAttributeValue("JumpToYes");
			}
		}

		// Token: 0x17003DD1 RID: 15825
		// (get) Token: 0x0600CC72 RID: 52338 RVA: 0x0051C4EB File Offset: 0x0051A6EB
		// (set) Token: 0x0600CC73 RID: 52339 RVA: 0x0051C4F8 File Offset: 0x0051A6F8
		public string JumpToNoField
		{
			get
			{
				return base.GetFieldAttributeValue("JumpToNo");
			}
			set
			{
				if (!string.IsNullOrEmpty(value))
				{
					base.SetFieldAttributeValue("JumpToNo", value);
					return;
				}
				base.RemoveFieldAttributeValue("JumpToNo");
			}
		}

		// Token: 0x17003DD2 RID: 15826
		// (get) Token: 0x0600CC74 RID: 52340 RVA: 0x0051C51C File Offset: 0x0051A71C
		public override Type FieldValueType
		{
			get
			{
				return typeof(bool);
			}
		}

		// Token: 0x17003DD3 RID: 15827
		// (get) Token: 0x0600CC75 RID: 52341 RVA: 0x0051C528 File Offset: 0x0051A728
		public override object PreviewValueTyped
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17003DD4 RID: 15828
		// (get) Token: 0x0600CC76 RID: 52342 RVA: 0x0051C530 File Offset: 0x0051A730
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new BooleanField
				{
					FieldName = base.InternalName
				};
			}
		}

		// Token: 0x17003DD5 RID: 15829
		// (get) Token: 0x0600CC77 RID: 52343 RVA: 0x0051C550 File Offset: 0x0051A750
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return new Microsoft.SharePoint.MobileControls.SPMobileBooleanField();
			}
		}

		// Token: 0x17003DD6 RID: 15830
		// (get) Token: 0x0600CC78 RID: 52344 RVA: 0x0051C557 File Offset: 0x0051A757
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl
		{
			get
			{
				return new Microsoft.SharePoint.Mobile.WebControls.SPMobileBooleanField();
			}
		}

		// Token: 0x17003DD7 RID: 15831
		// (get) Token: 0x0600CC79 RID: 52345 RVA: 0x0051C55E File Offset: 0x0051A75E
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

		// Token: 0x0600CC7A RID: 52346 RVA: 0x0051C584 File Offset: 0x0051A784
		public override object GetFieldValue(string value)
		{
			return SPField.GetBoolValueFromString(value, base.Fields.Web.UICulture.LCID);
		}

		// Token: 0x0600CC7B RID: 52347 RVA: 0x0051C5A8 File Offset: 0x0051A7A8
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
				flag = (bool)this.GetFieldValue(value as string);
			}
			return SPFieldBoolean.GetFieldValueAsText(flag);
		}

		// Token: 0x0600CC7C RID: 52348 RVA: 0x0051C5E9 File Offset: 0x0051A7E9
		public static string GetFieldValueAsText(bool data)
		{
			if (!data)
			{
				return SPResource.GetString(CultureInfo.CurrentUICulture, "YesNoFieldNo", new object[0]);
			}
			return SPResource.GetString(CultureInfo.CurrentUICulture, "YesNoFieldYes", new object[0]);
		}

		// Token: 0x0600CC7D RID: 52349 RVA: 0x0051C619 File Offset: 0x0051A819
		public static string GetFieldValueAsHtml(bool data)
		{
			return SPHttpUtility.HtmlEncode(SPFieldBoolean.GetFieldValueAsText(data));
		}

		// Token: 0x0600CC7E RID: 52350 RVA: 0x0051C628 File Offset: 0x0051A828
		public override object GetFieldValueForClientRender(SPItem item, SPControlMode mode)
		{
			if (item == null || mode == SPControlMode.Invalid)
			{
				return string.Empty;
			}
			if (mode == SPControlMode.Display)
			{
				string fieldValueAsHtml = this.GetFieldValueAsHtml(item[base.InternalName]);
				if (!string.IsNullOrEmpty(fieldValueAsHtml))
				{
					return fieldValueAsHtml;
				}
				return string.Empty;
			}
			else
			{
				object obj = ((mode == SPControlMode.New) ? this.DefaultValueTyped : item[base.InternalName]);
				if (obj is bool)
				{
					if (!(bool)obj)
					{
						return "0";
					}
					return "1";
				}
				else
				{
					if (!(bool)this.GetFieldValue(obj as string))
					{
						return "0";
					}
					return "1";
				}
			}
		}

		// Token: 0x0600CC7F RID: 52351 RVA: 0x0051C6BC File Offset: 0x0051A8BC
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

		// Token: 0x0600CC80 RID: 52352 RVA: 0x0051C71B File Offset: 0x0051A91B
		internal override bool IsOperationSupported(SPDataCompOp op)
		{
			return op == SPDataCompOp.Eq || op == SPDataCompOp.Neq || op == SPDataCompOp.IsNull || op == SPDataCompOp.IsNotNull;
		}

		// Token: 0x17003DD8 RID: 15832
		// (get) Token: 0x0600CC81 RID: 52353 RVA: 0x0051C738 File Offset: 0x0051A938
		// (set) Token: 0x0600CC82 RID: 52354 RVA: 0x0051C778 File Offset: 0x0051A978
		public override string JSLink
		{
			get
			{
				string jslink = base.JSLink;
				if (!string.IsNullOrEmpty(jslink))
				{
					return jslink;
				}
				if (base.GetType() == typeof(SPFieldBoolean))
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
