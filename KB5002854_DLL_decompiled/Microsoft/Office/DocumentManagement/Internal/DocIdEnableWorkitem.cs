using System;
using System.Globalization;
using System.IO;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.DocumentManagement.Internal;

public class DocIdEnableWorkitem
{
	public bool fEnable;

	public bool fScheduleAssignment;

	public bool fOverwriteExisting;

	public bool fDocsetCtUpdateOnly;

	public string prefix;

	public static void ScheduleWorkitem(SPSite site, string Prefix, bool Enable, bool ScheduleAssignment, bool OverwriteExisting, bool DocsetCtUpdateOnly)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		string url = site.Url;
		ULS.SendTraceTag(1668182071u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID Enable: ScheduleWorkitem for '{0}': enable={1}, schedule={2}, overwrite={3}", url, Enable, ScheduleAssignment, OverwriteExisting);
		ULS.SendTraceTag(1668182072u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID Enable: ScheduleWorkitem called for site '{0}' by this stack: {1}", url, Environment.StackTrace);
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(DocIdEnableWorkitem));
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		DocIdEnableWorkitem docIdEnableWorkitem = new DocIdEnableWorkitem();
		docIdEnableWorkitem.fEnable = Enable;
		docIdEnableWorkitem.fScheduleAssignment = ScheduleAssignment;
		docIdEnableWorkitem.fOverwriteExisting = OverwriteExisting;
		docIdEnableWorkitem.fDocsetCtUpdateOnly = DocsetCtUpdateOnly;
		docIdEnableWorkitem.prefix = Prefix;
		xmlSerializer.Serialize(stringWriter, docIdEnableWorkitem);
		string text = stringWriter.ToString();
		stringWriter.Dispose();
		site.AddWorkItem(Guid.Empty, DateTime.Now.AddMinutes(30.0).ToUniversalTime(), DocIdEnableWorkItemJobDefinition.DocIdEnableWIType, site.RootWeb.ID, site.ID, 1, false, Guid.Empty, Guid.Empty, ((SPMember)site.RootWeb.CurrentUser).ID, (byte[])null, text, Guid.Empty);
		ULS.SendTraceTag(1668182073u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "Document ID Enable: ScheduleWorkitem for '{0}' leaving", url);
	}
}
