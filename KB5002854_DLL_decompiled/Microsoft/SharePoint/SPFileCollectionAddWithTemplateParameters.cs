using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFileCollectionAddWithTemplateParameters
{
	private readonly string m_templateFilePath;

	private readonly SPTemplateFileType m_TemplateFileType = SPTemplateFileType.Invalid;

	internal string TemplateFilePath
	{
		get
		{
			string text = null;
			return m_TemplateFileType switch
			{
				SPTemplateFileType.StandardPage => "pages\\viewpage.aspx", 
				SPTemplateFileType.WikiPage => "DocumentTemplates\\wkpstd.aspx", 
				SPTemplateFileType.FormPage => "pages\\form.aspx", 
				SPTemplateFileType.ClientSidePage => "DocumentTemplates\\cspstd.aspx", 
				_ => m_templateFilePath, 
			};
		}
	}

	public bool ForceRequiredCheckout { get; set; }

	internal bool ForcePublish { get; set; }

	public SPFileCollectionAddWithTemplateParameters(SPTemplateFileType templateFileType)
	{
		if (templateFileType == SPTemplateFileType.Invalid || !Enum.IsDefined(typeof(SPTemplateFileType), templateFileType))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(859204471u, ULSCat.msoulscat_WSS_Files, "templateFileType", typeof(ArgumentException));
		}
		m_TemplateFileType = templateFileType;
	}

	internal SPFileCollectionAddWithTemplateParameters(string templateFilePath)
	{
		if (string.IsNullOrEmpty(templateFilePath))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(TaggingUtilities.ReserveTag(37042310u), ULSCat.msoulscat_WSS_Files, "templateFilePath", typeof(ArgumentNullException));
		}
		m_templateFilePath = templateFilePath;
	}
}
