using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200147B RID: 5243
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPFileCollectionAddWithTemplateParameters
	{
		// Token: 0x0600D411 RID: 54289 RVA: 0x00541D04 File Offset: 0x0053FF04
		public SPFileCollectionAddWithTemplateParameters(SPTemplateFileType templateFileType)
		{
			if (templateFileType == SPTemplateFileType.Invalid || !Enum.IsDefined(typeof(SPTemplateFileType), templateFileType))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(859204471U, ULSCat.msoulscat_WSS_Files, "templateFileType", typeof(ArgumentException));
			}
			this.m_TemplateFileType = templateFileType;
		}

		// Token: 0x0600D412 RID: 54290 RVA: 0x00541D60 File Offset: 0x0053FF60
		internal SPFileCollectionAddWithTemplateParameters(string templateFilePath)
		{
			if (string.IsNullOrEmpty(templateFilePath))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(TaggingUtilities.ReserveTag(37042310U), ULSCat.msoulscat_WSS_Files, "templateFilePath", typeof(ArgumentNullException));
			}
			this.m_templateFilePath = templateFilePath;
		}

		// Token: 0x170040BF RID: 16575
		// (get) Token: 0x0600D413 RID: 54291 RVA: 0x00541DAC File Offset: 0x0053FFAC
		internal string TemplateFilePath
		{
			get
			{
				string text;
				switch (this.m_TemplateFileType)
				{
				case SPTemplateFileType.StandardPage:
					text = "pages\\viewpage.aspx";
					break;
				case SPTemplateFileType.WikiPage:
					text = "DocumentTemplates\\wkpstd.aspx";
					break;
				case SPTemplateFileType.FormPage:
					text = "pages\\form.aspx";
					break;
				case SPTemplateFileType.ClientSidePage:
					text = "DocumentTemplates\\cspstd.aspx";
					break;
				default:
					text = this.m_templateFilePath;
					break;
				}
				return text;
			}
		}

		// Token: 0x170040C0 RID: 16576
		// (get) Token: 0x0600D414 RID: 54292 RVA: 0x00541E02 File Offset: 0x00540002
		// (set) Token: 0x0600D415 RID: 54293 RVA: 0x00541E0A File Offset: 0x0054000A
		public bool ForceRequiredCheckout { get; set; }

		// Token: 0x170040C1 RID: 16577
		// (get) Token: 0x0600D416 RID: 54294 RVA: 0x00541E13 File Offset: 0x00540013
		// (set) Token: 0x0600D417 RID: 54295 RVA: 0x00541E1B File Offset: 0x0054001B
		internal bool ForcePublish { get; set; }

		// Token: 0x04008676 RID: 34422
		private readonly string m_templateFilePath;

		// Token: 0x04008677 RID: 34423
		private readonly SPTemplateFileType m_TemplateFileType = SPTemplateFileType.Invalid;
	}
}
