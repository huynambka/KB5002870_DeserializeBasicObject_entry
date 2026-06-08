using System;
using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("EE51D718-3103-4DF1-AA7C-924CD757A8F8")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IWebElement
{
	[return: MarshalAs(UnmanagedType.BStr)]
	string GetAttribute([In][MarshalAs(UnmanagedType.LPWStr)] string attributeName);

	[return: MarshalAs(UnmanagedType.Struct)]
	object GetAttributeEx([In][MarshalAs(UnmanagedType.LPWStr)] string attributeName, [In][MarshalAs(UnmanagedType.Bool)] bool isStyleAttribute, [In][MarshalAs(UnmanagedType.Bool)] bool designTimeOnly, [In][MarshalAs(UnmanagedType.Bool)] bool ignoreCase);

	[return: MarshalAs(UnmanagedType.Interface)]
	IWebDataFormElementCallback GetDataFormElementCallback();

	[return: MarshalAs(UnmanagedType.Bool)]
	bool GetForceUseDesignerForChildren();

	[return: MarshalAs(UnmanagedType.Interface)]
	object GetHtmlElement();

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetId();

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetInnerHtml();

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetOuterHtml();

	[return: MarshalAs(UnmanagedType.Interface)]
	IWebElementDesigner GetParentDesigner([MarshalAs(UnmanagedType.I4)] out int indexRegion);

	[return: MarshalAs(UnmanagedType.Struct)]
	RECT GetRegionBounds([In][MarshalAs(UnmanagedType.I4)] int indexRegion);

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetTagName();

	void Invalidate([In][MarshalAs(UnmanagedType.Struct)] RECT rc);

	void LaunchAutoFormatDialog([In] IntPtr parentWindow);

	void LaunchFpDataSourceDesigner();

	void OnBulkEditBegin();

	void OnBulkEditEnd();

	void OnSetDesignTimeAttribute([In][MarshalAs(UnmanagedType.LPWStr)] string attributeName, [In][MarshalAs(UnmanagedType.Struct)] object attributeValue);

	void RecreateElementDesigner([In][MarshalAs(UnmanagedType.Bool)] bool keepDesignTimeHtml);

	void SaveAllRegions();

	void SelectMe();

	void SetAttribute([In][MarshalAs(UnmanagedType.LPWStr)] string attributeName, [In][MarshalAs(UnmanagedType.LPWStr)] string attributeValue);

	void SetAttributeEx([In][MarshalAs(UnmanagedType.LPWStr)] string attributeName, [In][MarshalAs(UnmanagedType.Bool)] bool isStyleAttribute, [In][MarshalAs(UnmanagedType.Bool)] bool designTimeOnly, [In][MarshalAs(UnmanagedType.Bool)] bool ignoreCase, [In][MarshalAs(UnmanagedType.Struct)] object attributeValue);

	void SetEditableRegionContent([In][MarshalAs(UnmanagedType.I4)] int indexRegion, [In][MarshalAs(UnmanagedType.LPWStr)] string content);

	void SetInnerHtml([In][MarshalAs(UnmanagedType.LPWStr)] string innerHtml);

	void UpdateDesignTimeHtml([In][MarshalAs(UnmanagedType.LPWStr)] string designTimeHtml, [In][MarshalAs(UnmanagedType.I4)] int countRegions);

	void UpdateErrorHtml([In][MarshalAs(UnmanagedType.LPWStr)] string errorMessage);

	void ZoomOnElement([In][MarshalAs(UnmanagedType.Bool)] bool zoomIn);

	[return: MarshalAs(UnmanagedType.Bool)]
	bool IsZoomed();
}
