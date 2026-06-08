using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync.Notifications;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class SearchParametersType
{
	private RestrictionType restrictionField;

	private BaseFolderIdType[] baseFolderIdsField;

	private SearchFolderTraversalType traversalField;

	private bool traversalFieldSpecified;

	public RestrictionType Restriction
	{
		get
		{
			return restrictionField;
		}
		set
		{
			restrictionField = value;
		}
	}

	[XmlArrayItem("DistinguishedFolderId", typeof(DistinguishedFolderIdType), IsNullable = false)]
	[XmlArrayItem("FolderId", typeof(FolderIdType), IsNullable = false)]
	public BaseFolderIdType[] BaseFolderIds
	{
		get
		{
			return baseFolderIdsField;
		}
		set
		{
			baseFolderIdsField = value;
		}
	}

	[XmlAttribute]
	public SearchFolderTraversalType Traversal
	{
		get
		{
			return traversalField;
		}
		set
		{
			traversalField = value;
		}
	}

	[XmlIgnore]
	public bool TraversalSpecified
	{
		get
		{
			return traversalFieldSpecified;
		}
		set
		{
			traversalFieldSpecified = value;
		}
	}
}
