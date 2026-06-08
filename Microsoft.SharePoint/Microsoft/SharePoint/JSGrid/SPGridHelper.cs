using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C69 RID: 7273
	internal class SPGridHelper
	{
		// Token: 0x06011FFF RID: 73727 RVA: 0x006ED99B File Offset: 0x006EBB9B
		private SPGridHelper()
		{
		}

		// Token: 0x06012000 RID: 73728 RVA: 0x006ED9A4 File Offset: 0x006EBBA4
		public static string GetPeoplePickerUrl(SPFieldUser fieldUser, SPWeb web)
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				int num = 0;
				string text = null;
				if (fieldUser.SelectionGroup != 0 && web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
				{
					num = fieldUser.SelectionGroup;
					if (num > 0)
					{
						try
						{
							text = web.SiteGroups.GetByID(num).Name;
						}
						catch (SPException)
						{
						}
					}
				}
				string text2;
				if (fieldUser.SelectionMode == SPFieldUserSelectionMode.PeopleOnly)
				{
					text2 = "User";
				}
				else if (string.IsNullOrEmpty(text))
				{
					text2 = "User,SecGroup,SPGroup";
				}
				else
				{
					text2 = "User,SecGroup";
				}
				return string.Format(CultureInfo.InvariantCulture, "{0};#{1};#{2}", new object[]
				{
					text2,
					num.ToString(CultureInfo.InvariantCulture),
					fieldUser.Required
				});
			}
			PeopleEditor peopleEditor = new PeopleEditor();
			peopleEditor.MultiSelect = fieldUser.AllowMultipleValues;
			peopleEditor.AllowEmpty = !fieldUser.Required;
			string text3 = null;
			if (fieldUser.SelectionGroup != 0 && web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
			{
				int selectionGroup = fieldUser.SelectionGroup;
				if (selectionGroup > 0)
				{
					try
					{
						text3 = web.SiteGroups.GetByID(selectionGroup).Name;
					}
					catch (SPException)
					{
					}
				}
			}
			if (!string.IsNullOrEmpty(text3))
			{
				peopleEditor.SharePointGroup = text3;
			}
			if (fieldUser.SelectionMode == SPFieldUserSelectionMode.PeopleOnly)
			{
				peopleEditor.SelectionSet = "User";
			}
			else if (string.IsNullOrEmpty(text3))
			{
				peopleEditor.SelectionSet = "User,SecGroup,SPGroup";
			}
			else
			{
				peopleEditor.SelectionSet = "User,SecGroup";
			}
			string text4 = web.ServerRelativeUrl;
			if (text4.EndsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				text4 = text4 + SPUtility.ContextLayoutsFolder + "/";
			}
			else
			{
				text4 = text4 + "/" + SPUtility.ContextLayoutsFolder + "/";
			}
			return text4 + PickerDialog.GetPickerDialogPage(peopleEditor, typeof(PeoplePickerDialog), "", null, "/" + SPUtility.ContextLayoutsFolder + "/images/ppeople.gif");
		}

		// Token: 0x02001C6A RID: 7274
		public class ViewFieldFilter
		{
			// Token: 0x06012001 RID: 73729 RVA: 0x006EDB9C File Offset: 0x006EBD9C
			public ViewFieldFilter(SPList list, SPView view, bool bSharePointGrid)
			{
				this.m_bSharePointGrid = bSharePointGrid;
				this.m_list = list;
				this.m_view = view;
				this.m_fields = new Lazy<IEnumerable<SPField>>(() => this.CreateFilterFieldsCollection());
			}

			// Token: 0x170057B9 RID: 22457
			// (get) Token: 0x06012002 RID: 73730 RVA: 0x006EDBE2 File Offset: 0x006EBDE2
			public IEnumerable<SPField> FilteredFields
			{
				get
				{
					return this.m_fields.Value;
				}
			}

			// Token: 0x06012003 RID: 73731 RVA: 0x006EDC20 File Offset: 0x006EBE20
			public IEnumerable<SPField> CreateFilterFieldsCollection()
			{
				this.m_orderOnlyFields = new HashSet<SPField>();
				List<string> list = new List<string>();
				IEnumerable<string> enumerable = Enumerable.Empty<string>();
				if (!string.IsNullOrEmpty(this.m_view.Query))
				{
					XDocument xdocument = XDocument.Parse("<Query>" + this.m_view.Query + "</Query>");
					enumerable = from xattr in xdocument.Descendants("OrderBy").Descendants<XElement>("FieldRef").Attributes("Name")
						select xattr.Value;
				}
				IEnumerable<string> enumerable2 = this.m_view.ViewFields.ToStringCollection().OfType<string>();
				foreach (string text in enumerable2.Union<string>(enumerable))
				{
					SPField field2 = this.m_list.Fields.GetField(text, false);
					if (field2 != null && (this.m_bSharePointGrid || SPGridHelper.ViewFieldFilter.SupportedFieldTypes.Contains(field2.Type)) && !this.m_view.ViewFields.Explicit(text) && !SPGridHelper.ViewFieldFilter.HiddenFields.Contains(field2.Id))
					{
						string text2 = text;
						if ((field2.ListItemMenu || field2.CalloutMenu || field2.Type == SPFieldType.Computed) && !string.IsNullOrEmpty(field2.DisplayNameSrcField))
						{
							text2 = field2.DisplayNameSrcField;
						}
						if (!enumerable2.Contains(text))
						{
							this.m_orderOnlyFields.Add(field2);
						}
						else if (!list.Contains(text2))
						{
							list.Add(text2);
						}
					}
				}
				IEnumerable<SPField> ret = list.Select<string, SPField>((string fieldName) => this.m_list.Fields.GetFieldByInternalName(fieldName));
				this.m_orderOnlyFields.RemoveWhere((SPField field) => ret.Contains(field));
				return ret.Union<SPField>(this.m_orderOnlyFields);
			}

			// Token: 0x06012004 RID: 73732 RVA: 0x006EDE3C File Offset: 0x006EC03C
			public bool IsOrderedOnlyField(SPField field)
			{
				return this.m_orderOnlyFields.Contains(field);
			}

			// Token: 0x0400BC0A RID: 48138
			private static readonly HashSet<Guid> HiddenFields = new HashSet<Guid>(new Guid[]
			{
				SPBuiltInFieldId.SelectedFlag,
				SPBuiltInFieldId.RequiredField
			});

			// Token: 0x0400BC0B RID: 48139
			private static readonly HashSet<SPFieldType> SupportedFieldTypes = new HashSet<SPFieldType>(new SPFieldType[]
			{
				SPFieldType.Integer,
				SPFieldType.Text,
				SPFieldType.Note,
				SPFieldType.DateTime,
				SPFieldType.Counter,
				SPFieldType.Choice,
				SPFieldType.Lookup,
				SPFieldType.Boolean,
				SPFieldType.Number,
				SPFieldType.Currency,
				SPFieldType.URL,
				SPFieldType.Computed,
				SPFieldType.MultiChoice,
				SPFieldType.Calculated,
				SPFieldType.Attachments,
				SPFieldType.User,
				SPFieldType.Guid
			});

			// Token: 0x0400BC0C RID: 48140
			private SPList m_list;

			// Token: 0x0400BC0D RID: 48141
			private SPView m_view;

			// Token: 0x0400BC0E RID: 48142
			private bool m_bSharePointGrid;

			// Token: 0x0400BC0F RID: 48143
			private Lazy<IEnumerable<SPField>> m_fields;

			// Token: 0x0400BC10 RID: 48144
			private HashSet<SPField> m_orderOnlyFields;
		}
	}
}
