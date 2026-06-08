using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001408 RID: 5128
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPFieldWorkflowStatus : SPFieldChoice
	{
		// Token: 0x0600CD71 RID: 52593 RVA: 0x005210EF File Offset: 0x0051F2EF
		internal SPFieldWorkflowStatus(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0600CD72 RID: 52594 RVA: 0x005210F9 File Offset: 0x0051F2F9
		public SPFieldWorkflowStatus(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0600CD73 RID: 52595 RVA: 0x00521104 File Offset: 0x0051F304
		internal SPFieldWorkflowStatus(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x0600CD74 RID: 52596 RVA: 0x0052110E File Offset: 0x0051F30E
		public void Init(string strUrl, string strShowField)
		{
			if (strUrl != null)
			{
				base.SetFieldAttributeValue("WorkflowStatusURL", strUrl);
			}
			if (strShowField != null)
			{
				base.SetFieldAttributeValue("ShowField", strShowField);
			}
			base.ReadOnlyField = true;
		}

		// Token: 0x0600CD75 RID: 52597 RVA: 0x00521137 File Offset: 0x0051F337
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override void AnnotateField(XmlNode fieldRefNode)
		{
			base.AnnotateField(fieldRefNode);
			SPField.AddAttributeNode(fieldRefNode, "Encoded", "TRUE");
		}

		// Token: 0x0600CD76 RID: 52598 RVA: 0x00521150 File Offset: 0x0051F350
		public override string RenderFieldValueAsJson(object value)
		{
			if (value == null)
			{
				return base.JSonString(string.Empty);
			}
			return base.JSonString(this.GetFieldAsHtml(value));
		}

		// Token: 0x17003E42 RID: 15938
		// (get) Token: 0x0600CD77 RID: 52599 RVA: 0x0052116E File Offset: 0x0051F36E
		public override Type FieldValueType
		{
			get
			{
				return typeof(int);
			}
		}

		// Token: 0x0600CD78 RID: 52600 RVA: 0x0052117C File Offset: 0x0051F37C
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

		// Token: 0x0600CD79 RID: 52601 RVA: 0x005211C0 File Offset: 0x0051F3C0
		public override string GetFieldValueAsText(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			int num;
			if (value is string)
			{
				num = (int)this.GetFieldValue((string)value);
			}
			else
			{
				num = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			}
			if (num >= 0 && num < base.Choices.Count)
			{
				return base.Choices[num];
			}
			return string.Empty;
		}

		// Token: 0x0600CD7A RID: 52602 RVA: 0x00521224 File Offset: 0x0051F424
		public string GetFieldAsHtml(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			SPList parentList = base.ParentList;
			return this.GetFieldAsHtml(value, parentList);
		}

		// Token: 0x0600CD7B RID: 52603 RVA: 0x0052124C File Offset: 0x0051F44C
		internal string GetFieldAsHtml(object value, SPList curList)
		{
			if (value == null)
			{
				return string.Empty;
			}
			SPContext spcontext = SPContext.Current;
			if (spcontext == null)
			{
				return string.Empty;
			}
			string text = value as string;
			string text2 = string.Empty;
			if (text == null)
			{
				return string.Empty;
			}
			int num = SPUtility.StsBinaryCompareIndexOf(text, ";#");
			if (num > 0)
			{
				text2 = text.Substring(num + 2);
				text = text.Substring(0, num);
			}
			int num2 = Convert.ToInt32(text, CultureInfo.InvariantCulture);
			if (num2 >= 0 && num2 < base.Choices.Count)
			{
				StringBuilder stringBuilder = new StringBuilder(1000);
				stringBuilder.Append("<a href=\"");
				if (this.encodedWebUrl == null)
				{
					this.encodedWebUrl = SPHttpUtility.UrlPathEncode(base.Fields.Web.Url, true);
				}
				stringBuilder.Append(this.encodedWebUrl);
				string fieldAttributeValue = base.GetFieldAttributeValue("WorkflowStatusURL");
				if (!string.IsNullOrEmpty(fieldAttributeValue))
				{
					stringBuilder.Append("/" + fieldAttributeValue);
				}
				else
				{
					stringBuilder.Append("/" + SPUtility.GetLayoutsFolder(spcontext.Web) + "/WrkStat.aspx");
				}
				stringBuilder.Append("?List=");
				if (curList != null)
				{
					stringBuilder.Append(curList.ID);
				}
				stringBuilder.Append("&WorkflowInstanceID=");
				stringBuilder.Append(text2);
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

		// Token: 0x17003E43 RID: 15939
		// (get) Token: 0x0600CD7C RID: 52604 RVA: 0x00521418 File Offset: 0x0051F618
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		public override SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return new SPMobileWorkflowStatusField();
			}
		}

		// Token: 0x040083AA RID: 33706
		private string encodedWebUrl;
	}
}
