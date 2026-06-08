using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ErrorInfo : WebControl
{
	protected Dictionary<PSErrorID, string> _errtextoverrides;

	protected List<PSClientError> _errors;

	protected string _header;

	protected bool _allowDuplicateErrors;

	public List<PSClientError> Errors => _errors;

	public string Header
	{
		get
		{
			return _header;
		}
		set
		{
			_header = value;
		}
	}

	public bool AllowDuplicateErrors
	{
		get
		{
			return _allowDuplicateErrors;
		}
		set
		{
			_allowDuplicateErrors = value;
		}
	}

	public ErrorInfo()
		: base(HtmlTextWriterTag.Ul)
	{
		_errors = new List<PSClientError>();
		_errtextoverrides = null;
		_allowDuplicateErrors = false;
		CssClass = "ms-error";
	}

	public ErrorInfo(PSClientError err)
		: this()
	{
		_errors.Add(err);
	}

	public void OverrideErrorText(PSErrorID errorid, string errmsg)
	{
		if (_errtextoverrides == null)
		{
			_errtextoverrides = new Dictionary<PSErrorID, string>();
		}
		if (!_errtextoverrides.ContainsKey(errorid))
		{
			_errtextoverrides.Add(errorid, errmsg);
		}
	}

	public void AddError(PSErrorInfo errinfo)
	{
		string text = ((_errtextoverrides == null || !_errtextoverrides.ContainsKey(errinfo.ErrId)) ? GetErrorText(errinfo) : _errtextoverrides[errinfo.ErrId]);
		if (text != null && text != string.Empty)
		{
			WebControl webControl = new WebControl(HtmlTextWriterTag.Li);
			webControl.Controls.Add(new LiteralControl(HttpUtility.HtmlEncode(text)));
			Controls.Add(webControl);
		}
	}

	public void AddError(PSClientError clienterr)
	{
		_errors.Add(clienterr);
	}

	public void AddError(string errtext)
	{
		WebControl webControl = new WebControl(HtmlTextWriterTag.Li);
		webControl.Controls.Add(new LiteralControl(HttpUtility.HtmlEncode(errtext)));
		Controls.Add(webControl);
	}

	protected override void OnPreRender(EventArgs e)
	{
		foreach (PSClientError error in _errors)
		{
			if (error == null || !error.HasErrors)
			{
				continue;
			}
			if (!_allowDuplicateErrors)
			{
				Dictionary<PSErrorID, PSErrorInfo> dictionary = new Dictionary<PSErrorID, PSErrorInfo>();
				PSErrorInfo[] allErrors = error.GetAllErrors();
				foreach (PSErrorInfo pSErrorInfo in allErrors)
				{
					if (!dictionary.ContainsKey(pSErrorInfo.ErrId))
					{
						dictionary.Add(pSErrorInfo.ErrId, pSErrorInfo);
					}
				}
				foreach (PSErrorInfo value in dictionary.Values)
				{
					AddError(value);
				}
			}
			else
			{
				PSErrorInfo[] allErrors2 = error.GetAllErrors();
				foreach (PSErrorInfo errinfo in allErrors2)
				{
					AddError(errinfo);
				}
			}
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("SPAN");
		htmlGenericControl.ID = "idPageErrorInfoHeader";
		if (_header != null)
		{
			htmlGenericControl.Controls.Add(new LiteralControl(_header));
		}
		if (Controls.Count <= 0)
		{
			htmlGenericControl.Style.Add("display", "none");
		}
		htmlGenericControl.RenderControl(writer);
		base.Render(writer);
	}

	public static string GetErrorText(PSErrorInfo errinfo)
	{
		if (errinfo.ErrId == PSErrorID.NoError || errinfo.ErrId == PSErrorID.NoError)
		{
			return null;
		}
		switch (errinfo.ErrId)
		{
		case PSErrorID.CICOCheckedOutToOtherUser:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_CICOCHECKEDOUTTOOTHERUSER");
		case PSErrorID.CICOAlreadyCheckedOutToYou:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_CICOALREADYCHECKEDOUTTOYOU");
		case PSErrorID.CICONotCheckedOut:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_CICONOTCHECKEDOUT");
		case PSErrorID.CICOCheckedOutInOtherSession:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_CICOCHECKEDOUTINOTHERSESSION");
		case PSErrorID.CICOInvalidSessionGuid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_CICOINVALIDSESSIONGUID");
		case PSErrorID.CICOAlreadyCheckedOutInSameSession:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_CICOALREADYCHECKEDOUTINSAMESESSION");
		case PSErrorID.GeneralSessionInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RSSESSIONINVALID");
		case PSErrorID.GeneralDateNotValid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RSDATENOTVALID");
		case PSErrorID.StatusingTaskSaveFailed:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_STATTASKSAVEFAILED");
		case PSErrorID.StatusingGetDataForTaskFailed:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKLOADFAILED");
		case PSErrorID.StatusingInvalidDelegationStart:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_INVALIDDELEGATIONSTART");
		case PSErrorID.GeneralSecurityAccessDenied:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_ACCESSDENIED");
		case PSErrorID.ResourceInvalidRbsValue:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_INVALIDRBSVALUE");
		case PSErrorID.ResourceIsProjectOwner:
			return errinfo.ErrorAttributes[0] + " : " + string.Format(CultureInfo.CurrentCulture, PJUtility.GetLocalizedString("SHARED_ERRMSG_RESISPROJOWNER"), new object[1] { errinfo.ErrorAttributes[3] });
		case PSErrorID.ResourceIsTimesheetManager:
			return errinfo.ErrorAttributes[0] + " : " + PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_RESISTIMESHEETMGR"), errinfo.ErrorAttributes[3]);
		case PSErrorID.ResourceIsInTimesheetManagersList:
			return errinfo.ErrorAttributes[0] + " : " + PJUtility.GetLocalizedString("SHARED_ERRMSG_RESISINTIMESHEETMGRSLIST");
		case PSErrorID.ResourceIsDefaultAssignmentOwner:
			return errinfo.ErrorAttributes[0] + " : " + PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_RESISDEFAULTASSNOWNER"), errinfo.ErrorAttributes[3]);
		case PSErrorID.ResourceIsAssignmentOwner:
			return errinfo.ErrorAttributes[0] + " : " + PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_RESISASSNOWNER"), errinfo.ErrorAttributes[3]);
		case PSErrorID.ResourceIsUsedInResourcePlan:
			return errinfo.ErrorAttributes[0] + " : " + PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_RESISUSEDINPLAN"), errinfo.ErrorAttributes[3]);
		case PSErrorID.ResourceCannotDeleteEnterpriseResource:
			return errinfo.ErrorAttributes[0] + " : " + PJUtility.GetLocalizedString("SHARED_ERRMSG_RESCANNOTBEDELETED");
		case PSErrorID.ResourceUserHasItemCheckedOutToItStill:
			return errinfo.ErrorAttributes[0] + " : " + PJUtility.GetLocalizedString("SHARED_ERRMSG_RESHASITEMSCHECKEDOUT");
		case PSErrorID.GeneralActionCanceledByEventHandler:
			return PJUtility.GetLocalizedString("SHARED_EVENT_SERVICE_CANCEL_ERROR");
		case PSErrorID.GeneralActionCanceledBecauseServerEventServiceNotFound:
			return PJUtility.GetLocalizedString("SHARED_EVENT_SERVICE_ERROR");
		case PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem:
			return PJUtility.GetLocalizedString("SHARED_EVENT_SERVICE_ERROR");
		case PSErrorID.AdminViewNameAlreadyExists:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_VIEWDUPNAME");
		case PSErrorID.AdminViewCannotDeleteDefaultView:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_VIEWDELETEDEFAULT");
		case PSErrorID.AdminViewCannotCopyDefaultView:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_VIEWCOPYDEFAULT");
		case PSErrorID.AdminViewInvalidDividerPosition:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_VIEWINVALIDDIVIDERPOSITION");
		case PSErrorID.ResourceNotFound:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_RESNOTFOUND"), errinfo.ErrorAttributes[0]);
		case PSErrorID.ResourceAlreadyExists:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_RESALREADYEXISTS"), errinfo.ErrorAttributes[0]);
		case PSErrorID.ResourceCheckedoutToOtherUser:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_RESCHECKEDOUTTOOTHERUSER"), errinfo.ErrorAttributes[0]);
		case PSErrorID.ResourceUIDInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESUIDINVALID");
		case PSErrorID.ResourceNameInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESNAMEHASTRAILINGORLEADINGWHITESPACES");
		case PSErrorID.ResourceNameTooLong:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESNAMETOOLONG");
		case PSErrorID.ResourceInitialsTooLong:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESINITIALSTOOLONG");
		case PSErrorID.ResourceCheckedout:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_RESCHECKEDOUT"), errinfo.ErrorAttributes[0]);
		case PSErrorID.ResourceNTAccountInvalid:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_RESNTACCOUNTINVALID"), errinfo.ErrorAttributes[0]);
		case PSErrorID.ResourceNTAccountAlreadyInUse:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_RESNTACCOUNTALREADYINUSE"), errinfo.ErrorAttributes[0]);
		case PSErrorID.ResourceHasActuals:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_RESHASACTUALS"), errinfo.ErrorAttributes[0]);
		case PSErrorID.ResourceNTAccountTooLong:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_RESNTACCOUNTTOOLONG"), errinfo.ErrorAttributes[0]);
		case PSErrorID.ResourceEMailAddressTooLong:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESEMAILADDRESSTOOLONG");
		case PSErrorID.ResourceCodeTooLong:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESCODETOOLONG");
		case PSErrorID.ResourceGroupTooLong:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESGROUPTOOLONG");
		case PSErrorID.ResourceWorkGroupInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESWORKGROUPINVALID");
		case PSErrorID.ResourceTypeInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESTYPEINVALID");
		case PSErrorID.ResourceNonWorkResourceWithEMailInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESNONWORKRESOURCEWITHEMAILINVALID");
		case PSErrorID.rsResourceNameHasTrailingOrLeadingWhitespace:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESNAMEHASTRAILINGORLEADINGWHITESPACES");
		case PSErrorID.ResourceCannotDeleteCallingUserAccount:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESCANNOTDELETECALLINGUSERACCOUNT");
		case PSErrorID.ResourceInitialsInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESINITIALSINVALID");
		case PSErrorID.ResourceAccrueAtInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESACCRUEATINVALID");
		case PSErrorID.ResourceNonMaterialResourceCannotHaveMaterialLabel:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESNONMATERIALCANNOTHAVEMATERIALLABEL");
		case PSErrorID.ResourceMaterialResourceCannotHaveCertainFields:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESMATERIALCANNOTHAVECERTAINFIELDS");
		case PSErrorID.ResourceAvailFromAvailToOverlap:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESAVAILABILITYOUTSIDETHEHIREANDTERMINATIONDATERANGE");
		case PSErrorID.ResourceInvalidEmailLanguage:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESINVALIDEMAILLANGUAGE");
		case PSErrorID.ResourceInvalidAuthenticationTypeWithExchangeSync:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESINVALIDAUTHENTICATIONMODEWITHEXCHANGESYNC");
		case PSErrorID.ResourceInvalidEmailWithExchangeSync:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESOURCEINVALIDEMAILWITHEXCHANGESYNC");
		case PSErrorID.ResourceInvalidResourceTypeWithExchangeSync:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESINVALIDTYPEWITHEXCHANGESYNC");
		case PSErrorID.ResourceInvalidPrincipalNameWithExchangeSync:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESINVALIDPRINCIPALNAMEWITHEXCHANGESYNC");
		case PSErrorID.ResourceExchangeSyncFlagAndPrincipalNameMismatch:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESINVALIDPRINCIPALNAMEANDEXCHANGESYNC");
		case PSErrorID.ResourceBookingTypeInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESBOOKINGTYPEINVALID");
		case PSErrorID.ResourceCannotReplaceMaterialResourceWithNonMaterialResource:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESCANNOTDELETETHISUSER");
		case PSErrorID.ResourceCannotUpdateEnterpriseResource:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESCANNOTUPDATEENTERPRISERESOURCE");
		case PSErrorID.rsResourceCannotAddLocalWithSameNameAsEnterprise:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_RESCANNOTADDLOCALWITHSAMENAMEASENTERPRISE"), errinfo.ErrorAttributes[0], errinfo.ErrorAttributes[1]);
		case PSErrorID.ResourceCannotSetRateOnCostResource:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESCANNOTSETRATEONCOSTRESOURCE");
		case PSErrorID.ResourceCannotSetRateOnMaterialResource:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESCANNOTSETRATEONMATERIALRESOURCE");
		case PSErrorID.ResourceCannotSetCanLevelOnNonWorkResource:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESCANNOTDELETETHISUSER");
		case PSErrorID.ResourceCannotDeleteThisUser:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESCANNOTDELETETHISUSER");
		case PSErrorID.ResourceCannotDeactivateSelf:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESCANNOTDEACTIVATESELF");
		case PSErrorID.ResourceAvailabilityDateRangesOverlap:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESAVAILABILITYDATERANGESOVERLAP");
		case PSErrorID.ResourceAvailabilityOutsideTheHireAndTerminationDateRange:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESAVAILABILITYOUTSIDETHEHIREANDTERMINATIONDATERANGE");
		case PSErrorID.ResourceFilterInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESFILTERINVALID");
		case PSErrorID.ResourceSegmentWithThisEffectiveDateDoesNotExist:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESSEGMENTWITHTHISEFFECTIVEDATEDOESNOTALREADYEXIST");
		case PSErrorID.ResourceSegmentWithThisEffectiveDateAlready:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESSEGMENTWITHTHISEFFECTIVEDATEALREADYEXISTS");
		case PSErrorID.ResourceTooManyResourcesSpecifiedToDelete:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESTOOMANYRESOURCESSPECIFIEDTODELETE");
		case PSErrorID.ResourceFieldsInvalidForBudget:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESFIELDSINVALIDFORBUDGET");
		case PSErrorID.ResourceCannotCreateCostResource:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_RESCANNOTCREATECOSTRESOURCE");
		case PSErrorID.ResourceCannotDeleteWorkflowProxyUser:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_RESCANNOTDELETEWORKFLOWPROXYUSER"), errinfo.ErrorAttributes[0]);
		case PSErrorID.GeneralRequestInvalidParameter:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALREQUESTINVALIDPARAMETER");
		case PSErrorID.GeneralInvalidValue:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALINVALIDVALUE");
		case PSErrorID.GeneralStartDateGTorEQFinishDate:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALSTARTDATEGTOREQFINISHDATE");
		case PSErrorID.GeneralQueueOperationInProcess:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALQUEUEOPERATIONINPROCESS");
		case PSErrorID.GeneralDuplicateGUIDSpecified:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALDUPLICATEGUIDSPECIFIED");
		case PSErrorID.CalendarNotFound:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALCALENDARNOTFOUND");
		case PSErrorID.CalendarAlreadyExists:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALCALENDARALREADYEXISTS");
		case PSErrorID.GeneralCostInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALCOSTINVALID");
		case PSErrorID.GeneralWorkInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALWORKINVALID");
		case PSErrorID.GeneralDurationInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALDURATIONINVALID");
		case PSErrorID.GeneralUnitsInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALUNITSINVALID");
		case PSErrorID.GeneralOnlyInsertsAllowed:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALONLYINSERTSALLOWED");
		case PSErrorID.GeneralOnlyUpdatesAllowed:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALONLYUPDATESALLOWED");
		case PSErrorID.CalendarUidInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALCALENDARUIDINVALID");
		case PSErrorID.GeneralDependencyUidInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALDEPENDENCYUIDINVALID");
		case PSErrorID.LookupTableMaskNotDefined:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_MASK_NOT_DEFINED");
		case PSErrorID.LookupTableMaskHasTooManyValues:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_MASK_HAS_TOO_MANY_VALUES");
		case PSErrorID.LookupTableMaskHasGaps:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_MASK_HAS_GAPS");
		case PSErrorID.LookupTableMaskSequenceTypeLimitedToOneLevelDeep:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_MASK_SEQUENCE_TYPE_LIMITED_TO_ONE_LEVEL_DEEP");
		case PSErrorID.LookupTableMaskSequenceTypeInvalid:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_MASK_SEQUENCE_TYPE_INVALID");
		case PSErrorID.LookupTableMaskSequenceRequiresAnyLength:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_MASK_SEQUENCE_REQUIRES_ANY_LENGTH");
		case PSErrorID.LookupTableMaskSeparatorTooLong:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_MASK_SEPARATOR_TOOL_LONG");
		case PSErrorID.LookupTableMaskLevelMustBeBlankAcrossLCIDs:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_MASK_LEVEL_MUST_BE_BLANK_ACROSS_LCIDS");
		case PSErrorID.LookupTableMaskSeparatorInvalid:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_MASK_SEPARATOR_INVALID");
		case PSErrorID.LookupTableMaskBlankSeparatorInvalidAfterAnyLengthSequence:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_MASK_BLANK_SEPARATOR_INVALID_AFTER_ANY_LENGTH_SEQUENCE");
		case PSErrorID.LookupTableMaskSequenceLengthInvalid:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_MASK_SEQUENCE_LENGTH_INVALID");
		case PSErrorID.LookupTableMaskLevelMustBeOneOrMore:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_MASK_LEVEL_MUST_BE_ONE_OR_MORE");
		case PSErrorID.LookupTableItemDoesNotFitMask:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_ITEM_DOES_NOT_FIT_MASK");
		case PSErrorID.LookupTableItemContainsSeparator:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_ITEM_CONTAINS_SEPARATOR");
		case PSErrorID.LookupTableItemFullValueTooLong:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_ITEM_FULL_VALUE_TOO_LONG");
		case PSErrorID.LookupTableDuplicateSiblingsDisallowed:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_DUPLICATE_SIBLING_PHONETICS_DISALLOWED");
		case PSErrorID.LookupTableSortOrderIndexInvalid:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_SORT_ORDER_INDEX_INVALID");
		case PSErrorID.LookupTableSortOrderIndexDuplicate:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_SORT_ORDER_INDEX_DUPLICATE");
		case PSErrorID.LookupTableSortOrderTypeInvalid:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_SORT_ORDER_TYPE_INVALID");
		case PSErrorID.LookupTableSortOrderMustComeAfterParentSortOrder:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_SORT_ORDER_MUST_COME_AFTER_PARENT_SORT_ORDER");
		case PSErrorID.LookupTableSortOrderMustComeBeforeParentNextSiblingSortOrder:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_SORT_ORDER_MUST_COME_BEFORE_PARENT_NEXT_SIBLING_SORT_ORDER");
		case PSErrorID.LookupTableInvalidCookieLength:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_INVALID_COOKIE_LENGTH");
		case PSErrorID.LookupTableMustHaveValuesForPrimaryLCIDorJustOneValue:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_MUST_HAVE_VALUES_FOR_PRIMARY_LCID_OR_JUST_ONE_VALUE");
		case PSErrorID.LookupTableLCIDNotSupportedInLookupTableLanguages:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_LCID_NOT_SUPPORTED_IN_LOOKUPTABLE_LANGUAGES");
		case PSErrorID.LookupTableInvalidDescriptionLength:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_INVALID_DESCRIPTION_LENGTH");
		case PSErrorID.LookupTableCannotChangeTypeOnceCreated:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_CANNOT_CHANGE_TYPE_ONCE_CREATED");
		case PSErrorID.LookupTableCannotDeleteLTWithDependantCustomField:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_CANNOT_DELETE_LT_WITH_DEPENDANT_CUSTOM_FIELD");
		case PSErrorID.LookupTableAllLevelsNotFilled:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_ALL_LEVELS_NOT_FILLED");
		case PSErrorID.LookupTableDuplicateName:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_DUPLICATE_NAME");
		case PSErrorID.LookupTableInvalidName:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_INVALID_NAME");
		case PSErrorID.LookupTableDuplicateSiblingPhoneticsDisallowed:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_DUPLICATE_SIBLING_PHONETICS_DISALLOWED");
		case PSErrorID.LookupTableItemInvalidLookupTable:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_ITEM_INVALID_LOOKUP_TABLE");
		case PSErrorID.LookupTableInvalidPhoneticsLength:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_INVALID_PHONETICS_LENGTH");
		case PSErrorID.LookupTableAlreadyExists:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_ALREADY_EXISTS");
		case PSErrorID.LookupTableInvalidUID:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_INVALID_UID");
		case PSErrorID.LookupTableFilterInvalid:
			return PJUtility.GetLocalizedString("LOOKUPTABLE_FILTER_INVALID");
		case PSErrorID.CustomFieldInvalidPropertyType:
			return PJUtility.GetLocalizedString("CUSTFLD_INVALID_PROPERTY_TYPE");
		case PSErrorID.CustomFieldInvalidEntityUID:
			return PJUtility.GetLocalizedString("CUSTFLD_INVALID_ENTITY_UID");
		case PSErrorID.CustomFieldHasInvalidPropertiesForNonLookupTableCF:
			return PJUtility.GetLocalizedString("CUSTFLD_INVALID_PROPERTIES_FOR_NON_LOOKUPTABLE_CF");
		case PSErrorID.CustomFieldInvalidName:
			return PJUtility.GetLocalizedString("CUSTFLD_INVALID_NAME");
		case PSErrorID.CustomFieldNameInvalidForOlapMeasure:
		case PSErrorID.CustomFieldNameInvalidForOlapDimension:
			return PJUtility.GetLocalizedString("CUSTFLD_ERROR_INVALIDNAME_OLAP_RESTRICTION");
		case PSErrorID.CustomFieldSettingsInvalidForOlapMeasure:
		case PSErrorID.CustomFieldSettingsInvalidForOlapDimension:
			return PJUtility.GetLocalizedString("CUSTFLD_ERROR_INVALIDSETTINGS_OLAP_RESTRICTION");
		case PSErrorID.CustomFieldInvalidDefault:
			return PJUtility.GetLocalizedString("CUSTFLD_INVALID_DEFAULT");
		case PSErrorID.CustomFieldInvalidLookupTableUID:
			return PJUtility.GetLocalizedString("CUSTFLD_INVALID_LOOKUPTABLE_UID");
		case PSErrorID.CustomFieldTypeDoesNotMatchLookupTableMask:
			return PJUtility.GetLocalizedString("CUSTFLD_TYPE_DOES_NOT_MATCH_LOOKUPTABLE_MASK");
		case PSErrorID.CustomFieldCannotHaveNonLeafNodeDefault:
			return PJUtility.GetLocalizedString("CUSTFLD_CANNOT_HAVE_NON_LEAF_NODE_DEFAULT");
		case PSErrorID.CustomFieldMatchingOnlyAvailableForResources:
			return PJUtility.GetLocalizedString("CUSTFLD_MATCHING_ONLY_AVAILABLE_FOR_RESOURCES");
		case PSErrorID.CustomFieldUIDCannotMatchLookupTableUID:
			return PJUtility.GetLocalizedString("CUSTFLD_UID_CANNOT_MATCH_LOOKUPTABLE_UID");
		case PSErrorID.CustomFieldUIDAlreadyExists:
			return PJUtility.GetLocalizedString("CUSTFLD_UID_ALREADY_EXISTS");
		case PSErrorID.CustomFieldIDAlreadyExists:
			return PJUtility.GetLocalizedString("CUSTFLD_ID_ALREADY_EXISTS");
		case PSErrorID.CustomFieldNameAlreadyExists:
			return PJUtility.GetLocalizedString("CUSTFLD_NAME_ALREADY_EXISTS");
		case PSErrorID.CustomFieldInvalidEntity:
			return PJUtility.GetLocalizedString("CUSTFLD_INVALID_ENTITY");
		case PSErrorID.CustomFieldMaskDoesNotMatchEntityType:
			return PJUtility.GetLocalizedString("CUSTFLD_MASK_DOES_NOT_MATCH_ENTITY_TYPE");
		case PSErrorID.CustomFieldLowerOrderBitsOutOfRange:
			return PJUtility.GetLocalizedString("CUSTFLD_LOWER_ORDER_BITS_OUT_OF_RANGE");
		case PSErrorID.CustomFieldInvalidMaxValues:
			return PJUtility.GetLocalizedString("CUSTFLD_INVALID_MAX_VALUES");
		case PSErrorID.CustomFieldCannotModifyCertainValuesOnceDefined:
			return PJUtility.GetLocalizedString("CUSTFLD_CANNOT_MODIFY_CERTAIN_VALUES_ONCE_DEFINED");
		case PSErrorID.CustomFieldNonExistentPID:
			return PJUtility.GetLocalizedString("CUSTFLD_INVALID_ID");
		case PSErrorID.CustomFieldCannotChangeBuiltInFields:
			return PJUtility.GetLocalizedString("CUSTFLD_CANNOT_CHANGE_BUILT_IN_FIELDS");
		case PSErrorID.CustomFieldSecondaryUidCannotEqualUid:
			return PJUtility.GetLocalizedString("CUSTFLD_SECONDARY_UID_CANNOT_EQUAL_UID");
		case PSErrorID.CustomFieldCannotHaveSecondaryUIDorIDForThisEntityType:
			return PJUtility.GetLocalizedString("CUSTFLD_CANNOT_HAVE_SECONDARY_UID_OR_ID_FOR_THIS_ENTITY_TYPE");
		case PSErrorID.CustomFieldNameMatchesIntrinsicField:
			return PJUtility.GetLocalizedString("CUSTFLD_NAME_MATCHES_INTRINSIC_FIELD");
		case PSErrorID.CustomFieldMustSpecifyEitherIDorUID:
			return PJUtility.GetLocalizedString("CUSTFLD_MUST_SPECIFY_EITHER_ID_OR_UID");
		case PSErrorID.CustomFieldInvalidID:
			return PJUtility.GetLocalizedString("CUSTFLD_INVALID_ID");
		case PSErrorID.CustomFieldInvalidUID:
			return PJUtility.GetLocalizedString("CUSTFLD_INVALID_UID");
		case PSErrorID.CustomFieldInvalidType:
			return PJUtility.GetLocalizedString("CUSTFLD_INVALID_TYPE");
		case PSErrorID.CustomFieldInvalidTypeColumnFilledIn:
			return PJUtility.GetLocalizedString("CUSTFLD_INVALID_TYPE_COLUMN_FILLED_IN");
		case PSErrorID.CustomFieldCodeValueDoesNotMatchLookupTable:
			return PJUtility.GetLocalizedString("CUSTFLD_CODE_VALUE_DOES_NOT_MATCH_LOOKUP_TABLE");
		case PSErrorID.CustomFieldCodeValueIsNotLeafNode:
			return PJUtility.GetLocalizedString("CUSTFLD_CODE_VALUE_IS_NOT_LEAF_NODE");
		case PSErrorID.CustomFieldRowAlreadyExists:
			return PJUtility.GetLocalizedString("CUSTFLD_ROW_ALREADY_EXISTS");
		case PSErrorID.CustomFieldRowDoesNotMatchCorrespondingDefinitionInDB:
			return PJUtility.GetLocalizedString("CUSTFLD_ROW_DOES_NOT_MATCH_DEFINITION_IN_DB");
		case PSErrorID.CustomFieldCodeValueAlreadyUsed:
			return PJUtility.GetLocalizedString("CUSTFLD_CODE_VALUE_ALREADY_USED");
		case PSErrorID.CustomFieldMaxValuesExceeded:
			return PJUtility.GetLocalizedString("CUSTFLD_MAX_VALUES_EXCEEDED");
		case PSErrorID.CustomFieldRequiredValueNotProvided:
			return PJUtility.GetLocalizedString("CUSTFLD_REQUIRED_VALUE_NOT_PROVIDED");
		case PSErrorID.CustomFieldCannotChangeLookupTable:
			return PJUtility.GetLocalizedString("CUSTFLD_CANNOT_CHANGE_LOOKUPTABLE");
		case PSErrorID.CustomFieldFormulaFieldCannotReferenceWorkflowControlledField:
			return PJUtility.GetLocalizedString("CUSTFLD_ERROR_FORMULAREFERENCESWORKFLOWCONTROLLEDFIELD");
		case PSErrorID.CustomFieldFilterInvalid:
			return PJUtility.GetLocalizedString("CUSTFLD_FILTER_INVALID");
		case PSErrorID.CustomFieldFormulaCreatesCircularReference:
			return PJUtility.GetLocalizedString("CUSTFLD_FORMULA_CREATES_CIRCULAR_REFERENCE");
		case PSErrorID.CustomFieldFormulaContainsErrors:
			return PJUtility.GetLocalizedString("CUSTFLD_FORMULA_CONTAINS_ERRORS");
		case PSErrorID.CustomFieldFormulaContainsInvalidFieldReference:
			return PJUtility.GetLocalizedString("CUSTFLD_FORMULA_CONTAINS_INVALID_REFERENCES");
		case PSErrorID.CustomFieldGraphicalIndicatorTypeMismatch:
			return PJUtility.GetLocalizedString("CUSTFLD_GRAPH_IND_TYPE_MISMATCH");
		case PSErrorID.CustomFieldGraphicalIndicatorContainsErrors:
			return PJUtility.GetLocalizedString("CUSTFLD_GRAPH_IND_CONTAINS_ERRORS");
		case PSErrorID.CustomFieldGraphicalIndicatorContainsInvalidFieldReference:
			return PJUtility.GetLocalizedString("CUSTFLD_GRAPH_IND_CONTAINS_INVALID_REFERENCES");
		case PSErrorID.CustomFieldWorkflowCustomFieldBeingReferencedByFormula:
			return PJUtility.GetLocalizedString("CUSTFLD_ERROR_WORKFLOWCONTROLLEDFIELDBEINGREFERENCED");
		case PSErrorID.CalendarOnlyOneShiftIsNull:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARONLYONESHIFTISNULL"), errinfo.ErrorAttributes[0], errinfo.ErrorAttributes[1]);
		case PSErrorID.CalendarRecurrenceDaysShouldBeNull:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARRECURRENCEDAYSSHOULDBENULL"), errinfo.ErrorAttributes[0]);
		case PSErrorID.CalendarRecurrenceMonthDayShouldBeNull:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARRECURRENCEMONTHDAYSHOULDBENULL"), errinfo.ErrorAttributes[0]);
		case PSErrorID.CalendarRecurrenceMonthShouldBeNull:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARRECURRENCEMONTHSHOULDBENULL"), errinfo.ErrorAttributes[0]);
		case PSErrorID.CalendarRecurrenceMonthShouldNotBeNull:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARRECURRENCEMONTHSHOULDNOTBENULL"), errinfo.ErrorAttributes[0]);
		case PSErrorID.CalendarRecurrencePositionShouldBeNull:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARRECURRENCEPOSITIONSHOULDBENULL"), errinfo.ErrorAttributes[0]);
		case PSErrorID.CalendarRecurrencePositionShouldNotBeNull:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARRECURRENCEPOSITIONSHOULDNOTBENULL"), errinfo.ErrorAttributes[0]);
		case PSErrorID.CalendarRecurrenceDaysShouldNotBeNull:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARRECURRENCEDAYSSHOULDNOTBENULL"), errinfo.ErrorAttributes[0]);
		case PSErrorID.CalendarInvalidRecurrenceFrequency:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARINVALIDRECURRENCEFREQUENCY"), errinfo.ErrorAttributes[0]);
		case PSErrorID.CalendarInvalidRecurrenceType:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARINVALIDRECURRENCETYPE"), errinfo.ErrorAttributes[0]);
		case PSErrorID.CalendarInvalidRecurrenceDays:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARINVALIDRECURRENCEDAYS"), errinfo.ErrorAttributes[0]);
		case PSErrorID.CalendarInvalidCombinationOfMonthDayAndPosition:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARINVALIDCOMBINATIONOFMONTHDAYANDPOSITION"), errinfo.ErrorAttributes[0]);
		case PSErrorID.CalendarInvalidRecurrencePosition:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARINVALIDRECURRENCEPOSITION"), errinfo.ErrorAttributes[0]);
		case PSErrorID.CalendarCannotModifyExceptionsForCalendarBeingDeleted:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARCANNOTMODIFYEXCEPTIONSFORCALENDARBEINGDELETED");
		case PSErrorID.CalendarBadDateValue:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARBADDATEVALUE"), errinfo.ErrorAttributes[0]);
		case PSErrorID.CalendarNameShouldNotBeNull:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARNAMESHOULDNOTBENULL");
		case PSErrorID.CalendarInternalError:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARINTERNALERROR");
		case PSErrorID.CalendarNameTooLong:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARNAMETOOLONG");
		case PSErrorID.CalendarInvalidCalendarName:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARINVALIDCALENDARNAME");
		case PSErrorID.CalendarStandardCalendarNotFound:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARSTANDARDCALENDARNOTFOUND");
		case PSErrorID.CalendarInvalidShifts:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARINVALIDSHIFTS"), errinfo.ErrorAttributes[0]);
		case PSErrorID.CalendarCannotDeleteCalendarUsedByProject:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARCANNOTDELETECALENDARUSEDBYPROJECT"), errinfo.ErrorAttributes[0]);
		case PSErrorID.CalCalendarUniqueIdToDuplicateShouldBeNull:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_CALCALENDARUNIQUEIDTODUPLICATESHOULDBENULL");
		case PSErrorID.CalendarInvalidBaseCalendarUniqueId:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARINVALIDBASECALENDARUNIQUEID");
		case PSErrorID.CalendarInvalidUniqueIdToDuplicate:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARINVALIDUNIQUEIDTODUPLICATE");
		case PSErrorID.CalendarUnusedCalendarException:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARUNUSEDCALENDAREXCEPTION"), errinfo.ErrorAttributes[0]);
		case PSErrorID.CalendarCannotDeleteStandardCalendar:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARCANNOTDELETESTANDARDCALENDAR");
		case PSErrorID.CalendarCannotRenameStandardCalendar:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARCANNOTRENAMESTANDARDCALENDAR");
		case PSErrorID.CalendarCannotDeleteCalendarUsedByEnterpriseResource:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("SHARED_ERRMSG_CALENDARCANNOTDELETECALENDARUSEDBYENTERPRISERESOURCE"), errinfo.ErrorAttributes[0]);
		case PSErrorID.SecurityCannotUpdateFacForNonExistentCategory:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_SEC_FACS_CAT_NOT_EXISTING");
		case PSErrorID.AssignmentAlreadyExists:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_ASSIGNMENTALREADYEXISTS");
		case PSErrorID.AssignmentDuplicateSpecified:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_ASSIGNMENTDUPLICATESPECIFIED");
		case PSErrorID.AssignmentNotFound:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_ASSIGNMENTNOTFOUND");
		case PSErrorID.AssignmentRateTableInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_ASSIGNMENTRATETABLEINVALID");
		case PSErrorID.AssignmentUidInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_ASSIGNMENTUIDINVALID");
		case PSErrorID.AssignmentWorkTypeInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_ASSIGNMENTWORKTYPEINVALID");
		case PSErrorID.AssignmentWrongTrackingMethod:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_ASSIGNMENTWRONGTRACKINGMETHOD");
		case PSErrorID.GeneralDurationOrWorkFormatInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALDURATIONORWORKFORMATINVALID");
		case PSErrorID.GeneralItemDoesNotExist:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALITEMDOESNOTEXIST");
		case PSErrorID.GeneralLCIDInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALLCIDINVALID");
		case PSErrorID.GeneralNameTooLong:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALNAMETOOLONG");
		case PSErrorID.GeneralRateFormatInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALRATEFORMATINVALID");
		case PSErrorID.ProjectAlreadyExists:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTALREADYEXISTS");
		case PSErrorID.ProjectCannotAdd:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTCANNOTADD");
		case PSErrorID.ProjectCannotDelete:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTCANNOTDELETE");
		case PSErrorID.ProjectCannotReplaceResourceWithSelf:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTCANNOTREPLACERESOURCEWITHSELF");
		case PSErrorID.ProjectCheckedout:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTCHECKEDOUT");
		case PSErrorID.ProjectCheckedoutToOtherUser:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTCHECKEDOUTTOOTHERUSER");
		case PSErrorID.ProjectDoesNotExist:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTDOESNOTEXIST");
		case PSErrorID.ProjectFilterInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTFILTERINVALID");
		case PSErrorID.ProjectGlobalNotFound:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTGLOBALNOTFOUND");
		case PSErrorID.ProjectHasNoReadLock:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTHASNOREADLOCK");
		case PSErrorID.ProjectHasNoWriteLock:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTHASNOWRITELOCK");
		case PSErrorID.ProjectHasPendingWriteLock:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTHASPENDINGWRITELOCK");
		case PSErrorID.ProjectHasReadLock:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTHASREADLOCK");
		case PSErrorID.ProjectHasWriteLock:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTHASWRITELOCK");
		case PSErrorID.ProjectIDInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTIDINVALID");
		case PSErrorID.ProjectManagerNameTooLong:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTMANAGERNAMETOOLONG");
		case PSErrorID.ProjectMultipleProjectsInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTMULTIPLEPROJECTSINVALID");
		case PSErrorID.ProjectNameAlreadyExists:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTNAMEALREADYEXISTS");
		case PSErrorID.ProjectNameInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTNAMEINVALID");
		case PSErrorID.ProjectNameMissing:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTNAMEMISSING");
		case PSErrorID.ProjectNameTooLong:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTNAMETOOLONG");
		case PSErrorID.ProjectNotCheckedoutToUser:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTNOTCHECKEDOUTTOUSER");
		case PSErrorID.ProjectNotFound:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTNOTFOUND");
		case PSErrorID.ProjectOptCriticalSlackLimitInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTOPTCRITICALSLACKLIMITINVALID");
		case PSErrorID.ProjectOptCurrencyDigitsInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTOPTCURRENCYDIGITSINVALID");
		case PSErrorID.ProjectOptCurrencyPositionInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTOPTCURRENCYPOSITIONINVALID");
		case PSErrorID.ProjectOptCurrencySymbolInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTOPTCURRENCYSYMBOLINVALID");
		case PSErrorID.ProjectOptCurrencySymbolTooLong:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTOPTCURRENCYSYMBOLTOOLONG");
		case PSErrorID.ProjectParametersInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTPARAMETERSINVALID");
		case PSErrorID.ProjectResourceAlreadyExists:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTRESOURCEALREADYEXISTS");
		case PSErrorID.ProjectResourceNotFound:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTRESOURCENOTFOUND");
		case PSErrorID.ProjectStartDateMissing:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTSTARTDATEMISSING");
		case PSErrorID.ProjectTooLarge:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTTOOLARGE");
		case PSErrorID.ProjectTypeInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTTYPEINVALID");
		case PSErrorID.ProjectTypeInvalidForCreate:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTTYPEINVALIDFORCREATE");
		case PSErrorID.ProjectVersionMissing:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_PROJECTVERSIONMISSING");
		case PSErrorID.TaskAddPositionInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKADDPOSITIONINVALID");
		case PSErrorID.TaskAlreadyExists:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKALREADYEXISTS");
		case PSErrorID.TaskCannotAddWhereSpecified:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKCANNOTADDWHERESPECIFIED");
		case PSErrorID.TaskCannotDeleteProjectSummary:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKCANNOTDELETEPROJECTSUMMARY");
		case PSErrorID.TaskCannotModifyProjectSummary:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKCANNOTMODIFYPROJECTSUMMARY");
		case PSErrorID.TaskCannotSetActualCost:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKCANNOTSETACTUALCOST");
		case PSErrorID.TaskConstraintTypeCannotHaveConstraintDate:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKCONSTRAINTTYPECANNOTHAVECONSTRAINTDATE");
		case PSErrorID.TaskConstraintTypeInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKCONSTRAINTTYPEINVALID");
		case PSErrorID.TaskConstraintTypeRequiresConstraint:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKCONSTRAINTTYPEREQUIRESCONSTRAINT");
		case PSErrorID.TaskDurationFormatInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKDURATIONFORMATINVALID");
		case PSErrorID.TaskEarnedValueMethodInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKEARNEDVALUEMETHODINVALID");
		case PSErrorID.TaskFixedCostAccrualInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKFIXEDCOSTACCRUALINVALID");
		case PSErrorID.TaskIDInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKIDINVALID");
		case PSErrorID.TaskLinkAlreadyExists:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKLINKALREADYEXISTS");
		case PSErrorID.TaskLinkLagInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKLINKLAGINVALID");
		case PSErrorID.TaskLinkNotFound:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKLINKNOTFOUND");
		case PSErrorID.TaskLinkTypeInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKLINKTYPEINVALID");
		case PSErrorID.TaskNameInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKNAMEINVALID");
		case PSErrorID.TaskNameTooLong:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKNAMETOOLONG");
		case PSErrorID.TaskNotFound:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKNOTFOUND");
		case PSErrorID.TaskOutlineLevelInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKOUTLINELEVELINVALID");
		case PSErrorID.TaskPercentCompleteInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKPERCENTCOMPLETEINVALID");
		case PSErrorID.TaskPhysicalPercentCompleteInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKPHYSICALPERCENTCOMPLETEINVALID");
		case PSErrorID.TaskPriorityInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKPRIORITYINVALID");
		case PSErrorID.TaskSummaryTaskCannotBeMilestone:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKSUMMARYTASKCANNOTBEMILESTONE");
		case PSErrorID.TaskTypeInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKTYPEINVALID");
		case PSErrorID.TaskUnableToInsert:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKUNABLETOINSERT");
		case PSErrorID.TaskWorkPercentCompleteInvalid:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_TASKWORKPERCENTCOMPLETEINVALID");
		case PSErrorID.AdminNullProjectProfessionalVersions:
			return PJUtility.GetLocalizedString("ADMIN_PROJECT_PROFESSIONAL_VERSIONS_NULL");
		case PSErrorID.AdminDuplicateProjectProfessionalMajorVersions:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("ADMIN_PROJECT_PROFESSIONAL_VERSIONS_DUPLICATE_MAJOR"), errinfo.ErrorAttributes[0]);
		case PSErrorID.AdminTooManyProjectProfessionalVersions:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("ADMIN_PROJECT_PROFESSIONAL_VERSIONS_TOO_MANY"), errinfo.ErrorAttributes[0]);
		case PSErrorID.AdminInvalidProjectProfessionalVersion:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("ADMIN_PROJECT_PROFESSIONAL_VERSIONS_INVALID_VERSION"), errinfo.ErrorAttributes[0]);
		case PSErrorID.AdminInvalidProjectProfessionalVersions:
			return PJUtility.FormatString(PJUtility.GetLocalizedString("ADMIN_PROJECT_PROFESSIONAL_VERSIONS_INVALID_VERSIONS"), errinfo.ErrorAttributes[0]);
		case PSErrorID.GeneralDalDatabaseIsReadOnly:
			return PJUtility.GetLocalizedString("UPDATE_FAILED_DATABASE_IS_READONLY");
		case PSErrorID.ProjectCannotUpdateDueToVisibilityMode:
			return PJUtility.GetLocalizedString("PDP_ERROR_VISIBILITY_MODE");
		case PSErrorID.StatusingInvalidEntity:
		case PSErrorID.StatusingGetTaskOrAssnCntrFailed:
		case PSErrorID.StatusingInvalidPIDForProjCntr:
		case PSErrorID.StatusingDeleteAssnFailed:
		case PSErrorID.StatusingAssnSaveFailed:
		case PSErrorID.StatusingInvalidPID:
		case PSErrorID.StatusingSetDataValueInvalid:
		case PSErrorID.StatusingSetDataFailed:
		case PSErrorID.StatusingApprovalUpdateFailed:
		case PSErrorID.StatusingInvalidApprovalType:
		case PSErrorID.StatusingInternalError:
		case PSErrorID.StatusingInvalidUpdateData:
		case PSErrorID.StatusingProjectUpdateFailed:
		case PSErrorID.StatusingInvalidPreviewData:
		case PSErrorID.StatusingInvalidChangelist:
		case PSErrorID.StatusingInvalidChangeNumber:
		case PSErrorID.TimesheetMaxHourPerDayExceeded:
		case PSErrorID.TimesheetHoursPerTSLimitExceeded:
		case PSErrorID.TimesheetUnverifiedTSLineNotAllowed:
		case PSErrorID.TimesheetIncorrectMode:
		case PSErrorID.TimesheetInvalidApprover:
		case PSErrorID.TimesheetFutureReportingNotAllowed:
		case PSErrorID.TimesheetIncorrectPeriod:
		case PSErrorID.TimesheetPeriodClosed:
		case PSErrorID.TimesheetPendingLines:
		case PSErrorID.TimesheetInvalidDateRange:
		case PSErrorID.GeneralRowDoesNotExist:
		case PSErrorID.ActiveCacheInvalidDataFormat:
		case PSErrorID.ActiveCacheUnsupportedDataFormatVersion:
		case PSErrorID.ActiveCacheInvalidQueuedMessageType:
		case PSErrorID.ActiveCacheNullQueuedMessage:
		case PSErrorID.ActiveCacheQueuedMessageExecutionError:
		case PSErrorID.ActiveCacheInvalidDataSize:
		case PSErrorID.ActiveCacheQueueJobAlreadyStarted:
		case PSErrorID.ActiveCacheInvalidQueuedMessageFormat:
		case PSErrorID.ActiveCacheUnsupportedQueuedMessageVersion:
		case PSErrorID.ActiveCacheUnsupportedQueueDataType:
		case PSErrorID.ActiveCacheInvalidVersionStampForSave:
		case PSErrorID.ActiveCacheProjectTypeMismatch:
		case PSErrorID.StatusReportsUnknownError:
		case PSErrorID.StatusReportsPeriodUnmatched:
		case PSErrorID.StatusReportsPeriodUnavailable:
		case PSErrorID.StatusReportsInvalidFormInput:
		case PSErrorID.WSSCreateSiteFailure:
		case PSErrorID.WSSCannotCreateWebWithBlankName:
		case PSErrorID.WSSWebAlreadyExists:
		case PSErrorID.WSSInvalidProjectUID:
		case PSErrorID.WSSProjectAlreadyHasSpWeb:
		case PSErrorID.WSSWebDoesNotExist:
		case PSErrorID.WSSSpWebAlreadyLinkedToProject:
		case PSErrorID.WSSWorkspaceUrlPathTooLong:
		case PSErrorID.WSSWorkspaceNameContainsIllegalChars:
		case PSErrorID.WSSInvalidWssServerUid:
		case PSErrorID.WSSWrongWebTemplateLCID:
		case PSErrorID.WSSWrongWebTemplate:
		case PSErrorID.WSSWebIsNotProjectWorkspace:
		case PSErrorID.WSSOLPCreateLinkFailure:
		case PSErrorID.WSSOLPDeleteWebObjectLinkError:
		case PSErrorID.SecurityGroupCouldNotBeCreated:
		case PSErrorID.SecurityFieldAccessIDInvalid:
		case PSErrorID.SecurityDuplicateCategoryUid:
		case PSErrorID.SecurityDuplicateGroupUid:
		case PSErrorID.SecurityDuplicateTemplateUid:
		case PSErrorID.SecurityInvalidTemplateUidRef:
		case PSErrorID.SecurityInvalidGlobalPermission:
		case PSErrorID.SecurityInvalidCategoryPermission:
		case PSErrorID.GeneralInvalidColumnValue:
		case PSErrorID.GeneralInvalidDataRowState:
		case PSErrorID.AdminUnableToMerge:
		case PSErrorID.GeneralDuplicatedNames:
		case PSErrorID.GeneralReadOnlyColumn:
		case PSErrorID.GeneralReadOnlyRow:
		case PSErrorID.GeneralNotNullColumn:
		case PSErrorID.GeneralObjectAlreadyExists:
		case PSErrorID.GeneralInvalidObject:
		case PSErrorID.GeneralInvalidOperation:
		case PSErrorID.GeneralInvalidCharacters:
		case PSErrorID.GeneralNameCannotBeBlank:
		case PSErrorID.GeneralInvalidOperationOnReadOnlyValue:
		case PSErrorID.GeneralInvalidDateOverlap:
		case PSErrorID.RulesNameTooLong:
		case PSErrorID.RulesDescriptionTooLong:
		case PSErrorID.RulesInvalidRuleType:
		case PSErrorID.RulesInvalidConditionType:
		case PSErrorID.RulesInvalidOperatorType:
		case PSErrorID.RulesInvalidListItemType:
		case PSErrorID.RulesNameInvalidCharacters:
		case PSErrorID.RulesDescriptionInvalidCharacters:
		case PSErrorID.RulesInvalidValueType:
		case PSErrorID.ProjectCheckoutFailed:
		case PSErrorID.AdminInvalidTimePeriodState:
		case PSErrorID.ProjectDetailPagesStrategicImpactRatingRequired:
			return PJUtility.GetLocalizedString("SHARED_ERRMSG_UNKNOWNERR");
		default:
			return null;
		}
	}
}
