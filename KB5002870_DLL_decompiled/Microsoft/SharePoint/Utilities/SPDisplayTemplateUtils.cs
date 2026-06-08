using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.Utilities;

internal class SPDisplayTemplateUtils
{
	internal enum SPDisplayTemplateType
	{
		Invalid,
		Standalone,
		Override
	}

	internal enum SPDisplayTemplateControl
	{
		Invalid,
		Form,
		View,
		Field
	}

	internal class SPDisplayTemplateItemInfo
	{
		internal string Title { get; set; }

		internal string FileName { get; set; }

		internal string Description { get; set; }

		internal string IconUrl { get; set; }

		internal string ConfigurationUrl { get; set; }

		internal SPDisplayTemplateItemInfo(SPListItem item)
		{
			string text = (string)item.GetValue("Title", bThrowException: false);
			if (string.IsNullOrEmpty(text))
			{
				text = (string)item.GetValue("BaseName", bThrowException: false);
			}
			Title = (string.IsNullOrEmpty(text) ? string.Empty : text);
			string text2 = (string)item.GetValue("ServerUrl", bThrowException: false);
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(text2))
			{
				int num = text2.IndexOf("_catalogs/masterpage", StringComparison.OrdinalIgnoreCase);
				if (num != -1)
				{
					stringBuilder.Append("~sitecollection/");
					stringBuilder.Append(text2.Substring(num));
				}
			}
			FileName = stringBuilder.ToString();
			string text3 = (string)item.GetValue("MasterPageDescription", bThrowException: false);
			Description = (string.IsNullOrEmpty(text3) ? string.Empty : text3);
			string text4 = (string)item.GetValue("DisplayTemplateJSConfigurationUrl", bThrowException: false);
			ConfigurationUrl = (string.IsNullOrEmpty(text4) ? string.Empty : text4);
			string fieldValue = (string)item.GetValue("DisplayTemplateJSIconUrl", bThrowException: false);
			SPFieldUrlValue sPFieldUrlValue = new SPFieldUrlValue(fieldValue);
			string text5 = string.Empty;
			if (sPFieldUrlValue != null)
			{
				text5 = sPFieldUrlValue.Url;
			}
			IconUrl = (string.IsNullOrEmpty(text5) ? string.Empty : text5);
		}
	}

	internal class SPDisplayTemplateTargetValue
	{
		private int? m_listTemplate;

		private string m_contentType;

		internal bool QueryByListTemplateType => m_listTemplate.HasValue;

		internal bool QueryByContentTypeName => !string.IsNullOrEmpty(m_contentType);

		internal string Value
		{
			get
			{
				if (QueryByListTemplateType)
				{
					return m_listTemplate.Value.ToString(CultureInfo.InvariantCulture);
				}
				if (QueryByContentTypeName)
				{
					return m_contentType;
				}
				return string.Empty;
			}
		}

		internal SPDisplayTemplateTargetValue(int listTemplateType)
		{
			m_listTemplate = listTemplateType;
		}

		internal SPDisplayTemplateTargetValue(string contentTypeName)
		{
			m_contentType = contentTypeName;
		}
	}

	private const string CSRDisplayTemplateTargetListColumnName = "DisplayTemplateJSTargetListTemplate";

	private const string CSRDisplayTemplateTargetContentTypeColumnName = "DisplayTemplateJSTargetContentType";

	private const string CSRDisplayTemplateViewFields = "<FieldRef Name=\"Title\"/>\r\n                                                              <FieldRef Name=\"BaseName\"/>\r\n                                                              <FieldRef Name=\"ServerUrl\"/>\r\n                                                              <FieldRef Name=\"MasterPageDescription\"/>\r\n                                                              <FieldRef Name=\"DisplayTemplateJSIconUrl\"/>\r\n                                                              <FieldRef Name=\"DisplayTemplateJSTargetScope\"/>\r\n                                                              <FieldRef Name=\"DisplayTemplateJSConfigurationUrl\"/>";

	private const string CSRDisplayTemplateQuery = "\r\n            <Where>\r\n              <And>\r\n                <Eq>\r\n                  <FieldRef Name=\"ContentType\" />\r\n                  <Value Type=\"Text\">{0}</Value>\r\n                </Eq>\r\n                <And>\r\n                  <Neq>\r\n                    <FieldRef Name=\"DisplayTemplateJSTemplateHidden\" />\r\n                    <Value Type=\"Boolean\">1</Value>\r\n                  </Neq>\r\n                  <And>\r\n                    <Eq>\r\n                      <FieldRef Name=\"DisplayTemplateJSTemplateType\" />\r\n                      <Value Type=\"Text\">{1}</Value>\r\n                    </Eq>\r\n                    <And>\r\n                      <Eq>\r\n                        <FieldRef Name=\"DisplayTemplateJSTargetControlType\" />\r\n                        <Value Type=\"Text\">{2}</Value>\r\n                      </Eq>\r\n                      <Or>\r\n                        <Eq>\r\n                          <FieldRef Name=\"{3}\" />\r\n                          <Value Type=\"Text\">*</Value>\r\n                        </Eq>\r\n                        <Or>\r\n                          <Eq>\r\n                            <FieldRef Name=\"{3}\" />\r\n                            <Value Type=\"Text\">{4}</Value>\r\n                          </Eq>\r\n                          <Or>\r\n                            <BeginsWith>\r\n                              <FieldRef Name=\"{3}\" />\r\n                              <Value Type=\"Text\">{4}|</Value>\r\n                            </BeginsWith>\r\n                            <Contains>\r\n                              <FieldRef Name=\"{3}\" />\r\n                              <Value Type=\"Text\">|{4}|</Value>\r\n                            </Contains>\r\n                          </Or>\r\n                        </Or>\r\n                      </Or>\r\n                    </And>\r\n                  </And>\r\n                </And>\r\n              </And>\r\n            </Where>";

	internal static List<SPDisplayTemplateItemInfo> GetAllDisplayTemplates(SPList currentList, SPDisplayTemplateType templateType, SPDisplayTemplateControl targetControl, SPDisplayTemplateTargetValue targetValue)
	{
		if (currentList == null)
		{
			throw new ArgumentNullException("currentList");
		}
		if (targetValue == null)
		{
			throw new ArgumentNullException("targetValue");
		}
		if (templateType == SPDisplayTemplateType.Invalid)
		{
			throw new ArgumentException(SPResource.GetString("DisplayTemplate_InvalidTemplateType"));
		}
		if (targetControl == SPDisplayTemplateControl.Invalid)
		{
			throw new ArgumentException(SPResource.GetString("DisplayTemplate_InvalidTargetControl"));
		}
		if (!targetValue.QueryByListTemplateType && !targetValue.QueryByContentTypeName)
		{
			throw new ArgumentException(SPResource.GetString("DisplayTemplate_InvalidTargetColumnValue"));
		}
		SPQuery displayTemplateQuery = new SPQuery();
		displayTemplateQuery.RowLimit = 1000u;
		displayTemplateQuery.ViewAttributes = "Scope=\"Recursive\"";
		displayTemplateQuery.ViewFieldsOnly = true;
		displayTemplateQuery.ViewFields = "<FieldRef Name=\"Title\"/>\r\n                                                              <FieldRef Name=\"BaseName\"/>\r\n                                                              <FieldRef Name=\"ServerUrl\"/>\r\n                                                              <FieldRef Name=\"MasterPageDescription\"/>\r\n                                                              <FieldRef Name=\"DisplayTemplateJSIconUrl\"/>\r\n                                                              <FieldRef Name=\"DisplayTemplateJSTargetScope\"/>\r\n                                                              <FieldRef Name=\"DisplayTemplateJSConfigurationUrl\"/>";
		SPWeb currentWeb = currentList.ParentWeb;
		List<SPDisplayTemplateItemInfo> allCSRDisplayTemplates = new List<SPDisplayTemplateItemInfo>();
		string webBasePath = currentWeb.ServerRelativeUrl;
		if (string.IsNullOrEmpty(webBasePath))
		{
			return allCSRDisplayTemplates;
		}
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite = new SPSite(currentWeb.Site.ID);
			using SPWeb sPWeb = sPSite.RootWeb;
			if (sPWeb == null)
			{
				throw new SPException(SPResource.GetString("DisplayTemplate_RootWebNotFound"));
			}
			SPList catalog = sPWeb.GetCatalog(SPListTemplateType.MasterPageCatalog);
			if (catalog == null)
			{
				throw new SPException(SPResource.GetString("DisplayTemplate_MasterPageGalleryNotFound"));
			}
			SPContentTypeId displayTemplateJS = SPBuiltInContentTypeId.DisplayTemplateJS;
			if (catalog.ContentTypes.ContainsDescendantOf(displayTemplateJS))
			{
				displayTemplateQuery.Query = BuildFullDisplayTemplateQuery(templateType, targetControl, targetValue, sPWeb.Language);
				SPListItemCollection items = catalog.GetItems(displayTemplateQuery);
				if (items != null && items.Count != 0)
				{
					foreach (SPListItem item in items)
					{
						if (DisplayTemplateAppliesToWeb(item, webBasePath))
						{
							allCSRDisplayTemplates.Add(new SPDisplayTemplateItemInfo(item));
						}
					}
					return;
				}
			}
		});
		return allCSRDisplayTemplates;
	}

	private static string BuildFullDisplayTemplateQuery(SPDisplayTemplateType tType, SPDisplayTemplateControl tControl, SPDisplayTemplateTargetValue tValue, uint rootWebLanguage)
	{
		string value = tValue.Value;
		string localizedString = SPUtility.GetLocalizedString("$Resources:core,DisplayTemplateJS", "core", rootWebLanguage);
		string columnFieldRefTagFromTargetValue = GetColumnFieldRefTagFromTargetValue(tValue);
		string localizedTemplateTypeValue = GetLocalizedTemplateTypeValue(tType, rootWebLanguage);
		string localizedTemplateControlValue = GetLocalizedTemplateControlValue(tControl, rootWebLanguage);
		return string.Format(CultureInfo.InvariantCulture, "\r\n            <Where>\r\n              <And>\r\n                <Eq>\r\n                  <FieldRef Name=\"ContentType\" />\r\n                  <Value Type=\"Text\">{0}</Value>\r\n                </Eq>\r\n                <And>\r\n                  <Neq>\r\n                    <FieldRef Name=\"DisplayTemplateJSTemplateHidden\" />\r\n                    <Value Type=\"Boolean\">1</Value>\r\n                  </Neq>\r\n                  <And>\r\n                    <Eq>\r\n                      <FieldRef Name=\"DisplayTemplateJSTemplateType\" />\r\n                      <Value Type=\"Text\">{1}</Value>\r\n                    </Eq>\r\n                    <And>\r\n                      <Eq>\r\n                        <FieldRef Name=\"DisplayTemplateJSTargetControlType\" />\r\n                        <Value Type=\"Text\">{2}</Value>\r\n                      </Eq>\r\n                      <Or>\r\n                        <Eq>\r\n                          <FieldRef Name=\"{3}\" />\r\n                          <Value Type=\"Text\">*</Value>\r\n                        </Eq>\r\n                        <Or>\r\n                          <Eq>\r\n                            <FieldRef Name=\"{3}\" />\r\n                            <Value Type=\"Text\">{4}</Value>\r\n                          </Eq>\r\n                          <Or>\r\n                            <BeginsWith>\r\n                              <FieldRef Name=\"{3}\" />\r\n                              <Value Type=\"Text\">{4}|</Value>\r\n                            </BeginsWith>\r\n                            <Contains>\r\n                              <FieldRef Name=\"{3}\" />\r\n                              <Value Type=\"Text\">|{4}|</Value>\r\n                            </Contains>\r\n                          </Or>\r\n                        </Or>\r\n                      </Or>\r\n                    </And>\r\n                  </And>\r\n                </And>\r\n              </And>\r\n            </Where>", localizedString, localizedTemplateTypeValue, localizedTemplateControlValue, columnFieldRefTagFromTargetValue, value);
	}

	private static string GetColumnFieldRefTagFromTargetValue(SPDisplayTemplateTargetValue targetValue)
	{
		if (targetValue.QueryByListTemplateType)
		{
			return "DisplayTemplateJSTargetListTemplate";
		}
		return "DisplayTemplateJSTargetContentType";
	}

	private static string GetLocalizedTemplateTypeValue(SPDisplayTemplateType tType, uint webLanguage)
	{
		if (tType == SPDisplayTemplateType.Override)
		{
			return SPUtility.GetLocalizedString("$Resources:core,DisplayTemplateJSTemplateType_Choice_Override;", "core", webLanguage);
		}
		return SPUtility.GetLocalizedString("$Resources:core,DisplayTemplateJSTemplateType_Choice_Standalone;", "core", webLanguage);
	}

	private static string GetLocalizedTemplateControlValue(SPDisplayTemplateControl tControl, uint webLanguage)
	{
		return tControl switch
		{
			SPDisplayTemplateControl.Form => SPUtility.GetLocalizedString("$Resources:core,DisplayTemplateJSTargetControlType_Choice_Form;", "core", webLanguage), 
			SPDisplayTemplateControl.View => SPUtility.GetLocalizedString("$Resources:core,DisplayTemplateJSTargetControlType_Choice_View;", "core", webLanguage), 
			_ => SPUtility.GetLocalizedString("$Resources:core,DisplayTemplateJSTargetControlType_Choice_Field;", "core", webLanguage), 
		};
	}

	private static bool DisplayTemplateAppliesToWeb(SPListItem template, string webPath)
	{
		string text = (string)template.GetValue("DisplayTemplateJSTargetScope", bThrowException: false);
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		if (string.Compare(text, "*", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return true;
		}
		int length = text.Length;
		if (object.Equals(text[length - 1], '*'))
		{
			string value = text.Substring(0, length - 1);
			if (string.IsNullOrEmpty(value))
			{
				value = "/";
			}
			return webPath.StartsWith(text.Substring(0, length - 1), StringComparison.OrdinalIgnoreCase);
		}
		return string.Compare(webPath, text, StringComparison.OrdinalIgnoreCase) == 0;
	}
}
