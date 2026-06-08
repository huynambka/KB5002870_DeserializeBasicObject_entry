using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class IndexedColumnsSettingsPage : LayoutsPageBase
{
	protected Button BtnOk;

	protected PlaceHolder indexedColumnsPlaceholder;

	protected Label usedIndexes;

	protected HyperLink NewIndex;

	protected SPWeb m_web;

	protected SPList m_list;

	protected List<HyperLink> m_indexes;

	protected PlaceHolder NewIndexPlaceholder;

	protected static string strValidation = "CollectionValidation";

	private bool? m_bDisableManageGradualIndexes;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)2048;

	protected List<HyperLink> Indexes
	{
		get
		{
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Expected O, but got Unknown
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Expected O, but got Unknown
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Expected O, but got Unknown
			if (m_indexes == null)
			{
				if (!IsManageGradualIndexesDisabled)
				{
					SortedList<string, string> sortedList = new SortedList<string, string>(((SPBaseCollection)m_list.FieldIndexes).Count, StringComparer.CurrentCultureIgnoreCase);
					foreach (SPFieldIndex item in (SPBaseCollection)m_list.FieldIndexes)
					{
						SPFieldIndex val = item;
						try
						{
							string indexTitle = GetIndexTitle(val);
							string editUrl = GetEditUrl(val.Id.ToString());
							sortedList.Add(indexTitle, editUrl);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(36214231u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Fields, (ULSTraceLevel)20, "Exception reading field index {0}: {1}", new object[2] { val.Id, ex });
						}
					}
					m_indexes = new List<HyperLink>();
					foreach (KeyValuePair<string, string> item2 in sortedList)
					{
						HyperLink hyperLink = new HyperLink();
						hyperLink.Text = SPHttpUtility.HtmlEncode(item2.Key);
						hyperLink.NavigateUrl = item2.Value;
						m_indexes.Add(hyperLink);
					}
				}
				else
				{
					Dictionary<string, Guid> dictionary = new Dictionary<string, Guid>();
					HashSet<string> hashSet = new HashSet<string>();
					foreach (SPField item3 in (SPBaseCollection)m_list.Fields)
					{
						SPField val2 = item3;
						if (val2.Indexed)
						{
							dictionary.Add(GetFieldTitle(val2), val2.Id);
							if (val2.AutoIndexed)
							{
								hashSet.Add(GetFieldTitle(val2));
							}
						}
					}
					foreach (SPFieldIndex item4 in (SPBaseCollection)m_list.FieldIndexes)
					{
						SPFieldIndex val3 = item4;
						try
						{
							string key = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2} {1}{3}", GetFieldTitle(m_list.Fields[val3.GetField(0)]), CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? "\u200f" : "", CultureInfo.CurrentUICulture.TextInfo.ListSeparator, GetFieldTitle(m_list.Fields[val3.GetField(1)]));
							dictionary.Add(key, val3.Id);
						}
						catch
						{
						}
					}
					string[] array = new string[dictionary.Keys.Count];
					dictionary.Keys.CopyTo(array, 0);
					Array.Sort(array);
					m_indexes = new List<HyperLink>();
					for (int i = 0; i < array.Length; i++)
					{
						HyperLink hyperLink2 = new HyperLink();
						hyperLink2.Text = SPHttpUtility.HtmlEncode(array[i]);
						if (hashSet.Contains(array[i]))
						{
							hyperLink2.Text = SPHttpUtility.HtmlEncode(array[i] + " (" + (string)((TemplateControl)this).GetGlobalResourceObject("wss", "IndexedColumns_ManagedIndex") + ")");
						}
						string editUrl2 = GetEditUrl(dictionary[array[i]].ToString());
						if (!string.IsNullOrEmpty(editUrl2))
						{
							hyperLink2.NavigateUrl = editUrl2;
							m_indexes.Add(hyperLink2);
						}
					}
				}
			}
			return m_indexes;
		}
	}

	protected bool IsManageGradualIndexesDisabled
	{
		get
		{
			if (!m_bDisableManageGradualIndexes.HasValue)
			{
				bool flag = SPKillSwitch.IsActivated(SPField.s_guidGradualIndex, "11/1/2017", "SNAP_GradualIndex");
				if (!flag)
				{
					flag = SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ManageGradualSPFieldIndexesUX);
				}
				m_bDisableManageGradualIndexes = flag;
			}
			return m_bDisableManageGradualIndexes.Value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		m_web = SPControl.GetContextWeb(((Control)(object)this).Context);
		Guid? value = SPRequestParameterUtility.GetValue<Guid?>(((Page)this).Request, "List");
		if (value.HasValue)
		{
			m_list = m_web.Lists[value.Value];
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)m_list;
		}
		else
		{
			SPUtility.TransferToErrorPage((string)((TemplateControl)this).GetGlobalResourceObject("wss", "IndexedColumns_ErrorInvalidParameter"));
		}
		if (!((Page)this).IsPostBack)
		{
			NewIndex.NavigateUrl = GetEditUrl(null);
			usedIndexes.Text = string.Format((string)((TemplateControl)this).GetGlobalResourceObject("wss", "IndexedColumns_IndexSectionTitle"), Indexes.Count, SPFieldIndexCollection.Capacity);
			if (Indexes.Count >= SPFieldIndexCollection.Capacity)
			{
				NewIndexPlaceholder.Visible = false;
			}
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		if (((Page)this).IsPostBack)
		{
			return;
		}
		foreach (HyperLink index in Indexes)
		{
			Literal literal = new Literal();
			literal.Text = "<li>";
			indexedColumnsPlaceholder.Controls.Add(literal);
			indexedColumnsPlaceholder.Controls.Add(index);
		}
	}

	internal static string GetFieldTitle(SPField field)
	{
		if (field.Id == SPBuiltInFieldId.ContentTypeId)
		{
			return SPUtility.GetLocalizedString("$Resources:Content_Type;", "core", SPContext.Current.Web.Language);
		}
		return field.Title;
	}

	internal string GetIndexTitle(SPFieldIndex idx)
	{
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Invalid comparison between Unknown and I4
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Invalid comparison between Unknown and I4
		string empty = string.Empty;
		if (idx.FieldCount > 1)
		{
			empty = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2} {1}{3}", GetFieldTitle(m_list.Fields[idx.GetField(0)]), CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? "\u200f" : "", CultureInfo.CurrentUICulture.TextInfo.ListSeparator, GetFieldTitle(m_list.Fields[idx.GetField(1)]));
		}
		else
		{
			SPField val = m_list.Fields[idx.Id];
			empty = GetFieldTitle(val);
			if (val.AutoIndexed)
			{
				if ((int)val.IndexStatus == 2)
				{
					string resourceString = ((UnsecuredLayoutsPageBase)this).GetResourceString("IndexedColumns_AutomaticallyCreated", new object[0]);
					string resourceString2 = ((UnsecuredLayoutsPageBase)this).GetResourceString("IndexedColumns_IndexingInProgress", new object[0]);
					string resourceString3 = ((UnsecuredLayoutsPageBase)this).GetResourceString("IndexedColumns_IndexedColumnTwoConditions", new object[0]);
					empty = string.Format(CultureInfo.InvariantCulture, resourceString3, new object[3] { empty, resourceString, resourceString2 });
				}
				else
				{
					string resourceString4 = ((UnsecuredLayoutsPageBase)this).GetResourceString("IndexedColumns_AutomaticallyCreated", new object[0]);
					string resourceString5 = ((UnsecuredLayoutsPageBase)this).GetResourceString("IndexedColumns_IndexedColumnOneCondition", new object[0]);
					empty = string.Format(CultureInfo.InvariantCulture, resourceString5, new object[2] { empty, resourceString4 });
				}
			}
			else if ((int)val.IndexStatus == 2)
			{
				string resourceString6 = ((UnsecuredLayoutsPageBase)this).GetResourceString("IndexedColumns_IndexingInProgress", new object[0]);
				string resourceString7 = ((UnsecuredLayoutsPageBase)this).GetResourceString("IndexedColumns_IndexedColumnOneCondition", new object[0]);
				empty = string.Format(CultureInfo.InvariantCulture, resourceString7, new object[2] { empty, resourceString6 });
			}
		}
		return empty;
	}

	protected bool IsFieldIndexable(SPField fld)
	{
		return IndexColumns.IsFieldIndexable(fld, ignoreMvlCheck: false);
	}

	protected string GetEditUrl(string strIndexGuid)
	{
		string text = "EditIndex.aspx?List={0}";
		if (!string.IsNullOrEmpty(strIndexGuid))
		{
			text += "&Index={1}";
		}
		string result = default(string);
		if (SPUtility.DetermineRedirectUrl(string.Format(text, m_list.ID, strIndexGuid), (SPRedirectFlags)5, ((Control)(object)this).Context, (string)null, ref result))
		{
			return result;
		}
		return null;
	}
}
