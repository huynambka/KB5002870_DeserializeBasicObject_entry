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

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D8B RID: 7563
	internal class SPAppPackage : SPPackage
	{
		// Token: 0x06012AAA RID: 76458 RVA: 0x00725CBC File Offset: 0x00723EBC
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
			this.appParts = appParts.ToDictionary<SPAppPart, string>((SPAppPart appPart) => appPart.PathUri.OriginalString);
			this.appPartsRelationshipLookup = appParts.ToLookup<SPAppPart, string>((SPAppPart appPart) => appPart.ManifestRelationshipType);
			base.PackageFileName = packageFileName;
			this.appManifest = appManifest;
			this.deploymentGroups = SPAppDeploymentGroupFactory.Create(appParts, this.appManifest);
			this.dependencies.AddRange(this.CreateDependenciesFromAppParts(appParts));
			if (validate)
			{
				this.Validate();
			}
			this.LogPackageInformation();
		}

		// Token: 0x17005A87 RID: 23175
		// (get) Token: 0x06012AAB RID: 76459 RVA: 0x00725D9B File Offset: 0x00723F9B
		internal IEnumerable<SPAppPart> AppParts
		{
			get
			{
				return this.appParts.Values;
			}
		}

		// Token: 0x17005A88 RID: 23176
		// (get) Token: 0x06012AAC RID: 76460 RVA: 0x00725DA8 File Offset: 0x00723FA8
		internal SPGraph<SPAppDeploymentGroup> DeploymentGroups
		{
			get
			{
				return this.deploymentGroups;
			}
		}

		// Token: 0x17005A89 RID: 23177
		// (get) Token: 0x06012AAD RID: 76461 RVA: 0x00725DB0 File Offset: 0x00723FB0
		internal SPAppManifest AppManifest
		{
			get
			{
				return this.appManifest;
			}
		}

		// Token: 0x17005A8A RID: 23178
		// (get) Token: 0x06012AAE RID: 76462 RVA: 0x00725DB8 File Offset: 0x00723FB8
		internal bool ContainsOfficeExtension
		{
			get
			{
				if (this.containsOfficeExtension == null)
				{
					this.containsOfficeExtension = new bool?(false);
					foreach (SPAppPart spappPart in this.AppParts)
					{
						if (spappPart is SPOfficeExtensionAppPart)
						{
							this.containsOfficeExtension = new bool?(true);
							break;
						}
					}
				}
				return this.containsOfficeExtension.Value;
			}
		}

		// Token: 0x06012AAF RID: 76463 RVA: 0x00725E38 File Offset: 0x00724038
		internal bool ContainsAppPart(string relationshipType)
		{
			return this.appPartsRelationshipLookup.Contains(relationshipType);
		}

		// Token: 0x06012AB0 RID: 76464 RVA: 0x00725E48 File Offset: 0x00724048
		internal SPAppPart GetPart(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			SPAppPart spappPart = null;
			if (this.appParts.TryGetValue(uri.OriginalString, out spappPart))
			{
				return spappPart;
			}
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPAppPartDoesNotExist", new object[] { uri }));
		}

		// Token: 0x06012AB1 RID: 76465 RVA: 0x00725EA4 File Offset: 0x007240A4
		internal void CalculateDeploymentGroupFingerprints()
		{
			using (new SPMonitoredScope("SPAppPackage: CalculateDeploymentGroupFingerprints"))
			{
				foreach (SPAppDeploymentGroup spappDeploymentGroup in this.deploymentGroups.Nodes)
				{
					spappDeploymentGroup.CalculateAndStoreFingerprint();
				}
			}
		}

		// Token: 0x17005A8B RID: 23179
		// (get) Token: 0x06012AB2 RID: 76466 RVA: 0x00725F20 File Offset: 0x00724120
		internal IEnumerable<SPAppDeploymentGroupDependency> Dependencies
		{
			get
			{
				return this.dependencies;
			}
		}

		// Token: 0x17005A8C RID: 23180
		// (get) Token: 0x06012AB3 RID: 76467 RVA: 0x00725F28 File Offset: 0x00724128
		internal static IEnumerable<IAppPackageValidator> Validators
		{
			get
			{
				return SPAppPackage.validators;
			}
		}

		// Token: 0x06012AB4 RID: 76468 RVA: 0x00725F2F File Offset: 0x0072412F
		internal IEnumerable<SPAppPart> GetAppParts(string manifestRelationshipType)
		{
			if (this.appPartsRelationshipLookup.Contains(manifestRelationshipType))
			{
				return this.appPartsRelationshipLookup[manifestRelationshipType];
			}
			return Enumerable.Empty<SPAppPart>();
		}

		// Token: 0x06012AB5 RID: 76469 RVA: 0x00725F54 File Offset: 0x00724154
		internal void Validate()
		{
			ValidationErrorContext validationErrorContext = new ValidationErrorContext();
			bool flag = true;
			foreach (IAppPackageValidator appPackageValidator in SPAppPackage.Validators)
			{
				string[] array = null;
				flag &= appPackageValidator.IsValid(this, out array);
				if (!flag && array != null)
				{
					validationErrorContext.AddErrorMessages(array);
				}
			}
			if (!flag)
			{
				SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.App, base.GetType(), "AppLifecycleError_AppPackageValidation");
				throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageValidationFailed", new object[0]), null, validationErrorContext);
			}
		}

		// Token: 0x06012AB6 RID: 76470 RVA: 0x00725FF4 File Offset: 0x007241F4
		private IEnumerable<SPAppDeploymentGroupDependency> CreateDependenciesFromAppParts(IEnumerable<SPAppPart> appPartCollection)
		{
			List<SPAppDeploymentGroupDependency> list = new List<SPAppDeploymentGroupDependency>(4);
			foreach (SPAppPart spappPart in appPartCollection)
			{
				foreach (Tuple<Uri, string> tuple in spappPart.IncomingDependencies)
				{
					SPAppPart part = this.GetPart(tuple.Item1);
					string item = tuple.Item2;
					string text;
					if ((text = item) != null)
					{
						if (!(text == "http://schemas.microsoft.com/sharepoint/2012/app/relationships/connectionstring"))
						{
							if (text == "http://schemas.microsoft.com/sharepoint/2012/app/relationships/searchconfigdependency")
							{
								ISearchConfigSource searchConfigSource = spappPart.DeploymentGroup as ISearchConfigSource;
								ISearchConfigDestination searchConfigDestination = part.DeploymentGroup as ISearchConfigDestination;
								if (searchConfigDestination == null || searchConfigSource == null)
								{
									throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidRelationshipBetweenParts", new object[] { item, spappPart.PathUri, part.PathUri }));
								}
								SPSearchConfigDependency spsearchConfigDependency = new SPSearchConfigDependency(searchConfigSource, searchConfigDestination);
								list.Add(spsearchConfigDependency);
							}
						}
						else
						{
							IConnectionStringSource connectionStringSource = spappPart.DeploymentGroup as IConnectionStringSource;
							IConnectionStringDestination connectionStringDestination = part.DeploymentGroup as IConnectionStringDestination;
							if (connectionStringDestination == null || connectionStringSource == null)
							{
								throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidRelationshipBetweenParts", new object[] { item, spappPart.PathUri, part.PathUri }));
							}
							SPConnectionStringDependency spconnectionStringDependency = new SPConnectionStringDependency(connectionStringSource, connectionStringDestination);
							list.Add(spconnectionStringDependency);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06012AB7 RID: 76471 RVA: 0x007261C0 File Offset: 0x007243C0
		private void LogPackageInformation()
		{
			string names = this.GetNames<SPAppPart>(this.AppParts);
			string names2 = this.GetNames<SPAppDeploymentGroup>(this.DeploymentGroups.Nodes);
			ULS.SendTraceTag(1118680U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "App Packaging - List of App Parts (count ='{0}'): {1}", new object[]
			{
				this.AppParts.Count<SPAppPart>(),
				names
			});
			ULS.SendTraceTag(1118681U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "App Packaging - List of Deployment Groups (count ='{0}'): {1}", new object[]
			{
				this.DeploymentGroups.Nodes.Count<SPAppDeploymentGroup>(),
				names2
			});
		}

		// Token: 0x06012AB8 RID: 76472 RVA: 0x0072625C File Offset: 0x0072445C
		private string GetNames<T>(IEnumerable<T> types)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (T t in types)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "Name='{0}',", new object[] { t.GetType().Name }));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400C51A RID: 50458
		private Dictionary<string, SPAppPart> appParts;

		// Token: 0x0400C51B RID: 50459
		private ILookup<string, SPAppPart> appPartsRelationshipLookup;

		// Token: 0x0400C51C RID: 50460
		private SPGraph<SPAppDeploymentGroup> deploymentGroups;

		// Token: 0x0400C51D RID: 50461
		private SPAppManifest appManifest;

		// Token: 0x0400C51E RID: 50462
		private List<SPAppDeploymentGroupDependency> dependencies = new List<SPAppDeploymentGroupDependency>(4);

		// Token: 0x0400C51F RID: 50463
		private static IAppPackageValidator[] validators = new IAppPackageValidator[]
		{
			new DefaultAppValidator(),
			new AppManifestValidator(),
			new PrerequisiteValidator(),
			new ClientSideSolutionValidator()
		};

		// Token: 0x0400C520 RID: 50464
		private bool? containsOfficeExtension = null;
	}
}
