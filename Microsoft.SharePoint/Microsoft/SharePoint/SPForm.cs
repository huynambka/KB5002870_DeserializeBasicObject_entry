using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001496 RID: 5270
	[SubsetCallableType]
	[ClientCallableType(Name = "Form", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", ObjectIdentityPropertyName = "CanonicalId", ServerTypeId = "{50aaca3c-fa54-47d2-b946-a2839ee956a9}", SampleUrl = "{apiroot}/web/lists({listid})/forms({formid})")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPForm
	{
		// Token: 0x0600D5AB RID: 54699 RVA: 0x00549181 File Offset: 0x00547381
		internal SPForm(SPFormCollection forms, XmlNode node)
		{
			this.m_Forms = forms;
			this.m_node = node;
		}

		// Token: 0x17004149 RID: 16713
		// (get) Token: 0x0600D5AC RID: 54700 RVA: 0x00549197 File Offset: 0x00547397
		internal SPFormCollection Forms
		{
			get
			{
				return this.m_Forms;
			}
		}

		// Token: 0x1700414A RID: 16714
		// (get) Token: 0x0600D5AD RID: 54701 RVA: 0x0054919F File Offset: 0x0054739F
		public SPList ParentList
		{
			get
			{
				return this.m_Forms.List;
			}
		}

		// Token: 0x1700414B RID: 16715
		// (get) Token: 0x0600D5AE RID: 54702 RVA: 0x005491AC File Offset: 0x005473AC
		public string Url
		{
			get
			{
				string namedStringItem = SPGlobal.GetNamedStringItem(this.m_node, "Url");
				if (SPUtility.StsStartsWith(namedStringItem, "_layouts/"))
				{
					return namedStringItem;
				}
				return SPUtility.ConvertToServiceRelUrl(SPGlobal.GetNamedStringItem(this.m_node, "Url"), this.ParentList.ParentWebUrl);
			}
		}

		// Token: 0x1700414C RID: 16716
		// (get) Token: 0x0600D5AF RID: 54703 RVA: 0x005491F9 File Offset: 0x005473F9
		[ClientCallable(Name = "ResourcePath", IsBeta = true)]
		public SPResourcePath Path
		{
			get
			{
				return SPResourcePath.FromDecodedUrl(this.Url);
			}
		}

		// Token: 0x1700414D RID: 16717
		// (get) Token: 0x0600D5B0 RID: 54704 RVA: 0x00549208 File Offset: 0x00547408
		public string MobileUrl
		{
			get
			{
				string text = SPGlobal.GetNamedStringItem(this.m_node, "MobileUrl");
				if (string.IsNullOrEmpty(text))
				{
					switch (this.Type)
					{
					case PAGETYPE.PAGE_DISPLAYFORM:
						text = SPMobileUtility.GetAppRootDirName() + SPMobileUtility.GetDispFormFileNameForVersion(SPUtility.ContextCompatibilityLevel);
						break;
					case PAGETYPE.PAGE_EDITFORM:
						text = SPMobileUtility.GetAppRootDirName() + SPMobileUtility.GetEditFormFileNameForVersion(SPUtility.ContextCompatibilityLevel);
						break;
					case PAGETYPE.PAGE_NEWFORM:
						text = SPMobileUtility.GetAppRootDirName() + SPMobileUtility.GetNewFormFileNameForVersion(SPUtility.ContextCompatibilityLevel);
						break;
					}
				}
				else if (!SPUtility.StsStartsWith(text, "_layouts/"))
				{
					return SPUtility.ConvertToServiceRelUrl(text, this.ParentList.ParentWebUrl);
				}
				return text;
			}
		}

		// Token: 0x1700414E RID: 16718
		// (get) Token: 0x0600D5B1 RID: 54705 RVA: 0x005492B8 File Offset: 0x005474B8
		[ClientCallableConstraint(Type = ClientCallableConstraintType.ServerRelativeUrl)]
		[ClientCallable]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		public string ServerRelativeUrl
		{
			get
			{
				string namedStringItem = SPGlobal.GetNamedStringItem(this.m_node, "Url");
				if (SPUtility.StsStartsWith(namedStringItem, "_layouts/"))
				{
					return this.ParentList.Lists.Web.Url + "/" + namedStringItem;
				}
				return namedStringItem;
			}
		}

		// Token: 0x1700414F RID: 16719
		// (get) Token: 0x0600D5B2 RID: 54706 RVA: 0x00549305 File Offset: 0x00547505
		internal SPResourcePath ServerRelativePath
		{
			get
			{
				if (SPKillSwitch.IsActivated(SPForm.s_gServerRelPath, "09/08/2016", "SPForm.ServerRelativePath"))
				{
					return SPResourcePath.FromNonCanonicalUrl(this.ServerRelativeUrl);
				}
				return SPResourcePath.FromDecodedUrlUnsafe(this.ServerRelativeUrl, false);
			}
		}

		// Token: 0x17004150 RID: 16720
		// (get) Token: 0x0600D5B3 RID: 54707 RVA: 0x00549335 File Offset: 0x00547535
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
		[ClientCallable(Name = "Id")]
		public Guid ID
		{
			get
			{
				return new Guid(SPGlobal.GetNamedStringItem(this.m_node, "Name"));
			}
		}

		// Token: 0x17004151 RID: 16721
		// (get) Token: 0x0600D5B4 RID: 54708 RVA: 0x0054934C File Offset: 0x0054754C
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetFormCanonicalId(this);
			}
		}

		// Token: 0x17004152 RID: 16722
		// (get) Token: 0x0600D5B5 RID: 54709 RVA: 0x00549354 File Offset: 0x00547554
		[ClientCallable(Name = "FormType")]
		public PAGETYPE Type
		{
			get
			{
				string namedStringItem = SPGlobal.GetNamedStringItem(this.m_node, "Type");
				return SPFormCollection.FormString2Type(namedStringItem);
			}
		}

		// Token: 0x17004153 RID: 16723
		// (get) Token: 0x0600D5B6 RID: 54710 RVA: 0x00549378 File Offset: 0x00547578
		internal bool UseLegacyForm
		{
			get
			{
				return SPGlobal.GetNamedBoolItem(this.m_node, "UseLegacyForm");
			}
		}

		// Token: 0x17004154 RID: 16724
		// (get) Token: 0x0600D5B7 RID: 54711 RVA: 0x0054938A File Offset: 0x0054758A
		public string ToolbarTemplateName
		{
			get
			{
				return SPGlobal.GetNamedStringItem(this.m_node, "ToolbarTemplate");
			}
		}

		// Token: 0x17004155 RID: 16725
		// (get) Token: 0x0600D5B8 RID: 54712 RVA: 0x0054939C File Offset: 0x0054759C
		public string TemplateName
		{
			get
			{
				string text = SPGlobal.GetNamedStringItem(this.m_node, "Template");
				if (string.IsNullOrEmpty(text))
				{
					SPBaseType baseType = this.Forms.List.BaseType;
					if (baseType != SPBaseType.DocumentLibrary)
					{
						if (baseType != SPBaseType.Survey)
						{
							text = "ListForm";
						}
						else if (this.Type == PAGETYPE.PAGE_DISPLAYFORM)
						{
							text = "ListForm";
						}
						else
						{
							text = "SurveyForm";
						}
					}
					else
					{
						text = "DocumentLibraryForm";
					}
				}
				return text;
			}
		}

		// Token: 0x17004156 RID: 16726
		// (get) Token: 0x0600D5B9 RID: 54713 RVA: 0x00549405 File Offset: 0x00547605
		// (set) Token: 0x0600D5BA RID: 54714 RVA: 0x00549417 File Offset: 0x00547617
		public string JSLink
		{
			get
			{
				return SPGlobal.GetNamedStringItem(this.m_node, "JSLink");
			}
			set
			{
				SPGlobal.SetNamedStringItem(this.m_node.OwnerDocument, this.m_node, "JSLink", value);
			}
		}

		// Token: 0x17004157 RID: 16727
		// (get) Token: 0x0600D5BB RID: 54715 RVA: 0x00549438 File Offset: 0x00547638
		public string SchemaXml
		{
			get
			{
				SPFormCollection spformCollection = new SPFormCollection(this.ParentList);
				return spformCollection[this.Type].m_node.OuterXml;
			}
		}

		// Token: 0x040086F0 RID: 34544
		private SPFormCollection m_Forms;

		// Token: 0x040086F1 RID: 34545
		private XmlNode m_node;

		// Token: 0x040086F2 RID: 34546
		private static Guid s_gServerRelPath = new Guid("{e53dbe7d-1dc5-4eb0-9b36-e7d59d2a440e}");
	}
}
