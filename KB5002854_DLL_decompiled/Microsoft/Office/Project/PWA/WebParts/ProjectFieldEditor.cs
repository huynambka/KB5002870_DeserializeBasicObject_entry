using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.PWA.WebParts;

public class ProjectFieldEditor : EditorPart
{
	protected ListBox cboFields;

	private ITemplate _template;

	private HiddenField hdnSelection;

	private IProjectContextProvider contextProvider;

	protected PJContext PJContext => contextProvider.GetContextInstance();

	internal ProjectFieldEditor(IProjectContextProvider ctxProvider, ITemplate template)
	{
		ID = "CFEditor";
		Title = PJUtility.GetLocalizedString("PDP_CF_EDITOR_TITLE");
		contextProvider = ctxProvider;
		_template = template;
	}

	protected override void OnInit(EventArgs e)
	{
		Controls.Clear();
		PlaceHolder placeHolder = new PlaceHolder();
		_template.InstantiateIn(placeHolder);
		Controls.Add(placeHolder);
		base.OnInit(e);
		cboFields = (ListBox)FindControl("cboFields");
		hdnSelection = (HiddenField)FindControl("hdnSelection");
	}

	protected override void OnLoad(EventArgs e)
	{
		((Button)FindControl("btnAddRemove")).OnClientClick = string.Format("DisplayPicker('{0}','{1}','{2}'); return false;", cboFields.ClientID, hdnSelection.ClientID, PJUtility.GetLocalizedString("LIBRARY_FIELD_PICKER_DLG_TITLE"));
	}

	public override bool ApplyChanges()
	{
		EnsureChildControls();
		if (base.WebPartToEdit is ProjectFieldPartBase projectFieldPartBase)
		{
			List<Guid> list = new List<Guid>();
			ViewFieldList ds = PJContext.PSI.PWAWebService.ViewGetAllPortfolioFieldsAndTypesTyped2();
			ProjectFieldPartBase.FixViewDataSetForMissingFields(ds);
			string[] array = hdnSelection.Value.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string g in array)
			{
				list.Add(new Guid(g));
			}
			projectFieldPartBase.FieldList = list.ToArray();
			projectFieldPartBase.RebindGrid(forceRefresh: true);
			return true;
		}
		return false;
	}

	public override void SyncChanges()
	{
		EnsureChildControls();
		if (!(base.WebPartToEdit is ProjectFieldPartBase { FieldList: not null } projectFieldPartBase) || PJContext == null)
		{
			return;
		}
		cboFields.Items.Clear();
		ViewFieldList viewFieldList = PJContext.PSI.PWAWebService.ViewGetAllPortfolioFieldsAndTypesTyped2();
		ProjectFieldPartBase.FixViewDataSetForMissingFields(viewFieldList);
		Guid[] fieldList = projectFieldPartBase.FieldList;
		string[] array = new string[fieldList.Length];
		for (int i = 0; i < fieldList.Length; i++)
		{
			ViewField viewField = viewFieldList[fieldList[i]];
			if (viewField != null)
			{
				array[i] = fieldList[i].ToString();
				cboFields.Items.Add(new ListItem(viewField.ConvString, viewField.Uid.ToString()));
			}
		}
		hdnSelection.Value = string.Join(",", array);
	}
}
