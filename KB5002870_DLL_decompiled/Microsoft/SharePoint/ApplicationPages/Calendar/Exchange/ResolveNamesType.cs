using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class ResolveNamesType : BaseRequestType
{
	private BaseFolderIdType[] parentFolderIdsField;

	private string unresolvedEntryField;

	private bool returnFullContactDataField;

	private ResolveNamesSearchScopeType searchScopeField;

	[XmlArray(Order = 0)]
	[XmlArrayItem("DistinguishedFolderId", typeof(DistinguishedFolderIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	[XmlArrayItem("FolderId", typeof(FolderIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	public BaseFolderIdType[] ParentFolderIds
	{
		get
		{
			return parentFolderIdsField;
		}
		set
		{
			parentFolderIdsField = value;
		}
	}

	[XmlElement(Order = 1)]
	public string UnresolvedEntry
	{
		get
		{
			return unresolvedEntryField;
		}
		set
		{
			unresolvedEntryField = value;
		}
	}

	[XmlAttribute]
	public bool ReturnFullContactData
	{
		get
		{
			return returnFullContactDataField;
		}
		set
		{
			returnFullContactDataField = value;
		}
	}

	[DefaultValue(ResolveNamesSearchScopeType.ActiveDirectoryContacts)]
	[XmlAttribute]
	public ResolveNamesSearchScopeType SearchScope
	{
		get
		{
			return searchScopeField;
		}
		set
		{
			searchScopeField = value;
		}
	}

	public ResolveNamesType()
	{
		searchScopeField = ResolveNamesSearchScopeType.ActiveDirectoryContacts;
	}
}
