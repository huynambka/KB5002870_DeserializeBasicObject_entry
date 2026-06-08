using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.InfoPath.Server;

internal static class FormTemplatePropertyMapper
{
	internal class FormTemplatePropertyInfo
	{
		internal delegate string GetValueDelegate(FormTemplate formTemplate);

		internal delegate void SetValueDelegate(FormTemplate formTemplate, string newValue);

		private string _name;

		private GetValueDelegate _getValue;

		private SetValueDelegate _setValue;

		internal string Name => _name;

		internal bool ReadOnly => _setValue == null;

		internal FormTemplatePropertyInfo(string name, GetValueDelegate getValue, SetValueDelegate setValue)
		{
			_name = name;
			_getValue = getValue;
			_setValue = setValue;
		}

		public string GetValue(FormTemplate formTemplate)
		{
			return _getValue(formTemplate);
		}

		public void SetValue(FormTemplate formTemplate, string value)
		{
			_setValue(formTemplate, value);
		}
	}

	internal static Dictionary<string, FormTemplatePropertyInfo> Properties = CreateProperties();

	private static Dictionary<string, FormTemplatePropertyInfo> CreateProperties()
	{
		Dictionary<string, FormTemplatePropertyInfo> dictionary = new Dictionary<string, FormTemplatePropertyInfo>(StringComparer.Ordinal);
		FormTemplatePropertyInfo formTemplatePropertyInfo = new FormTemplatePropertyInfo("category", (FormTemplate formTemplate) => formTemplate.Category, delegate(FormTemplate formTemplate, string value)
		{
			formTemplate.Category = value;
			((SPPersistedObject)formTemplate).Update();
		});
		dictionary[formTemplatePropertyInfo.Name] = formTemplatePropertyInfo;
		formTemplatePropertyInfo = new FormTemplatePropertyInfo("created-time-utc", (FormTemplate formTemplate) => formTemplate.CreatedTimeUtc.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture), null);
		dictionary[formTemplatePropertyInfo.Name] = formTemplatePropertyInfo;
		formTemplatePropertyInfo = new FormTemplatePropertyInfo("description", (FormTemplate formTemplate) => formTemplate.Description, null);
		dictionary[formTemplatePropertyInfo.Name] = formTemplatePropertyInfo;
		formTemplatePropertyInfo = new FormTemplatePropertyInfo("feature-id", (FormTemplate formTemplate) => formTemplate.FeatureId.ToString(), null);
		dictionary[formTemplatePropertyInfo.Name] = formTemplatePropertyInfo;
		formTemplatePropertyInfo = new FormTemplatePropertyInfo("feature-name", (FormTemplate formTemplate) => FeatureGenerator.FeatureNameByFeatureId(((SPPersistedObject)formTemplate).Farm, formTemplate.FeatureId).ToString(), null);
		dictionary[formTemplatePropertyInfo.Name] = formTemplatePropertyInfo;
		formTemplatePropertyInfo = new FormTemplatePropertyInfo("form-id", (FormTemplate formTemplate) => formTemplate.FormId, null);
		dictionary[formTemplatePropertyInfo.Name] = formTemplatePropertyInfo;
		formTemplatePropertyInfo = new FormTemplatePropertyInfo("is-full-trust", (FormTemplate formTemplate) => formTemplate.FullTrust.ToString(), null);
		dictionary[formTemplatePropertyInfo.Name] = formTemplatePropertyInfo;
		formTemplatePropertyInfo = new FormTemplatePropertyInfo("is-signed", (FormTemplate formTemplate) => formTemplate.Signed.ToString(), null);
		dictionary[formTemplatePropertyInfo.Name] = formTemplatePropertyInfo;
		formTemplatePropertyInfo = new FormTemplatePropertyInfo("locale", (FormTemplate formTemplate) => formTemplate.Locale, null);
		dictionary[formTemplatePropertyInfo.Name] = formTemplatePropertyInfo;
		formTemplatePropertyInfo = new FormTemplatePropertyInfo("modified-time-utc", (FormTemplate formTemplate) => formTemplate.ModifiedTimeUtc.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture), null);
		dictionary[formTemplatePropertyInfo.Name] = formTemplatePropertyInfo;
		formTemplatePropertyInfo = new FormTemplatePropertyInfo("quiesce-mode", (FormTemplate formTemplate) => formTemplate.QuiesceStatus.ToString(), null);
		dictionary[formTemplatePropertyInfo.Name] = formTemplatePropertyInfo;
		formTemplatePropertyInfo = new FormTemplatePropertyInfo("solution-id", (FormTemplate formTemplate) => formTemplate.SolutionId.ToString(), null);
		dictionary[formTemplatePropertyInfo.Name] = formTemplatePropertyInfo;
		return dictionary;
	}
}
