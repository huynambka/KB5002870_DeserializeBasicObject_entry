using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.JSGrid;

internal class SPGridHelper
{
	public class ViewFieldFilter
	{
		private static readonly HashSet<Guid> HiddenFields = new HashSet<Guid>(new Guid[2]
		{
			SPBuiltInFieldId.SelectedFlag,
			SPBuiltInFieldId.RequiredField
		});

		private static readonly HashSet<SPFieldType> SupportedFieldTypes = new HashSet<SPFieldType>(new SPFieldType[17]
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

		private SPList m_list;

		private SPView m_view;

		private bool m_bSharePointGrid;

		private Lazy<IEnumerable<SPField>> m_fields;

		private HashSet<SPField> m_orderOnlyFields;

		public IEnumerable<SPField> FilteredFields => m_fields.Value;

		public ViewFieldFilter(SPList list, SPView view, bool bSharePointGrid)
		{
			m_bSharePointGrid = bSharePointGrid;
			m_list = list;
			m_view = view;
			Func<IEnumerable<SPField>> valueFactory = () => CreateFilterFieldsCollection();
			m_fields = new Lazy<IEnumerable<SPField>>(valueFactory);
		}

		public IEnumerable<SPField> CreateFilterFieldsCollection()
		{
			m_orderOnlyFields = new HashSet<SPField>();
			List<string> list = new List<string>();
			IEnumerable<string> second = Enumerable.Empty<string>();
			if (!string.IsNullOrEmpty(m_view.Query))
			{
				XDocument xDocument = XDocument.Parse("<Query>" + m_view.Query + "</Query>");
				second = from xattr in xDocument.Descendants("OrderBy").Descendants("FieldRef").Attributes("Name")
					select xattr.Value;
			}
			IEnumerable<string> enumerable = m_view.ViewFields.ToStringCollection().OfType<string>();
			foreach (string item2 in enumerable.Union(second))
			{
				SPField field = m_list.Fields.GetField(item2, bThrowException: false);
				if (field != null && (m_bSharePointGrid || SupportedFieldTypes.Contains(field.Type)) && !m_view.ViewFields.Explicit(item2) && !HiddenFields.Contains(field.Id))
				{
					string item = item2;
					if ((field.ListItemMenu || field.CalloutMenu || field.Type == SPFieldType.Computed) && !string.IsNullOrEmpty(field.DisplayNameSrcField))
					{
						item = field.DisplayNameSrcField;
					}
					if (!enumerable.Contains(item2))
					{
						m_orderOnlyFields.Add(field);
					}
					else if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
			IEnumerable<SPField> ret = list.Select((string fieldName) => m_list.Fields.GetFieldByInternalName(fieldName));
			m_orderOnlyFields.RemoveWhere((SPField value) => ret.Contains(value));
			return ret.Union(m_orderOnlyFields);
		}

		public bool IsOrderedOnlyField(SPField field)
		{
			return m_orderOnlyFields.Contains(field);
		}
	}

	private SPGridHelper()
	{
	}

	public static string GetPeoplePickerUrl(SPFieldUser fieldUser, SPWeb web)
	{
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			int num = 0;
			string value = null;
			if (fieldUser.SelectionGroup != 0 && web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
			{
				num = fieldUser.SelectionGroup;
				if (num > 0)
				{
					try
					{
						value = web.SiteGroups.GetByID(num).Name;
					}
					catch (SPException)
					{
					}
				}
			}
			string text = ((fieldUser.SelectionMode == SPFieldUserSelectionMode.PeopleOnly) ? "User" : ((!string.IsNullOrEmpty(value)) ? "User,SecGroup" : "User,SecGroup,SPGroup"));
			return string.Format(CultureInfo.InvariantCulture, "{0};#{1};#{2}", new object[3]
			{
				text,
				num.ToString(CultureInfo.InvariantCulture),
				fieldUser.Required
			});
		}
		PeopleEditor peopleEditor = new PeopleEditor();
		peopleEditor.MultiSelect = fieldUser.AllowMultipleValues;
		peopleEditor.AllowEmpty = !fieldUser.Required;
		string text2 = null;
		if (fieldUser.SelectionGroup != 0 && web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
		{
			int selectionGroup = fieldUser.SelectionGroup;
			if (selectionGroup > 0)
			{
				try
				{
					text2 = web.SiteGroups.GetByID(selectionGroup).Name;
				}
				catch (SPException)
				{
				}
			}
		}
		if (!string.IsNullOrEmpty(text2))
		{
			peopleEditor.SharePointGroup = text2;
		}
		if (fieldUser.SelectionMode == SPFieldUserSelectionMode.PeopleOnly)
		{
			peopleEditor.SelectionSet = "User";
		}
		else if (string.IsNullOrEmpty(text2))
		{
			peopleEditor.SelectionSet = "User,SecGroup,SPGroup";
		}
		else
		{
			peopleEditor.SelectionSet = "User,SecGroup";
		}
		string serverRelativeUrl = web.ServerRelativeUrl;
		serverRelativeUrl = ((!serverRelativeUrl.EndsWith("/", StringComparison.OrdinalIgnoreCase)) ? (serverRelativeUrl + "/" + SPUtility.ContextLayoutsFolder + "/") : (serverRelativeUrl + SPUtility.ContextLayoutsFolder + "/"));
		return serverRelativeUrl + PickerDialog.GetPickerDialogPage(peopleEditor, typeof(PeoplePickerDialog), "", null, "/" + SPUtility.ContextLayoutsFolder + "/images/ppeople.gif");
	}
}
