using System;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

public class SolutionPackage
{
	private Publisher publisher;

	private Version clientVersion;

	public SolutionPackage(Uri webUrl, string srcDocLibRelativePath, string solutionName, string solutionId, Version version)
		: this(null, webUrl, srcDocLibRelativePath, solutionName, solutionId, version)
	{
	}

	public SolutionPackage(Uri webUrl, string srcDocLibRelativePath, string solutionName, string solutionId)
		: this(null, webUrl, srcDocLibRelativePath, solutionName, solutionId)
	{
	}

	public SolutionPackage(Version clientVersion, Uri webUrl, string srcDocLibRelativePath, string solutionName, string solutionId, Version version)
	{
		ValidateParameters(webUrl, solutionName, solutionId);
		if (version == null)
		{
			throw new ArgumentNullException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("PublishingParameterMissing"), new object[1] { "version" }));
		}
		this.clientVersion = clientVersion;
		publisher = new Publisher(webUrl.ToString(), srcDocLibRelativePath, solutionName, solutionId, version, clientVersion);
	}

	public SolutionPackage(Version clientVersion, Uri webUrl, string srcDocLibRelativePath, string solutionName, string solutionId)
	{
		ValidateParameters(webUrl, solutionName, solutionId);
		this.clientVersion = clientVersion;
		publisher = new Publisher(webUrl.ToString(), srcDocLibRelativePath, solutionName, solutionId, null, clientVersion);
	}

	private static void ValidateParameters(Uri webUrl, string solutionName, string solutionId)
	{
		if (webUrl == null)
		{
			throw new ArgumentNullException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("PublishingParameterMissing"), new object[1] { "webUrl" }));
		}
		if (solutionName == null)
		{
			throw new ArgumentNullException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("PublishingParameterMissing"), new object[1] { "solutionName" }));
		}
		if (string.IsNullOrEmpty(solutionName))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("PublishingInvalidSolutionName"), "solutionName");
		}
		if (solutionId == null)
		{
			throw new ArgumentNullException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("PublishingParameterMissing"), new object[1] { "solutionId" }));
		}
		if (string.IsNullOrEmpty(solutionId))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("PublishingInvalidSolutionId"), "solutionId");
		}
	}

	internal void AddAddinConfig(AddinRegistrationConfig regConfig, EntryPointConfig epConfig)
	{
		if (regConfig == null)
		{
			throw new ArgumentNullException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("PublishingParameterMissing"), new object[1] { "regConfig" }));
		}
		if (epConfig == null)
		{
			throw new ArgumentNullException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("PublishingParameterMissing"), new object[1] { "egConfig" }));
		}
		AssemblyIdentity identity = new AssemblyIdentity(epConfig.assemblyName, epConfig.version, epConfig.publicToken, epConfig.language, epConfig.processorArchitecture);
		EntryPoint entryPoint = new EntryPoint(epConfig.className, identity);
		OfficeAddIn addIn = new OfficeAddIn(Constants.OfficeApplicationNames[(int)regConfig.application], regConfig.addInFriendlyName, regConfig.addInName, regConfig.addInDescription, regConfig.loadBehavior);
		publisher.AddAddInConfig(addIn, entryPoint);
	}

	internal void AddDefaultAddinConfig()
	{
		AddinRegistrationConfig addinRegistrationConfig = new AddinRegistrationConfig();
		addinRegistrationConfig.addInName = "Microsoft.Office.BusinessApplications.RuntimeUi";
		addinRegistrationConfig.addInFriendlyName = "Microsoft.Office.BusinessApplications.RuntimeUi";
		addinRegistrationConfig.addInDescription = "Microsoft.Office.BusinessApplications.RuntimeUi";
		addinRegistrationConfig.application = ApplicationType.Outlook;
		addinRegistrationConfig.loadBehavior = 3;
		EntryPointConfig entryPointConfig = new EntryPointConfig();
		entryPointConfig.assemblyName = "Microsoft.Office.BusinessApplications.RuntimeUi";
		entryPointConfig.className = "Microsoft.Office.BusinessApplications.Runtime.OutlookAddIn";
		entryPointConfig.processorArchitecture = "msil";
		entryPointConfig.publicToken = "71e9bce111e9429c";
		entryPointConfig.version = LobiClientUtility.GetOfficeClientInfo(clientVersion).OfficeAssemblyVersion;
		entryPointConfig.language = "neutral";
		AddAddinConfig(addinRegistrationConfig, entryPointConfig);
	}

	public string GenerateUnsigned(string targetDocLibRelativePath)
	{
		if (publisher.AddinCount <= 1)
		{
			AddDefaultAddinConfig();
		}
		return publisher.PublishSolution(null, targetDocLibRelativePath, null);
	}

	public string Generate(X509Certificate2 cert, string targetDocLibRelativePath, bool selfSigned)
	{
		try
		{
			ValidateCertificate(cert, selfSigned);
		}
		catch (Exception innerException)
		{
			throw new PublishException(Resources.ResourceManager.GetString("PublishingCertificateValidationFail"), innerException);
		}
		if (publisher.AddinCount <= 1)
		{
			AddDefaultAddinConfig();
		}
		return publisher.PublishSolution(cert, targetDocLibRelativePath, null);
	}

	public string Generate(X509Certificate2 cert, string targetDocLibRelativePath)
	{
		return Generate(cert, targetDocLibRelativePath, selfSigned: false);
	}

	private static void ValidateCertificate(X509Certificate2 cert, bool selfSigned)
	{
		X509Chain x509Chain = new X509Chain();
		x509Chain.ChainPolicy.RevocationFlag = X509RevocationFlag.EndCertificateOnly;
		x509Chain.ChainPolicy.RevocationMode = X509RevocationMode.Online;
		x509Chain.ChainPolicy.UrlRetrievalTimeout = new TimeSpan(0, 1, 0);
		x509Chain.ChainPolicy.VerificationFlags = X509VerificationFlags.NoFlag;
		x509Chain.Build(cert);
		X509ChainStatus[] chainStatus = x509Chain.ChainStatus;
		for (int i = 0; i < chainStatus.Length; i++)
		{
			X509ChainStatus x509ChainStatus = chainStatus[i];
			if (x509ChainStatus.Status != X509ChainStatusFlags.NoError)
			{
				if (x509ChainStatus.Status != X509ChainStatusFlags.UntrustedRoot)
				{
					throw new PublishException(x509ChainStatus.StatusInformation);
				}
				if (!selfSigned)
				{
					throw new PublishException(x509ChainStatus.StatusInformation);
				}
			}
		}
	}
}
