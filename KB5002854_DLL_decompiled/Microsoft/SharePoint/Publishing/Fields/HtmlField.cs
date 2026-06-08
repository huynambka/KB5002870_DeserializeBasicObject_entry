using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Infrastructure;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Fields;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class HtmlField : BaseRichFieldType
{
	public override bool WikiLinking => true;

	public override Type FieldValueType => typeof(string);

	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			BaseFieldControl val = (BaseFieldControl)(object)((!((SPFieldMultiLineText)this).RichText) ? ((RichHtmlField)new NoteField()) : new RichHtmlField());
			((FieldMetadata)val).FieldName = ((SPField)this).InternalName;
			return val;
		}
	}

	public HtmlField(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public HtmlField(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	public override object GetFieldValue(string value)
	{
		return value;
	}

	public override string GetFieldValueAsHtml(object value)
	{
		string text = value as string;
		if (!string.IsNullOrEmpty(text))
		{
			bool canCacheResults = true;
			if (((SPField)this).ParentList != null)
			{
				SPWeb parentWeb = ((SPField)this).ParentList.ParentWeb;
				return ((SPFieldMultiLineText)this).GetFieldValueAsHtml((object)HtmlEditorInternal.ConvertStorageFormatToViewFormat(text, out canCacheResults, parentWeb));
			}
			return ((SPFieldMultiLineText)this).GetFieldValueAsHtml((object)HtmlEditorInternal.ConvertStorageFormatToViewFormat(text, out canCacheResults));
		}
		return ((SPFieldMultiLineText)this).GetFieldValueAsHtml(value);
	}

	public override string GetFieldValueAsText(object value)
	{
		return Microsoft.Office.Server.Infrastructure.SafeHtmlWrapper.StripHtmlToPlainText(((SPField)this).GetFieldValueAsHtml(value));
	}
}
