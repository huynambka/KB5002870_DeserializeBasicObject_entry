using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint;

internal class SPListTemplateElement : SPElementDefinition, IComparable<SPListTemplateElement>
{
	public static string RootTag => "ListTemplate";

	public string Name => GetRootAttrVal("Name");

	public string DisplayName => GetRootAttrVal("DisplayName");

	public string Type => GetRootAttrVal("Type");

	public string BaseType => GetRootAttrVal("BaseType");

	public string OnQuickLaunch => GetRootAttrVal("OnQuickLaunch");

	public string SecurityBits => GetRootAttrVal("SecurityBits");

	public int Sequence => GetRootAttrAsInt32("Sequence", int.MaxValue);

	public string Description => GetRootAttrVal("Description");

	public string Image => GetRootAttrVal("Image");

	public string NewPage => GetRootAttrVal("NewPage");

	public string EditPage => GetRootAttrVal("EditPage");

	public string SyncType => GetRootAttrVal("SyncType");

	int IComparable<SPListTemplateElement>.CompareTo(SPListTemplateElement ltplOtherElement)
	{
		int sequence = ltplOtherElement.Sequence;
		return Sequence - sequence;
	}
}
