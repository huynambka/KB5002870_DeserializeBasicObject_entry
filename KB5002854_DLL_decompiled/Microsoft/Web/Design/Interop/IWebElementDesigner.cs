using System;
using System.Runtime.InteropServices;
using System.Web.UI;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("FBA8662A-27E9-4EAE-A6D4-37B71489D76C")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IWebElementDesigner
{
	[return: MarshalAs(UnmanagedType.Bool)]
	bool AllowResize();

	void ApplyAutoFormat([In][MarshalAs(UnmanagedType.LPWStr)] string autoFormat, [In][MarshalAs(UnmanagedType.Bool)] bool isSkin);

	[return: MarshalAs(UnmanagedType.Bool)]
	bool EditableRegionSupportsServerControlsOnly([In][MarshalAs(UnmanagedType.I4)] int indexRegion);

	void EditTemplateGroup([In][MarshalAs(UnmanagedType.I4)] int indexTemplateGroup);

	void ExecuteVerb([In][MarshalAs(UnmanagedType.I4)] int indexVerb);

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetAutoFormatPreviewHtml([In][MarshalAs(UnmanagedType.LPWStr)] string autoFormat, [In][MarshalAs(UnmanagedType.Bool)] bool isSkin);

	[return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)]
	string[] GetAvailableSkins();

	[return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)]
	string[] GetAvailableAutoFormats();

	[return: MarshalAs(UnmanagedType.I4)]
	ControlContentType GetContentType();

	[return: MarshalAs(UnmanagedType.IUnknown)]
	object GetControl();

	[return: MarshalAs(UnmanagedType.I4)]
	ControlCategories GetControlCategories();

	[return: MarshalAs(UnmanagedType.I4)]
	int GetCurrentTemplateGroupIndex();

	[return: MarshalAs(UnmanagedType.IUnknown)]
	DataBindingCollection GetDataBindings();

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetEditableRegionContent([In][MarshalAs(UnmanagedType.I4)] int indexRegion);

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetEditableRegionWatermarkText([In][MarshalAs(UnmanagedType.I4)] int indexRegion);

	[return: MarshalAs(UnmanagedType.IUnknown)]
	ExpressionBindingCollection GetExpressionBindings();

	[return: MarshalAs(UnmanagedType.Struct)]
	object GetProperty([In][MarshalAs(UnmanagedType.LPWStr)] string propertyName);

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetRegionDescription([In][MarshalAs(UnmanagedType.I4)] int indexRegion);

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetRegionName([In][MarshalAs(UnmanagedType.I4)] int indexRegion);

	[return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)]
	string[] GetTemplateGroupNames();

	[return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)]
	string[] GetVerbDisplayNames();

	[return: MarshalAs(UnmanagedType.Bool)]
	bool IsContainerControl();

	[return: MarshalAs(UnmanagedType.Bool)]
	bool IsContentDirty();

	[return: MarshalAs(UnmanagedType.Bool)]
	bool IsNonVisualControl();

	[return: MarshalAs(UnmanagedType.Bool)]
	bool IsRegionEditable([In][MarshalAs(UnmanagedType.I4)] int indexRegion);

	void OnClick([In][MarshalAs(UnmanagedType.I4)] int indexRegion, [In][MarshalAs(UnmanagedType.Struct)] POINT pt);

	void OnMove();

	void OnPaint([In] IntPtr hDC, [In][MarshalAs(UnmanagedType.Struct)] RECT rcBounds);

	void OnSave();

	void OnSetAttribute([In][MarshalAs(UnmanagedType.LPWStr)] string attributeName, [In][MarshalAs(UnmanagedType.LPWStr)] string attributeValue);

	void OnUserControlLoadComplete();

	void RefreshDataSourceSchema();

	[return: MarshalAs(UnmanagedType.Bool)]
	bool RegionIsNamingContainer([In][MarshalAs(UnmanagedType.I4)] int indexRegion);

	[return: MarshalAs(UnmanagedType.Bool)]
	bool RegionNeedsHighlight([In][MarshalAs(UnmanagedType.I4)] int indexRegion);

	void SetDesignTimeAttribute([In][MarshalAs(UnmanagedType.LPWStr)] string attributeName, [In][MarshalAs(UnmanagedType.Struct)] object attributeValue);

	void SetEditableRegionContent([In][MarshalAs(UnmanagedType.I4)] int indexRegion, [In][MarshalAs(UnmanagedType.LPWStr)] string content);

	void SetExtents([In][MarshalAs(UnmanagedType.Struct)] object width, [In][MarshalAs(UnmanagedType.Struct)] object height);

	void SetFormatProperty([In][MarshalAs(UnmanagedType.I4)] int propertyId, [In][MarshalAs(UnmanagedType.Struct)] object propertyValue);

	[return: MarshalAs(UnmanagedType.Bool)]
	bool SetProperty([In][MarshalAs(UnmanagedType.LPWStr)] string propertyName, [In][MarshalAs(UnmanagedType.Struct)] object propertyValue);

	[return: MarshalAs(UnmanagedType.Bool)]
	bool ShouldHighlightRegion([In][MarshalAs(UnmanagedType.I4)] int indexRegion);

	[return: MarshalAs(UnmanagedType.Bool)]
	bool SupportsStyle();

	[return: MarshalAs(UnmanagedType.Bool)]
	bool TemplateIsNamingContainer([In][MarshalAs(UnmanagedType.LPWStr)] string templateName);

	void UpdateView();
}
