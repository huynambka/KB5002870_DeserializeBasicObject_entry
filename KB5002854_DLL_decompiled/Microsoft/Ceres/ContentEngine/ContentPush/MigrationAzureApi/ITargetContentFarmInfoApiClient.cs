using System.Security.Cryptography.X509Certificates;

namespace Microsoft.Ceres.ContentEngine.ContentPush.MigrationAzureApi;

internal interface ITargetContentFarmInfoApiClient
{
	TargetContentFarmInfo GetTargetContentFarmInfo(string targetContentFarm, X509Store keyStore);
}
