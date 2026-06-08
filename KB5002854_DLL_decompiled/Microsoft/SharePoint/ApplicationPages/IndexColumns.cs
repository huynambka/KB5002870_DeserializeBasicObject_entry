using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class IndexColumns : LayoutsPageBase
{
	protected Label IndexColumnMessage;

	protected Button BtnSave;

	protected SPWeb m_web;

	protected SPList m_list;

	protected SPFieldCollection m_flds;

	protected string m_sourceUrl;

	protected ArrayList spOrderedFields;

	protected string strFirstCheckboxId;

	protected static string strValidation = "CollectionValidation";

	protected override void OnLoad(EventArgs e)
	{
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		m_web = SPControl.GetContextWeb(((Control)(object)this).Context);
		Guid? value = SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "List");
		if (value.HasValue)
		{
			m_list = m_web.Lists[value.Value];
			((SPSecurableObject)m_list).CheckPermissions((SPBasePermissions)2048);
			m_flds = m_list.Fields;
			m_sourceUrl = "ListEdit.aspx?List=" + m_list.ID.ToString("B").ToUpper();
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)m_list;
		}
		else
		{
			m_flds = m_web.Fields;
			m_sourceUrl = "settings.aspx";
		}
		spOrderedFields = UnsecuredLayoutsPageBase.SortFields(m_flds, m_web.Locale);
		for (int i = 0; i < spOrderedFields.Count; i++)
		{
			if (IsFieldIndexable((SPField)spOrderedFields[i]))
			{
				strFirstCheckboxId = "chk" + ((SPField)spOrderedFields[i]).InternalName;
				break;
			}
		}
		if (!((Page)this).IsPostBack)
		{
			RenderNonPostBack();
		}
	}

	private void RenderNonPostBack()
	{
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, strValidation, GetFieldCollectValidationCookie());
	}

	protected bool IsFieldIndexable(SPField fld)
	{
		return IsFieldIndexable(fld, ignoreMvlCheck: false);
	}

	internal static bool IsFieldIndexable(SPField fld, bool ignoreMvlCheck)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Invalid comparison between Unknown and I4
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Invalid comparison between Unknown and I4
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Invalid comparison between Unknown and I4
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Invalid comparison between Unknown and I4
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Invalid comparison between Unknown and I4
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Invalid comparison between Unknown and I4
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Invalid comparison between Unknown and I4
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Invalid comparison between Unknown and I4
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		bool result = false;
		if (fld.Hidden || !fld.Filterable || (fld.ParentList != null && string.IsNullOrEmpty(fld.ColName)))
		{
			result = false;
		}
		else
		{
			SPFieldType val = fld.Type;
			if ((int)val == 0)
			{
				try
				{
					SPFieldTypeDefinition fieldTypeDefinition = fld.FieldTypeDefinition;
					val = (SPFieldType)Enum.Parse(typeof(SPFieldType), fieldTypeDefinition.BaseRenderingTypeName);
				}
				catch (ArgumentException)
				{
				}
			}
			if ((int)val == 1 || (int)val == 2 || (int)val == 4 || (int)val == 8 || (int)val == 9 || (int)val == 10 || (int)val == 6 || (int)val == 14 || (ignoreMvlCheck && (int)val == 15))
			{
				result = true;
			}
			else if ((int)val == 7)
			{
				SPFieldLookup val2 = (SPFieldLookup)fld;
				if ((!ignoreMvlCheck && ((SPField)val2).GetFieldBoolValue("Mult")) || val2.CountRelated)
				{
					result = false;
				}
				else
				{
					switch (val2.LookupList)
					{
					case "Lists":
					case "Docs":
					case "WebParts":
					case "ComMd":
					case "Webs":
					case "Workflow":
					case "WFTemp":
					case "Solutions":
						result = false;
						break;
					default:
						result = true;
						break;
					}
				}
			}
			else if ((int)val == 20)
			{
				result = ((ignoreMvlCheck || !fld.GetFieldBoolValue("Mult")) ? true : false);
			}
		}
		return result;
	}

	private string GetFieldCollectValidationCookie()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		if (m_list != null)
		{
			return m_list.Version.ToString();
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPField item in (SPBaseCollection)m_flds)
		{
			SPField val = item;
			stringBuilder.Append(val.Id.ToString("N"));
		}
		return ((SPBaseCollection)m_flds).Count.ToString(CultureInfo.InvariantCulture) + "-" + stringBuilder.ToString().GetHashCode().ToString(CultureInfo.InvariantCulture);
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, strValidation, (SPRequestParameterSource)1);
		if (string.Equals(GetFieldCollectValidationCookie(), value))
		{
			string[] values = ((Control)(object)this).Page.Request.Form.GetValues("IndexedColumns");
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
			int num = SPFieldIndexCollection.Capacity;
			int num2 = 0;
			if (values != null)
			{
				for (int i = 0; i < values.Length; i++)
				{
					dictionary.Add(values[i], value: true);
				}
				if (m_list != null)
				{
					if (values.Length > SPFieldIndexCollection.Capacity)
					{
						throw new SPException(SPResource.GetString("TooManyIndexedFields", new object[1] { SPFieldIndexCollection.Capacity }));
					}
					num = SPFieldIndexCollection.Capacity - values.Length;
				}
			}
			if (m_list != null)
			{
				for (int j = 0; j < ((SPBaseCollection)m_flds).Count; j++)
				{
					SPField val = m_flds[j];
					if (!dictionary.ContainsKey(val.InternalName) && val.Indexed)
					{
						SPFieldLookup val2 = (SPFieldLookup)(object)((val is SPFieldLookup) ? val : null);
						if ((val.EnforceUniqueValues || (val2 != null && (int)val2.RelationshipDeleteBehavior != 0)) && ++num2 > num)
						{
							throw new SPException(SPResource.GetString("TooManyIndexedFields", new object[1] { SPFieldIndexCollection.Capacity }));
						}
					}
				}
			}
			SPLongOperation val3 = new SPLongOperation((Page)(object)this);
			try
			{
				val3.Begin();
				for (int k = 0; k < ((SPBaseCollection)m_flds).Count; k++)
				{
					SPField val4 = m_flds[k];
					if (!dictionary.ContainsKey(val4.InternalName) && val4.Indexed)
					{
						SPFieldLookup val5 = (SPFieldLookup)(object)((val4 is SPFieldLookup) ? val4 : null);
						if (val4.EnforceUniqueValues && (val5 == null || (int)val5.RelationshipDeleteBehavior == 0))
						{
							val4.Indexed = false;
							val4.Update();
						}
					}
				}
				for (int l = 0; l < ((SPBaseCollection)m_flds).Count; l++)
				{
					SPField val6 = m_flds[l];
					if (dictionary.ContainsKey(val6.InternalName) && !val6.Indexed)
					{
						val6.Indexed = true;
						val6.Update();
					}
				}
				val3.End(m_sourceUrl, (SPRedirectFlags)21, ((Control)(object)this).Context, (string)null);
				return;
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		string text = "<table border=\"0\" cellspacing=\"0\" cellpadding=\"0\"><tr><td>";
		text = text + "<IMG src=\"/" + SPUtility.ContextLayoutsFolder + "/images/warn_lg.gif\"></td><td>&nbsp;</td>";
		text += "<TD class=\"ms-error\" id=ErrorMessage>";
		string text2 = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPResource.GetString("IndxColStaleData", new object[1] { "\n" }));
		string text3 = "</TD></tr></table>";
		IndexColumnMessage.Text = text + text2 + text3;
		RenderNonPostBack();
	}
}
