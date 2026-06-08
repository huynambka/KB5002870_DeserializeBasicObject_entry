using System;
using System.Globalization;
using System.Reflection;
using System.Resources;

namespace Microsoft.Web.Design;

public sealed class SR
{
	public enum Ids
	{
		IDS_Null,
		arrow,
		AddedChildControlAtInvalidLocation,
		AddedControlContainingChild,
		AddInvalidControl,
		BDLAFAutoFormatVerb,
		BDLAFAutoFormatVerbDesc,
		BDLAFAutoFormatTransactionDescription,
		DefaultReadWriteDesignerDescription,
		DefaultTemplateDescription,
		DefaultTemplateWatermark,
		InvalidReferenceControl,
		NonMobileControlOnPageWarning,
		NonMobileControlCreatedWarning,
		MobileMessageBoxTitle,
		PropertyNotClsCompliant,
		DesignerActionPanelCouldNotFindProperty,
		DesignerActionPanelCouldNotConvertValue,
		DesignerActionPanelErrorSettingValue,
		DesignerActionPanelErrorInvokingAction,
		UIServiceHelperErrorCaption,
		RTL,
		SmartTasksDescriptionSelectTemplates,
		SmartTasksEditTemplates,
		SmartTasksEndTemplateEditing,
		SmartTasksLabelSelectTemplates,
		SmartTasksLabelTemplateSection,
		SmartTasksSubTitleTemplateEditing,
		SmartTasksTitle,
		DfwpFilter,
		DfwpSort,
		DfwpPaging,
		DfwpEditColumn,
		DfwpLayout,
		DfwpMoreOptions,
		DfwpPreview,
		DfwpConditionalFormatting,
		DfwpConnection,
		DfwpParameters,
		DfwpXSLSOURCE,
		DfwpChooseDataSource,
		DfwpRefreshDataView,
		DfwpUpgrade,
		DfwpSortGroup,
		TRSAssemblyNotFound,
		TRSTypeNotFound,
		OnlyInvariantCulture,
		ResourceFileNameTooLong,
		NoResourceWriter,
		CannotHaveMultipleBoundEntries,
		CannotLocalizeMobileForm,
		RemoteClientRequestRequestError,
		RemoteCommitChanges,
		RemoteCommitChangesDescription,
		RemoteFetchingPreview,
		RemoteFetchPreviewError,
		RemoteNoPreview,
		RemoteServerResponseGeneral,
		RemoteServerResponseError,
		WFDSmartTasksErrorCreatingPanel,
		PreviewDefault,
		PreviewAll,
		PreviewOne,
		PreviewFive,
		PreviewTen,
		PreviewNone,
		PreviewFormEdit,
		PreviewFormInsert,
		PreviewSampleData,
		PreviewSampleDataToolTip,
		TemplateHeaderBackground,
		FormatAsText,
		FormatAsRichText,
		FormatAsBoolean,
		FormatAsNumber,
		FormatAsCurrency,
		FormatAsDateTime,
		FormatAsHyperlink,
		FormatAsPicture,
		FormatAsTextBox,
		FormatAsMultilineTextBox,
		FormatAsPasswordTextBox,
		FormatAsDropDownList,
		FormatAsListBox,
		FormatAsDatePicker,
		FormatAsCheckBox,
		FormatAsCheckBoxList,
		FormatAsRadioButton,
		FormatAsRadioButtonList,
		FormatAsListFormField,
		DataFieldNone,
		UserControlLoading,
		BDLAFDefaultSkin,
		DesignTimeHtmlError,
		OOUIDataFieldLabel,
		OOUIDataFieldsLabel,
		OOUIFormatAsLabel,
		FormatAsCurrencyOptions,
		FormatAsDateTimeOptions,
		FormatAsHyperlinkOptions,
		FormatAsNumberOptions,
		FormatAsLabel,
		PreviewActionsToolTip,
		ZoomDesignerAction,
		UnzoomDesignerAction,
		OOUIShowEcbMenu,
		OOUIShowLinkToItem
	}

	private const string s_wzAssemblyName = "Microsoft.Web.Design.Server.intl";

	private const string s_wzAssemblyStrongName = "Microsoft.Web.Design.Server.intl, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	private static readonly ResourceManager s_rm;

	private static readonly string[] s_rgstrIds;

	private static readonly int s_cIds;

	public static ResourceManager ResourceManager => s_rm;

	private SR()
	{
	}

	static SR()
	{
		try
		{
			s_rm = new ResourceManager("Microsoft.Web.Design.Server.intl", Assembly.Load("Microsoft.Web.Design.Server.intl, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c"));
			s_rgstrIds = Enum.GetNames(typeof(Ids));
			s_cIds = s_rgstrIds.Length;
		}
		catch
		{
			s_rm = null;
			s_rgstrIds = null;
			s_cIds = 0;
		}
	}

	public static bool FInited()
	{
		if (s_rm != null)
		{
			return s_rgstrIds != null;
		}
		return false;
	}

	public static string GetString(string wzid)
	{
		string result = null;
		if (FInited() && !string.IsNullOrEmpty(wzid))
		{
			result = s_rm.GetString(wzid);
		}
		return result;
	}

	public static string GetString(string wzid, CultureInfo culture)
	{
		string result = null;
		if (FInited() && !string.IsNullOrEmpty(wzid))
		{
			result = s_rm.GetString(wzid, culture);
		}
		return result;
	}

	public static string GetString(Ids eid)
	{
		string result = null;
		if (FInited())
		{
			string text = WzIdsToString(eid);
			if (!string.IsNullOrEmpty(text))
			{
				result = s_rm.GetString(text);
			}
		}
		return result;
	}

	public static string GetString(Ids eid, CultureInfo culture)
	{
		string result = null;
		if (FInited())
		{
			string text = WzIdsToString(eid);
			if (!string.IsNullOrEmpty(text))
			{
				result = s_rm.GetString(text, culture);
			}
		}
		return result;
	}

	public static string WzIdsToString(Ids eid)
	{
		string result = null;
		if (FInited())
		{
			if (eid >= Ids.IDS_Null && (int)eid < s_cIds)
			{
				result = s_rgstrIds[(int)eid];
			}
		}
		return result;
	}

	[Obsolete("The ResourceManager is statically initialized.")]
	public static void Init()
	{
	}

	[Obsolete("The ResourceManager is statically initialized.")]
	public static bool Init(string strResourceFile)
	{
		return FInited();
	}

	[Obsolete("The ResourceManager is statically initialized.")]
	public static bool Init(string strResourceFile, string strResourceAssembly)
	{
		return FInited();
	}
}
