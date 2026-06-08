using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AddFieldToContentTypePage : ContentTypePageBase
{
	public const string Prefix = "-";

	protected Repeater AvailableTemplates;

	protected GroupedItemPicker Picker;

	protected RadioButton RadPushDownYes;

	protected InputFormSection PushDownSection;

	protected override void OnLoad(EventArgs e)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected O, but got Unknown
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Expected O, but got Unknown
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		string text = SPResource.GetString("AllColumnsGroup", new object[0]);
		base.Version = base.ContentType.Version;
		SPFieldCollection availableFields = ((UnsecuredLayoutsPageBase)this).Web.AvailableFields;
		SPContentTypeId id = base.ContentType.Id;
		bool isFile = ((SPContentTypeId)(ref id)).IsFile;
		StringBuilder stringBuilder = new StringBuilder(255);
		string text2 = SPResource.GetString("ListColumnsGroup", new object[0]);
		SPFieldCollection fields;
		if (base.CurrentList != null)
		{
			fields = base.CurrentList.Fields;
			foreach (SPField item in (SPBaseCollection)fields)
			{
				SPField val = item;
				if (!ContentTypePageUtil.CanBeAdded(val))
				{
					continue;
				}
				bool flag = false;
				foreach (SPField item2 in (SPBaseCollection)base.ContentType.Fields)
				{
					SPField val2 = item2;
					if (val2.InternalName == val.InternalName)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					string text3 = "-" + val.InternalName;
					Picker.AddItem(text3, val.Title, ContentTypePageUtil.GetPickerAllGroupDescription(val, text2), text2);
					Picker.AddItem(text3, val.Title, ContentTypePageUtil.GetPickerAllGroupDescription(val, text2), text);
					if (isFile && (int)val.Type == 0 && !val.FieldTypeDefinition.AllowBaseTypeRendering)
					{
						stringBuilder.Append("g_WarningForDocLib['");
						stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(val.Id.ToString()));
						stringBuilder.Append("']=1;\n");
					}
				}
			}
		}
		else
		{
			fields = base.ContentType.Fields;
		}
		foreach (SPField item3 in (SPBaseCollection)availableFields)
		{
			SPField val3 = item3;
			if (!ContentTypePageUtil.CanBeAdded(val3))
			{
				continue;
			}
			bool flag2 = false;
			foreach (SPField item4 in (SPBaseCollection)fields)
			{
				SPField val4 = item4;
				if (val4.Id == val3.Id)
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				string text4 = val3.Id.ToString();
				Picker.AddItem(text4, val3.Title, ContentTypePageUtil.GetPickerAllGroupDescription(val3), val3.Group);
				Picker.AddItem(text4, val3.Title, ContentTypePageUtil.GetPickerAllGroupDescription(val3), text);
				if (isFile && (int)val3.Type == 0 && !val3.FieldTypeDefinition.AllowBaseTypeRendering)
				{
					stringBuilder.Append("g_WarningForDocLib['");
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(val3.Id.ToString()));
					stringBuilder.Append("']=1;\n");
				}
			}
		}
		if (stringBuilder.Length > 0)
		{
			string text5 = stringBuilder.ToString();
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, typeof(AddFieldToContentTypePage), "fieldWarningArray_js", text5);
		}
		Picker.Comparer = new ChoiceComparerWithDefaultGroup((base.CurrentList != null) ? text2 : text, allowDuplicates: true);
		if (base.CurrentList != null)
		{
			((Control)(object)PushDownSection).Visible = false;
		}
	}

	protected void Update(object o, EventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		if (base.ContentType.Version != base.Version)
		{
			ContentTypePageUtil.RedirectOnSaveConflict();
		}
		if (base.CurrentList != null)
		{
			UpdateList();
		}
		else
		{
			UpdateWeb();
		}
	}

	protected void UpdateList()
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected O, but got Unknown
		bool flag = true;
		foreach (string selectedId in Picker.SelectedIds)
		{
			SPField val;
			if (selectedId.StartsWith("-"))
			{
				string text2 = selectedId.Substring("-".Length);
				val = base.CurrentList.Fields.GetFieldByInternalName(text2);
				flag = true;
			}
			else
			{
				Guid guid = new Guid(selectedId);
				val = ((UnsecuredLayoutsPageBase)this).Web.AvailableFields[guid];
				bool? allowDeletion = val.AllowDeletion;
				try
				{
					val.AllowDeletion = true;
				}
				catch
				{
				}
				AddFieldToList(val);
				if (val.AllowDeletion != allowDeletion)
				{
					val.AllowDeletion = allowDeletion;
				}
				flag = false;
			}
			SPFieldLink val2 = new SPFieldLink(val);
			val2.AllowDeletion = true;
			base.ContentType.FieldLinks.Add(val2);
			SPFieldCollection spFields = (flag ? base.CurrentList.Fields : ((UnsecuredLayoutsPageBase)this).Web.AvailableFields);
			SPFieldLookup val3 = (SPFieldLookup)(object)((val is SPFieldLookup) ? val : null);
			if (val3 != null && !val3.IsDependentLookup)
			{
				AddDepLookupColumns(val3, spFields, flag);
			}
		}
		base.ContentType.Update();
		SPUtility.Redirect("ManageContentType.aspx?" + base.UrlFragment, (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	protected void UpdateWeb()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		//IL_00eb: Expected O, but got Unknown
		foreach (string selectedId in Picker.SelectedIds)
		{
			Guid guid = new Guid(selectedId);
			if (!FieldLinkExistsInCT(guid))
			{
				SPFieldLink val = new SPFieldLink(((UnsecuredLayoutsPageBase)this).Web.AvailableFields[guid]);
				val.AllowDeletion = true;
				base.ContentType.FieldLinks.Add(val);
			}
			SPField fieldById = ((UnsecuredLayoutsPageBase)this).Web.AvailableFields.GetFieldById(guid, false);
			SPFieldLookup val2 = (SPFieldLookup)(object)((fieldById is SPFieldLookup) ? fieldById : null);
			if (val2 != null && !val2.IsDependentLookup)
			{
				AddDepLookupColumns(val2, ((UnsecuredLayoutsPageBase)this).Web.AvailableFields, addedToList: true);
			}
		}
		SPLongOperation val3 = null;
		bool flag = RadPushDownYes.Checked;
		if (!flag)
		{
			base.ContentType.Update(flag);
		}
		else
		{
			SPLongOperation val4 = new SPLongOperation((Page)(object)this);
			val3 = val4;
			SPLongOperation val5 = val4;
			try
			{
				val3.Begin();
				base.ContentType.Update(flag);
				val3.End("ManageContentType.aspx?" + base.UrlFragment, (SPRedirectFlags)5, ((Control)(object)this).Context, string.Empty);
			}
			finally
			{
				((IDisposable)val5)?.Dispose();
			}
		}
		if (val3 == null)
		{
			SPUtility.Redirect("ManageContentType.aspx?" + base.UrlFragment, (SPRedirectFlags)5, ((Control)(object)this).Context);
		}
	}

	private void AddFieldToList(SPField fldSrc)
	{
		if (fldSrc != null)
		{
			SPFieldCalculated val = (SPFieldCalculated)(object)((fldSrc is SPFieldCalculated) ? fldSrc : null);
			string text;
			if (val == null)
			{
				text = base.CurrentList.Fields.AddFieldAsXml(fldSrc.SchemaXml, true, (SPAddFieldOptions)2);
			}
			else
			{
				val.Formula = val.Formula;
				text = base.CurrentList.Fields.AddFieldAsXml(((SPField)val).SchemaXml, true, (SPAddFieldOptions)2);
			}
			fldSrc = base.CurrentList.Fields.GetFieldByInternalName(text);
		}
	}

	private void AddDepLookupColumns(SPFieldLookup spField, SPFieldCollection spFields, bool addedToList)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		if (spField == null || spField.IsDependentLookup || spFields == null)
		{
			return;
		}
		string[] array = spField.GetDependentLookupInternalNames().ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			SPFieldLookup val = (SPFieldLookup)spFields.GetFieldByInternalName(array[i], false);
			if (!addedToList)
			{
				AddFieldToList((SPField)(object)val);
			}
			if (val != null && !FieldLinkExistsInCT(((SPField)val).Id))
			{
				base.ContentType.FieldLinks.Add(new SPFieldLink((SPField)(object)val));
			}
		}
	}

	private bool FieldLinkExistsInCT(Guid id)
	{
		if (id == Guid.Empty)
		{
			return true;
		}
		SPFieldLink val;
		try
		{
			val = base.ContentType.FieldLinks[id];
		}
		catch (ArgumentException)
		{
			val = null;
		}
		if (val == null)
		{
			return false;
		}
		return true;
	}
}
