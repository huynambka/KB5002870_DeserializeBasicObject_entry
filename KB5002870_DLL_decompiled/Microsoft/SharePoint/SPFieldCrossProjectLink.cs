using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldCrossProjectLink : SPField
{
	public override Type FieldValueType => typeof(bool);

	public override object PreviewValueTyped => false;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl baseFieldControl = new CrossProjectLinkField();
			baseFieldControl.FieldName = base.InternalName;
			return baseFieldControl;
		}
	}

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

	public SPFieldCrossProjectLink(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	internal SPFieldCrossProjectLink(SPFieldCollection fields, int index)
		: base(fields, index)
	{
	}

	public override string GetFieldValueAsText(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		bool data = (bool)value;
		return SPFieldBoolean.GetFieldValueAsText(data);
	}

	internal override int Compare(string lhs, string rhs, params object[] argsRest)
	{
		int num = 0;
		if (string.IsNullOrEmpty(lhs) || string.IsNullOrEmpty(rhs))
		{
			if (!string.IsNullOrEmpty(lhs))
			{
				return 1;
			}
			if (!string.IsNullOrEmpty(rhs))
			{
				return -1;
			}
			return 0;
		}
		bool flag = (bool)GetFieldValue(lhs);
		bool value = (bool)GetFieldValue(rhs);
		return flag.CompareTo(value);
	}

	internal override bool IsOperationSupported(SPDataCompOp op)
	{
		if (op != SPDataCompOp.Eq && op != SPDataCompOp.Neq && op != SPDataCompOp.IsNull)
		{
			return op == SPDataCompOp.IsNotNull;
		}
		return true;
	}
}
