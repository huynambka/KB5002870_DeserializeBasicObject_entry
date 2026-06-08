using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.AnalysisServices.AdomdClient;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ScorecardFilterWebPart : MultiValuedUserInputFilterWebPart, IScorecardFilterValues
{
	private string scorecardWebPartId;

	private PersistableSharePointUri odcUri;

	private string dimensionName;

	private string hierarchyName;

	private AnalysisServicesFilterValuesPicker picker;

	private bool encodeSelectionsAsSet;

	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public ReadOnlyCollection<string> ParameterMemberUniqueNames => ParameterValues;

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	protected override bool AutoPostBack
	{
		get
		{
			((Control)(object)this).EnsureChildControls();
			return picker.AutoPostBack;
		}
		set
		{
			((Control)(object)this).EnsureChildControls();
			picker.AutoPostBack = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string ScorecardWebPartId
	{
		get
		{
			return scorecardWebPartId;
		}
		set
		{
			scorecardWebPartId = value;
		}
	}

	[ManagedLink]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string OdcFileName
	{
		get
		{
			if (odcUri != null)
			{
				return odcUri.PersistableUrl.ToString();
			}
			return string.Empty;
		}
		set
		{
			odcUri = PersistableSharePointUri.Create(value);
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string DimensionName
	{
		get
		{
			return dimensionName;
		}
		set
		{
			dimensionName = value;
		}
	}

	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool EncodeSelectionsAsSet
	{
		get
		{
			return encodeSelectionsAsSet;
		}
		set
		{
			encodeSelectionsAsSet = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string HierarchyName
	{
		get
		{
			return hierarchyName;
		}
		set
		{
			hierarchyName = value;
		}
	}

	[Browsable(false)]
	public override bool AllowMultipleSelections
	{
		get
		{
			return !encodeSelectionsAsSet;
		}
		set
		{
		}
	}

	[Browsable(false)]
	public override bool ShowEmptyValue
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override bool FilterConfigured
	{
		get
		{
			if (odcUri != null && !string.IsNullOrEmpty(dimensionName) && !string.IsNullOrEmpty(hierarchyName))
			{
				return base.FilterConfigured;
			}
			return false;
		}
	}

	protected override string UpdateSelectedValuesScript
	{
		get
		{
			((Control)(object)this).EnsureChildControls();
			return picker.UpdatePickerValuesScriptFunction;
		}
	}

	[LocalizableConnectionProvider("ScorecardConnectionLabel", "IScorecardFilterValues", typeof(FilterProviderConnectionPoint), AllowsMultipleConnections = true)]
	public IScorecardFilterValues GetScorecardFilterValuesProvider()
	{
		return this;
	}

	protected override void AddCustomEditorControls(ICustomEditorPart customEditorPart)
	{
		base.AddCustomEditorControls(customEditorPart);
		ControlCollection controlCollection = customEditorPart.EnsureGrouping(string.Empty);
		OdcFileNameEditor odcFileNameEditor = new OdcFileNameEditor();
		DimensionEditor dimensionEditor = new DimensionEditor(odcFileNameEditor);
		controlCollection.Add(odcFileNameEditor);
		controlCollection.Add(dimensionEditor);
		controlCollection.Add(new HierarchyEditor(odcFileNameEditor, dimensionEditor));
		FilterPropertyEditorControl<ScorecardFilterWebPart> filterPropertyEditorControl = new FilterPropertyEditorControl<ScorecardFilterWebPart>(new BooleanPropertyEditor<ScorecardFilterWebPart>(WCUtil.Text((LocStringId)2165), "EncodeSelectionsAsSet", "AS_encodeAsSet"));
		filterPropertyEditorControl.DisableWhenConnected = true;
		controlCollection.Add(filterPropertyEditorControl);
		ControlCollection controlCollection2 = customEditorPart.EnsureGrouping(StringResourceManager.GetString((LocStringId)2164));
		controlCollection2.Add(new DefaultValueEditor());
	}

	public override void ClearCachedState()
	{
		((Control)(object)this).EnsureChildControls();
		picker.SelectedItems.Clear();
		base.ClearCachedState();
	}

	protected override string[] GetExternalValues()
	{
		string[] externalValues = base.GetExternalValues();
		if (!EncodeSelectionsAsSet || externalValues == null || externalValues.Length == 0)
		{
			return externalValues;
		}
		string text = FindASet(externalValues);
		if (text != null)
		{
			if (externalValues.Length == 1)
			{
				return externalValues;
			}
			ULS.SendTraceTag(947483184u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2168), new object[1] { ((Part)(object)this).Title }));
			return new string[1] { text };
		}
		return new string[1] { EncodeAsSet(externalValues) };
	}

	protected override string[] GetUserSelectedValues()
	{
		((Control)(object)this).EnsureChildControls();
		string[] array = FilterValues.PairsToValues(picker.SelectedItems);
		if (EncodeSelectionsAsSet && array != null && array.Length != 0 && !IsASet(array[0]))
		{
			return new string[1] { EncodeAsSet(array) };
		}
		return array;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		picker = new AnalysisServicesFilterValuesPicker();
		picker.ID = "AsPicker";
		picker.OnValueChangedClientScript = "SetApplyFiltersToActiveIfPresent();";
		base.Controls.Add(picker);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((Control)(object)this).EnsureChildControls();
		picker.Configuration.OdcFile = ((odcUri == null) ? string.Empty : odcUri.AlternateAccessUrl.ToString());
		picker.Configuration.DimensionName = dimensionName;
		picker.Configuration.HierarchyName = hierarchyName;
		picker.Configuration.EncodesSelectionsAsSet = EncodeSelectionsAsSet;
		picker.Width = base.FilterMainControlWidth;
		EnsureDefaultPickerValues(picker.SelectedItems);
		base.OnPreRender(e);
	}

	protected override ResolutionResult ResolveExternalValues(string[] externalValues, out FilterValuePair[] resolvedPairs)
	{
		resolvedPairs = null;
		try
		{
			KPIHelper.OpenConnectionAndCube(KPIHelper.GetODCData(OdcFileName), out var _, out var cube, remapSsoCredsExceptions: false);
			if (cube == (CubeDef)null)
			{
				ULS.SendTraceTag(947483185u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Analysis services filter named '" + ((Part)(object)this).Title + "' unable to connect to the cube to validate default values.");
				return ResolutionResult.Error;
			}
			string text = (EncodeSelectionsAsSet ? FindASet(externalValues) : null);
			if (text != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				string[] setMembers = GetSetMembers(text);
				foreach (string memberName in setMembers)
				{
					if (stringBuilder.Length != 0)
					{
						stringBuilder.Append("; ");
					}
					if (!IsValidMember(cube, memberName, out var caption))
					{
						return ResolutionResult.InvalidValue;
					}
					stringBuilder.Append(caption);
				}
				resolvedPairs = new FilterValuePair[1]
				{
					new FilterValuePair(text, stringBuilder.ToString())
				};
			}
			else
			{
				FilterValuePair[] array = new FilterValuePair[externalValues.Length];
				for (int j = 0; j < array.Length; j = checked(j + 1))
				{
					string caption2 = null;
					if (externalValues[j] != null && !IsValidMember(cube, externalValues[j], out caption2))
					{
						return ResolutionResult.InvalidValue;
					}
					ref FilterValuePair reference = ref array[j];
					reference = new FilterValuePair(externalValues[j], caption2);
				}
				resolvedPairs = array;
			}
			return ResolutionResult.Success;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(930642539u, ULSCat.msoulscat_SPS_BusinessData, ex);
			return ResolutionResult.Error;
		}
	}

	protected override string SerializeConfiguration()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("OdcFileName=").Append(OdcFileName).Append(';')
			.Append("HierarchyName=")
			.Append(HierarchyName)
			.Append(';')
			.Append("DimensionName=")
			.Append(DimensionName)
			.Append(';')
			.Append("EncodeSelectionsAsSet=")
			.Append(EncodeSelectionsAsSet)
			.Append(';');
		return stringBuilder.ToString();
	}

	private static bool IsValidMember(CubeDef cube, string memberName, out string caption)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		caption = null;
		try
		{
			Member val = (Member)cube.GetSchemaObject((SchemaObjectType)4, memberName);
			if (val == (Member)null)
			{
				return false;
			}
			caption = val.Caption;
			return true;
		}
		catch (ArgumentException)
		{
			return false;
		}
		catch (AdomdErrorResponseException)
		{
			return false;
		}
	}

	private static string EncodeAsSet(string[] members)
	{
		if (members == null || members.Length == 0)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		stringBuilder.Append('{');
		foreach (string value in members)
		{
			if (flag)
			{
				stringBuilder.Append(',');
			}
			else
			{
				flag = true;
			}
			stringBuilder.Append(value);
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	internal static bool IsASet(string value)
	{
		if (value == null)
		{
			return false;
		}
		value = value.Trim();
		if (value.StartsWith("{", StringComparison.Ordinal))
		{
			return value.EndsWith("}", StringComparison.Ordinal);
		}
		return false;
	}

	internal static string[] GetSetMembers(string cubeSet)
	{
		cubeSet = cubeSet.Trim('{', '}', ' ');
		return StringUtils.SplitIgnoringWhitespace(cubeSet, ",");
	}

	private static string FindASet(string[] values)
	{
		if (values != null)
		{
			foreach (string text in values)
			{
				if (IsASet(text))
				{
					return text;
				}
			}
		}
		return null;
	}
}
