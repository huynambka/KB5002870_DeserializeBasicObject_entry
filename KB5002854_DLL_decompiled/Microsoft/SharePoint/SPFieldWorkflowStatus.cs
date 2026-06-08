using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldWorkflowStatus : SPFieldChoice
{
	private string encodedWebUrl;

	public override Type FieldValueType => typeof(int);

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override SPMobileBaseFieldControl FieldRenderingMobileControl => new SPMobileWorkflowStatusField();

	internal SPFieldWorkflowStatus(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public SPFieldWorkflowStatus(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	internal SPFieldWorkflowStatus(SPFieldCollection fields, int index)
		: base(fields, index)
	{
	}

	public void Init(string strUrl, string strShowField)
	{
		if (strUrl != null)
		{
			SetFieldAttributeValue("WorkflowStatusURL", strUrl);
		}
		if (strShowField != null)
		{
			SetFieldAttributeValue("ShowField", strShowField);
		}
		base.ReadOnlyField = true;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override void AnnotateField(XmlNode fieldRefNode)
	{
		base.AnnotateField(fieldRefNode);
		SPField.AddAttributeNode(fieldRefNode, "Encoded", "TRUE");
	}

	public override string RenderFieldValueAsJson(object value)
	{
		if (value == null)
		{
			return JSonString(string.Empty);
		}
		return JSonString(GetFieldAsHtml(value));
	}

	public override object GetFieldValue(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return value;
		}
		int num = SPUtility.StsBinaryCompareIndexOf(value, ";#");
		if (num > 0)
		{
			value = value.Substring(0, num);
		}
		return Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	public override string GetFieldValueAsText(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		int num = ((!(value is string)) ? Convert.ToInt32(value, CultureInfo.InvariantCulture) : ((int)GetFieldValue((string)value)));
		if (num >= 0 && num < base.Choices.Count)
		{
			return base.Choices[num];
		}
		return string.Empty;
	}

	public string GetFieldAsHtml(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		SPList parentList = base.ParentList;
		return GetFieldAsHtml(value, parentList);
	}

	internal string GetFieldAsHtml(object value, SPList curList)
	{
		if (value == null)
		{
			return string.Empty;
		}
		SPContext current = SPContext.Current;
		if (current == null)
		{
			return string.Empty;
		}
		string text = value as string;
		string value2 = string.Empty;
		if (text == null)
		{
			return string.Empty;
		}
		int num = SPUtility.StsBinaryCompareIndexOf(text, ";#");
		if (num > 0)
		{
			value2 = text.Substring(num + 2);
			text = text.Substring(0, num);
		}
		int num2 = Convert.ToInt32(text, CultureInfo.InvariantCulture);
		if (num2 >= 0 && num2 < base.Choices.Count)
		{
			StringBuilder stringBuilder = new StringBuilder(1000);
			stringBuilder.Append("<a href=\"");
			if (encodedWebUrl == null)
			{
				encodedWebUrl = SPHttpUtility.UrlPathEncode(base.Fields.Web.Url, allowHashParameter: true);
			}
			stringBuilder.Append(encodedWebUrl);
			string fieldAttributeValue = GetFieldAttributeValue("WorkflowStatusURL");
			if (!string.IsNullOrEmpty(fieldAttributeValue))
			{
				stringBuilder.Append("/" + fieldAttributeValue);
			}
			else
			{
				stringBuilder.Append("/" + SPUtility.GetLayoutsFolder(current.Web) + "/WrkStat.aspx");
			}
			stringBuilder.Append("?List=");
			if (curList != null)
			{
				stringBuilder.Append(curList.ID);
			}
			stringBuilder.Append("&WorkflowInstanceID=");
			stringBuilder.Append(value2);
			stringBuilder.Append("\"><span dir=");
			if (curList != null)
			{
				stringBuilder.Append(curList.Direction);
			}
			stringBuilder.Append(" value=");
			stringBuilder.Append(text);
			stringBuilder.Append(">");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(base.Choices[num2]));
			stringBuilder.Append("</span></a>");
			return stringBuilder.ToString();
		}
		return string.Empty;
	}
}
