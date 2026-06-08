using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FD4 RID: 8148
	internal class SPDisplayTemplateUtils
	{
		// Token: 0x06014161 RID: 82273 RVA: 0x007C7728 File Offset: 0x007C5928
		internal static List<SPDisplayTemplateUtils.SPDisplayTemplateItemInfo> GetAllDisplayTemplates(SPList currentList, SPDisplayTemplateUtils.SPDisplayTemplateType templateType, SPDisplayTemplateUtils.SPDisplayTemplateControl targetControl, SPDisplayTemplateUtils.SPDisplayTemplateTargetValue targetValue)
		{
			if (currentList == null)
			{
				throw new ArgumentNullException("currentList");
			}
			if (targetValue == null)
			{
				throw new ArgumentNullException("targetValue");
			}
			if (templateType == SPDisplayTemplateUtils.SPDisplayTemplateType.Invalid)
			{
				throw new ArgumentException(SPResource.GetString("DisplayTemplate_InvalidTemplateType", new object[0]));
			}
			if (targetControl == SPDisplayTemplateUtils.SPDisplayTemplateControl.Invalid)
			{
				throw new ArgumentException(SPResource.GetString("DisplayTemplate_InvalidTargetControl", new object[0]));
			}
			if (!targetValue.QueryByListTemplateType && !targetValue.QueryByContentTypeName)
			{
				throw new ArgumentException(SPResource.GetString("DisplayTemplate_InvalidTargetColumnValue", new object[0]));
			}
			SPQuery displayTemplateQuery = new SPQuery();
			displayTemplateQuery.RowLimit = 1000U;
			displayTemplateQuery.ViewAttributes = "Scope=\"Recursive\"";
			displayTemplateQuery.ViewFieldsOnly = true;
			displayTemplateQuery.ViewFields = "<FieldRef Name=\"Title\"/>\r\n                                                              <FieldRef Name=\"BaseName\"/>\r\n                                                              <FieldRef Name=\"ServerUrl\"/>\r\n                                                              <FieldRef Name=\"MasterPageDescription\"/>\r\n                                                              <FieldRef Name=\"DisplayTemplateJSIconUrl\"/>\r\n                                                              <FieldRef Name=\"DisplayTemplateJSTargetScope\"/>\r\n                                                              <FieldRef Name=\"DisplayTemplateJSConfigurationUrl\"/>";
			SPWeb currentWeb = currentList.ParentWeb;
			List<SPDisplayTemplateUtils.SPDisplayTemplateItemInfo> allCSRDisplayTemplates = new List<SPDisplayTemplateUtils.SPDisplayTemplateItemInfo>();
			string webBasePath = currentWeb.ServerRelativeUrl;
			if (string.IsNullOrEmpty(webBasePath))
			{
				return allCSRDisplayTemplates;
			}
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPSite spsite = new SPSite(currentWeb.Site.ID))
				{
					using (SPWeb rootWeb = spsite.RootWeb)
					{
						if (rootWeb == null)
						{
							throw new SPException(SPResource.GetString("DisplayTemplate_RootWebNotFound", new object[0]));
						}
						SPList catalog = rootWeb.GetCatalog(SPListTemplateType.MasterPageCatalog);
						if (catalog == null)
						{
							throw new SPException(SPResource.GetString("DisplayTemplate_MasterPageGalleryNotFound", new object[0]));
						}
						SPContentTypeId displayTemplateJS = SPBuiltInContentTypeId.DisplayTemplateJS;
						if (catalog.ContentTypes.ContainsDescendantOf(displayTemplateJS))
						{
							displayTemplateQuery.Query = SPDisplayTemplateUtils.BuildFullDisplayTemplateQuery(templateType, targetControl, targetValue, rootWeb.Language);
							SPListItemCollection items = catalog.GetItems(displayTemplateQuery);
							if (items != null && items.Count != 0)
							{
								foreach (object obj in items)
								{
									SPListItem splistItem = (SPListItem)obj;
									if (SPDisplayTemplateUtils.DisplayTemplateAppliesToWeb(splistItem, webBasePath))
									{
										allCSRDisplayTemplates.Add(new SPDisplayTemplateUtils.SPDisplayTemplateItemInfo(splistItem));
									}
								}
							}
						}
					}
				}
			});
			return allCSRDisplayTemplates;
		}

		// Token: 0x06014162 RID: 82274 RVA: 0x007C7878 File Offset: 0x007C5A78
		private static string BuildFullDisplayTemplateQuery(SPDisplayTemplateUtils.SPDisplayTemplateType tType, SPDisplayTemplateUtils.SPDisplayTemplateControl tControl, SPDisplayTemplateUtils.SPDisplayTemplateTargetValue tValue, uint rootWebLanguage)
		{
			string value = tValue.Value;
			string localizedString = SPUtility.GetLocalizedString("$Resources:core,DisplayTemplateJS", "core", rootWebLanguage);
			string columnFieldRefTagFromTargetValue = SPDisplayTemplateUtils.GetColumnFieldRefTagFromTargetValue(tValue);
			string localizedTemplateTypeValue = SPDisplayTemplateUtils.GetLocalizedTemplateTypeValue(tType, rootWebLanguage);
			string localizedTemplateControlValue = SPDisplayTemplateUtils.GetLocalizedTemplateControlValue(tControl, rootWebLanguage);
			return string.Format(CultureInfo.InvariantCulture, "\r\n            <Where>\r\n              <And>\r\n                <Eq>\r\n                  <FieldRef Name=\"ContentType\" />\r\n                  <Value Type=\"Text\">{0}</Value>\r\n                </Eq>\r\n                <And>\r\n                  <Neq>\r\n                    <FieldRef Name=\"DisplayTemplateJSTemplateHidden\" />\r\n                    <Value Type=\"Boolean\">1</Value>\r\n                  </Neq>\r\n                  <And>\r\n                    <Eq>\r\n                      <FieldRef Name=\"DisplayTemplateJSTemplateType\" />\r\n                      <Value Type=\"Text\">{1}</Value>\r\n                    </Eq>\r\n                    <And>\r\n                      <Eq>\r\n                        <FieldRef Name=\"DisplayTemplateJSTargetControlType\" />\r\n                        <Value Type=\"Text\">{2}</Value>\r\n                      </Eq>\r\n                      <Or>\r\n                        <Eq>\r\n                          <FieldRef Name=\"{3}\" />\r\n                          <Value Type=\"Text\">*</Value>\r\n                        </Eq>\r\n                        <Or>\r\n                          <Eq>\r\n                            <FieldRef Name=\"{3}\" />\r\n                            <Value Type=\"Text\">{4}</Value>\r\n                          </Eq>\r\n                          <Or>\r\n                            <BeginsWith>\r\n                              <FieldRef Name=\"{3}\" />\r\n                              <Value Type=\"Text\">{4}|</Value>\r\n                            </BeginsWith>\r\n                            <Contains>\r\n                              <FieldRef Name=\"{3}\" />\r\n                              <Value Type=\"Text\">|{4}|</Value>\r\n                            </Contains>\r\n                          </Or>\r\n                        </Or>\r\n                      </Or>\r\n                    </And>\r\n                  </And>\r\n                </And>\r\n              </And>\r\n            </Where>", new object[] { localizedString, localizedTemplateTypeValue, localizedTemplateControlValue, columnFieldRefTagFromTargetValue, value });
		}

		// Token: 0x06014163 RID: 82275 RVA: 0x007C78E8 File Offset: 0x007C5AE8
		private static string GetColumnFieldRefTagFromTargetValue(SPDisplayTemplateUtils.SPDisplayTemplateTargetValue targetValue)
		{
			if (targetValue.QueryByListTemplateType)
			{
				return "DisplayTemplateJSTargetListTemplate";
			}
			return "DisplayTemplateJSTargetContentType";
		}

		// Token: 0x06014164 RID: 82276 RVA: 0x007C78FD File Offset: 0x007C5AFD
		private static string GetLocalizedTemplateTypeValue(SPDisplayTemplateUtils.SPDisplayTemplateType tType, uint webLanguage)
		{
			if (tType == SPDisplayTemplateUtils.SPDisplayTemplateType.Override)
			{
				return SPUtility.GetLocalizedString("$Resources:core,DisplayTemplateJSTemplateType_Choice_Override;", "core", webLanguage);
			}
			return SPUtility.GetLocalizedString("$Resources:core,DisplayTemplateJSTemplateType_Choice_Standalone;", "core", webLanguage);
		}

		// Token: 0x06014165 RID: 82277 RVA: 0x007C7924 File Offset: 0x007C5B24
		private static string GetLocalizedTemplateControlValue(SPDisplayTemplateUtils.SPDisplayTemplateControl tControl, uint webLanguage)
		{
			if (tControl == SPDisplayTemplateUtils.SPDisplayTemplateControl.Form)
			{
				return SPUtility.GetLocalizedString("$Resources:core,DisplayTemplateJSTargetControlType_Choice_Form;", "core", webLanguage);
			}
			if (tControl == SPDisplayTemplateUtils.SPDisplayTemplateControl.View)
			{
				return SPUtility.GetLocalizedString("$Resources:core,DisplayTemplateJSTargetControlType_Choice_View;", "core", webLanguage);
			}
			return SPUtility.GetLocalizedString("$Resources:core,DisplayTemplateJSTargetControlType_Choice_Field;", "core", webLanguage);
		}

		// Token: 0x06014166 RID: 82278 RVA: 0x007C7960 File Offset: 0x007C5B60
		private static bool DisplayTemplateAppliesToWeb(SPListItem template, string webPath)
		{
			string text = (string)template.GetValue("DisplayTemplateJSTargetScope", false);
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
				string text2 = text.Substring(0, length - 1);
				if (string.IsNullOrEmpty(text2))
				{
				}
				return webPath.StartsWith(text.Substring(0, length - 1), StringComparison.OrdinalIgnoreCase);
			}
			return string.Compare(webPath, text, StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x0400D266 RID: 53862
		private const string CSRDisplayTemplateTargetListColumnName = "DisplayTemplateJSTargetListTemplate";

		// Token: 0x0400D267 RID: 53863
		private const string CSRDisplayTemplateTargetContentTypeColumnName = "DisplayTemplateJSTargetContentType";

		// Token: 0x0400D268 RID: 53864
		private const string CSRDisplayTemplateViewFields = "<FieldRef Name=\"Title\"/>\r\n                                                              <FieldRef Name=\"BaseName\"/>\r\n                                                              <FieldRef Name=\"ServerUrl\"/>\r\n                                                              <FieldRef Name=\"MasterPageDescription\"/>\r\n                                                              <FieldRef Name=\"DisplayTemplateJSIconUrl\"/>\r\n                                                              <FieldRef Name=\"DisplayTemplateJSTargetScope\"/>\r\n                                                              <FieldRef Name=\"DisplayTemplateJSConfigurationUrl\"/>";

		// Token: 0x0400D269 RID: 53865
		private const string CSRDisplayTemplateQuery = "\r\n            <Where>\r\n              <And>\r\n                <Eq>\r\n                  <FieldRef Name=\"ContentType\" />\r\n                  <Value Type=\"Text\">{0}</Value>\r\n                </Eq>\r\n                <And>\r\n                  <Neq>\r\n                    <FieldRef Name=\"DisplayTemplateJSTemplateHidden\" />\r\n                    <Value Type=\"Boolean\">1</Value>\r\n                  </Neq>\r\n                  <And>\r\n                    <Eq>\r\n                      <FieldRef Name=\"DisplayTemplateJSTemplateType\" />\r\n                      <Value Type=\"Text\">{1}</Value>\r\n                    </Eq>\r\n                    <And>\r\n                      <Eq>\r\n                        <FieldRef Name=\"DisplayTemplateJSTargetControlType\" />\r\n                        <Value Type=\"Text\">{2}</Value>\r\n                      </Eq>\r\n                      <Or>\r\n                        <Eq>\r\n                          <FieldRef Name=\"{3}\" />\r\n                          <Value Type=\"Text\">*</Value>\r\n                        </Eq>\r\n                        <Or>\r\n                          <Eq>\r\n                            <FieldRef Name=\"{3}\" />\r\n                            <Value Type=\"Text\">{4}</Value>\r\n                          </Eq>\r\n                          <Or>\r\n                            <BeginsWith>\r\n                              <FieldRef Name=\"{3}\" />\r\n                              <Value Type=\"Text\">{4}|</Value>\r\n                            </BeginsWith>\r\n                            <Contains>\r\n                              <FieldRef Name=\"{3}\" />\r\n                              <Value Type=\"Text\">|{4}|</Value>\r\n                            </Contains>\r\n                          </Or>\r\n                        </Or>\r\n                      </Or>\r\n                    </And>\r\n                  </And>\r\n                </And>\r\n              </And>\r\n            </Where>";

		// Token: 0x02001FD5 RID: 8149
		internal enum SPDisplayTemplateType
		{
			// Token: 0x0400D26B RID: 53867
			Invalid,
			// Token: 0x0400D26C RID: 53868
			Standalone,
			// Token: 0x0400D26D RID: 53869
			Override
		}

		// Token: 0x02001FD6 RID: 8150
		internal enum SPDisplayTemplateControl
		{
			// Token: 0x0400D26F RID: 53871
			Invalid,
			// Token: 0x0400D270 RID: 53872
			Form,
			// Token: 0x0400D271 RID: 53873
			View,
			// Token: 0x0400D272 RID: 53874
			Field
		}

		// Token: 0x02001FD7 RID: 8151
		internal class SPDisplayTemplateItemInfo
		{
			// Token: 0x06014168 RID: 82280 RVA: 0x007C79FC File Offset: 0x007C5BFC
			internal SPDisplayTemplateItemInfo(SPListItem item)
			{
				string text = (string)item.GetValue("Title", false);
				if (string.IsNullOrEmpty(text))
				{
					text = (string)item.GetValue("BaseName", false);
				}
				this.Title = (string.IsNullOrEmpty(text) ? string.Empty : text);
				string text2 = (string)item.GetValue("ServerUrl", false);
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
				this.FileName = stringBuilder.ToString();
				string text3 = (string)item.GetValue("MasterPageDescription", false);
				this.Description = (string.IsNullOrEmpty(text3) ? string.Empty : text3);
				string text4 = (string)item.GetValue("DisplayTemplateJSConfigurationUrl", false);
				this.ConfigurationUrl = (string.IsNullOrEmpty(text4) ? string.Empty : text4);
				string text5 = (string)item.GetValue("DisplayTemplateJSIconUrl", false);
				SPFieldUrlValue spfieldUrlValue = new SPFieldUrlValue(text5);
				string text6 = string.Empty;
				if (spfieldUrlValue != null)
				{
					text6 = spfieldUrlValue.Url;
				}
				this.IconUrl = (string.IsNullOrEmpty(text6) ? string.Empty : text6);
			}

			// Token: 0x1700608F RID: 24719
			// (get) Token: 0x06014169 RID: 82281 RVA: 0x007C7B46 File Offset: 0x007C5D46
			// (set) Token: 0x0601416A RID: 82282 RVA: 0x007C7B4E File Offset: 0x007C5D4E
			internal string Title { get; set; }

			// Token: 0x17006090 RID: 24720
			// (get) Token: 0x0601416B RID: 82283 RVA: 0x007C7B57 File Offset: 0x007C5D57
			// (set) Token: 0x0601416C RID: 82284 RVA: 0x007C7B5F File Offset: 0x007C5D5F
			internal string FileName { get; set; }

			// Token: 0x17006091 RID: 24721
			// (get) Token: 0x0601416D RID: 82285 RVA: 0x007C7B68 File Offset: 0x007C5D68
			// (set) Token: 0x0601416E RID: 82286 RVA: 0x007C7B70 File Offset: 0x007C5D70
			internal string Description { get; set; }

			// Token: 0x17006092 RID: 24722
			// (get) Token: 0x0601416F RID: 82287 RVA: 0x007C7B79 File Offset: 0x007C5D79
			// (set) Token: 0x06014170 RID: 82288 RVA: 0x007C7B81 File Offset: 0x007C5D81
			internal string IconUrl { get; set; }

			// Token: 0x17006093 RID: 24723
			// (get) Token: 0x06014171 RID: 82289 RVA: 0x007C7B8A File Offset: 0x007C5D8A
			// (set) Token: 0x06014172 RID: 82290 RVA: 0x007C7B92 File Offset: 0x007C5D92
			internal string ConfigurationUrl { get; set; }
		}

		// Token: 0x02001FD8 RID: 8152
		internal class SPDisplayTemplateTargetValue
		{
			// Token: 0x06014173 RID: 82291 RVA: 0x007C7B9B File Offset: 0x007C5D9B
			internal SPDisplayTemplateTargetValue(int listTemplateType)
			{
				this.m_listTemplate = new int?(listTemplateType);
			}

			// Token: 0x06014174 RID: 82292 RVA: 0x007C7BAF File Offset: 0x007C5DAF
			internal SPDisplayTemplateTargetValue(string contentTypeName)
			{
				this.m_contentType = contentTypeName;
			}

			// Token: 0x17006094 RID: 24724
			// (get) Token: 0x06014175 RID: 82293 RVA: 0x007C7BBE File Offset: 0x007C5DBE
			internal bool QueryByListTemplateType
			{
				get
				{
					return this.m_listTemplate != null;
				}
			}

			// Token: 0x17006095 RID: 24725
			// (get) Token: 0x06014176 RID: 82294 RVA: 0x007C7BCB File Offset: 0x007C5DCB
			internal bool QueryByContentTypeName
			{
				get
				{
					return !string.IsNullOrEmpty(this.m_contentType);
				}
			}

			// Token: 0x17006096 RID: 24726
			// (get) Token: 0x06014177 RID: 82295 RVA: 0x007C7BDC File Offset: 0x007C5DDC
			internal string Value
			{
				get
				{
					if (this.QueryByListTemplateType)
					{
						return this.m_listTemplate.Value.ToString(CultureInfo.InvariantCulture);
					}
					if (this.QueryByContentTypeName)
					{
						return this.m_contentType;
					}
					return string.Empty;
				}
			}

			// Token: 0x0400D278 RID: 53880
			private int? m_listTemplate;

			// Token: 0x0400D279 RID: 53881
			private string m_contentType;
		}
	}
}
