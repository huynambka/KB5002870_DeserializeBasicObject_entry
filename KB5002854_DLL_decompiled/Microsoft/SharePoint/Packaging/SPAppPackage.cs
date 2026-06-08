using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO.Packaging;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Packaging.Validators;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging;

internal class SPAppPackage : SPPackage
{
	private Dictionary<string, SPAppPart> appParts;

	private ILookup<string, SPAppPart> appPartsRelationshipLookup;

	private SPGraph<SPAppDeploymentGroup> deploymentGroups;

	private SPAppManifest appManifest;

	private List<SPAppDeploymentGroupDependency> dependencies = new List<SPAppDeploymentGroupDependency>(4);

	private static IAppPackageValidator[] validators = new IAppPackageValidator[4]
	{
		new DefaultAppValidator(),
		new AppManifestValidator(),
		new PrerequisiteValidator(),
		new ClientSideSolutionValidator()
	};

	private bool? containsOfficeExtension = null;

	internal IEnumerable<SPAppPart> AppParts => appParts.Values;

	internal SPGraph<SPAppDeploymentGroup> DeploymentGroups => deploymentGroups;

	internal SPAppManifest AppManifest => appManifest;

	internal bool ContainsOfficeExtension
	{
		get
		{
			if (!containsOfficeExtension.HasValue)
			{
				containsOfficeExtension = false;
				foreach (SPAppPart appPart in AppParts)
				{
					if (appPart is SPOfficeExtensionAppPart)
					{
						containsOfficeExtension = true;
						break;
					}
				}
			}
			return containsOfficeExtension.Value;
		}
	}

	internal IEnumerable<SPAppDeploymentGroupDependency> Dependencies => dependencies;

	internal static IEnumerable<IAppPackageValidator> Validators => validators;

	internal SPAppPackage(Package opcPackage, SPAppManifest appManifest, IEnumerable<SPAppPart> appParts, TemporaryDirectory tempDir, string packageFileName, bool validate)
		: base(opcPackage, tempDir)
	{
		if (appManifest == null)
		{
			throw new ArgumentNullException("appManifest");
		}
		if (appParts == null)
		{
			throw new ArgumentNullException("appParts");
		}
		this.appParts = appParts.ToDictionary((SPAppPart appPart) => appPart.PathUri.OriginalString);
		appPartsRelationshipLookup = appParts.ToLookup((SPAppPart appPart) => appPart.ManifestRelationshipType);
		base.PackageFileName = packageFileName;
		this.appManifest = appManifest;
		deploymentGroups = SPAppDeploymentGroupFactory.Create(appParts, this.appManifest);
		dependencies.AddRange(CreateDependenciesFromAppParts(appParts));
		if (validate)
		{
			Validate();
		}
		LogPackageInformation();
	}

	internal bool ContainsAppPart(string relationshipType)
	{
		return appPartsRelationshipLookup.Contains(relationshipType);
	}

	internal SPAppPart GetPart(Uri uri)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		SPAppPart value = null;
		if (appParts.TryGetValue(uri.OriginalString, out value))
		{
			return value;
		}
		throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPAppPartDoesNotExist", uri));
	}

	internal void CalculateDeploymentGroupFingerprints()
	{
		using (new SPMonitoredScope("SPAppPackage: CalculateDeploymentGroupFingerprints"))
		{
			foreach (SPAppDeploymentGroup node in deploymentGroups.Nodes)
			{
				node.CalculateAndStoreFingerprint();
			}
		}
	}

	internal IEnumerable<SPAppPart> GetAppParts(string manifestRelationshipType)
	{
		if (appPartsRelationshipLookup.Contains(manifestRelationshipType))
		{
			return appPartsRelationshipLookup[manifestRelationshipType];
		}
		return Enumerable.Empty<SPAppPart>();
	}

	internal void Validate()
	{
		ValidationErrorContext validationErrorContext = new ValidationErrorContext();
		bool flag = true;
		foreach (IAppPackageValidator validator in Validators)
		{
			string[] validationErrors = null;
			flag &= validator.IsValid(this, out validationErrors);
			if (!flag && validationErrors != null)
			{
				validationErrorContext.AddErrorMessages(validationErrors);
			}
		}
		if (!flag)
		{
			SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.App, GetType(), "AppLifecycleError_AppPackageValidation");
			throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageValidationFailed"), null, validationErrorContext);
		}
	}

	private IEnumerable<SPAppDeploymentGroupDependency> CreateDependenciesFromAppParts(IEnumerable<SPAppPart> appPartCollection)
	{
		List<SPAppDeploymentGroupDependency> list = new List<SPAppDeploymentGroupDependency>(4);
		foreach (SPAppPart item4 in appPartCollection)
		{
			foreach (Tuple<Uri, string> incomingDependency in item4.IncomingDependencies)
			{
				SPAppPart part = GetPart(incomingDependency.Item1);
				string item = incomingDependency.Item2;
				switch (item)
				{
				case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/connectionstring":
				{
					IConnectionStringSource connectionStringSource = item4.DeploymentGroup as IConnectionStringSource;
					if (!(part.DeploymentGroup is IConnectionStringDestination connectionStringDestination) || connectionStringSource == null)
					{
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidRelationshipBetweenParts", item, item4.PathUri, part.PathUri));
					}
					SPConnectionStringDependency item3 = new SPConnectionStringDependency(connectionStringSource, connectionStringDestination);
					list.Add(item3);
					break;
				}
				case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/searchconfigdependency":
				{
					ISearchConfigSource searchConfigSource = item4.DeploymentGroup as ISearchConfigSource;
					if (!(part.DeploymentGroup is ISearchConfigDestination searchConfigDestination) || searchConfigSource == null)
					{
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidRelationshipBetweenParts", item, item4.PathUri, part.PathUri));
					}
					SPSearchConfigDependency item2 = new SPSearchConfigDependency(searchConfigSource, searchConfigDestination);
					list.Add(item2);
					break;
				}
				}
			}
		}
		return list;
	}

	private void LogPackageInformation()
	{
		string names = GetNames(AppParts);
		string names2 = GetNames(DeploymentGroups.Nodes);
		ULS.SendTraceTag(1118680u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "App Packaging - List of App Parts (count ='{0}'): {1}", AppParts.Count(), names);
		ULS.SendTraceTag(1118681u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "App Packaging - List of Deployment Groups (count ='{0}'): {1}", DeploymentGroups.Nodes.Count(), names2);
	}

	private string GetNames<T>(IEnumerable<T> types)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (T type in types)
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "Name='{0}',", new object[1] { type.GetType().Name }));
		}
		return stringBuilder.ToString();
	}
}
