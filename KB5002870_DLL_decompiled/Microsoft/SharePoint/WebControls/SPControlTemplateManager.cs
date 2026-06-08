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

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPControlTemplateManager : Control, INamingContainer
{
	private static object _internalSyncObject;

	private static string defaultTemplateFile = "DefaultTemplates.ascx";

	private static string mobileDefaultTemplateFile = "MobileDefaultTemplates.ascx";

	private static Hashtable s_templateTableCurrent;

	private static Hashtable s_templateTablePrevious;

	private static object InternalSyncObject
	{
		get
		{
			if (_internalSyncObject == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref _internalSyncObject, value, null);
			}
			return _internalSyncObject;
		}
	}

	public static ITemplate GetTemplateByName(string templateName)
	{
		return GetTemplateByName(templateName, SPUtility.ContextCompatibilityLevel);
	}

	public static ITemplate GetTemplateByName(string templateName, int compatibilityLevel)
	{
		if (HttpContext.Current == null || string.IsNullOrEmpty(templateName))
		{
			return null;
		}
		Hashtable templateCollection = GetTemplateCollection(compatibilityLevel);
		ITemplate template = (ITemplate)templateCollection[templateName];
		if (template == null)
		{
			ULS.SendTraceTag(946155888u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Control template \"{0}\" does not exist.", templateName);
		}
		return template;
	}

	private static Hashtable GetTemplateCollection(int compatibilityLevel)
	{
		if (compatibilityLevel == 14)
		{
			if (s_templateTablePrevious == null && HttpContext.Current != null)
			{
				lock (InternalSyncObject)
				{
					if (s_templateTablePrevious == null)
					{
						s_templateTablePrevious = PopulateControlTemplateTable(GetSystemTemplateLocation(compatibilityLevel));
					}
				}
			}
			return s_templateTablePrevious;
		}
		if (s_templateTableCurrent == null && HttpContext.Current != null)
		{
			lock (InternalSyncObject)
			{
				if (s_templateTableCurrent == null)
				{
					s_templateTableCurrent = PopulateControlTemplateTable(GetSystemTemplateLocation(compatibilityLevel));
				}
			}
		}
		return s_templateTableCurrent;
	}

	private static void LoadControlTemplate(Hashtable templateTable, string controlTemplateFile)
	{
		Control control = null;
		try
		{
			Page page = new Page();
			page.AppRelativeTemplateSourceDirectory = "~";
			control = page.LoadControl(controlTemplateFile);
		}
		catch (Exception ex)
		{
			string @string = SPResource.GetString("LoadControlTemplateFail", controlTemplateFile, ex.Message);
			ULSEvent.eventULS7043.Send(@string);
		}
		if (control == null)
		{
			return;
		}
		foreach (Control control2 in control.Controls)
		{
			if (control2 is RenderingTemplate)
			{
				if (templateTable[control2.ID] != null)
				{
					ULS.SendTraceTag(943224692u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Control template file \"{0}\" contains control template \"{1}\" that override an existing one.", controlTemplateFile, control2.ID);
				}
				templateTable[control2.ID] = ((RenderingTemplate)control2).Template;
			}
		}
	}

	private static Hashtable PopulateControlTemplateTable(string systemTemplateLocation)
	{
		Hashtable hashtable = new Hashtable();
		string path = HttpContext.Current.Server.MapPath(systemTemplateLocation);
		DirectoryInfo directoryInfo = new DirectoryInfo(path);
		FileInfo[] files = directoryInfo.GetFiles("*.ascx");
		string controlTemplateFile = systemTemplateLocation + defaultTemplateFile;
		string controlTemplateFile2 = systemTemplateLocation + mobileDefaultTemplateFile;
		LoadControlTemplate(hashtable, controlTemplateFile);
		LoadControlTemplate(hashtable, controlTemplateFile2);
		FileInfo[] array = files;
		foreach (FileInfo fileInfo in array)
		{
			if (!(fileInfo.Name == defaultTemplateFile) && !(fileInfo.Name == mobileDefaultTemplateFile))
			{
				controlTemplateFile = systemTemplateLocation + fileInfo.Name;
				LoadControlTemplate(hashtable, controlTemplateFile);
			}
		}
		return hashtable;
	}

	private static string GetSystemTemplateLocation(int compatibilityLevel)
	{
		return "/" + SPUtility.GetControlTemplatesFolder(compatibilityLevel) + "/";
	}
}
