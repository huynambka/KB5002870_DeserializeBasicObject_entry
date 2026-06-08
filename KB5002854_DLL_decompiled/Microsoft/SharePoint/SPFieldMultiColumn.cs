using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public abstract class SPFieldMultiColumn : SPField
{
	public override Type FieldValueType => typeof(SPFieldMultiColumnValue);

	public override object PreviewValueTyped
	{
		get
		{
			SPFieldMultiColumnValue sPFieldMultiColumnValue = new SPFieldMultiColumnValue();
			sPFieldMultiColumnValue.Add(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("FieldPreviewValue"), new object[1] { base.Title }));
			return sPFieldMultiColumnValue;
		}
	}

	internal override bool IsMultiValued => true;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedConstructor)]
	protected SPFieldMultiColumn(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedConstructor)]
	protected SPFieldMultiColumn(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	public override object GetFieldValue(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}
		return new SPFieldMultiColumnValue(value);
	}

	public override string GetFieldValueAsText(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		SPFieldMultiColumnValue sPFieldMultiColumnValue;
		if (value is SPFieldMultiColumnValue)
		{
			sPFieldMultiColumnValue = (SPFieldMultiColumnValue)value;
		}
		else
		{
			if (!(value is string))
			{
				throw new ArgumentException();
			}
			sPFieldMultiColumnValue = new SPFieldMultiColumnValue((string)value);
		}
		string value2 = ", ";
		StringBuilder stringBuilder = new StringBuilder(255);
		for (int i = 0; i < sPFieldMultiColumnValue.Count; i++)
		{
			string value3 = sPFieldMultiColumnValue[i];
			if (!string.IsNullOrEmpty(value3))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(value2);
				}
				stringBuilder.Append(value3);
			}
		}
		return stringBuilder.ToString();
	}
}
