using System;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPUserCodeAppHostWebSolutionPackage : SPUserCodeSolutionPackage
{
	private string m_validationXsdPath;

	private bool m_isClientSideSolution;

	internal override string DefaultFeatureAndElementsManifestXsd
	{
		get
		{
			if (string.IsNullOrEmpty(m_validationXsdPath))
			{
				if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
				{
					if (IsClientSideSolution)
					{
						m_validationXsdPath = SPUtility.GetVersionedGenericSetupPath("template\\xml\\apphostwebclientsidefeatures.xsd", 15);
					}
					else
					{
						m_validationXsdPath = SPUtility.GetVersionedGenericSetupPath("template\\xml\\apphostwebfeatures.xsd", 15);
					}
				}
				else
				{
					m_validationXsdPath = SPUtility.GetVersionedGenericSetupPath("template\\xml\\apphostwebfeatures.xsd", 15);
				}
			}
			return m_validationXsdPath;
		}
	}

	internal bool IsClientSideSolution
	{
		get
		{
			return m_isClientSideSolution;
		}
		set
		{
			m_isClientSideSolution = value;
		}
	}

	internal override bool ValidAtWebScope => true;

	internal override bool ValidAtSiteScope => false;

	internal SPUserCodeAppHostWebSolutionPackage(Guid? appInstanceId, string name, string solutionHash, string cabDir, string tempDir, SPUserSolutionWebPartData solutionWebPartData)
		: base(appInstanceId, name, solutionHash, cabDir, tempDir, solutionWebPartData)
	{
	}

	protected override void ValidateSolutionManifest()
	{
		base.ValidateSolutionManifest();
	}
}
