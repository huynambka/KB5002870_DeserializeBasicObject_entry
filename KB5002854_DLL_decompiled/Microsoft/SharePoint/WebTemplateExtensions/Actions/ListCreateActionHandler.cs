using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebTemplateExtensions.Model;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.WebTemplateExtensions.Actions;

internal class ListCreateActionHandler : BaseActionHandler
{
	private const string SUBACTION_SETTITLE = "setTitle";

	private const string SUBACTION_SETDESCRIPTION = "setDescription";

	private const string SUBACTION_ADDCOLUMN = "addSPField";

	private const string SUBACTION_DELETECOLUMN = "deleteSPField";

	private const string SUBACTION_ADDCONTENTTYPE = "addContentType";

	private const string SUBACTION_REMOVECONTENTTYPE = "removeContentType";

	private const string SUBACTION_SETFIELDCUSTOMFORMATTER = "setSPFieldCustomFormatter";

	private const string SUBACTION_ADDVIEW = "addSPView";

	private const string SUBACTION_REMOVEVIEW = "removeSPView";

	private const string SUBACTION_ADDSITECOLUMN = "addSiteColumn";

	private const string SUBACTION_ADDCOLUMNXML = "addSPFieldXml";

	private const string SUBACTION_ASSOCIATEFIELDCUSTOMIZER = "associateFieldCustomizer";

	private const string SUBACTION_ASSOCIATELISTVIEWCOMMANDSET = "associateListViewCommandSet";

	private const string SUBACTIONS_KEY = "subactions";

	private const string JTOKEN__VERB_KEY = "verb";

	private const string TITLE_KEY = "title";

	private const string DESCRIPTION_KEY = "description";

	private const string CONTENTTYPE_NAME_KEY = "name";

	private const string LIST_NAME_KEY = "listName";

	private const string FIELD_DISPLAY_NAME_KEY = "displayName";

	private const string FIELD_INTERNAL_NAME_KEY = "internalName";

	private const string JSON_FORMATTER_FIELD_DISPLAY_NAME_KEY = "fieldDisplayName";

	private const string FIELDTYPE_KEY = "fieldType";

	private const string FIELD_IS_REQUIRED_KEY = "isRequired";

	private const string FIELD_ADDTODEFAULTVIEW_KEY = "addToDefaultView";

	private const string FIELD_ENFORCEUNIQUE_KEY = "enforceUnique";

	private const string DELETE_FIELD_NAME_KEY = "displayName";

	private const string FIELD_FORMATTER_JSON_KEY = "formatterJSON";

	private const string FIELD_NAME_KEY = "name";

	private const string FIELD_SCHEMA_XML_KEY = "schemaXml";

	private const string VIEW_NAME_KEY = "name";

	private const string VIEW_FIELDS_KEY = "viewFields";

	private const string VIEW_QUERY_KEY = "query";

	private const string VIEW_ROW_LIMIT_KEY = "rowLimit";

	private const string VIEW_IS_PAGED_KEY = "isPaged";

	private const string VIEW_MAKE_DEFAULT_KEY = "makeDefault";

	private const string VIEW_SCOPE_KEY = "scope";

	private const string VIEW_DISPLAY_NAME_KEY = "displayName";

	private const string CLIENT_SIDE_COMPONENT_PROPERTIES_KEY = "clientSideComponentProperties";

	private const string CLIENT_SIDE_COMPONENT_ID_KEY = "clientSideComponentId";

	private const string SPFX_EXTENSION_TITLE_KEY = "title";

	private const string SPFX_EXTENSION_LOCATION_KEY = "location";

	private const string FIELD_SCHEMA_XML_NAME_KEY = "Name";

	private ScriptAction _action;

	protected SPList _listContext;

	protected readonly ISet<SPListTemplateType> _allowedListTemplateTypes = new HashSet<SPListTemplateType>();

	private static readonly Guid AllowAssociateFieldCustomizerActionKillSwitch = new Guid("40086834-83e6-4fe2-a1f1-423ad6e570fe");

	private static readonly Guid AllowAssociateListViewCommandSetActionKillSwitch = new Guid("117219e7-776d-47a9-94f1-70abeb782002");

	private static readonly Guid EnableContentTypesKillSwitch = new Guid("0b25eb45-a5e0-44a3-9aba-e8decce9be02");

	public override string Verb => "createSPList";

	public override bool IsWebReusable => true;

	public virtual int? TemplateType
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Invalid comparison between Unknown and I4
			JToken val = SafelyGetToken(_action, "templateType");
			if (val != null && (int)val.Type == 6)
			{
				return val.ToObject<int>();
			}
			return null;
		}
	}

	public ListCreateActionHandler(ActionHandlerParameters parameters)
		: base(parameters)
	{
		_allowedListTemplateTypes.Add(SPListTemplateType.GenericList);
		_allowedListTemplateTypes.Add(SPListTemplateType.DocumentLibrary);
		_allowedListTemplateTypes.Add(SPListTemplateType.Survey);
		_allowedListTemplateTypes.Add(SPListTemplateType.Links);
		_allowedListTemplateTypes.Add(SPListTemplateType.Announcements);
		_allowedListTemplateTypes.Add(SPListTemplateType.Contacts);
		_allowedListTemplateTypes.Add(SPListTemplateType.Events);
		_allowedListTemplateTypes.Add(SPListTemplateType.Tasks);
		_allowedListTemplateTypes.Add(SPListTemplateType.DiscussionBoard);
		_allowedListTemplateTypes.Add(SPListTemplateType.PictureLibrary);
		_allowedListTemplateTypes.Add(SPListTemplateType.IssueTracking);
	}

	public override ICollection<string> GetStages(ScriptAction action)
	{
		TryToObject<string>(SafelyGetToken(action, "listName"), out var objectOfDesiredType);
		string text = LocalizedString("WebTemplateExtensionsFeature_Desc_ListCreate", string.IsNullOrEmpty(objectOfDesiredType) ? string.Empty : objectOfDesiredType);
		JToken val = SafelyGetToken(action, "subactions");
		if (val == null)
		{
			return new string[1] { text };
		}
		IEnumerable<string> collection = new string[1] { text }.Concat(from v in (IEnumerable<JToken>)val
			let verb = v[(object)"verb"]
			where verb != null
			let verbStr = verb.ToObject<string>()
			let stageName = _getLocalizedStageName(v, verbStr)
			where stageName != null
			select stageName);
		return new List<string>(collection);
	}

	protected override IEnumerable<StageExecutionOutcome> onExecute(SPWeb web, ScriptAction action, IDictionary<Guid, string> binaryDataDict)
	{
		_action = action;
		_listContext = null;
		using SPReliabilityMonitor actionMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction", TaggingUtilities.ReserveTag(22111424u), TaggingUtilities.ReserveTag(22111425u), TaggingUtilities.ReserveTag(22111426u));
		yield return CreateListIfNotExist(web, action);
		JToken subactions = SafelyGetToken(action, "subactions");
		if (subactions == null)
		{
			yield break;
		}
		IEnumerable<JToken> verbs = ((IEnumerable<JToken>)subactions).Where((JToken val) => val[(object)"verb"] != null);
		foreach (JToken verb in verbs)
		{
			if (_listContext == null)
			{
				yield return CommonOutcomes(PrefabOutcomes.NOOP);
				continue;
			}
			if (!GetOptionalParameter<string>("verb", verb, out var verbKey, bThrow: false))
			{
				ULS.SendTraceTag(22603918u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skipped over verb that is of the wrong type");
				continue;
			}
			switch (verbKey)
			{
			case "setTitle":
				yield return SetTitle(verb);
				break;
			case "setDescription":
				yield return SetDescription(verb);
				break;
			case "addSPField":
				yield return AddField(verb);
				break;
			case "deleteSPField":
				yield return DeleteField(verb);
				break;
			case "addSPFieldXml":
				yield return AddFieldXml(verb);
				break;
			case "addSiteColumn":
				yield return AddSiteColumn(verb);
				break;
			case "addContentType":
				yield return AddOrRemoveContentType(web, verb, isRemove: false);
				break;
			case "removeContentType":
				yield return AddOrRemoveContentType(web, verb, isRemove: true);
				break;
			case "setSPFieldCustomFormatter":
				yield return SetFieldCustomFormatter(verb);
				break;
			case "associateFieldCustomizer":
				yield return AssociateFieldCustomizer(verb);
				break;
			case "associateListViewCommandSet":
				yield return AssociateListViewCommandSet(verb);
				break;
			case "addSPView":
				yield return AddView(verb);
				break;
			case "removeSPView":
				yield return RemoveView(verb);
				break;
			default:
				ULS.SendTraceTag(22603919u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Skipped over unrecognized verb: {0}", verbKey);
				break;
			}
		}
		actionMonitor.Success();
	}

	protected virtual StageExecutionOutcome CreateListIfNotExist(SPWeb web, ScriptAction action)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_CreateListIfNotExist", TaggingUtilities.ReserveTag(22603920u), TaggingUtilities.ReserveTag(22603921u), TaggingUtilities.ReserveTag(22603922u));
		JToken val = SafelyGetToken(_action, "listName");
		if (val == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179164u), "Missing argument listName");
			return CommonOutcomes(PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
		}
		if (!TryToObject<string>(val, out var objectOfDesiredType) || string.IsNullOrEmpty(objectOfDesiredType))
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25179165u), "Incorrect type listName");
			return CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
		}
		int? templateType = TemplateType;
		if (!templateType.HasValue)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22603923u), "template type is null");
			return CommonOutcomes(PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
		}
		if (!Enum.TryParse<SPListTemplateType>(templateType.ToString(), out var result) || !_allowedListTemplateTypes.Contains(result))
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22603924u), "unsupported list template type");
			return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, LocalizedString("WebTemplateExtensionsFeature_ListCreate_UnsupportedTemplateType"));
		}
		SPList listByName = web.Lists.GetListByName(objectOfDesiredType, bThrowException: false);
		if (listByName == null)
		{
			try
			{
				Guid guid = web.Lists.Add(objectOfDesiredType, "", result);
				SPList byId = web.Lists.GetById(guid);
				if (byId == null)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22603925u), $"Unable to find newly created list with guid {guid}");
					return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
				}
				_listContext = byId;
				sPReliabilityMonitor.Success();
				return CommonOutcomes(PrefabOutcomes.SUCCESS);
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22603926u), ex);
				return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
			}
		}
		sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22603927u), "List already exists");
		_listContext = listByName;
		return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.NoOp, LocalizedString("WebTemplateExtensionsFeature_List_AlreadyExist", objectOfDesiredType));
	}

	protected virtual StageExecutionOutcome SetTitle(JToken subaction)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Invalid comparison between Unknown and I4
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_SetTitle", TaggingUtilities.ReserveTag(22603928u), TaggingUtilities.ReserveTag(22603929u), TaggingUtilities.ReserveTag(22603930u));
		if (subaction[(object)"title"] == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22603931u), "Not all required arguments present.");
			return CommonOutcomes(PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
		}
		if ((int)subaction[(object)"title"].Type != 8)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22603932u), "arguments are not of the right type");
			return CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
		}
		string text = subaction[(object)"title"].ToObject<string>();
		if (string.IsNullOrEmpty(text))
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22603933u), "SetTitle sub action verb had an empty or null title");
			return CommonOutcomes(PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
		}
		_listContext.Title = text;
		try
		{
			_listContext.Update();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22603934u), ex);
			return CommonOutcomes(PrefabOutcomes.SOMETHING_WENT_WRONG);
		}
		sPReliabilityMonitor.Success();
		return CommonOutcomes(PrefabOutcomes.SUCCESS);
	}

	protected virtual StageExecutionOutcome SetDescription(JToken subaction)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_SetDescription", TaggingUtilities.ReserveTag(22603935u), TaggingUtilities.ReserveTag(22603936u), TaggingUtilities.ReserveTag(22603937u));
		try
		{
			string parameter = GetParameter<string>("description", subaction);
			_listContext.Description = parameter ?? string.Empty;
			_listContext.Update();
		}
		catch (ActionArgumentException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22603938u), ex);
			return ex.Outcome;
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22603969u), ex2);
			return CommonOutcomes(PrefabOutcomes.SOMETHING_WENT_WRONG);
		}
		sPReliabilityMonitor.Success();
		return CommonOutcomes(PrefabOutcomes.SUCCESS);
	}

	protected virtual StageExecutionOutcome SetFieldCustomFormatter(JToken subaction)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Invalid comparison between Unknown and I4
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_SetFieldCustomFormatter", TaggingUtilities.ReserveTag(24949834u), TaggingUtilities.ReserveTag(24949835u), TaggingUtilities.ReserveTag(24949836u));
		if (subaction[(object)"fieldDisplayName"] == null || subaction[(object)"formatterJSON"] == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24949837u), "Not all required arguments present.");
			return CommonOutcomes(PrefabOutcomes.NOT_ALL_ARGUMENTS_PRESENT);
		}
		if ((int)subaction[(object)"fieldDisplayName"].Type != 8)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24949838u), "arguments are not of the right type");
			return CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
		}
		string strName = subaction[(object)"fieldDisplayName"].ToObject<string>();
		string customFormatter = ((object)subaction[(object)"formatterJSON"]).ToString();
		try
		{
			SPField field = _listContext.Fields.GetField(strName);
			if (field.HasExternalDataSource)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24949839u), "Field has external data source");
				return CommonOutcomes(PrefabOutcomes.SOMETHING_WENT_WRONG);
			}
			field.CustomFormatter = customFormatter;
			field.Update();
			sPReliabilityMonitor.Success();
			return CommonOutcomes(PrefabOutcomes.SUCCESS);
		}
		catch (ArgumentException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24949840u), ex);
			return CommonOutcomes(PrefabOutcomes.SOMETHING_WENT_WRONG);
		}
	}

	protected virtual StageExecutionOutcome AssociateFieldCustomizer(JToken subaction)
	{
		if (!SPKillSwitch.IsActivated(AllowAssociateFieldCustomizerActionKillSwitch, "4/16/2018", "AllowAssociateFieldCustomizerAction"))
		{
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_AssociateFieldCustomizer", TaggingUtilities.ReserveTag(36828444u), TaggingUtilities.ReserveTag(36828445u), TaggingUtilities.ReserveTag(36828446u)))
			{
				try
				{
					GetOptionalParameter<string>("clientSideComponentProperties", subaction, out var result);
					string stringParameter = GetStringParameter("internalName", subaction);
					Guid guidParameter = GetGuidParameter("clientSideComponentId", subaction);
					SPField fieldByInternalName = _listContext.Fields.GetFieldByInternalName(stringParameter);
					if (fieldByInternalName.HasExternalDataSource)
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36828447u), "Field has external data source");
						return CommonOutcomes(PrefabOutcomes.SOMETHING_WENT_WRONG);
					}
					fieldByInternalName.ClientSideComponentId = guidParameter;
					if (!string.IsNullOrEmpty(result))
					{
						fieldByInternalName.ClientSideComponentProperties = result;
					}
					fieldByInternalName.Update();
					sPReliabilityMonitor.Success();
					return CommonOutcomes(PrefabOutcomes.SUCCESS);
				}
				catch (ActionArgumentException ex)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36828448u), ex);
					return ex.Outcome;
				}
				catch (ArgumentException ex2)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36828449u), ex2);
					return BaseActionHandler.CreateResourceMissingOutcome(base.UICulture, "internalName");
				}
				catch (Exception ex3)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36828450u), ex3);
					return CommonOutcomes(PrefabOutcomes.SOMETHING_WENT_WRONG);
				}
			}
		}
		return CommonOutcomes(PrefabOutcomes.SOMETHING_WENT_WRONG);
	}

	protected virtual StageExecutionOutcome AssociateListViewCommandSet(JToken subaction)
	{
		if (!SPKillSwitch.IsActivated(AllowAssociateListViewCommandSetActionKillSwitch, "4/16/2018", "AllowAssociateListViewCommandSetAction"))
		{
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_AssociateListViewCommandSet", TaggingUtilities.ReserveTag(36828451u), TaggingUtilities.ReserveTag(36828480u), TaggingUtilities.ReserveTag(36828481u)))
			{
				try
				{
					GetOptionalParameter<string>("clientSideComponentProperties", subaction, out var result);
					string stringParameter = GetStringParameter("title", subaction);
					string stringParameter2 = GetStringParameter("location", subaction);
					Guid guidParameter = GetGuidParameter("clientSideComponentId", subaction);
					SPUserCustomActionCollection userCustomActions = _listContext.UserCustomActions;
					SPUserCustomAction sPUserCustomAction = null;
					foreach (SPUserCustomAction item in (IEnumerable<SPUserCustomAction>)userCustomActions)
					{
						if (item.ClientSideComponentId == guidParameter)
						{
							sPUserCustomAction = item;
							break;
						}
					}
					if (sPUserCustomAction == null)
					{
						sPUserCustomAction = userCustomActions.Add();
						sPUserCustomAction.ClientSideComponentId = guidParameter;
					}
					sPUserCustomAction.Title = stringParameter;
					sPUserCustomAction.Location = stringParameter2;
					sPUserCustomAction.ClientSideComponentProperties = result;
					sPUserCustomAction.Update();
					sPReliabilityMonitor.Success();
					return CommonOutcomes(PrefabOutcomes.SUCCESS);
				}
				catch (ActionArgumentException ex)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36828482u), ex);
					return ex.Outcome;
				}
				catch (ArgumentException ex2)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36828483u), ex2);
					return CommonOutcomes(PrefabOutcomes.SOMETHING_WENT_WRONG);
				}
				catch (Exception ex3)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36828484u), ex3);
					return CommonOutcomes(PrefabOutcomes.SOMETHING_WENT_WRONG);
				}
			}
		}
		return CommonOutcomes(PrefabOutcomes.SOMETHING_WENT_WRONG);
	}

	protected virtual StageExecutionOutcome AddField(JToken subaction)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_ParseAddField", TaggingUtilities.ReserveTag(36443783u), TaggingUtilities.ReserveTag(36443784u), TaggingUtilities.ReserveTag(36443785u));
		try
		{
			string stringParameter = GetStringParameter("displayName", subaction);
			string stringParameter2 = GetStringParameter("fieldType", subaction);
			bool parameter = GetParameter<bool>("isRequired", subaction);
			GetOptionalParameter<bool>("addToDefaultView", subaction, out var result);
			GetOptionalParameter<bool>("enforceUnique", subaction, out var result2);
			if (!GetOptionalParameter<string>("internalName", subaction, out var result3) || string.IsNullOrEmpty(result3))
			{
				result3 = stringParameter;
			}
			StageExecutionOutcome result4 = AddColumnInternal(stringParameter2, result3, stringParameter, parameter, result, _listContext, result2, null, _listContext.Fields, base.UICulture);
			sPReliabilityMonitor.Success();
			return result4;
		}
		catch (ActionArgumentException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36500894u), ex);
			return ex.Outcome;
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36500895u), ex2);
			return CommonOutcomes(PrefabOutcomes.SOMETHING_WENT_WRONG);
		}
	}

	protected virtual StageExecutionOutcome AddSiteColumn(JToken subaction)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_AddSiteColumn", TaggingUtilities.ReserveTag(36513825u), TaggingUtilities.ReserveTag(36513826u), TaggingUtilities.ReserveTag(36513827u));
		try
		{
			string stringParameter = GetStringParameter("internalName", subaction);
			GetOptionalParameter<bool>("addToDefaultView", subaction, out var result);
			SPField fieldByInternalName = _listContext.ParentWeb.Fields.GetFieldByInternalName(stringParameter);
			bool flag = false;
			bool actionTaken = false;
			if (!_listContext.Fields.Contains(fieldByInternalName.Id))
			{
				_listContext.Fields.Add(fieldByInternalName);
				_listContext.Update();
				flag = true;
			}
			if (result && !AddFieldToDefaultView(_listContext, fieldByInternalName, base.UICulture, sPReliabilityMonitor, TaggingUtilities.ReserveTag(36513856u), out actionTaken, out var result2))
			{
				return result2;
			}
			sPReliabilityMonitor.Success();
			if (flag || actionTaken)
			{
				return CommonOutcomes(PrefabOutcomes.SUCCESS);
			}
			return CommonOutcomes(PrefabOutcomes.NOOP);
		}
		catch (ActionArgumentException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36513857u), ex);
			return ex.Outcome;
		}
		catch (ArgumentException ex2)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36513858u), ex2);
			return BaseActionHandler.CreateResourceMissingOutcome(base.UICulture, "internalName");
		}
	}

	protected virtual StageExecutionOutcome DeleteField(JToken subaction)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_RemoveField", TaggingUtilities.ReserveTag(22603980u), TaggingUtilities.ReserveTag(22603981u), TaggingUtilities.ReserveTag(22603982u));
		try
		{
			string stringParameter = GetStringParameter("displayName", subaction);
			_listContext.Fields.Delete(stringParameter);
		}
		catch (ActionArgumentException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22603984u), ex);
			return ex.Outcome;
		}
		catch (ArgumentException)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22603985u), "Column does not exist");
			return CommonOutcomes(PrefabOutcomes.NOOP);
		}
		catch (SPException ex3)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22603986u), ex3);
			return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, LocalizedString("WebTemplateExtensionsFeature_RemoveField_ReadOnlyError"));
		}
		catch (InvalidOperationException ex4)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22603987u), ex4);
			return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, LocalizedString("WebTemplateExtensionsFeature_RemoveField_InvalidOperationError"));
		}
		catch (Exception ex5)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22603988u), ex5);
			return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
		}
		sPReliabilityMonitor.Success();
		return CommonOutcomes(PrefabOutcomes.SUCCESS);
	}

	protected virtual StageExecutionOutcome AddOrRemoveContentType(SPWeb web, JToken subaction, bool isRemove)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_AddOrRemoveContentType", TaggingUtilities.ReserveTag(23951173u), TaggingUtilities.ReserveTag(23951174u), TaggingUtilities.ReserveTag(23951175u));
		try
		{
			ULS.SendTraceTag(23951176u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ListCreateActionHandler.AddOrRemoveContentType. isRemove = " + isRemove);
			string stringParameter = GetStringParameter("name", subaction);
			if (isRemove)
			{
				SPContentType sPContentType = _listContext.ContentTypes[stringParameter];
				if (sPContentType == null)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23951179u), "Content type not found");
					return CommonOutcomes(PrefabOutcomes.NOOP);
				}
				try
				{
					_listContext.ContentTypes.Delete(sPContentType.Id);
				}
				catch (ArgumentOutOfRangeException ex)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23951180u), ex);
					return CommonOutcomes(PrefabOutcomes.NOOP);
				}
				catch (Exception ex2)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23951181u), ex2);
					return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
				}
				sPReliabilityMonitor.Success();
				return CommonOutcomes(PrefabOutcomes.SUCCESS);
			}
			SPContentType sPContentType2 = web.ContentTypes[stringParameter];
			if (sPContentType2 == null)
			{
				return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, LocalizedString("WebTemplateExtensionsFeature_ContentType_NotFound"));
			}
			if (_listContext.ContentTypes[stringParameter] != null)
			{
				return CommonOutcomes(PrefabOutcomes.NOOP);
			}
			try
			{
				_listContext.ContentTypes.Add(sPContentType2);
				if (!SPKillSwitch.IsActivated(EnableContentTypesKillSwitch, "4/17/2018", "EnableContentTypes") && !_listContext.ContentTypesEnabled)
				{
					_listContext.ContentTypesEnabled = true;
					_listContext.Update();
				}
			}
			catch (Exception ex3)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23951182u), ex3);
				return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
			}
			sPReliabilityMonitor.Success();
			return CommonOutcomes(PrefabOutcomes.SUCCESS);
		}
		catch (ActionArgumentException ex4)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23951178u), ex4);
			return ex4.Outcome;
		}
		catch (Exception ex5)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36500896u), ex5);
			return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
		}
	}

	protected virtual StageExecutionOutcome AddView(JToken subaction)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_AddView", TaggingUtilities.ReserveTag(36455638u), TaggingUtilities.ReserveTag(36455639u), TaggingUtilities.ReserveTag(36455640u), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_AddView);
		try
		{
			string stringParameter = GetStringParameter("name", subaction);
			string stringParameter2 = GetStringParameter("query", subaction, allowNull: false, allowEmpty: true);
			GetOptionalParameter<bool>("makeDefault", subaction, out var result);
			bool parameter = GetParameter<bool>("isPaged", subaction);
			GetOptionalParameter<string>("displayName", subaction, out var result2);
			SPViewScope result3 = SPViewScope.Default;
			string result4;
			bool optionalParameter = GetOptionalParameter<string>("scope", subaction, out result4);
			if (optionalParameter && !Enum.TryParse<SPViewScope>(result4, out result3))
			{
				throw new ActionArgumentException(CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE));
			}
			string[] parameter2 = GetParameter<string[]>("viewFields", subaction, allowNull: false);
			if (parameter2.Length > 30)
			{
				throw new ActionArgumentException(CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE));
			}
			int parameter3 = GetParameter<int>("rowLimit", subaction);
			if (parameter3 < 1)
			{
				throw new ActionArgumentException(CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE));
			}
			uint num = (uint)parameter3;
			bool flag = false;
			bool flag2 = false;
			SPViewCollection views = _listContext.Views;
			SPView sPView = null;
			try
			{
				sPView = views[stringParameter];
			}
			catch (Exception ex)
			{
				if (ex.HResult != -2147024809)
				{
					throw;
				}
			}
			if (sPView == null)
			{
				StringCollection stringCollection = new StringCollection();
				stringCollection.AddRange(parameter2);
				sPView = views.Add(stringParameter, stringCollection, stringParameter2, num, parameter, result);
				flag2 = true;
			}
			else
			{
				SPViewFieldCollection viewFields = sPView.ViewFields;
				string[] array = parameter2;
				foreach (string text in array)
				{
					if (!viewFields.Exists(text))
					{
						viewFields.Add(text);
						flag = true;
					}
				}
				if (!string.Equals(sPView.Query, stringParameter2))
				{
					sPView.Query = stringParameter2;
					flag = true;
				}
				if (sPView.RowLimit != num)
				{
					sPView.RowLimit = num;
					flag = true;
				}
				if (sPView.Paged != parameter)
				{
					sPView.Paged = parameter;
					flag = true;
				}
				if (result && !sPView.DefaultView)
				{
					sPView.DefaultView = true;
					flag = true;
				}
			}
			if (optionalParameter && sPView.Scope != result3)
			{
				sPView.Scope = result3;
				flag = true;
			}
			if (!string.IsNullOrEmpty(result2) && !string.Equals(sPView.Title, result2))
			{
				sPView.Title = result2;
				flag = true;
			}
			if (flag)
			{
				sPView.Update();
			}
			sPReliabilityMonitor.Success();
			if (flag || flag2)
			{
				return CommonOutcomes(PrefabOutcomes.SUCCESS);
			}
			return CommonOutcomes(PrefabOutcomes.NOOP);
		}
		catch (ActionArgumentException ex2)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36455641u), ex2);
			return ex2.Outcome;
		}
		catch (Exception ex3)
		{
			if (ex3.HResult == -2147024809)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36455642u), ex3);
				return CommonOutcomes(PrefabOutcomes.ARGUMENTS_ARE_OF_WRONG_TYPE);
			}
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36455643u), ex3);
			return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
		}
	}

	protected virtual StageExecutionOutcome RemoveView(JToken subaction)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_RemoveView", TaggingUtilities.ReserveTag(36455644u), TaggingUtilities.ReserveTag(36455645u), TaggingUtilities.ReserveTag(36455646u), SPComponentId.WebTemplateExtensions, SPFeatureId.WebTemplateExtensions, SPOperationId.STS_WebTemplateExtensions_RemoveView);
		try
		{
			string stringParameter = GetStringParameter("name", subaction);
			SPView sPView = null;
			try
			{
				sPView = _listContext.Views[stringParameter];
			}
			catch (Exception ex)
			{
				if (ex.HResult == -2147024809)
				{
					sPReliabilityMonitor.Success();
					return CommonOutcomes(PrefabOutcomes.NOOP);
				}
				throw;
			}
			if (sPView.DefaultView)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36455647u), "RemoveView: Cannot remove default view");
				return CommonOutcomes(PrefabOutcomes.SOMETHING_WENT_WRONG);
			}
			sPView.Delete();
			sPReliabilityMonitor.Success();
			return CommonOutcomes(PrefabOutcomes.SUCCESS);
		}
		catch (ActionArgumentException ex2)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36455648u), ex2);
			return ex2.Outcome;
		}
		catch (Exception ex3)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36455649u), ex3);
			return CommonOutcomes(PrefabOutcomes.UNEXPECTED);
		}
	}

	private string _getLocalizedStageName(JToken verb, string stageName)
	{
		if (stageName == "setDescription")
		{
			return LocalizedString("WebTemplateExtensionsFeature_Desc_SetListDescription");
		}
		if (stageName == "addSPFieldXml")
		{
			string text = null;
			if (GetOptionalParameter<string>("schemaXml", verb, out var result, bThrow: false) && !string.IsNullOrEmpty(result))
			{
				text = GetInternalNameFromFieldXml(result);
			}
			return LocalizedString("WebTemplateExtensionsFeature_Desc_AddFieldToListXML", text ?? string.Empty);
		}
		string key;
		string stringKey;
		switch (stageName)
		{
		case "addSPField":
			key = "displayName";
			stringKey = "WebTemplateExtensionsFeature_Desc_AddColumn";
			break;
		case "deleteSPField":
			key = "displayName";
			stringKey = "WebTemplateExtensionsFeature_Desc_RemoveColumn";
			break;
		case "addSiteColumn":
			key = "internalName";
			stringKey = "WebTemplateExtensionsFeature_Desc_AddSiteColumnToList";
			break;
		case "setTitle":
			key = "title";
			stringKey = "WebTemplateExtensionsFeature_Desc_SetListTitle";
			break;
		case "addContentType":
			key = "name";
			stringKey = "WebTemplateExtensionsFeature_Desc_AddListContentType";
			break;
		case "removeContentType":
			key = "name";
			stringKey = "WebTemplateExtensionsFeature_Desc_RemoveListContentType";
			break;
		case "setSPFieldCustomFormatter":
			key = "fieldDisplayName";
			stringKey = "WebTemplateExtensionsFeature_Desc_SetFieldCustomFormatter";
			break;
		case "associateFieldCustomizer":
			key = "internalName";
			stringKey = "WebTemplateExtensionsFeature_Desc_AssociateFieldCustomizer";
			break;
		case "associateListViewCommandSet":
			key = "title";
			stringKey = "WebTemplateExtensionsFeature_Desc_AssociateListViewCommandSet";
			break;
		case "addSPView":
			key = "name";
			stringKey = "WebTemplateExtensionsFeature_Desc_AddView";
			break;
		case "removeSPView":
			key = "name";
			stringKey = "WebTemplateExtensionsFeature_Desc_RemoveView";
			break;
		default:
			return null;
		}
		GetOptionalParameter<string>(key, verb, out var result2, bThrow: false);
		return LocalizedString(stringKey, result2 ?? string.Empty);
	}

	internal static StageExecutionOutcome AddColumnInternal(string strFieldType, string internalName, string displayName, bool isRequired, bool addToDefaultView, SPList list, bool enforceUnique, string group, SPFieldCollection fieldCollection, CultureInfo uiCulture)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_AddField", TaggingUtilities.ReserveTag(22603970u), TaggingUtilities.ReserveTag(22603971u), TaggingUtilities.ReserveTag(22603972u));
		try
		{
			SPFieldType result;
			bool flag = Enum.TryParse<SPFieldType>(strFieldType, ignoreCase: true, out result);
			SPField sPField = null;
			if (!flag || (result != SPFieldType.Text && result != SPFieldType.Note && result != SPFieldType.Number && result != SPFieldType.Boolean && result != SPFieldType.User && result != SPFieldType.DateTime))
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22603975u), $"Field type {strFieldType} is unsupported.");
				return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, string.Format(BaseActionHandler.LocalizedString(uiCulture, "WebTemplateExtensionsFeature_AddField_UnsupportedFieldType")));
			}
			try
			{
				sPField = fieldCollection.GetFieldByInternalName(internalName);
			}
			catch (ArgumentException)
			{
			}
			bool flag2 = false;
			if (sPField == null)
			{
				string strName = fieldCollection.Add(internalName, result, isRequired);
				sPField = fieldCollection.GetField(strName);
				flag2 = true;
			}
			if (!string.IsNullOrEmpty(displayName) || !string.IsNullOrEmpty(group) || enforceUnique)
			{
				try
				{
					if (!string.IsNullOrEmpty(displayName) && sPField.Title != displayName)
					{
						sPField.Title = displayName;
					}
					if (!string.IsNullOrEmpty(group) && sPField.Group != group)
					{
						sPField.Group = group;
					}
					if (enforceUnique)
					{
						sPField.Indexed = true;
						sPField.EnforceUniqueValues = true;
					}
					sPField.Update();
					flag2 = true;
				}
				catch (Exception ex2)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36443786u), ex2);
					return new StageExecutionOutcome(StageExecutionOutcome.Outcomes.SucceededWithException, BaseActionHandler.LocalizedString(uiCulture, "WebTemplateExtensionsFeature_AddField_UpdateSettingsException"));
				}
			}
			bool actionTaken = false;
			if (addToDefaultView && !AddFieldToDefaultView(list, sPField, uiCulture, sPReliabilityMonitor, TaggingUtilities.ReserveTag(36443787u), out actionTaken, out var result2))
			{
				return result2;
			}
			sPReliabilityMonitor.Success();
			if (flag2 || actionTaken)
			{
				return BaseActionHandler.GetCommonOutcome(PrefabOutcomes.SUCCESS, uiCulture);
			}
			return BaseActionHandler.GetCommonOutcome(PrefabOutcomes.NOOP, uiCulture);
		}
		catch (Exception ex3)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36443788u), ex3);
			return BaseActionHandler.GetCommonOutcome(PrefabOutcomes.UNEXPECTED, uiCulture);
		}
	}

	internal static bool AddFieldToDefaultView(SPList list, SPField field, CultureInfo uiCulture, SPReliabilityMonitor monitor, uint failureTag, out bool actionTaken, out StageExecutionOutcome result)
	{
		result = null;
		actionTaken = false;
		try
		{
			SPView defaultView = list.DefaultView;
			SPViewFieldCollection viewFields = defaultView.ViewFields;
			if (!viewFields.Exists(field.InternalName))
			{
				viewFields.Add(field);
				defaultView.Update();
				actionTaken = true;
			}
		}
		catch (Exception ex)
		{
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(failureTag), ex);
			result = new StageExecutionOutcome(StageExecutionOutcome.Outcomes.SucceededWithException, BaseActionHandler.LocalizedString(uiCulture, "WebTemplateExtensionsFeature_AddField_AddToDefaultViewException"));
			return false;
		}
		return true;
	}

	protected virtual StageExecutionOutcome AddFieldXml(JToken subaction)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WTE_ListCreateIfNotExistAction_AddFieldXml", TaggingUtilities.ReserveTag(36513859u), TaggingUtilities.ReserveTag(36513860u), TaggingUtilities.ReserveTag(36513861u));
		try
		{
			GetOptionalParameter<bool>("addToDefaultView", subaction, out var result);
			string stringParameter = GetStringParameter("schemaXml", subaction);
			string internalNameFromFieldXml = GetInternalNameFromFieldXml(stringParameter);
			if (string.IsNullOrEmpty(internalNameFromFieldXml))
			{
				throw new ActionArgumentException(new StageExecutionOutcome(StageExecutionOutcome.Outcomes.Failed, LocalizedString("WebTemplateExtensionsFeature_Desc_AddFieldToListXMLInvalid")));
			}
			SPField sPField = null;
			try
			{
				sPField = _listContext.Fields.GetFieldByInternalName(internalNameFromFieldXml);
			}
			catch (ArgumentException)
			{
			}
			if (sPField == null)
			{
				_listContext.Fields.AddFieldAsXml(stringParameter, result, SPAddFieldOptions.AddFieldInternalNameHint);
				sPReliabilityMonitor.Success();
				return CommonOutcomes(PrefabOutcomes.SUCCESS);
			}
			bool flag = false;
			if (!string.Equals(sPField.SchemaXml, stringParameter))
			{
				sPField.SchemaXml = stringParameter;
				sPField.Update();
				flag = true;
			}
			bool actionTaken = false;
			if (result && !AddFieldToDefaultView(_listContext, sPField, base.UICulture, sPReliabilityMonitor, TaggingUtilities.ReserveTag(36513862u), out actionTaken, out var result2))
			{
				return result2;
			}
			sPReliabilityMonitor.Success();
			if (flag || actionTaken)
			{
				return CommonOutcomes(PrefabOutcomes.SUCCESS);
			}
			return CommonOutcomes(PrefabOutcomes.NOOP);
		}
		catch (ActionArgumentException ex2)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36513863u), ex2);
			return ex2.Outcome;
		}
	}

	internal static string GetInternalNameFromFieldXml(string fieldXml)
	{
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(fieldXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlElement documentElement = xmlDocument.DocumentElement;
			return documentElement.Attributes["Name"]?.Value;
		}
		catch (Exception)
		{
			return null;
		}
	}
}
