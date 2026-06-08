using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "08A04A9A-C4CE-46d4-A2C3-5C369BC69780", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ChangedTerm : ChangedItem
{
	private const string DefaultLabelChanged = "DefaultLabelChanged";

	private const string ParentTermIdTag = "PTId";

	private const string SourceTermSetIdTag = "STSId";

	private const string SourceParentTermIdTag = "SPTId";

	private const string TargetTermIdTag = "TTId";

	private const string ChildTermIdTag = "TId";

	private const string RowTag = "row";

	internal const string EditTag = "E";

	private Guid groupId;

	private Guid termSetId;

	private int parentTermId;

	private int fromParentTermId;

	private int fromTermSetId;

	private List<int> affectedChildTermIds;

	private int mergeTargetTermId;

	private bool hasAnyDefaultLabelChanged;

	private EditedTermData editedData;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Guid GroupId => groupId;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Guid TermSetId => termSetId;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public ReadOnlyCollection<int> LcidsForChangedLabels
	{
		get
		{
			if (editedData != null)
			{
				return editedData.LcidsForChangedLabels.AsReadOnly();
			}
			return null;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public ReadOnlyCollection<int> LcidsForChangedDescriptions
	{
		get
		{
			if (editedData != null)
			{
				return editedData.LcidsForChangedDescriptions.AsReadOnly();
			}
			return null;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public ReadOnlyCollection<string> ChangedCustomProperties
	{
		get
		{
			if (editedData != null)
			{
				return editedData.ChangedCustomProperties.AsReadOnly();
			}
			return null;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public ReadOnlyCollection<string> ChangedLocalCustomProperties
	{
		get
		{
			if (editedData != null)
			{
				return editedData.GetChangedLocalCustomProperties(TermSetId).AsReadOnly();
			}
			return null;
		}
	}

	internal bool HasAnyDefaultLabelChanged => hasAnyDefaultLabelChanged;

	internal int ParentTermId => parentTermId;

	internal int FromTermSetId => fromTermSetId;

	internal int FromParentTermId => fromParentTermId;

	internal int MergeTargetTermId => mergeTargetTermId;

	internal List<int> AffectedChildTermIds
	{
		get
		{
			if (affectedChildTermIds == null)
			{
				affectedChildTermIds = new List<int>();
			}
			return affectedChildTermIds;
		}
	}

	internal ChangedTerm(IDataReader dataReader)
		: base(dataReader)
	{
		if (!dataReader.IsNull("a48"))
		{
			groupId = dataReader.GetGuid("a48");
		}
		if (!dataReader.IsNull("a49"))
		{
			termSetId = dataReader.GetGuid("a49");
		}
	}

	internal override void Initialize(string changeData)
	{
		if (string.IsNullOrEmpty(changeData))
		{
			return;
		}
		XmlDocument xmlDocument = CommonUtilities.LoadXml(changeData);
		if (xmlDocument.ChildNodes.Count != 1)
		{
			return;
		}
		foreach (XmlNode childNode in xmlDocument.ChildNodes[0].ChildNodes)
		{
			string text = childNode.Name.Trim();
			if (text.Equals("DefaultLabelChanged", StringComparison.OrdinalIgnoreCase))
			{
				hasAnyDefaultLabelChanged = true;
			}
			else if (text.Equals("PTId", StringComparison.OrdinalIgnoreCase))
			{
				string innerText = childNode.InnerText;
				parentTermId = XmlConvert.ToInt32(innerText);
			}
			else if (text.Equals("SPTId", StringComparison.OrdinalIgnoreCase))
			{
				string innerText = childNode.InnerText;
				fromParentTermId = XmlConvert.ToInt32(innerText);
			}
			else if (text.Equals("STSId", StringComparison.OrdinalIgnoreCase))
			{
				string innerText = childNode.InnerText;
				fromTermSetId = XmlConvert.ToInt32(innerText);
			}
			else if (text.Equals("TTId", StringComparison.OrdinalIgnoreCase))
			{
				string innerText = childNode.InnerText;
				mergeTargetTermId = XmlConvert.ToInt32(innerText);
			}
			else if (text.Equals("row", StringComparison.OrdinalIgnoreCase))
			{
				string value = childNode.Attributes["TId"].Value;
				AffectedChildTermIds.Add(XmlConvert.ToInt32(value));
			}
			else if (text.Equals("E", StringComparison.OrdinalIgnoreCase))
			{
				string innerText = childNode.InnerText;
				editedData = EditedTermData.Load(innerText);
			}
		}
	}
}
