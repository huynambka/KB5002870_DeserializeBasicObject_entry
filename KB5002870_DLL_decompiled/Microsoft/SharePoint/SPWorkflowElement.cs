using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPWorkflowElement : SPElementDefinition, IComparable<SPWorkflowElement>
{
	internal static string RootTag => "Workflow";

	internal string Name => GetRootAttrVal("Name");

	internal string Description => GetRootAttrVal("Description");

	internal string AssociationUrl => GetRootAttrVal("AssociationUrl");

	internal string InstantiationUrl => GetRootAttrVal("InstantiationUrl");

	internal string ModificationUrl => GetRootAttrVal("ModificationUrl");

	internal string StatusUrl => GetRootAttrVal("StatusUrl");

	internal string TaskListContentTypeId => GetRootAttrVal("TaskListContentTypeId");

	internal string CodeBesideClass => GetRootAttrVal("CodeBesideClass");

	internal string CodeBesideAssembly => GetRootAttrVal("CodeBesideAssembly");

	internal string AssociationData
	{
		get
		{
			string xpath = SPElementDefinition.WssPrefix + "AssociationData";
			return base.XmlDefinition.SelectSingleNode(xpath, base.NamespaceManager)?.InnerXml;
		}
	}

	internal XmlNode Metadata
	{
		get
		{
			string xpath = SPElementDefinition.WssPrefix + "MetaData";
			return base.XmlDefinition.SelectSingleNode(xpath, base.NamespaceManager);
		}
	}

	internal XmlNode Categories
	{
		get
		{
			string xpath = SPElementDefinition.WssPrefix + "Categories";
			return base.XmlDefinition.SelectSingleNode(xpath, base.NamespaceManager);
		}
	}

	int IComparable<SPWorkflowElement>.CompareTo(SPWorkflowElement other)
	{
		return Name.CompareTo(other.Name);
	}

	internal override void ElementDeactivating(SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
	{
		string id = base.Id;
		sqlcmdAppendOnly.AppendQuery("EXEC proc_DisableAssociationsForTemplate ");
		sqlcmdAppendOnly.AppendGuid(site.ID, bAddComma: true);
		sqlcmdAppendOnly.AppendQuotedIdentifier(id);
		sqlcmdAppendOnly.AppendQuery("\n");
	}
}
