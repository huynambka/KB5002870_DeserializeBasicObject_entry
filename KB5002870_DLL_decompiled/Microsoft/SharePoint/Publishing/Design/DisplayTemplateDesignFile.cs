using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.CodeBehind;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Design;

internal class DisplayTemplateDesignFile : AssociatedFile
{
	internal enum DisplayTemplateType
	{
		Base = 1,
		Control,
		Group,
		Item,
		Filter
	}

	internal const string TokenTemplateUrl = "this.url";

	internal const string ScriptOutputVariableName = "ms_outHtml";

	internal const string HtmlBlockTemplate = "'{0}'";

	internal const string LogicCodeStart = ");";

	internal const string LogicEnd = "ms_outHtml.push(";

	internal const string NonLogicBlockSeparator = ",";

	private const string SharePointTemplateCodeExtension = ".js";

	private DisplayTemplateType templateType;

	private string tokenNonEditablePath;

	private static Guid[] localizableFields = new Guid[2]
	{
		SPBuiltInFieldId.Title,
		SPBuiltInFieldId.Comments
	};

	private List<FileMessage> messages;

	private string TokenNonEditablePath
	{
		get
		{
			if (string.IsNullOrEmpty(tokenNonEditablePath))
			{
				tokenNonEditablePath = GetTokenNonEditablePath(base.EditableListItem.Url);
			}
			return tokenNonEditablePath;
		}
		set
		{
			tokenNonEditablePath = GetTokenNonEditablePath(value);
		}
	}

	internal DisplayTemplateDesignFile(SPWeb web, SPListItem editableItem)
		: base(web, editableItem)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		templateType = DisplayTemplateType.Base;
		if (editableItem != null)
		{
			templateType = FindTemplateType(editableItem.ContentTypeId);
		}
	}

	internal static DisplayTemplateType FindTemplateType(SPContentTypeId editableItemContentType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (((SPContentTypeId)(ref editableItemContentType)).IsChildOf(DisplayTemplateContentTypeId.Item))
		{
			return DisplayTemplateType.Item;
		}
		if (((SPContentTypeId)(ref editableItemContentType)).IsChildOf(DisplayTemplateContentTypeId.Filter))
		{
			return DisplayTemplateType.Filter;
		}
		if (((SPContentTypeId)(ref editableItemContentType)).IsChildOf(DisplayTemplateContentTypeId.Group))
		{
			return DisplayTemplateType.Group;
		}
		if (((SPContentTypeId)(ref editableItemContentType)).IsChildOf(DisplayTemplateContentTypeId.Control))
		{
			return DisplayTemplateType.Control;
		}
		return DisplayTemplateType.Base;
	}

	internal override void OnItemFileMoving(SPItemEventProperties eventProperties)
	{
		CheckIfItemIsLocked(eventProperties);
		CallBaseEnsureAssociatedThenDoWork(eventProperties, base.OnItemFileMoving, delegate
		{
			TokenNonEditablePath = eventProperties.AfterUrl;
			OnItemUpdated(eventProperties);
		});
	}

	internal override void OnItemUpdated(SPItemEventProperties eventProperties)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		base.OnItemUpdated(eventProperties);
		try
		{
			SearchServiceApplicationProxy val = (SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.GetContext(eventProperties.Site));
			ResultItemTypeManager val2 = new ResultItemTypeManager((ISearchSiteAdministrationServiceApplication)(object)val);
			ICollection<ResultItemType> resultItemTypes = val2.GetResultItemTypes(new SearchObjectOwner((SearchObjectLevel)1, eventProperties.Web), true);
			string text = RichResultsUtils.ParseManagePropertyMappings(base.EditableListItem[DisplayTemplateFieldId.ManagedPropertyMapping] as string);
			foreach (ResultItemType item in resultItemTypes)
			{
				if (!item.BuiltIn && item.DisplayTemplateUrl == GetNonEditablePath(SPUtility.SiteRelativeUrlPrefix + eventProperties.AfterUrl) && item.DisplayProperties != text)
				{
					ULS.SendTraceTag(3683168u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "DisplayTemplateDesignFile.OnItemUpdated: Updating managed properties for result type {0}", item.InternalID);
					item.DisplayProperties = text;
					val2.UpdateResultItemType(item);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3683169u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "DisplayTemplateDesignFile.OnItemUpdated: Failed to update managed properties for display template {0} with exception {1}", eventProperties.ListItemUniqueId, ex.ToString());
		}
	}

	internal override string GetExpectedSnippedGalleryComment(string newUrl)
	{
		string text = CommonUtilities.ConcatUrls(base.Web.Url, "ComponentHome.aspx?Url=" + SPHttpUtility.UrlKeyValueEncode(newUrl));
		return "SPG:\n" + Resources.GetFormattedString("SnippetGalleryCommentSearchDisplayTemplate", text);
	}

	internal override void ConvertEditableFileToNonEditableFile()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("HtmlDesign: Converting DisplayTemplateDesignFile HTML to JS", 1000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			GenerateStreamAndSaveToNonEditableFile();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private string GetTokenNonEditablePath(string listItemPath)
	{
		return SPUrlUtility.CombineUrl(SPUtility.SiteRelativeUrlPrefix, GetNonEditablePath(listItemPath));
	}

	internal static string GenerateTemplateRegistrationJS(string newTemplateFuncName, string templateKey)
	{
		if (!string.IsNullOrEmpty(templateKey))
		{
			return string.Format(CultureInfo.InvariantCulture, "\nif (\"undefined\" != typeof (Srch) &&\"undefined\" != typeof (Srch.U) &&typeof(Srch.U.registerRenderTemplateByName) == \"function\") {{\n  Srch.U.registerRenderTemplateByName(\"{0}\", {1});\n}}\n", new object[2]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(templateKey),
				newTemplateFuncName
			});
		}
		return string.Empty;
	}

	private void GenerateAnyProcessExceptionContent(StreamWriter writer)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!base.ParseError)
		{
			return;
		}
		stringBuilder.AppendLine("if($isNull(ctx['Errors'])) ctx['Errors'] = new Array();");
		foreach (FileMessage item in ConversionMessages())
		{
			DesignUtilities.GenerateJSComment(writer, item.GenerateMessage());
			string text = item.GenerateMessage();
			if (item is ParseMessage parseMessage)
			{
				text = parseMessage.Text;
			}
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "ctx['Errors'].push('{0}');\n", new object[1] { Resources.GetFormattedString("HtmlDesignErrorSearchDisplayTemplateParseWebPartErrorTemplate", GetEditablePath(TokenNonEditablePath), SPHttpUtility.EcmaScriptStringLiteralEncode(text)) });
		}
		string templateFunctionJSCodeContent = string.Format(CultureInfo.InvariantCulture, "{0}.push('{1}');\n{2}", new object[3]
		{
			"ms_outHtml",
			SPHttpUtility.EcmaScriptStringLiteralEncode(Resources.GetString("ErrorSearchDisplayTemplateConversionFailed")),
			stringBuilder.ToString()
		});
		writer.Write(GenerateTemplateFunctionAndRegistrationJS(templateFunctionJSCodeContent, string.Empty, alsoRegisterUrlAsId: true, null));
	}

	private void TransformHTMLTemplateToJS(StreamWriter writer)
	{
		XDocument xDocument = base.DocumentXml;
		if (xDocument == null || base.ParseError)
		{
			return;
		}
		try
		{
			XElement firstChildElementWithNodeName = DesignUtilities.GetFirstChildElementWithNodeName(xDocument.Root, "body");
			if (firstChildElementWithNodeName == null)
			{
				string formattedString = Resources.GetFormattedString("ErrorHtmlConversionMissingExpectedChildTag", DesignUtilities.GetXmlLineNumber(xDocument.Root), "body", xDocument.Root.Name.ToString());
				base.ParseError = true;
				AddConversionMessage(new ParseMessage(FileMessageType.Error, "HtmlDesignErrorSearchDisplayTemplateParseException", formattedString));
				return;
			}
			XElement firstChildElementWithNodeName2 = DesignUtilities.GetFirstChildElementWithNodeName(firstChildElementWithNodeName, "script");
			string scriptBlockContent = null;
			if (firstChildElementWithNodeName2 != null)
			{
				scriptBlockContent = firstChildElementWithNodeName2.Value.TrimStart();
				scriptBlockContent = scriptBlockContent.Replace("this.url", string.Format(CultureInfo.InvariantCulture, "\"{0}\"", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(TokenNonEditablePath) }));
			}
			XElement firstChildElementWithNodeName3 = DesignUtilities.GetFirstChildElementWithNodeName(firstChildElementWithNodeName, "div");
			if (firstChildElementWithNodeName3 == null)
			{
				string formattedString2 = Resources.GetFormattedString("ErrorHtmlConversionMissingExpectedChildTag", DesignUtilities.GetXmlLineNumber(firstChildElementWithNodeName), "div", "body");
				base.ParseError = true;
				AddConversionMessage(new ParseMessage(FileMessageType.Error, "HtmlDesignErrorSearchDisplayTemplateParseException", formattedString2));
				return;
			}
			XAttribute xAttribute = firstChildElementWithNodeName3.Attribute("id");
			string idForTemplate = ((xAttribute == null) ? string.Empty : xAttribute.Value);
			XmlReader xmlReader = firstChildElementWithNodeName3.CreateReader();
			xmlReader.MoveToContent();
			string text = xmlReader.ReadInnerXml();
			ULS.SendTraceTag(659547u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "TransformHTMLTemplateToJS: Initial state - {0}", text);
			StringBuilder stringBuilder = new StringBuilder();
			DisplayTemplateTransformer displayTemplateTransformer = new DisplayTemplateTransformer(firstChildElementWithNodeName3);
			displayTemplateTransformer.Transform(stringBuilder, text, base.EditableXmlFileEncoding);
			text = GenerateTemplateFunctionAndRegistrationJS("\nms_outHtml.push(''" + stringBuilder.ToString() + ");\n", idForTemplate, alsoRegisterUrlAsId: true, scriptBlockContent);
			ULS.SendTraceTag(659555u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "GenerateStreamAndSaveToSharePointFile: JS CODE GENERATION COMPLETE - {0}", text);
			writer.Write(text);
		}
		catch (DesignException ex)
		{
			base.ParseError = true;
			AddConversionMessage(new ParseMessage(FileMessageType.Error, "HtmlDesignErrorSearchDisplayTemplateParseException", ex.Message));
		}
		catch (FormatException ex2)
		{
			base.ParseError = true;
			AddConversionMessage(new ParseMessage(FileMessageType.Error, "HtmlDesignErrorSearchDisplayTemplateParseException", ex2.Message));
		}
		catch (ArgumentException ex3)
		{
			base.ParseError = true;
			AddConversionMessage(new ParseMessage(FileMessageType.Error, "HtmlDesignErrorSearchDisplayTemplateParseException", ex3.Message));
		}
		catch (XmlException ex4)
		{
			base.ParseError = true;
			AddConversionMessage(new ParseMessage(FileMessageType.Error, "HtmlDesignNotXmlCompliant", ex4.Message));
		}
	}

	private string GenerateTemplateFunctionAndRegistrationJS(string templateFunctionJSCodeContent, string idForTemplate, bool alsoRegisterUrlAsId, string scriptBlockContent)
	{
		Guid guid = Guid.NewGuid();
		string text = string.Format(CultureInfo.InvariantCulture, "DisplayTemplate_{0}", new object[1] { guid.ToString("N") });
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\r\nfunction {0}(ctx) {{\r\n  var ms_outHtml=[];\r\n  var cachePreviousTemplateData = ctx['DisplayTemplateData'];\r\n  ctx['DisplayTemplateData'] = new Object();\r\n  {0}.DisplayTemplateData = ctx['DisplayTemplateData'];\r\n", new object[1] { text }));
		stringBuilder.Append(GetDisplayTemplateCommonDataScript());
		if (DisplayTemplateType.Filter == templateType)
		{
			stringBuilder.Append(GetDisplayTemplateFilterDataScript());
		}
		else if (DisplayTemplateType.Item == templateType)
		{
			stringBuilder.Append(GetDisplayTemplateItemDataScript());
		}
		stringBuilder.Append(templateFunctionJSCodeContent);
		if (DisplayTemplateType.Item == templateType)
		{
			stringBuilder.Append("\r\n  ctx['ItemValues'] = cachePreviousItemValuesFunction;");
		}
		stringBuilder.Append("\r\n  ctx['DisplayTemplateData'] = cachePreviousTemplateData;\r\n  return ms_outHtml.join('');\r\n}");
		string empty = string.Empty;
		empty += GenerateTemplateRegistrationJS(text, idForTemplate);
		if (alsoRegisterUrlAsId)
		{
			empty += GenerateTemplateRegistrationJS(text, TokenNonEditablePath);
		}
		if (!string.IsNullOrWhiteSpace(scriptBlockContent))
		{
			empty += scriptBlockContent;
		}
		if (!string.IsNullOrWhiteSpace(empty))
		{
			if (!string.IsNullOrWhiteSpace(TokenNonEditablePath))
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "RegisterTemplate_{0}", new object[1] { guid.ToString("N") });
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\r\nfunction {0}() {{\r\n{1}\r\n}}\r\n{0}();\r\nif (typeof(RegisterModuleInit) == \"function\" && typeof(Srch.U.replaceUrlTokens) == \"function\") {{\r\n  RegisterModuleInit(Srch.U.replaceUrlTokens(\"{2}\"), {0});\r\n}}", new object[3]
				{
					text2,
					empty,
					SPHttpUtility.EcmaScriptStringLiteralEncode(TokenNonEditablePath)
				}));
			}
			else
			{
				stringBuilder.Append(empty);
			}
		}
		return stringBuilder.ToString();
	}

	private string GetDisplayTemplateCommonDataScript()
	{
		return string.Format(CultureInfo.CurrentUICulture, "\r\n  ctx['DisplayTemplateData']['TemplateUrl']='{0}';\r\n  ctx['DisplayTemplateData']['TemplateType']='{1}';\r\n  ctx['DisplayTemplateData']['TargetControlType']={2};\r\n  this.DisplayTemplateData = ctx['DisplayTemplateData'];\r\n", new object[3]
		{
			SPHttpUtility.EcmaScriptStringLiteralEncode(TokenNonEditablePath),
			templateType.ToString(),
			GetJSEncodedStringArray(DisplayTemplateFieldId.TargetControlType, ";#")
		});
	}

	private string GetDisplayTemplateFilterDataScript()
	{
		return string.Format(CultureInfo.CurrentUICulture, "\r\n  ctx['DisplayTemplateData']['CompatibleSearchDataTypes']={0};\r\n  ctx['DisplayTemplateData']['CompatibleManagedProperties']={1};\r\n", new object[2]
		{
			GetJSEncodedStringArray(DisplayTemplateFieldId.CompatibleSearchDataTypes, ";#"),
			GetJSEncodedStringArray(DisplayTemplateFieldId.CompatibleManagedProperties, ",")
		});
	}

	private string GetDisplayTemplateItemDataScript()
	{
		return string.Format(CultureInfo.CurrentUICulture, "\r\n  ctx['DisplayTemplateData']['ManagedPropertyMapping']={0};\r\n  var cachePreviousItemValuesFunction = ctx['ItemValues'];\r\n  ctx['ItemValues'] = function(slotOrPropName) {{\r\n    return Srch.ValueInfo.getCachedCtxItemValue(ctx, slotOrPropName)\r\n}};\r\n", new object[1] { GetJSEncodedManagedPropMappingsDict() });
	}

	private string GetJSEncodedStringArray(Guid fieldId, string separatorString)
	{
		string text = "[]";
		try
		{
			string valueToSplit = base.EditableListItem[fieldId] as string;
			return "[" + SplitAndJoinStringArray(valueToSplit, separatorString, ", ", scriptEncodeEachSubString: true) + "]";
		}
		catch (ArgumentException)
		{
			return "[]";
		}
	}

	private static string SplitAndJoinStringArray(string valueToSplit, string separatorString, string joinString, bool scriptEncodeEachSubString)
	{
		string result = string.Empty;
		if (!string.IsNullOrEmpty(valueToSplit))
		{
			string[] separator = new string[1] { separatorString };
			string[] array = valueToSplit.Split(separator, StringSplitOptions.RemoveEmptyEntries);
			if (scriptEncodeEachSubString)
			{
				for (int i = 0; i < array.Length; i = checked(i + 1))
				{
					array[i] = "'" + SPHttpUtility.EcmaScriptStringLiteralEncode(array[i]) + "'";
				}
			}
			result = string.Join(joinString, array);
		}
		return result;
	}

	private string GetJSEncodedManagedPropMappingsDict()
	{
		string result = "{}";
		try
		{
			string text = base.EditableListItem[DisplayTemplateFieldId.ManagedPropertyMapping] as string;
			if (!string.IsNullOrEmpty(text))
			{
				string[] separator = new string[1] { "," };
				string[] array = text.Split(separator, StringSplitOptions.RemoveEmptyEntries);
				result = "{";
				bool flag = true;
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					string[] separator2 = new string[1] { ":" };
					string[] array3 = text2.Split(separator2, StringSplitOptions.RemoveEmptyEntries);
					if (array3.Length > 0)
					{
						if (!flag)
						{
							result += ", ";
						}
						flag = false;
						char[] trimChars = new char[2] { '\'', '"' };
						string input = array3[0].Replace("'", "").Replace("\"", "").Replace("&quot;", "");
						input = Regex.Replace(input, "{[^}]+}", "");
						result = result + "'" + SPHttpUtility.EcmaScriptStringLiteralEncode(input.Trim()) + "':";
						if (array3.Length > 1)
						{
							string text3 = "[" + SplitAndJoinStringArray(array3[1].TrimEnd(trimChars).TrimStart(trimChars), ";", ", ", scriptEncodeEachSubString: true) + "]";
							result += text3;
						}
						else
						{
							result += "null";
						}
					}
				}
				result += "}";
			}
		}
		catch (ArgumentException)
		{
			result = "{}";
		}
		return result;
	}

	private void ValidateDesign()
	{
		_ = base.ParseError;
	}

	private void GenerateStreamAndSaveToNonEditableFile()
	{
		using MemoryStream memoryStream = new MemoryStream();
		using StreamWriter streamWriter = new StreamWriter(memoryStream);
		DesignUtilities.GenerateJSComment(streamWriter, Resources.GetString("SharePointAssociatedComment"));
		TransformHTMLTemplateToJS(streamWriter);
		ValidateDesign();
		GenerateAnyProcessExceptionContent(streamWriter);
		streamWriter.Flush();
		SaveBinaryToNonEditableFile(memoryStream);
	}

	internal static SPContentTypeId GetExpectedEditableContentType(DisplayTemplateType type)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (DisplayTemplateType.Control == type)
		{
			return DisplayTemplateContentTypeId.Control;
		}
		if (DisplayTemplateType.Group == type)
		{
			return DisplayTemplateContentTypeId.Group;
		}
		if (DisplayTemplateType.Item == type)
		{
			return DisplayTemplateContentTypeId.Item;
		}
		if (DisplayTemplateType.Filter == type)
		{
			return DisplayTemplateContentTypeId.Filter;
		}
		return DisplayTemplateContentTypeId.DisplayBase;
	}

	internal override void SyncListItemProperties()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeId val = (SPContentTypeId)base.NonEditableListItem[SPBuiltInFieldId.ContentTypeId];
		SPContentTypeId code = DisplayTemplateContentTypeId.Code;
		if (val == SPContentTypeId.Empty || !((SPContentTypeId)(ref val)).IsChildOf(code) || ((SPContentTypeId)(ref val)).IsChildOf(DisplayTemplateContentTypeId.Control) || ((SPContentTypeId)(ref val)).IsChildOf(DisplayTemplateContentTypeId.Group) || ((SPContentTypeId)(ref val)).IsChildOf(DisplayTemplateContentTypeId.Item) || ((SPContentTypeId)(ref val)).IsChildOf(DisplayTemplateContentTypeId.Filter))
		{
			UpdateListItemField(SPBuiltInFieldId.ContentTypeId, code);
		}
		base.SyncListItemProperties();
		SPContentTypeId editableItemContentType = (SPContentTypeId)base.EditableListItem[SPBuiltInFieldId.ContentTypeId];
		DisplayTemplateType displayTemplateType = FindTemplateType(editableItemContentType);
		UpdateListItemField(DisplayTemplateFieldId.DisplayTemplateLevel, displayTemplateType);
		UpdateLocalizableFields();
	}

	private void UpdateLocalizableFields()
	{
		Guid[] array = localizableFields;
		foreach (Guid guid in array)
		{
			if (!((SPItem)base.NonEditableListItem).Fields.Contains(guid))
			{
				continue;
			}
			string text = base.NonEditableListItem[guid] as string;
			if (!string.IsNullOrEmpty(text) && text.StartsWith("$resources", StringComparison.OrdinalIgnoreCase) && base.NonEditableListItem.ParentList != null && base.NonEditableListItem.ParentList.ParentWeb != null)
			{
				string localizedString = SPUtility.GetLocalizedString(text, (string)null, base.NonEditableListItem.ParentList.ParentWeb.Language);
				if (!string.IsNullOrEmpty(localizedString))
				{
					UpdateListItemField(guid, localizedString);
				}
			}
		}
	}

	internal override string GetNonEditablePath(string editablePath)
	{
		string fileNameWithoutExtension = null;
		if (!CommonUtilities.GetFileNameWithOutExtension(editablePath, new string[2] { ".html", ".htm" }, out fileNameWithoutExtension))
		{
			return null;
		}
		return fileNameWithoutExtension + ".js";
	}

	internal override string GetEditablePath(string nonEditablePath)
	{
		return AssociatedFile.GetEditableHtmlUrl(nonEditablePath);
	}

	internal override List<FileMessage> Messages()
	{
		if (messages == null)
		{
			messages = base.Messages();
		}
		return messages;
	}

	internal override string GetPreviewPath()
	{
		string text;
		if (HasANoPreviewMessages())
		{
			text = PreviewWithStatusPage.GetBlankPreviewSrc();
		}
		else
		{
			if (Messages().Count == 0)
			{
				Messages().Insert(0, new GenericMessage(FileMessageType.None, Resources.GetString("HtmlDesignPreviewDisplayTemplateStatusMessage")));
			}
			text = base.SpecifiedPreviewUrl;
			if (text == null)
			{
				Messages().Add(new GenericMessage(FileMessageType.None, Resources.GetString("HtmlDesignPreviewDisplayTemplateNoPreviewUrl")));
				text = PreviewWithStatusPage.GetBlankPreviewSrc();
			}
			else
			{
				try
				{
					string text2 = TaxonomyNavigation.GetPageUrlForFriendlyUrl(base.Web.Site, text);
					if (string.IsNullOrEmpty(text2))
					{
						text2 = text;
					}
					SPWeb val = base.Web.Site.OpenWeb(text2, false);
					SPListItem listItem;
					try
					{
						listItem = val.GetListItem(text2);
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
					if (listItem == null)
					{
						text = CommonUtilities.ConvertToAbsoluteUrl(base.Web.ServerRelativeUrl, base.Web.Site);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2376866u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Checking preview URL is exist : {0}", ex.Message);
					text = CommonUtilities.ConvertToAbsoluteUrl(base.Web.ServerRelativeUrl, base.Web.Site);
				}
			}
		}
		return text;
	}
}
