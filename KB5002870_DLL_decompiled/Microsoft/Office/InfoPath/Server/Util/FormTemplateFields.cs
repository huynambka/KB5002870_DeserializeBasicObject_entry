using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.Util;

internal static class FormTemplateFields
{
	internal class FieldCreationInfo
	{
		internal delegate string GetFiledValue(FormTemplate formTemplate);

		private string _name;

		private SPFieldType _type;

		private bool _required;

		private bool _visible;

		private GetFiledValue _getValue;

		public string Name => _name;

		public SPFieldType Type => _type;

		public bool Required => _required;

		public bool Visible => _visible;

		internal FieldCreationInfo(string name, SPFieldType type, bool required, bool visible, GetFiledValue getValue)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			_name = name;
			_type = type;
			_required = required;
			_visible = visible;
			_getValue = getValue;
		}

		public string GetProperty(FormTemplate formTemplate)
		{
			return _getValue(formTemplate);
		}
	}

	internal const string ListNameForContentSite = "FormServerTemplates";

	internal const string ListNameConvertedFiles = "IWConvertedForms";

	internal const string CaptionFieldName = "FormName";

	internal const string CategoryFieldName = "FormCategory";

	internal const string FullVersionFieldName = "FormVersion";

	internal const string TemplateIdFieldName = "TemplateId";

	internal const string ShowInCatalogFieldName = "ShowInCatalog";

	internal const string UrnFieldName = "FormId";

	internal const string FormRelativeUrlFieldName = "FormRelativeUrl";

	internal const string ContentTypeIdFieldName = "CustomContentTypeId";

	internal const string FormLocaleName = "FormLocale";

	internal const string FormDescriptionName = "FormDescription";

	internal static Guid SupportFeatureForContentSiteId = new Guid("C88C4FF1-DBF5-4649-AD9F-C6C426EBCBF5");

	internal static Guid SupportFeatureForContentWebId = new Guid("A0E5A010-1329-49d4-9E09-F280CDBED37D");

	internal static Guid SupportFeatureForFarmId = new Guid("A10B6AA4-135D-4598-88D1-8D4FF5691D13");

	internal static Guid SupportFeatureForAdminWebId = new Guid("750B8E49-5213-4816-9FA2-082900C0201A");

	internal static SPContentTypeId FormTemplateContentTypeId = new SPContentTypeId("0x010100F8EF98760CBA4a94994F13BA881038FA");

	internal static int ConvertedFilesListTemplateId = 10102;

	internal static Guid WssDocumentLibraryWebFeatureId = new Guid("00BFEA71-E717-4E80-AA17-D0C71B360101");

	private static FieldCreationInfo CaptionField = new FieldCreationInfo("FormName", (SPFieldType)2, required: true, visible: true, (FormTemplate formTemplate) => formTemplate.GetProperty("Caption"));

	private static FieldCreationInfo CategoryField = new FieldCreationInfo("FormCategory", (SPFieldType)2, required: false, visible: true, (FormTemplate formTemplate) => formTemplate.GetProperty("Category"));

	private static FieldCreationInfo FullVersionField = new FieldCreationInfo("FormVersion", (SPFieldType)2, required: true, visible: true, (FormTemplate formTemplate) => formTemplate.GetLatestVersion().Version);

	private static FieldCreationInfo UrnField = new FieldCreationInfo("FormId", (SPFieldType)2, required: true, visible: false, (FormTemplate formTemplate) => formTemplate.FormId);

	private static FieldCreationInfo ContentTypeIdField = new FieldCreationInfo("CustomContentTypeId", (SPFieldType)2, required: true, visible: true, (FormTemplate formTemplate) => "");

	private static FieldCreationInfo FormLocale = new FieldCreationInfo("FormLocale", (SPFieldType)2, required: true, visible: false, (FormTemplate formTemplate) => formTemplate.GetProperty("Locale"));

	private static FieldCreationInfo FormDescription = new FieldCreationInfo("FormDescription", (SPFieldType)2, required: true, visible: true, (FormTemplate formTemplate) => formTemplate.GetProperty("Description"));

	private static FieldCreationInfo[] _userListFields = new FieldCreationInfo[7] { CaptionField, CategoryField, FullVersionField, UrnField, FormLocale, FormDescription, ContentTypeIdField };

	public static FieldCreationInfo[] UserListFields()
	{
		return _userListFields;
	}

	public static void EnsureField(SPFieldCollection fields, FieldCreationInfo fieldInfo)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		SPField val = null;
		try
		{
			val = fields.GetFieldByInternalName(fieldInfo.Name);
		}
		catch (ArgumentException)
		{
		}
		if (val != null)
		{
			if (val.InternalName != fieldInfo.Name || val.Type != fieldInfo.Type || val.Required != fieldInfo.Required)
			{
				throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMErrorListCreationDuplicateType), new object[2]
				{
					fieldInfo.Name,
					fields.List.Title
				}));
			}
		}
		else
		{
			fields.Add(fieldInfo.Name, fieldInfo.Type, fieldInfo.Required);
		}
	}

	public static bool VerifyContentType(SPContentType templateContentType, FieldCreationInfo[] fieldList)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>(StringComparer.Ordinal);
		foreach (FieldCreationInfo fieldCreationInfo in fieldList)
		{
			dictionary[fieldCreationInfo.Name] = false;
		}
		foreach (SPFieldLink item in (SPBaseCollection)templateContentType.FieldLinks)
		{
			SPFieldLink val = item;
			if (dictionary.ContainsKey(val.Name))
			{
				dictionary[val.Name] = true;
			}
		}
		foreach (string key in dictionary.Keys)
		{
			if (!dictionary[key])
			{
				return false;
			}
		}
		return true;
	}
}
