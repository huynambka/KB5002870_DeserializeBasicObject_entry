using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ProjectCustomFieldsPart : ProjectFieldPartBase, IWebEditable
{
	private Guid[] eptCustomFieldsList;

	protected override string TemplateId => typeof(ProjectFieldPart).Name;

	[Personalizable(PersonalizationScope.Shared)]
	[TypeConverter(typeof(ProjectFieldPartConverter))]
	[WebBrowsable(false)]
	public override Guid[] FieldList
	{
		get
		{
			if (eptCustomFieldsList == null)
			{
				if (PjContext == null)
				{
					return new Guid[0];
				}
				SetFieldListToAllEPTCustomFields();
			}
			return eptCustomFieldsList;
		}
		set
		{
		}
	}

	public override object WebBrowsableObject => this;

	public void SetFieldListToAllEPTCustomFields()
	{
		CustomFieldDataSet customFieldDataSet = GetCustomFieldDataSet();
		if (customFieldDataSet == null || customFieldDataSet.CustomFields == null || customFieldDataSet.CustomFields.Rows == null)
		{
			FieldList = new Guid[0];
			return;
		}
		List<Guid> list = new List<Guid>();
		IOrderedEnumerable<CustomFieldDataSet.CustomFieldsRow> orderedEnumerable = from row in customFieldDataSet.CustomFields.Rows.OfType<CustomFieldDataSet.CustomFieldsRow>()
			orderby row.MD_PROP_NAME
			select row;
		foreach (CustomFieldDataSet.CustomFieldsRow item in orderedEnumerable)
		{
			if (!IsWorkflowControled(item) && !IsOOBCustomField(item))
			{
				list.Add(item.MD_PROP_UID);
			}
		}
		eptCustomFieldsList = list.ToArray();
	}

	private CustomFieldDataSet GetCustomFieldDataSet()
	{
		Guid guid = PDPFeature.ReadQueryStringParam(((Control)(object)this).Page, "ProjUid");
		if (guid == Guid.Empty)
		{
			return PjContext.PSI.CustomFieldsWebService.ReadCustomFields("", autoCheckOut: false);
		}
		return PjContext.PSI.PWAWebService.ReadCustomFieldsForPDP(guid);
	}

	private static bool IsWorkflowControled(CustomFieldDataSet.CustomFieldsRow row)
	{
		return row.MD_PROP_IS_WORKFLOW_CONTROLLED;
	}

	private static bool IsOOBCustomField(CustomFieldDataSet.CustomFieldsRow row)
	{
		if (Workflow.SampleWorkflow.CustomFields.ComplianceProjectUid == row.MD_PROP_UID)
		{
			return true;
		}
		return false;
	}

	public override EditorPartCollection CreateEditorParts()
	{
		List<EditorPart> editorParts = new List<EditorPart>();
		return new EditorPartCollection(editorParts);
	}
}
