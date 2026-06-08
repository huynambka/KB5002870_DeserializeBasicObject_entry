using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldText", ServerTypeId = "{47CBA3A7-3327-4fa1-AC10-73A7A182FE05}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldText : SPField
{
	private Dictionary<string, object> m_fieldSchema;

	public override Type FieldValueType => typeof(string);

	public override object PreviewValueTyped => string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentCulture, "FieldPreviewValue"), new object[1] { base.Title });

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl baseFieldControl = (base.HasExternalDataSource ? new TextField() : (GetFieldBoolValue("ShowAddressBookButton", 9) ? new AttendeeField() : (GetFieldBoolValue("Json", 43) ? new JsonField() : ((string.IsNullOrEmpty(GetFieldAttributeValue("ID", 1)) || !(base.Id == SPBuiltInFieldId.ContentType) || !(GetFieldAttributeValue("Type") == "Choice")) ? ((BaseFieldControl)new TextField()) : ((BaseFieldControl)new DropDownChoiceField())))));
			baseFieldControl.FieldName = base.InternalName;
			return baseFieldControl;
		}
	}

	public int DifferencingLimit
	{
		get
		{
			string fieldAttributeValue = GetFieldAttributeValue("DifferencingLimit");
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
			SetFieldAttributeValue("DifferencingLimit", Convert.ToString(value, CultureInfo.InvariantCulture));
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl => new Microsoft.SharePoint.MobileControls.SPMobileTextField();

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl => new Microsoft.SharePoint.Mobile.WebControls.SPMobileTextField();

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxValue, Value = 255)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 1)]
	[ClientCallable]
	public int MaxLength
	{
		get
		{
			int result = 255;
			string text = null;
			if (!base.HasExternalDataSource)
			{
				text = GetFieldAttributeValue("MaxLength");
			}
			if (!string.IsNullOrEmpty(text))
			{
				int num;
				try
				{
					num = int.Parse(text);
				}
				catch
				{
					num = 255;
				}
				result = num;
			}
			return result;
		}
		set
		{
			if (value < 1 || value > 255)
			{
				throw new ArgumentOutOfRangeException();
			}
			SetFieldAttributeValue("MaxLength", Convert.ToString(value));
		}
	}

	public override string JSLink
	{
		get
		{
			string jSLink = base.JSLink;
			if (!string.IsNullOrEmpty(jSLink))
			{
				return jSLink;
			}
			if (GetType() == typeof(SPFieldText))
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

	public SPFieldText(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public SPFieldText(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	internal SPFieldText(SPFieldCollection fields, int index)
		: base(fields, index)
	{
	}

	internal SPFieldText(SPFieldCollection fields, int index, string typeName)
		: base(fields, index, typeName)
	{
	}

	internal override int Compare(string lhs, string rhs, params object[] argsRest)
	{
		CultureInfo collationCultureInfo = base.Fields.Web.RegionalSettings.CollationCultureInfo;
		return string.Compare(lhs, rhs, ignoreCase: true, collationCultureInfo);
	}

	internal override bool IsOperationSupported(SPDataCompOp op)
	{
		if (op != SPDataCompOp.Eq && op != SPDataCompOp.Neq && op != SPDataCompOp.Gt && op != SPDataCompOp.Lt && op != SPDataCompOp.Geq && op != SPDataCompOp.Leq && op != SPDataCompOp.BeginsWith && op != SPDataCompOp.Contains && op != SPDataCompOp.IsNull)
		{
			return op == SPDataCompOp.IsNotNull;
		}
		return true;
	}

	internal override void CheckRequiredValue(string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			value = value.Trim();
		}
		base.CheckRequiredValue(value);
	}

	public override Dictionary<string, object> GetJsonClientFormFieldSchema(SPControlMode mode)
	{
		if (m_fieldSchema == null)
		{
			m_fieldSchema = base.GetJsonClientFormFieldSchema(mode);
			m_fieldSchema["MaxLength"] = MaxLength;
		}
		return m_fieldSchema;
	}
}
