using System.Runtime.InteropServices;

namespace Microsoft.Office.Visio.Server.Model;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal class DocumentInfoMarshal
{
	[MarshalAs(UnmanagedType.LPWStr)]
	private string url;

	[MarshalAs(UnmanagedType.LPWStr)]
	private string title;

	[MarshalAs(UnmanagedType.LPWStr)]
	private string subject;

	[MarshalAs(UnmanagedType.LPWStr)]
	private string creator;

	[MarshalAs(UnmanagedType.LPWStr)]
	private string keywords;

	[MarshalAs(UnmanagedType.LPWStr)]
	private string description;

	[MarshalAs(UnmanagedType.LPWStr)]
	private string category;

	[MarshalAs(UnmanagedType.LPWStr)]
	private string manager;

	[MarshalAs(UnmanagedType.LPWStr)]
	private string company;

	[MarshalAs(UnmanagedType.I1)]
	private bool isMetric;

	[MarshalAs(UnmanagedType.I2)]
	private ushort buildLabel;

	[MarshalAs(UnmanagedType.I1)]
	private bool existDataBindingConflicts;

	[MarshalAs(UnmanagedType.LPWStr)]
	private string languageID;

	[MarshalAs(UnmanagedType.I1)]
	private bool hasExtensionCellDefs;

	public DocumentInfoMarshal(DocumentInfo info)
	{
		url = info.Url;
		title = info.Title;
		subject = info.Subject;
		creator = info.Creator;
		keywords = info.Keywords;
		description = info.Description;
		category = info.Category;
		manager = info.Manager;
		company = info.Company;
		isMetric = info.IsMetric;
		buildLabel = info.BuildLabel;
		existDataBindingConflicts = info.ExistDataBindingConflicts;
		languageID = info.LanguageID;
		hasExtensionCellDefs = info.HasExtensionCellDefs;
	}
}
