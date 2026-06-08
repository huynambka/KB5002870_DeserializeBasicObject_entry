using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x020013E8 RID: 5096
	[SubsetCallableType]
	[ClientCallableType(Name = "FieldText", ServerTypeId = "{47CBA3A7-3327-4fa1-AC10-73A7A182FE05}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPFieldText : SPField
	{
		// Token: 0x0600CB85 RID: 52101 RVA: 0x005181FA File Offset: 0x005163FA
		public SPFieldText(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0600CB86 RID: 52102 RVA: 0x00518204 File Offset: 0x00516404
		public SPFieldText(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0600CB87 RID: 52103 RVA: 0x0051820F File Offset: 0x0051640F
		internal SPFieldText(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x0600CB88 RID: 52104 RVA: 0x00518219 File Offset: 0x00516419
		internal SPFieldText(SPFieldCollection fields, int index, string typeName)
			: base(fields, index, typeName)
		{
		}

		// Token: 0x17003D74 RID: 15732
		// (get) Token: 0x0600CB89 RID: 52105 RVA: 0x00518224 File Offset: 0x00516424
		public override Type FieldValueType
		{
			get
			{
				return typeof(string);
			}
		}

		// Token: 0x17003D75 RID: 15733
		// (get) Token: 0x0600CB8A RID: 52106 RVA: 0x00518230 File Offset: 0x00516430
		public override object PreviewValueTyped
		{
			get
			{
				return string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentCulture, "FieldPreviewValue", new object[0]), new object[] { base.Title });
			}
		}

		// Token: 0x17003D76 RID: 15734
		// (get) Token: 0x0600CB8B RID: 52107 RVA: 0x00518270 File Offset: 0x00516470
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				BaseFieldControl baseFieldControl;
				if (base.HasExternalDataSource)
				{
					baseFieldControl = new TextField();
				}
				else if (base.GetFieldBoolValue("ShowAddressBookButton", 9))
				{
					baseFieldControl = new AttendeeField();
				}
				else if (base.GetFieldBoolValue("Json", 43))
				{
					baseFieldControl = new JsonField();
				}
				else if (!string.IsNullOrEmpty(base.GetFieldAttributeValue("ID", 1)) && base.Id == SPBuiltInFieldId.ContentType && base.GetFieldAttributeValue("Type") == "Choice")
				{
					baseFieldControl = new DropDownChoiceField();
				}
				else
				{
					baseFieldControl = new TextField();
				}
				baseFieldControl.FieldName = base.InternalName;
				return baseFieldControl;
			}
		}

		// Token: 0x17003D77 RID: 15735
		// (get) Token: 0x0600CB8C RID: 52108 RVA: 0x00518314 File Offset: 0x00516514
		// (set) Token: 0x0600CB8D RID: 52109 RVA: 0x00518341 File Offset: 0x00516541
		public int DifferencingLimit
		{
			get
			{
				string fieldAttributeValue = base.GetFieldAttributeValue("DifferencingLimit");
				if (fieldAttributeValue == null)
				{
					return 1500;
				}
				return Convert.ToInt32(fieldAttributeValue, CultureInfo.InvariantCulture);
			}
			set
			{
				if (value > 5000)
				{
					value = 5000;
				}
				base.SetFieldAttributeValue("DifferencingLimit", Convert.ToString(value, CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x17003D78 RID: 15736
		// (get) Token: 0x0600CB8E RID: 52110 RVA: 0x00518369 File Offset: 0x00516569
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return new Microsoft.SharePoint.MobileControls.SPMobileTextField();
			}
		}

		// Token: 0x17003D79 RID: 15737
		// (get) Token: 0x0600CB8F RID: 52111 RVA: 0x00518370 File Offset: 0x00516570
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl
		{
			get
			{
				return new Microsoft.SharePoint.Mobile.WebControls.SPMobileTextField();
			}
		}

		// Token: 0x17003D7A RID: 15738
		// (get) Token: 0x0600CB90 RID: 52112 RVA: 0x00518378 File Offset: 0x00516578
		// (set) Token: 0x0600CB91 RID: 52113 RVA: 0x005183D0 File Offset: 0x005165D0
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 1)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxValue, Value = 255)]
		[ClientCallable]
		public int MaxLength
		{
			get
			{
				int num = 255;
				string text = null;
				if (!base.HasExternalDataSource)
				{
					text = base.GetFieldAttributeValue("MaxLength");
				}
				if (!string.IsNullOrEmpty(text))
				{
					int num2;
					try
					{
						num2 = int.Parse(text);
					}
					catch
					{
						num2 = 255;
					}
					num = num2;
				}
				return num;
			}
			set
			{
				if (value < 1 || value > 255)
				{
					throw new ArgumentOutOfRangeException();
				}
				base.SetFieldAttributeValue("MaxLength", Convert.ToString(value));
			}
		}

		// Token: 0x0600CB92 RID: 52114 RVA: 0x005183F8 File Offset: 0x005165F8
		internal override int Compare(string lhs, string rhs, params object[] argsRest)
		{
			CultureInfo collationCultureInfo = base.Fields.Web.RegionalSettings.CollationCultureInfo;
			return string.Compare(lhs, rhs, true, collationCultureInfo);
		}

		// Token: 0x0600CB93 RID: 52115 RVA: 0x00518424 File Offset: 0x00516624
		internal override bool IsOperationSupported(SPDataCompOp op)
		{
			return op == SPDataCompOp.Eq || op == SPDataCompOp.Neq || op == SPDataCompOp.Gt || op == SPDataCompOp.Lt || op == SPDataCompOp.Geq || op == SPDataCompOp.Leq || op == SPDataCompOp.BeginsWith || op == SPDataCompOp.Contains || op == SPDataCompOp.IsNull || op == SPDataCompOp.IsNotNull;
		}

		// Token: 0x0600CB94 RID: 52116 RVA: 0x0051845C File Offset: 0x0051665C
		internal override void CheckRequiredValue(string value)
		{
			if (!string.IsNullOrEmpty(value))
			{
				value = value.Trim();
			}
			base.CheckRequiredValue(value);
		}

		// Token: 0x0600CB95 RID: 52117 RVA: 0x00518475 File Offset: 0x00516675
		public override Dictionary<string, object> GetJsonClientFormFieldSchema(SPControlMode mode)
		{
			if (this.m_fieldSchema == null)
			{
				this.m_fieldSchema = base.GetJsonClientFormFieldSchema(mode);
				this.m_fieldSchema["MaxLength"] = this.MaxLength;
			}
			return this.m_fieldSchema;
		}

		// Token: 0x17003D7B RID: 15739
		// (get) Token: 0x0600CB96 RID: 52118 RVA: 0x005184B0 File Offset: 0x005166B0
		// (set) Token: 0x0600CB97 RID: 52119 RVA: 0x005184F0 File Offset: 0x005166F0
		public override string JSLink
		{
			get
			{
				string jslink = base.JSLink;
				if (!string.IsNullOrEmpty(jslink))
				{
					return jslink;
				}
				if (base.GetType() == typeof(SPFieldText))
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

		// Token: 0x04008313 RID: 33555
		private Dictionary<string, object> m_fieldSchema;
	}
}
