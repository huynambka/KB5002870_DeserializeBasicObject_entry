using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Xml;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.JSGrid;

internal class SPGridInitGenerator : IDisposable
{
	private SPView m_view;

	private SPList m_list;

	private SPWeb m_web;

	private HtmlGenericControl m_iframe;

	private SPGridHelper.ViewFieldFilter m_viewFields;

	public string FilterLink { get; set; }

	public HierarchyIntrinsicFields HierarchyFields { get; set; }

	public IEnumerable<KeyValuePair<string, object>> AdditionalInitProperties { get; set; }

	public HtmlGenericControl Control => m_iframe;

	public SPGridInitGenerator(SPList list, SPView view, SPWeb web, bool bSharePointGrid)
	{
		m_list = list;
		m_view = view;
		m_web = web;
		m_viewFields = new SPGridHelper.ViewFieldFilter(m_list, m_view, bSharePointGrid);
		CreateIFrame();
	}

	public void Dispose()
	{
		if (m_iframe != null)
		{
			m_iframe.Dispose();
			m_iframe = null;
		}
	}

	public SPGridInitGenerator(SPList list, SPView view, SPWeb web)
		: this(list, view, web, bSharePointGrid: false)
	{
	}

	internal string GetInstanceName(string qualifer)
	{
		return "WebPart" + qualifer + "_JSGridController";
	}

	internal Dictionary<string, object> GetContentTypes()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (m_list.ContentTypesEnabled)
		{
			foreach (SPContentType contentType in m_list.ContentTypes)
			{
				List<string> list = new List<string>();
				List<string> list2 = new List<string>();
				foreach (SPField field in contentType.Fields)
				{
					string internalName = field.InternalName;
					list.Add(internalName);
					SPFieldLink sPFieldLink = contentType.FieldLinks[internalName];
					if (sPFieldLink != null && !sPFieldLink.ReadOnly && sPFieldLink.Required)
					{
						list2.Add(internalName);
					}
				}
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				dictionary2["Fields"] = list;
				dictionary2["RequiredFields"] = list2;
				dictionary[contentType.Id.ToString()] = dictionary2;
			}
		}
		return dictionary;
	}

	internal Dictionary<string, object> GetInitObject(string qualifier)
	{
		bool flag = !m_view.ReadOnlyView && (m_list.DoesUserHavePermissions(SPBasePermissions.ManageLists) || (m_view.PersonalView && m_list.DoesUserHavePermissions(SPBasePermissions.ManagePersonalViews)));
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("listId", m_list.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture));
		dictionary.Add("viewId", m_view.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture));
		dictionary.Add("iframeId", m_iframe.ClientID);
		dictionary.Add("viewUrl", m_view.Url);
		dictionary.Add("webUrl", m_web.ServerRelativeUrl);
		dictionary.Add("filterLink", FilterLink);
		dictionary.Add("customFieldInfo", GetCustomFieldInfo());
		dictionary.Add("requiredFields", GetRequiredFieldInfo());
		dictionary.Add("computedFields", m_viewFields.FilteredFields.Where((SPField field) => field.Type == SPFieldType.Calculated || field.Type == SPFieldType.Computed).ToDictionary((SPField field) => field.InternalName, (SPField field) => 1));
		dictionary.Add("splookupFieldInfo", m_viewFields.FilteredFields.Where((SPField field) => field.Type == SPFieldType.Lookup).OfType<SPFieldLookup>().ToDictionary((SPFieldLookup field) => field.InternalName, delegate(SPFieldLookup field)
		{
			SPWeb sPWeb = null;
			try
			{
				SPWeb sPWeb2 = m_web;
				if (m_web.ID != field.LookupWebId)
				{
					sPWeb = m_web.Site.OpenWeb(field.LookupWebId);
					sPWeb2 = sPWeb;
				}
				return new
				{
					WebUrl = sPWeb2.ServerRelativeUrl,
					ListId = field.LookupList,
					Field = field.LookupField,
					Required = field.Required
				};
			}
			finally
			{
				sPWeb?.Dispose();
			}
		}));
		dictionary.Add("listDirection", m_list.Direction);
		dictionary.Add("listPermissions", (ushort)m_list.EffectiveBasePermissionsForUI);
		dictionary.Add("parseAndSetFields", m_viewFields.FilteredFields.Where((SPField f) => f.Type == SPFieldType.Number || f.Type == SPFieldType.Currency || f.Type == SPFieldType.DateTime).ToDictionary((SPField field) => field.InternalName, (SPField field) => 1));
		dictionary.Add("qualifier", qualifier);
		dictionary.Add("canUserAddColumn", flag);
		dictionary.Add("contentTypes", GetContentTypes());
		dictionary.Add("canReorder", m_list.DoesUserHavePermissionsForUI(SPBasePermissions.EditListItems) && DoesViewSupportModifyingHierarchy());
		dictionary.Add("canShowReorderUI", m_list.DoesUserHavePermissionsForUI(SPBasePermissions.EditListItems) && m_list.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy);
		dictionary.Add("canModifyHierarchy", m_list.DoesUserHavePermissionsForUI(SPBasePermissions.EditListItems) && DoesViewSupportModifyingHierarchy());
		Dictionary<string, object> dictionary2 = dictionary;
		if (HierarchyFields != null)
		{
			dictionary2["parentColumnName"] = HierarchyFields.ParentID;
			dictionary2["taskOrderColumnName"] = HierarchyFields.Order;
		}
		if (AdditionalInitProperties != null)
		{
			foreach (KeyValuePair<string, object> additionalInitProperty in AdditionalInitProperties)
			{
				dictionary2.Add(additionalInitProperty.Key, additionalInitProperty.Value);
			}
		}
		return dictionary2;
	}

	private bool DoesViewSupportModifyingHierarchy()
	{
		if (HierarchyFields == null)
		{
			return false;
		}
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<Query>" + m_view.Query + "</Query>"));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		while (xmlTextReader.Read())
		{
			if (xmlTextReader.LocalName.Equals("Where", StringComparison.OrdinalIgnoreCase) || xmlTextReader.LocalName.Equals("GroupBy", StringComparison.OrdinalIgnoreCase) || xmlTextReader.LocalName.Equals("OrderBy", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
		}
		return true;
	}

	private Dictionary<string, object> GetCustomFieldInfo()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		IEnumerable<string> enumerable = m_viewFields.FilteredFields.Select((SPField field) => field.InternalName);
		foreach (string item in enumerable)
		{
			SPField fieldByInternalName = m_list.Fields.GetFieldByInternalName(item, bThrowException: false);
			if (fieldByInternalName != null)
			{
				GridField gridField = new GridField();
				gridField.FieldKey = item;
				GridField gridField2 = gridField;
				if (fieldByInternalName.Type == SPFieldType.User)
				{
					dictionary[gridField2.FieldKey] = SPGridHelper.GetPeoplePickerUrl(fieldByInternalName as SPFieldUser, m_web);
				}
				else if (fieldByInternalName.TypeAsString == "TaxonomyFieldType" || fieldByInternalName.TypeAsString == "TaxonomyFieldTypeMulti")
				{
					dictionary[gridField2.FieldKey] = fieldByInternalName.GetJsonClientFormFieldSchema(SPControlMode.Edit);
				}
				else if (fieldByInternalName.Type == SPFieldType.Text)
				{
					dictionary[gridField2.FieldKey] = (fieldByInternalName as SPFieldText).MaxLength;
				}
			}
		}
		return dictionary;
	}

	private Dictionary<string, int> GetRequiredFieldInfo()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (SPField field in m_list.Fields)
		{
			if (!field.ReadOnlyField && field.Required && string.IsNullOrEmpty(field.DefaultValue))
			{
				dictionary[field.InternalName] = 1;
			}
		}
		return dictionary;
	}

	private void CreateIFrame()
	{
		m_iframe = new HtmlGenericControl("iframe");
		m_iframe.Style.Add("offsetLeft", "-550px");
		m_iframe.Style.Add("offsetTop", "-550px");
		m_iframe.Style.Add("display", "block");
		m_iframe.Attributes.Add("width", "0px");
		m_iframe.Attributes.Add("height", "0px");
		m_iframe.Attributes.Add("frameBorder", "0");
		m_iframe.Attributes.Add("tabIndex", "-1");
	}
}
