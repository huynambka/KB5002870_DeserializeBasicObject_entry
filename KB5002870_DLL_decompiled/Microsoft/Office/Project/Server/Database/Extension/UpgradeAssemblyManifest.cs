using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Database.Extension.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Extension;

internal sealed class UpgradeAssemblyManifest : IAssemblyManifest
{
	private static readonly Type[] upgradeSequenceTypes = new Type[1] { typeof(PDEUpgradeSequence) };

	public IList<Type> Delegates => upgradeSequenceTypes;
}
