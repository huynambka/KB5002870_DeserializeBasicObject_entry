using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.Utility;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PWAViewReportField
{
	public string Name { get; set; }

	public string SQLName { get; set; }

	public int ConvType { get; set; }

	public int Width { get; set; }

	public byte AutoSize { get; set; }

	public int Order { get; set; }

	public int IsCustomField { get; set; }

	public int IsFormula { get; set; }

	public Guid FieldUID { get; set; }

	public Guid? TableUID { get; set; }

	public byte Group { get; set; }

	public bool Editable { get; set; }

	public bool SuperEditable { get; set; }

	public bool IsReadOnly { get; set; }

	public string Label { get; set; }

	public bool IsHidden { get; set; }
}
