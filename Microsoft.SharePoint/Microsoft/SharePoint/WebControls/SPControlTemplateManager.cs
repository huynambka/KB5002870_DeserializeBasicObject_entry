using System;
using System.Collections;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002332 RID: 9010
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPControlTemplateManager : Control, INamingContainer
	{
		// Token: 0x060161B0 RID: 90544 RVA: 0x008752C5 File Offset: 0x008734C5
		public static ITemplate GetTemplateByName(string templateName)
		{
			return SPControlTemplateManager.GetTemplateByName(templateName, SPUtility.ContextCompatibilityLevel);
		}

		// Token: 0x060161B1 RID: 90545 RVA: 0x008752D4 File Offset: 0x008734D4
		public static ITemplate GetTemplateByName(string templateName, int compatibilityLevel)
		{
			if (HttpContext.Current == null || string.IsNullOrEmpty(templateName))
			{
				return null;
			}
			Hashtable templateCollection = SPControlTemplateManager.GetTemplateCollection(compatibilityLevel);
			ITemplate template = (ITemplate)templateCollection[templateName];
			if (template == null)
			{
				ULS.SendTraceTag(946155888U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Control template \"{0}\" does not exist.", new object[] { templateName });
			}
			return template;
		}

		// Token: 0x1700696C RID: 26988
		// (get) Token: 0x060161B2 RID: 90546 RVA: 0x0087532C File Offset: 0x0087352C
		private static object InternalSyncObject
		{
			get
			{
				if (SPControlTemplateManager._internalSyncObject == null)
				{
					object obj = new object();
					Interlocked.CompareExchange(ref SPControlTemplateManager._internalSyncObject, obj, null);
				}
				return SPControlTemplateManager._internalSyncObject;
			}
		}

		// Token: 0x060161B3 RID: 90547 RVA: 0x00875358 File Offset: 0x00873558
		private static Hashtable GetTemplateCollection(int compatibilityLevel)
		{
			if (compatibilityLevel == 14)
			{
				if (SPControlTemplateManager.s_templateTablePrevious == null && HttpContext.Current != null)
				{
					lock (SPControlTemplateManager.InternalSyncObject)
					{
						if (SPControlTemplateManager.s_templateTablePrevious == null)
						{
							SPControlTemplateManager.s_templateTablePrevious = SPControlTemplateManager.PopulateControlTemplateTable(SPControlTemplateManager.GetSystemTemplateLocation(compatibilityLevel));
						}
					}
				}
				return SPControlTemplateManager.s_templateTablePrevious;
			}
			if (SPControlTemplateManager.s_templateTableCurrent == null && HttpContext.Current != null)
			{
				lock (SPControlTemplateManager.InternalSyncObject)
				{
					if (SPControlTemplateManager.s_templateTableCurrent == null)
					{
						SPControlTemplateManager.s_templateTableCurrent = SPControlTemplateManager.PopulateControlTemplateTable(SPControlTemplateManager.GetSystemTemplateLocation(compatibilityLevel));
					}
				}
			}
			return SPControlTemplateManager.s_templateTableCurrent;
		}

		// Token: 0x060161B4 RID: 90548 RVA: 0x00875414 File Offset: 0x00873614
		private static void LoadControlTemplate(Hashtable templateTable, string controlTemplateFile)
		{
			Control control = null;
			try
			{
				control = new Page
				{
					AppRelativeTemplateSourceDirectory = "~"
				}.LoadControl(controlTemplateFile);
			}
			catch (Exception ex)
			{
				string @string = SPResource.GetString("LoadControlTemplateFail", new object[] { controlTemplateFile, ex.Message });
				ULSEvent.eventULS7043.Send(@string);
			}
			if (control != null)
			{
				foreach (object obj in control.Controls)
				{
					Control control2 = (Control)obj;
					if (control2 is RenderingTemplate)
					{
						if (templateTable[control2.ID] != null)
						{
							ULS.SendTraceTag(943224692U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Control template file \"{0}\" contains control template \"{1}\" that override an existing one.", new object[] { controlTemplateFile, control2.ID });
						}
						templateTable[control2.ID] = ((RenderingTemplate)control2).Template;
					}
				}
			}
		}

		// Token: 0x060161B5 RID: 90549 RVA: 0x00875530 File Offset: 0x00873730
		private static Hashtable PopulateControlTemplateTable(string systemTemplateLocation)
		{
			Hashtable hashtable = new Hashtable();
			string text = HttpContext.Current.Server.MapPath(systemTemplateLocation);
			DirectoryInfo directoryInfo = new DirectoryInfo(text);
			FileInfo[] files = directoryInfo.GetFiles("*.ascx");
			string text2 = systemTemplateLocation + SPControlTemplateManager.defaultTemplateFile;
			string text3 = systemTemplateLocation + SPControlTemplateManager.mobileDefaultTemplateFile;
			SPControlTemplateManager.LoadControlTemplate(hashtable, text2);
			SPControlTemplateManager.LoadControlTemplate(hashtable, text3);
			foreach (FileInfo fileInfo in files)
			{
				if (!(fileInfo.Name == SPControlTemplateManager.defaultTemplateFile) && !(fileInfo.Name == SPControlTemplateManager.mobileDefaultTemplateFile))
				{
					text2 = systemTemplateLocation + fileInfo.Name;
					SPControlTemplateManager.LoadControlTemplate(hashtable, text2);
				}
			}
			return hashtable;
		}

		// Token: 0x060161B6 RID: 90550 RVA: 0x008755EC File Offset: 0x008737EC
		private static string GetSystemTemplateLocation(int compatibilityLevel)
		{
			return "/" + SPUtility.GetControlTemplatesFolder(compatibilityLevel) + "/";
		}

		// Token: 0x0400E2CF RID: 58063
		private static object _internalSyncObject;

		// Token: 0x0400E2D0 RID: 58064
		private static string defaultTemplateFile = "DefaultTemplates.ascx";

		// Token: 0x0400E2D1 RID: 58065
		private static string mobileDefaultTemplateFile = "MobileDefaultTemplates.ascx";

		// Token: 0x0400E2D2 RID: 58066
		private static Hashtable s_templateTableCurrent;

		// Token: 0x0400E2D3 RID: 58067
		private static Hashtable s_templateTablePrevious;
	}
}
