using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint;

internal class SPCustomViewElement : SPElementDefinition, IComparable<SPCustomViewElement>
{
	internal const string c_tagCustomView = "CustomView";

	internal const string c_attrListType = "ListType";

	internal const string c_attrListViewType = "ListViewType";

	internal const string c_attrSequence = "Sequence";

	internal const string c_attrTitle = "Title";

	internal const string c_attrType = "Type";

	internal const string c_attrViewChromeTemplateId = "ViewChromeTemplateId";

	internal const string c_attrAccessKey = "AccessKey";

	internal const string c_attrImageName = "ImageName";

	internal const string c_attrImageWidth = "ImageWidth";

	internal const string c_attrImageHeight = "ImageHeight";

	public static string RootTag => "CustomView";

	public string ListType => GetRootAttrVal("ListType");

	public string ListViewType => GetRootAttrVal("ListViewType");

	public int Sequence => GetRootAttrAsInt32("Sequence", int.MaxValue);

	public string Title => GetRootAttrVal("Title");

	public string Type => GetRootAttrVal("Type");

	public string ViewChromeTemplateId => GetRootAttrVal("ViewChromeTemplateId");

	public string AccessKey => GetRootAttrVal("AccessKey");

	public string ImageName => GetRootAttrVal("ImageName");

	public int ImageWidth => GetRootAttrAsInt32("ImageWidth", int.MaxValue);

	public int ImageHeight => GetRootAttrAsInt32("ImageHeight", int.MaxValue);

	int IComparable<SPCustomViewElement>.CompareTo(SPCustomViewElement cvwOtherView)
	{
		int sequence = cvwOtherView.Sequence;
		return Sequence - sequence;
	}
}
