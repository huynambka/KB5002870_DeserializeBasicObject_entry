using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Xml;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C6B RID: 7275
	internal class SPGridInitGenerator : IDisposable
	{
		// Token: 0x06012009 RID: 73737 RVA: 0x006EDEF5 File Offset: 0x006EC0F5
		public SPGridInitGenerator(SPList list, SPView view, SPWeb web, bool bSharePointGrid)
		{
			this.m_list = list;
			this.m_view = view;
			this.m_web = web;
			this.m_viewFields = new SPGridHelper.ViewFieldFilter(this.m_list, this.m_view, bSharePointGrid);
			this.CreateIFrame();
		}

		// Token: 0x0601200A RID: 73738 RVA: 0x006EDF31 File Offset: 0x006EC131
		public void Dispose()
		{
			if (this.m_iframe != null)
			{
				this.m_iframe.Dispose();
				this.m_iframe = null;
			}
		}

		// Token: 0x0601200B RID: 73739 RVA: 0x006EDF4D File Offset: 0x006EC14D
		public SPGridInitGenerator(SPList list, SPView view, SPWeb web)
			: this(list, view, web, false)
		{
		}

		// Token: 0x170057BA RID: 22458
		// (get) Token: 0x0601200C RID: 73740 RVA: 0x006EDF59 File Offset: 0x006EC159
		// (set) Token: 0x0601200D RID: 73741 RVA: 0x006EDF61 File Offset: 0x006EC161
		public string FilterLink { get; set; }

		// Token: 0x170057BB RID: 22459
		// (get) Token: 0x0601200E RID: 73742 RVA: 0x006EDF6A File Offset: 0x006EC16A
		// (set) Token: 0x0601200F RID: 73743 RVA: 0x006EDF72 File Offset: 0x006EC172
		public HierarchyIntrinsicFields HierarchyFields { get; set; }

		// Token: 0x170057BC RID: 22460
		// (get) Token: 0x06012010 RID: 73744 RVA: 0x006EDF7B File Offset: 0x006EC17B
		// (set) Token: 0x06012011 RID: 73745 RVA: 0x006EDF83 File Offset: 0x006EC183
		public IEnumerable<KeyValuePair<string, object>> AdditionalInitProperties { get; set; }

		// Token: 0x170057BD RID: 22461
		// (get) Token: 0x06012012 RID: 73746 RVA: 0x006EDF8C File Offset: 0x006EC18C
		public HtmlGenericControl Control
		{
			get
			{
				return this.m_iframe;
			}
		}

		// Token: 0x06012013 RID: 73747 RVA: 0x006EDF94 File Offset: 0x006EC194
		internal string GetInstanceName(string qualifer)
		{
			return "WebPart" + qualifer + "_JSGridController";
		}

		// Token: 0x06012014 RID: 73748 RVA: 0x006EDFA8 File Offset: 0x006EC1A8
		internal Dictionary<string, object> GetContentTypes()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (this.m_list.ContentTypesEnabled)
			{
				foreach (object obj in this.m_list.ContentTypes)
				{
					SPContentType spcontentType = (SPContentType)obj;
					List<string> list = new List<string>();
					List<string> list2 = new List<string>();
					foreach (object obj2 in spcontentType.Fields)
					{
						SPField spfield = (SPField)obj2;
						string internalName = spfield.InternalName;
						list.Add(internalName);
						SPFieldLink spfieldLink = spcontentType.FieldLinks[internalName];
						if (spfieldLink != null && !spfieldLink.ReadOnly && spfieldLink.Required)
						{
							list2.Add(internalName);
						}
					}
					Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
					dictionary2["Fields"] = list;
					dictionary2["RequiredFields"] = list2;
					dictionary[spcontentType.Id.ToString()] = dictionary2;
				}
			}
			return dictionary;
		}

		// Token: 0x06012015 RID: 73749 RVA: 0x006EE3B4 File Offset: 0x006EC5B4
		internal Dictionary<string, object> GetInitObject(string qualifier)
		{
			bool flag = !this.m_view.ReadOnlyView && (this.m_list.DoesUserHavePermissions(SPBasePermissions.ManageLists) || (this.m_view.PersonalView && this.m_list.DoesUserHavePermissions(SPBasePermissions.ManagePersonalViews)));
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("listId", this.m_list.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture));
			dictionary.Add("viewId", this.m_view.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture));
			dictionary.Add("iframeId", this.m_iframe.ClientID);
			dictionary.Add("viewUrl", this.m_view.Url);
			dictionary.Add("webUrl", this.m_web.ServerRelativeUrl);
			dictionary.Add("filterLink", this.FilterLink);
			dictionary.Add("customFieldInfo", this.GetCustomFieldInfo());
			dictionary.Add("requiredFields", this.GetRequiredFieldInfo());
			dictionary.Add("computedFields", this.m_viewFields.FilteredFields.Where<SPField>((SPField field) => field.Type == SPFieldType.Calculated || field.Type == SPFieldType.Computed).ToDictionary<SPField, string, int>((SPField field) => field.InternalName, (SPField field) => 1));
			dictionary.Add("splookupFieldInfo", this.m_viewFields.FilteredFields.Where<SPField>((SPField field) => field.Type == SPFieldType.Lookup).OfType<SPFieldLookup>().ToDictionary((SPFieldLookup field) => field.InternalName, delegate(SPFieldLookup field)
			{
				SPWeb spweb = null;
				var anon;
				try
				{
					SPWeb spweb2 = this.m_web;
					if (this.m_web.ID != field.LookupWebId)
					{
						spweb = this.m_web.Site.OpenWeb(field.LookupWebId);
						spweb2 = spweb;
					}
					anon = new
					{
						WebUrl = spweb2.ServerRelativeUrl,
						ListId = field.LookupList,
						Field = field.LookupField,
						Required = field.Required
					};
				}
				finally
				{
					if (spweb != null)
					{
						spweb.Dispose();
					}
				}
				return anon;
			}));
			dictionary.Add("listDirection", this.m_list.Direction);
			dictionary.Add("listPermissions", (ushort)this.m_list.EffectiveBasePermissionsForUI);
			dictionary.Add("parseAndSetFields", this.m_viewFields.FilteredFields.Where<SPField>((SPField f) => f.Type == SPFieldType.Number || f.Type == SPFieldType.Currency || f.Type == SPFieldType.DateTime).ToDictionary<SPField, string, int>((SPField field) => field.InternalName, (SPField field) => 1));
			dictionary.Add("qualifier", qualifier);
			dictionary.Add("canUserAddColumn", flag);
			dictionary.Add("contentTypes", this.GetContentTypes());
			dictionary.Add("canReorder", this.m_list.DoesUserHavePermissionsForUI(SPBasePermissions.EditListItems) && this.DoesViewSupportModifyingHierarchy());
			dictionary.Add("canShowReorderUI", this.m_list.DoesUserHavePermissionsForUI(SPBasePermissions.EditListItems) && this.m_list.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy);
			dictionary.Add("canModifyHierarchy", this.m_list.DoesUserHavePermissionsForUI(SPBasePermissions.EditListItems) && this.DoesViewSupportModifyingHierarchy());
			Dictionary<string, object> dictionary2 = dictionary;
			if (this.HierarchyFields != null)
			{
				dictionary2["parentColumnName"] = this.HierarchyFields.ParentID;
				dictionary2["taskOrderColumnName"] = this.HierarchyFields.Order;
			}
			if (this.AdditionalInitProperties != null)
			{
				foreach (KeyValuePair<string, object> keyValuePair in this.AdditionalInitProperties)
				{
					dictionary2.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
			return dictionary2;
		}

		// Token: 0x06012016 RID: 73750 RVA: 0x006EE7B0 File Offset: 0x006EC9B0
		private bool DoesViewSupportModifyingHierarchy()
		{
			if (this.HierarchyFields == null)
			{
				return false;
			}
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<Query>" + this.m_view.Query + "</Query>"));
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

		// Token: 0x06012017 RID: 73751 RVA: 0x006EE844 File Offset: 0x006ECA44
		private Dictionary<string, object> GetCustomFieldInfo()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			IEnumerable<string> enumerable = this.m_viewFields.FilteredFields.Select<SPField, string>((SPField field) => field.InternalName);
			foreach (string text in enumerable)
			{
				SPField fieldByInternalName = this.m_list.Fields.GetFieldByInternalName(text, false);
				if (fieldByInternalName != null)
				{
					GridField gridField = new GridField
					{
						FieldKey = text
					};
					if (fieldByInternalName.Type == SPFieldType.User)
					{
						dictionary[gridField.FieldKey] = SPGridHelper.GetPeoplePickerUrl(fieldByInternalName as SPFieldUser, this.m_web);
					}
					else if (fieldByInternalName.TypeAsString == "TaxonomyFieldType" || fieldByInternalName.TypeAsString == "TaxonomyFieldTypeMulti")
					{
						dictionary[gridField.FieldKey] = fieldByInternalName.GetJsonClientFormFieldSchema(SPControlMode.Edit);
					}
					else if (fieldByInternalName.Type == SPFieldType.Text)
					{
						dictionary[gridField.FieldKey] = (fieldByInternalName as SPFieldText).MaxLength;
					}
				}
			}
			return dictionary;
		}

		// Token: 0x06012018 RID: 73752 RVA: 0x006EE97C File Offset: 0x006ECB7C
		private Dictionary<string, int> GetRequiredFieldInfo()
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			foreach (object obj in this.m_list.Fields)
			{
				SPField spfield = (SPField)obj;
				if (!spfield.ReadOnlyField && spfield.Required && string.IsNullOrEmpty(spfield.DefaultValue))
				{
					dictionary[spfield.InternalName] = 1;
				}
			}
			return dictionary;
		}

		// Token: 0x06012019 RID: 73753 RVA: 0x006EEA04 File Offset: 0x006ECC04
		private void CreateIFrame()
		{
			this.m_iframe = new HtmlGenericControl("iframe");
			this.m_iframe.Style.Add("offsetLeft", "-550px");
			this.m_iframe.Style.Add("offsetTop", "-550px");
			this.m_iframe.Style.Add("display", "block");
			this.m_iframe.Attributes.Add("width", "0px");
			this.m_iframe.Attributes.Add("height", "0px");
			this.m_iframe.Attributes.Add("frameBorder", "0");
			this.m_iframe.Attributes.Add("tabIndex", "-1");
		}

		// Token: 0x0400BC12 RID: 48146
		private SPView m_view;

		// Token: 0x0400BC13 RID: 48147
		private SPList m_list;

		// Token: 0x0400BC14 RID: 48148
		private SPWeb m_web;

		// Token: 0x0400BC15 RID: 48149
		private HtmlGenericControl m_iframe;

		// Token: 0x0400BC16 RID: 48150
		private SPGridHelper.ViewFieldFilter m_viewFields;
	}
}
