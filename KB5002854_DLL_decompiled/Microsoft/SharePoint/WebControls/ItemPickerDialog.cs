using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ItemPickerDialog : PickerDialog
{
	public const string ShowInPickerProperty = "ShowInPicker";

	internal string EntityNamespace => ((ItemPicker)base.EditorControl).EntityNamespace;

	internal string EntityName => ((ItemPicker)base.EditorControl).EntityName;

	internal string SystemInstanceName => ((ItemPicker)base.EditorControl).SystemInstanceName;

	internal bool UsesFileBackedMetadataCatalog => ((ItemPicker)base.EditorControl).UsesFileBackedMetadataCatalog;

	internal IMetadataCatalog MetadataCatalog => ((ItemPicker)base.EditorControl).MetadataCatalog;

	internal string PrimaryColumnName => ((ItemPicker)base.EditorControl).PrimaryColumnName;

	internal string[] GetSecondaryColumnNames()
	{
		return ((ItemPicker)base.EditorControl).GetSecondaryColumnNames();
	}

	public ItemPickerDialog()
		: base(new ItemQueryControl(), new TableResultControl(), new ItemPicker())
	{
	}

	private void FillColumnNames(ArrayList al, bool localized)
	{
		al.Clear();
		string text = null;
		IEntity entity = BdcClientUtil.GetEntity(MetadataCatalog, EntityNamespace, EntityName);
		INamedPropertyDictionary properties = ((IMetadataObject)entity).GetProperties();
		if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("Title"))
		{
			text = (string)((IReadOnlyDictionary<string, object>)(object)properties)["Title"];
		}
		bool flag = false;
		IView defaultView = BdcClientUtil.GetDefaultView(entity);
		foreach (IField item in (IEnumerable<IField>)defaultView.Fields)
		{
			ITypeDescriptor typeDescriptor = item.TypeDescriptor;
			Type dotNetType = typeDescriptor.GetParameter().TypeReflector.GetDotNetType(typeDescriptor);
			if (!dotNetType.IsArray && (text == item.Name || BdcClientUtil.CheckPropertyValue((IMetadataObject)(object)typeDescriptor, "ShowInPicker", typeof(bool), true)))
			{
				string columnName = GetColumnName(typeDescriptor, localized);
				al.Add(columnName);
				flag = true;
			}
		}
		if (flag)
		{
			return;
		}
		foreach (IField item2 in (IEnumerable<IField>)defaultView.Fields)
		{
			ITypeDescriptor typeDescriptor2 = item2.TypeDescriptor;
			Type dotNetType2 = typeDescriptor2.GetParameter().TypeReflector.GetDotNetType(typeDescriptor2);
			if (!dotNetType2.IsArray)
			{
				string columnName2 = GetColumnName(typeDescriptor2, localized);
				al.Add(columnName2);
			}
		}
	}

	private string GetColumnName(ITypeDescriptor type, bool localized)
	{
		if (localized)
		{
			if (((IMetadataObject)type).ContainsLocalizedDisplayName())
			{
				return ((IMetadataObject)type).GetLocalizedDisplayName();
			}
			return ((IMetadataObject)type).GetDefaultDisplayName();
		}
		return ((IMetadataStruct)type).Name;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.EditorControl.CustomProperty = base.CustomProperty;
		base.ErrorMessage = string.Empty;
		base.HtmlMessage = string.Empty;
		try
		{
			base.OnLoad(e);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(892498548u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception thrown while loading the Entity Picker Dialog" + ex.ToString());
			base.HtmlMessage = ConstructPickerError(ex, null, null, execution: false);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		try
		{
			ArrayList columnDisplayNames = ((TableResultControl)base.ResultControl).ColumnDisplayNames;
			FillColumnNames(columnDisplayNames, localized: true);
			ArrayList columnNames = ((TableResultControl)base.ResultControl).ColumnNames;
			FillColumnNames(columnNames, localized: false);
			int count = columnNames.Count;
			if (count == 0)
			{
				base.ErrorMessage = SPResource.GetString("BusinessDataItemPicker_NoColumns_Error");
				ULS.SendTraceTag(892498549u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "No Title or DisplayByDefault columns specified for item picker");
			}
			else
			{
				string value = (100 / count).ToString(CultureInfo.InvariantCulture) + "%";
				ArrayList columnWidths = ((TableResultControl)base.ResultControl).ColumnWidths;
				columnWidths.Clear();
				for (int i = 0; i < count; i++)
				{
					columnWidths.Add(value);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(892498550u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception thrown while initializing the Entity Picker Dialog" + ex.ToString());
			base.HtmlMessage = ConstructPickerError(ex, null, null, execution: false);
		}
		base.OnPreRender(e);
	}

	internal static string ConstructPickerError(Exception ex, ILobSystemInstance sysInst, IEntity entity, bool execution)
	{
		string text = BdcClientUtil.ConstructErrorMessage(ex, sysInst, entity, execution);
		return text = "<span class=\"ms-error\">" + text + "</span>";
	}
}
