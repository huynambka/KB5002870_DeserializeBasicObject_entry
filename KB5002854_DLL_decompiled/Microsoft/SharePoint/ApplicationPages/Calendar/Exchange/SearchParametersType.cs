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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class SearchParametersType
{
	private RestrictionType restrictionField;

	private BaseFolderIdType[] baseFolderIdsField;

	private SearchFolderTraversalType traversalField;

	private bool traversalFieldSpecified;

	[XmlElement(Order = 0)]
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

	[XmlArray(Order = 1)]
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
