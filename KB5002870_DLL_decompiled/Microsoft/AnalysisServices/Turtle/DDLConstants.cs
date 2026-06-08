using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public static class DDLConstants
{
	public static XName Create = XNS.tmddl + "Create";

	public static XName Alter = XNS.tmddl + "Alter";

	public static XName Rename = XNS.tmddl + "Rename";

	public static XName Delete = XNS.tmddl + "Delete";

	public static XName Refresh = XNS.tmddl + "Refresh";

	public static XName Upgrade = XNS.tmddl + "Upgrade";

	public static XName SequencePoint = XNS.tmddl + "SequencePoint";

	public static XName DatabaseID = XNS.tmddl + "DatabaseID";

	public static XName Model = XNS.tmddl + "Model";

	public static XName Tables = XNS.tmddl + "Tables";

	public static XName row = XNS.rst + "row";

	public static XName NameColumn = XNS.rst + "Name";
}
