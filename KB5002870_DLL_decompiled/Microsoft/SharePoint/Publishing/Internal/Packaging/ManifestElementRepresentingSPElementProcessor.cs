using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class ManifestElementRepresentingSPElementProcessor : ManifestElementProcessorBase
{
	private bool shouldCheckEveryManifestElementType;

	protected Dictionary<string, List<ManifestElementRepresentingSPElementProcessor>> SPElementDependency { get; set; }

	internal virtual bool GetNodeValidityForExportWithoutCheckingSPElementValidity()
	{
		return false;
	}

	internal ManifestElementRepresentingSPElementProcessor(DesignPackageContext context, XElement element, bool checkEveryManifestElement)
		: base(context, element)
	{
		shouldCheckEveryManifestElementType = checkEveryManifestElement;
	}

	protected virtual void DetermineSPElementValidity(ref bool isspElementValid)
	{
		if (shouldCheckEveryManifestElementType)
		{
			DetermineSPElementValidityByCheckingEveryManifestElementType(ref isspElementValid);
		}
		else
		{
			DetermineSPElementValidityByFindingOneValidManifestElement(ref isspElementValid);
		}
	}

	private void DetermineSPElementValidityByFindingOneValidManifestElement(ref bool isspElementValid)
	{
		if (SPElementDependency.ContainsKey(DesignPackageUtilities.GetLocalNameInUpperCase(base.Element)))
		{
			return;
		}
		isspElementValid = false;
		foreach (List<ManifestElementRepresentingSPElementProcessor> value in SPElementDependency.Values)
		{
			foreach (ManifestElementRepresentingSPElementProcessor item in value)
			{
				if (item.ShouldBeExported)
				{
					isspElementValid = true;
					break;
				}
			}
			if (isspElementValid)
			{
				break;
			}
		}
	}

	private void DetermineSPElementValidityByCheckingEveryManifestElementType(ref bool isspElementValid)
	{
		if (!isspElementValid)
		{
			return;
		}
		string localNameInUpperCase = DesignPackageUtilities.GetLocalNameInUpperCase(base.Element);
		foreach (string key in SPElementDependency.Keys)
		{
			if (key.Equals(localNameInUpperCase, StringComparison.Ordinal))
			{
				continue;
			}
			bool flag = false;
			foreach (ManifestElementRepresentingSPElementProcessor item in SPElementDependency[key])
			{
				if (item.GetNodeValidityForExportWithoutCheckingSPElementValidity())
				{
					flag = true;
					break;
				}
			}
			if (!flag && SPElementDependency[key].Count != 0)
			{
				isspElementValid = false;
				break;
			}
		}
	}

	protected void AddUrlBasedDependency(string url)
	{
		AddDependency(manifestElementsThatCanDetermineValidity: (!DesignPackageUtilities.IsUrlInVirtualDirectory(url, base.Context.ListsToExport)) ? new string[2] { "Module", "File" } : new string[2] { "ListInstance", "Row" }, dependencyId: "URL_" + url);
	}

	protected void AddFileSystemPathBasedDependency(string fileSystemPath)
	{
		string[] manifestElementsThatCanDetermineValidity = new string[1] { "File" };
		AddDependency("FILESYSTEMPATH_" + fileSystemPath, manifestElementsThatCanDetermineValidity);
	}

	protected void AddFieldIdBasedDependency(string fieldId)
	{
		string[] manifestElementsThatCanDetermineValidity = new string[2] { "Field", "FieldRef" };
		AddDependency("FIELDID_" + fieldId, manifestElementsThatCanDetermineValidity);
	}

	private void AddDependency(string dependencyId, string[] manifestElementsThatCanDetermineValidity)
	{
		if (!base.Context.SPElementDependencies.ContainsKey(dependencyId))
		{
			Dictionary<string, List<ManifestElementRepresentingSPElementProcessor>> sPElementDependency = (base.Context.SPElementDependencies[dependencyId] = new Dictionary<string, List<ManifestElementRepresentingSPElementProcessor>>());
			SPElementDependency = sPElementDependency;
			foreach (string text in manifestElementsThatCanDetermineValidity)
			{
				SPElementDependency.Add(text.ToUpperInvariant(), new List<ManifestElementRepresentingSPElementProcessor>());
			}
		}
		else
		{
			SPElementDependency = base.Context.SPElementDependencies[dependencyId];
		}
		if (DesignPackageUtilities.HasLocalName(base.Element, manifestElementsThatCanDetermineValidity))
		{
			string localNameInUpperCase = DesignPackageUtilities.GetLocalNameInUpperCase(base.Element);
			SPElementDependency[localNameInUpperCase].Add(this);
		}
	}
}
